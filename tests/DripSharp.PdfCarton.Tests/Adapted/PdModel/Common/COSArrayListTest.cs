// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Common;

public class COSArrayListTest {
    internal static IList<PDAnnotation> tbcAnnotationsList = null;

    internal static COSBase[] tbcAnnotationsArray = null;

    internal static IList<PDAnnotation> annotationsList = null;

    internal static COSArray annotationsArray = null;

    internal static PDPage pdPage = null;

    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output/pdmodel/common"));

    public COSArrayListTest() {
        SetUp();
    }

    internal virtual void SetUp() {
        annotationsList = new List<PDAnnotation>();
        var txtMark = new PDAnnotationHighlight();
        var txtLink = new PDAnnotationLink();
        var aCircle = new PDAnnotationCircle();
        annotationsList.Add(txtMark);
        annotationsList.Add(txtLink);
        annotationsList.Add(aCircle);
        annotationsList.Add(txtLink);
        JavaAssertions.Equal(4, annotationsList.Count, null);
        tbcAnnotationsList = new List<PDAnnotation>();
        tbcAnnotationsList.Add(txtMark);
        tbcAnnotationsList.Add(txtLink);
        tbcAnnotationsList.Add(aCircle);
        tbcAnnotationsList.Add(txtLink);
        JavaAssertions.Equal(4, tbcAnnotationsList.Count, null);
        annotationsArray = new COSArray();
        annotationsArray.Add(txtMark);
        annotationsArray.Add(txtLink);
        annotationsArray.Add(aCircle);
        annotationsArray.Add(txtLink);
        JavaAssertions.Equal(4, annotationsArray.Count, null);
        tbcAnnotationsArray = new COSBase[4];
        tbcAnnotationsArray[0] = txtMark.COSObject;
        tbcAnnotationsArray[1] = txtLink.COSObject;
        tbcAnnotationsArray[2] = aCircle.COSObject;
        tbcAnnotationsArray[3] = txtLink.COSObject;
        JavaAssertions.Equal(4, tbcAnnotationsArray.Length, null);
        pdPage = new PDPage();
        pdPage.Annotations = annotationsList;
        Support.Mkdirs(OUT_DIR);
    }

    [Fact]
    public void GetFromList() {
        var cosArrayList = new COSArrayList<PDAnnotation>(annotationsList, annotationsArray);
        for (int i = 0; i < cosArrayList.Count; i++) {
            var annot = cosArrayList.Get(i);
            JavaAssertions.Equal(
                annotationsArray.Get(i),
                annot.COSObject,
                Support.TestPath(
                    "pdfbox",
                    $"PDAnnotations cosObject at {i} shall be equal to index {i} of COSArray"
                )
            );
            JavaAssertions.Equal(
                tbcAnnotationsList[i],
                annot,
                Support.TestPath("pdfbox", $"PDAnnotations at {i} shall be at index {i} of List")
            );
            JavaAssertions.Equal(
                tbcAnnotationsArray[i],
                annot.COSObject,
                Support.TestPath(
                    "pdfbox",
                    $"PDAnnotations cosObject at {i} shall be at position {i} of Array"
                )
            );
        }
    }

    public virtual void AddToList() {
        var cosArrayList = new COSArrayList<PDAnnotation>(annotationsList, annotationsArray);
        var aSquare = new PDAnnotationSquare();
        cosArrayList.Add(aSquare);
        JavaAssertions.Equal(5, annotationsList.Count, "List size shall be 5");
        JavaAssertions.Equal(5, annotationsArray.Count, "COSArray size shall be 5");
        var annot = annotationsList[4];
        JavaAssertions.Equal(
            4,
            annotationsArray.IndexOf(annot.COSObject),
            "Added annotation shall be 4th entry in COSArray"
        );
        JavaAssertions.Equal(
            annotationsArray,
            cosArrayList.ToList(),
            "Provided COSArray and underlying COSArray shall be equal"
        );
    }

    [Fact]
    public void RemoveFromListByIndex() {
        var cosArrayList = new COSArrayList<PDAnnotation>(annotationsList, annotationsArray);
        int positionToRemove = 2;
        var toBeRemoved = cosArrayList.Get(positionToRemove);
        JavaAssertions.Equal(
            toBeRemoved,
            cosArrayList.Remove(positionToRemove),
            "Remove operation shall return the removed object"
        );
        JavaAssertions.Equal(3, cosArrayList.Count, "List size shall be 3");
        JavaAssertions.Equal(3, annotationsArray.Count, "COSArray size shall be 3");
        JavaAssertions.Equal(
            -1,
            cosArrayList.IndexOf(tbcAnnotationsList[positionToRemove]),
            "PDAnnotation shall no longer exist in List"
        );
        JavaAssertions.Equal(
            -1,
            annotationsArray.IndexOf(tbcAnnotationsArray[positionToRemove]),
            "COSObject shall no longer exist in COSArray"
        );
    }

