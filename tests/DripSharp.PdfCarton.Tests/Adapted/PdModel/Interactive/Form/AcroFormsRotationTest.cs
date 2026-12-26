// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class AcroFormsRotationTest {
    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));

    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    const string NAME_OF_PDF = "AcroFormsRotation.pdf";

    const string TEST_VALUE =
        "Lorem ipsum dolor sit amet, consetetur sadipscing elitr, sed diam nonumy eirmod tempor invidunt ut labore et dolore magna aliquyam erat, sed diam voluptua.";

    PDDocument document = null;

    PDAcroForm acroForm = null;

    internal virtual void SetUp() {
        this.document =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.acroForm = this.document.DocumentCatalog.AcroForm;
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void FillFields() {
        var field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.portrait.single.rotation0"));
        field.SetValue(Support.TestPath("pdfbox", field.FullyQualifiedName));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.portrait.single.rotation90"));
        field.SetValue(Support.TestPath("pdfbox", field.FullyQualifiedName));
        field = this.acroForm.GetField(
            Support.TestPath("pdfbox", "pdfbox.portrait.single.rotation180")
        );
        field.SetValue(Support.TestPath("pdfbox", field.FullyQualifiedName));
        field = this.acroForm.GetField(
            Support.TestPath("pdfbox", "pdfbox.portrait.single.rotation270")
        );
        field.SetValue(Support.TestPath("pdfbox", field.FullyQualifiedName));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.portrait.multi.rotation0"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.portrait.multi.rotation90"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.portrait.multi.rotation180"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.portrait.multi.rotation270"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation0"));
        field.SetValue(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation0"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation90"));
        field.SetValue(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation90"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation180"));
        field.SetValue(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation180"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation270"));
        field.SetValue(Support.TestPath("pdfbox", "pdfbox.page90.single.rotation270"));
        field = this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.multi.rotation0"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.multi.rotation90"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.multi.rotation180"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
        field =
            this.acroForm.GetField(Support.TestPath("pdfbox", "pdfbox.page90.multi.rotation270"));
        field.SetValue(Support.TestPath("pdfbox", $"{field.FullyQualifiedName}\n{TEST_VALUE}"));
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
    public void __Upstream_1189016092_43fdb1fa6e36f495() {
        SetUp();
        try {
            FillFields();
        } finally {
            TearDown();
        }
    }
}
