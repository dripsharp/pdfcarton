// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.MultiPdf;

public class PDFMergerUtilityTest {
  private const string SRCDIR = "src/test/resources/input/merge/";

  private const string TARGETTESTDIR = "target/test-output/merge/";

  private static readonly global::DripSharp.Runtime.JavaFile TARGETPDFDIR;

  private const int DPI = 96;

  internal static void SetUp() {
    global::DripSharp.PdfCarton.Tests.Support.Mkdirs(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR)));
  }

  internal virtual void TestPDFMergerUtility() {
    this.CheckMergeIdentical(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc01.decoded.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc02.decoded.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "GlobalResourceMergeTestResult1.pdf"),
      global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    this.CheckMergeIdentical(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc01.decoded.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc02.decoded.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "GlobalResourceMergeTestResult2.pdf"),
      global::DripSharp.PdfCarton.IO.IOUtils.CreateTempFileOnlyStreamCache());
  }

  internal virtual void TestPDFMergerUtility2() {
    this.CheckMergeIdentical(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc01.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc02.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "GlobalResourceMergeTestResult3.pdf"),
      global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    this.CheckMergeIdentical(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc01.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBox.GlobalResourceMergeTest.Doc02.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "GlobalResourceMergeTestResult4.pdf"),
      global::DripSharp.PdfCarton.IO.IOUtils.CreateTempFileOnlyStreamCache());
  }

  internal virtual void TestJpegCcitt() {
    this.CheckMergeIdentical(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpegrgb.pdf"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "multitiff.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "JpegMultiMergeTestResult.pdf"),
      global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    this.CheckMergeIdentical(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "jpegrgb.pdf"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "multitiff.pdf"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "JpegMultiMergeTestResult.pdf"),
      global::DripSharp.PdfCarton.IO.IOUtils.CreateTempFileOnlyStreamCache());
  }

  internal virtual void TestPDFMergerOpenAction() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc1
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_179_25_0 = null!;
      try {
        doc1.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        doc1.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        doc1.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        global::DripSharp.Runtime.JavaFileBridge.Call(doc1, "Save",
          new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            "MergerOpenActionTest1.pdf")) });
      } catch (global::System.Exception __dripsharpCaught_179_25_0) {
        __dripsharpPrimary_179_25_0 = __dripsharpCaught_179_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc1, __dripsharpPrimary_179_25_0);
      }
    }
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination dest;
    {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc2
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_188_25_0 = null!;
      try {
        doc2.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        doc2.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        doc2.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        dest
          = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageFitDestination();
        dest.SetPage(doc2.GetPage(1));
        doc2.GetDocumentCatalog().SetOpenAction(dest);
        global::DripSharp.Runtime.JavaFileBridge.Call(doc2, "Save",
          new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            "MergerOpenActionTest2.pdf")) });
      } catch (global::System.Exception __dripsharpCaught_188_25_0) {
        __dripsharpPrimary_188_25_0 = __dripsharpCaught_188_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc2, __dripsharpPrimary_188_25_0);
      }
    }
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "MergerOpenActionTest1.pdf")) });
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "MergerOpenActionTest2.pdf")) });
    pdfMergerUtility.SetDestinationFileName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      "MergerOpenActionTestResult.pdf")));
    pdfMergerUtility.MergeDocuments(global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    {
      global::DripSharp.PdfCarton.PdModel.PDDocument mergedDoc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "MergerOpenActionTestResult.pdf")) });
      global::System.Exception __dripsharpPrimary_205_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocumentCatalog documentCatalog
          = mergedDoc.GetDocumentCatalog();
        dest
          = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(documentCatalog.GetOpenAction()!);
        global::DripSharp.Testing.JavaAssertions.Equal(4,
          documentCatalog.GetPages().IndexOf(dest.GetPage()), null);
      } catch (global::System.Exception __dripsharpCaught_205_25_0) {
        __dripsharpPrimary_205_25_0 = __dripsharpCaught_205_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(mergedDoc, __dripsharpPrimary_205_25_0);
      }
    }
  }

  internal virtual void TestStructureTreeMerge() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance.pdf")) });
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(src.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    int singleCnt = elementCounter.cnt;
    int singleSetSize = elementCounter.set.Count;
    global::DripSharp.Testing.JavaAssertions.Equal(134, singleCnt, null);
    global::DripSharp.Testing.JavaAssertions.Equal(134, singleSetSize, null);
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance.pdf")) });
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance-merged.pdf")) });
    dst.Dispose();
    global::DripSharp.PdfCarton.PdModel.PDDocument doc
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance-merged.pdf")) });
    elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(doc.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleCnt * 2)), elementCounter.cnt,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleSetSize * 2)),
      elementCounter.set.Count, null);
    this.CheckForPageOrphans(doc);
    doc.Dispose();
  }

  internal virtual void TestStructureTreeMerge2() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument doc
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance.pdf")) });
    doc.GetDocumentCatalog().GetAcroForm().Flatten();
    global::DripSharp.Runtime.JavaFileBridge.Call(doc, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance-flattened.pdf")) });
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(doc.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    int singleCnt = elementCounter.cnt;
    int singleSetSize = elementCounter.set.Count;
    global::DripSharp.Testing.JavaAssertions.Equal(134, singleCnt, null);
    global::DripSharp.Testing.JavaAssertions.Equal(134, singleSetSize, null);
    doc.Dispose();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance-flattened.pdf")) });
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance-flattened.pdf")) });
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance-flattened-merged.pdf")) });
    dst.Dispose();
    doc
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-3999-GeneralForbearance-flattened-merged.pdf")) });
    this.CheckForPageOrphans(doc);
    elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(doc.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleCnt * 2)), elementCounter.cnt,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleSetSize * 2)),
      elementCounter.set.Count, null);
    doc.Dispose();
  }

  internal virtual void TestStructureTreeMerge3() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408.pdf")) });
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(src.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    int singleCnt = elementCounter.cnt;
    int singleSetSize = elementCounter.set.Count;
    global::DripSharp.Testing.JavaAssertions.Equal(25, singleCnt, null);
    global::DripSharp.Testing.JavaAssertions.Equal(25, singleSetSize, null);
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408.pdf")) });
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408-merged.pdf")) });
    dst.Dispose();
    dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408-merged.pdf")) });
    elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(dst.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleCnt * 2)), elementCounter.cnt,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleSetSize * 2)),
      elementCounter.set.Count, null);
    this.CheckWithNumberTree(dst);
    this.CheckForPageOrphans(dst);
    dst.Dispose();
    this.CheckStructTreeRootCount(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408-merged.pdf")));
  }

  internal virtual void TestStructureTreeMerge4() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")) });
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(src.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    int singleCnt = elementCounter.cnt;
    int singleSetSize = elementCounter.set.Count;
    global::DripSharp.Testing.JavaAssertions.Equal(104, singleCnt, null);
    global::DripSharp.Testing.JavaAssertions.Equal(104, singleSetSize, null);
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")) });
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4417-001031-merged.pdf")) });
    dst.Dispose();
    dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4417-001031-merged.pdf")) });
    elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(dst.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleCnt * 2)), elementCounter.cnt,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleSetSize * 2)),
      elementCounter.set.Count, null);
    this.CheckWithNumberTree(dst);
    this.CheckForPageOrphans(dst);
    dst.Dispose();
    this.CheckStructTreeRootCount(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBOX-4417-001031-merged.pdf")));
  }

  internal virtual void TestStructureTreeMerge5() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4417-054080.pdf")) });
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(src.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    int singleCnt = elementCounter.cnt;
    int singleSetSize = elementCounter.set.Count;
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4417-054080.pdf")) });
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4417-054080-merged.pdf")) });
    dst.Dispose();
    dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4417-054080-merged.pdf")) });
    this.CheckWithNumberTree(dst);
    this.CheckForPageOrphans(dst);
    elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(dst.GetDocumentCatalog().GetStructureTreeRoot().GetK());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleCnt * 2)), elementCounter.cnt,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((singleSetSize * 2)),
      elementCounter.set.Count, null);
    dst.Dispose();
    this.CheckStructTreeRootCount(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBOX-4417-054080-merged.pdf")));
  }

  internal virtual void TestStructureTreeMerge6() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4418-000671.pdf")) });
    global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot
      = src.GetDocumentCatalog().GetStructureTreeRoot();
    global::DripSharp.PdfCarton.PdModel.Common.PDNumberTreeNode parentTree
      = structureTreeRoot.GetParentTree();
    global::System.Collections.Generic.IDictionary<int,
      global::DripSharp.PdfCarton.PdModel.Common.COSObjectable> numberTreeAsMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(parentTree);
    global::DripSharp.Testing.JavaAssertions.Equal(381,
      global::DripSharp.Runtime.JavaCompat.MapCount(numberTreeAsMap), null);
    global::DripSharp.Testing.JavaAssertions.Equal(743,
      unchecked((global::DripSharp.Runtime.JavaCompat.CollectionMax(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))
      + 1)), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      (int)((int)global::DripSharp.Runtime.JavaCompat.CollectionMin(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(743, structureTreeRoot.GetParentTreeNextKey(),
      null);
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4418-000314.pdf")) });
    structureTreeRoot = dst.GetDocumentCatalog().GetStructureTreeRoot();
    parentTree = structureTreeRoot.GetParentTree();
    numberTreeAsMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(parentTree);
    global::DripSharp.Testing.JavaAssertions.Equal(7,
      global::DripSharp.Runtime.JavaCompat.MapCount(numberTreeAsMap), null);
    global::DripSharp.Testing.JavaAssertions.Equal(328,
      unchecked((global::DripSharp.Runtime.JavaCompat.CollectionMax(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))
      + 1)), null);
    global::DripSharp.Testing.JavaAssertions.Equal(321,
      (int)((int)global::DripSharp.Runtime.JavaCompat.CollectionMin(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(408, structureTreeRoot.GetParentTreeNextKey(),
      null);
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4418-merged.pdf")) });
    dst.Dispose();
    dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4418-merged.pdf")) });
    this.CheckWithNumberTree(dst);
    this.CheckForPageOrphans(dst);
    structureTreeRoot = dst.GetDocumentCatalog().GetStructureTreeRoot();
    parentTree = structureTreeRoot.GetParentTree();
    numberTreeAsMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(parentTree);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((381 + 7)),
      global::DripSharp.Runtime.JavaCompat.MapCount(numberTreeAsMap), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((408 + 743)),
      unchecked((global::DripSharp.Runtime.JavaCompat.CollectionMax(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))
      + 1)), null);
    global::DripSharp.Testing.JavaAssertions.Equal(321,
      (int)((int)global::DripSharp.Runtime.JavaCompat.CollectionMin(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((408 + 743)),
      structureTreeRoot.GetParentTreeNextKey(), null);
    dst.Dispose();
    this.CheckStructTreeRootCount(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4418-merged.pdf")));
  }

  internal virtual void TestStructureTreeMerge7() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4423-000746.pdf")) });
    global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot
      = src.GetDocumentCatalog().GetStructureTreeRoot();
    global::DripSharp.PdfCarton.PdModel.Common.PDNumberTreeNode parentTree
      = structureTreeRoot.GetParentTree();
    global::System.Collections.Generic.IDictionary<int,
      global::DripSharp.PdfCarton.PdModel.Common.COSObjectable> numberTreeAsMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(parentTree);
    global::DripSharp.Testing.JavaAssertions.Equal(33,
      global::DripSharp.Runtime.JavaCompat.MapCount(numberTreeAsMap), null);
    global::DripSharp.Testing.JavaAssertions.Equal(64,
      unchecked((global::DripSharp.Runtime.JavaCompat.CollectionMax(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))
      + 1)), null);
    global::DripSharp.Testing.JavaAssertions.Equal(31,
      (int)((int)global::DripSharp.Runtime.JavaCompat.CollectionMin(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(126, structureTreeRoot.GetParentTreeNextKey(),
      null);
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4423-merged.pdf")) });
    dst.Dispose();
    dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4423-merged.pdf")) });
    this.CheckWithNumberTree(dst);
    this.CheckForPageOrphans(dst);
    structureTreeRoot = dst.GetDocumentCatalog().GetStructureTreeRoot();
    parentTree = structureTreeRoot.GetParentTree();
    numberTreeAsMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(parentTree);
    global::DripSharp.Testing.JavaAssertions.Equal(33,
      global::DripSharp.Runtime.JavaCompat.MapCount(numberTreeAsMap), null);
    global::DripSharp.Testing.JavaAssertions.Equal(64,
      unchecked((global::DripSharp.Runtime.JavaCompat.CollectionMax(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))
      + 1)), null);
    global::DripSharp.Testing.JavaAssertions.Equal(31,
      (int)((int)global::DripSharp.Runtime.JavaCompat.CollectionMin(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(64, structureTreeRoot.GetParentTreeNextKey(),
      null);
    dst.Dispose();
    this.CheckStructTreeRootCount(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4423-merged.pdf")));
  }

  internal virtual void TestMissingParentTreeNextKey() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4418-000314.pdf")) });
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4418-000314.pdf")) });
    dst.GetDocumentCatalog().GetStructureTreeRoot().GetCOSObject().RemoveItem(global::DripSharp.PdfCarton.Cos.COSName.ParentTreeNextKey);
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4418-000314-merged.pdf")) });
    dst.Dispose();
    dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4418-000314-merged.pdf")) });
    global::DripSharp.Testing.JavaAssertions.Equal(656,
      dst.GetDocumentCatalog().GetStructureTreeRoot().GetParentTreeNextKey(), null);
    dst.Dispose();
  }

  internal virtual void TestStructureTreeMergeIDTree() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.PdfCarton.PdModel.PDDocument src
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")) });
    global::DripSharp.PdfCarton.PdModel.PDDocument dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4417-054080.pdf")) });
    global::DripSharp.PdfCarton.PdModel.Common.PDNameTreeNode<global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement> srcIDTree
      = src.GetDocumentCatalog().GetStructureTreeRoot().GetIDTree();
    global::System.Collections.Generic.IDictionary<string,
      global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement> srcIDTreeMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetIDTreeAsMap(srcIDTree);
    global::DripSharp.PdfCarton.PdModel.Common.PDNameTreeNode<global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement> dstIDTree
      = dst.GetDocumentCatalog().GetStructureTreeRoot().GetIDTree();
    global::System.Collections.Generic.IDictionary<string,
      global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement> dstIDTreeMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetIDTreeAsMap(dstIDTree);
    int expectedTotal = unchecked((global::DripSharp.Runtime.JavaCompat.MapCount(srcIDTreeMap)
      + global::DripSharp.Runtime.JavaCompat.MapCount(dstIDTreeMap)));
    global::DripSharp.Testing.JavaAssertions.Equal(192, expectedTotal, null);
    global::DripSharp.PdfCarton.PdModel.PDDocument emptyDest
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    pdfMergerUtility.AppendDocument(emptyDest, src);
    src.Dispose();
    src = emptyDest;
    global::DripSharp.Testing.JavaAssertions.Equal(4,
      src.GetDocumentCatalog().GetStructureTreeRoot().GetParentTreeNextKey(), null);
    pdfMergerUtility.AppendDocument(dst, src);
    src.Dispose();
    global::DripSharp.Runtime.JavaFileBridge.Call(dst, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4416-IDTree-merged.pdf")) });
    dst.Dispose();
    dst
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-4416-IDTree-merged.pdf")) });
    this.CheckWithNumberTree(dst);
    this.CheckForPageOrphans(dst);
    dstIDTree = dst.GetDocumentCatalog().GetStructureTreeRoot().GetIDTree();
    dstIDTreeMap = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetIDTreeAsMap(dstIDTree);
    global::DripSharp.Testing.JavaAssertions.Equal(expectedTotal,
      global::DripSharp.Runtime.JavaCompat.MapCount(dstIDTreeMap), null);
    dst.Dispose();
    this.CheckStructTreeRootCount(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBOX-4416-IDTree-merged.pdf")));
  }

  internal virtual void TestMergeBogusStructParents1() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility(); {
      global::DripSharp.PdfCarton.PdModel.PDDocument src
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408.pdf")) });
      global::System.Exception __dripsharpPrimary_589_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument dst
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
          "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408.pdf")) });
        global::System.Exception __dripsharpPrimary_590_25_0 = null!;
        try {
          dst.GetDocumentCatalog().SetStructureTreeRoot((global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot)default!);
          dst.GetPage(0).SetStructParents(9999);
          global::DripSharp.Runtime.JavaCompat.ListGet(dst.GetPage(0).GetAnnotations(),
            0).SetStructParent(9998);
          pdfMergerUtility.AppendDocument(dst, src);
          this.CheckWithNumberTree(dst);
          this.CheckForPageOrphans(dst);
        } catch (global::System.Exception __dripsharpCaught_590_25_0) {
          __dripsharpPrimary_590_25_0 = __dripsharpCaught_590_25_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(dst, __dripsharpPrimary_590_25_0);
        }
      } catch (global::System.Exception __dripsharpCaught_589_25_0) {
        __dripsharpPrimary_589_25_0 = __dripsharpCaught_589_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(src, __dripsharpPrimary_589_25_0);
      }
    }
  }

  internal virtual void TestMergeBogusStructParents2() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility(); {
      global::DripSharp.PdfCarton.PdModel.PDDocument src
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408.pdf")) });
      global::System.Exception __dripsharpPrimary_611_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument dst
          = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
          "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4408.pdf")) });
        global::System.Exception __dripsharpPrimary_612_25_0 = null!;
        try {
          src.GetDocumentCatalog().SetStructureTreeRoot((global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot)default!);
          src.GetPage(0).SetStructParents(9999);
          global::DripSharp.Runtime.JavaCompat.ListGet(src.GetPage(0).GetAnnotations(),
            0).SetStructParent(9998);
          pdfMergerUtility.AppendDocument(dst, src);
          this.CheckWithNumberTree(dst);
          this.CheckForPageOrphans(dst);
        } catch (global::System.Exception __dripsharpCaught_612_25_0) {
          __dripsharpPrimary_612_25_0 = __dripsharpCaught_612_25_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(dst, __dripsharpPrimary_612_25_0);
        }
      } catch (global::System.Exception __dripsharpCaught_611_25_0) {
        __dripsharpPrimary_611_25_0 = __dripsharpCaught_611_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(src, __dripsharpPrimary_611_25_0);
      }
    }
  }

  internal virtual void TestParentTree() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "PDFBOX-3999-GeneralForbearance.pdf")) });
      global::System.Exception __dripsharpPrimary_632_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot
          = doc.GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.PdfCarton.PdModel.Common.PDNumberTreeNode parentTree
          = structureTreeRoot.GetParentTree();
        parentTree.GetValue((int?)(0));
        global::System.Collections.Generic.IDictionary<int,
          global::DripSharp.PdfCarton.PdModel.Common.COSObjectable> numberTreeAsMap
          = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(parentTree);
        global::DripSharp.Testing.JavaAssertions.Equal(31,
          global::DripSharp.Runtime.JavaCompat.MapCount(numberTreeAsMap), null);
        global::DripSharp.Testing.JavaAssertions.Equal(31,
          unchecked((global::DripSharp.Runtime.JavaCompat.CollectionMax(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))
          + 1)), null);
        global::DripSharp.Testing.JavaAssertions.Equal(0,
          (int)((int)global::DripSharp.Runtime.JavaCompat.CollectionMin(global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap))),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(31, structureTreeRoot.GetParentTreeNextKey(),
          null);
      } catch (global::System.Exception __dripsharpCaught_632_25_0) {
        __dripsharpPrimary_632_25_0 = __dripsharpCaught_632_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_632_25_0);
      }
    }
  }

  private void CheckStructTreeRootCount(global::DripSharp.Runtime.JavaFile file) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument pdf
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)file });
      global::System.Exception __dripsharpPrimary_650_25_0 = null!;
      try {
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Cos.COSObject> structTreeRootObjects
          = pdf.GetDocument().GetObjectsByType(global::DripSharp.PdfCarton.Cos.COSName.StructTreeRoot);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(structTreeRootObjects),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(file.ToString(),
          " "), structTreeRootObjects)));
      } catch (global::System.Exception __dripsharpCaught_650_25_0) {
        __dripsharpPrimary_650_25_0 = __dripsharpCaught_650_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(pdf, __dripsharpPrimary_650_25_0);
      }
    }
  }

  internal virtual void CheckWithNumberTree(global::DripSharp.PdfCarton.PdModel.PDDocument document) {
    global::DripSharp.PdfCarton.PdModel.PDDocumentCatalog documentCatalog
      = document.GetDocumentCatalog();
    global::DripSharp.Testing.JavaAssertions.NotEqual(unchecked(-1),
      documentCatalog.GetStructureTreeRoot().GetParentTreeNextKey(), null);
    global::DripSharp.PdfCarton.PdModel.Common.PDNumberTreeNode parentTree
      = documentCatalog.GetStructureTreeRoot().GetParentTree();
    global::System.Collections.Generic.IDictionary<int,
      global::DripSharp.PdfCarton.PdModel.Common.COSObjectable> numberTreeAsMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(parentTree);
    global::System.Collections.Generic.ISet<int> keySet
      = global::DripSharp.Runtime.JavaCompat.MapKeySet(numberTreeAsMap);
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm acroForm
      = documentCatalog.GetAcroForm();
    if ((acroForm != default!)) {
      foreach (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDField field in acroForm.GetFieldTree()) {
        foreach (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget widget in field.GetWidgets()) {
          if ((widget.GetStructParent() >= 0)) {
            global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.CollectionContains(keySet,
              widget.GetStructParent()),
              global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("field '",
              field.GetFullyQualifiedName()), "' /StructParent "), widget.GetStructParent()),
              " missing in /ParentTree")));
          }
        }
      }
    }
    global::DripSharp.PdfCarton.PdModel.PDPageTree pageTree = document.GetPages();
    foreach (global::DripSharp.PdfCarton.PdModel.PDPage page in pageTree) {
      int pageNum = unchecked((pageTree.IndexOf(page) + 1));
      if ((page.GetStructParents() >= 0)) {
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.CollectionContains(keySet,
          page.GetStructParents()), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("/StructParents ",
          page.GetStructParents()), " from page "), pageNum), " not found in /ParentTree")));
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDParentTreeValue obj
          = (global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDParentTreeValue)(global::DripSharp.Runtime.JavaCompat.MapGet(numberTreeAsMap,
          page.GetStructParents())!);
        global::DripSharp.Testing.JavaAssertions.True((obj.GetCOSObject() is global::DripSharp.PdfCarton.Cos.COSArray),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("Expected array in page ",
          pageNum), ", got "), ((object)(obj)).GetType())));
        global::DripSharp.PdfCarton.Cos.COSArray array
          = (global::DripSharp.PdfCarton.Cos.COSArray)(obj.GetCOSObject()!);
        global::DripSharp.PdfCarton.Text.PDFMarkedContentExtractor markedContentExtractor
          = new global::DripSharp.PdfCarton.Text.PDFMarkedContentExtractor();
        markedContentExtractor.ProcessPage(page);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent.PDMarkedContent> markedContents
          = markedContentExtractor.GetMarkedContents();
        global::System.Collections.Generic.SortedSet<int> set
          = global::DripSharp.Runtime.JavaCompat.NewSortedSet<int>();
        foreach (global::DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent.PDMarkedContent pdMarkedContent in markedContents) {
          global::DripSharp.PdfCarton.Cos.COSDictionary pdmcProperties
            = pdMarkedContent.GetProperties();
          if ((pdmcProperties == default!)) {
            continue;
          }
          int mcid = pdMarkedContent.GetMCID();
          if ((mcid >= 0)) {
            global::DripSharp.PdfCarton.Cos.COSDictionary dict
              = (global::DripSharp.PdfCarton.Cos.COSDictionary)(array.GetObject(mcid)!);
            global::DripSharp.Testing.JavaAssertions.NotNull(dict, null);
            set.Add(mcid);
            global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement structureElemen
              = (global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement)(global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureNode.Create(dict)!);
            global::System.Collections.Generic.IList<object> kids = structureElemen.GetKids();
            bool found = false;
            foreach (object kid in kids) {
              if (((kid is int) && (global::DripSharp.Runtime.JavaCompat.UnboxObject<int>((int?)kid)
                == mcid))) {
                found = true;
                break;
              }
              if ((kid is global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDMarkedContentReference)) {
                global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDMarkedContentReference mcr
                  = (global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDMarkedContentReference)(kid!);
                if ((mcid == mcr.GetMCID())) {
                  found = true;
                  if ((mcr.GetPage() != default!)) {
                    global::DripSharp.Testing.JavaAssertions.Equal(page, mcr.GetPage(), null);
                  } else {
                    global::DripSharp.Testing.JavaAssertions.Equal(page, structureElemen.GetPage(),
                      null);
                  }
                  break;
                }
              }
            }
            global::DripSharp.Testing.JavaAssertions.True(found,
              global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("page: ",
              pageNum), ", mcid: "), mcid), " not found")));
          }
        }
        global::DripSharp.Testing.JavaAssertions.True((set.Count == 0
          || (global::System.Linq.Enumerable.Last(set) <= unchecked((array.Size() - 1)))), null);
      }
      foreach (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation ann in page.GetAnnotations()) {
        if ((ann.GetStructParent() >= 0)) {
          global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.CollectionContains(keySet,
            ann.GetStructParent()), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("/StructParent ",
            ann.GetStructParent()), " missing in /ParentTree")));
        }
      }
    }
  }

  internal virtual void TestFileDeletion() {
    global::DripSharp.Runtime.JavaFile outFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4383-result.pdf"));
    global::DripSharp.Runtime.JavaFile inFile1
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4383-src1.pdf"));
    global::DripSharp.Runtime.JavaFile inFile2
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4383-src2.pdf"));
    this.CreateSimpleFile(inFile1);
    this.CreateSimpleFile(inFile2); {
      global::System.IO.Stream @out = global::DripSharp.Runtime.JavaCompat.OpenFileOutput(outFile);
      global::System.Exception __dripsharpPrimary_785_27_0 = null!;
      try {
        global::DripSharp.PdfCarton.IO.RandomAccessRead rar1
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadBufferedFile(inFile1);
        global::System.Exception __dripsharpPrimary_787_31_0 = null!;
        try {
          global::DripSharp.PdfCarton.IO.RandomAccessRead rar2
            = new global::DripSharp.PdfCarton.IO.RandomAccessReadBufferedFile(inFile2);
          global::System.Exception __dripsharpPrimary_788_31_0 = null!;
          try {
            global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility merger
              = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
            merger.SetDestinationStream(@out);
            global::DripSharp.Testing.JavaAssertions.Equal(@out, merger.GetDestinationStream(),
              null);
            merger.AddSource(rar1);
            merger.AddSource(rar2);
            merger.MergeDocuments(global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
          } catch (global::System.Exception __dripsharpCaught_788_31_0) {
            __dripsharpPrimary_788_31_0 = __dripsharpCaught_788_31_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(rar2, __dripsharpPrimary_788_31_0);
          }
        } catch (global::System.Exception __dripsharpCaught_787_31_0) {
          __dripsharpPrimary_787_31_0 = __dripsharpCaught_787_31_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(rar1, __dripsharpPrimary_787_31_0);
        }
      } catch (global::System.Exception __dripsharpCaught_785_27_0) {
        __dripsharpPrimary_785_27_0 = __dripsharpCaught_785_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@out, __dripsharpPrimary_785_27_0);
      }
    } {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)outFile });
      global::System.Exception __dripsharpPrimary_800_25_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal(2, doc.GetNumberOfPages(), null);
      } catch (global::System.Exception __dripsharpCaught_800_25_0) {
        __dripsharpPrimary_800_25_0 = __dripsharpCaught_800_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_800_25_0);
      }
    }
    global::DripSharp.Runtime.JavaCompat.DeleteIfExists(global::DripSharp.Runtime.JavaCompat.FileToPath(inFile1));
    global::DripSharp.Runtime.JavaCompat.DeleteIfExists(global::DripSharp.Runtime.JavaCompat.FileToPath(inFile2));
    global::DripSharp.Runtime.JavaCompat.DeleteIfExists(global::DripSharp.Runtime.JavaCompat.FileToPath(outFile));
  }

  internal virtual void TestPDFBox5198_2() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFA3A.pdf")) });
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFA3A.pdf")) });
    pdfMergerUtility.SetDestinationFileName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      "PDFA3A-merged2.pdf")));
    pdfMergerUtility.MergeDocuments(global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    this.CheckParts(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      "PDFA3A-merged2.pdf"))));
  }

  internal virtual void TestPDFBox5198_3() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFA3A.pdf")) });
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFA3A.pdf")) });
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFA3A.pdf")) });
    pdfMergerUtility.SetDestinationFileName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      "PDFA3A-merged3.pdf")));
    pdfMergerUtility.MergeDocuments(global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    this.CheckParts(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      "PDFA3A-merged3.pdf"))));
  }

  private void CheckParts(global::DripSharp.Runtime.JavaFile file) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)file });
      global::System.Exception __dripsharpPrimary_852_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot
          = doc.GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.PdfCarton.Cos.COSDictionary topDict
          = (global::DripSharp.PdfCarton.Cos.COSDictionary)(structureTreeRoot.GetK()!);
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Document,
          topDict.GetItem(global::DripSharp.PdfCarton.Cos.COSName.S), null);
        global::DripSharp.Testing.JavaAssertions.Equal(structureTreeRoot.GetCOSObject(),
          topDict.GetCOSDictionary(global::DripSharp.PdfCarton.Cos.COSName.P), null);
        global::DripSharp.PdfCarton.Cos.COSArray kArray
          = topDict.GetCOSArray(global::DripSharp.PdfCarton.Cos.COSName.K);
        global::DripSharp.Testing.JavaAssertions.Equal(doc.GetNumberOfPages(), kArray.Size(), null);
        for (int i = 0; (i < kArray.Size()); ++i) {
          global::DripSharp.PdfCarton.Cos.COSDictionary dict
            = (global::DripSharp.PdfCarton.Cos.COSDictionary)(kArray.GetObject(i)!);
          global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Part,
            dict.GetItem(global::DripSharp.PdfCarton.Cos.COSName.S), null);
          global::DripSharp.Testing.JavaAssertions.Equal(topDict,
            dict.GetCOSDictionary(global::DripSharp.PdfCarton.Cos.COSName.P), null);
        }
      } catch (global::System.Exception __dripsharpCaught_852_25_0) {
        __dripsharpPrimary_852_25_0 = __dripsharpCaught_852_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_852_25_0);
      }
    }
  }

  private void CheckForPageOrphans(global::DripSharp.PdfCarton.PdModel.PDDocument doc) {
    global::DripSharp.PdfCarton.PdModel.PDPageTree pageTree = doc.GetPages();
    global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot
      = doc.GetDocumentCatalog().GetStructureTreeRoot();
    this.CheckElement(pageTree, structureTreeRoot.GetParentTree().GetCOSObject(),
      structureTreeRoot.GetCOSObject());
    global::DripSharp.Testing.JavaAssertions.NotNull(structureTreeRoot.GetK(), null);
    this.CheckElement(pageTree, structureTreeRoot.GetK(), structureTreeRoot.GetCOSObject());
    this.CheckForIDTreeOrphans(pageTree, structureTreeRoot);
    this.CheckParentTreeAgainstK(structureTreeRoot);
  }

  private void CheckParentTreeAgainstK(global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot) {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter elementCounter
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.ElementCounter(this);
    elementCounter.Walk(structureTreeRoot.GetK());
    global::System.Collections.Generic.IDictionary<int,
      global::DripSharp.PdfCarton.PdModel.Common.COSObjectable> numberTreeAsMap
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot.GetParentTree());
    foreach (global::DripSharp.Runtime.JavaMapEntry<int,
      global::DripSharp.PdfCarton.PdModel.Common.COSObjectable> entry in global::DripSharp.Runtime.JavaCompat.MapEntrySet(numberTreeAsMap)) {
      global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDParentTreeValue val
        = (global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDParentTreeValue)(entry.Value!);
      global::DripSharp.PdfCarton.Cos.COSBase @base = val.GetCOSObject();
      if ((@base is global::DripSharp.PdfCarton.Cos.COSArray)) {
        global::DripSharp.PdfCarton.Cos.COSArray array
          = (global::DripSharp.PdfCarton.Cos.COSArray)(@base!);
        for (int i = 0; (i < array.Size()); ++i) {
          global::DripSharp.PdfCarton.Cos.COSBase arrayElement = array.GetObject(i);
          if ((arrayElement is global::DripSharp.PdfCarton.Cos.COSDictionary)) {
            global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.CollectionContains(elementCounter.set,
              arrayElement), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("Element ",
              entry.Key), ":"), i), " from /ParentTree missing in /K ")));
          }
        }
      }
    }
  }

  private void CheckForIDTreeOrphans(global::DripSharp.PdfCarton.PdModel.PDPageTree pageTree,
    global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot) {
    global::DripSharp.PdfCarton.PdModel.Common.PDNameTreeNode<global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement> idTree
      = structureTreeRoot.GetIDTree();
    if ((idTree == default!)) {
      return;
    }
    global::System.Collections.Generic.IDictionary<string,
      global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement> map
      = global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetIDTreeAsMap(idTree);
    foreach (global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement element in map.Values) {
      if ((element.GetPage() != default!)) {
        this.CheckForPage(pageTree, element);
      }
      if (!global::DripSharp.Runtime.JavaCompat.ListIsEmpty(element.GetKids())) {
        this.CheckElement(pageTree,
          element.GetCOSObject().GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.K),
          element.GetCOSObject());
      }
    }
  }

  private void CreateSimpleFile(global::DripSharp.Runtime.JavaFile file) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_933_25_0 = null!;
      try {
        doc.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        global::DripSharp.Runtime.JavaFileBridge.Call(doc, "Save",
          new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)file });
      } catch (global::System.Exception __dripsharpCaught_933_25_0) {
        __dripsharpPrimary_933_25_0 = __dripsharpCaught_933_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_933_25_0);
      }
    }
  }

  internal class ElementCounter {
    internal int cnt = 0;

    internal readonly global::System.Collections.Generic.ISet<global::DripSharp.PdfCarton.Cos.COSBase> set
      = new global::System.Collections.Generic.HashSet<global::DripSharp.PdfCarton.Cos.COSBase>();

    internal virtual void Walk(global::DripSharp.PdfCarton.Cos.COSBase @base) {
      if ((@base is global::DripSharp.PdfCarton.Cos.COSArray)) {
        foreach (global::DripSharp.PdfCarton.Cos.COSBase __foreachValue_base2__949_30 in (global::DripSharp.PdfCarton.Cos.COSArray)(@base!)) {
          global::DripSharp.PdfCarton.Cos.COSBase base2__949_30 = __foreachValue_base2__949_30; {
            if ((base2__949_30 is global::DripSharp.PdfCarton.Cos.COSObject)) {
              base2__949_30
                = ((global::DripSharp.PdfCarton.Cos.COSObject)(base2__949_30!)).GetObject();
            }
            this.Walk(base2__949_30);
          }
        }
      } else {
        if ((@base is global::DripSharp.PdfCarton.Cos.COSDictionary)) {
          global::DripSharp.PdfCarton.Cos.COSDictionary kdict
            = (global::DripSharp.PdfCarton.Cos.COSDictionary)(@base!);
          if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.Pg)) {
            ++(this.cnt);
            this.set.Add(kdict);
          } else {
            if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.K)) {
              global::DripSharp.PdfCarton.Cos.COSArray kidArray
                = kdict.GetCOSArray(global::DripSharp.PdfCarton.Cos.COSName.K);
              if ((kidArray != default!)) {
                for (int i = 0; (i < kidArray.Size()); ++i) {
                  global::DripSharp.PdfCarton.Cos.COSBase base2__975_37 = kidArray.GetObject(i);
                  if ((((base2__975_37 is global::DripSharp.PdfCarton.Cos.COSDictionary)
                    && ((global::DripSharp.PdfCarton.Cos.COSDictionary)(base2__975_37!)).ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.Pg))
                    && ((global::DripSharp.PdfCarton.Cos.COSDictionary)(base2__975_37!)).ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.Mcid))) {
                    ++(this.cnt);
                    this.set.Add(kdict);
                    break;
                  }
                }
              }
            }
          }
          if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.K)) {
            this.Walk(kdict.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.K));
          }
        }
      }
    }

    private static readonly bool __UpstreamBeforeAll;

    private static bool __RunUpstreamBeforeAll() {
      SetUp();
      return true;
    }

    static ElementCounter() {
      __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }

    private readonly global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest __outer;

    internal ElementCounter(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest __outer) {
      this.__outer = __outer;
    }
  }

  private void CheckElement(global::DripSharp.PdfCarton.PdModel.PDPageTree pageTree,
    global::DripSharp.PdfCarton.Cos.COSBase @base,
    global::DripSharp.PdfCarton.Cos.COSDictionary parentDict) {
    if ((@base is global::DripSharp.PdfCarton.Cos.COSArray)) {
      foreach (global::DripSharp.PdfCarton.Cos.COSBase __foreachValue_base2 in (global::DripSharp.PdfCarton.Cos.COSArray)(@base!)) {
        global::DripSharp.PdfCarton.Cos.COSBase base2 = __foreachValue_base2; {
          if ((base2 is global::DripSharp.PdfCarton.Cos.COSObject)) {
            base2 = ((global::DripSharp.PdfCarton.Cos.COSObject)(base2!)).GetObject();
          }
          this.CheckElement(pageTree, base2, parentDict);
        }
      }
    } else {
      if ((@base is global::DripSharp.PdfCarton.Cos.COSDictionary)) {
        global::DripSharp.PdfCarton.Cos.COSDictionary kdict
          = (global::DripSharp.PdfCarton.Cos.COSDictionary)(@base!);
        if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.Pg)) {
          global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement structureElement
            = new global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement(kdict);
          this.CheckForPage(pageTree, structureElement);
        }
        if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.K)) {
          this.CheckElement(pageTree,
            kdict.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.K), kdict);
          global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureNode node
            = global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureNode.Create(kdict);
          foreach (object obj__1029_29 in node.GetKids()) {
            if ((obj__1029_29 is global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement)) {
              global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureNode parent
                = ((global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement)(obj__1029_29!)).GetParent();
              global::DripSharp.Testing.JavaAssertions.Same(parent.GetCOSObject(), kdict, null);
            }
          }
          return;
        }
        if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.Kids)) {
          this.CheckElement(pageTree,
            kdict.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Kids), kdict);
        } else {
          if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.Nums)) {
            this.CheckElement(pageTree,
              kdict.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Nums), kdict);
          }
        }
        if ((global::DripSharp.PdfCarton.Cos.COSName.Objr.Equals(kdict.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Type))
          || global::DripSharp.PdfCarton.Cos.COSName.Mcr.Equals(kdict.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Type)))) {
          global::DripSharp.Testing.JavaAssertions.False(((kdict.GetCOSDictionary(global::DripSharp.PdfCarton.Cos.COSName.Pg)
            == default!) && (parentDict.GetCOSDictionary(global::DripSharp.PdfCarton.Cos.COSName.Pg)
            == default!)), null);
        }
        if (kdict.ContainsKey(global::DripSharp.PdfCarton.Cos.COSName.Obj)) {
          global::DripSharp.PdfCarton.Cos.COSDictionary obj__1059_31
            = (global::DripSharp.PdfCarton.Cos.COSDictionary)(kdict.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Obj)!);
          global::DripSharp.PdfCarton.Cos.COSBase type
            = obj__1059_31.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Type);
          global::DripSharp.PdfCarton.Cos.COSBase subtype
            = obj__1059_31.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Subtype);
          if ((global::DripSharp.PdfCarton.Cos.COSName.Annot.Equals(type)
            || global::DripSharp.PdfCarton.Cos.COSName.Link.Equals(subtype))) {
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation annotation
              = global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation.CreateAnnotation(obj__1059_31);
            global::DripSharp.PdfCarton.PdModel.PDPage page = annotation.GetPage();
            if ((annotation is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)) {
              global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link
                = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(annotation!);
              global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDDestination destination
                = link.GetDestination();
              if ((destination == default!)) {
                global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDAction action
                  = link.GetAction();
                if ((action is global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)) {
                  global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo goToAction
                    = (global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(action!);
                  destination = goToAction.GetDestination();
                }
              }
              if ((destination is global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)) {
                global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pageDestination
                  = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(destination!);
                global::DripSharp.PdfCarton.PdModel.PDPage destPage = pageDestination.GetPage();
                if ((destPage != default!)) {
                  global::DripSharp.Testing.JavaAssertions.NotEqual(unchecked(-1),
                    pageTree.IndexOf(destPage),
                    global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                    global::DripSharp.Runtime.JavaCompat.Concat("Annotation destination page is not in the page tree: ",
                    destPage)));
                }
              }
            }
            if (((page != default!) && (pageTree.IndexOf(page) == unchecked(-1)))) {
              global::DripSharp.PdfCarton.Cos.COSBase item
                = kdict.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Obj);
              if ((item is global::DripSharp.PdfCarton.Cos.COSObject)) {
                global::DripSharp.Testing.JavaAssertions.NotEqual(unchecked(-1),
                  pageTree.IndexOf(page),
                  global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                  global::DripSharp.Runtime.JavaCompat.Concat("Annotation page is not in the page tree: ",
                  item)));
              } else {
                global::DripSharp.Testing.JavaAssertions.NotEqual(unchecked(-1),
                  pageTree.IndexOf(page),
                  global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
                  "Annotation page is not in the page tree"));
              }
            }
          } else {
            global::DripSharp.Testing.JavaAssertions.Fail("Assertion failed.");
          }
        }
      }
    }
  }

  private void CheckMergeIdentical(string filename1, string filename2, string mergeFilename,
    global::DripSharp.PdfCarton.IO.RandomAccessStreamCache.StreamCacheCreateFunction streamCache) {
    int src1PageCount;
    global::DripSharp.PdfCarton.Drawing.Bitmap[] src1ImageTab; {
      global::DripSharp.PdfCarton.PdModel.PDDocument srcDoc1
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo), typeof(string) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename1)),
          (string)((string)default!) });
      global::System.Exception __dripsharpPrimary_1124_25_0 = null!;
      try {
        src1PageCount = srcDoc1.GetNumberOfPages();
        global::DripSharp.PdfCarton.Rendering.PDFRenderer src1PdfRenderer
          = new global::DripSharp.PdfCarton.Rendering.PDFRenderer(srcDoc1);
        src1ImageTab = new global::DripSharp.PdfCarton.Drawing.Bitmap[src1PageCount];
        for (int page__1129_22 = 0; (page__1129_22 < src1PageCount); ++page__1129_22) {
          src1ImageTab[page__1129_22] = src1PdfRenderer.RenderImageWithDPI(page__1129_22,
            (float)(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.DPI));
        }
      } catch (global::System.Exception __dripsharpCaught_1124_25_0) {
        __dripsharpPrimary_1124_25_0 = __dripsharpCaught_1124_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(srcDoc1, __dripsharpPrimary_1124_25_0);
      }
    }
    int src2PageCount;
    global::DripSharp.PdfCarton.Drawing.Bitmap[] src2ImageTab; {
      global::DripSharp.PdfCarton.PdModel.PDDocument srcDoc2
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo), typeof(string) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename2)),
          (string)((string)default!) });
      global::System.Exception __dripsharpPrimary_1137_25_0 = null!;
      try {
        src2PageCount = srcDoc2.GetNumberOfPages();
        global::DripSharp.PdfCarton.Rendering.PDFRenderer src2PdfRenderer
          = new global::DripSharp.PdfCarton.Rendering.PDFRenderer(srcDoc2);
        src2ImageTab = new global::DripSharp.PdfCarton.Drawing.Bitmap[src2PageCount];
        for (int page__1142_22 = 0; (page__1142_22 < src2PageCount); ++page__1142_22) {
          src2ImageTab[page__1142_22] = src2PdfRenderer.RenderImageWithDPI(page__1142_22,
            (float)(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.DPI));
        }
      } catch (global::System.Exception __dripsharpCaught_1137_25_0) {
        __dripsharpPrimary_1137_25_0 = __dripsharpCaught_1137_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(srcDoc2, __dripsharpPrimary_1137_25_0);
      }
    }
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename1)) });
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename2)) });
    pdfMergerUtility.SetDestinationFileName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      mergeFilename)));
    pdfMergerUtility.MergeDocuments(streamCache); {
      global::DripSharp.PdfCarton.PdModel.PDDocument mergedDoc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo), typeof(string) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", mergeFilename)),
          (string)((string)default!) });
      global::System.Exception __dripsharpPrimary_1154_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.Rendering.PDFRenderer mergePdfRenderer
          = new global::DripSharp.PdfCarton.Rendering.PDFRenderer(mergedDoc);
        int mergePageCount = mergedDoc.GetNumberOfPages();
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked((src1PageCount + src2PageCount)),
          mergePageCount, null);
        for (int page__1160_22 = 0; (page__1160_22 < src1PageCount); ++page__1160_22) {
          global::DripSharp.PdfCarton.Drawing.Bitmap bim__1162_31
            = mergePdfRenderer.RenderImageWithDPI(page__1160_22,
            (float)(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.DPI));
          this.CheckImagesIdentical(bim__1162_31, src1ImageTab[page__1160_22]);
        }
        for (int page__1165_22 = 0; (page__1165_22 < src2PageCount); ++page__1165_22) {
          int mergePage = unchecked((page__1165_22 + src1PageCount));
          global::DripSharp.PdfCarton.Drawing.Bitmap bim__1168_31
            = mergePdfRenderer.RenderImageWithDPI(mergePage,
            (float)(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.DPI));
          this.CheckImagesIdentical(bim__1168_31, src2ImageTab[page__1165_22]);
        }
      } catch (global::System.Exception __dripsharpCaught_1154_25_0) {
        __dripsharpPrimary_1154_25_0 = __dripsharpCaught_1154_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(mergedDoc, __dripsharpPrimary_1154_25_0);
      }
    }
  }

  private void CheckImagesIdentical(global::DripSharp.PdfCarton.Drawing.Bitmap bim1,
    global::DripSharp.PdfCarton.Drawing.Bitmap bim2) {
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim1),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim2), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim1),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim2), null);
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim1);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim1);
    for (int i = 0; (i < w); ++i) {
      for (int j = 0; (j < h); ++j) {
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim1,
          i, j), global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim2, i, j), null);
      }
    }
  }

  private void CheckForPage(global::DripSharp.PdfCarton.PdModel.PDPageTree pageTree,
    global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureElement structureElement) {
    global::DripSharp.PdfCarton.PdModel.PDPage page = structureElement.GetPage();
    if ((page != default!)) {
      global::DripSharp.Testing.JavaAssertions.NotEqual(unchecked(-1), pageTree.IndexOf(page),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "Page is not in the page tree"));
    }
  }

  internal virtual void TestSplitWithStructureTree() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")) });
      global::System.Exception __dripsharpPrimary_1201_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        splitter.SetStartPage(1);
        splitter.SetEndPage(2);
        splitter.SetSplitAtPage(2);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null); {
          global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc
            = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult, 0);
          global::System.Exception __dripsharpPrimary_1209_29_0 = null!;
          try {
            global::DripSharp.Testing.JavaAssertions.Equal(2, dstDoc.GetNumberOfPages(), null);
            this.CheckForPageOrphans(dstDoc);
            global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot
              = dstDoc.GetDocumentCatalog().GetStructureTreeRoot();
            global::DripSharp.Testing.JavaAssertions.Equal(126,
              global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetIDTreeAsMap(structureTreeRoot.GetIDTree())),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(2,
              global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot.GetParentTree())),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(6,
              global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot.GetRoleMap()), null);
          } catch (global::System.Exception __dripsharpCaught_1209_29_0) {
            __dripsharpPrimary_1209_29_0 = __dripsharpCaught_1209_29_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dstDoc,
              __dripsharpPrimary_1209_29_0);
          }
        }
      } catch (global::System.Exception __dripsharpCaught_1201_25_0) {
        __dripsharpPrimary_1201_25_0 = __dripsharpCaught_1201_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1201_25_0);
      }
    }
  }

  internal virtual void TestSplitWithStructureTreeAndDestinations() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5762-722238.pdf")) });
      global::System.Exception __dripsharpPrimary_1226_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        splitter.SetStartPage(1);
        splitter.SetEndPage(2);
        splitter.SetSplitAtPage(2);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null); {
          global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc
            = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult, 0);
          global::System.Exception __dripsharpPrimary_1234_29_0 = null!;
          try {
            global::DripSharp.Testing.JavaAssertions.Equal(2, dstDoc.GetNumberOfPages(), null);
            this.CheckForPageOrphans(dstDoc);
            global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot
              = dstDoc.GetDocumentCatalog().GetStructureTreeRoot();
            global::DripSharp.Testing.JavaAssertions.Equal(7,
              global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot.GetParentTree())),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(4,
              global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot.GetRoleMap()), null);
            global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations
              = dstDoc.GetPage(0).GetAnnotations();
            global::DripSharp.Testing.JavaAssertions.Equal(5,
              global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link1
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              0)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link2
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              1)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link3
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              2)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link4
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              3)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link5
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              4)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd1
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link1.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd2
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link2.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd3
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link3.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd4
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link4.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd5
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link5.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.PDPageTree pageTree = dstDoc.GetPages();
            global::DripSharp.Testing.JavaAssertions.Equal(0, pageTree.IndexOf(pd1.GetPage()),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(1, pageTree.IndexOf(pd2.GetPage()),
              null);
            global::DripSharp.Testing.JavaAssertions.Null(pd3.GetPage(), null);
            global::DripSharp.Testing.JavaAssertions.Null(pd4.GetPage(), null);
            global::DripSharp.Testing.JavaAssertions.Null(pd5.GetPage(), null);
          } catch (global::System.Exception __dripsharpCaught_1234_29_0) {
            __dripsharpPrimary_1234_29_0 = __dripsharpCaught_1234_29_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dstDoc,
              __dripsharpPrimary_1234_29_0);
          }
        }
      } catch (global::System.Exception __dripsharpCaught_1226_25_0) {
        __dripsharpPrimary_1226_25_0 = __dripsharpCaught_1226_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1226_25_0);
      }
    }
  }

  internal virtual void TestSplitWithStructureTreeAndDestinationsAndRemovedAnnotations() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5762-722238.pdf")) });
      global::System.Exception __dripsharpPrimary_1281_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        foreach (global::DripSharp.PdfCarton.PdModel.PDPage page in doc.GetPages()) {
          page.SetAnnotations(global::System.Array.Empty<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation>());
        }
        splitter.SetStartPage(1);
        splitter.SetEndPage(2);
        splitter.SetSplitAtPage(2);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null); {
          global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc
            = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult, 0);
          global::System.Exception __dripsharpPrimary_1293_29_0 = null!;
          try {
            global::DripSharp.Testing.JavaAssertions.Equal(2, dstDoc.GetNumberOfPages(), null);
            this.CheckForPageOrphans(dstDoc);
          } catch (global::System.Exception __dripsharpCaught_1293_29_0) {
            __dripsharpPrimary_1293_29_0 = __dripsharpCaught_1293_29_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dstDoc,
              __dripsharpPrimary_1293_29_0);
          }
        }
      } catch (global::System.Exception __dripsharpCaught_1281_25_0) {
        __dripsharpPrimary_1281_25_0 = __dripsharpCaught_1281_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1281_25_0);
      }
    }
  }

  internal virtual void TestSinglePageSplit() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5792-240045.pdf")) });
      global::System.Exception __dripsharpPrimary_1310_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        splitter.SetSplitAtPage(1);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(6,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null);
        foreach (global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc__1316_29 in splitResult) {
          global::DripSharp.Testing.JavaAssertions.Equal(1, dstDoc__1316_29.GetNumberOfPages(),
            null);
          this.CheckForPageOrphans(dstDoc__1316_29);
          foreach (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation ann in dstDoc__1316_29.GetPage(0).GetAnnotations()) {
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(ann!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo action
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link.GetAction()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination destination
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(action.GetDestination()!);
            global::DripSharp.Testing.JavaAssertions.Null(destination.GetPage(), null);
          }
        }
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot1
          = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult,
          0).GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.Testing.JavaAssertions.Equal(6,
          global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot1.GetParentTree())),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot1.GetRoleMap()), null);
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot2
          = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult,
          1).GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.Testing.JavaAssertions.Equal(6,
          global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot2.GetParentTree())),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot2.GetRoleMap()), null);
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot3
          = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult,
          2).GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.Testing.JavaAssertions.Equal(6,
          global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot3.GetParentTree())),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(4,
          global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot3.GetRoleMap()), null);
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot4
          = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult,
          3).GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.Testing.JavaAssertions.Equal(5,
          global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot4.GetParentTree())),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(4,
          global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot4.GetRoleMap()), null);
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot5
          = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult,
          4).GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot5.GetParentTree())),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(6,
          global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot5.GetRoleMap()), null);
        global::DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure.PDStructureTreeRoot structureTreeRoot6
          = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult,
          5).GetDocumentCatalog().GetStructureTreeRoot();
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.MapCount(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot6.GetParentTree())),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(7,
          global::DripSharp.Runtime.JavaCompat.MapCount(structureTreeRoot6.GetRoleMap()), null);
        foreach (global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc__1346_29 in splitResult) {
          dstDoc__1346_29.Dispose();
        }
      } catch (global::System.Exception __dripsharpCaught_1310_25_0) {
        __dripsharpPrimary_1310_25_0 = __dripsharpCaught_1310_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1310_25_0);
      }
    }
  }

  internal virtual void TestSplitWithPopupAnnotations() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5809-509329.pdf")) });
      global::System.Exception __dripsharpPrimary_1356_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        splitter.SetStartPage(3);
        splitter.SetEndPage(3);
        splitter.SetSplitAtPage(1);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations;
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationText annotationText3;
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationPopup annotationPopup4;
        {
          global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc
            = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult, 0);
          global::System.Exception __dripsharpPrimary_1367_29_0 = null!;
          try {
            this.CheckForPageOrphans(dstDoc);
            global::DripSharp.Testing.JavaAssertions.Equal(1, dstDoc.GetNumberOfPages(), null);
            annotations = dstDoc.GetPage(0).GetAnnotations();
            global::DripSharp.Testing.JavaAssertions.Equal(5,
              global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
            annotationText3
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationText)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              3)!);
            annotationPopup4
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationPopup)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              4)!);
            global::DripSharp.Testing.JavaAssertions.Equal(annotationText3.GetPopup(),
              annotationPopup4, null);
            global::DripSharp.Testing.JavaAssertions.Equal(annotationPopup4.GetParent(),
              annotationText3, null);
            global::DripSharp.Testing.JavaAssertions.Equal(annotationText3.GetPage(),
              dstDoc.GetPage(0), null);
          } catch (global::System.Exception __dripsharpCaught_1367_29_0) {
            __dripsharpPrimary_1367_29_0 = __dripsharpCaught_1367_29_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dstDoc,
              __dripsharpPrimary_1367_29_0);
          }
        }
        annotations = doc.GetPage(2).GetAnnotations();
        global::DripSharp.Testing.JavaAssertions.Equal(5,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
        annotationText3
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationText)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
          3)!);
        annotationPopup4
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationPopup)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
          4)!);
        global::DripSharp.Testing.JavaAssertions.Equal(annotationText3.GetPopup(), annotationPopup4,
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(annotationPopup4.GetParent(),
          annotationText3, null);
        global::DripSharp.Testing.JavaAssertions.Equal(annotationText3.GetPage(), doc.GetPage(2),
          null);
      } catch (global::System.Exception __dripsharpCaught_1356_25_0) {
        __dripsharpPrimary_1356_25_0 = __dripsharpCaught_1356_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1356_25_0);
      }
    }
  }

  internal virtual void TestSplitWithBrokenDestination() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5811-362972.pdf")) });
      global::System.Exception __dripsharpPrimary_1393_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        splitter.SetStartPage(2);
        splitter.SetEndPage(2);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations;
        {
          global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc
            = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult, 0);
          global::System.Exception __dripsharpPrimary_1401_29_0 = null!;
          try {
            this.CheckForPageOrphans(dstDoc);
            global::DripSharp.Testing.JavaAssertions.Equal(1, dstDoc.GetNumberOfPages(), null);
            annotations = dstDoc.GetPage(0).GetAnnotations();
            global::DripSharp.Testing.JavaAssertions.Equal(1,
              global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link__1407_34
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              0)!);
            global::DripSharp.Testing.JavaAssertions.Null(link__1407_34.GetDestination(), null);
          } catch (global::System.Exception __dripsharpCaught_1401_29_0) {
            __dripsharpPrimary_1401_29_0 = __dripsharpCaught_1401_29_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dstDoc,
              __dripsharpPrimary_1401_29_0);
          }
        }
        annotations = doc.GetPage(1).GetAnnotations();
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link__1413_30
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
          0)!);
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => { link__1413_30.GetDestination(); }, null);
      } catch (global::System.Exception __dripsharpCaught_1393_25_0) {
        __dripsharpPrimary_1393_25_0 = __dripsharpCaught_1393_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1393_25_0);
      }
    }
  }

  internal virtual void TestSplitWithNamedDestinations() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5840-410609.pdf")) });
      global::System.Exception __dripsharpPrimary_1421_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        splitter.SetSplitAtPage(6);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations;
        {
          global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc
            = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult, 0);
          global::System.Exception __dripsharpPrimary_1428_29_0 = null!;
          try {
            this.CheckForPageOrphans(dstDoc);
            global::DripSharp.Testing.JavaAssertions.Equal(6, dstDoc.GetNumberOfPages(), null);
            annotations = dstDoc.GetPage(0).GetAnnotations();
            global::DripSharp.Testing.JavaAssertions.Equal(5,
              global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link1
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              0)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link2
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              1)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link3
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              2)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link4
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              3)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link5
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              4)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd1
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link1.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd2
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link2.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd3
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link3.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd4
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link4.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination pd5
              = (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDPageDestination)(((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link5.GetAction()!)).GetDestination()!);
            global::DripSharp.PdfCarton.PdModel.PDPageTree pageTree = dstDoc.GetPages();
            global::DripSharp.Testing.JavaAssertions.Equal(0, pageTree.IndexOf(pd1.GetPage()),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(1, pageTree.IndexOf(pd2.GetPage()),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(3, pageTree.IndexOf(pd3.GetPage()),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(3, pageTree.IndexOf(pd4.GetPage()),
              null);
            global::DripSharp.Testing.JavaAssertions.Equal(5, pageTree.IndexOf(pd5.GetPage()),
              null);
            global::DripSharp.Testing.JavaAssertions.NotNull(dstDoc.GetDocumentCatalog().GetMetadata(),
              null);
            global::DripSharp.Runtime.JavaByteArrayOutputStream baos
              = new global::DripSharp.Runtime.JavaByteArrayOutputStream();
            dstDoc.Save(baos);
            global::DripSharp.PdfCarton.PdModel.PDDocument reloadedDoc
              = global::DripSharp.PdfCarton.Loader.LoadPDF(baos.ToArray());
            global::DripSharp.Testing.JavaAssertions.NotNull(reloadedDoc.GetDocumentCatalog().GetMetadata(),
              null);
            reloadedDoc.Dispose();
          } catch (global::System.Exception __dripsharpCaught_1428_29_0) {
            __dripsharpPrimary_1428_29_0 = __dripsharpCaught_1428_29_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dstDoc,
              __dripsharpPrimary_1428_29_0);
          }
        }
        annotations = doc.GetPage(0).GetAnnotations();
        global::DripSharp.Testing.JavaAssertions.Equal(5,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink link
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
          0)!);
        global::DripSharp.Testing.JavaAssertions.True((((global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionGoTo)(link.GetAction()!)).GetDestination() is global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination.PDNamedDestination),
          null);
      } catch (global::System.Exception __dripsharpCaught_1421_25_0) {
        __dripsharpPrimary_1421_25_0 = __dripsharpCaught_1421_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1421_25_0);
      }
    }
  }

  internal virtual void TestSplitWithPgEntryAtTheTop() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-6009.pdf")) });
      global::System.Exception __dripsharpPrimary_1483_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        splitter.SetSplitAtPage(1);
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null);
        foreach (global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc in splitResult) {
          global::DripSharp.Testing.JavaAssertions.Equal(1, dstDoc.GetNumberOfPages(), null);
          this.CheckWithNumberTree(dstDoc);
          this.CheckForPageOrphans(dstDoc);
        }
        global::DripSharp.Runtime.JavaCompat.ForEach(splitResult,
          global::DripSharp.PdfCarton.IO.IOUtils.CloseQuietly);
      } catch (global::System.Exception __dripsharpCaught_1483_25_0) {
        __dripsharpPrimary_1483_25_0 = __dripsharpCaught_1483_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1483_25_0);
      }
    }
  }

  internal virtual void TestSplitWithOrphanPopupAnnotation() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.SRCDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "PDFBOX-6018-099267-p9-OrphanPopups.pdf")) });
      global::System.Exception __dripsharpPrimary_1509_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.MultiPdf.Splitter splitter
          = new global::DripSharp.PdfCarton.MultiPdf.Splitter();
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.PDDocument> splitResult
          = splitter.Split(doc);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(splitResult), null); {
          global::DripSharp.PdfCarton.PdModel.PDDocument dstDoc
            = global::DripSharp.Runtime.JavaCompat.ListGet(splitResult, 0);
          global::System.Exception __dripsharpPrimary_1514_29_0 = null!;
          try {
            global::DripSharp.Testing.JavaAssertions.Equal(1, dstDoc.GetNumberOfPages(), null);
            global::DripSharp.PdfCarton.PdModel.PDPage page = dstDoc.GetPage(0);
            global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations
              = page.GetAnnotations();
            global::DripSharp.Testing.JavaAssertions.Equal(2,
              global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationText ann0
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationText)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              0)!);
            global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationText ann1
              = (global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationText)(global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
              1)!);
            global::DripSharp.Testing.JavaAssertions.Equal(page, ann0.GetPage(), null);
            global::DripSharp.Testing.JavaAssertions.Equal(page, ann1.GetPage(), null);
            global::DripSharp.Testing.JavaAssertions.Equal(ann0, ann0.GetPopup().GetParent(), null);
            global::DripSharp.Testing.JavaAssertions.Equal(ann1, ann1.GetPopup().GetParent(), null);
          } catch (global::System.Exception __dripsharpCaught_1514_29_0) {
            __dripsharpPrimary_1514_29_0 = __dripsharpCaught_1514_29_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dstDoc,
              __dripsharpPrimary_1514_29_0);
          }
        }
      } catch (global::System.Exception __dripsharpCaught_1509_25_0) {
        __dripsharpPrimary_1509_25_0 = __dripsharpCaught_1509_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_1509_25_0);
      }
    }
  }

  internal virtual void TestOutlinesSelfParent() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-5939-google-docs-1.pdf")) });
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "PDFBOX-5939-google-docs-1.pdf")) });
    pdfMergerUtility.SetDestinationFileName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      "PDFBOX-5939-google-docs-result.pdf")));
    pdfMergerUtility.MergeDocuments(global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    {
      global::DripSharp.PdfCarton.PdModel.PDDocument mergedDoc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "PDFBOX-5939-google-docs-result.pdf")) });
      global::System.Exception __dripsharpPrimary_1545_25_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal(2, mergedDoc.GetNumberOfPages(), null);
      } catch (global::System.Exception __dripsharpCaught_1545_25_0) {
        __dripsharpPrimary_1545_25_0 = __dripsharpCaught_1545_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(mergedDoc, __dripsharpPrimary_1545_25_0);
      }
    }
  }

  internal virtual void TestPDFBox515() {
    global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility pdfMergerUtility
      = new global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtility();
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "ComSquare1.pdf")) });
    global::DripSharp.Runtime.JavaFileBridge.Call(pdfMergerUtility, "AddSource",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETPDFDIR,
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Ghostscript1.pdf")) });
    pdfMergerUtility.SetDestinationFileName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR,
      "PDFBOX-515-result.pdf")));
    pdfMergerUtility.MergeDocuments(global::DripSharp.PdfCarton.IO.IOUtils.CreateMemoryOnlyStreamCache());
    {
      global::DripSharp.PdfCarton.PdModel.PDDocument mergedDoc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.MultiPdf.PDFMergerUtilityTest.TARGETTESTDIR),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-515-result.pdf")) });
      global::System.Exception __dripsharpPrimary_1568_25_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal(2, mergedDoc.GetNumberOfPages(), null);
        global::DripSharp.PdfCarton.Cos.COSDictionary imageDict
          = (global::DripSharp.PdfCarton.Cos.COSDictionary)(mergedDoc.GetDocumentInformation().GetCOSObject().GetCOSDictionary(global::DripSharp.PdfCarton.Cos.COSName.GetPDFName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "ImPDF"))).GetCOSDictionary(global::DripSharp.PdfCarton.Cos.COSName.GetPDFName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "Images"))).GetCOSArray(global::DripSharp.PdfCarton.Cos.COSName.Kids).GetObject(0)!);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject imageXObject
          = (global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject)(global::DripSharp.PdfCarton.PdModel.Graphics.PDXObject.CreateXObject(imageDict,
          new global::DripSharp.PdfCarton.PdModel.PDResources())!);
        global::DripSharp.PdfCarton.Drawing.Bitmap bim = imageXObject.GetImage();
        global::DripSharp.Testing.JavaAssertions.Equal(909,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim), null);
        global::DripSharp.Testing.JavaAssertions.Equal(233,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim), null);
      } catch (global::System.Exception __dripsharpCaught_1568_25_0) {
        __dripsharpPrimary_1568_25_0 = __dripsharpCaught_1568_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(mergedDoc, __dripsharpPrimary_1568_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_2730250012_d1db6b351412d01a() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestFileDeletion();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0289128527_f45d6e34427f1fa1() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestJpegCcitt();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1210741391_fe4bd69f160a86c9() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestMergeBogusStructParents1();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1210741392_24e0d4cc2d822626() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestMergeBogusStructParents2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1968833488_67ee094b85d6554d() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestMissingParentTreeNextKey();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2228919961_1197cb2a3202066a() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestOutlinesSelfParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0194179726_505a34b14a2ef30c() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestPDFBox515();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3782412825_333ea08bf7e45ebc() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestPDFBox5198_2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3782412826_d4dec97663a7d566() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestPDFBox5198_3();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4102406938_7341b477dad79083() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestPDFMergerOpenAction();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0236507570_38719d08e27c4f34() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestPDFMergerUtility();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3036767424_55658774211f152d() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestPDFMergerUtility2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1188797850_5bfb5f2bdbe1fb03() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestParentTree();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3908465521_3e075c0c080b9ebc() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSinglePageSplit();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3426129931_0b7bf34c90a2b8eb() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithBrokenDestination();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0123291408_426afa71901db395() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithNamedDestinations();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3303676261_8cd50f06b88f2911() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithOrphanPopupAnnotation();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2227100324_fec7c14b098696ff() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithPgEntryAtTheTop();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3563927942_97b6980fc9210bfb() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithPopupAnnotations();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0548235203_166bf49a5b7b8543() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithStructureTree();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0319976281_7ff63e6f9b44cb48() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithStructureTreeAndDestinations();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0014007042_47d54c371a419940() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestSplitWithStructureTreeAndDestinationsAndRemovedAnnotations();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2413164345_3f09b443aa369172() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMerge();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1793650713_6aa1fea6e5f8ef95() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMerge2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1793650714_1f2b8260c3f06ec7() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMerge3();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1793650715_bb59ce3c7228603d() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMerge4();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1793650716_9941846e91d10dfc() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMerge5();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1793650717_932b72512e223fed() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMerge6();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1793650718_201b2fd2c9279ca5() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMerge7();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0117167058_22e01653e6a5acff() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestStructureTreeMergeIDTree();
    } finally {
    }
  }

  private static readonly bool __UpstreamBeforeAll;

  private static bool __RunUpstreamBeforeAll() {
    SetUp();
    return true;
  }

  static PDFMergerUtilityTest() {
    TARGETPDFDIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/pdfs"));
    __UpstreamBeforeAll = __RunUpstreamBeforeAll();
  }
}
