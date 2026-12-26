// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDTransitionTest {
  internal virtual void DefaultStyle() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Trans,
      transition.COSObject.GetCOSName(global::DripSharp.PdfCarton.Cos.COSName.Type), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionStyle.R),
      transition.Style, null);
  }

  internal virtual void GetStyle() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionStyle.Fade);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Trans,
      transition.COSObject.GetCOSName(global::DripSharp.PdfCarton.Cos.COSName.Type), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionStyle.Fade),
      transition.Style, null);
  }

  internal virtual void DefaultValues() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition(new global::DripSharp.PdfCarton.Cos.COSDictionary());
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionStyle.R),
      transition.Style, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDimension.H),
      transition.Dimension, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionMotion.I),
      transition.Motion, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSInteger.Zero,
      transition.Direction, null);
    global::DripSharp.Testing.JavaAssertions.Equal((float)(1), transition.Duration, null,
      (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(1), transition.FlyScale, null,
      (float)(0));
    global::DripSharp.Testing.JavaAssertions.False(transition.IsFlyAreaOpaque, null);
  }

  internal virtual void Dimension() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    transition.SetDimension(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDimension.H);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDimension.H),
      transition.Dimension, null);
  }

  internal virtual void DirectionNone() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    transition.SetDirection(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.None);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.ClassName(typeof(global::DripSharp.PdfCarton.Cos.COSName),
      "DripSharp.PdfCarton", "org.apache.pdfbox"),
      global::DripSharp.Runtime.JavaCompat.ClassName(((object)(transition.Direction)).GetType(),
      "DripSharp.PdfCarton", "org.apache.pdfbox"), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.None,
      transition.Direction, null);
  }

  internal virtual void DirectionNumber() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    transition.SetDirection(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.LeftToRight);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.ClassName(typeof(global::DripSharp.PdfCarton.Cos.COSInteger),
      "DripSharp.PdfCarton", "org.apache.pdfbox"),
      global::DripSharp.Runtime.JavaCompat.ClassName(((object)(transition.Direction)).GetType(),
      "DripSharp.PdfCarton", "org.apache.pdfbox"), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSInteger.Zero,
      transition.Direction, null);
  }

  internal virtual void Motion() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    transition.SetMotion(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionMotion.O);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionMotion.O),
      transition.Motion, null);
  }

  internal virtual void Duration() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    transition.Duration = (float)(4);
    global::DripSharp.Testing.JavaAssertions.Equal((float)(4), transition.Duration, null,
      (float)(0));
  }

  internal virtual void FlyScale() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    transition.FlyScale = (float)(4);
    global::DripSharp.Testing.JavaAssertions.Equal((float)(4), transition.FlyScale, null,
      (float)(0));
  }

  internal virtual void FlyArea() {
    global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
      = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition();
    transition.IsFlyAreaOpaque = true;
    global::DripSharp.Testing.JavaAssertions.True(transition.IsFlyAreaOpaque, null);
  }

  [Xunit.Fact]
  public void __Upstream_1486166000_51b5d176fc03bf96() {
    try {
      this.DefaultStyle();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3189435075_3d62201e5949b37a() {
    try {
      this.DefaultValues();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1052470630_3e2c1b648eb3c40d() {
    try {
      this.Dimension();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1617384279_94ff877800aa1e3f() {
    try {
      this.DirectionNone();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3828609960_ac22c8479b6ee517() {
    try {
      this.DirectionNumber();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0155471252_ed495eb8cb85f844() {
    try {
      this.Duration();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1389322144_d5bdcbf7db926b11() {
    try {
      this.FlyArea();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0135486615_42d06c1237f1bf36() {
    try {
      this.FlyScale();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4113089531_0d010d0d54a6fb53() {
    try {
      this.GetStyle();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1079164854_336cdf0d66bc0941() {
    try {
      this.Motion();
    } finally {
    }
  }
}
