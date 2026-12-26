// Mechanically translated from: org/apache/pdfbox/pdfparser/xref/FreeXReference.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdfParser.XRef;

public class FreeXReference : AbstractXReference {
    public static readonly FreeXReference NullEntry;

    readonly COSObjectKey key = null;

    readonly long nextFreeObject = default;

    public FreeXReference(COSObjectKey key, long nextFreeObject) : base(XReferenceType.Free) {
        this.key = key;
        this.nextFreeObject = nextFreeObject;
    }

    public override COSObjectKey ReferencedKey => this.key;

    public override long SecondColumnValue => this.nextFreeObject;

    public override long ThirdColumnValue => ReferencedKey.Generation;

    public override string ToString() {
        return $"FreeReference{{key={this.key}, nextFreeObject={this.nextFreeObject}, type={Type.NumericValue} }}";
    }

    static FreeXReference() {
        NullEntry = new FreeXReference(new COSObjectKey(0, 65535), 0);
    }
}
