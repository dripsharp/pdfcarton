// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Blend;

public class BlendModeTest {
    internal virtual void TestInstances() {
        JavaAssertions.Equal(BlendMode.Normal, BlendMode.GetInstance(COSName.Normal), null);
        JavaAssertions.Equal(BlendMode.Normal, BlendMode.GetInstance(COSName.Compatible), null);
        JavaAssertions.Equal(BlendMode.Multiply, BlendMode.GetInstance(COSName.Multiply), null);
        JavaAssertions.Equal(BlendMode.Screen, BlendMode.GetInstance(COSName.Screen), null);
        JavaAssertions.Equal(BlendMode.Overlay, BlendMode.GetInstance(COSName.Overlay), null);
        JavaAssertions.Equal(BlendMode.Darken, BlendMode.GetInstance(COSName.Darken), null);
        JavaAssertions.Equal(BlendMode.Lighten, BlendMode.GetInstance(COSName.Lighten), null);
        JavaAssertions.Equal(BlendMode.ColorDodge, BlendMode.GetInstance(COSName.ColorDodge), null);
        JavaAssertions.Equal(BlendMode.ColorBurn, BlendMode.GetInstance(COSName.ColorBurn), null);
        JavaAssertions.Equal(BlendMode.HardLight, BlendMode.GetInstance(COSName.HardLight), null);
        JavaAssertions.Equal(BlendMode.SoftLight, BlendMode.GetInstance(COSName.SoftLight), null);
        JavaAssertions.Equal(BlendMode.Difference, BlendMode.GetInstance(COSName.Difference), null);
        JavaAssertions.Equal(BlendMode.Exclusion, BlendMode.GetInstance(COSName.Exclusion), null);
        JavaAssertions.Equal(BlendMode.Hue, BlendMode.GetInstance(COSName.Hue), null);
        JavaAssertions.Equal(BlendMode.Saturation, BlendMode.GetInstance(COSName.Saturation), null);
        JavaAssertions.Equal(BlendMode.Luminosity, BlendMode.GetInstance(COSName.Luminosity), null);
        JavaAssertions.Equal(BlendMode.Color, BlendMode.GetInstance(COSName.Color), null);
        var cosArrayOverlay = new COSArray();
        cosArrayOverlay.Add(COSName.Overlay);
        JavaAssertions.Equal(BlendMode.Overlay, BlendMode.GetInstance(cosArrayOverlay), null);
        var cosArrayInteger = new COSArray();
        cosArrayInteger.Add(COSInteger.Get(0));
        JavaAssertions.Equal(BlendMode.Normal, BlendMode.GetInstance(cosArrayInteger), null);
    }

    internal virtual void TestBlendModeNormal() {
        JavaAssertions.True(BlendMode.Normal.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Normal.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Normal.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Normal, BlendMode.Normal.COSName, null);
        JavaAssertions.Equal(3.0F, BlendMode.Normal.BlendChannelFunction(3.0F, 5.0F), null);
        JavaAssertions.Equal(COSName.Normal, BlendMode.Compatible.COSName, null);
    }

    internal virtual void TestBlendModeMultiply() {
        JavaAssertions.True(BlendMode.Multiply.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Multiply.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Multiply.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Multiply, BlendMode.Multiply.COSName, null);
        JavaAssertions.Equal(15.0F, BlendMode.Multiply.BlendChannelFunction(3.0F, 5.0F), null);
    }

    internal virtual void TestBlendModeScreen() {
        JavaAssertions.True(BlendMode.Screen.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Screen.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Screen.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Screen, BlendMode.Screen.COSName, null);
        JavaAssertions.Equal(-7.0F, BlendMode.Screen.BlendChannelFunction(3.0F, 5.0F), null);
    }

    internal virtual void TestBlendModeOverlay() {
        JavaAssertions.True(BlendMode.Overlay.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Overlay.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Overlay.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Overlay, BlendMode.Overlay.COSName, null);
        JavaAssertions.Equal(0.0F, BlendMode.Overlay.BlendChannelFunction(1.0F, 0.0F), null);
        JavaAssertions.Equal(0.3F, BlendMode.Overlay.BlendChannelFunction(0.5F, 0.3F), null);
    }

    internal virtual void TestBlendModeDarken() {
        JavaAssertions.True(BlendMode.Darken.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Darken.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Darken.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Darken, BlendMode.Darken.COSName, null);
        JavaAssertions.Equal(3.0F, BlendMode.Darken.BlendChannelFunction(3.0F, 5.0F), null);
    }

    internal virtual void TestBlendModeLighten() {
        JavaAssertions.True(BlendMode.Lighten.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Lighten.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Lighten.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Lighten, BlendMode.Lighten.COSName, null);
        JavaAssertions.Equal(5.0F, BlendMode.Lighten.BlendChannelFunction(3.0F, 5.0F), null);
    }

    internal virtual void TestBlendModeColorDodge() {
        JavaAssertions.True(BlendMode.ColorDodge.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.ColorDodge.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.ColorDodge.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.ColorDodge, BlendMode.ColorDodge.COSName, null);
        JavaAssertions.Equal(0.0F, BlendMode.ColorDodge.BlendChannelFunction(1.0F, 0.0F), null);
        JavaAssertions.Equal(1.0F, BlendMode.ColorDodge.BlendChannelFunction(0.3F, 0.7F), null);
    }

