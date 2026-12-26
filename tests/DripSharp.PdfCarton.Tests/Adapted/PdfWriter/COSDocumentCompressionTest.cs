// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfWriter;

public class COSDocumentCompressionTest {
    static readonly JavaFile INDIR;

    static readonly JavaFile OUTDIR;

    internal static void Init() {
        Support.Mkdirs(OUTDIR);
    }

    internal virtual void TestCompressAcroformDoc() {
        var source = JavaCompat.NewJavaFile(INDIR, Support.TestPath("pdfbox", "acroform.pdf"));
        var target = JavaCompat.NewJavaFile(OUTDIR, Support.TestPath("pdfbox", "acroform.pdf"));
        using (var document = Loader.LoadPDF(source)) {
            document.Save(target);
        }

        using (var document = Loader.LoadPDF(target)) {
            JavaAssertions.Equal(
                1,
                document.NumberOfPages,
                Support.TestPath(
                    "pdfbox",
                    "The number of pages should not have changed, during compression."
                )
            );
            var page = document.GetPage(0);
            var annotations = page.Annotations;
            JavaAssertions.Equal(
                13,
                annotations.Count,
                "The number of annotations should not have changed"
            );
            JavaAssertions.Equal(
                "TextField",
                annotations[0].COSObject.GetNameAsString(COSName.T),
                Support.TestPath("pdfbox", "The 1. annotation should have been a text field.")
            );
            JavaAssertions.Equal(
                "Button",
                annotations[1].COSObject.GetNameAsString(COSName.T),
                Support.TestPath("pdfbox", "The 2. annotation should have been a button.")
            );
            JavaAssertions.Equal(
                "CheckBox1",
                annotations[2].COSObject.GetNameAsString(COSName.T),
                Support.TestPath("pdfbox", "The 3. annotation should have been a checkbox.")
            );
            JavaAssertions.Equal(
                "CheckBox2",
                annotations[3].COSObject.GetNameAsString(COSName.T),
                Support.TestPath("pdfbox", "The 4. annotation should have been a checkbox.")
            );
            JavaAssertions.Equal(
                "TextFieldMultiLine",
                annotations[4].COSObject.GetNameAsString(COSName.T),
                Support.TestPath(
                    "pdfbox",
                    "The 5. annotation should have been a multiline textfield."
                )
            );
            JavaAssertions.Equal(
                "TextFieldMultiLineRT",
                annotations[5].COSObject.GetNameAsString(COSName.T),
                Support.TestPath(
                    "pdfbox",
                    "The 6. annotation should have been a multiline textfield."
                )
            );
            JavaAssertions.NotNull(
                annotations[6].COSObject.GetItem(COSName.Parent),
                Support.TestPath("pdfbox", "The 7. annotation should have had a parent entry.")
            );
            JavaAssertions.Equal(
                "GroupOption",
                annotations[6].COSObject
                    .GetCOSDictionary(COSName.Parent)
                    .GetNameAsString(COSName.T),
                Support.TestPath(
                    "pdfbox",
                    "The 7. annotation's parent should have been a GroupOption."
                )
            );
            JavaAssertions.NotNull(
                annotations[7].COSObject.GetItem(COSName.Parent),
                Support.TestPath("pdfbox", "The 8. annotation should have had a parent entry.")
            );
            JavaAssertions.Equal(
                "GroupOption",
                annotations[7].COSObject
                    .GetCOSDictionary(COSName.Parent)
                    .GetNameAsString(COSName.T),
                Support.TestPath(
                    "pdfbox",
                    "The 8. annotation's parent should have been a GroupOption."
                )
            );
            JavaAssertions.Equal(
                "ListBox",
                annotations[8].COSObject.GetNameAsString(COSName.T),
                Support.TestPath("pdfbox", "The 9. annotation should have been a ListBox.")
            );
            JavaAssertions.Equal(
                "ListBoxMultiSelect",
                annotations[9].COSObject.GetNameAsString(COSName.T),
                Support.TestPath(
                    "pdfbox",
                    "The 10. annotation should have been a ListBox Multiselect."
                )
            );
            JavaAssertions.Equal(
                "ComboBox",
                annotations[10].COSObject.GetNameAsString(COSName.T),
                Support.TestPath("pdfbox", "The 11. annotation should have been a ComboBox.")
            );
            JavaAssertions.Equal(
                "ComboBoxEditable",
                annotations[11].COSObject.GetNameAsString(COSName.T),
                Support.TestPath(
                    "pdfbox",
                    "The 12. annotation should have been a EditableComboBox."
                )
            );
            JavaAssertions.Equal(
                "Signature",
                annotations[12].COSObject.GetNameAsString(COSName.T),
                Support.TestPath("pdfbox", "The 13. annotation should have been a Signature.")
            );
        }
    }

