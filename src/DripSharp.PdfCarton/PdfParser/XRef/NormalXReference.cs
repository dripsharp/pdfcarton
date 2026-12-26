// Mechanically translated from: org/apache/pdfbox/pdfparser/xref/NormalXReference.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdfParser.XRef;

public class NormalXReference : AbstractXReference {
    readonly long byteOffset = default;

    readonly COSObjectKey key = null;

    readonly COSBase @object = null;

    readonly bool objectStream = default;

    public NormalXReference(long byteOffset, COSObjectKey key, COSBase @object)
        : base(XReferenceType.Normal) {
        this.byteOffset = byteOffset;
        this.key = key;
        this.@object = @object;
        COSBase @base = @object is COSObject ? ((COSObject)@object).GetObject() : @object;
        if (@base is COSStream) {
            this.objectStream = COSName.ObjStm.Equals(((COSStream)@base).GetCOSName(COSName.Type));
        } else {
            this.objectStream = false;
        }
    }

    public virtual long ByteOffset => this.byteOffset;

    public override COSObjectKey ReferencedKey => this.key;

    public virtual COSBase Object => this.@object;

    public virtual bool IsObjectStream => this.objectStream;

    public override long SecondColumnValue => ByteOffset;

    public override long ThirdColumnValue => ReferencedKey.Generation;

    public override string ToString() {
        return $"{(IsObjectStream
      ? "ObjectStreamParent{" : "NormalReference{")} key={this.key}, type={Type.NumericValue}, byteOffset={this.byteOffset} }}";
    }
}
