// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDTransitionDirectionTest {
    [Theory]
    [InlineData(PDTransitionDirection.LeftToRight, 0)]
    [InlineData(PDTransitionDirection.BottomToTop, 90)]
    [InlineData(PDTransitionDirection.RightToLeft, 180)]
    [InlineData(PDTransitionDirection.TopToBottom, 270)]
    [InlineData(PDTransitionDirection.TopLeftToBottomRight, 315)]
    public void IsWrittenAsAngle(PDTransitionDirection direction, int angle) {
        var transition = new PDTransition { Direction = direction };
        Assert.Equal(COSInteger.Get(angle), transition.COSObject.GetDictionaryObject(COSName.Di));
        Assert.Equal(direction, transition.Direction);
    }

    [Fact]
    public void NoneIsWrittenAsName() {
        var transition = new PDTransition { Direction = PDTransitionDirection.None };
        Assert.Equal(COSName.None, transition.COSObject.GetDictionaryObject(COSName.Di));
        Assert.Equal(PDTransitionDirection.None, transition.Direction);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(45)]
    public void OtherAnglesAreLeftToRight(int angle) {
        var transition = new PDTransition();
        transition.COSObject.SetInt(COSName.Di, angle);
        Assert.Equal(PDTransitionDirection.LeftToRight, transition.Direction);
    }
}
