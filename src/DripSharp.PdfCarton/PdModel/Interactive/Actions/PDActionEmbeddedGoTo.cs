// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionEmbeddedGoTo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionEmbeddedGoTo : PDAction {
    public const string SubTypeValue = "GoToE";

    public PDActionEmbeddedGoTo() {
        SubType = SubTypeValue;
    }

    public PDActionEmbeddedGoTo(COSDictionary a) : base(a) { }

    public virtual PDDestination Destination {
        get => PDDestination.Create(COSObject.GetDictionaryObject(COSName.D));
        set {
            if (value is PDPageDestination) {
                var pageDest = (PDPageDestination)value;
                var destArray = (COSArray)pageDest.COSObject;
                if (destArray.Count >= 1) {
                    var page = destArray.GetObject(0);
                    if (page is not COSInteger) {
                        throw new ArgumentException("Destination of a GoToE action must be an integer");
                    }
                }
            }
            COSObject.SetItem(COSName.D, value);
        }
    }

    public virtual PDFileSpecification File {
        get => PDFileSpecification.CreateFS(COSObject.GetDictionaryObject(COSName.F));
        set => COSObject.SetItem(COSName.F, value);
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

    public virtual PDTargetDirectory TargetDirectory {
        get {
            var targetDict = COSObject.GetCOSDictionary(COSName.T);
            return targetDict != null ? new PDTargetDirectory(targetDict) : (PDTargetDirectory)null;
        }
        set => COSObject.SetItem(COSName.T, value);
    }
}
