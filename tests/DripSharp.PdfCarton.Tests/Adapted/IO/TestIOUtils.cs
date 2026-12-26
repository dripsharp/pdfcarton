// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DripSharp.PdfCarton.IO;

public class TestIOUtils {
    internal virtual void TestPopulateBuffer() {
        var data = JavaCompat.StringGetBytes("Hello World!", Encoding.UTF8);
        var buffer = new byte[data.Length];
        var count = IOUtils.PopulateBuffer(JavaCompat.NewMemoryStream(data), buffer);
        JavaAssertions.Equal((long)12, count, null);
        buffer = new byte[(data.Length - 2)];
        Stream @in = JavaCompat.NewMemoryStream(data);
        count = IOUtils.PopulateBuffer(@in, buffer);
        JavaAssertions.Equal((long)10, count, null);
        var leftOver = IOUtils.ToByteArray(@in);
        JavaAssertions.Equal(2, leftOver.Length, null);
        buffer = new byte[(data.Length + 2)];
        @in = JavaCompat.NewMemoryStream(data);
        count = IOUtils.PopulateBuffer(@in, buffer);
        JavaAssertions.Equal((long)12, count, null);
        JavaAssertions.Equal(-1, JavaCompat.InputStreamRead(@in), null);
    }

    internal virtual void TestPopulateBufferEmpty() {
        var buffer = new byte[10];
        Stream @in = JavaCompat.NewMemoryStream(new byte[0]);
        var count = IOUtils.PopulateBuffer(@in, buffer);
        JavaAssertions.Equal((long)0, count, null);
    }

    internal virtual void TestToByteArray() {
        var data = JavaCompat.StringGetBytes("Test Data", Encoding.UTF8);
        var result = IOUtils.ToByteArray(JavaCompat.NewMemoryStream(data));
        JavaAssertions.Equal(data.Length, result.Length, null);
        JavaAssertions.Equal(
            JavaCompat.NewString(data, Encoding.UTF8),
            JavaCompat.NewString(result, Encoding.UTF8),
            null
        );
    }

    internal virtual void TestToByteArrayEmpty() {
        var result = IOUtils.ToByteArray(JavaCompat.NewMemoryStream(new byte[0]));
        JavaAssertions.Equal(0, result.Length, null);
    }

    internal virtual void TestToByteArrayLarge() {
        var data = new byte[10000];
        for (int i = 0; i < data.Length; i++) {
            data[i] = (byte)(i % 256);
        }
        var result = IOUtils.ToByteArray(JavaCompat.NewMemoryStream(data));
        JavaAssertions.Equal(data.Length, result.Length, null);
    }

    internal virtual void TestCopy() {
        var data = JavaCompat.StringGetBytes("Copy Test Content", Encoding.UTF8);
        Stream input = JavaCompat.NewMemoryStream(data);
        var output = new JavaByteArrayOutputStream();
        var copied = IOUtils.Copy(input, output);
        JavaAssertions.Equal((long)data.Length, copied, null);
        JavaAssertions.Equal(
            JavaCompat.NewString(data, Encoding.UTF8),
            Support.OutputText(output),
            null
        );
    }

    internal virtual void TestCopyEmpty() {
        Stream input = JavaCompat.NewMemoryStream(new byte[0]);
        var output = new JavaByteArrayOutputStream();
        var copied = IOUtils.Copy(input, output);
        JavaAssertions.Equal((long)0, copied, null);
        JavaAssertions.Equal(0, checked((int)output.Length), null);
    }

    internal virtual void TestCopyLarge() {
        var data = new byte[50000];
        for (int i = 0; i < data.Length; i++) {
            data[i] = (byte)(i % 256);
        }
        Stream input = JavaCompat.NewMemoryStream(data);
        var output = new JavaByteArrayOutputStream();
        var copied = IOUtils.Copy(input, output);
        JavaAssertions.Equal((long)data.Length, copied, null);
        JavaAssertions.Equal(data.Length, checked((int)output.Length), null);
    }

    internal virtual void TestCloseQuietlyNull() {
        JavaAssertions.DoesNotThrow(() => IOUtils.CloseQuietly((IDisposable)null), null);
    }

