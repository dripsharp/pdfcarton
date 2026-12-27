// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/blend/BlendMode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Blend;

public class BlendMode {
    static readonly BlendChannelFunction fNormal;

    static readonly BlendChannelFunction fMultiply;

    static readonly BlendChannelFunction fScreen;

    static readonly BlendChannelFunction fOverlay;

    static readonly BlendChannelFunction fDarken;

    static readonly BlendChannelFunction fLighten;

    static readonly BlendChannelFunction fColorDodge;

    static readonly BlendChannelFunction fColorBurn;

    static readonly BlendChannelFunction fHardLight;

    static readonly BlendChannelFunction fSoftLight;

    static readonly BlendChannelFunction fDifference;

    static readonly BlendChannelFunction fExclusion;

    static readonly BlendFunction fHue;

    static readonly BlendFunction fSaturation;

    static readonly BlendFunction fColor;

    static readonly BlendFunction fLuminosity;

    public static readonly BlendMode Normal;

    public static readonly BlendMode Compatible;

    public static readonly BlendMode Multiply;

    public static readonly BlendMode Screen;

    public static readonly BlendMode Overlay;

    public static readonly BlendMode Darken;

    public static readonly BlendMode Lighten;

    public static readonly BlendMode ColorDodge;

    public static readonly BlendMode ColorBurn;

    public static readonly BlendMode HardLight;

    public static readonly BlendMode SoftLight;

    public static readonly BlendMode Difference;

    public static readonly BlendMode Exclusion;

    public static readonly BlendMode Hue;

    public static readonly BlendMode Saturation;

    public static readonly BlendMode Color;

    public static readonly BlendMode Luminosity;

    static readonly IDictionary<COSName, BlendMode> BLEND_MODES;

    static IDictionary<COSName, BlendMode> CreateBlendModeMap() {
        IDictionary<COSName, BlendMode> map = JavaCompat.NewJavaDictionary<COSName, BlendMode>(13);
        map[COSName.Normal] = Normal;
        map[COSName.Compatible] = Normal;
        map[COSName.Multiply] = Multiply;
        map[COSName.Screen] = Screen;
        map[COSName.Overlay] = Overlay;
        map[COSName.Darken] = Darken;
        map[COSName.Lighten] = Lighten;
        map[COSName.ColorDodge] = ColorDodge;
        map[COSName.ColorBurn] = ColorBurn;
        map[COSName.HardLight] = HardLight;
        map[COSName.SoftLight] = SoftLight;
        map[COSName.Difference] = Difference;
        map[COSName.Exclusion] = Exclusion;
        map[COSName.Hue] = Hue;
        map[COSName.Saturation] = Saturation;
        map[COSName.Luminosity] = Luminosity;
        map[COSName.Color] = Color;
        return map;
    }

    readonly COSName name = null;

    readonly BlendChannelFunction blendChannel = null;

    readonly BlendFunction blend = null;

    readonly bool isSeparable = default;

    BlendMode(COSName name, BlendChannelFunction blendChannel, BlendFunction blend) {
        this.name = name;
        this.blendChannel = blendChannel;
        this.blend = blend;
        this.isSeparable = blendChannel != null;
    }

    public virtual COSName COSName => this.name;

    public virtual bool IsSeparableBlendMode => this.isSeparable;

    public virtual BlendChannelFunction BlendChannelFunction => this.blendChannel;

    public virtual BlendFunction BlendFunction => this.blend;

    public static BlendMode GetInstance(COSBase cosBlendMode) {
        BlendMode result = null;
        if (cosBlendMode is COSName) {
            result = JavaCompat.MapGet(BLEND_MODES, cosBlendMode);
        } else {
            if (cosBlendMode is COSArray) {
                var cosBlendModeArray = (COSArray)cosBlendMode;
                for (int i = 0; i < cosBlendModeArray.Count; i++) {
                    var cosBase = cosBlendModeArray.GetObject(i);
                    if (cosBase is COSName) {
                        result = JavaCompat.MapGet(BLEND_MODES, cosBase);
                        if (result != null) {
                            break;
                        }
                    }
                }
            }
        }
        return result != null ? result : Normal;
    }

