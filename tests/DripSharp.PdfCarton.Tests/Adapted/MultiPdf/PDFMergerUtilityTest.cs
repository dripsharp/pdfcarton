// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.MultiPdf;

public class PDFMergerUtilityTest {
    const string SRCDIR = "src/test/resources/input/merge/";

    const string TARGETTESTDIR = "target/test-output/merge/";

    static readonly JavaFile TARGETPDFDIR;

    const int DPI = 96;

    internal static void SetUp() {
        Support.Mkdirs(Support.TestFile(Support.TestPath("pdfbox", TARGETTESTDIR)));
    }

    internal virtual void TestPDFMergerUtility() {
        CheckMergeIdentical(
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc01.decoded.pdf"),
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc02.decoded.pdf"),
            Support.TestPath("pdfbox", "GlobalResourceMergeTestResult1.pdf"),
            IOUtils.CreateMemoryOnlyStreamCache()
        );
        CheckMergeIdentical(
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc01.decoded.pdf"),
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc02.decoded.pdf"),
            Support.TestPath("pdfbox", "GlobalResourceMergeTestResult2.pdf"),
            IOUtils.CreateTempFileOnlyStreamCache()
        );
    }

    internal virtual void TestPDFMergerUtility2() {
        CheckMergeIdentical(
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc01.pdf"),
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc02.pdf"),
            Support.TestPath("pdfbox", "GlobalResourceMergeTestResult3.pdf"),
            IOUtils.CreateMemoryOnlyStreamCache()
        );
        CheckMergeIdentical(
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc01.pdf"),
            Support.TestPath("pdfbox", "PDFBox.GlobalResourceMergeTest.Doc02.pdf"),
            Support.TestPath("pdfbox", "GlobalResourceMergeTestResult4.pdf"),
            IOUtils.CreateTempFileOnlyStreamCache()
        );
    }

    internal virtual void TestJpegCcitt() {
        CheckMergeIdentical(
            Support.TestPath("pdfbox", "jpegrgb.pdf"),
            Support.TestPath("pdfbox", "multitiff.pdf"),
            Support.TestPath("pdfbox", "JpegMultiMergeTestResult.pdf"),
            IOUtils.CreateMemoryOnlyStreamCache()
        );
        CheckMergeIdentical(
            Support.TestPath("pdfbox", "jpegrgb.pdf"),
            Support.TestPath("pdfbox", "multitiff.pdf"),
            Support.TestPath("pdfbox", "JpegMultiMergeTestResult.pdf"),
            IOUtils.CreateTempFileOnlyStreamCache()
        );
    }

