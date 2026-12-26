// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.MultiPdf;

public class MergeAcroFormsTest {
    static readonly JavaFile IN_DIR;

    static readonly JavaFile OUT_DIR;

    static readonly JavaFile TARGET_PDF_DIR;

    internal static void SetUp() {
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void TestLegacyModeMerge() {
        var merger = new PDFMergerUtility();
        var toBeMerged =
            JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "AcroFormForMerge.pdf"));
        var pdfOutput = JavaCompat.NewJavaFile(
            OUT_DIR,
            Support.TestPath("pdfbox", "PDFBoxLegacyMerge-SameMerged.pdf")
        );
        merger.DestinationFileName =
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(pdfOutput));
        JavaAssertions.Equal(
            JavaCompat.FileGetAbsolutePath(pdfOutput),
            merger.DestinationFileName,
            null
        );
        merger.AddSource(toBeMerged);
        merger.AddSource(Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(toBeMerged)));
        merger.MergeDocuments((StreamCacheCreateFunction)null);
        merger.AcroFormMergeMode = AcroFormMergeMode.PdfboxLegacyMode;
        JavaAssertions.Equal(AcroFormMergeMode.PdfboxLegacyMode, merger.AcroFormMergeMode, null);
        using (var compliantDocument = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                IN_DIR,
                Support.TestPath("pdfbox", "PDFBoxLegacyMerge-SameMerged.pdf")
            )
        ))
        using (var toBeCompared = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                OUT_DIR,
                Support.TestPath("pdfbox", "PDFBoxLegacyMerge-SameMerged.pdf")
            )
        )) {
            var compliantAcroForm = compliantDocument.DocumentCatalog.AcroForm;
            var toBeComparedAcroForm = toBeCompared.DocumentCatalog.AcroForm;
            JavaAssertions.Equal(
                compliantAcroForm.Fields.Count,
                toBeComparedAcroForm.Fields.Count,
                "There shall be the same number of root fields"
            );
            foreach (var compliantField in compliantAcroForm.FieldTree) {
                JavaAssertions.NotNull(
                    toBeComparedAcroForm.GetField(
                        Support.TestPath("pdfbox", compliantField.FullyQualifiedName)
                    ),
                    "There shall be a field with the same FQN"
                );
                var toBeComparedField = toBeComparedAcroForm.GetField(
                    Support.TestPath("pdfbox", compliantField.FullyQualifiedName)
                );
                CompareFieldProperties(compliantField, toBeComparedField);
            }
            foreach (var toBeComparedField in toBeComparedAcroForm.FieldTree) {
                JavaAssertions.NotNull(
                    compliantAcroForm.GetField(
                        Support.TestPath("pdfbox", toBeComparedField.FullyQualifiedName)
                    ),
                    "There shall be a field with the same FQN"
                );
                var compliantField = compliantAcroForm.GetField(
                    Support.TestPath("pdfbox", toBeComparedField.FullyQualifiedName)
                );
                CompareFieldProperties(toBeComparedField, compliantField);
            }
        }
    }

    void CompareFieldProperties(PDField sourceField, PDField toBeComapredField) {
        var keys = new string[] {
            "FT",
            "T",
            "TU",
            "TM",
            "Ff",
            "V",
            "DV",
            "Opts",
            "TI",
            "I",
            "Rect",
            "DA",
        };
        var sourceFieldCos = sourceField.COSObject;
        var toBeComparedCos = toBeComapredField.COSObject;
        foreach (var key in keys) {
            var sourceBase = sourceFieldCos.GetDictionaryObject(Support.TestPath("pdfbox", key));
            var toBeComparedBase =
                toBeComparedCos.GetDictionaryObject(Support.TestPath("pdfbox", key));
            if (sourceBase != null) {
                JavaAssertions.Equal(
                    JavaCompat.StringValueOf(sourceBase),
                    JavaCompat.StringValueOf(toBeComparedBase),
                    "The content of the field properties shall be the same"
                );
            } else {
                JavaAssertions.Null(
                    toBeComparedBase,
                    "If the source property is null the compared property shall be null too"
                );
            }
        }
    }

    internal virtual void TestAnnotsEntry() {
        var merger = new PDFMergerUtility();
        var f1 =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-1031-1.pdf"));
        var f2 =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-1031-2.pdf"));
        var pdfOutput =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "PDFBOX-1031.pdf"));
        merger.DestinationFileName =
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(pdfOutput));
        merger.AddSource(f1);
        merger.AddSource(f2);
        merger.MergeDocuments((StreamCacheCreateFunction)null);

        using (var mergedPDF = Loader.LoadPDF(pdfOutput)) {
            JavaAssertions.Equal(2, mergedPDF.NumberOfPages, "There shall be 2 pages");
            JavaAssertions.NotNull(
                mergedPDF.GetPage(0).COSObject.GetDictionaryObject(COSName.Annots),
                Support.TestPath("pdfbox", "There shall be an /Annots entry for the first page")
            );
            JavaAssertions.Equal(
                1,
                mergedPDF.GetPage(0).Annotations.Count,
                "There shall be 1 annotation for the first page"
            );
            JavaAssertions.NotNull(
                mergedPDF.GetPage(1).COSObject.GetDictionaryObject(COSName.Annots),
                Support.TestPath("pdfbox", "There shall be an /Annots entry for the second page")
            );
            JavaAssertions.Equal(
                1,
                mergedPDF.GetPage(0).Annotations.Count,
                "There shall be 1 annotation for the second page"
            );
        }
    }

    internal virtual void TestAPEntry() {
        var file1 =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-1100-1.pdf"));
        var file2 =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-1100-2.pdf"));
        var merger = new PDFMergerUtility();
        var pdfOutput =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "PDFBOX-1100.pdf"));
        merger.DestinationFileName =
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(pdfOutput));
        merger.AddSource(file1);
        merger.AddSource(file2);
        merger.MergeDocuments((StreamCacheCreateFunction)null);

        using (var mergedPDF = Loader.LoadPDF(pdfOutput)) {
            JavaAssertions.Equal(2, mergedPDF.NumberOfPages, "There shall be 2 pages");
            var acroForm = mergedPDF.DocumentCatalog.AcroForm;
            var formField = acroForm.GetField("Testfeld");
            JavaAssertions.NotNull(
                formField.COSObject.GetDictionaryObject(COSName.Ap),
                Support.TestPath("pdfbox", "There shall be an /AP entry for the field")
            );
            JavaAssertions.NotNull(
                formField.COSObject.GetDictionaryObject(COSName.V),
                Support.TestPath("pdfbox", "There shall be a /V entry for the field")
            );
            formField = acroForm.GetField("Testfeld2");
            JavaAssertions.NotNull(
                formField.COSObject.GetDictionaryObject(COSName.Ap),
                Support.TestPath("pdfbox", "There shall be an /AP entry for the field")
            );
            JavaAssertions.NotNull(
                formField.COSObject.GetDictionaryObject(COSName.V),
                Support.TestPath("pdfbox", "There shall be a /V entry for the field")
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_0005875889_566906976e946e79() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestAPEntry();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0998372051_d0fdbebce2f160a8() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestAnnotsEntry();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1693049754_1e950b594dd7968c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestLegacyModeMerge();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static MergeAcroFormsTest() {
        IN_DIR = Support.TestFile(
            Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/multipdf")
        );
        OUT_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/merge/"));
        TARGET_PDF_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
