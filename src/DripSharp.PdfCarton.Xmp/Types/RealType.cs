// Mechanically translated from: org/apache/xmpbox/type/RealType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class RealType : AbstractSimpleProperty {
    float realValue = default;

    public RealType(
        XMPMetadata metadata,
        string namespaceURI,
        string prefix,
        string propertyName,
        object value
    )
        : base(metadata, namespaceURI, prefix, propertyName, value) { }

    public new virtual float? Value => this.realValue;

    public override void SetValue(object value) {
        if (value is float) {
            this.realValue = ((float?)value).Value;
        } else {
            if (value is string) {
                this.realValue = JavaCompat.ParseFloat((string)value);
            } else {
                throw new ArgumentException(
                    $"Value given is not allowed for the Real type: {JavaCompat.StringValueOf(value)}"
                );
            }
        }
    }

    public override string StringValue => JavaCompat.StringValueOf(this.realValue);

    protected override object __DripSharpCovariantBridgeGetValue() {
        return Value;
    }
}
