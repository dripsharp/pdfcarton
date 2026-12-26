// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public abstract class PDAction : IPDDestinationOrAction {
    public const string TypeValue = "Action";

    protected internal readonly COSDictionary action = null;

    public PDAction() {
        this.action = new COSDictionary();
        Type = TypeValue;
    }

    public PDAction(COSDictionary a) {
        this.action = a;
    }

    public virtual COSDictionary COSObject => this.action;

    public string Type {
        get => this.action.GetNameAsString(COSName.Type);
        protected internal set => this.action.SetName(COSName.Type, value);
    }

    public string SubType {
        get => this.action.GetNameAsString(COSName.S);
        protected internal set => this.action.SetName(COSName.S, value);
    }

    public virtual IList<PDAction> Next {
        get {
            IList<PDAction> retval = null;
            var next = this.action.GetDictionaryObject(COSName.Next);
            if (next is COSDictionary) {
                var pdAction = PDActionFactory.CreateAction((COSDictionary)next);
                retval = new COSArrayList<PDAction>(pdAction, next, this.action, COSName.Next);
            } else {
                if (next is COSArray) {
                    var array = (COSArray)next;
                    IList<PDAction> actions = new List<PDAction>(array.Count);
                    for (int i = 0; i < array.Count; i++) {
                        actions.Add(
                            PDActionFactory.CreateAction((COSDictionary)array.GetObject(i))
                        );
                    }
                    retval = new COSArrayList<PDAction>(actions, array);
                }
            }
            return retval;
        }
        set => this.action.SetItem(COSName.Next, new COSArray(value));
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
