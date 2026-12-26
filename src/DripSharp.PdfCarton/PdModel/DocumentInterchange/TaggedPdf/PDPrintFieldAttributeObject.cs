// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDPrintFieldAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public class PDPrintFieldAttributeObject : PDStandardAttributeObject {
    public const string OwnerPrintField = "PrintField";

    const string ROLE = "Role";

    const string CHECKED = "checked";

    const string DESC = "Desc";

    public const string RoleRb = "rb";

    public const string RoleCb = "cb";

    public const string RolePb = "pb";

    public const string RoleTv = "tv";

    public const string CheckedStateOn = "on";

    public const string CheckedStateOff = "off";

    public const string CheckedStateNeutral = "neutral";

    public PDPrintFieldAttributeObject() {
        Owner = OwnerPrintField;
    }

    public PDPrintFieldAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual string Role {
        get => GetName(ROLE);
        set => SetName(ROLE, value);
    }

    public virtual string CheckedState {
        get => GetName(CHECKED, CheckedStateOff);
        set => SetName(CHECKED, value);
    }

    public virtual string AlternateName {
        get => GetString(DESC);
        set => SetString(DESC, value);
    }

    public override string ToString() {
        var sb = new StringBuilder().Append(base.ToString());
        if (IsSpecified(ROLE)) {
            sb.Append(", Role=").Append(Role);
        }
        if (IsSpecified(CHECKED)) {
            sb.Append(", Checked=").Append(CheckedState);
        }
        if (IsSpecified(DESC)) {
            sb.Append(", Desc=").Append(AlternateName);
        }
        return sb.ToString();
    }
}
