// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageAnnotationsFiltering {
  private global::DripSharp.PdfCarton.PdModel.PDPage page = null!;

  internal virtual void InitMock() {
    global::DripSharp.PdfCarton.Cos.COSDictionary mockedPageWithAnnotations
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    global::DripSharp.PdfCarton.Cos.COSArray annotsDictionary
      = new global::DripSharp.PdfCarton.Cos.COSArray();
    annotsDictionary.Add(new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationRubberStamp().GetCOSObject());
    annotsDictionary.Add(new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquare().GetCOSObject());
    annotsDictionary.Add(new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink().GetCOSObject());
    mockedPageWithAnnotations.SetItem(global::DripSharp.PdfCarton.Cos.COSName.Annots,
      annotsDictionary);
    this.page = new global::DripSharp.PdfCarton.PdModel.PDPage(mockedPageWithAnnotations);
  }

  internal virtual void ValidateNoFiltering() {
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations
      = this.page.GetAnnotations();
    global::DripSharp.Testing.JavaAssertions.Equal(3,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
      0) is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationRubberStamp),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
      1) is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquare), null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
      2) is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink), null);
  }

  internal virtual void ValidateAllFiltered() {
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations
      = this.page.GetAnnotations(new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.__AnnotationFilterFunctionalAdapter((annotation)
      => false));
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
  }

  internal virtual void ValidateSelectedFew() {
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation> annotations
      = this.page.GetAnnotations(new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.__AnnotationFilterFunctionalAdapter((annotation)
      => ((annotation is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink)
      || (annotation is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquare))));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(annotations), null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
      0) is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationSquare), null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.Runtime.JavaCompat.ListGet(annotations,
      1) is global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationLink), null);
  }

  [Xunit.Fact]
  public void __Upstream_1649126370_33237c144795dc10() {
    this.InitMock();
    try {
      this.ValidateAllFiltered();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2884737459_c5968a98247348b3() {
    this.InitMock();
    try {
      this.ValidateNoFiltering();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2416933895_dedfece20e9a6320() {
    this.InitMock();
    try {
      this.ValidateSelectedFew();
    } finally {
    }
  }
}
