// Mechanically translated from: org/apache/xmpbox/schema/PDFAIdentificationSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://www.aiim.org/pdfa/ns/id/", "pdfaid")]
public class PDFAIdentificationSchema : XMPSchema {
    static readonly ISet<string> VALID_VALUES =
        new HashSet<string>(JavaCompat.AsList("A", "B", "U", "e", "f"));

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string PartKey = "part";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string AmdKey = "amd";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ConformanceKey = "conformance";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string RevKey = "rev";

    public PDFAIdentificationSchema(XMPMetadata metadata) : base(metadata) { }

    public PDFAIdentificationSchema(XMPMetadata metadata, string prefix)
        : base(metadata, prefix) { }

    public virtual void SetPartValueWithString(string value) {
        var part = (IntegerType)InstanciateSimple(PartKey, value);
        AddProperty(part);
    }

    public virtual void SetPartValueWithInt(int value) {
        var part = (IntegerType)InstanciateSimple(PartKey, value);
        AddProperty(part);
    }

    public virtual int? Part {
        get {
            var tmp = PartProperty;
            if (tmp == null) {
                return null;
            }
            return tmp.Value;
        }
        set => SetPartValueWithInt(value.Value);
    }

    public virtual IntegerType PartProperty {
        get {
            var tmp = GetProperty(PartKey);
            if (tmp is IntegerType) {
                return (IntegerType)tmp;
            }
            return null;
        }
        set => AddProperty(value);
    }

    public virtual string Amendment {
        get {
            var tmp = GetProperty(AmdKey);
            if (tmp is TextType) {
                return ((TextType)tmp).StringValue;
            }
            return null;
        }
    }

    public virtual TextType AmdProperty {
        get {
            var tmp = GetProperty(AmdKey);
            if (tmp is TextType) {
                return (TextType)tmp;
            }
            return null;
        }
        set => AddProperty(value);
    }

    public virtual string Amd {
        get {
            var tmp = AmdProperty;
            if (tmp == null) {
                foreach (var attribute in AllAttributes) {
                    if (attribute.Name == AmdKey) {
                        return attribute.Value;
                    }
                }
                return null;
            } else {
                return tmp.StringValue;
            }
        }
        set {
            var amd = CreateTextType(AmdKey, value);
            AddProperty(amd);
        }
    }

    public virtual TextType ConformanceProperty {
        get {
            var tmp = GetProperty(ConformanceKey);
            if (tmp is TextType) {
                return (TextType)tmp;
            }
            return null;
        }
        set {
            var item = value.StringValue;
            if (VALID_VALUES.Contains(item)) {
                AddProperty(value);
            } else {
                throw new BadFieldValueException(
                    $"The value '{item}' isn't a valid PDF/A conformance level (must be A, B, U, e or f)"
                );
            }
        }
    }

    public virtual string Conformance {
        get {
            var tt = ConformanceProperty;
            if (tt == null) {
                foreach (var attribute in AllAttributes) {
                    if (attribute.Name == ConformanceKey) {
                        return attribute.Value;
                    }
                }
                return null;
            } else {
                return tt.StringValue;
            }
        }
        set {
            var conf = CreateTextType(ConformanceKey, value);
            ConformanceProperty = conf;
        }
    }

    public virtual void SetRevValueWithString(string value) {
        var rev = (IntegerType)InstanciateSimple(RevKey, value);
        AddProperty(rev);
    }

    public virtual void SetRevValueWithInt(int value) {
        var rev = (IntegerType)InstanciateSimple(RevKey, value);
        AddProperty(rev);
    }

    public virtual IntegerType RevProperty {
        get {
            var tmp = GetProperty(RevKey);
            if (tmp is IntegerType) {
                return (IntegerType)tmp;
            }
            return null;
        }
        set => AddProperty(value);
    }

    public virtual int? Rev {
        get {
            var tmp = RevProperty;
            if (tmp == null) {
                return null;
            }
            return tmp.Value;
        }
        set => SetRevValueWithInt(value.Value);
    }
}
