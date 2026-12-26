// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDVariableText.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public abstract class PDVariableText : PDTerminalField {
    public const int QuaddingLeft = 0;

    public const int QuaddingCentered = 1;

    public const int QuaddingRight = 2;

    internal PDVariableText(PDAcroForm acroForm) : base(acroForm) { }

    internal PDVariableText(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public virtual string DefaultAppearance {
        get {
            var @base = GetInheritableAttribute(COSName.Da);
            COSString defaultAppearance;
            if (@base is not COSString) {
                return null;
            }
            defaultAppearance = (COSString)@base;
            return defaultAppearance.String;
        }
        set {
            COSObject.SetString(COSName.Da, value);
            if (COSObject.ContainsKey(COSName.Kids)) {
                foreach (var widget in Widgets) {
                    var widgetDict = widget.COSObject;
                    if (widgetDict.ContainsKey(COSName.Da)) {
                        widgetDict.SetString(COSName.Da, value);
                    }
                }
            }
        }
    }

    internal virtual PDDefaultAppearanceString DefaultAppearanceString {
        get {
            var @base = GetInheritableAttribute(COSName.Da);
            COSString da = null;
            if (@base is COSString) {
                da = (COSString)@base;
            }
            var dr = AcroForm.DefaultResources;
            return new PDDefaultAppearanceString(da, dr);
        }
    }

    public virtual string DefaultStyleString {
        get => COSObject.GetString(COSName.Ds);
        set {
            if (value != null) {
                COSObject.SetItem(COSName.Ds, new COSString(value));
            } else {
                COSObject.RemoveItem(COSName.Ds);
            }
        }
    }

    public virtual int Q {
        get {
            int retval = 0;
            var number = (COSNumber)GetInheritableAttribute(COSName.Q);
            if (number != null) {
                retval = number.IntValue;
            }
            return retval;
        }
        set => COSObject.SetInt(COSName.Q, value);
    }

    public virtual string RichTextValue {
        get => GetStringOrStream(GetInheritableAttribute(COSName.Rv));
        set {
            if (value != null) {
                COSObject.SetItem(COSName.Rv, new COSString(value));
            } else {
                COSObject.RemoveItem(COSName.Rv);
            }
        }
    }

    protected internal string GetStringOrStream(COSBase @base) {
        if (@base is COSString) {
            return ((COSString)@base).String;
        } else {
            if (@base is COSStream) {
                return ((COSStream)@base).ToTextString();
            }
        }
        return "";
    }
}
