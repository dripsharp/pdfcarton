// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionSound.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionSound : PDAction {
    public const string SubTypeValue = "Sound";

    public PDActionSound() {
        SubType = SubTypeValue;
    }

    public PDActionSound(COSDictionary a) : base(a) { }

    public virtual COSStream Sound {
        get => base.action.GetCOSStream(COSName.Sound);
        set => base.action.SetItem(COSName.Sound, value);
    }

    public virtual float Volume {
        get {
            var volume = base.action.GetFloat(COSName.Volume, 1.0F);
            return volume < -1 || volume > 1 ? 1 : volume;
        }
        set {
            if (value < -1 || value > 1) {
                throw new ArgumentException("volume outside of the range \u22121.0 to 1.0");
            }
            base.action.SetFloat(COSName.Volume, value);
        }
    }

    public virtual bool Synchronous {
        get => base.action.GetBoolean(COSName.Synchronous, false);
        set => base.action.SetBoolean(COSName.Synchronous, value);
    }

    public virtual bool Repeat {
        get => base.action.GetBoolean(COSName.Repeat, false);
        set => base.action.SetBoolean(COSName.Repeat, value);
    }

    public virtual bool Mix {
        get => base.action.GetBoolean(COSName.Mix, false);
        set => base.action.SetBoolean(COSName.Mix, value);
    }
}
