// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class AlignmentTest {
    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));

    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    const string NAME_OF_PDF = "AlignmentTests.pdf";

    const string TEST_VALUE = "sdfASDF1234\u00E4\u00F6\u00FC";

    PDDocument document = null;

    PDAcroForm acroForm = null;

    internal virtual void SetUp() {
        this.document =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.acroForm = this.document.DocumentCatalog.AcroForm;
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void FillFields() {
        var field = this.acroForm.GetField("AlignLeft");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignLeft-Border_Small");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignLeft-Border_Medium");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignLeft-Border_Wide");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignLeft-Border_Wide_Clipped");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignLeft-Border_Small_Outside");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignMiddle");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignMiddle-Border_Small");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignMiddle-Border_Medium");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignMiddle-Border_Wide");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignMiddle-Border_Wide_Clipped");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignMiddle-Border_Medium_Outside");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignRight");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignRight-Border_Small");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignRight-Border_Medium");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignRight-Border_Wide");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignRight-Border_Wide_Clipped");
        field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
        field = this.acroForm.GetField("AlignRight-Border_Wide_Outside");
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

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    [Xunit.Fact]
    public void __Upstream_1189016092_caee2ab732c82e30() {
        SetUp();
        try {
            FillFields();
        } finally {
            TearDown();
        }
    }
}
