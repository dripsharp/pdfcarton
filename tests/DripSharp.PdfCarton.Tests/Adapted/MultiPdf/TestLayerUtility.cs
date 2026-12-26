// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;

namespace DripSharp.PdfCarton.MultiPdf;

public class TestLayerUtility {
    static readonly JavaFile TESTRESULTSDIR;

    internal static void SetUp() {
        Support.Mkdirs(TESTRESULTSDIR);
    }

    internal virtual void TestLayerImport() {
        var mainPDF = CreateMainPDF();
        var overlay1 = CreateOverlay1();
        var targetFile = JavaCompat.NewJavaFile(
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "text-with-form-overlay.pdf")
        );
        using (var targetDoc = Loader.LoadPDF(mainPDF))
        using (var overlay1Doc = Loader.LoadPDF(overlay1)) {
            JavaAssertions.Equal(1.4F, targetDoc.Version, null);
            var layerUtil = new LayerUtility(targetDoc);
            var form = layerUtil.ImportPageAsForm(overlay1Doc, 0);
            var targetPage = targetDoc.GetPage(0);
            layerUtil.WrapInSaveRestore(targetPage);
            var at = DrawingHelpers.Identity();
            layerUtil.AppendFormAsLayer(targetPage, form, at, "overlay");
            JavaAssertions.Equal(1.5F, targetDoc.Version, null);
            targetDoc.Save(
                Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(targetFile)),
                CompressParameters.NoCompression
            );
            JavaAssertions.Equal(1.5F, targetDoc.Version, null);
        }

        using (var doc = Loader.LoadPDF(targetFile)) {
            var catalog = doc.DocumentCatalog;
            JavaAssertions.Equal(1.5F, doc.Version, null);
            var page = doc.GetPage(0);
            var ocg =
                (PDOptionalContentGroup)page.Resources.GetProperties(COSName.GetPDFName("oc1"));
            JavaAssertions.NotNull(ocg, null);
            JavaAssertions.Equal("overlay", ocg.Name, null);
            var ocgs = catalog.OCProperties;
            var overlay = ocgs.GetGroup("overlay");
            JavaAssertions.Equal(ocg.Name, overlay.Name, null);
            new LayerUtility(doc).ImportPageAsForm(doc, 0);
        }
    }

    JavaFile CreateMainPDF() {
        var targetFile =
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "text-doc.pdf"));
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var resources = page.Resources;
            if (resources == null) {
                resources = new PDResources();
                page.Resources = resources;
            }
            var text = new string[] {
                "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Integer fermentum lacus in eros",
                "condimentum eget tristique risus viverra. Sed ac sem et lectus ultrices placerat. Nam",
                "fringilla tincidunt nulla id euismod. Vivamus eget mauris dui. Mauris luctus ullamcorper",
                "leo, et laoreet diam suscipit et. Nulla viverra commodo sagittis. Integer vitae rhoncus velit.",
                "Mauris porttitor ipsum in est sagittis non luctus purus molestie. Sed placerat aliquet",
                "vulputate.",
            };
            using (var contentStream = new PDPageContentStream(
                doc,
                page,
                PDPageContentStream.AppendMode.Overwrite,
                false
            )) {
                PDFont font = new PDType1Font(Standard14Fonts.FontName.HelveticaBold);
                contentStream.BeginText();
                contentStream.NewLineAtOffset(50, 720);
                contentStream.SetFont(font, 14);
                contentStream.ShowText(
                    Support.TestPath("pdfbox", "Simple test document with text.")
                );
                contentStream.EndText();
                font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
                contentStream.BeginText();
                int fontSize = 12;
                contentStream.SetFont(font, fontSize);
                contentStream.NewLineAtOffset(50, 700);
                foreach (var line in text) {
                    contentStream.NewLineAtOffset(0, -fontSize * 1.2F);
                    contentStream.ShowText(Support.TestPath("pdfbox", line));
                }
                contentStream.EndText();
            }
            doc.Save(
                Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(targetFile)),
                CompressParameters.NoCompression
            );
        }
        return targetFile;
    }

    JavaFile CreateOverlay1() {
        var targetFile =
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "overlay1.pdf"));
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
                PDFont font = new PDType1Font(Standard14Fonts.FontName.HelveticaBold);
                contentStream.SetNonStrokingColor((RgbColor)SKColors.LightGray);
                contentStream.BeginText();
                float fontSize = 96;
                contentStream.SetFont(font, fontSize);
                string text = "OVERLAY";
                var crop = page.CropBox;
                var cx = crop.Width / 2.0F;
                var cy = crop.Height / 2.0F;
                var transform = new Matrix();
                transform.Translate(cx, cy);
                transform.Rotate(JavaCompat.ToRadians(45));
                transform.Translate(-190, 0);
                contentStream.SetTextMatrix(transform);
                contentStream.ShowText(Support.TestPath("pdfbox", text));
                contentStream.EndText();
            }
            doc.Save(Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(targetFile)));
        }
        return targetFile;
    }

    [Xunit.Fact]
    public void __Upstream_3665586276_399ccdae18e81742() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestLayerImport();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static TestLayerUtility() {
        TESTRESULTSDIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