    internal virtual void TestCompressAttachmentsDoc() {
        var source = JavaCompat.NewJavaFile(INDIR, Support.TestPath("pdfbox", "attachment.pdf"));
        var target = JavaCompat.NewJavaFile(OUTDIR, Support.TestPath("pdfbox", "attachment.pdf"));
        using (var document = Loader.LoadPDF(source)) {
            document.Save(target);
        }

        using (var document = Loader.LoadPDF(target)) {
            JavaAssertions.Equal(
                2,
                document.NumberOfPages,
                Support.TestPath(
                    "pdfbox",
                    "The number of pages should not have changed, during compression."
                )
            );
            var embeddedFiles = document.DocumentCatalog.Names.EmbeddedFiles.Names;
            JavaAssertions.Equal(
                1,
                embeddedFiles.Count,
                "The document should have contained an attachment"
            );
            PDComplexFileSpecification attachment;
            JavaAssertions.NotNull(
                attachment = JavaCompat.MapGet(embeddedFiles, "A4Unicode.pdf"),
                Support.TestPath("pdfbox", "The document should have contained 'A4Unicode.pdf'.")
            );
            JavaAssertions.Equal(
                14997,
                attachment.EmbeddedFile.Length,
                Support.TestPath("pdfbox", "The attachments length is not as expected.")
            );
        }
    }

    internal virtual void TestCompressEncryptedDoc() {
        var source = JavaCompat.NewJavaFile(INDIR, Support.TestPath("pdfbox", "unencrypted.pdf"));
        var target = JavaCompat.NewJavaFile(OUTDIR, Support.TestPath("pdfbox", "encrypted.pdf"));
        using (var document = Loader.LoadPDF(source, "user")) {
            document.Protect(
                new StandardProtectionPolicy("owner", "user", new AccessPermission(0))
            );
            document.Save(target);
        }

        using (var document = Loader.LoadPDF(target, "user")) {
            JavaAssertions.Equal(2, document.NumberOfPages, null);
        }
    }

    internal virtual void TestAlteredDoc() {
        var source = JavaCompat.NewJavaFile(INDIR, Support.TestPath("pdfbox", "unencrypted.pdf"));
        var target = JavaCompat.NewJavaFile(OUTDIR, Support.TestPath("pdfbox", "altered.pdf"));
        using (var document = Loader.LoadPDF(source)) {
            var page = new PDPage(new PDRectangle(100, 100));
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.NewLineAtOffset(20, 80);
                contentStream.SetFont(new PDType1Font(Standard14Fonts.FontName.Helvetica), 12);
                contentStream.ShowText("Test");
                contentStream.EndText();
            }
            document.Save(target);
        }

        using (var document = Loader.LoadPDF(target)) {
            JavaAssertions.Equal(
                3,
                document.NumberOfPages,
                Support.TestPath(
                    "pdfbox",
                    "The number of pages should not have changed, during compression."
                )
            );
            var page = document.GetPage(2);
            JavaAssertions.Equal(
                43,
                page.GetContentStreams()[0].Length,
                Support.TestPath("pdfbox", "The stream length of the new page is not as expected.")
            );
        }
    }

    internal virtual void TestPDFBox5927() {
        var baos = new JavaByteArrayOutputStream();
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/pdfs"),
                Support.TestPath("pdfbox", "PDFBOX-5927.pdf")
            )
        )) {
            doc.Save(baos);
        }

        using (var doc = Loader.LoadPDF(baos.ToArray())) {
            var acroForm = doc.DocumentCatalog.AcroForm;
            var cb = (PDCheckBox)acroForm.GetField("chkPrivacy1");
            JavaAssertions.True(cb.IsChecked, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_0726120437_ed8b8771c1b74948() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestAlteredDoc();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3478546529_c51987dfa3675c89() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCompressAcroformDoc();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2291719836_18e4187e1b8afa4a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCompressAttachmentsDoc();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4197713160_ff63bba101d9b94d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCompressEncryptedDoc();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724611860_d67e073d100289a6() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox5927();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        Init();
        return true;
    }

    static COSDocumentCompressionTest() {
        INDIR =
            Support.TestFile(Support.TestPath("pdfbox", "src/test/resources/input/compression/"));
        OUTDIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/compression/"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
