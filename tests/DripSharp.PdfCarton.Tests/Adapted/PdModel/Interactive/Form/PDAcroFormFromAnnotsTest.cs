// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.PdModel.Fixup.Processor;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDAcroFormFromAnnotsTest {
    internal virtual void TestFromAnnots4985DefaultMode() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/13013354/POPPLER-806.pdf";
        string acrobatSourceUrl =
            "https://issues.apache.org/jira/secure/attachment/13013384/POPPLER-806-acrobat.pdf";
        int numFormFieldsByAcrobat;
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", acrobatSourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
            numFormFieldsByAcrobat = acroForm.Fields.Count;
        }

        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var cosAcroForm = (COSDictionary)catalog.COSObject.GetDictionaryObject(COSName.AcroForm);
            var cosFields = (COSArray)cosAcroForm.GetDictionaryObject(COSName.Fields);
            JavaAssertions.Equal(0, cosFields.Count, "Initially there shall be 0 fields");
            var acroForm = catalog.AcroForm;
            JavaAssertions.Equal(
                numFormFieldsByAcrobat,
                acroForm.Fields.Count,
                Support.TestPath(
                    "pdfbox",
                    $"After rebuild there shall be {numFormFieldsByAcrobat} fields"
                )
            );
        }
    }

    internal virtual void TestFromAnnots4985CorrectionMode() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/13013354/POPPLER-806.pdf";
        string acrobatSourceUrl =
            "https://issues.apache.org/jira/secure/attachment/13013384/POPPLER-806-acrobat.pdf";
        int numFormFieldsByAcrobat;
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", acrobatSourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
            numFormFieldsByAcrobat = acroForm.Fields.Count;
        }

        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var cosAcroForm = (COSDictionary)catalog.COSObject.GetDictionaryObject(COSName.AcroForm);
            var cosFields = (COSArray)cosAcroForm.GetDictionaryObject(COSName.Fields);
            JavaAssertions.Equal(0, cosFields.Count, "Initially there shall be 0 fields");
            var acroForm = catalog.GetAcroForm(new AcroFormDefaultFixup(testPdf));
            JavaAssertions.Equal(
                numFormFieldsByAcrobat,
                acroForm.Fields.Count,
                Support.TestPath(
                    "pdfbox",
                    $"After rebuild there shall be {numFormFieldsByAcrobat} fields"
                )
            );
        }
    }

    internal virtual void TestFromAnnots4985WithoutCorrectionMode() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/13013354/POPPLER-806.pdf";
        int numCosFormFields;
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var cosAcroForm = (COSDictionary)catalog.COSObject.GetDictionaryObject(COSName.AcroForm);
            var cosFields = (COSArray)cosAcroForm.GetDictionaryObject(COSName.Fields);
            numCosFormFields = cosFields.Count;
            JavaAssertions.Equal(0, cosFields.Count, "Initially there shall be 0 fields");
            var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
            JavaAssertions.Equal(
                numCosFormFields,
                acroForm.Fields.Count,
                Support.TestPath(
                    "pdfbox",
                    $"After call without correction there shall be {numCosFormFields} fields"
                )
            );
        }
    }

    internal virtual void TestFromAnnots3891DontCreateFields() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/12881055/merge-test.pdf";
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var cosAcroForm = (COSDictionary)catalog.COSObject.GetDictionaryObject(COSName.AcroForm);
            var cosFields = (COSArray)cosAcroForm.GetDictionaryObject(COSName.Fields);
            JavaAssertions.Equal(0, cosFields.Count, "Initially there shall be 0 fields");
            var acroForm = catalog.AcroForm;
            JavaAssertions.Equal(
                0,
                acroForm.Fields.Count,
                "After call with default correction there shall be 0 fields"
            );
        }
    }

    internal virtual void TestFromAnnots3891CreateFields() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/12881055/merge-test.pdf";
        string acrobatSourceUrl =
            "https://issues.apache.org/jira/secure/attachment/13014447/merge-test-na-acrobat.pdf";
        int numFormFieldsByAcrobat;
        IDictionary<string, PDField> fieldsByName = JavaCompat.NewJavaDictionary<string, PDField>();
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", acrobatSourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
            numFormFieldsByAcrobat = acroForm.Fields.Count;
            foreach (var field2 in acroForm.FieldTree) {
                fieldsByName[field2.FullyQualifiedName] = field2;
            }
        }

        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var cosAcroForm = (COSDictionary)catalog.COSObject.GetDictionaryObject(COSName.AcroForm);
            var cosFields = (COSArray)cosAcroForm.GetDictionaryObject(COSName.Fields);
            JavaAssertions.Equal(0, cosFields.Count, "Initially there shall be 0 fields");
            var acroForm = catalog.GetAcroForm(new CreateFieldsFixup(testPdf, this));
            JavaAssertions.Equal(
                numFormFieldsByAcrobat,
                acroForm.Fields.Count,
                Support.TestPath(
                    "pdfbox",
                    $"After rebuild there shall be {numFormFieldsByAcrobat} fields"
                )
            );
            foreach (var field2 in acroForm.FieldTree) {
                JavaAssertions.NotNull(
                    JavaCompat.MapGet(fieldsByName, field2.FullyQualifiedName),
                    null
                );
            }
            JavaCompat.ForEach(
                JavaCompat.MapKeySet(fieldsByName),
                (fieldName) => JavaAssertions.NotNull(
                    acroForm.GetField(Support.TestPath("pdfbox", fieldName)),
                    null
                )
            );
        }
    }

    internal virtual void TestFromAnnots3891ValidateFont() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/12881055/merge-test.pdf";
        string acrobatSourceUrl =
            "https://issues.apache.org/jira/secure/attachment/13014447/merge-test-na-acrobat.pdf";
        IDictionary<string, string> fontNames = JavaCompat.NewJavaDictionary<string, string>();
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", acrobatSourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
            var acroFormResources = acroForm.DefaultResources;
            if (acroFormResources != null) {
                JavaCompat.ForEach(
                    acroFormResources.FontNames,
                    (fontName) => {
                        try {
                            var font = acroFormResources.GetFont(fontName);
                            var pdfBoxFontName = font.FontDescriptor.FontName;
                            fontNames[fontName.Value] = pdfBoxFontName;
                        } catch (IOException) { }
                    }
                );
            }
        }

        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            var acroForm = catalog.GetAcroForm(new CreateFieldsFixup(testPdf, this));
            var acroFormResources = acroForm.DefaultResources;
            if (acroFormResources != null) {
                JavaCompat.ForEach(
                    acroFormResources.FontNames,
                    (fontName) => {
                        try {
                            var font = acroFormResources.GetFont(fontName);
                            var pdfBoxFontName = font.FontDescriptor.FontName;
                            JavaAssertions.Equal(
                                JavaCompat.MapGet(fontNames, fontName.Value),
                                pdfBoxFontName,
                                "font resource added by Acrobat shall match font resource added by PDFBox"
                            );
                        } catch (IOException) { }
                    }
                );
            }
        }
    }

    internal virtual void TestFromAnnots3891NullField() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/13016993/poppler-14433-0.pdf";
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            JavaAssertions.DoesNotThrow(
                () => catalog.GetAcroForm(new CreateFieldsFixup(testPdf, this)),
                "Getting the AcroForm shall not throw an exception"
            );
        }
    }

    internal class CreateFieldsFixup : AbstractFixup {
        internal CreateFieldsFixup(PDDocument document, PDAcroFormFromAnnotsTest outer)
            : base(document) {
            this.outer = outer;
        }

        public override void Apply() {
            new AcroFormOrphanWidgetsProcessor(base.Document).Process();
        }

        readonly PDAcroFormFromAnnotsTest outer;
    }

    [Xunit.Fact]
    public void __Upstream_3903513051_91654bef70c8a2fd() {
        try {
            TestFromAnnots3891CreateFields();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3835335948_084003787f72d6c6() {
        try {
            TestFromAnnots3891DontCreateFields();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0832639597_d6adbeae9ee818cd() {
        try {
            TestFromAnnots3891NullField();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3831275915_8bf269f44902bfc7() {
        try {
            TestFromAnnots3891ValidateFont();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3271512812_75874f0909751387() {
        try {
            TestFromAnnots4985CorrectionMode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1878934169_929f06d2f3273580() {
        try {
            TestFromAnnots4985DefaultMode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2630249950_c196d5e11a159199() {
        try {
            TestFromAnnots4985WithoutCorrectionMode();
        } finally { }
    }
}
