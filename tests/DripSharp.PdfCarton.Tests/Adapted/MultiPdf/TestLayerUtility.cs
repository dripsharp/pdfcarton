// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.MultiPdf;

public class TestLayerUtility {
  private static readonly global::DripSharp.Runtime.JavaFile TESTRESULTSDIR;

  internal static void setUp() {
    global::DripSharp.PdfCarton.Tests.Support.Mkdirs(global::DripSharp.PdfCarton.MultiPdf.TestLayerUtility.TESTRESULTSDIR);
  }

  internal virtual void testLayerImport() {
    global::DripSharp.Runtime.JavaFile mainPDF = this.createMainPDF();
    global::DripSharp.Runtime.JavaFile overlay1 = this.createOverlay1();
    global::DripSharp.Runtime.JavaFile targetFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.TestLayerUtility.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "text-with-form-overlay.pdf")); {
      global::DripSharp.PdfCarton.PdModel.PDDocument targetDoc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)mainPDF });
      global::System.Exception __dripsharpPrimary_73_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument overlay1Doc
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
          "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)overlay1 });
        global::System.Exception __dripsharpPrimary_74_28_0 = null!;
        try {
          global::DripSharp.Testing.JavaAssertions.Equal(1.4F, targetDoc.GetVersion(), null);
          global::DripSharp.PdfCarton.MultiPdf.LayerUtility layerUtil
            = new global::DripSharp.PdfCarton.MultiPdf.LayerUtility(targetDoc);
          global::DripSharp.PdfCarton.PdModel.Graphics.Form.PDFormXObject form
            = layerUtil.ImportPageAsForm(overlay1Doc, 0);
          global::DripSharp.PdfCarton.PdModel.PDPage targetPage = targetDoc.GetPage(0);
          layerUtil.WrapInSaveRestore(targetPage);
          global::SkiaSharp.SKMatrix at = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.Identity();
          layerUtil.AppendFormAsLayer(targetPage, form, at,
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "overlay"));
          global::DripSharp.Testing.JavaAssertions.Equal(1.5F, targetDoc.GetVersion(), null);
          targetDoc.Save(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(targetFile)),
            global::DripSharp.PdfCarton.PdfWriter.Compress.CompressParameters.NoCompression);
          global::DripSharp.Testing.JavaAssertions.Equal(1.5F, targetDoc.GetVersion(), null);
        } catch (global::System.Exception __dripsharpCaught_74_28_0) {
          __dripsharpPrimary_74_28_0 = __dripsharpCaught_74_28_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(overlay1Doc,
            __dripsharpPrimary_74_28_0);
        }
      } catch (global::System.Exception __dripsharpCaught_73_25_0) {
        __dripsharpPrimary_73_25_0 = __dripsharpCaught_73_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(targetDoc, __dripsharpPrimary_73_25_0);
      }
    } {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)targetFile });
      global::System.Exception __dripsharpPrimary_90_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocumentCatalog catalog = doc.GetDocumentCatalog();
        global::DripSharp.Testing.JavaAssertions.Equal(1.5F, doc.GetVersion(), null);
        global::DripSharp.PdfCarton.PdModel.PDPage page = doc.GetPage(0);
        global::DripSharp.PdfCarton.PdModel.Graphics.OptionalContent.PDOptionalContentGroup ocg
          = (global::DripSharp.PdfCarton.PdModel.Graphics.OptionalContent.PDOptionalContentGroup)(page.GetResources().GetProperties(global::DripSharp.PdfCarton.Cos.COSName.GetPDFName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "oc1")))!);
        global::DripSharp.Testing.JavaAssertions.NotNull(ocg, null);
        global::DripSharp.Testing.JavaAssertions.Equal("overlay", ocg.GetName(), null);
        global::DripSharp.PdfCarton.PdModel.Graphics.OptionalContent.PDOptionalContentProperties ocgs
          = catalog.GetOCProperties();
        global::DripSharp.PdfCarton.PdModel.Graphics.OptionalContent.PDOptionalContentGroup overlay
          = ocgs.GetGroup(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "overlay"));
        global::DripSharp.Testing.JavaAssertions.Equal(ocg.GetName(), overlay.GetName(), null);
        new global::DripSharp.PdfCarton.MultiPdf.LayerUtility(doc).ImportPageAsForm(doc, 0);
      } catch (global::System.Exception __dripsharpCaught_90_25_0) {
        __dripsharpPrimary_90_25_0 = __dripsharpCaught_90_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_90_25_0);
      }
    }
  }

  private global::DripSharp.Runtime.JavaFile createMainPDF() {
    global::DripSharp.Runtime.JavaFile targetFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.TestLayerUtility.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "text-doc.pdf")); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_115_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        doc.AddPage(page);
        global::DripSharp.PdfCarton.PdModel.PDResources resources = page.GetResources();
        if ((resources == default!)) {
          resources = new global::DripSharp.PdfCarton.PdModel.PDResources();
          page.SetResources(resources);
        }
        string[] text
          = new string[] { "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Integer fermentum lacus in eros",
          "condimentum eget tristique risus viverra. Sed ac sem et lectus ultrices placerat. Nam",
          "fringilla tincidunt nulla id euismod. Vivamus eget mauris dui. Mauris luctus ullamcorper",
          "leo, et laoreet diam suscipit et. Nulla viverra commodo sagittis. Integer vitae rhoncus velit.",
          "Mauris porttitor ipsum in est sagittis non luctus purus molestie. Sed placerat aliquet",
        "vulputate." }; {
          global::DripSharp.PdfCarton.PdModel.PDPageContentStream contentStream
            = new global::DripSharp.PdfCarton.PdModel.PDPageContentStream(doc, page,
            global::DripSharp.PdfCarton.PdModel.PDPageContentStream.AppendMode.Overwrite, false);
          global::System.Exception __dripsharpPrimary_136_38_0 = null!;
          try {
            global::DripSharp.PdfCarton.PdModel.Font.PDFont font
              = new global::DripSharp.PdfCarton.PdModel.Font.PDType1Font(global::DripSharp.PdfCarton.PdModel.Font.Standard14Fonts.FontName.HelveticaBold);
            contentStream.BeginText();
            contentStream.NewLineAtOffset((float)(50), (float)(720));
            contentStream.SetFont(font, (float)(14));
            contentStream.ShowText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              "Simple test document with text."));
            contentStream.EndText();
            font
              = new global::DripSharp.PdfCarton.PdModel.Font.PDType1Font(global::DripSharp.PdfCarton.PdModel.Font.Standard14Fonts.FontName.Helvetica);
            contentStream.BeginText();
            int fontSize = 12;
            contentStream.SetFont(font, (float)(fontSize));
            contentStream.NewLineAtOffset((float)(50), (float)(700));
            foreach (string line in text) {
              contentStream.NewLineAtOffset((float)(0), (unchecked(-fontSize) * 1.2F));
              contentStream.ShowText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                line));
            }
            contentStream.EndText();
          } catch (global::System.Exception __dripsharpCaught_136_38_0) {
            __dripsharpPrimary_136_38_0 = __dripsharpCaught_136_38_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(contentStream,
              __dripsharpPrimary_136_38_0);
          }
        }
        doc.Save(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(targetFile)),
          global::DripSharp.PdfCarton.PdfWriter.Compress.CompressParameters.NoCompression);
      } catch (global::System.Exception __dripsharpCaught_115_25_0) {
        __dripsharpPrimary_115_25_0 = __dripsharpCaught_115_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_115_25_0);
      }
    }
    return targetFile;
  }

  private global::DripSharp.Runtime.JavaFile createOverlay1() {
    global::DripSharp.Runtime.JavaFile targetFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.TestLayerUtility.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "overlay1.pdf")); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_166_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        doc.AddPage(page);
        global::DripSharp.PdfCarton.PdModel.PDResources resources = page.GetResources();
        if ((resources == default!)) {
          resources = new global::DripSharp.PdfCarton.PdModel.PDResources();
          page.SetResources(resources);
        } {
          global::DripSharp.PdfCarton.PdModel.PDPageContentStream contentStream
            = new global::DripSharp.PdfCarton.PdModel.PDPageContentStream(doc, page,
            global::DripSharp.PdfCarton.PdModel.PDPageContentStream.AppendMode.Overwrite, false);
          global::System.Exception __dripsharpPrimary_178_38_0 = null!;
          try {
            global::DripSharp.PdfCarton.PdModel.Font.PDFont font
              = new global::DripSharp.PdfCarton.PdModel.Font.PDType1Font(global::DripSharp.PdfCarton.PdModel.Font.Standard14Fonts.FontName.HelveticaBold);
            contentStream.SetNonStrokingColor((global::DripSharp.PdfCarton.Drawing.RgbColor)global::SkiaSharp.SKColors.LightGray);
            contentStream.BeginText();
            float fontSize = 96;
            contentStream.SetFont(font, fontSize);
            string text = "OVERLAY";
            global::DripSharp.PdfCarton.PdModel.Common.PDRectangle crop = page.GetCropBox();
            float cx = ((float)(crop.GetWidth()) / (float)2.0F);
            float cy = ((float)(crop.GetHeight()) / (float)2.0F);
            global::DripSharp.PdfCarton.Util.Matrix transform
              = new global::DripSharp.PdfCarton.Util.Matrix();
            transform.Translate(cx, cy);
            transform.Rotate(global::DripSharp.Runtime.JavaCompat.ToRadians((double)(45)));
            transform.Translate((float)(unchecked(-190)), (float)(0));
            contentStream.SetTextMatrix(transform);
            contentStream.ShowText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              text));
            contentStream.EndText();
          } catch (global::System.Exception __dripsharpCaught_178_38_0) {
            __dripsharpPrimary_178_38_0 = __dripsharpCaught_178_38_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(contentStream,
              __dripsharpPrimary_178_38_0);
          }
        }
        doc.Save(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(targetFile)));
      } catch (global::System.Exception __dripsharpCaught_166_25_0) {
        __dripsharpPrimary_166_25_0 = __dripsharpCaught_166_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_166_25_0);
      }
    }
    return targetFile;
  }

  [Xunit.Fact]
  public void __Upstream_3665586276_399ccdae18e81742() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testLayerImport();
    } finally {
    }
  }

  private static readonly bool __UpstreamBeforeAll;

  private static bool __RunUpstreamBeforeAll() {
    setUp();
    return true;
  }

  static TestLayerUtility() {
    TESTRESULTSDIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/test-output"));
    __UpstreamBeforeAll = __RunUpstreamBeforeAll();
  }
}
