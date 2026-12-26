// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;

public class TestOptionalContentGroups {
    static readonly JavaFile testResultsDir;

    internal static void SetUp() {
        Support.Mkdirs(testResultsDir);
    }

    internal virtual void TestOCGGeneration() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var resources = page.Resources;
            if (resources == null) {
                resources = new PDResources();
                page.Resources = resources;
            }
            var ocprops = new PDOptionalContentProperties();
            doc.DocumentCatalog.OCProperties = ocprops;
            var background = new PDOptionalContentGroup("background");
            ocprops.AddGroup(background);
            JavaAssertions.True(ocprops.IsGroupEnabled("background"), null);
            var enabled = new PDOptionalContentGroup("enabled");
            ocprops.AddGroup(enabled);
            JavaAssertions.False(ocprops.SetGroupEnabled("enabled", true), null);
            JavaAssertions.True(ocprops.IsGroupEnabled("enabled"), null);
            var disabled = new PDOptionalContentGroup("disabled");
            ocprops.AddGroup(disabled);
            JavaAssertions.False(ocprops.SetGroupEnabled("disabled", true), null);
            JavaAssertions.True(ocprops.IsGroupEnabled("disabled"), null);
            JavaAssertions.True(ocprops.SetGroupEnabled("disabled", false), null);
            JavaAssertions.False(ocprops.IsGroupEnabled("disabled"), null);
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                false
            )) {
                PDFont font = new PDType1Font(Standard14Fonts.FontName.HelveticaBold);
                contentStream.BeginMarkedContent(COSName.Oc, background);
                contentStream.BeginText();
                contentStream.SetFont(font, 14);
                contentStream.NewLineAtOffset(80, 700);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "PDF 1.5: Optional Content Groups")
                );
                contentStream.EndText();
                font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 680);
                contentStream.ShowText(
                    Support.TestPath(
                        "pdfbox",
                        "You should see a green textline, but no red text line."
                    )
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
                contentStream.BeginMarkedContent(COSName.Oc, enabled);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Green);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 600);
                contentStream.ShowText(
                    Support.TestPath(
                        "pdfbox",
                        "This is from an enabled layer. If you see this, that's good."
                    )
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
                contentStream.BeginMarkedContent(COSName.Oc, disabled);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Red);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 500);
                contentStream.ShowText(
                    Support.TestPath(
                        "pdfbox",
                        "This is from a disabled layer. If you see this, that's NOT good!"
                    )
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
            }
            var targetFile = JavaCompat.NewJavaFile(
                testResultsDir,
                Support.TestPath("pdfbox", "ocg-generation.pdf")
            );
            doc.Save(Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(targetFile)));
        }
    }

    internal virtual void TestOCGConsumption() {
        var pdfFile = JavaCompat.NewJavaFile(
            testResultsDir,
            Support.TestPath("pdfbox", "ocg-generation.pdf")
        );
        if (!File.Exists(pdfFile.FullName)) {
            TestOCGGeneration();
        }
        using (var doc = Loader.LoadPDF(pdfFile)) {
            JavaAssertions.Equal(1.6F, doc.Version, null);
            var catalog = doc.DocumentCatalog;
            var page = doc.GetPage(0);
            var resources = page.Resources;
            var mc0 = COSName.GetPDFName("oc1");
            var ocg = (PDOptionalContentGroup)resources.GetProperties(mc0);
            JavaAssertions.NotNull(ocg, null);
            JavaAssertions.Equal("background", ocg.Name, null);
            JavaAssertions.Null(resources.GetProperties(COSName.GetPDFName("inexistent")), null);
            var ocgs = catalog.OCProperties;
            JavaAssertions.Equal(OptionalContentBaseState.On, ocgs.BaseState, null);
            ISet<string> names = new HashSet<string>(JavaCompat.AsList(ocgs.GetGroupNames()));
            JavaAssertions.Equal(3, names.Count, null);
            JavaAssertions.True(names.Contains("background"), null);
            JavaAssertions.True(ocgs.IsGroupEnabled("background"), null);
            JavaAssertions.True(ocgs.IsGroupEnabled("enabled"), null);
            JavaAssertions.False(ocgs.IsGroupEnabled("disabled"), null);
            ocgs.SetGroupEnabled("background", false);
            JavaAssertions.False(ocgs.IsGroupEnabled("background"), null);
            var background = ocgs.GetGroup("background");
            JavaAssertions.Equal(ocg.Name, background.Name, null);
            JavaAssertions.Null(ocgs.GetGroup("inexistent"), null);
            var coll = ocgs.GetOptionalContentGroups();
            JavaAssertions.Equal(3, coll.Count, null);
            var nameSet = JavaCompat.SetOfValues(
                JavaCompat.Map(JavaCompat.Stream(coll), (value0) => value0.Name)
            );
            JavaAssertions.True(nameSet.Contains("background"), null);
            JavaAssertions.True(nameSet.Contains("enabled"), null);
            JavaAssertions.True(nameSet.Contains("disabled"), null);
            var extractor = new PDFMarkedContentExtractor();
            extractor.ProcessPage(page);
            var markedContents = extractor.MarkedContents;
            JavaAssertions.Equal("OC", markedContents[0].Tag, null);
            var ocg1 = (PDOptionalContentGroup)PDPropertyList.Create(markedContents[0].Properties);
            JavaAssertions.Equal("background", ocg1.Name, null);
            JavaAssertions.Equal(
                "PDF 1.5: Optional Content GroupsYou should see a green textline, but no red text line.",
                TextPositionListToString(markedContents[0].Contents),
                null
            );
            JavaAssertions.Equal("OC", markedContents[1].Tag, null);
            var ocg2 = (PDOptionalContentGroup)PDPropertyList.Create(markedContents[1].Properties);
            JavaAssertions.Equal("enabled", ocg2.Name, null);
            JavaAssertions.Equal(
                "This is from an enabled layer. If you see this, that's good.",
                TextPositionListToString(markedContents[1].Contents),
                null
            );
            JavaAssertions.Equal("OC", markedContents[2].Tag, null);
            var ocg3 = (PDOptionalContentGroup)PDPropertyList.Create(markedContents[2].Properties);
            JavaAssertions.Equal("disabled", ocg3.Name, null);
            JavaAssertions.Equal(
                "This is from a disabled layer. If you see this, that's NOT good!",
                TextPositionListToString(markedContents[2].Contents),
                null
            );
        }
    }

    string TextPositionListToString(IList<object> contents) {
        var sb = new StringBuilder();
        foreach (var o in contents) {
            var tp = (TextPosition)o;
            sb.Append(Support.TestPath("pdfbox", tp.Unicode));
        }
        return sb.ToString();
    }

    internal virtual void TestOCGsWithSameNameCanHaveDifferentVisibility() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var resources = page.Resources;
            if (resources == null) {
                resources = new PDResources();
                page.Resources = resources;
            }
            var ocprops = new PDOptionalContentProperties();
            doc.DocumentCatalog.OCProperties = ocprops;
            var visible = new PDOptionalContentGroup("layer");
            ocprops.AddGroup(visible);
            JavaAssertions.True(ocprops.IsGroupEnabled(visible), null);
            var invisible = new PDOptionalContentGroup("layer");
            ocprops.AddGroup(invisible);
            JavaAssertions.False(ocprops.SetGroupEnabled(invisible, false), null);
            JavaAssertions.False(ocprops.IsGroupEnabled(invisible), null);
            JavaAssertions.True(ocprops.IsGroupEnabled(visible), null);
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                false
            )) {
                PDFont font = new PDType1Font(Standard14Fonts.FontName.HelveticaBold);
                contentStream.BeginMarkedContent(COSName.Oc, visible);
                contentStream.BeginText();
                contentStream.SetFont(font, 14);
                contentStream.NewLineAtOffset(80, 700);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "PDF 1.5: Optional Content Groups")
                );
                contentStream.EndText();
                font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 680);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "You should see this text, but no red text line.")
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
                contentStream.BeginMarkedContent(COSName.Oc, invisible);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Red);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 500);
                contentStream.ShowText(
                    Support.TestPath(
                        "pdfbox",
                        "This is from a disabled layer. If you see this, that's NOT good!"
                    )
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
            }
            var targetFile = JavaCompat.NewJavaFile(
                testResultsDir,
                Support.TestPath("pdfbox", "ocg-generation-same-name.pdf")
            );
            doc.Save(Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(targetFile)));
        }
    }

    internal virtual void TestOCGGenerationSameNameCanHaveSameVisibilityOff() {
        Bitmap expectedImage;
        Bitmap actualImage;
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var resources = page.Resources;
            if (resources == null) {
                resources = new PDResources();
                page.Resources = resources;
            }
            var ocprops = new PDOptionalContentProperties();
            doc.DocumentCatalog.OCProperties = ocprops;
            var background = new PDOptionalContentGroup("background");
            ocprops.AddGroup(background);
            JavaAssertions.True(ocprops.IsGroupEnabled("background"), null);
            var enabled = new PDOptionalContentGroup("science");
            ocprops.AddGroup(enabled);
            JavaAssertions.False(ocprops.SetGroupEnabled("science", true), null);
            JavaAssertions.True(ocprops.IsGroupEnabled("science"), null);
            var disabled1 = new PDOptionalContentGroup("alternative");
            ocprops.AddGroup(disabled1);
            var disabled2 = new PDOptionalContentGroup("alternative");
            ocprops.AddGroup(disabled2);
            JavaAssertions.False(ocprops.SetGroupEnabled("alternative", false), null);
            JavaAssertions.False(ocprops.IsGroupEnabled("alternative"), null);
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                false
            )) {
                PDFont font = new PDType1Font(Standard14Fonts.FontName.HelveticaBold);
                contentStream.BeginMarkedContent(COSName.Oc, background);
                contentStream.BeginText();
                contentStream.SetFont(font, 14);
                contentStream.NewLineAtOffset(80, 700);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "PDF 1.5: Optional Content Groups")
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
                font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
                contentStream.BeginMarkedContent(COSName.Oc, enabled);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Green);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 600);
                contentStream.ShowText("The earth is a sphere");
                contentStream.EndText();
                contentStream.EndMarkedContent();
                contentStream.BeginMarkedContent(COSName.Oc, disabled1);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Red);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 500);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "Alternative 1: The earth is a flat circle")
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
                contentStream.BeginMarkedContent(COSName.Oc, disabled2);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Blue);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 450);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "Alternative 2: The earth is a flat parallelogram")
                );
                contentStream.EndText();
                contentStream.EndMarkedContent();
            }
            doc.DocumentCatalog.PageMode = PageMode.UseOptionalContent;
            var targetFile = JavaCompat.NewJavaFile(
                testResultsDir,
                Support.TestPath("pdfbox", "ocg-generation-same-name-off.pdf")
            );
            doc.Save(Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(targetFile)));
        }

        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var resources = page.Resources;
            if (resources == null) {
                resources = new PDResources();
                page.Resources = resources;
            }
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                false
            )) {
                PDFont font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Red);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 500);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "Alternative 1: The earth is a flat circle")
                );
                contentStream.EndText();
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Blue);
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(80, 450);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "Alternative 2: The earth is a flat parallelogram")
                );
                contentStream.EndText();
            }
            expectedImage = new PDFRenderer(doc).RenderImage(0, 2);
            Support.WriteImage(
                expectedImage,
                "png",
                JavaCompat.NewJavaFile(
                    testResultsDir,
                    Support.TestPath("pdfbox", "ocg-generation-same-name-off-expected.png")
                )
            );
        }

        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                testResultsDir,
                Support.TestPath("pdfbox", "ocg-generation-same-name-off.pdf")
            )
        )) {
            doc.DocumentCatalog.OCProperties.SetGroupEnabled("background", false);
            doc.DocumentCatalog.OCProperties.SetGroupEnabled("science", false);
            doc.DocumentCatalog.OCProperties.SetGroupEnabled("alternative", true);
            actualImage = new PDFRenderer(doc).RenderImage(0, 2);
            Support.WriteImage(
                actualImage,
                "png",
                JavaCompat.NewJavaFile(
                    testResultsDir,
                    Support.TestPath("pdfbox", "ocg-generation-same-name-off-actual.png")
                )
            );
        }
        var expectedData = (DataBufferInt)DrawingHelpers.GetRaster(expectedImage).DataBuffer;
        var actualData = (DataBufferInt)DrawingHelpers.GetRaster(actualImage).DataBuffer;
        JavaAssertions.Equal(expectedData.Data, actualData.Data, null);
    }

    [Xunit.Fact]
    public void __Upstream_3824042426_05ceb840624b8f57() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestOCGConsumption();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0872061721_1e0a7799788ee367() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestOCGGeneration();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2991684649_e8b7323ade9fb096() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestOCGGenerationSameNameCanHaveSameVisibilityOff();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3631810588_6ad26276726376ff() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestOCGsWithSameNameCanHaveDifferentVisibility();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static TestOptionalContentGroups() {
        testResultsDir = Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
