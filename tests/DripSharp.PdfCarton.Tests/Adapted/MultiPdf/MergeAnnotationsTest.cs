// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.MultiPdf;

public class MergeAnnotationsTest {
  private static readonly global::DripSharp.Runtime.JavaFile OUT_DIR;

  private static readonly global::DripSharp.Runtime.JavaFile TARGET_PDF_DIR;

  internal static void SetUp() {
    global::DripSharp.PdfCarton.Tests.Support.Mkdirs(global::DripSharp.PdfCarton.MultiPdf.MergeAnnotationsTest.OUT_DIR);
  }

  internal virtual void TestLinkAnnotations() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility merger
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.Runtime.JavaFile file1
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.MergeAnnotationsTest.TARGET_PDF_DIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-1065-1.pdf"));
    global::DripSharp.Runtime.JavaFile file2
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.MergeAnnotationsTest.TARGET_PDF_DIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-1065-2.pdf"));
    global::DripSharp.Runtime.JavaFile pdfOutput
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.MergeAnnotationsTest.OUT_DIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-1065.pdf"));
    merger.SetDestinationFileName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.FileGetAbsolutePath(pdfOutput)));
    global::DripSharp.Runtime.JavaFileBridge.Call(merger, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)file1 });
    global::DripSharp.Runtime.JavaFileBridge.Call(merger, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)file2 });
    merger.MergeDocuments((global::DripSharp.PdfCarton.IO.RandomAccessStreamCache.StreamCacheCreateFunction)default!);
    {
      global::DripSharp.PdfCarton.PdModel.PDDocument mergedPDF
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)pdfOutput });
      global::System.Exception __dripsharpPrimary_69_25_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal(6, mergedPDF.GetNumberOfPages(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "There shall be 6 pages"));
        global::DripSharp.PdfCarton.PdModel.PDDocumentNameDestinationDictionary destinations
          = mergedPDF.GetDocumentCatalog().GetDests();
        global::DripSharp.Testing.JavaAssertions.Equal(12,
          destinations.GetCOSObject().EntrySet().Count,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "There shall be 12 entries"));
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> sourceAnnotations01
          = mergedPDF.GetPage(0).GetAnnotations();
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> sourceAnnotations02
          = mergedPDF.GetPage(3).GetAnnotations();
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> targetAnnotations01
          = mergedPDF.GetPage(2).GetAnnotations();
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> targetAnnotations02
          = mergedPDF.GetPage(5).GetAnnotations();
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(sourceAnnotations01),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "There shall be 3 source annotations at the first page"));
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(targetAnnotations01),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "There shall be 3 source annotations at the third page"));
        global::DripSharp.Testing.JavaAssertions.True(this.TestAnnotationsMatch(sourceAnnotations01,
          targetAnnotations01), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "The annotations shall match to each other"));
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(sourceAnnotations02),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "There shall be 3 source annotations at the first page"));
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(targetAnnotations02),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "There shall be 3 source annotations at the third page"));
        global::DripSharp.Testing.JavaAssertions.True(this.TestAnnotationsMatch(sourceAnnotations02,
          targetAnnotations02), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "The annotations shall match to each other"));
      } catch (global::System.Exception __dripsharpCaught_69_25_0) {
        __dripsharpPrimary_69_25_0 = __dripsharpCaught_69_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(mergedPDF, __dripsharpPrimary_69_25_0);
      }
    }
  }

  private bool TestAnnotationsMatch(global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> sourceAnnots,
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> targetAnnots) {
    global::System.Collections.Generic.IDictionary<string,
      global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> targetAnnotsByName
      = global::DripSharp.Runtime.JavaCompat.NewJavaDictionary<string,
      global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation>();
    global::DripSharp.PdfCarton.Cos.COSName destinationName;
    foreach (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation targetAnnot in targetAnnots) {
      destinationName
        = (global::DripSharp.PdfCarton.Cos.COSName)(targetAnnot.GetCOSObject().GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Dest)!);
      global::DripSharp.Runtime.JavaCompat.MapPut(targetAnnotsByName, destinationName.GetName(),
        targetAnnot);
    }
    foreach (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation sourceAnnot in sourceAnnots) {
      destinationName
        = (global::DripSharp.PdfCarton.Cos.COSName)(sourceAnnot.GetCOSObject().GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Dest)!);
      if ((global::DripSharp.Runtime.JavaCompat.MapGet(targetAnnotsByName,
        global::DripSharp.Runtime.JavaCompat.Concat("annoRef_", destinationName.GetName()))
        == default!)) {
        return false;
      }
    }
    return true;
  }

  [Xunit.Fact]
  public void __Upstream_3756593112_c8ee712833f1be08() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestLinkAnnotations();
    } finally {
    }
  }

  private static readonly bool __UpstreamBeforeAll;

  private static bool __RunUpstreamBeforeAll() {
    SetUp();
    return true;
  }

  static MergeAnnotationsTest() {
    OUT_DIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/test-output/merge/"));
    TARGET_PDF_DIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/pdfs"));
    __UpstreamBeforeAll = __RunUpstreamBeforeAll();
  }
}