    [Fact]
    public void RemoveUniqueFromListByObject() {
        var cosArrayList = new COSArrayList<PDAnnotation>(annotationsList, annotationsArray);
        int positionToRemove = 2;
        var toBeRemoved = annotationsList[positionToRemove];
        JavaAssertions.True(cosArrayList.Remove(toBeRemoved), "Remove operation shall return true");
        JavaAssertions.Equal(3, cosArrayList.Count, "List size shall be 3");
        JavaAssertions.Equal(3, annotationsArray.Count, "COSArray size shall be 3");
        JavaAssertions.Equal(
            cosArrayList.Get(2),
            tbcAnnotationsList[3],
            "List object at 3 is at position 2 in COSArrayList now"
        );
        JavaAssertions.Equal(
            annotationsArray.Get(2),
            tbcAnnotationsList[3].COSObject,
            "COSObject of List object at 3 is at position 2 in COSArray now"
        );
        JavaAssertions.Equal(
            annotationsArray.Get(2),
            tbcAnnotationsArray[3],
            "Array object at 3 is at position 2 in underlying COSArray now"
        );
        JavaAssertions.Equal(
            -1,
            cosArrayList.IndexOf(tbcAnnotationsList[positionToRemove]),
            "PDAnnotation shall no longer exist in List"
        );
        JavaAssertions.Equal(
            -1,
            annotationsArray.IndexOf(tbcAnnotationsArray[positionToRemove]),
            "COSObject shall no longer exist in COSArray"
        );
        JavaAssertions.False(
            cosArrayList.Remove(toBeRemoved),
            "Remove shall not remove any object"
        );
    }

    [Fact]
    public void RemoveAllUniqueFromListByObject() {
        var cosArrayList = new COSArrayList<PDAnnotation>(annotationsList, annotationsArray);
        int positionToRemove = 2;
        var toBeRemoved = annotationsList[positionToRemove];
        IList<PDAnnotation> toBeRemovedInstances = JavaCompat.ListOf(toBeRemoved);
        JavaAssertions.True(
            cosArrayList.RemoveAll(JavaCompat.CastObjects(toBeRemovedInstances)),
            "Remove operation shall return true"
        );
        JavaAssertions.Equal(3, cosArrayList.Count, "List size shall be 3");
        JavaAssertions.Equal(3, annotationsArray.Count, "COSArray size shall be 3");
        JavaAssertions.False(
            cosArrayList.RemoveAll(JavaCompat.CastObjects(toBeRemovedInstances)),
            "Remove shall not remove any object"
        );
    }

    [Fact]
    public void RemoveMultipleFromListByObject() {
        var cosArrayList = new COSArrayList<PDAnnotation>(annotationsList, annotationsArray);
        int positionToRemove = 1;
        var toBeRemoved = tbcAnnotationsList[positionToRemove];
        JavaAssertions.True(cosArrayList.Remove(toBeRemoved), "Remove operation shall return true");
        JavaAssertions.Equal(3, cosArrayList.Count, "List size shall be 3");
        JavaAssertions.Equal(3, annotationsArray.Count, "COSArray size shall be 3");
        JavaAssertions.True(cosArrayList.Remove(toBeRemoved), "Remove operation shall return true");
        JavaAssertions.Equal(2, cosArrayList.Count, "List size shall be 2");
        JavaAssertions.Equal(2, annotationsArray.Count, "COSArray size shall be 2");
    }

    [Fact]
    public void RemoveAllMultipleFromListByObject() {
        var cosArrayList = new COSArrayList<PDAnnotation>(annotationsList, annotationsArray);
        int positionToRemove = 1;
        var toBeRemoved = annotationsList[positionToRemove];
        IList<PDAnnotation> toBeRemovedInstances = JavaCompat.ListOf(toBeRemoved);
        JavaAssertions.True(
            cosArrayList.RemoveAll(JavaCompat.CastObjects(toBeRemovedInstances)),
            "Remove operation shall return true"
        );
        JavaAssertions.Equal(2, cosArrayList.Count, "List size shall be 2");
        JavaAssertions.Equal(2, annotationsArray.Count, "COSArray size shall be 2");
        JavaAssertions.False(
            cosArrayList.RemoveAll(JavaCompat.CastObjects(toBeRemovedInstances)),
            "Remove shall not remove any object"
        );
    }

    [Fact]
    public void RemoveFromFilteredListByIndex() {
        AnnotationFilter annotsFilter = (annotation) => annotation is not PDAnnotationLink;
        var cosArrayList = (COSArrayList<PDAnnotation>)pdPage.GetAnnotations(annotsFilter);
        JavaAssertions.Throws<NotSupportedException>(() => cosArrayList.Remove(1), null);
    }

