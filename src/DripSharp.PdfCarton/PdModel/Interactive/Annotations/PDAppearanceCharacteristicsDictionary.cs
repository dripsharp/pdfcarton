// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAppearanceCharacteristicsDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Form;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAppearanceCharacteristicsDictionary : COSObjectable {
    readonly COSDictionary dictionary = null;

    public PDAppearanceCharacteristicsDictionary(COSDictionary dict) {
        this.dictionary = dict;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual int Rotation {
        get => COSObject.GetInt(COSName.R, 0);
        set => COSObject.SetInt(COSName.R, value);
    }

    public virtual PDColor BorderColour {
        get => GetColor(COSName.Bc);
        set => COSObject.SetItem(COSName.Bc, value.ToCOSArray());
    }

    public virtual PDColor Background {
        get => GetColor(COSName.Bg);
        set => COSObject.SetItem(COSName.Bg, value.ToCOSArray());
    }

    public virtual string NormalCaption {
        get => COSObject.GetString(COSName.Ca);
        set => COSObject.SetString(COSName.Ca, value);
    }

    public virtual string RolloverCaption {
        get => COSObject.GetString(COSName.Rc);
        set => COSObject.SetString(COSName.Rc, value);
    }

    public virtual string AlternateCaption {
        get => COSObject.GetString(COSName.Ac);
        set => COSObject.SetString(COSName.Ac, value);
    }

    public virtual PDFormXObject NormalIcon {
        get {
            var stream = COSObject.GetCOSStream(COSName.I);
            return stream != null ? new PDFormXObject(stream) : (PDFormXObject)null;
        }
    }

    public virtual PDFormXObject RolloverIcon {
        get {
            var stream = COSObject.GetCOSStream(COSName.Ri);
            return stream != null ? new PDFormXObject(stream) : (PDFormXObject)null;
        }
    }

    public virtual PDFormXObject AlternateIcon {
        get {
            var stream = COSObject.GetCOSStream(COSName.Ix);
            return stream != null ? new PDFormXObject(stream) : (PDFormXObject)null;
        }
    }

    PDColor GetColor(COSName itemName) {
        var cs = COSObject.GetCOSArray(itemName);
        if (cs != null) {
            PDColorSpace colorSpace;
            switch (cs.Count) {
                case var __case_222_18_0 when __case_222_18_0 == 1:
                    colorSpace = PDDeviceGray.Instance;
                    break;
                case var __case_225_18_0 when __case_225_18_0 == 3:
                    colorSpace = PDDeviceRGB.Instance;
                    break;
                case var __case_228_18_0 when __case_228_18_0 == 4:
                    colorSpace = PDDeviceCMYK.Instance;
                    break;
                default:
                    return null;
            }
            return new PDColor(cs, colorSpace);
        }
        return null;
    }

    COSBase COSObjectable.COSObject => COSObject;
}
