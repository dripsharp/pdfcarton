// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDListAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public class PDListAttributeObject : PDStandardAttributeObject {
    public const string OwnerList = "List";

    protected internal const string ListNumberingKey = "ListNumbering";

    public const string ListNumberingCircle = "Circle";

    public const string ListNumberingDecimal = "Decimal";

    public const string ListNumberingDisc = "Disc";

    public const string ListNumberingLowerAlpha = "LowerAlpha";

    public const string ListNumberingLowerRoman = "LowerRoman";

    public const string ListNumberingNone = "None";

    public const string ListNumberingSquare = "Square";

    public const string ListNumberingUpperAlpha = "UpperAlpha";

    public const string ListNumberingUpperRoman = "UpperRoman";

    public PDListAttributeObject() {
        Owner = OwnerList;
    }

    public PDListAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual string ListNumbering {
        get => GetName(ListNumberingKey, ListNumberingNone);
        set => SetName(ListNumberingKey, value);
    }

    public override string ToString() {
        var sb = new StringBuilder().Append(base.ToString());
        if (IsSpecified(ListNumberingKey)) {
            sb.Append(", ListNumbering=").Append(ListNumbering);
        }
        return sb.ToString();
    }
}
