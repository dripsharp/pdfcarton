// Mechanically translated from: org/apache/pdfbox/pdfparser/xref/AbstractXReference.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdfParser.XRef;

public abstract class AbstractXReference : IXReferenceEntry {
    readonly XReferenceType type = null;

    protected internal AbstractXReference(XReferenceType type) {
        this.type = type;
    }

    public virtual XReferenceType Type => this.type;

    public virtual long FirstColumnValue => Type.NumericValue;

    public virtual int CompareTo(IXReferenceEntry xReferenceEntry) {
        if (ReferencedKey == null) {
            return -1;
        } else {
            if (xReferenceEntry == null || xReferenceEntry.ReferencedKey == null) {
                return 1;
            }
        }
        return ReferencedKey.CompareTo(xReferenceEntry.ReferencedKey);
    }

    public abstract COSObjectKey ReferencedKey { get; }

    public abstract long SecondColumnValue { get; }

    public abstract long ThirdColumnValue { get; }
}
