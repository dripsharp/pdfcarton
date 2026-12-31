// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Parser;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// A malformed file gives an IOException, and is closed: it can be deleted straight afterwards.
/// </summary>
public sealed class MalformedFileExceptionTests : IDisposable {
    const string Catalog = "<</Type/Catalog/Pages 2 0 R>>";
    const string Pages = "<</Type/Pages/Kids[3 0 R]/Count 1>>";
    const string Page = "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>";

    readonly FileInfo file =
        new(Path.Combine(Path.GetTempPath(), $"pdfcarton-malformed-{Guid.NewGuid():N}.pdf"));

    public void Dispose() => file.Delete();

    /// <summary>The entries of a cross-reference stream, and its data.</summary>
    public static TheoryData<string, byte[]> BadXrefStreams => new() {
        { "/Size 10/Index[-5 10]/W[1 1 1]", [1, 9, 0, 1, 20, 0] },
        { "/Size 10/Index[10000000000 1]/W[1 1 1]", [1, 9, 0] },
        { "/Size 10/Index[281474976710657 1]/W[1 1 1]", [1, 9, 0] },
        // The generation.
        { "/Size 10/W[1 1 4]", [1, 9, 255, 255, 255, 255] },
        { "/Size 10/W[1 1 4]", [1, 9, 0, 1, 0, 0] },
        { "/Size 10/W[1 1 8]", [1, 9, 0, 0, 0, 1, 0, 0, 0, 0] },
        // The lengths add up to -1, and to 1.
        { "/Size 10/W[1 2147483647 2147483647]", [1, 9, 0] },
        { "/Size 10/W[2147483647 2147483647 3]", [1, 9, 0] },
        // The offset, and the number of an object stream.
        { "/Size 10/W[1 8 1]", [1, 0x80, 0, 0, 0, 0, 0, 0, 0, 0] },
        {
            "/Size 10/Index[1 2]/W[1 8 1]",
            [2, 0x80, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0x80, 0, 0, 0, 0, 0, 0, 0, 0]
        },
        { "/Size 10/W[1 8 1]", [2, 0, 1, 0, 0, 0, 0, 0, 1, 0] },
    };

    [Theory]
    [MemberData(nameof(BadXrefStreams))]
    public void ABadXrefStreamGivesAnIOException(string entries, byte[] data) {
        // Without a catalog, a search for the objects does not help either.
        Write(WithXrefStream("null", entries, data));

        Assert.Throws<IOException>(() => Loader.LoadPDF(file));

        AssertCanBeDeleted();
    }

    [Theory]
    [MemberData(nameof(BadXrefStreams))]
    public void AStrictParserDoesNotAcceptABadXrefStream(string entries, byte[] data) {
        Write(WithXrefStream(Catalog, entries, data));

        using (var source = new RandomAccessReadBufferedFile(file)) {
            Assert.Throws<IOException>(() => new PDFParser(source).Parse(false));
        }

        AssertCanBeDeleted();
    }

    // As for all other damage to a cross-reference stream.
    [Theory]
    [MemberData(nameof(BadXrefStreams))]
    public void ALenientParserSearchesForTheObjectsInstead(string entries, byte[] data) {
        Write(WithXrefStream(Catalog, entries, data));

        using (var document = Loader.LoadPDF(file)) {
            Assert.Equal(9, Assert.Single(document.Pages).MediaBox.Width);
        }

        AssertCanBeDeleted();
    }

    [Theory]
    [MemberData(nameof(BadXrefStreams))]
    public void PreflightReportsABadXrefStream(string entries, byte[] data) {
        using var source = new RandomAccessReadBuffer(WithXrefStream(Catalog, entries, data));

        var thrown =
            Assert.Throws<SyntaxValidationException>(() => new PreflightParser(source).Parse());

        Assert.False(thrown.Result.IsValid);
    }

    [Fact]
    public void ABadXrefStreamInAnFdfFileGivesAnIOException() {
        var pdf = WithXrefStream("null", "/Size 10/Index[-5 10]/W[1 1 1]", [1, 9, 0]);
        Write([.. Bytes("%FDF-1.2\n"), .. pdf.AsSpan(9)]);

        Assert.Throws<IOException>(() => Loader.LoadFDF(file));

        AssertCanBeDeleted();
    }

    [Theory]
    [InlineData("[1 2]")]
    [InlineData("[4 0 R(b)]")]
    public void SavingAnIncrementWithABadIdGivesAnIOException(string id) {
        Write(WithTable(Catalog, $"/ID{id}"));
        using var output = new MemoryStream();

        using (var document = Loader.LoadPDF(file)) {
            Assert.Throws<IOException>(() => document.SaveIncremental(output));
        }

        Assert.Equal(0, output.Length);
        AssertCanBeDeleted();
    }

    // Object 1 is the catalog. A key has 16 bits for the generation, and 48 for the number.
    [Theory]
    [InlineData("1 65536 R")]
    [InlineData("1 4294967296 R")]
    [InlineData("281474976710657 0 R")]
    [InlineData("99999999999999999999 0 R")]
    public void AReferenceThatNoObjectCanHaveIsNull(string reference) {
        Write(WithTable($"<</Type/Catalog/Pages 2 0 R/A {reference}/B[7 {reference} 8]>>"));

        using var document = Loader.LoadPDF(file);

        var catalog = document.DocumentCatalog.COSObject;
        Assert.Null(catalog.GetDictionaryObject(COSName.A));
        var array = catalog.GetCOSArray(COSName.B);
        Assert.Equal(3, array.Count);
        Assert.Null(array.GetObject(1));
        Assert.Equal(8, array.GetInt(2));
    }

