// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDTableAttributeObject.java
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

public class PDTableAttributeObject : PDStandardAttributeObject {
    public const string OwnerTable = "Table";

    protected internal const string RowSpanKey = "RowSpan";

    protected internal const string ColSpanKey = "ColSpan";

    protected internal const string HeadersKey = "Headers";

    protected internal const string ScopeKey = "Scope";

    protected internal const string SummaryKey = "Summary";

    public const string ScopeBoth = "Both";

    public const string ScopeColumn = "Column";

    public const string ScopeRow = "Row";

    public PDTableAttributeObject() {
        Owner = OwnerTable;
    }

    public PDTableAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual int RowSpan {
        get => GetInteger(RowSpanKey, 1);
        set => SetInteger(RowSpanKey, value);
    }

    public virtual int ColSpan {
        get => GetInteger(ColSpanKey, 1);
        set => SetInteger(ColSpanKey, value);
    }

    public virtual string[] Headers {
        get => GetArrayOfString(HeadersKey);
        set => SetArrayOfString(HeadersKey, value);
    }

    public virtual string Scope {
        get => GetName(ScopeKey);
        set => SetName(ScopeKey, value);
    }

    public virtual string Summary {
        get => GetString(SummaryKey);
        set => SetString(SummaryKey, value);
    }

    public override string ToString() {
        var sb = new StringBuilder().Append(base.ToString());
        if (IsSpecified(RowSpanKey)) {
            sb.Append(", RowSpan=").Append(RowSpan);
        }
        if (IsSpecified(ColSpanKey)) {
            sb.Append(", ColSpan=").Append(ColSpan);
        }
        if (IsSpecified(HeadersKey)) {
            sb.Append(", Headers=").Append(PDAttributeObject.ArrayToString(Headers));
        }
        if (IsSpecified(ScopeKey)) {
            sb.Append(", Scope=").Append(Scope);
        }
        if (IsSpecified(SummaryKey)) {
            sb.Append(", Summary=").Append(Summary);
        }
        return sb.ToString();
    }
}
