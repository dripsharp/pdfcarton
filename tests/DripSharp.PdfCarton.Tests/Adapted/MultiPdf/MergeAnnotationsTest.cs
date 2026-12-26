// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.MultiPdf;

public class MergeAnnotationsTest {
    static readonly JavaFile OUT_DIR;

    static readonly JavaFile TARGET_PDF_DIR;

    internal static void SetUp() {
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void TestLinkAnnotations() {
        var merger = new PDFMergerUtility();
        var file1 =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-1065-1.pdf"));
        var file2 =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-1065-2.pdf"));
        var pdfOutput =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "PDFBOX-1065.pdf"));
        merger.DestinationFileName =
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(pdfOutput));
        merger.AddSource(file1);
        merger.AddSource(file2);
        merger.MergeDocuments((StreamCacheCreateFunction)null);

        using (var mergedPDF = Loader.LoadPDF(pdfOutput)) {
            JavaAssertions.Equal(6, mergedPDF.NumberOfPages, "There shall be 6 pages");
            var destinations = mergedPDF.DocumentCatalog.Dests;
            JavaAssertions.Equal(
                12,
                destinations.COSObject.EntrySet().Count,
                "There shall be 12 entries"
            );
            var sourceAnnotations01 = mergedPDF.GetPage(0).Annotations;
            var sourceAnnotations02 = mergedPDF.GetPage(3).Annotations;
            var targetAnnotations01 = mergedPDF.GetPage(2).Annotations;
            var targetAnnotations02 = mergedPDF.GetPage(5).Annotations;
            JavaAssertions.Equal(
                3,
                sourceAnnotations01.Count,
                "There shall be 3 source annotations at the first page"
            );
            JavaAssertions.Equal(
                3,
                targetAnnotations01.Count,
                "There shall be 3 source annotations at the third page"
            );
            JavaAssertions.True(
                TestAnnotationsMatch(sourceAnnotations01, targetAnnotations01),
                "The annotations shall match to each other"
            );
            JavaAssertions.Equal(
                3,
                sourceAnnotations02.Count,
                "There shall be 3 source annotations at the first page"
            );
            JavaAssertions.Equal(
                3,
                targetAnnotations02.Count,
                "There shall be 3 source annotations at the third page"
            );
            JavaAssertions.True(
                TestAnnotationsMatch(sourceAnnotations02, targetAnnotations02),
                "The annotations shall match to each other"
            );
        }
    }

    bool TestAnnotationsMatch(IList<PDAnnotation> sourceAnnots, IList<PDAnnotation> targetAnnots) {
        IDictionary<string, PDAnnotation> targetAnnotsByName =
            JavaCompat.NewJavaDictionary<string, PDAnnotation>();
        COSName destinationName;
        foreach (var targetAnnot in targetAnnots) {
            destinationName = (COSName)targetAnnot.COSObject.GetDictionaryObject(COSName.Dest);
            targetAnnotsByName[destinationName.Value] = targetAnnot;
        }
        foreach (var sourceAnnot in sourceAnnots) {
            destinationName = (COSName)sourceAnnot.COSObject.GetDictionaryObject(COSName.Dest);
            if (JavaCompat.MapGet(targetAnnotsByName, $"annoRef_{destinationName.Value}") == null) {
                return false;
            }
        }
        return true;
    }

    [Xunit.Fact]
    public void __Upstream_3756593112_c8ee712833f1be08() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestLinkAnnotations();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static MergeAnnotationsTest() {
        OUT_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/merge/"));
        TARGET_PDF_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
