// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class MultilineFieldsTest {
    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));

    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    const string NAME_OF_PDF = "MultilineFields.pdf";

    const string TEST_VALUE =
        "Lorem ipsum dolor sit amet, consetetur sadipscing elitr, sed diam nonumy eirmod tempor invidunt ut labore et dolore magna aliquyam";

    PDDocument document = null;

    PDAcroForm acroForm = null;

    internal virtual void SetUp() {
        this.document =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.acroForm = this.document.DocumentCatalog.AcroForm;
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void FillFields() {
        var field = (PDTextField)this.acroForm.GetField("AlignLeft");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignMiddle");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignRight");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignLeft-Border_Small");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignMiddle-Border_Small");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignRight-Border_Small");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignLeft-Border_Medium");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignMiddle-Border_Medium");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignRight-Border_Medium");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignLeft-Border_Wide");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignMiddle-Border_Wide");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = (PDTextField)this.acroForm.GetField("AlignRight-Border_Wide");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        var file = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", NAME_OF_PDF));
        this.document.Save(file);
        if (!TestPDFToImage.DoTestFile(
            file,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(file)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
    }

    internal virtual void TestMultilineAuto() {
        var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                IN_DIR,
                Support.TestPath("pdfbox", "PDFBOX3812-acrobat-multiline-auto.pdf")
            )
        );
        var acroForm = document.DocumentCatalog.AcroForm;
        var fieldMultiline = (PDTextField)acroForm.GetField("Multiline");
        var fontSizeMultiline = GetFontSizeFromAppearanceStream(fieldMultiline);
        var fieldSingleline = (PDTextField)acroForm.GetField("Singleline");
        var fontSizeSingleline = GetFontSizeFromAppearanceStream(fieldSingleline);
        var fieldMultilineAutoscale = (PDTextField)acroForm.GetField("MultilineAutoscale");
        var fontSizeMultilineAutoscale = GetFontSizeFromAppearanceStream(fieldMultilineAutoscale);
        var fieldSinglelineAutoscale = (PDTextField)acroForm.GetField("SinglelineAutoscale");
        var fontSizeSinglelineAutoscale = GetFontSizeFromAppearanceStream(fieldSinglelineAutoscale);
        fieldMultiline.SetValue("Multiline - Fixed");
        fieldSingleline.SetValue("Singleline - Fixed");
        fieldMultilineAutoscale.SetValue("Multiline - auto");
        fieldSinglelineAutoscale.SetValue("Singleline - auto");
        JavaAssertions.Equal(
            fontSizeMultiline,
            GetFontSizeFromAppearanceStream(fieldMultiline),
            null,
            0.001F
        );
        JavaAssertions.Equal(
            fontSizeSingleline,
            GetFontSizeFromAppearanceStream(fieldSingleline),
            null,
            0.001F
        );
        JavaAssertions.Equal(
            fontSizeMultilineAutoscale,
            GetFontSizeFromAppearanceStream(fieldMultilineAutoscale),
            null,
            0.001F
        );
        JavaAssertions.Equal(
            fontSizeSinglelineAutoscale,
            GetFontSizeFromAppearanceStream(fieldSinglelineAutoscale),
            null,
            0.025F
        );
    }

    internal virtual void TestMultilineBreak() {
        string TEST_PDF = "PDFBOX-3835-input-acrobat-wrap.pdf";
        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", TEST_PDF))
        )) {
            var localAcroForm = document.DocumentCatalog.AcroForm;
            var fieldInput = (PDTextField)localAcroForm.GetField("filled");
            var fieldValue = fieldInput.Value;
            var acrobatLines = GetTextLinesFromAppearanceStream(fieldInput);
            fieldInput.SetValue(Support.TestPath("pdfbox", fieldValue));
            var pdfboxLines = GetTextLinesFromAppearanceStream(fieldInput);
            JavaAssertions.Equal(
                acrobatLines.Count,
                pdfboxLines.Count,
                "Number of lines generated by PDFBox shall match Acrobat"
            );
            for (int i = 0; i < acrobatLines.Count; i++) {
                JavaAssertions.Equal(
                    acrobatLines[i].Length,
                    pdfboxLines[i].Length,
                    "Number of characters per lines generated by PDFBox shall match Acrobat"
                );
            }
        }
    }

    float GetFontSizeFromAppearanceStream(PDField field) {
        var widget = field.Widgets[0];
        var parser = new PDFStreamParser(widget.GetNormalAppearanceStream());
        var token = parser.ParseNextToken();
        while (token != null) {
            if (token is COSName && ((COSName)token).Value == "Helv") {
                token = parser.ParseNextToken();
                if (token != null && token is COSNumber) {
                    return ((COSNumber)token).FloatValue;
                }
            }
            token = parser.ParseNextToken();
        }
        return 0;
    }

    IList<string> GetTextLinesFromAppearanceStream(PDField field) {
        var widget = field.Widgets[0];
        var parser = new PDFStreamParser(widget.GetNormalAppearanceStream());
        var token = parser.ParseNextToken();
        IList<string> lines = new List<string>();
        while (token != null) {
            if (token is COSString) {
                lines.Add(((COSString)token).String);
            }
            token = parser.ParseNextToken();
        }
        return lines;
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    [Xunit.Fact]
    public void __Upstream_1189016092_c226c0b6e22b355c() {
        SetUp();
        try {
            FillFields();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2614353034_50a82652b6bca0de() {
        SetUp();
        try {
            TestMultilineAuto();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3736352132_ff250e543819341b() {
        SetUp();
        try {
            TestMultilineBreak();
        } finally {
            TearDown();
        }
    }
}
