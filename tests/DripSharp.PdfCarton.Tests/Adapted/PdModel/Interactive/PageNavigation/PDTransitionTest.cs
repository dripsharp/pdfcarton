// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDTransitionTest {
    [Fact]
    public void DefaultStyle() {
        var transition = new PDTransition();
        JavaAssertions.Equal(COSName.Trans, transition.COSObject.GetCOSName(COSName.Type), null);
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionStyle.R), transition.Style, null);
    }

    [Fact]
    public void GetStyle() {
        var transition = new PDTransition(PDTransitionStyle.Fade);
        JavaAssertions.Equal(COSName.Trans, transition.COSObject.GetCOSName(COSName.Type), null);
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionStyle.Fade), transition.Style, null);
    }

    [Fact]
    public void DefaultValues() {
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

    [Fact]
    public void Dimension() {
        var transition = new PDTransition();
        transition.SetDimension(PDTransitionDimension.H);
        JavaAssertions.Equal(
            JavaCompat.EnumName(PDTransitionDimension.H),
            transition.Dimension,
            null
        );
    }

    [Fact]
    public void DirectionNone() {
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

    [Fact]
    public void DirectionNumber() {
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

    [Fact]
    public void Motion() {
        var transition = new PDTransition();
        transition.SetMotion(PDTransitionMotion.O);
        JavaAssertions.Equal(JavaCompat.EnumName(PDTransitionMotion.O), transition.Motion, null);
    }

    [Fact]
    public void Duration() {
        var transition = new PDTransition();
        transition.Duration = 4;
        JavaAssertions.Equal((float)4, transition.Duration, null, (float)0);
    }

    [Fact]
    public void FlyScale() {
        var transition = new PDTransition();
        transition.FlyScale = 4;
        JavaAssertions.Equal((float)4, transition.FlyScale, null, (float)0);
    }

    [Fact]
    public void FlyArea() {
        var transition = new PDTransition();
        transition.IsFlyAreaOpaque = true;
        JavaAssertions.True(transition.IsFlyAreaOpaque, null);
    }
}
