// Mechanically translated from: org/apache/xmpbox/type/BooleanType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class BooleanType : AbstractSimpleProperty {
    public const string True = "True";

    public const string False = "False";

    bool booleanValue = default;

    public BooleanType(
        XMPMetadata metadata,
        string namespaceURI,
        string prefix,
        string propertyName,
        object value
    )
        : base(metadata, namespaceURI, prefix, propertyName, value) { }

    public new virtual bool? Value => this.booleanValue;

    public override void SetValue(object value) {
        if (value is bool) {
            this.booleanValue = ((bool?)value).Value;
        } else {
            if (value is string) {
                var s = JavaCompat.StringTrim(JavaCompat.StringValueOf(value)).ToUpper();
                if ("TRUE" == s) {
                    this.booleanValue = true;
                } else {
                    if ("FALSE" == s) {
                        this.booleanValue = false;
                    } else {
                        throw new ArgumentException(
                            $"Not a valid boolean value : '{JavaCompat.StringValueOf(value)}'"
                        );
                    }
                }
            } else {
                throw new ArgumentException("Value given is not allowed for the Boolean type.");
            }
        }
    }

    public override string StringValue => this.booleanValue ? True : False;

    protected override object __DripSharpCovariantBridgeGetValue() {
        return Value;
    }
}
