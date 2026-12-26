// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Util.Autodetect;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDFontTest {
    static readonly JavaFile OUT_DIR;

    internal static void SetUp() {
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void TestPDFBox988() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    typeof(PDFontTest),
                    Support.TestPath("pdfbox", "F001u_3_7j.pdf")
                )
            )
        )) {
            var renderer = new PDFRenderer(doc);
            renderer.RenderImage(0);
        }
    }

    internal virtual void TestPDFBOX5486() {
        using (var doc = new PDDocument()) {
            var ttf = PDTrueTypeFont.Load(
                doc,
                Support.ResourceStream(
                    typeof(PDFontTest),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                    )
                ),
                WinAnsiEncoding.Instance
            );
            JavaAssertions.True(ttf.HasGlyph("A"), null);
            ttf.GetPath("A");
        }
    }

    internal virtual void TestPDFBox3747() {
        var file = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "c:/windows/fonts"),
            Support.TestPath("pdfbox", "calibri.ttf")
        );
        JavaAssertions.AssumeTrue(File.Exists(file.FullName), "testPDFBox3747 skipped");
        var baos = new JavaByteArrayOutputStream();
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            PDFont font = PDType0Font.Load(doc, file);
            using (var cs = new PDPageContentStream(doc, page)) {
                cs.BeginText();
                cs.SetFont(font, 10);
                cs.ShowText("PDFBOX-3747");
                cs.EndText();
            }
            doc.Save(baos);
        }

        using (var doc = Loader.LoadPDF(baos.ToArray())) {
            var stripper = new PDFTextStripper();
            var text = stripper.GetText(doc);
            JavaAssertions.Equal("PDFBOX-3747", JavaCompat.StringTrim(text), null);
        }
    }

    internal virtual void TestPDFBox3826() {
        var url = Support.ResourceUri(
            typeof(PDFont),
            Support.TestPath(
                "pdfbox",
                "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
            )
        );
        var fontFile = JavaCompat.NewJavaFile(url);
        using (var ttf1 = new TTFParser().Parse(new RandomAccessReadBufferedFile(fontFile))) {
            TestPDFBox3826checkFonts(TestPDFBox3826createDoc(ttf1), fontFile);
        }

        using (var ttf2 = new TTFParser().Parse(new RandomAccessReadBufferedFile(fontFile))) {
            TestPDFBox3826checkFonts(TestPDFBox3826createDoc(ttf2), fontFile);
        }
    }

    internal virtual void TestPDFBOX4115() {
        var fontFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/fonts"),
            Support.TestPath("pdfbox", "n019003l.pfb")
        );
        var outputFile =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "FontType1.pdf"));
        string text = "\u00E4\u00F6\u00FC\u00C4\u00D6\u00DC";
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            using (var contentStream = new PDPageContentStream(doc, page))
            using (var @is = JavaCompat.OpenFileInput(fontFile)) {
                var font = new PDType1Font(doc, @is, WinAnsiEncoding.Instance);
                contentStream.BeginText();
                contentStream.SetFont(font, 10);
                contentStream.NewLineAtOffset(10, 700);
                contentStream.ShowText(Support.TestPath("pdfbox", text));
                contentStream.EndText();
            }
            doc.AddPage(page);
            doc.Save(outputFile);
        }

        using (var doc = Loader.LoadPDF(outputFile)) {
            var font = (PDType1Font)doc.GetPage(0).Resources.GetFont(COSName.GetPDFName("F1"));
            JavaAssertions.Equal(WinAnsiEncoding.Instance, font.Encoding, null);
            foreach (var c in text.ToCharArray()) {
                var name = font.Encoding.GetName((int)c);
                JavaAssertions.Equal("dieresis", name.Substring(1), null);
                JavaAssertions.False(
                    font.GetPath(Support.TestPath("pdfbox", name)).Bounds.IsEmpty,
                    null
                );
            }
            var stripper = new PDFTextStripper();
            JavaAssertions.Equal(text, JavaCompat.StringTrim(stripper.GetText(doc)), null);
        }
    }

    internal virtual void TestPDFox4318() {
        var helveticaBold = new PDType1Font(Standard14Fonts.FontName.HelveticaBold);
        JavaAssertions.Throws<ArgumentException>(
            () => helveticaBold.Encode("\u0080"),
            "should have thrown IllegalArgumentException"
        );
        helveticaBold.Encode("\u20AC");
        JavaAssertions.Throws<ArgumentException>(
            () => helveticaBold.Encode("\u0080"),
            "should have thrown IllegalArgumentException"
        );
    }

    internal virtual void TestFullEmbeddingTTC() {
        var fff = new FontFileFinder();
        TrueTypeCollection ttc = null;
        foreach (var uri in fff.Find()) {
            if (JavaCompat
                .UriPath(uri)
                .EndsWith(Support.TestPath("pdfbox", ".ttc"), StringComparison.Ordinal)
            ) {
                var file = JavaCompat.NewJavaFile(uri);
                JavaCompat.@out.WriteLine(
                    Support.TestPath(
                        "pdfbox",
                        $"TrueType collection file: {JavaCompat.StringValueOf(file)}"
                    )
                );
                ttc = new TrueTypeCollection(file);
                break;
            }
        }
        JavaAssertions.AssumeTrue(
            ttc != null,
            Support.TestPath("pdfbox", "testFullEmbeddingTTC skipped, no .ttc files available")
        );
        IList<string> names = new List<string>();
        ttc.ProcessAllFonts((ttf) => {
            JavaCompat.@out.WriteLine(
                Support.TestPath("pdfbox", $"TrueType font in collection: {ttf.Name}")
            );
            names.Add(ttf.Name);
        });
        var ttf = ttc.GetFontByName(Support.TestPath("pdfbox", names[0]));
        JavaCompat.@out.WriteLine(
            Support.TestPath("pdfbox", $"TrueType font used for test: {ttf.Name}")
        );
        var ex = JavaAssertions.Throws<IOException>(
            () => PDType0Font.Load(new PDDocument(), ttf, false),
            "should have thrown IOException"
        );
        JavaAssertions.Equal(
            "Full embedding of TrueType font collections not supported",
            ex.Message,
            null
        );
    }

    internal virtual void TestPDFox5048() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(
                        Support.TestPath(
                            "pdfbox",
                            "https://issues.apache.org/jira/secure/attachment/13017227/stringwidth.pdf"
                        )
                    )
                )
            )
        )) {
            var page = doc.GetPage(0);
            var font = page.Resources.GetFont(COSName.GetPDFName("F70"));
            JavaAssertions.True(font.IsDamaged, null);
            JavaAssertions.Equal((float)0, font.GetHeight(0), null);
            JavaAssertions.Equal((float)0, font.GetStringWidth("Pa"), null);
        }
    }

    void TestPDFBox3826checkFonts(byte[] byteArray, JavaFile fontFile) {
        using (var doc = Loader.LoadPDF(byteArray)) {
            var page2 = doc.GetPage(0);
            var fontF1 = (PDType0Font)page2.Resources.GetFont(COSName.GetPDFName("F1"));
            JavaAssertions.True(fontF1.Name.Contains("+"), null);
            JavaAssertions.True(
                fontFile.Length > fontF1.FontDescriptor.FontFile2.ToByteArray().Length,
                null
            );
            var fontF2 = (PDType0Font)page2.Resources.GetFont(COSName.GetPDFName("F2"));
            JavaAssertions.False(fontF2.Name.Contains("+"), null);
            JavaAssertions.Equal(
                fontFile.Length,
                (long)fontF2.FontDescriptor.FontFile2.ToByteArray().Length,
                null
            );
            var fontF3 = (PDTrueTypeFont)page2.Resources.GetFont(COSName.GetPDFName("F3"));
            JavaAssertions.False(fontF3.Name.Contains("+"), null);
            JavaAssertions.Equal(
                fontFile.Length,
                (long)fontF3.FontDescriptor.FontFile2.ToByteArray().Length,
                null
            );
            new PDFRenderer(doc).RenderImage(0);
            var stripper = new PDFTextStripper();
            stripper.LineSeparator = "\n";
            var text = stripper.GetText(doc);
            JavaAssertions.Equal(
                "testMultipleFontFileReuse1\ntestMultipleFontFileReuse2\ntestMultipleFontFileReuse3",
                JavaCompat.StringTrim(text),
                null
            );
        }
    }

    byte[] TestPDFBox3826createDoc(TrueTypeFont ttf) {
        var baos = new JavaByteArrayOutputStream();
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            PDFont font = PDType0Font.Load(doc, ttf, true);
            using (var cs = new PDPageContentStream(doc, page)) {
                cs.BeginText();
                cs.NewLineAtOffset(10, 700);
                cs.SetFont(font, 10);
                cs.ShowText("testMultipleFontFileReuse1");
                cs.EndText();
                font = PDType0Font.Load(doc, ttf, false);
                cs.BeginText();
                cs.NewLineAtOffset(10, 650);
                cs.SetFont(font, 10);
                cs.ShowText("testMultipleFontFileReuse2");
                cs.EndText();
                font = PDTrueTypeFont.Load(doc, ttf, WinAnsiEncoding.Instance);
                cs.BeginText();
                cs.NewLineAtOffset(10, 600);
                cs.SetFont(font, 10);
                cs.ShowText("testMultipleFontFileReuse3");
                cs.EndText();
            }
            doc.Save(baos);
        }
        return baos.ToArray();
    }

    internal virtual void TestDeleteFont() {
        var tempFontFile = JavaCompat.NewJavaFile(
            OUT_DIR,
            Support.TestPath("pdfbox", "LiberationSans-Regular.ttf")
        );
        var tempPdfFile =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "testDeleteFont.pdf"));
        string text = "Test PDFBOX-4823";
        using (var @is = Support.ResourceStream(
            typeof(PDFont),
            Support.TestPath(
                "pdfbox",
                "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
            )
        )) {
            JavaCompat.Copy(@is, JavaCompat.FileToPath(tempFontFile), new object());
        }

        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            using (var cs = new PDPageContentStream(doc, page)) {
                PDFont font = PDType0Font.Load(doc, tempFontFile);
                cs.BeginText();
                cs.SetFont(font, 50);
                cs.NewLineAtOffset(50, 700);
                cs.ShowText(Support.TestPath("pdfbox", text));
                cs.EndText();
            }
            doc.Save(tempPdfFile);
        }
        JavaCompat.DeleteIfExists(JavaCompat.FileToPath(tempFontFile));

        using (var doc = Loader.LoadPDF(tempPdfFile)) {
            var stripper = new PDFTextStripper();
            var extractedText = stripper.GetText(doc);
            JavaAssertions.Equal(text, JavaCompat.StringTrim(extractedText), null);
        }
        JavaCompat.DeleteIfExists(JavaCompat.FileToPath(tempPdfFile));
    }

    internal virtual void TestSoftHyphen() {
        string text = "- \u00AD";
        var baos = new JavaByteArrayOutputStream();
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            PDFont font1 = new PDType1Font(Standard14Fonts.FontName.Helvetica);
            PDFont font2 = PDType0Font.Load(
                doc,
                Support.ResourceStream(
                    typeof(PDFontTest),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                    )
                )
            );
            JavaAssertions.Equal(font1.GetStringWidth("-"), font1.GetStringWidth("\u00AD"), null);
            JavaAssertions.Equal(font2.GetStringWidth("-"), font2.GetStringWidth("\u00AD"), null);
            using (var cs = new PDPageContentStream(doc, page)) {
                cs.BeginText();
                cs.NewLineAtOffset(100, 500);
                cs.SetFont(font1, 10);
                cs.ShowText(Support.TestPath("pdfbox", text));
                cs.NewLineAtOffset(0, 100);
                cs.SetFont(font2, 10);
                cs.ShowText(Support.TestPath("pdfbox", text));
                cs.EndText();
            }
            doc.Save(baos);
        }

        using (var doc = Loader.LoadPDF(baos.ToArray())) {
            var stripper = new PDFTextStripper();
            stripper.LineSeparator = "\n";
            var extractedText = stripper.GetText(doc);
            JavaAssertions.Equal($"{text}\n{text}", JavaCompat.StringTrim(extractedText), null);
        }
    }

    internal virtual void TestPDFBox5484() {
        var fontFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/fonts"),
            Support.TestPath("pdfbox", "PDFBOX-5484.ttf")
        );
        var ttf = new TTFParser().Parse(new RandomAccessReadBufferedFile(fontFile));

        using (var doc = new PDDocument()) {
            var tr = PDTrueTypeFont.Load(doc, ttf, WinAnsiEncoding.Instance);
            var path1 = tr.GetPath("oslash");
            var path2 = tr.GetPath(248);
            JavaAssertions.False(PathHelpers.PathIterator(path2, default).IsDone, null);
            JavaAssertions.True(
                PathHelpers.CreateArea(path1).Equals(PathHelpers.CreateArea(path2)),
                null
            );
        }
    }

    internal virtual void PDFBOX5920Type0() {
        using (var @is = Support.ResourceStream(
            typeof(PDFontTest),
            Support.TestPath(
                "pdfbox",
                "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
            )
        ))
        using (var document = new PDDocument()) {
            PDFont font = PDType0Font.Load(document, @is, false);
            JavaAssertions.Equal(
                20064.0F,
                font.GetStringWidth(
                    Support.TestPath("pdfbox", "The quick brown fox jumps over the lazy dog.")
                ),
                null
            );
            JavaAssertions.Equal(278.0F, font.SpaceWidth, null);
        }
    }

    internal virtual void PDFBOX5920TrueType() {
        using (var @is = Support.ResourceStream(
            typeof(PDFontTest),
            Support.TestPath(
                "pdfbox",
                "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
            )
        ))
        using (var document = new PDDocument()) {
            PDFont font = PDTrueTypeFont.Load(document, @is, WinAnsiEncoding.Instance);
            JavaAssertions.Equal(
                20064.0F,
                font.GetStringWidth(
                    Support.TestPath("pdfbox", "The quick brown fox jumps over the lazy dog.")
                ),
                null
            );
            JavaAssertions.Equal(278.0F, font.SpaceWidth, null);
        }
    }

    internal virtual void TestSymbol() {
        var baos = new JavaByteArrayOutputStream();
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            using (var contentStream = new PDPageContentStream(doc, page)) {
                var font = new PDType1Font(Standard14Fonts.FontName.Symbol);
                contentStream.BeginText();
                contentStream.SetFont(font, 10);
                contentStream.NewLineAtOffset(10, 700);
                contentStream.ShowText("\u0391 \u2126");
                contentStream.EndText();
            }
            doc.AddPage(page);
            doc.Save(baos);
        }

        using (var doc = Loader.LoadPDF(baos.ToArray())) {
            var stripper = new PDFTextStripper();
            var text = stripper.GetText(doc);
            JavaAssertions.Equal("\u0391 \u2126", JavaCompat.StringTrim(text), null);
        }
    }

    internal virtual void TestPDFBox6172() {
        using (var document = new PDDocument()) {
            var @is = JavaCompat.OpenFileInput(
                Support.TestPath("pdfbox", "target/fonts/NotoSansSC-Regular.otf")
            );
            var otf = new OTFParser().Parse(new RandomAccessReadBuffer(@is));
            Exception t = JavaAssertions.Throws<InvalidOperationException>(
                () => PDType0Font.Load(document, otf, false),
                "should have thrown IllegalStateException"
            );
            JavaAssertions.Equal(
                "CID and GID not identical: CID 628 != GID 372, use a ttf font instead",
                t.Message,
                null
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_2538372611_4870cab1b981e512() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            PDFBOX5920TrueType();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0838060539_385c3e29efe99fbc() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            PDFBOX5920Type0();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3197651660_f5c9a6be4ff958c9() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestDeleteFont();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2394908653_6d59a4d3aef62d27() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestFullEmbeddingTTC();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778888844_231ccd1b1b51d58b() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBOX4115();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778921736_7564e5ae08b04642() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBOX5486();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724550418_e9b09033182f2b1f() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox3747();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724551316_211d8b93ab7c3850() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox3826();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724607238_586ad8f7e489b233() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox5484();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724634113_5575f076c86a34d1() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox6172();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0194183790_12bea62ec14140f8() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox988();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1488775503_6514523b6c26641c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFox4318();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1488802504_b4ed59fc29146e66() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFox5048();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0970998830_551120fd5747455f() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSoftHyphen();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3879694538_6030219f62df0a81() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSymbol();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static PDFontTest() {
        OUT_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