    [Theory]
    [InlineData(1, 65536)]
    [InlineData(1L << 48, 0)]
    [InlineData((1L << 48) + 1, 0)]
    public void AKeyDoesNotDropPartOfItsNumbers(long number, int generation) =>
        Assert.Throws<ArgumentException>(() => new COSObjectKey(number, generation));

    // An entry in a table is one line, so that the others can still be used.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ATableEntryThatNoObjectCanHaveIsSkipped(bool lenient) {
        Write(
            WithTable(
                Catalog,
                moreEntries: "1 1\n0000000009 65536 n \n10000000000 1\n0000000009 00000 n \n"
            )
        );

        using var source = new RandomAccessReadBufferedFile(file);
        using var document = new PDFParser(source).Parse(lenient);

        Assert.Equal(1, document.NumberOfPages);
        Assert.Equal(3, document.Document.HighestXRefObjectNumber);
    }

    [Fact]
    public void AnErrorInASecurityHandlerOfTheHostIsWrapped() {
        var error = new InvalidOperationException("no key");

        var thrown = Assert.Throws<IOException>(() => LoadWithHandlerThatThrows(error));

        Assert.Same(error, thrown.InnerException);
        AssertCanBeDeleted();
    }

    [Theory]
    [InlineData(typeof(OutOfMemoryException))]
    [InlineData(typeof(InsufficientExecutionStackException))]
    public void AnErrorOfTheProcessIsNotWrappedButClosesTheFile(Type type) {
        var error = (Exception)Activator.CreateInstance(type)!;

        Assert.Same(error, Assert.Throws(type, () => LoadWithHandlerThatThrows(error)));

        AssertCanBeDeleted();
    }

    [Fact]
    public void AnErrorAfterParsingIsWrappedAndClosesTheStreamCache() {
        var cache = new StreamCache();
        using var source = new RandomAccessReadBuffer(WithTable(Catalog));

        var thrown = Assert.Throws<IOException>(() => new FailingParser(source, cache).Parse());

        Assert.IsType<InvalidCastException>(thrown.InnerException);
        Assert.True(cache.IsClosed);
        // It belongs to the caller.
        Assert.False(source.IsClosed);
    }

    PDDocument LoadWithHandlerThatThrows(Exception error) {
        ThrowingHandler.Register();
        ThrowingHandler.Error = error;
        Write(WithTable(Catalog, $"/Encrypt<</Filter/{ThrowingHandler.Name}/V 1>>/ID[(a)(b)]"));
        return Loader.LoadPDF(file);
    }

    void Write(byte[] data) => File.WriteAllBytes(file.FullName, data);

    void AssertCanBeDeleted() {
        // Linux would delete an open file, but does not open it again for one user alone.
        using (file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
        file.Delete();
        Assert.False(File.Exists(file.FullName));
    }

    static byte[] WithTable(string catalog, string trailer = "", string moreEntries = "") {
        var (pdf, offsets) = Objects(catalog);
        return [
            .. pdf,
            .. Bytes(
                "xref\n0 4\n0000000000 65535 f \n"
                    + string.Concat(offsets.Select(offset => $"{offset:D10} 00000 n \n"))
                    + $"{moreEntries}trailer\n<</Size 4/Root 1 0 R{trailer}>>\nstartxref\n{pdf.Length}\n%%EOF"
            ),
        ];
    }

    static byte[] WithXrefStream(string catalog, string entries, byte[] data) {
        var (pdf, _) = Objects(catalog);
        return [
            .. pdf,
            .. Bytes("9 0 obj\n"),
            .. AttackFileTests.Stream($"/Type/XRef/Root 1 0 R{entries}", data),
            .. Bytes($"\nendobj\nstartxref\n{pdf.Length}\n%%EOF"),
        ];
    }

    static (byte[] Pdf, List<int> Offsets) Objects(string catalog) {
        var pdf = "%PDF-1.7\n";
        var offsets = new List<int>();
        foreach (var body in (string[])[catalog, Pages, Page]) {
            offsets.Add(pdf.Length);
            pdf += $"{offsets.Count} 0 obj\n{body}\nendobj\n";
        }
        return (Bytes(pdf), offsets);
    }

    sealed class FailingParser(IRandomAccessRead source, StreamCache cache)
        : PDFParser(source, "", null, null, () => cache) {
        protected internal override PDDocument CreateDocument() => throw new InvalidCastException();
    }

    sealed class StreamCache : IRandomAccessStreamCache {
        internal bool IsClosed { get; private set; }

        public IRandomAccess CreateBuffer() => throw new NotSupportedException();

        public void Dispose() => IsClosed = true;
    }

    sealed class ThrowingPolicy : ProtectionPolicy { }

    sealed class ThrowingHandler : SecurityHandler<ThrowingPolicy> {
        internal const string Name = "MalformedFileExceptionTests";

        static bool isRegistered;

        internal static Exception? Error { get; set; }

        internal static void Register() {
            if (!isRegistered) {
                SecurityHandlerFactory.Instance.RegisterHandler(
                    Name,
                    typeof(ThrowingHandler),
                    typeof(ThrowingPolicy)
                );
                isRegistered = true;
            }
        }

        public ThrowingHandler() { }

        public override void PrepareDocumentForEncryption(PDDocument doc) { }

        public override void PrepareForDecryption(
            PDEncryption encryption,
            COSArray documentIDArray,
            DecryptionMaterial decryptionMaterial
        ) => throw Error!;
    }
}
