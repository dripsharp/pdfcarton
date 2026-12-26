// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Blend;

public class BlendModeTest {
  internal virtual void TestInstances() {
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Normal),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Compatible),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Multiply,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Multiply),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Screen,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Screen),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Overlay),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Darken,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Darken),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Lighten,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Lighten),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorDodge,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.ColorDodge),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorBurn,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.ColorBurn),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.HardLight),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.SoftLight),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Difference,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Difference),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Exclusion,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Exclusion),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Hue,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Hue),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Saturation,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Saturation),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Luminosity,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Luminosity),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Color,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.Color),
      null);
    global::DripSharp.PdfCarton.Cos.COSArray cosArrayOverlay
      = new global::DripSharp.PdfCarton.Cos.COSArray();
    cosArrayOverlay.Add(global::DripSharp.PdfCarton.Cos.COSName.Overlay);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(cosArrayOverlay),
      null);
    global::DripSharp.PdfCarton.Cos.COSArray cosArrayInteger
      = new global::DripSharp.PdfCarton.Cos.COSArray();
    cosArrayInteger.Add(global::DripSharp.PdfCarton.Cos.COSInteger.Get((long)(0)));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.GetInstance(cosArrayInteger),
      null);
  }

  internal virtual void TestBlendModeNormal() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Normal,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(3.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Normal.BlendChannelFunction.BlendChannel(3.0F,
      5.0F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Normal,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Compatible.COSName, null);
  }

  internal virtual void TestBlendModeMultiply() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Multiply.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Multiply.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Multiply.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Multiply,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Multiply.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(15.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Multiply.BlendChannelFunction.BlendChannel(3.0F,
      5.0F), null);
  }

  internal virtual void TestBlendModeScreen() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Screen.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Screen.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Screen.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Screen,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Screen.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(-7.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Screen.BlendChannelFunction.BlendChannel(3.0F,
      5.0F), null);
  }

  internal virtual void TestBlendModeOverlay() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Overlay,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay.BlendChannelFunction.BlendChannel(1.0F,
      0.0F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.3F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Overlay.BlendChannelFunction.BlendChannel(0.5F,
      0.3F), null);
  }

  internal virtual void TestBlendModeDarken() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Darken.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Darken.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Darken.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Darken,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Darken.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(3.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Darken.BlendChannelFunction.BlendChannel(3.0F,
      5.0F), null);
  }

  internal virtual void TestBlendModeLighten() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Lighten.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Lighten.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Lighten.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Lighten,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Lighten.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(5.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Lighten.BlendChannelFunction.BlendChannel(3.0F,
      5.0F), null);
  }

  internal virtual void TestBlendModeColorDodge() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorDodge.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorDodge.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorDodge.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.ColorDodge,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorDodge.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorDodge.BlendChannelFunction.BlendChannel(1.0F,
      0.0F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(1.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorDodge.BlendChannelFunction.BlendChannel(0.3F,
      0.7F), null);
  }

  internal virtual void TestBlendModeColorBurn() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorBurn.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorBurn.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorBurn.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.ColorBurn,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorBurn.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(1.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorBurn.BlendChannelFunction.BlendChannel(0.0F,
      1.0F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.ColorBurn.BlendChannelFunction.BlendChannel(0.7F,
      0.3F), null);
  }

  internal virtual void TestBlendModeHardLight() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.HardLight,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight.BlendChannelFunction.BlendChannel(0.0F,
      0.5F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.2F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight.BlendChannelFunction.BlendChannel(0.2F,
      0.5F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.52F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.HardLight.BlendChannelFunction.BlendChannel(0.6F,
      0.4F), null);
  }

  internal virtual void TestBlendModeSoftLight() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.SoftLight,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.25F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight.BlendChannelFunction.BlendChannel(0.0F,
      0.5F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.35F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight.BlendChannelFunction.BlendChannel(0.2F,
      0.5F), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.2F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.SoftLight.BlendChannelFunction.BlendChannel(0.5F,
      0.2F), null);
  }

  internal virtual void TestBlendModeDifference() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Difference.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Difference.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Difference.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Difference,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Difference.COSName, null);
    global::DripSharp.Testing.JavaAssertions.Equal(2.0F,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Difference.BlendChannelFunction.BlendChannel(3.0F,
      5.0F), null);
  }

  internal virtual void TestBlendModeExclusion() {
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Exclusion.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Exclusion.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Exclusion.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Exclusion,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Exclusion.COSName, null);
  }

  internal virtual void TestBlendModeHue() {
    global::DripSharp.Testing.JavaAssertions.False(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Hue.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Hue.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Hue.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Hue,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Hue.COSName, null);
  }

  internal virtual void TestBlendModeSaturation() {
    global::DripSharp.Testing.JavaAssertions.False(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Saturation.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Saturation.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Saturation.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Saturation,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Saturation.COSName, null);
  }

  internal virtual void TestBlendModeLuminosity() {
    global::DripSharp.Testing.JavaAssertions.False(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Luminosity.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Luminosity.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Luminosity.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Luminosity,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Luminosity.COSName, null);
  }

  internal virtual void TestBlendModeColor() {
    global::DripSharp.Testing.JavaAssertions.False(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Color.IsSeparableBlendMode,
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Color.BlendFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Null(global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Color.BlendChannelFunction,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Color,
      global::DripSharp.PdfCarton.PdModel.Graphics.Blend.BlendMode.Color.COSName, null);
  }

  [Xunit.Fact]
  public void __Upstream_3103164257_c1cca7d55d06c9fb() {
    try {
      this.TestBlendModeColor();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3251746000_3b808415eaddc528() {
    try {
      this.TestBlendModeColorBurn();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2021532918_c69920078028e397() {
    try {
      this.TestBlendModeColorDodge();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1724685921_dbe5844163958b6a() {
    try {
      this.TestBlendModeDarken();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2485300223_0fbe677e6d3cfaee() {
    try {
      this.TestBlendModeDifference();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2957960908_60f0ebdfe2304e8a() {
    try {
      this.TestBlendModeExclusion();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0561088489_ff0ef92e4b248a8d() {
    try {
      this.TestBlendModeHardLight();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3600995446_f4bd42ae944e1e41() {
    try {
      this.TestBlendModeHue();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0654550205_093a10040517047d() {
    try {
      this.TestBlendModeLighten();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2931161219_6558d7b641d0a92b() {
    try {
      this.TestBlendModeLuminosity();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2773050726_589a429d52026489() {
    try {
      this.TestBlendModeMultiply();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2023908521_e771830f4a248d4a() {
    try {
      this.TestBlendModeNormal();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3687683278_9747b183cc54eac0() {
    try {
      this.TestBlendModeOverlay();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0526447252_c95deb87ab8ea8d1() {
    try {
      this.TestBlendModeSaturation();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2155964462_8dd54061d19b456d() {
    try {
      this.TestBlendModeScreen();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3476390922_7499fa1198ff0ec0() {
    try {
      this.TestBlendModeSoftLight();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2846285324_7c44287d8ddee0d6() {
    try {
      this.TestInstances();
    } finally {
    }
  }
}
