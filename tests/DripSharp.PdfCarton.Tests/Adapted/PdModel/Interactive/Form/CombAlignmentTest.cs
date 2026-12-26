// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class CombAlignmentTest {
    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));

    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    const string NAME_OF_PDF = "CombTest.pdf";

    const string TEST_VALUE = "1234567";

    internal virtual void SetUp() {
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void TestCombFields() {
        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF))
        )) {
            var acroForm = document.DocumentCatalog.AcroForm;
            var field = acroForm.GetField("PDFBoxCombLeft");
            field.SetValue("");
            field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
            field = acroForm.GetField("PDFBoxCombMiddle");
            field.SetValue("");
            field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
            field = acroForm.GetField("PDFBoxCombRight");
            field.SetValue("");
            field.SetValue(Support.TestPath("pdfbox", TEST_VALUE));
            var file = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", NAME_OF_PDF));
            document.Save(file);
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
    }

    internal virtual void TestPDFBOX5784() {
        string NAME_OF_PDF = "PDFBOX-5784.pdf";
        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF))
        )) {
            var acroForm = document.DocumentCatalog.AcroForm;
            foreach (var field in acroForm.FieldTree) {
                if (!field.PartialName.Contains("acrobat")) {
                    field.SetValue("WIaqg");
                }
            }
            var file = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", NAME_OF_PDF));
            document.Save(file);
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
    }

    [Xunit.Fact]
    public void __Upstream_0267462476_dc347637ac2d4c68() {
        SetUp();
        try {
            TestCombFields();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778924617_ba5ae70f268a70c9() {
        SetUp();
        try {
            TestPDFBOX5784();
        } finally { }
    }
}