    static int Get255Value(float val) {
        return JavaCompat.NumberIntValue(Math.Floor(val >= 1.0D ? 255 : val * 255.0D));
    }

    static void GetSaturationRGB(float[] srcValues, float[] dstValues, float[] result) {
        var rd = Get255Value(dstValues[0]);
        var gd = Get255Value(dstValues[1]);
        var bd = Get255Value(dstValues[2]);
        var minb = Math.Min(rd, Math.Min(gd, bd));
        var maxb = Math.Max(rd, Math.Max(gd, bd));
        if (minb == maxb) {
            result[0] = gd / 255.0F;
            result[1] = gd / 255.0F;
            result[2] = gd / 255.0F;
            return;
        }
        var rs = Get255Value(srcValues[0]);
        var gs = Get255Value(srcValues[1]);
        var bs = Get255Value(srcValues[2]);
        var mins = Math.Min(rs, Math.Min(gs, bs));
        var maxs = Math.Max(rs, Math.Max(gs, bs));
        var scale = JavaCompat.IntegralDivide(maxs - mins << 16, maxb - minb);
        var y = rd * 77 + gd * 151 + bd * 28 + 128 >> 8;
        var r = y + ((rd - y) * scale + 32768 >> 16);
        var g = y + ((gd - y) * scale + 32768 >> 16);
        var b = y + ((bd - y) * scale + 32768 >> 16);
        if ((((r | g) | b) & 256) == 256) {
            int scalemin;
            int scalemax;
            var min = Math.Min(r, Math.Min(g, b));
            var max = Math.Max(r, Math.Max(g, b));
            if (min < 0) {
                scalemin = JavaCompat.IntegralDivide(y << 16, y - min);
            } else {
                scalemin = 65536;
            }
            if (max > 255) {
                scalemax = JavaCompat.IntegralDivide(255 - y << 16, max - y);
            } else {
                scalemax = 65536;
            }
            scale = Math.Min(scalemin, scalemax);
            r = y + ((r - y) * scale + 32768 >> 16);
            g = y + ((g - y) * scale + 32768 >> 16);
            b = y + ((b - y) * scale + 32768 >> 16);
        }
        result[0] = r / 255.0F;
        result[1] = g / 255.0F;
        result[2] = b / 255.0F;
    }

    static void GetLuminosityRGB(float[] srcValues, float[] dstValues, float[] result) {
        var rd = Get255Value(dstValues[0]);
        var gd = Get255Value(dstValues[1]);
        var bd = Get255Value(dstValues[2]);
        var rs = Get255Value(srcValues[0]);
        var gs = Get255Value(srcValues[1]);
        var bs = Get255Value(srcValues[2]);
        var delta = (rs - rd) * 77 + (gs - gd) * 151 + (bs - bd) * 28 + 128 >> 8;
        var r = rd + delta;
        var g = gd + delta;
        var b = bd + delta;
        if ((((r | g) | b) & 256) == 256) {
            int scale;
            var y = rs * 77 + gs * 151 + bs * 28 + 128 >> 8;
            if (delta > 0) {
                int max;
                max = Math.Max(r, Math.Max(g, b));
                scale = max == y ? 0 : JavaCompat.IntegralDivide(255 - y << 16, max - y);
            } else {
                int min;
                min = Math.Min(r, Math.Min(g, b));
                scale = y == min ? 0 : JavaCompat.IntegralDivide(y << 16, y - min);
            }
            r = y + ((r - y) * scale + 32768 >> 16);
            g = y + ((g - y) * scale + 32768 >> 16);
            b = y + ((b - y) * scale + 32768 >> 16);
        }
        result[0] = r / 255.0F;
        result[1] = g / 255.0F;
        result[2] = b / 255.0F;
    }