    internal virtual void TestCloseQuietly() {
        var stream = JavaCompat.NewMemoryStream(new byte[10]);
        JavaAssertions.DoesNotThrow(() => IOUtils.CloseQuietly(stream), null);
    }

    internal virtual void TestCloseQuietlySuppressesException() {
        JavaAssertions.DoesNotThrow(
            () => {
                IDisposable failingCloseable = new JavaCloseableAdapter(() => {
                    throw new IOException("Test IOException");
                });
                IOUtils.CloseQuietly(failingCloseable);
            },
            null
        );
    }

    internal virtual void TestCloseAndLogExceptionSuccess() {
        ILogger logger = NullLogger.Instance;
        var stream = JavaCompat.NewMemoryStream(new byte[10]);
        var result =
            IOUtils.CloseAndLogException(stream, logger, "testResource", (IOException)null);
        JavaAssertions.Null(result, null);
    }

    internal virtual void TestCloseAndLogExceptionCloseThrows() {
        ILogger logger = NullLogger.Instance;
        var closeException = new IOException("Close error");
        IDisposable failingCloseable = new JavaCloseableAdapter(() => {
            throw closeException;
        });
        var result = IOUtils.CloseAndLogException(
            failingCloseable,
            logger,
            "testResource",
            (IOException)null
        );
        JavaAssertions.Equal(closeException, result, null);
    }

    internal virtual void TestCloseAndLogExceptionPreservesInitialException() {
        ILogger logger = NullLogger.Instance;
        var initialException = new IOException("Initial error");
        IDisposable failingCloseable = new JavaCloseableAdapter(() => {
            throw new IOException("Close error");
        });
        var result = IOUtils.CloseAndLogException(
            failingCloseable,
            logger,
            "testResource",
            initialException
        );
        JavaAssertions.Equal(initialException, result, null);
    }

    internal virtual void TestUnmapNull() {
        JavaAssertions.DoesNotThrow(() => IOUtils.Unmap((JavaByteBuffer)null), null);
    }

    internal virtual void TestUnmapHeapBuffer() {
        var buffer = JavaByteBuffer.allocate(1024);
        JavaAssertions.DoesNotThrow(() => IOUtils.Unmap(buffer), null);
    }

    internal virtual void TestCreateMemoryOnlyStreamCache() {
        var function = IOUtils.CreateMemoryOnlyStreamCache();
        JavaAssertions.NotNull(function, null);
    }

    internal virtual void TestCreateTempFileOnlyStreamCache() {
        var function = IOUtils.CreateTempFileOnlyStreamCache();
        JavaAssertions.NotNull(function, null);
    }

    internal virtual void TestCreateProtectedTempDir() {
        var tempDir = IOUtils.CreateProtectedTempDir();
        try {
            JavaAssertions.True(JavaCompat.Exists(tempDir), "Temporary directory should exist");
            JavaAssertions.True(JavaCompat.IsDirectory(tempDir), "Path should be a directory");
            JavaAssertions.True(
                Path.GetFileName(tempDir)
                    .ToString()
                    .StartsWith("pdfbox-", StringComparison.Ordinal),
                "Directory name should start with 'pdfbox-'"
            );
        } finally {
            if (JavaCompat.Exists(tempDir)) {
                JavaCompat.DeleteIfExists(tempDir);
            }
        }
    }

