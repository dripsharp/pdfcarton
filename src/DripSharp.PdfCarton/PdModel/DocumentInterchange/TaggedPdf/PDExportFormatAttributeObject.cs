// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDExportFormatAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public class PDExportFormatAttributeObject : PDLayoutAttributeObject {
    public const string OwnerXml100 = "XML-1.00";

    public const string OwnerHtml320 = "HTML-3.2";

    public const string OwnerHtml401 = "HTML-4.01";

    public const string OwnerOeb100 = "OEB-1.00";

    public const string OwnerRtf105 = "RTF-1.05";

    public const string OwnerCss100 = "CSS-1.00";

    public const string OwnerCss200 = "CSS-2.00";

    public PDExportFormatAttributeObject(string owner) {
        Owner = owner;
    }

    public PDExportFormatAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual string ListNumbering {
        get => GetName(
            PDListAttributeObject.ListNumberingKey,
            PDListAttributeObject.ListNumberingNone
        );
        set => SetName(PDListAttributeObject.ListNumberingKey, value);
    }

    public virtual int RowSpan {
        get => GetInteger(PDTableAttributeObject.RowSpanKey, 1);
        set => SetInteger(PDTableAttributeObject.RowSpanKey, value);
    }

    public virtual int ColSpan {
        get => GetInteger(PDTableAttributeObject.ColSpanKey, 1);
        set => SetInteger(PDTableAttributeObject.ColSpanKey, value);
    }

    public virtual string[] Headers {
        get => GetArrayOfString(PDTableAttributeObject.HeadersKey);
        set => SetArrayOfString(PDTableAttributeObject.HeadersKey, value);
    }

    public virtual string Scope {
        get => GetName(PDTableAttributeObject.ScopeKey);
        set => SetName(PDTableAttributeObject.ScopeKey, value);
    }

    public virtual string Summary {
        get => GetString(PDTableAttributeObject.SummaryKey);
        set => SetString(PDTableAttributeObject.SummaryKey, value);
    }

    public override string ToString() {
        var sb = new StringBuilder().Append(base.ToString());
        if (IsSpecified(PDListAttributeObject.ListNumberingKey)) {
            sb.Append(", ListNumbering=").Append(ListNumbering);
        }
        if (IsSpecified(PDTableAttributeObject.RowSpanKey)) {
            sb.Append(", RowSpan=").Append(RowSpan);
        }
        if (IsSpecified(PDTableAttributeObject.ColSpanKey)) {
            sb.Append(", ColSpan=").Append(ColSpan);
        }
        if (IsSpecified(PDTableAttributeObject.HeadersKey)) {
            sb.Append(", Headers=").Append(PDAttributeObject.ArrayToString(Headers));
        }
        if (IsSpecified(PDTableAttributeObject.ScopeKey)) {
            sb.Append(", Scope=").Append(Scope);
        }
        if (IsSpecified(PDTableAttributeObject.SummaryKey)) {
            sb.Append(", Summary=").Append(Summary);
        }
        return sb.ToString();
    }
}
