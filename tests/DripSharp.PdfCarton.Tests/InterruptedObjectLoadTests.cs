// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.IO.Compression;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Text;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// An object is read when it is first needed. If that ends for a reason that is not in the file,
/// such as the time of the page, the object is not lost: it can be read later, and is saved.
/// </summary>
public sealed class InterruptedObjectLoadTests : IDisposable {
    // Both are in object stream 7. The font shows an A as a B, so it is seen whether it is used.
    const int FontNumber = 8;
    const int SecondNumber = 9;
    const string Font = "<</Type/Font/Subtype/Type1/BaseFont/Helvetica/Encoding<</Differences[65/B]>>>>";

    public void Dispose() {
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        PdfCartonSettings.MaxImagePixels = PdfCartonSettings.DefaultMaxImagePixels;
    }

    [Fact]
    public void ThePageAfterOneThatRanOutOfTimeHasTheFont() {
        // What is done once in a process does not count towards the page.
        using (var other = Loader.LoadPDF(File(Jbig2Data))) {
            Assert.Equal("B", TextOf(other, 2));
        }
        // Nothing before the font is near this, and the test waits for its end.
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(5);
        using var document = Loader.LoadPDF(File(Jbig2Data));

        Assert.Throws<PageLimitException>(() => new SlowBeforeTheFont().GetText(document));
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;

        AssertFontIsThere(document);
    }

    // The length of the stream is in the object stream too.
    [Theory]
    [InlineData(FontNumber)]
    [InlineData(SecondNumber)]
    [InlineData(6)]
    public void AnObjectIsReadAfterThePageThatHadNoTimeForIt(int number) {
        using var document = Loader.LoadPDF(File(Jbig2Data));
        var found = document.Document.GetObjectFromPool(new COSObjectKey(number, 0));

        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using (PageBudget.Begin()) {
            Thread.Sleep(50);
            Assert.Throws<PageLimitException>(() => found.GetObject());
            Assert.Throws<PageLimitException>(() => found.GetObject());
        }
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;

        Assert.False(found.IsDereferenced);
        Assert.NotNull(found.GetObject());
        AssertFontIsThere(document);
    }

    // 6 is a stream in the file itself, whose length is in the object stream.
    [Theory]
    [InlineData(nameof(OutOfMemoryException), FontNumber)]
    [InlineData(nameof(OutOfMemoryException), 5)]
    [InlineData(nameof(OutOfMemoryException), 6)]
    [InlineData(nameof(InsufficientExecutionStackException), FontNumber)]
    [InlineData(nameof(InsufficientExecutionStackException), 5)]
    [InlineData(nameof(InsufficientExecutionStackException), 6)]
    [InlineData(nameof(PageLimitException), FontNumber)]
    [InlineData(nameof(PageLimitException), 5)]
    [InlineData(nameof(PageLimitException), 6)]
    public void AnObjectIsReadAfterAnErrorThatIsNotInTheFile(string type, int number) {
        Exception error = type switch {
            nameof(OutOfMemoryException) => new OutOfMemoryException(),
            nameof(PageLimitException) => new PageLimitException("time"),
            _ => new InsufficientExecutionStackException(),
        };
        var source = new FailingSource(File(Compressed));
        using var document = Loader.LoadPDF(source);
        var found = document.Document.GetObjectFromPool(new COSObjectKey(number, 0));

        source.Error = error;
        Assert.Same(error, Assert.ThrowsAny<Exception>(() => found.GetObject()));
        source.Error = null;

        Assert.NotNull(found.GetObject());
        AssertFontIsThere(document);
    }

    // As before: it would be read again for every use.
    [Fact]
    public void AnObjectThatCannotBeReadIsNotReadAgain() {
        var source = new FailingSource(File(Compressed));
        using var document = Loader.LoadPDF(source);
        var found = document.Document.GetObjectFromPool(new COSObjectKey(5, 0));

        source.Error = new IOException("damaged");
        Assert.Null(found.GetObject());
        source.Error = null;

        Assert.True(found.IsDereferenced);
        Assert.Null(found.GetObject());
    }