    internal virtual void TestBlendModeColorBurn() {
        JavaAssertions.True(BlendMode.ColorBurn.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.ColorBurn.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.ColorBurn.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.ColorBurn, BlendMode.ColorBurn.COSName, null);
        JavaAssertions.Equal(1.0F, BlendMode.ColorBurn.BlendChannelFunction(0.0F, 1.0F), null);
        JavaAssertions.Equal(0.0F, BlendMode.ColorBurn.BlendChannelFunction(0.7F, 0.3F), null);
    }

    internal virtual void TestBlendModeHardLight() {
        JavaAssertions.True(BlendMode.HardLight.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.HardLight.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.HardLight.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.HardLight, BlendMode.HardLight.COSName, null);
        JavaAssertions.Equal(0.0F, BlendMode.HardLight.BlendChannelFunction(0.0F, 0.5F), null);
        JavaAssertions.Equal(0.2F, BlendMode.HardLight.BlendChannelFunction(0.2F, 0.5F), null);
        JavaAssertions.Equal(0.52F, BlendMode.HardLight.BlendChannelFunction(0.6F, 0.4F), null);
    }

    internal virtual void TestBlendModeSoftLight() {
        JavaAssertions.True(BlendMode.SoftLight.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.SoftLight.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.SoftLight.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.SoftLight, BlendMode.SoftLight.COSName, null);
        JavaAssertions.Equal(0.25F, BlendMode.SoftLight.BlendChannelFunction(0.0F, 0.5F), null);
        JavaAssertions.Equal(0.35F, BlendMode.SoftLight.BlendChannelFunction(0.2F, 0.5F), null);
        JavaAssertions.Equal(0.2F, BlendMode.SoftLight.BlendChannelFunction(0.5F, 0.2F), null);
    }

    internal virtual void TestBlendModeDifference() {
        JavaAssertions.True(BlendMode.Difference.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Difference.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Difference.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Difference, BlendMode.Difference.COSName, null);
        JavaAssertions.Equal(2.0F, BlendMode.Difference.BlendChannelFunction(3.0F, 5.0F), null);
    }

    internal virtual void TestBlendModeExclusion() {
        JavaAssertions.True(BlendMode.Exclusion.IsSeparableBlendMode, null);
        JavaAssertions.Null(BlendMode.Exclusion.BlendFunction, null);
        JavaAssertions.NotNull(BlendMode.Exclusion.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Exclusion, BlendMode.Exclusion.COSName, null);
    }

    internal virtual void TestBlendModeHue() {
        JavaAssertions.False(BlendMode.Hue.IsSeparableBlendMode, null);
        JavaAssertions.NotNull(BlendMode.Hue.BlendFunction, null);
        JavaAssertions.Null(BlendMode.Hue.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Hue, BlendMode.Hue.COSName, null);
    }

    internal virtual void TestBlendModeSaturation() {
        JavaAssertions.False(BlendMode.Saturation.IsSeparableBlendMode, null);
        JavaAssertions.NotNull(BlendMode.Saturation.BlendFunction, null);
        JavaAssertions.Null(BlendMode.Saturation.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Saturation, BlendMode.Saturation.COSName, null);
    }

    internal virtual void TestBlendModeLuminosity() {
        JavaAssertions.False(BlendMode.Luminosity.IsSeparableBlendMode, null);
        JavaAssertions.NotNull(BlendMode.Luminosity.BlendFunction, null);
        JavaAssertions.Null(BlendMode.Luminosity.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Luminosity, BlendMode.Luminosity.COSName, null);
    }

    internal virtual void TestBlendModeColor() {
        JavaAssertions.False(BlendMode.Color.IsSeparableBlendMode, null);
        JavaAssertions.NotNull(BlendMode.Color.BlendFunction, null);
        JavaAssertions.Null(BlendMode.Color.BlendChannelFunction, null);
        JavaAssertions.Equal(COSName.Color, BlendMode.Color.COSName, null);
    }

    [Xunit.Fact]
    public void __Upstream_3103164257_c1cca7d55d06c9fb() {
        try {
            TestBlendModeColor();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3251746000_3b808415eaddc528() {
        try {
            TestBlendModeColorBurn();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2021532918_c69920078028e397() {
        try {
            TestBlendModeColorDodge();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724685921_dbe5844163958b6a() {
        try {
            TestBlendModeDarken();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2485300223_0fbe677e6d3cfaee() {
        try {
            TestBlendModeDifference();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2957960908_60f0ebdfe2304e8a() {
        try {
            TestBlendModeExclusion();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0561088489_ff0ef92e4b248a8d() {
        try {
            TestBlendModeHardLight();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3600995446_f4bd42ae944e1e41() {
        try {
            TestBlendModeHue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0654550205_093a10040517047d() {
        try {
            TestBlendModeLighten();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2931161219_6558d7b641d0a92b() {
        try {
            TestBlendModeLuminosity();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2773050726_589a429d52026489() {
        try {
            TestBlendModeMultiply();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2023908521_e771830f4a248d4a() {
        try {
            TestBlendModeNormal();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3687683278_9747b183cc54eac0() {
        try {
            TestBlendModeOverlay();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0526447252_c95deb87ab8ea8d1() {
        try {
            TestBlendModeSaturation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2155964462_8dd54061d19b456d() {
        try {
            TestBlendModeScreen();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3476390922_7499fa1198ff0ec0() {
        try {
            TestBlendModeSoftLight();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2846285324_7c44287d8ddee0d6() {
        try {
            TestInstances();
        } finally { }
    }
}
