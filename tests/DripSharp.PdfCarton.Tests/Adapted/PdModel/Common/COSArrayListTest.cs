// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common;

public class COSArrayListTest {
    internal static IList<PDAnnotation> tbcAnnotationsList = null;

    internal static COSBase[] tbcAnnotationsArray = null;

    internal static IList<PDAnnotation> annotationsList = null;

    internal static COSArray annotationsArray = null;

    internal static PDPage pdPage = null;

    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output/pdmodel/common"));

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

    internal virtual void GetFromList() {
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

    internal virtual void RemoveFromListByIndex() {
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

    internal virtual void RemoveUniqueFromListByObject() {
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

    internal virtual void RemoveAllUniqueFromListByObject() {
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

    internal virtual void RemoveMultipleFromListByObject() {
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

    internal virtual void RemoveAllMultipleFromListByObject() {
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

    internal virtual void RemoveFromFilteredListByIndex() {
        AnnotationFilter annotsFilter = (annotation) => annotation is not PDAnnotationLink;
        var cosArrayList = (COSArrayList<PDAnnotation>)pdPage.GetAnnotations(annotsFilter);
        JavaAssertions.Throws<NotSupportedException>(() => cosArrayList.Remove(1), null);
    }

    internal virtual void RemoveFromFilteredListByObject() {
        AnnotationFilter annotsFilter = (annotation) => annotation is not PDAnnotationLink;
        var cosArrayList = (COSArrayList<PDAnnotation>)pdPage.GetAnnotations(annotsFilter);
        int positionToRemove = 1;
        var toBeRemoved = cosArrayList.Get(positionToRemove);
        JavaAssertions.Throws<NotSupportedException>(() => cosArrayList.Remove(toBeRemoved), null);
    }

    internal virtual void RemoveSingleDirectObject() {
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

    internal virtual void RemoveSingleIndirectObject() {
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

    internal virtual void RetainIndirectObject() {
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

    [Xunit.Fact]
    public void __Upstream_2980484318_1d329b89f2f5a069() {
        SetUp();
        try {
            GetFromList();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1337664459_5bb2cab10225ca7e() {
        SetUp();
        try {
            RemoveAllMultipleFromListByObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3139873484_1084fe17d8a23dc1() {
        SetUp();
        try {
            RemoveAllUniqueFromListByObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2239071352_8e0dc3dd36efd070() {
        SetUp();
        try {
            RemoveFromFilteredListByIndex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0852606041_eafdfd7e15bf26db() {
        SetUp();
        try {
            RemoveFromFilteredListByObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3651865871_a9abe432ac6885fd() {
        SetUp();
        try {
            RemoveFromListByIndex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0796863698_2511815ca75c1f90() {
        SetUp();
        try {
            RemoveMultipleFromListByObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0033923220_afb617a86a125aa2() {
        SetUp();
        try {
            RemoveSingleDirectObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3635956537_fe7cc465edc7ba69() {
        SetUp();
        try {
            RemoveSingleIndirectObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0882330003_aa745c46e9ce9a08() {
        SetUp();
        try {
            RemoveUniqueFromListByObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2115724946_62ab30688cf33eb6() {
        SetUp();
        try {
            RetainIndirectObject();
        } finally { }
    }
}
