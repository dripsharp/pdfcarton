// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Who can open a scratch file, and when it goes away.</summary>
public sealed class ScratchFileTests : IDisposable {
    const string ChildFolder = "PDFCARTON_SCRATCH_FILE_TEST_FOLDER";
    const string ChildExits = "PDFCARTON_SCRATCH_FILE_TEST_EXITS";
    const UnixFileMode OwnerOnly = UnixFileMode.UserRead | UnixFileMode.UserWrite;

    readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("pdfcarton-scratch-");

    public void Dispose() => folder.Delete(recursive: true);

    [Fact]
    public void AScratchFileCannotBeOpenedAgain() {
        using var scratch = new ScratchFile(TempFileOnly());
        using var buffer = scratch.CreateBuffer();
        var written = Enumerable.Range(0, 100_000).Select(index => (byte)(index * 31)).ToArray();
        buffer.Write(written);

        if (OperatingSystem.IsWindows()) {
            var path = Assert.Single(Files());
            foreach (var access in new[] { FileAccess.Read, FileAccess.Write }) {
                Assert.Throws<IOException>(() => new FileStream(
                    path,
                    FileMode.Open,
                    access,
                    FileShare.ReadWrite | FileShare.Delete
                ));
            }
        } else {
            Assert.Empty(Files());
        }
        if (OperatingSystem.IsLinux()) {
            var handle = Assert.Single(
                Directory.GetFiles("/proc/self/fd"),
                file => new FileInfo(file).LinkTarget?.StartsWith(
                        folder.FullName + "/PDFBox",
                        StringComparison.Ordinal
                    ) == true
            );
            Assert.Equal(OwnerOnly, File.GetUnixFileMode(handle));
        }

        var read = new byte[written.Length];
        buffer.Seek(0);
        buffer.ReadFully(read);
        Assert.Equal(written, read);
    }

    // No code sets the mode afterwards, so this is the one the file was created with.
    [Fact]
    public void AProtectedFileIsNewAndOnlyForItsOwner() {
        string[] paths = [
            IOUtils.CreateProtectedTempFile(new JavaPath(folder.FullName), "é", ".tmp").Value,
            IOUtils.CreateProtectedTempFile(new JavaPath(folder.FullName), "é", ".tmp").Value,
        ];

        Assert.Equal(paths.Order(), Files().Order());
        Assert.All(
            paths,
            path => {
                Assert.StartsWith("é", Path.GetFileName(path));
                Assert.EndsWith(".tmp", path);
                Assert.Equal(0, new FileInfo(path).Length);
                if (!OperatingSystem.IsWindows()) {
                    Assert.Equal(OwnerOnly, File.GetUnixFileMode(path));
                }
            }
        );
    }

    [Fact]
    public void AMissingFolderIsReported() {
        using var scratch = new ScratchFile(TempFileOnly());
        folder.Delete();
        Assert.Throws<DirectoryNotFoundException>(() => scratch.CreateBuffer());
        folder.Create();
        scratch.CreateBuffer().Dispose();
    }

    [Fact]
    public void DisposeDeletesTheFile() {
        var scratch = new ScratchFile(TempFileOnly());
        scratch.CreateBuffer().Write(new byte[10_000]);
        AssertInUse();
        scratch.Dispose();
        Assert.Empty(Files());
    }