    internal virtual void TestCreateProtectedTempDirPermissions() {
        var tempDir = IOUtils.CreateProtectedTempDir();
        try {
            if (Support.SupportsFileAttributeView(Support.FileStore(tempDir), "posix")) {
                var perms = Support.GetPosixFilePermissions(tempDir);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserRead), null);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserWrite), null);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherExecute), null);
            }
        } finally {
            if (JavaCompat.Exists(tempDir)) {
                JavaCompat.DeleteIfExists(tempDir);
            }
        }
    }

    internal virtual void TestCreateProtectedTempDirMultiple() {
        var tempDir1 = IOUtils.CreateProtectedTempDir();
        var tempDir2 = IOUtils.CreateProtectedTempDir();
        try {
            JavaAssertions.True(JavaCompat.Exists(tempDir1), null);
            JavaAssertions.True(JavaCompat.Exists(tempDir2), null);
            JavaAssertions.NotEqual(tempDir1, tempDir2, null);
        } finally {
            if (JavaCompat.Exists(tempDir1)) {
                JavaCompat.DeleteIfExists(tempDir1);
            }
            if (JavaCompat.Exists(tempDir2)) {
                JavaCompat.DeleteIfExists(tempDir2);
            }
        }
    }

    internal virtual void TestCreateProtectedTempFileDefaultDir() {
        var tempFile =
            IOUtils.CreateProtectedTempFile((JavaPath)null, "test", Support.TestPath("io", ".tmp"));
        try {
            JavaAssertions.True(JavaCompat.Exists(tempFile), "Temporary file should exist");
            JavaAssertions.True(JavaCompat.PathIsRegularFile(tempFile), "Path should be a file");
            JavaAssertions.True(
                Path.GetFileName(tempFile).ToString().StartsWith("test", StringComparison.Ordinal),
                "File name should start with 'test'"
            );
            JavaAssertions.True(
                Path.GetFileName(tempFile)
                    .ToString()
                    .EndsWith(Support.TestPath("io", ".tmp"), StringComparison.Ordinal),
                Support.TestPath("io", "File name should end with '.tmp'")
            );
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }

    internal virtual void TestCreateProtectedTempFileSpecifiedDir() {
        var tempDir = IOUtils.CreateProtectedTempDir();
        try {
            var tempFile =
                IOUtils.CreateProtectedTempFile(tempDir, "myfile", Support.TestPath("io", ".bin"));
            try {
                JavaAssertions.True(JavaCompat.Exists(tempFile), "Temporary file should exist");
                JavaAssertions.True(
                    JavaCompat.PathIsRegularFile(tempFile),
                    "Path should be a file"
                );
                JavaAssertions.Equal(
                    tempDir,
                    JavaCompat.PathParent(tempFile),
                    "File should be in specified directory"
                );
                JavaAssertions.True(
                    Path.GetFileName(tempFile)
                        .ToString()
                        .StartsWith("myfile", StringComparison.Ordinal),
                    "File name should start with 'myfile'"
                );
                JavaAssertions.True(
                    Path.GetFileName(tempFile)
                        .ToString()
                        .EndsWith(Support.TestPath("io", ".bin"), StringComparison.Ordinal),
                    Support.TestPath("io", "File name should end with '.bin'")
                );
            } finally {
                if (JavaCompat.Exists(tempFile)) {
                    JavaCompat.DeleteIfExists(tempFile);
                }
            }
        } finally {
            if (JavaCompat.Exists(tempDir)) {
                JavaCompat.DeleteIfExists(tempDir);
            }
        }
    }

    internal virtual void TestCreateProtectedTempFilePermissions() {
        var tempFile = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "perm",
            Support.TestPath("io", ".test")
        );
        try {
            if (Support.SupportsFileAttributeView(Support.FileStore(tempFile), "posix")) {
                var perms = Support.GetPosixFilePermissions(tempFile);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserRead), null);
                JavaAssertions.True(perms.Contains(JavaUnixFileMode.UserWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.UserExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.GroupExecute), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherRead), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherWrite), null);
                JavaAssertions.False(perms.Contains(JavaUnixFileMode.OtherExecute), null);
            }
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }

    internal virtual void TestCreateProtectedTempFileMultiple() {
        var tempFile1 = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "test1",
            Support.TestPath("io", ".tmp")
        );
        var tempFile2 = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "test1",
            Support.TestPath("io", ".tmp")
        );
        try {
            JavaAssertions.True(JavaCompat.Exists(tempFile1), null);
            JavaAssertions.True(JavaCompat.Exists(tempFile2), null);
            JavaAssertions.NotEqual(tempFile1, tempFile2, null);
        } finally {
            if (JavaCompat.Exists(tempFile1)) {
                JavaCompat.DeleteIfExists(tempFile1);
            }
            if (JavaCompat.Exists(tempFile2)) {
                JavaCompat.DeleteIfExists(tempFile2);
            }
        }
    }

    internal virtual void TestCreateProtectedTempFileNullSuffix() {
        var tempFile = IOUtils.CreateProtectedTempFile((JavaPath)null, "test", (string)null);
        try {
            JavaAssertions.True(JavaCompat.Exists(tempFile), "Temporary file should exist");
            JavaAssertions.True(JavaCompat.PathIsRegularFile(tempFile), "Path should be a file");
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }

    internal virtual void TestCreateProtectedTempFileWriteable() {
        var tempFile = IOUtils.CreateProtectedTempFile(
            (JavaPath)null,
            "writable",
            Support.TestPath("io", ".dat")
        );
        try {
            var testData = JavaCompat.StringGetBytes("Test content", Encoding.UTF8);
            Support.WriteAllBytes(tempFile, testData);
            var readData = JavaCompat.ReadAllBytes(tempFile);
            JavaAssertions.Equal(testData.Length, readData.Length, null);
            JavaAssertions.Equal(
                "Test content",
                JavaCompat.NewString(readData, Encoding.UTF8),
                null
            );
        } finally {
            if (JavaCompat.Exists(tempFile)) {
                JavaCompat.DeleteIfExists(tempFile);
            }
        }
    }

    [Xunit.Fact]
    public void __Upstream_4003882313_f4391127d310a4a7() {
        try {
            TestCloseAndLogExceptionCloseThrows();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3352401686_72a83b4d18574cb9() {
        try {
            TestCloseAndLogExceptionPreservesInitialException();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2396721383_c0bc7415dabbe92c() {
        try {
            TestCloseAndLogExceptionSuccess();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2491897691_9d8b80106727861c() {
        try {
            TestCloseQuietly();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3358288770_66e64306f3d9e923() {
        try {
            TestCloseQuietlyNull();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3529511441_0a70595b6181f22e() {
        try {
            TestCloseQuietlySuppressesException();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000197927_e9ea241370edac44() {
        try {
            TestCopy();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0003679846_6d95e4398b7f01c5() {
        try {
            TestCopyEmpty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0009788500_1b5697ce452277b5() {
        try {
            TestCopyLarge();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1668045255_cb082bd728295291() {
        try {
            TestCreateMemoryOnlyStreamCache();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1258969305_a87db13149db0bb6() {
        try {
            TestCreateProtectedTempDir();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0000489993_e8103791d77d7fc5() {
        try {
            TestCreateProtectedTempDirMultiple();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2283827691_cbaffac0453caad0() {
        try {
            TestCreateProtectedTempDirPermissions();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3560238428_73ed6f0e442f1a44() {
        try {
            TestCreateProtectedTempFileDefaultDir();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3503752416_9f1bde4e353e4abb() {
        try {
            TestCreateProtectedTempFileMultiple();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0519705224_fc6810b393fb7d3a() {
        try {
            TestCreateProtectedTempFileNullSuffix();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0269378484_94df9d1da6e7a68e() {
        try {
            TestCreateProtectedTempFilePermissions();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2067801997_a67139cdd3b36906() {
        try {
            TestCreateProtectedTempFileSpecifiedDir();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1042309353_0f1b91d54543ff14() {
        try {
            TestCreateProtectedTempFileWriteable();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1914606328_ad1d10fd7b93b952() {
        try {
            TestCreateTempFileOnlyStreamCache();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2155264764_50616d0e829ed092() {
        try {
            TestPopulateBuffer();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1890736049_49b4cdd65269cdba() {
        try {
            TestPopulateBufferEmpty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3081954820_06b64a0db61ef32a() {
        try {
            TestToByteArray();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3439317417_e03f60c562d13a25() {
        try {
            TestToByteArrayEmpty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3445426071_fc9ba39d9930386b() {
        try {
            TestToByteArrayLarge();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1550605021_f4824e70a8f0231a() {
        try {
            TestUnmapHeapBuffer();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1070576600_65e8eab50b1f5f74() {
        try {
            TestUnmapNull();
        } finally { }
    }
}
