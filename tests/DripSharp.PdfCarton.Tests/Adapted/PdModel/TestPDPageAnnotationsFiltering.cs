// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageAnnotationsFiltering {
    PDPage page = null;

    public TestPDPageAnnotationsFiltering() {
        InitMock();
    }

    internal virtual void InitMock() {
        var mockedPageWithAnnotations = new COSDictionary();
        var annotsDictionary = new COSArray();
        annotsDictionary.Add(new PDAnnotationRubberStamp().COSObject);
        annotsDictionary.Add(new PDAnnotationSquare().COSObject);
        annotsDictionary.Add(new PDAnnotationLink().COSObject);
        mockedPageWithAnnotations.SetItem(COSName.Annots, annotsDictionary);
        this.page = new PDPage(mockedPageWithAnnotations);
    }

    [Fact]
    public void ValidateNoFiltering() {
        var annotations = this.page.Annotations;
        JavaAssertions.Equal(3, annotations.Count, null);
        JavaAssertions.True(annotations[0] is PDAnnotationRubberStamp, null);
        JavaAssertions.True(annotations[1] is PDAnnotationSquare, null);
        JavaAssertions.True(annotations[2] is PDAnnotationLink, null);
    }

    [Fact]
    public void ValidateAllFiltered() {
        var annotations = this.page.GetAnnotations((annotation) => false);
        JavaAssertions.Equal(0, annotations.Count, null);
    }

    [Fact]
    public void ValidateSelectedFew() {
        var annotations = this.page.GetAnnotations((annotation) =>
            annotation is PDAnnotationLink || annotation is PDAnnotationSquare
        );
        JavaAssertions.Equal(2, annotations.Count, null);
        JavaAssertions.True(annotations[0] is PDAnnotationSquare, null);
        JavaAssertions.True(annotations[1] is PDAnnotationLink, null);
    }
}