    [Fact]
    public void ADocumentThatIsNeverDisposedLosesItsFileWithItsMemory() {
        AbandonDocument();
        for (var attempt = 0; attempt < 10 && Files().Length > 0; attempt++) {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        Assert.Empty(Files());
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    void AbandonDocument() {
        DocumentWithContents();
        AssertInUse();
    }

    [Fact]
    public void ALoadThatFailsLeavesNoFile() {
        var used = false;
        IRandomAccessStreamCache UsedCache() {
            var cache = TempFileOnly().StreamCache();
            cache.CreateBuffer().Write(new byte[10_000]);
            AssertInUse();
            used = true;
            return cache;
        }
        var damaged = Encoding.ASCII.GetBytes("%PDF-1.4\n1 0 obj\n<<");

        Assert.ThrowsAny<IOException>(() => Loader.LoadPDF(damaged, "", null!, null!, UsedCache));
        Assert.True(used);
        Assert.Empty(Files());
    }

    [Fact]
    public void ASaveThatFailsLeavesNoFile() {
        var error = Assert.Throws<IOException>(() => {
            using var document = DocumentWithContents();
            AssertInUse();
            document.Save(new FullStream());
        });
        Assert.Equal("The disk is full.", error.Message);
        Assert.Empty(Files());
    }

    [Fact]
    public void AMergeThatFailsLeavesNoFile() {
        byte[] source;
        using (var document = DocumentWithContents())
        using (var saved = new MemoryStream()) {
            document.Save(saved);
            source = saved.ToArray();
        }
        var target = new FullStream(AssertInUse);
        var merger = new PDFMergerUtility { DestinationStream = target };
        merger.AddSource(new RandomAccessReadBuffer(source));

        var error =
            Assert.Throws<IOException>(() => merger.MergeDocuments(TempFileOnly().StreamCache));
        Assert.Equal("The disk is full.", error.Message);
        Assert.Empty(Files());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AProcessThatEndsWithoutDisposingLeavesNoFile(bool exits) {
        var start = new ProcessStartInfo(
            Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet"
        ) {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
        };
        start.ArgumentList.Add(typeof(ScratchFileTests).Assembly.Location);
        start.Environment[ChildFolder] = folder.FullName;
        start.Environment[ChildExits] = exits ? "1" : "0";
        using var child = Process.Start(start)!;
        try {
            Assert.Equal("written", child.StandardOutput.ReadLine());
            AssertInUse();
            if (exits) {
                child.StandardInput.WriteLine();
            } else {
                child.Kill();
            }
            Assert.True(child.WaitForExit(30_000));
        } finally {
            if (!child.HasExited) {
                child.Kill();
                child.WaitForExit();
            }
        }
        Assert.Equal(exits, child.ExitCode == 0);
        Assert.Empty(Files());
    }

    /// <summary>The child process of the test above, which runs this assembly.</summary>
    [ModuleInitializer]
    internal static void RunAsChild() {
        if (Environment.GetEnvironmentVariable(ChildFolder) is not { } path) {
            return;
        }
        var document = DocumentWithContents(new FileInfo(path));
        Console.Out.WriteLine("written");
        Console.Out.Flush();
        Console.In.ReadLine();
        GC.KeepAlive(document);
        Environment.Exit(Environment.GetEnvironmentVariable(ChildExits) == "1" ? 0 : 1);
    }

    PDDocument DocumentWithContents() => DocumentWithContents(new FileInfo(folder.FullName));

    static PDDocument DocumentWithContents(FileInfo folder) {
        var document =
            new PDDocument(MemoryUsageSetting.SetupTempFileOnly().SetTempDir(folder).StreamCache);
        var contents = new byte[100_000];
        new Random(69).NextBytes(contents);
        var page = new PDPage();
        page.SetContents(new PDStream(document, new MemoryStream(contents)));
        document.AddPage(page);
        return document;
    }

    MemoryUsageSetting TempFileOnly() =>
        MemoryUsageSetting.SetupTempFileOnly().SetTempDir(new FileInfo(folder.FullName));

    string[] Files() => Directory.GetFiles(folder.FullName);

    // On Unix, the file has no name while it is in use.
    void AssertInUse() => Assert.Equal(OperatingSystem.IsWindows() ? 1 : 0, Files().Length);

    /// <summary>Fails after 50,000 bytes.</summary>
    sealed class FullStream(Action? beforeFailing = null) : MemoryStream {
        public override void Write(byte[] buffer, int offset, int count) {
            Fail(count);
            base.Write(buffer, offset, count);
        }

        public override void WriteByte(byte value) {
            Fail(1);
            base.WriteByte(value);
        }

        void Fail(int count) {
            if (Length + count > 50_000) {
                beforeFailing?.Invoke();
                throw new IOException("The disk is full.");
            }
        }
    }
}
