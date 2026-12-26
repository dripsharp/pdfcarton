// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/PDExtendedGraphicsState.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Blend;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public class PDExtendedGraphicsState : ICOSObjectable {
    readonly COSDictionary dict = null;

    readonly IResourceCache cache = null;

    public PDExtendedGraphicsState() {
        this.dict = new COSDictionary();
        this.dict.SetItem(COSName.Type, COSName.ExtGState);
        this.cache = null;
    }

    public PDExtendedGraphicsState(COSDictionary dictionary)
        : this(dictionary, (IResourceCache)null) { }

    public PDExtendedGraphicsState(COSDictionary dictionary, IResourceCache resourceCache) {
        this.dict = dictionary;
        this.cache = resourceCache;
    }

    public virtual void CopyIntoGraphicsState(PDGraphicsState gs) {
        foreach (var key in this.dict.KeySet()) {
            if (key.Equals(COSName.Lw)) {
                gs.LineWidth = DefaultIfNull(LineWidth, 1);
            } else {
                if (key.Equals(COSName.Lc)) {
                    gs.LineCap = LineCapStyle;
                } else {
                    if (key.Equals(COSName.Lj)) {
                        gs.LineJoin = LineJoinStyle;
                    } else {
                        if (key.Equals(COSName.Ml)) {
                            gs.MiterLimit = DefaultIfNull(MiterLimit, 10);
                        } else {
                            if (key.Equals(COSName.D)) {
                                gs.LineDashPattern = LineDashPattern;
                            } else {
                                if (key.Equals(COSName.Ri)) {
                                    gs.RenderingIntent = RenderingIntent;
                                } else {
                                    if (key.Equals(COSName.Opm)) {
                                        var overprintMode = OverprintMode;
                                        gs.OverprintMode = overprintMode != null ? overprintMode.Value : 0;
                                    } else {
                                        if (key.Equals(COSName.Op)) {
                                            gs.IsOverprint = StrokingOverprintControl;
                                        } else {
                                            if (key.Equals(COSName.OpNs)) {
                                                gs.IsNonStrokingOverprint = NonStrokingOverprintControl;
                                            } else {
                                                if (key.Equals(COSName.Font)) {
                                                    var setting = FontSetting;
                                                    if (setting != null) {
                                                        gs.TextState.Font = setting.Font;
                                                        gs.TextState.FontSize = setting.FontSize;
                                                    }
                                                } else {
                                                    if (key.Equals(COSName.Fl)) {
                                                        gs.Flatness =
                                                            DefaultIfNull(FlatnessTolerance, 1.0F);
                                                    } else {
                                                        if (key.Equals(COSName.Sm)) {
                                                            gs.Smoothness = DefaultIfNull(
                                                                SmoothnessTolerance,
                                                                0
                                                            );
                                                        } else {
                                                            if (key.Equals(COSName.Sa)) {
                                                                gs.IsStrokeAdjustment =
                                                                    AutomaticStrokeAdjustment;
                                                            } else {
                                                                if (key.Equals(COSName.Ca)) {
                                                                    gs.AlphaConstant = DefaultIfNull(
                                                                        StrokingAlphaConstant,
                                                                        1.0F
                                                                    );
                                                                } else {
                                                                    if (key.Equals(COSName.CaNs)) {
                                                                        gs.NonStrokeAlphaConstant = DefaultIfNull(
                                                                            NonStrokingAlphaConstant,
                                                                            1.0F
                                                                        );
                                                                    } else {
                                                                        if (key.Equals(COSName.Ais)) {
                                                                            gs.IsAlphaSource =
                                                                                AlphaSourceFlag;
                                                                        } else {
                                                                            if (key.Equals(COSName.Tk)) {
                                                                                gs.TextState.KnockoutFlag =
                                                                                    TextKnockoutFlag;
                                                                            } else {
                                                                                if (key.Equals(
                                                                                    COSName.Smask
                                                                                )) {
                                                                                    var softmask =
                                                                                        SoftMask;
                                                                                    if (softmask != null) {
                                                                                        softmask.InitialTransformationMatrix =
                                                                                            gs.CurrentTransformationMatrix.Clone();
                                                                                    }
                                                                                    gs.SoftMask = softmask;
                                                                                } else {
                                                                                    if (key.Equals(
                                                                                        COSName.Bm
                                                                                    )) {
                                                                                        gs.BlendMode =
                                                                                            BlendMode;
                                                                                    } else {
                                                                                        if (key.Equals(
                                                                                            COSName.Tr
                                                                                        )) {
                                                                                            if (this.dict.ContainsKey(
                                                                                                COSName.Tr2
                                                                                            )) {
                                                                                                continue;
                                                                                            }
                                                                                            gs.Transfer =
                                                                                                Transfer;
                                                                                        } else {
                                                                                            if (key.Equals(
                                                                                                COSName.Tr2
                                                                                            )) {
                                                                                                gs.Transfer =
                                                                                                    Transfer2;
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    float DefaultIfNull(float? standardValue, float defaultValue) {
        return standardValue != null ? standardValue.Value : defaultValue;
    }

    public virtual COSDictionary COSObject => this.dict;

    public virtual float? LineWidth {
        get => GetFloatItem(COSName.Lw);
        set => SetFloatItem(COSName.Lw, value);
    }

    public virtual int LineCapStyle {
        get => this.dict.GetInt(COSName.Lc);
        set => this.dict.SetInt(COSName.Lc, value);
    }

    public virtual int LineJoinStyle {
        get => this.dict.GetInt(COSName.Lj);
        set => this.dict.SetInt(COSName.Lj, value);
    }

    public virtual float? MiterLimit {
        get => GetFloatItem(COSName.Ml);
        set => SetFloatItem(COSName.Ml, value);
    }

    public virtual PDLineDashPattern LineDashPattern {
        get {
            PDLineDashPattern retval = null;
            var dp = this.dict.GetCOSArray(COSName.D);
            if (dp != null && dp.Count == 2) {
                var dashArray = dp.GetObject(0);
                var phase = dp.GetObject(1);
                if (dashArray is COSArray && phase is COSNumber) {
                    retval =
                        new PDLineDashPattern((COSArray)dashArray, ((COSNumber)phase).IntValue);
                }
            }
            return retval;
        }
        set => this.dict.SetItem(COSName.D, value.COSObject);
    }

    public virtual RenderingIntent RenderingIntent {
        get {
            var ri = this.dict.GetNameAsString("RI");
            if (ri != null) {
                return RenderingIntent.FromString(ri);
            } else {
                return null;
            }
        }
    }

    public virtual void SetRenderingIntent(string ri) {
        this.dict.SetName("RI", ri);
    }

    public virtual bool StrokingOverprintControl {
        get => this.dict.GetBoolean(COSName.Op, false);
        set => this.dict.SetBoolean(COSName.Op, value);
    }

    public virtual bool NonStrokingOverprintControl {
        get => this.dict.GetBoolean(COSName.OpNs, StrokingOverprintControl);
        set => this.dict.SetBoolean(COSName.OpNs, value);
    }

    public virtual int? OverprintMode {
        get {
            int? retval = null;
            var @base = this.dict.GetDictionaryObject(COSName.Opm);
            if (@base is COSNumber) {
                var value = (COSNumber)@base;
                retval = value.IntValue;
            }
            return retval;
        }
        set {
            if (value == null) {
                this.dict.RemoveItem(COSName.Opm);
            } else {
                this.dict.SetInt(COSName.Opm, value.Value);
            }
        }
    }

    public virtual PDFontSetting FontSetting {
        get {
            var font = this.dict.GetCOSArray(COSName.Font);
            return font != null ? new PDFontSetting(font) : (PDFontSetting)null;
        }
        set => this.dict.SetItem(COSName.Font, value);
    }

    public virtual float? FlatnessTolerance {
        get => GetFloatItem(COSName.Fl);
        set => SetFloatItem(COSName.Fl, value);
    }

    public virtual float? SmoothnessTolerance {
        get => GetFloatItem(COSName.Sm);
        set => SetFloatItem(COSName.Sm, value);
    }

    public virtual bool AutomaticStrokeAdjustment {
        get => this.dict.GetBoolean(COSName.Sa, false);
        set => this.dict.SetBoolean(COSName.Sa, value);
    }

    public virtual float? StrokingAlphaConstant {
        get => GetFloatItem(COSName.Ca);
        set => SetFloatItem(COSName.Ca, value);
    }

    public virtual float? NonStrokingAlphaConstant {
        get => GetFloatItem(COSName.CaNs);
        set => SetFloatItem(COSName.CaNs, value);
    }

    public virtual bool AlphaSourceFlag {
        get => this.dict.GetBoolean(COSName.Ais, false);
        set => this.dict.SetBoolean(COSName.Ais, value);
    }

    public virtual BlendMode BlendMode {
        get => BlendMode.GetInstance(this.dict.GetDictionaryObject(COSName.Bm));
        set => this.dict.SetItem(COSName.Bm, value.COSName);
    }

    public virtual PDSoftMask SoftMask {
        get {
            var smask = this.dict.GetDictionaryObject(COSName.Smask);
            return smask == null ? (PDSoftMask)null : PDSoftMask.Create(smask, this.cache);
        }
    }

    public virtual bool TextKnockoutFlag {
        get => this.dict.GetBoolean(COSName.Tk, true);
        set => this.dict.SetBoolean(COSName.Tk, value);
    }

    float? GetFloatItem(COSName key) {
        float? retval = null;
        var @base = this.dict.GetDictionaryObject(key);
        if (@base is COSNumber) {
            var value = (COSNumber)@base;
            retval = value.FloatValue;
        }
        return retval;
    }

    void SetFloatItem(COSName key, float? value) {
        if (value == null) {
            this.dict.RemoveItem(key);
        } else {
            this.dict.SetItem(key, new COSFloat(value.Value));
        }
    }

    public virtual COSBase Transfer {
        get {
            var @base = this.dict.GetDictionaryObject(COSName.Tr);
            if (@base is COSArray && ((COSArray)@base).Count != 4) {
                return null;
            }
            return @base;
        }
        set => this.dict.SetItem(COSName.Tr, value);
    }

    public virtual COSBase Transfer2 {
        get {
            var @base = this.dict.GetDictionaryObject(COSName.Tr2);
            if (@base is COSArray && ((COSArray)@base).Count != 4) {
                return null;
            }
            return @base;
        }
        set => this.dict.SetItem(COSName.Tr2, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
