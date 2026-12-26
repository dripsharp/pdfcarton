// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageAnnotationsFiltering {
    PDPage page = null;

    internal virtual void InitMock() {
        var mockedPageWithAnnotations = new COSDictionary();
        var annotsDictionary = new COSArray();
        annotsDictionary.Add(new PDAnnotationRubberStamp().COSObject);
        annotsDictionary.Add(new PDAnnotationSquare().COSObject);
        annotsDictionary.Add(new PDAnnotationLink().COSObject);
        mockedPageWithAnnotations.SetItem(COSName.Annots, annotsDictionary);
        this.page = new PDPage(mockedPageWithAnnotations);
    }

    internal virtual void ValidateNoFiltering() {
        var annotations = this.page.Annotations;
        JavaAssertions.Equal(3, annotations.Count, null);
        JavaAssertions.True(annotations[0] is PDAnnotationRubberStamp, null);
        JavaAssertions.True(annotations[1] is PDAnnotationSquare, null);
        JavaAssertions.True(annotations[2] is PDAnnotationLink, null);
    }

    internal virtual void ValidateAllFiltered() {
        var annotations = this.page.GetAnnotations((annotation) => false);
        JavaAssertions.Equal(0, annotations.Count, null);
    }

    internal virtual void ValidateSelectedFew() {
        var annotations = this.page.GetAnnotations((annotation) =>
            annotation is PDAnnotationLink || annotation is PDAnnotationSquare
        );
        JavaAssertions.Equal(2, annotations.Count, null);
        JavaAssertions.True(annotations[0] is PDAnnotationSquare, null);
        JavaAssertions.True(annotations[1] is PDAnnotationLink, null);
    }

    [Xunit.Fact]
    public void __Upstream_1649126370_33237c144795dc10() {
        InitMock();
        try {
            ValidateAllFiltered();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2884737459_c5968a98247348b3() {
        InitMock();
        try {
            ValidateNoFiltering();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2416933895_dedfece20e9a6320() {
        InitMock();
        try {
            ValidateSelectedFew();
        } finally { }
    }
}
