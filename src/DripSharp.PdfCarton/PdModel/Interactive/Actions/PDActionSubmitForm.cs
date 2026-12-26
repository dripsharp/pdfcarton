// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionSubmitForm.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionSubmitForm : PDAction {
    public const string SubTypeValue = "SubmitForm";

    public PDActionSubmitForm() {
        SubType = SubTypeValue;
    }

    public PDActionSubmitForm(COSDictionary a) : base(a) { }

    public virtual PDFileSpecification File {
        get => PDFileSpecification.CreateFS(base.action.GetDictionaryObject(COSName.F));
        set => base.action.SetItem(COSName.F, value);
    }

    public virtual COSArray Fields {
        get => base.action.GetCOSArray(COSName.Fields);
        set => this.action.SetItem(COSName.Fields, value);
    }

    public virtual int Flags {
        get => this.action.GetInt(COSName.Flags, 0);
        set => this.action.SetInt(COSName.Flags, value);
    }
}
