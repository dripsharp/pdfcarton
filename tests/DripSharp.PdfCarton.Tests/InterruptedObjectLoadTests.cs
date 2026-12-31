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
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Rendering;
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

    // Each of these reads the entry after it has attached a new appearance to the annotation, and
    // most have changed its rectangle by then.
    public static TheoryData<string, string, string, string> Annotations => new() {
        { "Square", "IC", "[0 1 0]", "/C[1 0 0]" },
        { "Circle", "IC", "[0 1 0]", "/C[1 0 0]" },
        { "Polygon", "IC", "[0 1 0]", "/C[1 0 0]/Vertices[5 5 95 5 50 95]" },
        { "PolyLine", "IC", "[0 1 0]", "/C[1 0 0]/Vertices[5 5 95 5 50 95]/LE[/Circle/Circle]" },
        { "Line", "IC", "[0 1 0]", "/C[1 0 0]/L[5 5 95 95]/LE[/Circle/Circle]" },
        { "Ink", "CA", "0.5", "/C[1 0 0]/InkList[[5 5 95 5 50 95]]" },
        { "Highlight", "CA", "0.5", "/C[1 0 0]/QuadPoints[5 95 95 95 5 5 95 5]" },
        { "Underline", "CA", "0.5", "/C[1 0 0]/QuadPoints[5 95 95 95 5 5 95 5]" },
        { "StrikeOut", "CA", "0.5", "/C[1 0 0]/QuadPoints[5 95 95 95 5 5 95 5]" },
        { "Squiggly", "CA", "0.5", "/C[1 0 0]/QuadPoints[5 95 95 95 5 5 95 5]" },
        { "Caret", "C", "[0 1 0]", "" },
        { "Link", "C", "[0 1 0]", "" },
        { "Text", "C", "[0 1 0]", "/Name/Note" },
        { "Text", "CA", "0.5", "/Name/Note" },
        { "FileAttachment", "Name", "/Tag", "" },
        { "FreeText", "C", "[0 1 0]", "/DA(1 0 0 rg /Helv 12 Tf)/Contents(A)" },
        { "FreeText", "Contents", "(A)", "/DA(1 0 0 rg /Helv 12 Tf)/BE<</S/C/I 1>>" },
    };

    [Theory]
    [MemberData(nameof(Annotations))]
    public void AnAppearanceThatThePageHadNoTimeForIsMadeLater(
        string subtype,
        string key,
        string value,
        string more
    ) {
        var file = Annotated(subtype, key, value, more);
        using var expected = Loader.LoadPDF(file);
        FirstAnnotation(expected).ConstructAppearances(expected);
        using var document = Loader.LoadPDF(file);
        var annotation = FirstAnnotation(document);
        var before = annotation.COSObject.Items.ToList();

        WithoutTime(() =>
            Assert.Throws<PageLimitException>(() => annotation.ConstructAppearances(document))
        );

        Assert.Equal(before, annotation.COSObject.Items);
        Assert.Null(annotation.Appearance);
        annotation.ConstructAppearances(document);
        Assert.Equal(Description(FirstAnnotation(expected)), Description(annotation));
    }

    // The appearance that there is gets new contents, in place.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AnAppearanceThatThePageHadNoTimeToReplaceIsKept(bool isInFile) {
        var file = Annotated(
            "Square",
            "IC",
            "[0 1 0]",
            isInFile ? "/C[1 0 0]/CA 0.5/AP<</N 11 0 R>>" : "/C[1 0 0]/CA 0.5",
            Stream(
                "/Subtype/Form/BBox[0 0 7 7]/Resources<</ExtGState<</a<</ca 1>>>>>>",
                Bytes("0 0 7 7 re f")
            )
        );
        using var document = Loader.LoadPDF(file);
        var annotation = FirstAnnotation(document);
        if (!isInFile) {
            var color = annotation.COSObject.GetItem(COSName.Ic);
            annotation.COSObject.RemoveItem(COSName.Ic);
            annotation.ConstructAppearances(document);
            annotation.COSObject.SetItem(COSName.Ic, color);
        }
        // For the opacity, there would be one more state.
        annotation.COSObject.SetItem(COSName.GetPDFName("CA"), new COSFloat(0.25F));
        var before = Description(annotation);
        var stream = annotation.GetNormalAppearanceStream().COSObject;

        WithoutTime(() =>
            Assert.Throws<PageLimitException>(() => annotation.ConstructAppearances(document))
        );

        Assert.Same(stream, annotation.GetNormalAppearanceStream().COSObject);
        Assert.Equal(before, Description(annotation));
        annotation.ConstructAppearances(document);
        Assert.NotEqual(before, Description(annotation));
    }

    // The font is used without its ToUnicode, so the error does not reach the annotation.
    [Fact]
    public void AnAppearanceMadeAfterACaughtErrorIsNotKept() {
        using var document = Loader.LoadPDF(
            Annotated(
                "FreeText",
                "IC",
                "/ASCIIHexDecode",
                "/DA(/G 12 Tf)/Contents(A)",
                Stream($"/Filter {SecondNumber} 0 R", Bytes(">"))
            )
        );
        document.DocumentCatalog.COSObject.SetItem(
            COSName.AcroForm,
            Parsed("<</Fields[]/DR<</Font<</G<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>>>>>>>")
        );
        document.DocumentCatalog
            .GetAcroForm(null)
            .DefaultResources.COSObject.GetCOSDictionary(COSName.Font)
            .GetCOSDictionary(COSName.GetPDFName("G"))
            .SetItem(
                COSName.ToUnicode,
                document.Document.GetObjectFromPool(new COSObjectKey(11, 0))
            );
        var annotation = FirstAnnotation(document);

        WithoutTime(() =>
            Assert.Throws<PageLimitException>(() => annotation.ConstructAppearances(document))
        );

        Assert.Null(annotation.Appearance);
    }

    [Fact]
    public void AnAnnotationIsDrawnAndSavedAfterThePageThatHadNoTimeForIt() {
        var file = Annotated("Square", "IC", "[0 1 0]", "/C[1 0 0]");
        // What is done once in a process does not count towards the page.
        using (var other = Loader.LoadPDF(file)) {
            AssertIsDrawn(other);
        }
        // Nothing before the color is near this, and the test waits for its end.
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(5);
        var source = new FailingSource(file);
        using var document = Loader.LoadPDF(source);
        var renderer = new RendererOfSlowAnnotations(document, source);

        Assert.Throws<PageLimitException>(() => renderer.RenderImage(0));
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;

        foreach (var parameters in SaveParameters) {
            using var saved = new MemoryStream();
            document.Save(saved, parameters);
            using var again = Loader.LoadPDF(saved.ToArray());
            Assert.Null(FirstAnnotation(again).Appearance);
            AssertIsDrawn(again);
        }
        AssertIsDrawn(document);
        using var drawn = new MemoryStream();
        document.Save(drawn);
        using var last = Loader.LoadPDF(drawn.ToArray());
        Assert.NotNull(FirstAnnotation(last).Appearance);
        AssertIsDrawn(last);

        static void AssertIsDrawn(PDDocument document) {
            var image = new PDFRenderer(document).RenderImage(0);
            Assert.Equal(SkiaSharp.SKColors.Lime, image.GetPixel(50, 50));
        }
    }

    const string Widget =
        "<</Type/Annot/Subtype/Widget/FT/Tx/T(b)/V(x)/Rect[10 50 90 90]/DA(/Helv 12 Tf 0 g)>>";

    // The fields of this form are found by its widgets. What the page has no time for is, in turn, a
    // widget, the type of one, the font of its appearance and the font of its field.
    [Theory]
    [InlineData("9 0 R", Widget, "")]
    [InlineData("<</Type/Annot/Subtype 9 0 R/FT/Tx/T(b)/V(x)/Rect[10 50 90 90]>>", "/Widget", "")]
    [InlineData(
        "<</Type/Annot/Subtype/Widget/FT/Tx/T(b)/Rect[10 50 90 90]/AP<</N 11 0 R>>>>",
        "0",
        ""
    )]
    [InlineData(
        "<</Type/Annot/Subtype/Widget/FT/Tx/T(b)/V(x)/Rect[10 50 90 90]/DA(/G 12 Tf 0 g)>>",
        "0",
        "/G 8 0 R"
    )]
    public void AFormHasItsFieldsAfterThePageThatHadNoTimeForThem(
        string widget,
        string second,
        string fonts
    ) {
        const string direct = "<</Type/Annot/Subtype/Widget/FT/Tx/T(a)/V(x)/Rect[10 10 90 40]>>";
        using var document = Loader.LoadPDF(
            File(
                Jbig2Data,
                second: second,
                page: $"/Annots[{direct}{widget}]",
                catalog: $"/AcroForm<</Fields[]/NeedAppearances true/DA(/Helv 12 Tf 0 g)/DR<</Font<<{fonts}>>>>>>",
                more: Stream(
                    "/Subtype/Form/BBox[0 0 80 40]/Resources<</Font<</H 8 0 R>>>>",
                    Bytes("")
                )
            )
        );
        // The other page has the same widgets.
        document.GetPage(1).COSObject.RemoveItem(COSName.Annots);
        var catalog = document.DocumentCatalog;

        WithoutTime(() => Assert.Throws<PageLimitException>(() => catalog.AcroForm));

        Assert.Empty(catalog.GetAcroForm(null).Fields);
        Assert.True(catalog.GetAcroForm(null).NeedAppearances);
        var form = catalog.AcroForm;
        Assert.False(form.NeedAppearances);
        Assert.Equal(["a", "b"], form.Fields.Select(field => field.PartialName));
        var hasFont = form.DefaultResources.COSObject
            .GetCOSDictionary(COSName.Font)
            .ContainsKey(COSName.GetPDFName("H"));
        Assert.Equal(widget.Contains("/AP"), hasFont);
    }

    // A function keeps its samples, and a font the box of its glyphs.
    [Fact]
    public void SamplesOfAFunctionAreReadAfterThePageThatHadNoTimeForThem() {
        var source = new FailingSource(
            WithJbig2Stream(
                "/FunctionType 0/Domain[0 1]/Range[0 1]/BitsPerSample 8/Size[2]",
                [0, 255]
            )
        );
        using var document = Loader.LoadPDF(source);
        var function = PDFunction.Create(Eleventh(document));

        // The function itself checks the time before it reads them.
        source.Error = new PageLimitException("time");
        Assert.Throws<PageLimitException>(() => function.Eval([1]));
        source.Error = null;

        Assert.Equal([1F], function.Eval([1]));
    }

    [Fact]
    public void TheBoxOfAType3FontIsFoundAfterThePageThatHadNoTimeForIt() {
        using var document = Loader.LoadPDF(WithJbig2Stream("", Bytes("9 0 1 2 30 40 d1")));
        var dictionary = Parsed(
            "<</Type/Font/Subtype/Type3/FontBBox[0 0 0 0]/FontMatrix[1 0 0 1 0 0]/CharProcs<<>>/Encoding<</Differences[65/a]>>>>"
        );
        dictionary
            .GetCOSDictionary(COSName.CharProcs)
            .SetItem(COSName.GetPDFName("a"), Eleventh(document));
        var font = PDFontFactory.CreateFont(dictionary);

        WithoutTime(() => Assert.Throws<PageLimitException>(() => font.BoundingBox));

        Assert.Equal(40, font.BoundingBox.UpperRightY);
    }

    // Who copies these would copy nothing.
    [Fact]
    public void ContentsThatThePageHadNoTimeForAreNotEmpty() {
        using var document = Loader.LoadPDF(WithJbig2Stream("", Bytes("0 0 1 1 re f")));
        var stream = Eleventh(document);
        var single = document.GetPage(0);
        single.COSObject.SetItem(COSName.Contents, stream);
        var several = document.GetPage(1);
        several.COSObject.SetItem(COSName.Contents, new COSArray { stream });

        WithoutTime(() => {
            Assert.Throws<PageLimitException>(() => single.GetContents());
            Assert.Throws<PageLimitException>(() => several.GetContents());
            Assert.Throws<PageLimitException>(((COSStream)stream.GetObject()).ToTextString);
        });

        Assert.Equal("0 0 1 1 re f", ((COSStream)stream.GetObject()).ToTextString());
    }

    // A document opened by the code of a page, such as an attachment. Without a cross-reference
    // stream, its object streams are read to find what they hold.
    [Fact]
    public void ADocumentThatThePageHadNoTimeForIsNotOpenedWithoutItsObjects() {
        var file = File(Jbig2Data);
        Bytes("/Type/Lost").CopyTo(file, file.AsSpan().LastIndexOf(Bytes("/Type/XRef")));

        WithoutTime(() => Assert.Throws<PageLimitException>(() => Loader.LoadPDF(file)));

        using var document = Loader.LoadPDF(file);
        Assert.Equal("B", TextOf(document, 1));
    }

    // The table of this one says that object 4 is free, and the stream where it is.
    [Fact]
    public void ADocumentThatThePageHadNoTimeForIsNotOpenedWithoutItsHiddenObjects() {
        using var pdf = new MemoryStream();
        var offsets = new List<long>();
        void Write(byte[] body) {
            offsets.Add(pdf.Position);
            pdf.Write([.. Bytes($"{offsets.Count} 0 obj\n"), .. body, .. Bytes("\nendobj\n")]);
        }
        pdf.Write(Bytes("%PDF-1.7\n"));
        Write(Bytes("<</Type/Catalog/Pages 2 0 R/Hidden 4 0 R>>"));
        Write(Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"));
        Write(Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 99 99]>>"));
        Write(Bytes("(hidden)"));
        var row = new byte[6];
        row[0] = 1;
        BinaryPrimitives.WriteInt32BigEndian(row.AsSpan(1), (int)offsets[3]);
        var (filter, data) = Jbig2Data(row);
        Write(Stream($"/Type/XRef/Size 6/Index[4 1]/W[1 4 1]{filter}", data));
        var table = pdf.Position;
        var rows = string.Concat(
            offsets.Select((offset, i) => i == 3 ? "0000000000 00000 f \n" : $"{offset:D10} 00000 n \n")
        );
        pdf.Write(
            Bytes($"xref\n0 6\n0000000000 65535 f \n{rows}trailer\n<</Size 6/Root 1 0 R/XRefStm {offsets[4]}>>\nstartxref\n{table}\n%%EOF")
        );
        var file = pdf.ToArray();

        WithoutTime(() => Assert.Throws<PageLimitException>(() => Loader.LoadPDF(file)));

        using var document = Loader.LoadPDF(file);
        Assert.Equal(
            "hidden",
            document.DocumentCatalog.COSObject.GetString(COSName.GetPDFName("Hidden"))
        );
    }

    /// <summary>Runs this as part of a page whose time is up already.</summary>
    static void WithoutTime(Action action) {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using (PageBudget.Begin()) {
            Thread.Sleep(50);
            action();
        }
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
    }

    /// <summary>A page with this annotation, whose entry with the key is in the object stream.</summary>
    static byte[] Annotated(
        string subtype,
        string key,
        string value,
        string entries,
        params byte[][] more
    ) => File(
        Jbig2Data,
        pageFont: "<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>",
        second: value,
        page: $"/Annots[<</Type/Annot/Subtype/{subtype}/Rect[10 10 90 90]/{key} {SecondNumber} 0 R{entries}>>]",
        more: more
    );

    static PDAnnotation FirstAnnotation(PDDocument document) =>
        document.GetPage(0).Annotations.First();

    /// <summary>The entries of the annotation, with those of its appearance, and what that draws.</summary>
    static (string Contents, string Entries) Description(PDAnnotation annotation) =>
        (
            annotation.GetNormalAppearanceStream().COSObject.ToTextString(),
            annotation.COSObject.ToString()
        );

    static COSDictionary Parsed(string dictionary) =>
        (COSDictionary)new PdfParser.PDFStreamParser(Bytes(dictionary)).ParseNextToken();

    /// <summary>Its object 11 is a stream with these entries and JBIG2 data.</summary>
    static byte[] WithJbig2Stream(string entries, byte[] data) {
        var (filter, encoded) = Jbig2Data(data);
        return File(Compressed, more: Stream(entries + filter, encoded));
    }

    static COSObject Eleventh(PDDocument document) =>
        document.Document.GetObjectFromPool(new COSObjectKey(11, 0));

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
    /// The last parameters are more entries of both pages and of the catalog.
    /// </summary>
    static byte[] File(
        Func<byte[], (string Entries, byte[] Data)> encode,
        string pageFont = "8 0 R",
        string? second = null,
        int padding = 1,
        string page = "",
        string catalog = "",
        params byte[][] more
    ) {
        var contents = Bytes("BT /F 12 Tf 10 10 Td (A) Tj ET");
        var numbers = $"{FontNumber} 0 {SecondNumber} {Font.Length + padding} ";
        var (filter, data) = encode(
            Bytes($"{numbers}{Font}{new string(' ', padding)}{second ?? $"{contents.Length}"} ")
        );
        byte[] Page(int contents) => Bytes(
            $"<</Type/Page/Parent 2 0 R/MediaBox[0 0 99 99]/Contents {contents} 0 R/Resources<</Font<</F {pageFont}>>>>{page}>>"
        );
        byte[][] objects = [
            Bytes($"<</Type/Catalog/Pages 2 0 R{catalog}>>"),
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

    /// <summary>Takes all the time that is left when an annotation needs the file.</summary>
    sealed class RendererOfSlowAnnotations(PDDocument document, FailingSource source)
        : PDFRenderer(document) {
        protected internal override PageDrawer CreatePageDrawer(PageDrawerParameters parameters) =>
            new Drawer(parameters, source);

        sealed class Drawer(PageDrawerParameters parameters, FailingSource source)
            : PageDrawer(parameters) {
            public override void ShowAnnotation(PDAnnotation annotation) {
                source.Delay = PdfCartonSettings.MaxPageTime!.Value + TimeSpan.FromSeconds(0.1);
                base.ShowAnnotation(annotation);
            }
        }
    }

    /// <summary>A file that cannot be read while there is an error, and only after the delay.</summary>
    sealed class FailingSource(byte[] data) : RandomAccessReadBuffer(data) {
        internal Exception? Error { get; set; }

        internal TimeSpan Delay { get; set; }

        public override int Read() {
            BeforeRead();
            return base.Read();
        }

        public override int Read(byte[] b, int offset, int length) {
            BeforeRead();
            return base.Read(b, offset, length);
        }

        void BeforeRead() {
            if (Delay > TimeSpan.Zero) {
                Thread.Sleep(Delay);
                Delay = TimeSpan.Zero;
            }
            if (Error != null) {
                throw Error;
            }
        }

        // Not of a copy, as the base class does.
        public override RandomAccessReadView CreateView(long startPosition, long streamLength) =>
            new(this, startPosition, streamLength);
    }
}
