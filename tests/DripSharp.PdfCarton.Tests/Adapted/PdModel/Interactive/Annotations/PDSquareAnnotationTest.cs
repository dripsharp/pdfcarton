// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDSquareAnnotationTest {
  private const double DELTA = 1.0E-4D;

  internal static global::DripSharp.PdfCarton.PdModel.Common.PDRectangle rectangle = null!;

  private static readonly global::DripSharp.Runtime.JavaFile IN_DIR;

  private const string NAME_OF_PDF = "PDSquareAnnotationTest.pdf";

  internal static void SetUp() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle
      = new global::DripSharp.PdfCarton.PdModel.Common.PDRectangle();
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.SetLowerLeftX(91.5958F);
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.SetLowerLeftY(741.91F);
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.SetUpperRightX(113.849F);
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.SetUpperRightY(757.078F);
  }

  internal virtual void CreateDefaultSquareAnnotation() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation annotation
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquare();
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Annot,
      annotation.GetCOSObject().GetItem(global::DripSharp.PdfCarton.Cos.COSName.Type), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquare.SubType,
      annotation.GetCOSObject().GetNameAsString(global::DripSharp.PdfCarton.Cos.COSName.Subtype),
      null);
  }

  internal virtual void CreateWithAppearance() {
    int borderWidth = 1; {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_83_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        document.AddPage(page);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations
          = page.GetAnnotations();
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquareCircle annotation
          = new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquare();
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDBorderStyleDictionary borderThin
          = new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDBorderStyleDictionary();
        borderThin.SetWidth((float)(borderWidth));
        global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDColor red
          = new global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDColor(new float[] { 1, 0, 0 },
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance);
        annotation.SetContents(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "Square Annotation"));
        annotation.SetColor(red);
        annotation.SetBorderStyle(borderThin);
        annotation.SetRectangle(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle);
        annotation.ConstructAppearances();
        global::DripSharp.Runtime.JavaCompat.Add(annotations, annotation);
      } catch (global::System.Exception __dripsharpCaught_83_25_0) {
        __dripsharpPrimary_83_25_0 = __dripsharpCaught_83_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_83_25_0);
      }
    }
  }

  internal virtual void ValidateAppearance() {
    int borderWidth = 1;
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.IN_DIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.NAME_OF_PDF));
    {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)file });
      global::System.Exception __dripsharpPrimary_114_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page = document.GetPage(0);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations
          = page.GetAnnotations();
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquareCircle annotation
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquareCircle)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
          0)!);
        global::DripSharp.Testing.JavaAssertions.NotNull(annotation.GetAppearance(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "Appearance dictionary shall not be null"));
        global::DripSharp.Testing.JavaAssertions.NotNull(annotation.GetAppearance().GetNormalAppearance(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "Normal appearance shall not be null"));
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAppearanceStream appearanceStream
          = annotation.GetAppearance().GetNormalAppearance().GetAppearanceStream();
        global::DripSharp.Testing.JavaAssertions.NotNull(appearanceStream,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "Appearance stream shall not be null"));
        global::DripSharp.Testing.JavaAssertions.Equal((double)(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetLowerLeftX()),
          (double)(appearanceStream.GetBBox().GetLowerLeftX()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal((double)(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetLowerLeftY()),
          (double)(appearanceStream.GetBBox().GetLowerLeftY()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal((double)(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetWidth()),
          (double)(appearanceStream.GetBBox().GetWidth()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal((double)(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetHeight()),
          (double)(appearanceStream.GetBBox().GetHeight()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.PdfCarton.Util.Matrix matrix = appearanceStream.GetMatrix();
        global::DripSharp.Testing.JavaAssertions.NotNull(matrix,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Matrix shall not be null"));
        global::DripSharp.Testing.JavaAssertions.Equal((double)(-(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetLowerLeftX())),
          (double)(matrix.GetTranslateX()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal((double)(-(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetLowerLeftY())),
          (double)(matrix.GetTranslateY()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.PdfCarton.PdModel.Common.PDStream contentStream
          = appearanceStream.GetContentStream();
        global::DripSharp.Testing.JavaAssertions.NotNull(contentStream,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "Content stream shall not be null"));
        global::DripSharp.PdfCarton.PdfParser.PDFStreamParser parser
          = new global::DripSharp.PdfCarton.PdfParser.PDFStreamParser(appearanceStream);
        global::System.Collections.Generic.IList<object> tokens = parser.Parse();
        global::DripSharp.Testing.JavaAssertions.Equal(10,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(tokens), null);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          0)!)).IntValue(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(0,
          ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          1)!)).IntValue(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(0,
          ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          2)!)).IntValue(), null);
        global::DripSharp.Testing.JavaAssertions.Equal("RG",
          ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          3)!)).GetName(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((double)((global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetLowerLeftX()
          + borderWidth)),
          (double)(((global::DripSharp.PdfCarton.Cos.COSFloat)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          4)!)).FloatValue()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal((double)((global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetLowerLeftY()
          + borderWidth)),
          (double)(((global::DripSharp.PdfCarton.Cos.COSFloat)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          5)!)).FloatValue()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal((double)((global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetWidth()
          - unchecked((2 * borderWidth)))),
          (double)(((global::DripSharp.PdfCarton.Cos.COSFloat)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          6)!)).FloatValue()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal((double)((global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.rectangle.GetHeight()
          - unchecked((2 * borderWidth)))),
          (double)(((global::DripSharp.PdfCarton.Cos.COSFloat)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          7)!)).FloatValue()), null,
          global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDSquareAnnotationTest.DELTA);
        global::DripSharp.Testing.JavaAssertions.Equal("re",
          ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          8)!)).GetName(), null);
        global::DripSharp.Testing.JavaAssertions.Equal("S",
          ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
          9)!)).GetName(), null);
      } catch (global::System.Exception __dripsharpCaught_114_25_0) {
        __dripsharpPrimary_114_25_0 = __dripsharpCaught_114_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_114_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_0268727281_2cb08fba66d90746() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.CreateDefaultSquareAnnotation();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3799551462_b36d4f901a1a057a() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.CreateWithAppearance();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1729023514_fbce2361ab583093() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.ValidateAppearance();
    } finally {
    }
  }

  private static readonly bool __UpstreamBeforeAll;

  private static bool __RunUpstreamBeforeAll() {
    SetUp();
    return true;
  }

  static PDSquareAnnotationTest() {
    IN_DIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "src/test/resources/org/apache/pdfbox/pdmodel/interactive/annotation"));
    __UpstreamBeforeAll = __RunUpstreamBeforeAll();
  }
}
