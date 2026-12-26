// Mechanically translated from: org/apache/pdfbox/pdfparser/xref/XReferenceType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdfParser.XRef;

public sealed class XReferenceType {
    [JavaEnumName("FREE")]
    [JavaEnumOrdinal(0)]
    public static readonly XReferenceType Free = new XReferenceType(0);

    [JavaEnumName("NORMAL")]
    [JavaEnumOrdinal(1)]
    public static readonly XReferenceType Normal = new XReferenceType(1);

    [JavaEnumName("OBJECT_STREAM_ENTRY")]
    [JavaEnumOrdinal(2)]
    public static readonly XReferenceType ObjectStreamEntry = new XReferenceType(2);

    readonly int numericValue = default;

    XReferenceType(int numericValue) {
        this.numericValue = numericValue;
    }

    public int NumericValue => this.numericValue;

    public static XReferenceType[] Values() => JavaCompat.EnumValues<XReferenceType>();

    public static XReferenceType ValueOf(string name) => JavaCompat.EnumValueOf<XReferenceType>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
