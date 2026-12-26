// Mechanically translated from: org/apache/xmpbox/type/DateType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class DateType : AbstractSimpleProperty {
    DateTimeOffset? dateValue = null;

    public DateType(
        XMPMetadata metadata,
        string namespaceURI,
        string prefix,
        string propertyName,
        object value
    )
        : base(metadata, namespaceURI, prefix, propertyName, value) { }

    void SetValueFromCalendar(DateTimeOffset? value) {
        this.dateValue = value;
    }

    public new virtual DateTimeOffset? Value => this.dateValue;

    bool IsGoodType(object value) {
        if (value is DateTimeOffset?) {
            return true;
        } else {
            if (value is string) {
                try {
                    DateConverter.ToCalendar((string)value);
                    return true;
                } catch (IOException) {
                    return false;
                }
            }
        }
        return false;
    }

    public override void SetValue(object value) {
        if (!IsGoodType(value)) {
            if (value == null) {
                throw new ArgumentException("Value null is not allowed for the Date type");
            }
            throw new ArgumentException(
                $"Value given is not allowed for the Date type: {JavaCompat.StringValueOf(value.GetType())}, value: {JavaCompat.StringValueOf(value)}"
            );
        } else {
            if (value is string) {
                SetValueFromString((string)value);
            } else {
                SetValueFromCalendar((DateTimeOffset?)value);
            }
        }
    }

    public override string StringValue {
        get {
            if (this.dateValue == null) {
                return null;
            }
            return DateConverter.ToISO8601(this.dateValue);
        }
    }

    void SetValueFromString(string value) {
        try {
            SetValueFromCalendar(DateConverter.ToCalendar(value));
        } catch (IOException e) {
            throw new ArgumentException(null, e);
        }
    }

    protected override object __DripSharpCovariantBridgeGetValue() {
        return Value;
    }
}
