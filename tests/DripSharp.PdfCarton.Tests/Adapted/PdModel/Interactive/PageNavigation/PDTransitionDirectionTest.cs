// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDTransitionDirectionTest {
    [Fact]
    public void GetCOSBase() {
        JavaAssertions.Equal(COSName.None, PDTransitionDirection.None.COSBase, null);
        JavaAssertions.Equal(
            0,
            ((COSInteger)PDTransitionDirection.LeftToRight.COSBase).IntValue,
            null
        );
        JavaAssertions.Equal(
            90,
            ((COSInteger)PDTransitionDirection.BottomToTop.COSBase).IntValue,
            null
        );
        JavaAssertions.Equal(
            180,
            ((COSInteger)PDTransitionDirection.RightToLeft.COSBase).IntValue,
            null
        );
        JavaAssertions.Equal(
            270,
            ((COSInteger)PDTransitionDirection.TopToBottom.COSBase).IntValue,
            null
        );
        JavaAssertions.Equal(
            315,
            ((COSInteger)PDTransitionDirection.TopLeftToBottomRight.COSBase).IntValue,
            null
        );
    }
}
