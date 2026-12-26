// Mechanically translated from: org/apache/xmpbox/type/IntegerType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class IntegerType : AbstractSimpleProperty {
    int integerValue = default;

    public IntegerType(
        XMPMetadata metadata,
        string namespaceURI,
        string prefix,
        string propertyName,
        object value
    )
        : base(metadata, namespaceURI, prefix, propertyName, value) { }

    public new virtual int? Value => this.integerValue;

    public override void SetValue(object value) {
        if (value is int) {
            this.integerValue = ((int?)value).Value;
        } else {
            if (value is string) {
                this.integerValue = JavaCompat.ParseInt((string)value, 10);
            } else {
                throw new ArgumentException(
                    $"Value given is not allowed for the Integer type: {JavaCompat.StringValueOf(value)}"
                );
            }
        }
    }

    public override string StringValue => JavaCompat.StringValueOf(this.integerValue);

    protected override object __DripSharpCovariantBridgeGetValue() {
        return Value;
    }
}