    // The font does without a ToUnicode that it cannot read, but not on the next page. The filter
    // of that is in the object stream.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AFontThatLacksWhatThePageHadNoTimeForIsNotKept(bool isDirect) {
        const string font = "<</Type/Font/Subtype/Type1/BaseFont/Helvetica/ToUnicode 11 0 R>>";
        const string cmap =
            "1 begincodespacerange <00> <ff> endcodespacerange 1 beginbfchar <41> <0042> endbfchar";
        using var document = Loader.LoadPDF(
            File(
                Jbig2Data,
                pageFont: isDirect ? font : "12 0 R",
                second: "/ASCIIHexDecode",
                more: [
                    Stream(
                        $"/Filter {SecondNumber} 0 R",
                        Bytes(Convert.ToHexString(Bytes(cmap)) + ">")
                    ),
                    Bytes(font),
                ]
            )
        );
        var resources = document.GetPage(0).Resources;
        var name = COSName.GetPDFName("F");

        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using (PageBudget.Begin()) {
            Thread.Sleep(50);
            Assert.NotEqual("B", resources.GetFont(name).ToUnicode(65));
        }
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;

        Assert.Equal("B", resources.GetFont(name).ToUnicode(65));
        Assert.Equal("B", TextOf(document, 2));
    }

    // Not decoded again for each use, but once the limit is higher.
    [Theory]
    [InlineData(FontNumber)]
    [InlineData(SecondNumber)]
    [InlineData(6)]
    public void AnObjectOverTheDecodeLimitIsReadWhenTheLimitIsHigher(int number) {
        PdfCartonSettings.MaxDecodedStreamBytes = 1000;
        var source = new FailingSource(LargeObjectStream());
        using var document = Loader.LoadPDF(source);
        var found = document.Document.GetObjectFromPool(new COSObjectKey(number, 0));

        Assert.Null(found.GetObject());
        source.Error = new OutOfMemoryException();
        Assert.Null(found.GetObject());
        source.Error = null;

        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        Assert.NotNull(found.GetObject());
        AssertFontIsThere(document);
    }

    // It would be left out without a word.
    [Fact]
    public void AnObjectOverTheDecodeLimitIsNotSavedAsNull() {
        PdfCartonSettings.MaxDecodedStreamBytes = 1000;
        using var document = Loader.LoadPDF(LargeObjectStream());

        foreach (var parameters in SaveParameters) {
            AssertRefused(() => document.Save(new MemoryStream(), parameters));
        }
        using (var other = new PDDocument()) {
            AssertRefused(() => new PDFMergerUtility().AppendDocument(other, document));
        }

        // This only adds to the file, which still has it.
        using var saved = new MemoryStream();
        document.GetPage(0).COSObject.SetInt(COSName.Rotate, 90);
        document.GetPage(0).COSObject.IsNeedToBeUpdated = true;
        document.SaveIncremental(saved);
        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        using var again = Loader.LoadPDF(saved.ToArray());
        Assert.Equal(90, again.GetPage(0).Rotation);
        AssertFontIsThere(again);

        static void AssertRefused(Action action) => Assert.Contains(
            nameof(PdfCartonSettings.MaxDecodedStreamBytes),
            Assert.ThrowsAny<IOException>(action).Message
        );
    }

    static CompressParameters[] SaveParameters => [
        CompressParameters.DefaultCompression,
        CompressParameters.NoCompression,
    ];

    static void AssertFontIsThere(PDDocument document) {
        foreach (var parameters in SaveParameters) {
            using var saved = new MemoryStream();
            document.Save(saved, parameters);
            using var again = Loader.LoadPDF(saved.ToArray());
            Assert.Equal("B", TextOf(again, 1));
            Assert.Equal("B", TextOf(again, 2));
        }
        Assert.Equal("B", TextOf(document, 2));
        Assert.Equal("B", TextOf(document, 1));
    }

    static string TextOf(PDDocument document, int page) =>
        new PDFTextStripper { StartPage = page, EndPage = page }
            .GetText(document)
            .Trim();

    // Compresses to much less than a twentieth, which is always allowed.
    static byte[] LargeObjectStream() => File(Compressed, padding: 100_000);

    /// <summary>
    /// Two pages, 3 and 4, with the contents 5 and 6 and the same font. The length of 6 is the
    /// second object of the object stream, unless that is something else. More objects start at 11.
    /// </summary>
    static byte[] File(
        Func<byte[], (string Entries, byte[] Data)> encode,
        string pageFont = "8 0 R",
        string? second = null,
        int padding = 1,
        params byte[][] more
    ) {
        var contents = Bytes("BT /F 12 Tf 10 10 Td (A) Tj ET");
        var numbers = $"{FontNumber} 0 {SecondNumber} {Font.Length + padding} ";
        var (filter, data) = encode(
            Bytes($"{numbers}{Font}{new string(' ', padding)}{second ?? $"{contents.Length}"} ")
        );
        byte[] Page(int contents) => Bytes(
            $"<</Type/Page/Parent 2 0 R/MediaBox[0 0 99 99]/Contents {contents} 0 R/Resources<</Font<</F {pageFont}>>>>>>"
        );
        byte[][] objects = [
            Bytes("<</Type/Catalog/Pages 2 0 R>>"),
            Bytes("<</Type/Pages/Kids[3 0 R 4 0 R]/Count 2>>"),
            Page(5),
            Page(6),
            Stream("", contents),
            second != null
                ? Stream("", contents)
                : [
                    .. Bytes($"<</Length {SecondNumber} 0 R>>\nstream\n"),
                    .. contents,
                    .. Bytes("\nendstream"),
                ],
            Stream($"/Type/ObjStm/N 2/First {numbers.Length}{filter}", data),
        ];
        using var pdf = new MemoryStream();
        using var rows = new MemoryStream();
        void Row(int type, long value, int index) {
            var row = new byte[6];
            row[0] = (byte)type;
            BinaryPrimitives.WriteInt32BigEndian(row.AsSpan(1), (int)value);
            row[5] = (byte)index;
            rows.Write(row);
        }
        void Write(int number, byte[] body) {
            Row(1, pdf.Position, 0);
            pdf.Write([.. Bytes($"{number} 0 obj\n"), .. body, .. Bytes("\nendobj\n")]);
        }
        pdf.Write(Bytes("%PDF-1.7\n"));
        Row(0, 0, 0);
        for (var i = 0; i < objects.Length; i++) {
            Write(i + 1, objects[i]);
        }
        Row(2, 7, 0);
        Row(2, 7, 1);
        // Not used.
        Row(0, 0, 0);
        for (var i = 0; i < more.Length; i++) {
            Write(11 + i, more[i]);
        }
        var table = pdf.Position;
        var number = 11 + more.Length;
        Row(1, table, 0);
        pdf.Write([
            .. Bytes($"{number} 0 obj\n"),
            .. Stream($"/Type/XRef/Size {number + 1}/W[1 4 1]/Root 1 0 R", rows.ToArray()),
            .. Bytes($"\nendobj\nstartxref\n{table}\n%%EOF"),
        ]);
        return pdf.ToArray();
    }

    static (string Entries, byte[] Data) Compressed(byte[] data) {
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.SmallestSize)) {
            zlib.Write(data);
        }
        return ("/Filter/FlateDecode", compressed.ToArray());
    }

    /// <summary>The data as the pixels of an image of one row, where black is 0. JBIG2 can hold a fax.</summary>
    static (string Entries, byte[] Data) Jbig2Data(byte[] data) {
        var width = 8 * data.Length;
        var size = new COSDictionary();
        size.SetInt(COSName.Columns, width);
        size.SetInt(COSName.Rows, 1);
        using var fax = new MemoryStream();
        FilterFactory.Instance
            .GetFilter(COSName.CcittfaxDecode)
            .Encode(new MemoryStream([.. data.Select(value => (byte)~value)]), fax, size);
        return (
            "/Filter/JBIG2Decode",
            [
                .. Jbig2Segment(0, 48, [], [.. BigEndian32(width, 1, 0, 0), 0, 0, 0]),
                .. Jbig2Segment(1, 38, [], [.. Jbig2Region(width, 1), 1, .. fax.ToArray()]),
            ]
        );
    }

    /// <summary>Takes all the time that is left when the page gets to its font.</summary>
    sealed class SlowBeforeTheFont : PDFTextStripper {
        protected internal override void ProcessOperator(
            Operator @operator,
            IList<COSBase> operands
        ) {
            if (@operator.Name == "Tf") {
                Thread.Sleep(PdfCartonSettings.MaxPageTime!.Value + TimeSpan.FromSeconds(0.1));
            }
            base.ProcessOperator(@operator, operands);
        }
    }

    /// <summary>A file that cannot be read while there is an error.</summary>
    sealed class FailingSource(byte[] data) : RandomAccessReadBuffer(data) {
        internal Exception? Error { get; set; }

        public override int Read() => Error == null ? base.Read() : throw Error;

        public override int Read(byte[] b, int offset, int length) =>
            Error == null ? base.Read(b, offset, length) : throw Error;

        // Not of a copy, as the base class does.
        public override RandomAccessReadView CreateView(long startPosition, long streamLength) =>
            new(this, startPosition, streamLength);
    }
}