    internal virtual void TestPDFMergerOpenAction() {
        using (var doc1 = new PDDocument()) {
            doc1.AddPage(new PDPage());
            doc1.AddPage(new PDPage());
            doc1.AddPage(new PDPage());
            doc1.Save(
                JavaCompat.NewJavaFile(
                    Support.TestPath("pdfbox", TARGETTESTDIR),
                    Support.TestPath("pdfbox", "MergerOpenActionTest1.pdf")
                )
            );
        }
        PDPageDestination dest;

        using (var doc2 = new PDDocument()) {
            doc2.AddPage(new PDPage());
            doc2.AddPage(new PDPage());
            doc2.AddPage(new PDPage());
            dest = new PDPageFitDestination();
            dest.Page = doc2.GetPage(1);
            doc2.DocumentCatalog.OpenAction = dest;
            doc2.Save(
                JavaCompat.NewJavaFile(
                    Support.TestPath("pdfbox", TARGETTESTDIR),
                    Support.TestPath("pdfbox", "MergerOpenActionTest2.pdf")
                )
            );
        }
        var pdfMergerUtility = new PDFMergerUtility();
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "MergerOpenActionTest1.pdf")
            )
        );
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "MergerOpenActionTest2.pdf")
            )
        );
        pdfMergerUtility.DestinationFileName =
            Support.TestPath("pdfbox", $"{TARGETTESTDIR}MergerOpenActionTestResult.pdf");
        pdfMergerUtility.MergeDocuments(IOUtils.CreateMemoryOnlyStreamCache());

        using (var mergedDoc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "MergerOpenActionTestResult.pdf")
            )
        )) {
            var documentCatalog = mergedDoc.DocumentCatalog;
            dest = (PDPageDestination)documentCatalog.OpenAction;
            JavaAssertions.Equal(4, documentCatalog.Pages.IndexOf(dest.Page), null);
        }
    }

    internal virtual void TestStructureTreeMerge() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance.pdf")
            )
        );
        var elementCounter = new ElementCounter(this);
        elementCounter.Walk(src.DocumentCatalog.StructureTreeRoot.K);
        var singleCnt = elementCounter.cnt;
        var singleSetSize = elementCounter.set.Count;
        JavaAssertions.Equal(134, singleCnt, null);
        JavaAssertions.Equal(134, singleSetSize, null);
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance.pdf")
            )
        );
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance-merged.pdf")
            )
        );
        dst.Dispose();
        var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance-merged.pdf")
            )
        );
        elementCounter = new ElementCounter(this);
        elementCounter.Walk(doc.DocumentCatalog.StructureTreeRoot.K);
        JavaAssertions.Equal(singleCnt * 2, elementCounter.cnt, null);
        JavaAssertions.Equal(singleSetSize * 2, elementCounter.set.Count, null);
        CheckForPageOrphans(doc);
        doc.Dispose();
    }

    internal virtual void TestStructureTreeMerge2() {
        var pdfMergerUtility = new PDFMergerUtility();
        var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance.pdf")
            )
        );
        doc.DocumentCatalog.AcroForm.Flatten();
        doc.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance-flattened.pdf")
            )
        );
        var elementCounter = new ElementCounter(this);
        elementCounter.Walk(doc.DocumentCatalog.StructureTreeRoot.K);
        var singleCnt = elementCounter.cnt;
        var singleSetSize = elementCounter.set.Count;
        JavaAssertions.Equal(134, singleCnt, null);
        JavaAssertions.Equal(134, singleSetSize, null);
        doc.Dispose();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance-flattened.pdf")
            )
        );
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance-flattened.pdf")
            )
        );
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance-flattened-merged.pdf")
            )
        );
        dst.Dispose();
        doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance-flattened-merged.pdf")
            )
        );
        CheckForPageOrphans(doc);
        elementCounter = new ElementCounter(this);
        elementCounter.Walk(doc.DocumentCatalog.StructureTreeRoot.K);
        JavaAssertions.Equal(singleCnt * 2, elementCounter.cnt, null);
        JavaAssertions.Equal(singleSetSize * 2, elementCounter.set.Count, null);
        doc.Dispose();
    }

    internal virtual void TestStructureTreeMerge3() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4408.pdf"))
        );
        var elementCounter = new ElementCounter(this);
        elementCounter.Walk(src.DocumentCatalog.StructureTreeRoot.K);
        var singleCnt = elementCounter.cnt;
        var singleSetSize = elementCounter.set.Count;
        JavaAssertions.Equal(25, singleCnt, null);
        JavaAssertions.Equal(25, singleSetSize, null);
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4408.pdf"))
        );
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4408-merged.pdf")
            )
        );
        dst.Dispose();
        dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4408-merged.pdf")
            )
        );
        elementCounter = new ElementCounter(this);
        elementCounter.Walk(dst.DocumentCatalog.StructureTreeRoot.K);
        JavaAssertions.Equal(singleCnt * 2, elementCounter.cnt, null);
        JavaAssertions.Equal(singleSetSize * 2, elementCounter.set.Count, null);
        CheckWithNumberTree(dst);
        CheckForPageOrphans(dst);
        dst.Dispose();
        CheckStructTreeRootCount(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4408-merged.pdf")
            )
        );
    }

    internal virtual void TestStructureTreeMerge4() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")
            )
        );
        var elementCounter = new ElementCounter(this);
        elementCounter.Walk(src.DocumentCatalog.StructureTreeRoot.K);
        var singleCnt = elementCounter.cnt;
        var singleSetSize = elementCounter.set.Count;
        JavaAssertions.Equal(104, singleCnt, null);
        JavaAssertions.Equal(104, singleSetSize, null);
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")
            )
        );
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-001031-merged.pdf")
            )
        );
        dst.Dispose();
        dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-001031-merged.pdf")
            )
        );
        elementCounter = new ElementCounter(this);
        elementCounter.Walk(dst.DocumentCatalog.StructureTreeRoot.K);
        JavaAssertions.Equal(singleCnt * 2, elementCounter.cnt, null);
        JavaAssertions.Equal(singleSetSize * 2, elementCounter.set.Count, null);
        CheckWithNumberTree(dst);
        CheckForPageOrphans(dst);
        dst.Dispose();
        CheckStructTreeRootCount(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-001031-merged.pdf")
            )
        );
    }

    internal virtual void TestStructureTreeMerge5() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-054080.pdf")
            )
        );
        var elementCounter = new ElementCounter(this);
        elementCounter.Walk(src.DocumentCatalog.StructureTreeRoot.K);
        var singleCnt = elementCounter.cnt;
        var singleSetSize = elementCounter.set.Count;
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-054080.pdf")
            )
        );
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-054080-merged.pdf")
            )
        );
        dst.Dispose();
        dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-054080-merged.pdf")
            )
        );
        CheckWithNumberTree(dst);
        CheckForPageOrphans(dst);
        elementCounter = new ElementCounter(this);
        elementCounter.Walk(dst.DocumentCatalog.StructureTreeRoot.K);
        JavaAssertions.Equal(singleCnt * 2, elementCounter.cnt, null);
        JavaAssertions.Equal(singleSetSize * 2, elementCounter.set.Count, null);
        dst.Dispose();
        CheckStructTreeRootCount(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-054080-merged.pdf")
            )
        );
    }

    internal virtual void TestStructureTreeMerge6() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-4418-000671.pdf")
            )
        );
        var structureTreeRoot = src.DocumentCatalog.StructureTreeRoot;
        var parentTree = structureTreeRoot.ParentTree;
        var numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(parentTree);
        JavaAssertions.Equal(381, numberTreeAsMap.Count, null);
        JavaAssertions.Equal(
            743,
            JavaCompat.CollectionMax(JavaCompat.MapKeySet(numberTreeAsMap)) + 1,
            null
        );
        JavaAssertions.Equal(
            0,
            JavaCompat.CollectionMin(JavaCompat.MapKeySet(numberTreeAsMap)),
            null
        );
        JavaAssertions.Equal(743, structureTreeRoot.ParentTreeNextKey, null);
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-4418-000314.pdf")
            )
        );
        structureTreeRoot = dst.DocumentCatalog.StructureTreeRoot;
        parentTree = structureTreeRoot.ParentTree;
        numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(parentTree);
        JavaAssertions.Equal(7, numberTreeAsMap.Count, null);
        JavaAssertions.Equal(
            328,
            JavaCompat.CollectionMax(JavaCompat.MapKeySet(numberTreeAsMap)) + 1,
            null
        );
        JavaAssertions.Equal(
            321,
            JavaCompat.CollectionMin(JavaCompat.MapKeySet(numberTreeAsMap)),
            null
        );
        JavaAssertions.Equal(408, structureTreeRoot.ParentTreeNextKey, null);
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4418-merged.pdf")
            )
        );
        dst.Dispose();
        dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4418-merged.pdf")
            )
        );
        CheckWithNumberTree(dst);
        CheckForPageOrphans(dst);
        structureTreeRoot = dst.DocumentCatalog.StructureTreeRoot;
        parentTree = structureTreeRoot.ParentTree;
        numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(parentTree);
        JavaAssertions.Equal(unchecked(381 + 7), numberTreeAsMap.Count, null);
        JavaAssertions.Equal(
            unchecked(408 + 743),
            JavaCompat.CollectionMax(JavaCompat.MapKeySet(numberTreeAsMap)) + 1,
            null
        );
        JavaAssertions.Equal(
            321,
            JavaCompat.CollectionMin(JavaCompat.MapKeySet(numberTreeAsMap)),
            null
        );
        JavaAssertions.Equal(unchecked(408 + 743), structureTreeRoot.ParentTreeNextKey, null);
        dst.Dispose();
        CheckStructTreeRootCount(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4418-merged.pdf")
            )
        );
    }

    internal virtual void TestStructureTreeMerge7() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-4423-000746.pdf")
            )
        );
        var structureTreeRoot = src.DocumentCatalog.StructureTreeRoot;
        var parentTree = structureTreeRoot.ParentTree;
        var numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(parentTree);
        JavaAssertions.Equal(33, numberTreeAsMap.Count, null);
        JavaAssertions.Equal(
            64,
            JavaCompat.CollectionMax(JavaCompat.MapKeySet(numberTreeAsMap)) + 1,
            null
        );
        JavaAssertions.Equal(
            31,
            JavaCompat.CollectionMin(JavaCompat.MapKeySet(numberTreeAsMap)),
            null
        );
        JavaAssertions.Equal(126, structureTreeRoot.ParentTreeNextKey, null);
        var dst = new PDDocument();
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4423-merged.pdf")
            )
        );
        dst.Dispose();
        dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4423-merged.pdf")
            )
        );
        CheckWithNumberTree(dst);
        CheckForPageOrphans(dst);
        structureTreeRoot = dst.DocumentCatalog.StructureTreeRoot;
        parentTree = structureTreeRoot.ParentTree;
        numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(parentTree);
        JavaAssertions.Equal(33, numberTreeAsMap.Count, null);
        JavaAssertions.Equal(
            64,
            JavaCompat.CollectionMax(JavaCompat.MapKeySet(numberTreeAsMap)) + 1,
            null
        );
        JavaAssertions.Equal(
            31,
            JavaCompat.CollectionMin(JavaCompat.MapKeySet(numberTreeAsMap)),
            null
        );
        JavaAssertions.Equal(64, structureTreeRoot.ParentTreeNextKey, null);
        dst.Dispose();
        CheckStructTreeRootCount(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4423-merged.pdf")
            )
        );
    }

    internal virtual void TestMissingParentTreeNextKey() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-4418-000314.pdf")
            )
        );
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-4418-000314.pdf")
            )
        );
        dst.DocumentCatalog.StructureTreeRoot.COSObject.RemoveItem(COSName.ParentTreeNextKey);
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4418-000314-merged.pdf")
            )
        );
        dst.Dispose();
        dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4418-000314-merged.pdf")
            )
        );
        JavaAssertions.Equal(656, dst.DocumentCatalog.StructureTreeRoot.ParentTreeNextKey, null);
        dst.Dispose();
    }

    internal virtual void TestStructureTreeMergeIDTree() {
        var pdfMergerUtility = new PDFMergerUtility();
        var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")
            )
        );
        var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-054080.pdf")
            )
        );
        var srcIDTree = src.DocumentCatalog.StructureTreeRoot.IDTree;
        var srcIDTreeMap = PDFMergerUtility.GetIDTreeAsMap(srcIDTree);
        var dstIDTree = dst.DocumentCatalog.StructureTreeRoot.IDTree;
        var dstIDTreeMap = PDFMergerUtility.GetIDTreeAsMap(dstIDTree);
        var expectedTotal = srcIDTreeMap.Count + dstIDTreeMap.Count;
        JavaAssertions.Equal(192, expectedTotal, null);
        var emptyDest = new PDDocument();
        pdfMergerUtility.AppendDocument(emptyDest, src);
        src.Dispose();
        src = emptyDest;
        JavaAssertions.Equal(4, src.DocumentCatalog.StructureTreeRoot.ParentTreeNextKey, null);
        pdfMergerUtility.AppendDocument(dst, src);
        src.Dispose();
        dst.Save(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4416-IDTree-merged.pdf")
            )
        );
        dst.Dispose();
        dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4416-IDTree-merged.pdf")
            )
        );
        CheckWithNumberTree(dst);
        CheckForPageOrphans(dst);
        dstIDTree = dst.DocumentCatalog.StructureTreeRoot.IDTree;
        dstIDTreeMap = PDFMergerUtility.GetIDTreeAsMap(dstIDTree);
        JavaAssertions.Equal(expectedTotal, dstIDTreeMap.Count, null);
        dst.Dispose();
        CheckStructTreeRootCount(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-4416-IDTree-merged.pdf")
            )
        );
    }

    internal virtual void TestMergeBogusStructParents1() {
        var pdfMergerUtility = new PDFMergerUtility();
        using (var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4408.pdf"))
        ))
        using (var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4408.pdf"))
        )) {
            dst.DocumentCatalog.StructureTreeRoot = (PDStructureTreeRoot)null;
            dst.GetPage(0).StructParents = 9999;
            dst.GetPage(0).Annotations[0].StructParent = 9998;
            pdfMergerUtility.AppendDocument(dst, src);
            CheckWithNumberTree(dst);
            CheckForPageOrphans(dst);
        }
    }

    internal virtual void TestMergeBogusStructParents2() {
        var pdfMergerUtility = new PDFMergerUtility();
        using (var src = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4408.pdf"))
        ))
        using (var dst = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-4408.pdf"))
        )) {
            src.DocumentCatalog.StructureTreeRoot = (PDStructureTreeRoot)null;
            src.GetPage(0).StructParents = 9999;
            src.GetPage(0).Annotations[0].StructParent = 9998;
            pdfMergerUtility.AppendDocument(dst, src);
            CheckWithNumberTree(dst);
            CheckForPageOrphans(dst);
        }
    }

    internal virtual void TestParentTree() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-3999-GeneralForbearance.pdf")
            )
        )) {
            var structureTreeRoot = doc.DocumentCatalog.StructureTreeRoot;
            var parentTree = structureTreeRoot.ParentTree;
            parentTree.GetValue((int?)0);
            var numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(parentTree);
            JavaAssertions.Equal(31, numberTreeAsMap.Count, null);
            JavaAssertions.Equal(
                31,
                JavaCompat.CollectionMax(JavaCompat.MapKeySet(numberTreeAsMap)) + 1,
                null
            );
            JavaAssertions.Equal(
                0,
                JavaCompat.CollectionMin(JavaCompat.MapKeySet(numberTreeAsMap)),
                null
            );
            JavaAssertions.Equal(31, structureTreeRoot.ParentTreeNextKey, null);
        }
    }

    void CheckStructTreeRootCount(JavaFile file) {
        using (var pdf = Loader.LoadPDF(file)) {
            var structTreeRootObjects = pdf.Document.GetObjectsByType(COSName.StructTreeRoot);
            JavaAssertions.Equal(
                1,
                structTreeRootObjects.Count,
                Support.TestPath(
                    "pdfbox",
                    $"{file.ToString()} {JavaCompat.StringValueOf(structTreeRootObjects)}"
                )
            );
        }
    }

    internal virtual void CheckWithNumberTree(PDDocument document) {
        var documentCatalog = document.DocumentCatalog;
        JavaAssertions.NotEqual(-1, documentCatalog.StructureTreeRoot.ParentTreeNextKey, null);
        var parentTree = documentCatalog.StructureTreeRoot.ParentTree;
        var numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(parentTree);
        var keySet = JavaCompat.MapKeySet(numberTreeAsMap);
        var acroForm = documentCatalog.AcroForm;
        if (acroForm != null) {
            foreach (var field in acroForm.FieldTree) {
                foreach (var widget in field.Widgets) {
                    if (widget.StructParent >= 0) {
                        JavaAssertions.True(
                            keySet.Contains(widget.StructParent),
                            Support.TestPath(
                                "pdfbox",
                                $"field '{field.FullyQualifiedName}' /StructParent {widget.StructParent} missing in /ParentTree"
                            )
                        );
                    }
                }
            }
        }
        var pageTree = document.Pages;
        foreach (var page in pageTree) {
            var pageNum = pageTree.IndexOf(page) + 1;
            if (page.StructParents >= 0) {
                JavaAssertions.True(
                    keySet.Contains(page.StructParents),
                    Support.TestPath(
                        "pdfbox",
                        $"/StructParents {page.StructParents} from page {pageNum} not found in /ParentTree"
                    )
                );
                var obj = (PDParentTreeValue)JavaCompat.MapGet(numberTreeAsMap, page.StructParents);
                JavaAssertions.True(
                    obj.COSObject is COSArray,
                    Support.TestPath(
                        "pdfbox",
                        $"Expected array in page {pageNum}, got {JavaCompat.StringValueOf(((object)obj).GetType())}"
                    )
                );
                var array = (COSArray)obj.COSObject;
                var markedContentExtractor = new PDFMarkedContentExtractor();
                markedContentExtractor.ProcessPage(page);
                var markedContents = markedContentExtractor.MarkedContents;
                var set = JavaCompat.NewSortedSet<int>();
                foreach (var pdMarkedContent in markedContents) {
                    var pdmcProperties = pdMarkedContent.Properties;
                    if (pdmcProperties == null) {
                        continue;
                    }
                    var mcid = pdMarkedContent.MCID;
                    if (mcid >= 0) {
                        var dict = (COSDictionary)array.GetObject(mcid);
                        JavaAssertions.NotNull(dict, null);
                        set.Add(mcid);
                        var structureElemen = (PDStructureElement)PDStructureNode.Create(dict);
                        var kids = structureElemen.Kids;
                        bool found = false;
                        foreach (var kid in kids) {
                            if (kid is int && JavaCompat.UnboxObject<int>((int?)kid) == mcid) {
                                found = true;
                                break;
                            }
                            if (kid is PDMarkedContentReference) {
                                var mcr = (PDMarkedContentReference)kid;
                                if (mcid == mcr.MCID) {
                                    found = true;
                                    if (mcr.Page != null) {
                                        JavaAssertions.Equal(page, mcr.Page, null);
                                    } else {
                                        JavaAssertions.Equal(page, structureElemen.Page, null);
                                    }
                                    break;
                                }
                            }
                        }
                        JavaAssertions.True(
                            found,
                            Support.TestPath("pdfbox", $"page: {pageNum}, mcid: {mcid} not found")
                        );
                    }
                }
                JavaAssertions.True(
                    set.Count == 0 || Enumerable.Last(set) <= array.Count - 1,
                    null
                );
            }
            foreach (var ann in page.Annotations) {
                if (ann.StructParent >= 0) {
                    JavaAssertions.True(
                        keySet.Contains(ann.StructParent),
                        Support.TestPath(
                            "pdfbox",
                            $"/StructParent {ann.StructParent} missing in /ParentTree"
                        )
                    );
                }
            }
        }
    }

    internal virtual void TestFileDeletion() {
        var outFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", TARGETTESTDIR),
            Support.TestPath("pdfbox", "PDFBOX-4383-result.pdf")
        );
        var inFile1 = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", TARGETTESTDIR),
            Support.TestPath("pdfbox", "PDFBOX-4383-src1.pdf")
        );
        var inFile2 = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", TARGETTESTDIR),
            Support.TestPath("pdfbox", "PDFBOX-4383-src2.pdf")
        );
        CreateSimpleFile(inFile1);
        CreateSimpleFile(inFile2);
        using (var @out = JavaCompat.OpenFileOutput(outFile))
        using (RandomAccessRead rar1 = new RandomAccessReadBufferedFile(inFile1))
        using (RandomAccessRead rar2 = new RandomAccessReadBufferedFile(inFile2)) {
            var merger = new PDFMergerUtility();
            merger.DestinationStream = @out;
            JavaAssertions.Equal(@out, merger.DestinationStream, null);
            merger.AddSource(rar1);
            merger.AddSource(rar2);
            merger.MergeDocuments(IOUtils.CreateMemoryOnlyStreamCache());
        }

        using (var doc = Loader.LoadPDF(outFile)) {
            JavaAssertions.Equal(2, doc.NumberOfPages, null);
        }
        JavaCompat.DeleteIfExists(JavaCompat.FileToPath(inFile1));
        JavaCompat.DeleteIfExists(JavaCompat.FileToPath(inFile2));
        JavaCompat.DeleteIfExists(JavaCompat.FileToPath(outFile));
    }

    internal virtual void TestPDFBox5198_2() {
        var pdfMergerUtility = new PDFMergerUtility();
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFA3A.pdf")
            )
        );
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFA3A.pdf")
            )
        );
        pdfMergerUtility.DestinationFileName =
            Support.TestPath("pdfbox", $"{TARGETTESTDIR}PDFA3A-merged2.pdf");
        pdfMergerUtility.MergeDocuments(IOUtils.CreateMemoryOnlyStreamCache());
        CheckParts(
            Support.TestFile(Support.TestPath("pdfbox", $"{TARGETTESTDIR}PDFA3A-merged2.pdf"))
        );
    }

    internal virtual void TestPDFBox5198_3() {
        var pdfMergerUtility = new PDFMergerUtility();
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFA3A.pdf")
            )
        );
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFA3A.pdf")
            )
        );
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFA3A.pdf")
            )
        );
        pdfMergerUtility.DestinationFileName =
            Support.TestPath("pdfbox", $"{TARGETTESTDIR}PDFA3A-merged3.pdf");
        pdfMergerUtility.MergeDocuments(IOUtils.CreateMemoryOnlyStreamCache());
        CheckParts(
            Support.TestFile(Support.TestPath("pdfbox", $"{TARGETTESTDIR}PDFA3A-merged3.pdf"))
        );
    }

    void CheckParts(JavaFile file) {
        using (var doc = Loader.LoadPDF(file)) {
            var structureTreeRoot = doc.DocumentCatalog.StructureTreeRoot;
            var topDict = (COSDictionary)structureTreeRoot.K;
            JavaAssertions.Equal(COSName.Document, topDict.GetItem(COSName.S), null);
            JavaAssertions.Equal(
                structureTreeRoot.COSObject,
                topDict.GetCOSDictionary(COSName.P),
                null
            );
            var kArray = topDict.GetCOSArray(COSName.K);
            JavaAssertions.Equal(doc.NumberOfPages, kArray.Count, null);
            for (int i = 0; i < kArray.Count; ++i) {
                var dict = (COSDictionary)kArray.GetObject(i);
                JavaAssertions.Equal(COSName.Part, dict.GetItem(COSName.S), null);
                JavaAssertions.Equal(topDict, dict.GetCOSDictionary(COSName.P), null);
            }
        }
    }

    void CheckForPageOrphans(PDDocument doc) {
        var pageTree = doc.Pages;
        var structureTreeRoot = doc.DocumentCatalog.StructureTreeRoot;
        CheckElement(pageTree, structureTreeRoot.ParentTree.COSObject, structureTreeRoot.COSObject);
        JavaAssertions.NotNull(structureTreeRoot.K, null);
        CheckElement(pageTree, structureTreeRoot.K, structureTreeRoot.COSObject);
        CheckForIDTreeOrphans(pageTree, structureTreeRoot);
        CheckParentTreeAgainstK(structureTreeRoot);
    }

    void CheckParentTreeAgainstK(PDStructureTreeRoot structureTreeRoot) {
        var elementCounter = new ElementCounter(this);
        elementCounter.Walk(structureTreeRoot.K);
        var numberTreeAsMap = PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot.ParentTree);
        foreach (var entry in JavaCompat.MapEntrySet(numberTreeAsMap)) {
            var val = (PDParentTreeValue)entry.Value;
            var @base = val.COSObject;
            if (@base is COSArray) {
                var array = (COSArray)@base;
                for (int i = 0; i < array.Count; ++i) {
                    var arrayElement = array.GetObject(i);
                    if (arrayElement is COSDictionary) {
                        JavaAssertions.True(
                            elementCounter.set.Contains(arrayElement),
                            Support.TestPath(
                                "pdfbox",
                                $"Element {entry.Key}:{i} from /ParentTree missing in /K "
                            )
                        );
                    }
                }
            }
        }
    }

    void CheckForIDTreeOrphans(PDPageTree pageTree, PDStructureTreeRoot structureTreeRoot) {
        var idTree = structureTreeRoot.IDTree;
        if (idTree == null) {
            return;
        }
        var map = PDFMergerUtility.GetIDTreeAsMap(idTree);
        foreach (var element in map.Values) {
            if (element.Page != null) {
                CheckForPage(pageTree, element);
            }
            if (element.Kids.Count > 0) {
                CheckElement(
                    pageTree,
                    element.COSObject.GetDictionaryObject(COSName.K),
                    element.COSObject
                );
            }
        }
    }

    void CreateSimpleFile(JavaFile file) {
        using (var doc = new PDDocument()) {
            doc.AddPage(new PDPage());
            doc.Save(file);
        }
    }

    internal class ElementCounter {
        internal int cnt = 0;

        internal readonly ISet<COSBase> set = new HashSet<COSBase>();

        internal virtual void Walk(COSBase @base) {
            if (@base is COSArray) {
                foreach (var __foreachValue_base2 in (COSArray)@base) {
                    var base2 = __foreachValue_base2;
                    {
                        if (base2 is COSObject) {
                            base2 = ((COSObject)base2).GetObject();
                        }
                        Walk(base2);
                    }
                }
            } else {
                if (@base is COSDictionary) {
                    var kdict = (COSDictionary)@base;
                    if (kdict.ContainsKey(COSName.Pg)) {
                        ++this.cnt;
                        this.set.Add(kdict);
                    } else {
                        if (kdict.ContainsKey(COSName.K)) {
                            var kidArray = kdict.GetCOSArray(COSName.K);
                            if (kidArray != null) {
                                for (int i = 0; i < kidArray.Count; ++i) {
                                    var base2 = kidArray.GetObject(i);
                                    if (base2 is COSDictionary
                                        && ((COSDictionary)base2).ContainsKey(COSName.Pg)
                                        && ((COSDictionary)base2).ContainsKey(COSName.Mcid)
                                    ) {
                                        ++this.cnt;
                                        this.set.Add(kdict);
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    if (kdict.ContainsKey(COSName.K)) {
                        Walk(kdict.GetDictionaryObject(COSName.K));
                    }
                }
            }
        }

        static readonly bool __UpstreamBeforeAll;

        static bool __RunUpstreamBeforeAll() {
            SetUp();
            return true;
        }

        static ElementCounter() {
            __UpstreamBeforeAll = __RunUpstreamBeforeAll();
        }

        readonly PDFMergerUtilityTest outer;

        internal ElementCounter(PDFMergerUtilityTest __outer) {
            this.outer = __outer;
        }
    }

    void CheckElement(PDPageTree pageTree, COSBase @base, COSDictionary parentDict) {
        if (@base is COSArray) {
            foreach (var __foreachValue_base2 in (COSArray)@base) {
                var base2 = __foreachValue_base2;
                {
                    if (base2 is COSObject) {
                        base2 = ((COSObject)base2).GetObject();
                    }
                    CheckElement(pageTree, base2, parentDict);
                }
            }
        } else {
            if (@base is COSDictionary) {
                var kdict = (COSDictionary)@base;
                if (kdict.ContainsKey(COSName.Pg)) {
                    var structureElement = new PDStructureElement(kdict);
                    CheckForPage(pageTree, structureElement);
                }
                if (kdict.ContainsKey(COSName.K)) {
                    CheckElement(pageTree, kdict.GetDictionaryObject(COSName.K), kdict);
                    var node = PDStructureNode.Create(kdict);
                    foreach (var obj in node.Kids) {
                        if (obj is PDStructureElement) {
                            var parent = ((PDStructureElement)obj).Parent;
                            JavaAssertions.Same(parent.COSObject, kdict, null);
                        }
                    }
                    return;
                }
                if (kdict.ContainsKey(COSName.Kids)) {
                    CheckElement(pageTree, kdict.GetDictionaryObject(COSName.Kids), kdict);
                } else {
                    if (kdict.ContainsKey(COSName.Nums)) {
                        CheckElement(pageTree, kdict.GetDictionaryObject(COSName.Nums), kdict);
                    }
                }
                if (COSName.Objr.Equals(kdict.GetDictionaryObject(COSName.Type))
                    || COSName.Mcr.Equals(kdict.GetDictionaryObject(COSName.Type))
                ) {
                    JavaAssertions.False(
                        kdict.GetCOSDictionary(COSName.Pg) == null
                            && parentDict.GetCOSDictionary(COSName.Pg) == null,
                        null
                    );
                }
                if (kdict.ContainsKey(COSName.Obj)) {
                    var obj = (COSDictionary)kdict.GetDictionaryObject(COSName.Obj);
                    var type = obj.GetDictionaryObject(COSName.Type);
                    var subtype = obj.GetDictionaryObject(COSName.Subtype);
                    if (COSName.Annot.Equals(type) || COSName.Link.Equals(subtype)) {
                        var annotation = PDAnnotation.CreateAnnotation(obj);
                        var page = annotation.Page;
                        if (annotation is PDAnnotationLink) {
                            var link = (PDAnnotationLink)annotation;
                            var destination = link.Destination;
                            if (destination == null) {
                                var action = link.Action;
                                if (action is PDActionGoTo) {
                                    var goToAction = (PDActionGoTo)action;
                                    destination = goToAction.Destination;
                                }
                            }
                            if (destination is PDPageDestination) {
                                var pageDestination = (PDPageDestination)destination;
                                var destPage = pageDestination.Page;
                                if (destPage != null) {
                                    JavaAssertions.NotEqual(
                                        -1,
                                        pageTree.IndexOf(destPage),
                                        Support.TestPath(
                                            "pdfbox",
                                            $"Annotation destination page is not in the page tree: {destPage}"
                                        )
                                    );
                                }
                            }
                        }
                        if (page != null && pageTree.IndexOf(page) == -1) {
                            var item = kdict.GetItem(COSName.Obj);
                            if (item is COSObject) {
                                JavaAssertions.NotEqual(
                                    -1,
                                    pageTree.IndexOf(page),
                                    Support.TestPath(
                                        "pdfbox",
                                        $"Annotation page is not in the page tree: {item}"
                                    )
                                );
                            } else {
                                JavaAssertions.NotEqual(
                                    -1,
                                    pageTree.IndexOf(page),
                                    "Annotation page is not in the page tree"
                                );
                            }
                        }
                    } else {
                        JavaAssertions.Fail("Assertion failed.");
                    }
                }
            }
        }
    }

    void CheckMergeIdentical(
        string filename1,
        string filename2,
        string mergeFilename,
        StreamCacheCreateFunction streamCache
    ) {
        int src1PageCount;
        Bitmap[] src1ImageTab;
        using (var srcDoc1 = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", filename1)
            ),
            (string)null
        )) {
            src1PageCount = srcDoc1.NumberOfPages;
            var src1PdfRenderer = new PDFRenderer(srcDoc1);
            src1ImageTab = new Bitmap[src1PageCount];
            for (int page = 0; page < src1PageCount; ++page) {
                src1ImageTab[page] = src1PdfRenderer.RenderImageWithDPI(page, DPI);
            }
        }
        int src2PageCount;
        Bitmap[] src2ImageTab;
        using (var srcDoc2 = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", filename2)
            ),
            (string)null
        )) {
            src2PageCount = srcDoc2.NumberOfPages;
            var src2PdfRenderer = new PDFRenderer(srcDoc2);
            src2ImageTab = new Bitmap[src2PageCount];
            for (int page = 0; page < src2PageCount; ++page) {
                src2ImageTab[page] = src2PdfRenderer.RenderImageWithDPI(page, DPI);
            }
        }
        var pdfMergerUtility = new PDFMergerUtility();
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", filename1)
            )
        );
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", filename2)
            )
        );
        pdfMergerUtility.DestinationFileName =
            Support.TestPath("pdfbox", $"{TARGETTESTDIR}{mergeFilename}");
        pdfMergerUtility.MergeDocuments(streamCache);
        using (var mergedDoc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", mergeFilename)
            ),
            (string)null
        )) {
            var mergePdfRenderer = new PDFRenderer(mergedDoc);
            var mergePageCount = mergedDoc.NumberOfPages;
            JavaAssertions.Equal(src1PageCount + src2PageCount, mergePageCount, null);
            for (int page = 0; page < src1PageCount; ++page) {
                var bim = mergePdfRenderer.RenderImageWithDPI(page, DPI);
                CheckImagesIdentical(bim, src1ImageTab[page]);
            }
            for (int page = 0; page < src2PageCount; ++page) {
                var mergePage = page + src1PageCount;
                var bim = mergePdfRenderer.RenderImageWithDPI(mergePage, DPI);
                CheckImagesIdentical(bim, src2ImageTab[page]);
            }
        }
    }

    void CheckImagesIdentical(Bitmap bim1, Bitmap bim2) {
        JavaAssertions.Equal(
            DrawingHelpers.GetImageHeight(bim1),
            DrawingHelpers.GetImageHeight(bim2),
            null
        );
        JavaAssertions.Equal(
            DrawingHelpers.GetImageWidth(bim1),
            DrawingHelpers.GetImageWidth(bim2),
            null
        );
        var w = DrawingHelpers.GetImageWidth(bim1);
        var h = DrawingHelpers.GetImageHeight(bim1);
        for (int i = 0; i < w; ++i) {
            for (int j = 0; j < h; ++j) {
                JavaAssertions.Equal(
                    DrawingHelpers.GetRgb(bim1, i, j),
                    DrawingHelpers.GetRgb(bim2, i, j),
                    null
                );
            }
        }
    }

    void CheckForPage(PDPageTree pageTree, PDStructureElement structureElement) {
        var page = structureElement.Page;
        if (page != null) {
            JavaAssertions.NotEqual(-1, pageTree.IndexOf(page), "Page is not in the page tree");
        }
    }

    internal virtual void TestSplitWithStructureTree() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-4417-001031.pdf")
            )
        )) {
            var splitter = new Splitter();
            splitter.SetStartPage(1);
            splitter.SetEndPage(2);
            splitter.SetSplitAtPage(2);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(1, splitResult.Count, null);
            using (var dstDoc = splitResult[0]) {
                JavaAssertions.Equal(2, dstDoc.NumberOfPages, null);
                CheckForPageOrphans(dstDoc);
                var structureTreeRoot = dstDoc.DocumentCatalog.StructureTreeRoot;
                JavaAssertions.Equal(
                    126,
                    PDFMergerUtility.GetIDTreeAsMap(structureTreeRoot.IDTree).Count,
                    null
                );
                JavaAssertions.Equal(
                    2,
                    PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot.ParentTree).Count,
                    null
                );
                JavaAssertions.Equal(6, structureTreeRoot.RoleMap.Count, null);
            }
        }
    }

    internal virtual void TestSplitWithStructureTreeAndDestinations() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-5762-722238.pdf")
            )
        )) {
            var splitter = new Splitter();
            splitter.SetStartPage(1);
            splitter.SetEndPage(2);
            splitter.SetSplitAtPage(2);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(1, splitResult.Count, null);
            using (var dstDoc = splitResult[0]) {
                JavaAssertions.Equal(2, dstDoc.NumberOfPages, null);
                CheckForPageOrphans(dstDoc);
                var structureTreeRoot = dstDoc.DocumentCatalog.StructureTreeRoot;
                JavaAssertions.Equal(
                    7,
                    PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot.ParentTree).Count,
                    null
                );
                JavaAssertions.Equal(4, structureTreeRoot.RoleMap.Count, null);
                var annotations = dstDoc.GetPage(0).Annotations;
                JavaAssertions.Equal(5, annotations.Count, null);
                var link1 = (PDAnnotationLink)annotations[0];
                var link2 = (PDAnnotationLink)annotations[1];
                var link3 = (PDAnnotationLink)annotations[2];
                var link4 = (PDAnnotationLink)annotations[3];
                var link5 = (PDAnnotationLink)annotations[4];
                var pd1 = (PDPageDestination)((PDActionGoTo)link1.Action).Destination;
                var pd2 = (PDPageDestination)((PDActionGoTo)link2.Action).Destination;
                var pd3 = (PDPageDestination)((PDActionGoTo)link3.Action).Destination;
                var pd4 = (PDPageDestination)((PDActionGoTo)link4.Action).Destination;
                var pd5 = (PDPageDestination)((PDActionGoTo)link5.Action).Destination;
                var pageTree = dstDoc.Pages;
                JavaAssertions.Equal(0, pageTree.IndexOf(pd1.Page), null);
                JavaAssertions.Equal(1, pageTree.IndexOf(pd2.Page), null);
                JavaAssertions.Null(pd3.Page, null);
                JavaAssertions.Null(pd4.Page, null);
                JavaAssertions.Null(pd5.Page, null);
            }
        }
    }

    internal virtual void TestSplitWithStructureTreeAndDestinationsAndRemovedAnnotations() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-5762-722238.pdf")
            )
        )) {
            var splitter = new Splitter();
            foreach (var page in doc.Pages) {
                page.Annotations = Array.Empty<PDAnnotation>();
            }
            splitter.SetStartPage(1);
            splitter.SetEndPage(2);
            splitter.SetSplitAtPage(2);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(1, splitResult.Count, null);
            using (var dstDoc = splitResult[0]) {
                JavaAssertions.Equal(2, dstDoc.NumberOfPages, null);
                CheckForPageOrphans(dstDoc);
            }
        }
    }

    internal virtual void TestSinglePageSplit() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-5792-240045.pdf")
            )
        )) {
            var splitter = new Splitter();
            splitter.SetSplitAtPage(1);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(6, splitResult.Count, null);
            foreach (var dstDoc in splitResult) {
                JavaAssertions.Equal(1, dstDoc.NumberOfPages, null);
                CheckForPageOrphans(dstDoc);
                foreach (var ann in dstDoc.GetPage(0).Annotations) {
                    var link = (PDAnnotationLink)ann;
                    var action = (PDActionGoTo)link.Action;
                    var destination = (PDPageDestination)action.Destination;
                    JavaAssertions.Null(destination.Page, null);
                }
            }
            var structureTreeRoot1 = splitResult[0].DocumentCatalog.StructureTreeRoot;
            JavaAssertions.Equal(
                6,
                PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot1.ParentTree).Count,
                null
            );
            JavaAssertions.Equal(3, structureTreeRoot1.RoleMap.Count, null);
            var structureTreeRoot2 = splitResult[1].DocumentCatalog.StructureTreeRoot;
            JavaAssertions.Equal(
                6,
                PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot2.ParentTree).Count,
                null
            );
            JavaAssertions.Equal(3, structureTreeRoot2.RoleMap.Count, null);
            var structureTreeRoot3 = splitResult[2].DocumentCatalog.StructureTreeRoot;
            JavaAssertions.Equal(
                6,
                PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot3.ParentTree).Count,
                null
            );
            JavaAssertions.Equal(4, structureTreeRoot3.RoleMap.Count, null);
            var structureTreeRoot4 = splitResult[3].DocumentCatalog.StructureTreeRoot;
            JavaAssertions.Equal(
                5,
                PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot4.ParentTree).Count,
                null
            );
            JavaAssertions.Equal(4, structureTreeRoot4.RoleMap.Count, null);
            var structureTreeRoot5 = splitResult[4].DocumentCatalog.StructureTreeRoot;
            JavaAssertions.Equal(
                1,
                PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot5.ParentTree).Count,
                null
            );
            JavaAssertions.Equal(6, structureTreeRoot5.RoleMap.Count, null);
            var structureTreeRoot6 = splitResult[5].DocumentCatalog.StructureTreeRoot;
            JavaAssertions.Equal(
                1,
                PDFMergerUtility.GetNumberTreeAsMap(structureTreeRoot6.ParentTree).Count,
                null
            );
            JavaAssertions.Equal(7, structureTreeRoot6.RoleMap.Count, null);
            foreach (var dstDoc in splitResult) {
                dstDoc.Dispose();
            }
        }
    }

    internal virtual void TestSplitWithPopupAnnotations() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-5809-509329.pdf")
            )
        )) {
            var splitter = new Splitter();
            splitter.SetStartPage(3);
            splitter.SetEndPage(3);
            splitter.SetSplitAtPage(1);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(1, splitResult.Count, null);
            IList<PDAnnotation> annotations;
            PDAnnotationText annotationText3;
            PDAnnotationPopup annotationPopup4;

            using (var dstDoc = splitResult[0]) {
                CheckForPageOrphans(dstDoc);
                JavaAssertions.Equal(1, dstDoc.NumberOfPages, null);
                annotations = dstDoc.GetPage(0).Annotations;
                JavaAssertions.Equal(5, annotations.Count, null);
                annotationText3 = (PDAnnotationText)annotations[3];
                annotationPopup4 = (PDAnnotationPopup)annotations[4];
                JavaAssertions.Equal(annotationText3.Popup, annotationPopup4, null);
                JavaAssertions.Equal(annotationPopup4.Parent, annotationText3, null);
                JavaAssertions.Equal(annotationText3.Page, dstDoc.GetPage(0), null);
            }
            annotations = doc.GetPage(2).Annotations;
            JavaAssertions.Equal(5, annotations.Count, null);
            annotationText3 = (PDAnnotationText)annotations[3];
            annotationPopup4 = (PDAnnotationPopup)annotations[4];
            JavaAssertions.Equal(annotationText3.Popup, annotationPopup4, null);
            JavaAssertions.Equal(annotationPopup4.Parent, annotationText3, null);
            JavaAssertions.Equal(annotationText3.Page, doc.GetPage(2), null);
        }
    }

    internal virtual void TestSplitWithBrokenDestination() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-5811-362972.pdf")
            )
        )) {
            var splitter = new Splitter();
            splitter.SetStartPage(2);
            splitter.SetEndPage(2);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(1, splitResult.Count, null);
            IList<PDAnnotation> annotations;

            using (var dstDoc = splitResult[0]) {
                CheckForPageOrphans(dstDoc);
                JavaAssertions.Equal(1, dstDoc.NumberOfPages, null);
                annotations = dstDoc.GetPage(0).Annotations;
                JavaAssertions.Equal(1, annotations.Count, null);
                var link = (PDAnnotationLink)annotations[0];
                JavaAssertions.Null(link.Destination, null);
            }
            annotations = doc.GetPage(1).Annotations;
            JavaAssertions.Equal(1, annotations.Count, null);
            var link2 = (PDAnnotationLink)annotations[0];
            JavaAssertions.Throws<IOException>(() => { _ = link2.Destination; }, null);
        }
    }

    internal virtual void TestSplitWithNamedDestinations() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-5840-410609.pdf")
            )
        )) {
            var splitter = new Splitter();
            splitter.SetSplitAtPage(6);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(1, splitResult.Count, null);
            IList<PDAnnotation> annotations;

            using (var dstDoc = splitResult[0]) {
                CheckForPageOrphans(dstDoc);
                JavaAssertions.Equal(6, dstDoc.NumberOfPages, null);
                annotations = dstDoc.GetPage(0).Annotations;
                JavaAssertions.Equal(5, annotations.Count, null);
                var link1 = (PDAnnotationLink)annotations[0];
                var link2 = (PDAnnotationLink)annotations[1];
                var link3 = (PDAnnotationLink)annotations[2];
                var link4 = (PDAnnotationLink)annotations[3];
                var link5 = (PDAnnotationLink)annotations[4];
                var pd1 = (PDPageDestination)((PDActionGoTo)link1.Action).Destination;
                var pd2 = (PDPageDestination)((PDActionGoTo)link2.Action).Destination;
                var pd3 = (PDPageDestination)((PDActionGoTo)link3.Action).Destination;
                var pd4 = (PDPageDestination)((PDActionGoTo)link4.Action).Destination;
                var pd5 = (PDPageDestination)((PDActionGoTo)link5.Action).Destination;
                var pageTree = dstDoc.Pages;
                JavaAssertions.Equal(0, pageTree.IndexOf(pd1.Page), null);
                JavaAssertions.Equal(1, pageTree.IndexOf(pd2.Page), null);
                JavaAssertions.Equal(3, pageTree.IndexOf(pd3.Page), null);
                JavaAssertions.Equal(3, pageTree.IndexOf(pd4.Page), null);
                JavaAssertions.Equal(5, pageTree.IndexOf(pd5.Page), null);
                JavaAssertions.NotNull(dstDoc.DocumentCatalog.Metadata, null);
                var baos = new JavaByteArrayOutputStream();
                dstDoc.Save(baos);
                var reloadedDoc = Loader.LoadPDF(baos.ToArray());
                JavaAssertions.NotNull(reloadedDoc.DocumentCatalog.Metadata, null);
                reloadedDoc.Dispose();
            }
            annotations = doc.GetPage(0).Annotations;
            JavaAssertions.Equal(5, annotations.Count, null);
            var link = (PDAnnotationLink)annotations[0];
            JavaAssertions.True(
                ((PDActionGoTo)link.Action).Destination is PDNamedDestination,
                null
            );
        }
    }

    internal virtual void TestSplitWithPgEntryAtTheTop() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "PDFBOX-6009.pdf"))
        )) {
            var splitter = new Splitter();
            splitter.SetSplitAtPage(1);
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(3, splitResult.Count, null);
            foreach (var dstDoc in splitResult) {
                JavaAssertions.Equal(1, dstDoc.NumberOfPages, null);
                CheckWithNumberTree(dstDoc);
                CheckForPageOrphans(dstDoc);
            }
            JavaCompat.ForEach(splitResult, IOUtils.CloseQuietly);
        }
    }

    internal virtual void TestSplitWithOrphanPopupAnnotation() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", SRCDIR),
                Support.TestPath("pdfbox", "PDFBOX-6018-099267-p9-OrphanPopups.pdf")
            )
        )) {
            var splitter = new Splitter();
            var splitResult = splitter.Split(doc);
            JavaAssertions.Equal(1, splitResult.Count, null);
            using (var dstDoc = splitResult[0]) {
                JavaAssertions.Equal(1, dstDoc.NumberOfPages, null);
                var page = dstDoc.GetPage(0);
                var annotations = page.Annotations;
                JavaAssertions.Equal(2, annotations.Count, null);
                var ann0 = (PDAnnotationText)annotations[0];
                var ann1 = (PDAnnotationText)annotations[1];
                JavaAssertions.Equal(page, ann0.Page, null);
                JavaAssertions.Equal(page, ann1.Page, null);
                JavaAssertions.Equal(ann0, ann0.Popup.Parent, null);
                JavaAssertions.Equal(ann1, ann1.Popup.Parent, null);
            }
        }
    }

    internal virtual void TestOutlinesSelfParent() {
        var pdfMergerUtility = new PDFMergerUtility();
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-5939-google-docs-1.pdf")
            )
        );
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(
                TARGETPDFDIR,
                Support.TestPath("pdfbox", "PDFBOX-5939-google-docs-1.pdf")
            )
        );
        pdfMergerUtility.DestinationFileName =
            Support.TestPath("pdfbox", $"{TARGETTESTDIR}PDFBOX-5939-google-docs-result.pdf");
        pdfMergerUtility.MergeDocuments(IOUtils.CreateMemoryOnlyStreamCache());

        using (var mergedDoc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-5939-google-docs-result.pdf")
            )
        )) {
            JavaAssertions.Equal(2, mergedDoc.NumberOfPages, null);
        }
    }

    internal virtual void TestPDFBox515() {
        var pdfMergerUtility = new PDFMergerUtility();
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "ComSquare1.pdf"))
        );
        pdfMergerUtility.AddSource(
            JavaCompat.NewJavaFile(TARGETPDFDIR, Support.TestPath("pdfbox", "Ghostscript1.pdf"))
        );
        pdfMergerUtility.DestinationFileName =
            Support.TestPath("pdfbox", $"{TARGETTESTDIR}PDFBOX-515-result.pdf");
        pdfMergerUtility.MergeDocuments(IOUtils.CreateMemoryOnlyStreamCache());

        using (var mergedDoc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", TARGETTESTDIR),
                Support.TestPath("pdfbox", "PDFBOX-515-result.pdf")
            )
        )) {
            JavaAssertions.Equal(2, mergedDoc.NumberOfPages, null);
            var imageDict = (COSDictionary)
                mergedDoc.DocumentInformation.COSObject
                    .GetCOSDictionary(COSName.GetPDFName("ImPDF"))
                    .GetCOSDictionary(COSName.GetPDFName("Images"))
                    .GetCOSArray(COSName.Kids)
                    .GetObject(0);
            var imageXObject =
                (PDImageXObject)PDXObject.CreateXObject(imageDict, new PDResources());
            var bim = imageXObject.Image;
            JavaAssertions.Equal(909, DrawingHelpers.GetImageWidth(bim), null);
            JavaAssertions.Equal(233, DrawingHelpers.GetImageHeight(bim), null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_2730250012_d1db6b351412d01a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestFileDeletion();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0289128527_f45d6e34427f1fa1() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestJpegCcitt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1210741391_fe4bd69f160a86c9() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestMergeBogusStructParents1();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1210741392_24e0d4cc2d822626() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestMergeBogusStructParents2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1968833488_67ee094b85d6554d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestMissingParentTreeNextKey();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2228919961_1197cb2a3202066a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestOutlinesSelfParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0194179726_505a34b14a2ef30c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox515();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3782412825_333ea08bf7e45ebc() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox5198_2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3782412826_d4dec97663a7d566() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox5198_3();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4102406938_7341b477dad79083() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFMergerOpenAction();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0236507570_38719d08e27c4f34() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFMergerUtility();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3036767424_55658774211f152d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFMergerUtility2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1188797850_5bfb5f2bdbe1fb03() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestParentTree();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3908465521_3e075c0c080b9ebc() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSinglePageSplit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3426129931_0b7bf34c90a2b8eb() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithBrokenDestination();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0123291408_426afa71901db395() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithNamedDestinations();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3303676261_8cd50f06b88f2911() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithOrphanPopupAnnotation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2227100324_fec7c14b098696ff() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithPgEntryAtTheTop();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3563927942_97b6980fc9210bfb() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithPopupAnnotations();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0548235203_166bf49a5b7b8543() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithStructureTree();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0319976281_7ff63e6f9b44cb48() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithStructureTreeAndDestinations();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0014007042_47d54c371a419940() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSplitWithStructureTreeAndDestinationsAndRemovedAnnotations();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2413164345_3f09b443aa369172() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMerge();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1793650713_6aa1fea6e5f8ef95() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMerge2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1793650714_1f2b8260c3f06ec7() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMerge3();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1793650715_bb59ce3c7228603d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMerge4();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1793650716_9941846e91d10dfc() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMerge5();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1793650717_932b72512e223fed() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMerge6();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1793650718_201b2fd2c9279ca5() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMerge7();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0117167058_22e01653e6a5acff() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStructureTreeMergeIDTree();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static PDFMergerUtilityTest() {
        TARGETPDFDIR = Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
