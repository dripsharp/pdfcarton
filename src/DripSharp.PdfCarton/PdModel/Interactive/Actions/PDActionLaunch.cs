// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionLaunch.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionLaunch : PDAction {
    public const string SubTypeValue = "Launch";

    public PDActionLaunch() {
        SubType = SubTypeValue;
    }

    public PDActionLaunch(COSDictionary a) : base(a) { }

    public virtual PDFileSpecification File {
        get => PDFileSpecification.CreateFS(COSObject.GetDictionaryObject(COSName.F));
        set => COSObject.SetItem(COSName.F, value);
    }

    public virtual PDWindowsLaunchParams WinLaunchParams {
        get {
            var win = base.action.GetCOSDictionary(COSName.Win);
            return win != null ? new PDWindowsLaunchParams(win) : (PDWindowsLaunchParams)null;
        }
        set => base.action.SetItem(COSName.Win, value);
    }

    public virtual string F {
        get => base.action.GetString(COSName.F);
        set => base.action.SetString(COSName.F, value);
    }

    public virtual string D {
        get => base.action.GetString(COSName.D);
        set => base.action.SetString(COSName.D, value);
    }

    public virtual string O {
        get => base.action.GetString(COSName.O);
        set => base.action.SetString(COSName.O, value);
    }

    public virtual string P {
        get => base.action.GetString(COSName.P);
        set => base.action.SetString(COSName.P, value);
    }

    public virtual OpenMode OpenInNewWindow {
        get {
            var dictionaryObject = COSObject.GetDictionaryObject(COSName.NewWindow);
            if (dictionaryObject is COSBoolean) {
                var b = (COSBoolean)dictionaryObject;
                return b.Value ? OpenMode.NewWindow : OpenMode.SameWindow;
            }
            return OpenMode.UserPreference;
        }
        set {
            if (null == value) {
                COSObject.RemoveItem(COSName.NewWindow);
                return;
            }
            switch (JavaCompat.EnumOrdinal(value)) {
                case 0:
                    COSObject.RemoveItem(COSName.NewWindow);
                    break;
                case 1:
                    COSObject.SetBoolean(COSName.NewWindow, false);
                    break;
                case 2:
                    COSObject.SetBoolean(COSName.NewWindow, true);
                    break;
                default:
                    break;
            }
        }
    }
}