    public override string ToString() {
        return $"BlendMode{{name={this.name.Value}, isSeparable={JavaCompat.StringValueOf(this.isSeparable)}}}";
    }

    static BlendMode() {
        fNormal = (src, dest) => src;
        fMultiply = (src, dest) => src * dest;
        fScreen = (src, dest) => src + dest - src * dest;
        fOverlay = (src, dest) => dest <= 0.5D ? 2 * dest * src : 2 * (src + dest - src * dest) - 1;
        fDarken = Math.Min;
        fLighten = Math.Max;
        fColorDodge = (src, dest) => {
            if (JavaCompat.CompareFloat(dest, 0) == 0) {
                return 0.0F;
            }
            if (dest >= 1 - src) {
                return 1.0F;
            }
            return dest / (1 - src);
        };
        fColorBurn = (src, dest) => {
            if (JavaCompat.CompareFloat(dest, 1) == 0) {
                return 1.0F;
            }
            if (1 - dest >= src) {
                return 0.0F;
            }
            return 1 - (1 - dest) / src;
        };
        fHardLight =
            (src, dest) => src <= 0.5D ? 2 * dest * src : 2 * (src + dest - src * dest) - 1;
        fSoftLight = (src, dest) => {
            if (src <= 0.5D) {
                return dest - (1 - 2 * src) * dest * (1 - dest);
            } else {
                float d = dest <= 0.25D ? ((16 * dest - 12) * dest + 4) * dest : (float)Math.Sqrt(dest);
                return dest + (2 * src - 1) * (d - dest);
            }
        };
        fDifference = (src, dest) => Math.Abs(dest - src);
        fExclusion = (src, dest) => dest + src - 2 * dest * src;
        fHue = (src, dest, result) => {
            var temp = new float[3];
            GetSaturationRGB(dest, src, temp);
            GetLuminosityRGB(dest, temp, result);
        };
        fSaturation = GetSaturationRGB;
        fColor = (src, dest, result) => GetLuminosityRGB(dest, src, result);
        fLuminosity = GetLuminosityRGB;
        Normal = new BlendMode(COSName.Normal, fNormal, (BlendFunction)null);
        Compatible = Normal;
        Multiply = new BlendMode(COSName.Multiply, fMultiply, (BlendFunction)null);
        Screen = new BlendMode(COSName.Screen, fScreen, (BlendFunction)null);
        Overlay = new BlendMode(COSName.Overlay, fOverlay, (BlendFunction)null);
        Darken = new BlendMode(COSName.Darken, fDarken, (BlendFunction)null);
        Lighten = new BlendMode(COSName.Lighten, fLighten, (BlendFunction)null);
        ColorDodge = new BlendMode(COSName.ColorDodge, fColorDodge, (BlendFunction)null);
        ColorBurn = new BlendMode(COSName.ColorBurn, fColorBurn, (BlendFunction)null);
        HardLight = new BlendMode(COSName.HardLight, fHardLight, (BlendFunction)null);
        SoftLight = new BlendMode(COSName.SoftLight, fSoftLight, (BlendFunction)null);
        Difference = new BlendMode(COSName.Difference, fDifference, (BlendFunction)null);
        Exclusion = new BlendMode(COSName.Exclusion, fExclusion, (BlendFunction)null);
        Hue = new BlendMode(COSName.Hue, (BlendChannelFunction)null, fHue);
        Saturation = new BlendMode(COSName.Saturation, (BlendChannelFunction)null, fSaturation);
        Color = new BlendMode(COSName.Color, (BlendChannelFunction)null, fColor);
        Luminosity = new BlendMode(COSName.Luminosity, (BlendChannelFunction)null, fLuminosity);
        BLEND_MODES = CreateBlendModeMap();
    }
}

public delegate void BlendFunction(float[] src, float[] dest, float[] result);
public delegate float BlendChannelFunction(float src, float dest);
