// Mechanically translated from: org/apache/xmpbox/type/TextType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class TextType : AbstractSimpleProperty {
    string textValue = null;

    public TextType(
        XMPMetadata metadata,
        string namespaceURI,
        string prefix,
        string propertyName,
        object value
    )
        : base(metadata, namespaceURI, prefix, propertyName, value) { }

    public override void SetValue(object value) {
        if (value is not string) {
            throw new ArgumentException(
                $"Value given is not allowed for the Text type : '{JavaCompat.StringValueOf(value)}'"
            );
        } else {
            this.textValue = (string)value;
        }
    }

    public override string StringValue => this.textValue;

    public override object Value => this.textValue;

    protected override object __DripSharpCovariantBridgeGetValue() {
        return Value;
    }
}
