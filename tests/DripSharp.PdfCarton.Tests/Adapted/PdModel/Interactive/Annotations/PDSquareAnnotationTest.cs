// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDSquareAnnotationTest {
    const double DELTA = 1.0E-4D;

    internal static PDRectangle rectangle = null;

    static readonly JavaFile IN_DIR;

    const string NAME_OF_PDF = "PDSquareAnnotationTest.pdf";

    internal static void SetUp() {
        rectangle = new PDRectangle();
        rectangle.LowerLeftX = 91.5958F;
        rectangle.LowerLeftY = 741.91F;
        rectangle.UpperRightX = 113.849F;
        rectangle.UpperRightY = 757.078F;
    }

    internal virtual void CreateDefaultSquareAnnotation() {
        PDAnnotation annotation = new PDAnnotationSquare();
        JavaAssertions.Equal(COSName.Annot, annotation.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationSquare.SubType,
            annotation.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
    }

    internal virtual void CreateWithAppearance() {
        int borderWidth = 1;
        using (var document = new PDDocument()) {
            var page = new PDPage();
            document.AddPage(page);
            var annotations = page.Annotations;
            PDAnnotationSquareCircle annotation = new PDAnnotationSquare();
            var borderThin = new PDBorderStyleDictionary();
            borderThin.Width = borderWidth;
            var red = new PDColor(new float[] { 1, 0, 0 }, PDDeviceRGB.Instance);
            annotation.Contents = "Square Annotation";
            annotation.Color = red;
            annotation.BorderStyle = borderThin;
            annotation.Rectangle = rectangle;
            annotation.ConstructAppearances();
            annotations.Add(annotation);
        }
    }

    internal virtual void ValidateAppearance() {
        int borderWidth = 1;
        var file = JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF));

        using (var document = Loader.LoadPDF(file)) {
            var page = document.GetPage(0);
            var annotations = page.Annotations;
            var annotation = (PDAnnotationSquareCircle)annotations[0];
            JavaAssertions.NotNull(
                annotation.Appearance,
                "Appearance dictionary shall not be null"
            );
            JavaAssertions.NotNull(
                annotation.Appearance.NormalAppearance,
                "Normal appearance shall not be null"
            );
            var appearanceStream = annotation.Appearance.NormalAppearance.AppearanceStream;
            JavaAssertions.NotNull(appearanceStream, "Appearance stream shall not be null");
            JavaAssertions.Equal(
                (double)rectangle.LowerLeftX,
                (double)appearanceStream.BBox.LowerLeftX,
                null,
                DELTA
            );
            JavaAssertions.Equal(
                (double)rectangle.LowerLeftY,
                (double)appearanceStream.BBox.LowerLeftY,
                null,
                DELTA
            );
            JavaAssertions.Equal(
                (double)rectangle.Width,
                (double)appearanceStream.BBox.Width,
                null,
                DELTA
            );
            JavaAssertions.Equal(
                (double)rectangle.Height,
                (double)appearanceStream.BBox.Height,
                null,
                DELTA
            );
            var matrix = appearanceStream.Matrix;
            JavaAssertions.NotNull(matrix, "Matrix shall not be null");
            JavaAssertions.Equal(
                (double)-rectangle.LowerLeftX,
                (double)matrix.TranslateX,
                null,
                DELTA
            );
            JavaAssertions.Equal(
                (double)-rectangle.LowerLeftY,
                (double)matrix.TranslateY,
                null,
                DELTA
            );
            var contentStream = appearanceStream.ContentStream;
            JavaAssertions.NotNull(contentStream, "Content stream shall not be null");
            var parser = new PDFStreamParser(appearanceStream);
            var tokens = parser.Parse();
            JavaAssertions.Equal(10, tokens.Count, null);
            JavaAssertions.Equal(1, ((COSInteger)tokens[0]).IntValue, null);
            JavaAssertions.Equal(0, ((COSInteger)tokens[1]).IntValue, null);
            JavaAssertions.Equal(0, ((COSInteger)tokens[2]).IntValue, null);
            JavaAssertions.Equal("RG", ((Operator)tokens[3]).Name, null);
            JavaAssertions.Equal(
                (double)(rectangle.LowerLeftX + borderWidth),
                (double)((COSFloat)tokens[4]).FloatValue,
                null,
                DELTA
            );
            JavaAssertions.Equal(
                (double)(rectangle.LowerLeftY + borderWidth),
                (double)((COSFloat)tokens[5]).FloatValue,
                null,
                DELTA
            );
            JavaAssertions.Equal(
                (double)(rectangle.Width - 2 * borderWidth),
                (double)((COSFloat)tokens[6]).FloatValue,
                null,
                DELTA
            );
            JavaAssertions.Equal(
                (double)(rectangle.Height - 2 * borderWidth),
                (double)((COSFloat)tokens[7]).FloatValue,
                null,
                DELTA
            );
            JavaAssertions.Equal("re", ((Operator)tokens[8]).Name, null);
            JavaAssertions.Equal("S", ((Operator)tokens[9]).Name, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_0268727281_2cb08fba66d90746() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            CreateDefaultSquareAnnotation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3799551462_b36d4f901a1a057a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            CreateWithAppearance();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1729023514_fbce2361ab583093() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            ValidateAppearance();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static PDSquareAnnotationTest() {
        IN_DIR = Support.TestFile(
            Support.TestPath(
                "pdfbox",
                "src/test/resources/org/apache/pdfbox/pdmodel/interactive/annotation"
            )
        );
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
