// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDTransitionTest {
    internal virtual void DefaultStyle() {
        var transition = new PDTransition();
        JavaAssertions.Equal(COSName.Trans, transition.COSObject.GetCOSName(COSName.Type), null);
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionStyle.R), transition.Style, null);
    }

    internal virtual void GetStyle() {
        var transition = new PDTransition(PDTransitionStyle.Fade);
        JavaAssertions.Equal(COSName.Trans, transition.COSObject.GetCOSName(COSName.Type), null);
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionStyle.Fade), transition.Style, null);
    }

    internal virtual void DefaultValues() {
        var transition = new PDTransition(new COSDictionary());
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionStyle.R), transition.Style, null);
        JavaAssertions.Equal(
            JavaCompat.EnumName(PDTransitionDimension.H),
            transition.Dimension,
            null
        );
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionMotion.I), transition.Motion, null);
        JavaAssertions.Equal(COSInteger.Zero, transition.Direction, null);
        JavaAssertions.Equal((float)1, transition.Duration, null, (float)0);
        JavaAssertions.Equal((float)1, transition.FlyScale, null, (float)0);
        JavaAssertions.False(transition.IsFlyAreaOpaque, null);
    }

    internal virtual void Dimension() {
        var transition = new PDTransition();
        transition.SetDimension(PDTransitionDimension.H);
        JavaAssertions.Equal(
            JavaCompat.EnumName(PDTransitionDimension.H),
            transition.Dimension,
            null
        );
    }

    internal virtual void DirectionNone() {
        var transition = new PDTransition();
        transition.SetDirection(PDTransitionDirection.None);
        JavaAssertions.Equal(
            JavaCompat.ClassName(typeof(COSName), "DripSharp.PdfCarton", "org.apache.pdfbox"),
            JavaCompat.ClassName(
                ((object)transition.Direction).GetType(),
                "DripSharp.PdfCarton",
                "org.apache.pdfbox"
            ),
            null
        );
        JavaAssertions.Equal(COSName.None, transition.Direction, null);
    }

    internal virtual void DirectionNumber() {
        var transition = new PDTransition();
        transition.SetDirection(PDTransitionDirection.LeftToRight);
        JavaAssertions.Equal(
            JavaCompat.ClassName(typeof(COSInteger), "DripSharp.PdfCarton", "org.apache.pdfbox"),
            JavaCompat.ClassName(
                ((object)transition.Direction).GetType(),
                "DripSharp.PdfCarton",
                "org.apache.pdfbox"
            ),
            null
        );
        JavaAssertions.Equal(COSInteger.Zero, transition.Direction, null);
    }

    internal virtual void Motion() {
        var transition = new PDTransition();
        transition.SetMotion(PDTransitionMotion.O);
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionMotion.O), transition.Motion, null);
    }

    internal virtual void Duration() {
        var transition = new PDTransition();
        transition.Duration = 4;
        JavaAssertions.Equal((float)4, transition.Duration, null, (float)0);
    }

    internal virtual void FlyScale() {
        var transition = new PDTransition();
        transition.FlyScale = 4;
        JavaAssertions.Equal((float)4, transition.FlyScale, null, (float)0);
    }

    internal virtual void FlyArea() {
        var transition = new PDTransition();
        transition.IsFlyAreaOpaque = true;
        JavaAssertions.True(transition.IsFlyAreaOpaque, null);
    }

    [Xunit.Fact]
    public void __Upstream_1486166000_51b5d176fc03bf96() {
        try {
            DefaultStyle();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3189435075_3d62201e5949b37a() {
        try {
            DefaultValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1052470630_3e2c1b648eb3c40d() {
        try {
            Dimension();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1617384279_94ff877800aa1e3f() {
        try {
            DirectionNone();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3828609960_ac22c8479b6ee517() {
        try {
            DirectionNumber();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0155471252_ed495eb8cb85f844() {
        try {
            Duration();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1389322144_d5bdcbf7db926b11() {
        try {
            FlyArea();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0135486615_42d06c1237f1bf36() {
        try {
            FlyScale();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4113089531_0d010d0d54a6fb53() {
        try {
            GetStyle();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1079164854_336cdf0d66bc0941() {
        try {
            Motion();
        } finally { }
    }
}
