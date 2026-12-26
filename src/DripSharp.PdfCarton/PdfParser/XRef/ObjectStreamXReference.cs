// Mechanically translated from: org/apache/pdfbox/pdfparser/xref/ObjectStreamXReference.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdfParser.XRef;

public class ObjectStreamXReference : AbstractXReference {
    readonly int objectStreamIndex = default;

    readonly COSObjectKey key = null;

    readonly COSBase @object = null;

    readonly COSObjectKey parentKey = null;

    public ObjectStreamXReference(
        int objectStreamIndex,
        COSObjectKey key,
        COSBase @object,
        COSObjectKey parentKey
    )
        : base(XReferenceType.ObjectStreamEntry) {
        this.objectStreamIndex = objectStreamIndex;
        this.key = key;
        this.@object = @object;
        this.parentKey = parentKey;
    }

    public virtual int ObjectStreamIndex => this.objectStreamIndex;

    public override COSObjectKey ReferencedKey => this.key;

    public virtual COSBase Object => this.@object;

    public virtual COSObjectKey ParentKey => this.parentKey;

    public override long SecondColumnValue => ParentKey.Number;

    public override long ThirdColumnValue => ObjectStreamIndex;

    public override string ToString() {
        return $"ObjectStreamEntry{{ key={this.key}, type={Type.NumericValue}, objectStreamIndex={this.objectStreamIndex}, parent={this.parentKey} }}";
    }
}