    [Fact]
    public void RemoveFromFilteredListByObject() {
        AnnotationFilter annotsFilter = (annotation) => annotation is not PDAnnotationLink;
        var cosArrayList = (COSArrayList<PDAnnotation>)pdPage.GetAnnotations(annotsFilter);
        int positionToRemove = 1;
        var toBeRemoved = cosArrayList.Get(positionToRemove);
        JavaAssertions.Throws<NotSupportedException>(() => cosArrayList.Remove(toBeRemoved), null);
    }

    [Fact]
    public void RemoveSingleDirectObject() {
        using (var pdf = new PDDocument()) {
            var page = new PDPage();
            pdf.AddPage(page);
            var pageAnnots = new List<PDAnnotation>();
            var txtMark = new PDAnnotationHighlight();
            var txtLink = new PDAnnotationLink();
            txtMark.COSObject.COSObject.IsDirect = true;
            txtLink.COSObject.COSObject.IsDirect = true;
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtLink);
            JavaAssertions.Equal(4, pageAnnots.Count, "There shall be 4 annotations generated");
            page.Annotations = pageAnnots;
            pdf.Save(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(OUT_DIR)}/removeSingleDirectObjectTest.pdf"
                )
            );
        }

        using (var pdf = Loader.LoadPDF(
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(OUT_DIR)}/removeSingleDirectObjectTest.pdf"
                )
            )
        )) {
            var page = pdf.GetPage(0);
            var annotations = (COSArrayList<PDAnnotation>)page.Annotations;
            JavaAssertions.Equal(4, annotations.Count, "There shall be 4 annotations retrieved");
            JavaAssertions.Equal(
                4,
                annotations.ToList().Count,
                "The size of the internal COSArray shall be 4"
            );
            var toBeRemoved = annotations.Get(0);
            annotations.Remove(toBeRemoved);
            JavaAssertions.Equal(3, annotations.Count, "There shall be 3 annotations left");
            JavaAssertions.Equal(
                3,
                annotations.ToList().Count,
                "The size of the internal COSArray shall be 3"
            );
        }
    }

    [Fact]
    public void RemoveSingleIndirectObject() {
        using (var pdf = new PDDocument()) {
            var page = new PDPage();
            pdf.AddPage(page);
            var pageAnnots = new List<PDAnnotation>();
            var txtMark = new PDAnnotationHighlight();
            var txtLink = new PDAnnotationLink();
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtLink);
            JavaAssertions.Equal(4, pageAnnots.Count, "There shall be 4 annotations generated");
            page.Annotations = pageAnnots;
            pdf.Save(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(OUT_DIR)}/removeSingleIndirectObjectTest.pdf"
                )
            );
        }

        using (var pdf = Loader.LoadPDF(
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(OUT_DIR)}/removeSingleIndirectObjectTest.pdf"
                )
            )
        )) {
            var page = pdf.GetPage(0);
            var annotations = (COSArrayList<PDAnnotation>)page.Annotations;
            JavaAssertions.Equal(4, annotations.Count, "There shall be 4 annotations retrieved");
            JavaAssertions.Equal(
                4,
                annotations.ToList().Count,
                "The size of the internal COSArray shall be 4"
            );
            var toBeRemoved = annotations.Get(0);
            annotations.Remove(toBeRemoved);
            JavaAssertions.Equal(3, annotations.Count, "There shall be 3 annotations left");
            JavaAssertions.Equal(
                3,
                annotations.ToList().Count,
                "The size of the internal COSArray shall be 2"
            );
        }
    }

    [Fact]
    public void RetainIndirectObject() {
        using (var pdf = new PDDocument()) {
            var page = new PDPage();
            pdf.AddPage(page);
            var pageAnnots = new List<PDAnnotation>();
            var txtMark = new PDAnnotationHighlight();
            var txtLink = new PDAnnotationLink();
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtMark);
            pageAnnots.Add(txtLink);
            JavaAssertions.Equal(4, pageAnnots.Count, "There shall be 4 annotations generated");
            page.Annotations = pageAnnots;
            pdf.Save(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(OUT_DIR)}/removeIndirectObjectTest.pdf"
                )
            );
        }

        using (var pdf = Loader.LoadPDF(
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(OUT_DIR)}/removeIndirectObjectTest.pdf"
                )
            )
        )) {
            var page = pdf.GetPage(0);
            var annotations = (COSArrayList<PDAnnotation>)page.Annotations;
            JavaAssertions.Equal(4, annotations.Count, "There shall be 4 annotations retrieved");
            JavaAssertions.Equal(
                4,
                annotations.ToList().Count,
                "The size of the internal COSArray shall be 4"
            );
            var toBeRetained = new List<PDAnnotation>();
            toBeRetained.Add(annotations.Get(0));
            annotations.RetainAll(JavaCompat.CastObjects(toBeRetained));
            JavaAssertions.Equal(3, annotations.Count, "There shall be 3 annotations left");
            JavaAssertions.Equal(
                3,
                annotations.ToList().Count,
                "The size of the internal COSArray shall be 3"
            );
        }
    }
}
