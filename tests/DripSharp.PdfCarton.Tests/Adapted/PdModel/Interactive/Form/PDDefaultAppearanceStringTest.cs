// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDDefaultAppearanceStringTest {
    PDResources resources = null;

    COSName fontResourceName = null;

    PDType1Font helvetica = null;

    public PDDefaultAppearanceStringTest() {
        SetUp();
    }

    internal virtual void SetUp() {
        this.resources = new PDResources();
        this.helvetica = new PDType1Font(Standard14Fonts.FontName.Helvetica);
        this.fontResourceName = this.resources.Add(this.helvetica);
    }

    [Fact]
    public void TestParseDAString() {
        var sampleString = new COSString(
            Support.TestPath("pdfbox", $"/{this.fontResourceName.Value} 12 Tf 0.019 0.305 0.627 rg")
        );
        var defaultAppearanceString = new PDDefaultAppearanceString(sampleString, this.resources);
        JavaAssertions.Equal((double)12, (double)defaultAppearanceString.FontSize, null, 0.001D);
        JavaAssertions.Equal(this.helvetica, defaultAppearanceString.Font, null);
        JavaAssertions.Equal(
            PDDeviceRGB.Instance,
            defaultAppearanceString.FontColor.ColorSpace,
            null
        );
        JavaAssertions.Equal(
            0.019D,
            (double)defaultAppearanceString.FontColor.Components[0],
            null,
            1.0E-4D
        );
        JavaAssertions.Equal(
            0.305D,
            (double)defaultAppearanceString.FontColor.Components[1],
            null,
            1.0E-4D
        );
        JavaAssertions.Equal(
            0.627D,
            (double)defaultAppearanceString.FontColor.Components[2],
            null,
            1.0E-4D
        );
    }

    [Fact]
    public void TestFontResourceUnavailable() {
        var sampleString =
            new COSString(Support.TestPath("pdfbox", "/Helvetica 12 Tf 0.019 0.305 0.627 rg"));
        JavaAssertions.Throws<IOException>(
            () => {
                new PDDefaultAppearanceString(sampleString, this.resources);
            },
            null
        );
    }

    [Fact]
    public void TestWrongNumberOfColorArguments() {
        var sampleString =
            new COSString(Support.TestPath("pdfbox", "/Helvetica 12 Tf 0.305 0.627 rg"));
        JavaAssertions.Throws<IOException>(
            () => {
                new PDDefaultAppearanceString(sampleString, this.resources);
            },
            null
        );
    }
}
