// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.MultiPdf;

public class OverlayTest {
    static readonly JavaFile IN_DIR;

    static readonly JavaFile OUT_DIR;

    internal static void SetUp() {
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void TestRotatedOverlays() {
        TestRotatedOverlay(0);
        TestRotatedOverlay(90);
        TestRotatedOverlay(180);
        TestRotatedOverlay(270);
    }

    internal virtual void TestRotatedOverlaysMap() {
        using (var baseDocument = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                IN_DIR,
                Support.TestPath("pdfbox", "OverlayTestBaseRot0.pdf")
            )
        ))
        using (var doc = new PDDocument()) {
            for (int p = 0; p < 4; ++p) {
                doc.ImportPage(baseDocument.GetPage(0));
            }
            doc.Save(
                JavaCompat.NewJavaFile(
                    OUT_DIR,
                    Support.TestPath("pdfbox", "OverlayTestBaseRot0_4Pages.pdf")
                )
            );
        }

        using (var baseDocument = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                OUT_DIR,
                Support.TestPath("pdfbox", "OverlayTestBaseRot0_4Pages.pdf")
            )
        ))
        using (var overlay = new Overlay()) {
            IDictionary<int, string> specificPageOverlayMap = JavaCompat.NewJavaDictionary<int, string>();
            JavaAssertions.Throws<ArgumentException>(
                () => overlay.overlay(specificPageOverlayMap),
                null
            );
            specificPageOverlayMap[1] = JavaCompat.FileGetAbsolutePath(
                JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "rot0.pdf"))
            );
            specificPageOverlayMap[2] = JavaCompat.FileGetAbsolutePath(
                JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "rot90.pdf"))
            );
            specificPageOverlayMap[3] = JavaCompat.FileGetAbsolutePath(
                JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "rot180.pdf"))
            );
            specificPageOverlayMap[4] = JavaCompat.FileGetAbsolutePath(
                JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "rot270.pdf"))
            );
            overlay.SetInputPDF(baseDocument);
            using (var overlayedResultPDF = overlay.overlay(specificPageOverlayMap)) {
                var documentList = new Splitter().Split(overlayedResultPDF);
                documentList[0]
                    .Save(
                        JavaCompat.NewJavaFile(
                            OUT_DIR,
                            Support.TestPath("pdfbox", "Overlayed-with-rot0.pdf")
                        )
                    );
                documentList[1]
                    .Save(
                        JavaCompat.NewJavaFile(
                            OUT_DIR,
                            Support.TestPath("pdfbox", "Overlayed-with-rot90.pdf")
                        )
                    );
                documentList[2]
                    .Save(
                        JavaCompat.NewJavaFile(
                            OUT_DIR,
                            Support.TestPath("pdfbox", "Overlayed-with-rot180.pdf")
                        )
                    );
                documentList[3]
                    .Save(
                        JavaCompat.NewJavaFile(
                            OUT_DIR,
                            Support.TestPath("pdfbox", "Overlayed-with-rot270.pdf")
                        )
                    );
                CheckIdenticalRendering(
                    JavaCompat.NewJavaFile(
                        IN_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot0.pdf")
                    ),
                    JavaCompat.NewJavaFile(
                        OUT_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot0.pdf")
                    )
                );
                CheckIdenticalRendering(
                    JavaCompat.NewJavaFile(
                        IN_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot90.pdf")
                    ),
                    JavaCompat.NewJavaFile(
                        OUT_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot90.pdf")
                    )
                );
                CheckIdenticalRendering(
                    JavaCompat.NewJavaFile(
                        IN_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot180.pdf")
                    ),
                    JavaCompat.NewJavaFile(
                        OUT_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot180.pdf")
                    )
                );
                CheckIdenticalRendering(
                    JavaCompat.NewJavaFile(
                        IN_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot270.pdf")
                    ),
                    JavaCompat.NewJavaFile(
                        OUT_DIR,
                        Support.TestPath("pdfbox", "Overlayed-with-rot270.pdf")
                    )
                );
            }
        }
        JavaCompat.FileDelete(
            JavaCompat.NewJavaFile(
                OUT_DIR,
                Support.TestPath("pdfbox", "OverlayTestBaseRot0_4Pages.pdf")
            )
        );
    }

    internal virtual void TestOverlayOnRotatedSourcePages() {
        using (var overlay = new Overlay()) {
            overlay.InputFile = Support.TestPath(
                "pdfbox",
                $"{JavaCompat.StringValueOf(IN_DIR)}/PDFBOX-6049-Source.pdf"
            );
            overlay.DefaultOverlayFile = Support.TestPath(
                "pdfbox",
                $"{JavaCompat.StringValueOf(IN_DIR)}/PDFBOX-6049-Overlay.pdf"
            );
            overlay.SetOverlayPosition(Overlay.Position.Foreground);
            overlay.SetAdjustRotation(true);
            using (var resultDoc = overlay.overlay(JavaCompat.EmptyMap<int, string>())) {
                resultDoc.Save(
                    Support.TestPath(
                        "pdfbox",
                        $"{JavaCompat.StringValueOf(OUT_DIR)}/PDFBOX-6049-Result.pdf"
                    )
                );
            }
            CheckIdenticalRendering(
                Support.TestFile(
                    Support.TestPath(
                        "pdfbox",
                        $"{JavaCompat.StringValueOf(IN_DIR)}/PDFBOX-6049-ExpectedResult.pdf"
                    )
                ),
                JavaCompat.NewJavaFile(
                    OUT_DIR,
                    Support.TestPath("pdfbox", "PDFBOX-6049-Result.pdf")
                )
            );
            JavaCompat.FileDelete(
                JavaCompat.NewJavaFile(
                    OUT_DIR,
                    Support.TestPath("pdfbox", "PDFBOX-6049-Result.pdf")
                )
            );
        }
    }

    void TestRotatedOverlay(int rotation) {
        using (var baseDocument = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                IN_DIR,
                Support.TestPath("pdfbox", "OverlayTestBaseRot0.pdf")
            )
        ))
        using (var overlay = new Overlay()) {
            overlay.SetInputPDF(baseDocument);
            using (var overlayDocument = Loader.LoadPDF(
                JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", $"rot{rotation}.pdf"))
            )) {
                overlay.SetDefaultOverlayPDF(overlayDocument);
                using (var overlayedResultPDF =
                    overlay.overlay(JavaCompat.NewJavaDictionary<int, string>())
                ) {
                    overlayedResultPDF.Save(
                        JavaCompat.NewJavaFile(
                            OUT_DIR,
                            Support.TestPath("pdfbox", $"Overlayed-with-rot{rotation}.pdf")
                        )
                    );
                }
            }
        }
        var modelFile = JavaCompat.NewJavaFile(
            IN_DIR,
            Support.TestPath("pdfbox", $"Overlayed-with-rot{rotation}.pdf")
        );
        var resultFile = JavaCompat.NewJavaFile(
            OUT_DIR,
            Support.TestPath("pdfbox", $"Overlayed-with-rot{rotation}.pdf")
        );
        CheckIdenticalRendering(modelFile, resultFile);
    }

    void CheckIdenticalRendering(JavaFile modelFile, JavaFile resultFile) {
        using (var modelDocument = Loader.LoadPDF(modelFile))
        using (var resultDocument = Loader.LoadPDF(resultFile)) {
            JavaAssertions.Equal(modelDocument.NumberOfPages, resultDocument.NumberOfPages, null);
            for (int page = 0; page < modelDocument.NumberOfPages; ++page) {
                var modelImage = new PDFRenderer(modelDocument).RenderImage(page);
                var resultImage = new PDFRenderer(resultDocument).RenderImage(page);
                JavaAssertions.Equal(
                    DrawingHelpers.GetImageWidth(modelImage),
                    DrawingHelpers.GetImageWidth(resultImage),
                    null
                );
                JavaAssertions.Equal(
                    DrawingHelpers.GetImageHeight(modelImage),
                    DrawingHelpers.GetImageHeight(resultImage),
                    null
                );
                JavaAssertions.Equal(
                    DrawingHelpers.GetImageType(modelImage),
                    DrawingHelpers.GetImageType(resultImage),
                    null
                );
                var modelDataBuffer = (DataBufferInt)DrawingHelpers.GetRaster(modelImage).DataBuffer;
                var resultDataBuffer = (DataBufferInt)DrawingHelpers.GetRaster(resultImage).DataBuffer;
                JavaAssertions.Equal(modelDataBuffer.Data, resultDataBuffer.Data, null);
            }
        }
        JavaCompat.FileDelete(resultFile);
    }

    void CreateBaseFile() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            using (var cs = new PDPageContentStream(doc, page)) {
                float fontHeight = 12;
                var y = page.MediaBox.Height - fontHeight * 2;
                PDFont font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
                cs.SetFont(font, fontHeight);
                cs.BeginText();
                cs.SetLeading(fontHeight * 2 + 1);
                cs.NewLineAtOffset(fontHeight * 2, y);
                while (y > fontHeight * 2) {
                    cs.ShowText(
                        Support.TestPath(
                            "pdfbox",
                            "A quick movement of the enemy will jeopardize six gunboats. Heavy boxes perform quick waltzes and jigs."
                        )
                    );
                    cs.NewLine();
                    y -= fontHeight * 2;
                }
                cs.EndText();
            }
            doc.AddPage(page);
            doc.Save(Support.TestPath("pdfbox", "OverlayTestBaseRot0.pdf"));
        }
    }

    [Xunit.Fact]
    public void __Upstream_3974534909_9afbf520614df326() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestOverlayOnRotatedSourcePages();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1292860602_8388bf2d8995a27a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestRotatedOverlays();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2638528066_15647e7a67df7937() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestRotatedOverlaysMap();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static OverlayTest() {
        IN_DIR = Support.TestFile(
            Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/multipdf")
        );
        OUT_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/overlay"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
