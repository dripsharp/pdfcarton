// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionGoTo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionGoTo : PDAction {
    public const string SubTypeValue = "GoTo";

    public PDActionGoTo() {
        SubType = SubTypeValue;
    }

    public PDActionGoTo(COSDictionary a) : base(a) { }

    public virtual PDDestination Destination {
        get => PDDestination.Create(COSObject.GetDictionaryObject(COSName.D));
        set {
            if (value is PDPageDestination) {
                var pageDest = (PDPageDestination)value;
                var destArray = (COSArray)pageDest.COSObject;
                if (destArray.Count >= 1) {
                    var page = destArray.GetObject(0);
                    if (page is not COSDictionary) {
                        throw new ArgumentException(
                            "Destination of a GoTo action must be a page dictionary object"
                        );
                    }
                }
            }
            COSObject.SetItem(COSName.D, value);
        }
    }
}
