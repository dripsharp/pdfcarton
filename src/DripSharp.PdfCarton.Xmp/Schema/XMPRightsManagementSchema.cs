// Mechanically translated from: org/apache/xmpbox/schema/XMPRightsManagementSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/xap/1.0/rights/", "xmpRights")]
public class XMPRightsManagementSchema : XMPSchema {
    [PropertyType(XmpType.URL, Cardinality.Simple)]
    public const string CertificateKey = "Certificate";

    [PropertyType(XmpType.Boolean, Cardinality.Simple)]
    public const string MarkedKey = "Marked";

    [PropertyType(XmpType.ProperName, Cardinality.Bag)]
    public const string OwnerKey = "Owner";

    [PropertyType(XmpType.LangAlt, Cardinality.Simple)]
    public const string UsagetermsKey = "UsageTerms";

    [PropertyType(XmpType.URL, Cardinality.Simple)]
    public const string WebstatementKey = "WebStatement";

    public XMPRightsManagementSchema(XMPMetadata metadata) : base(metadata) { }

    public XMPRightsManagementSchema(XMPMetadata metadata, string ownPrefix)
        : base(metadata, ownPrefix) { }

    public virtual void AddOwner(string value) {
        AddQualifiedBagValue(OwnerKey, value);
    }

    public virtual void RemoveOwner(string value) {
        RemoveUnqualifiedBagValue(OwnerKey, value);
    }

    public virtual ArrayProperty OwnersProperty =>
        GetPropertyAs<ArrayProperty>(OwnerKey, typeof(ArrayProperty));

    public virtual IList<string> Owners => GetUnqualifiedBagValueList(OwnerKey);

    public virtual BooleanType MarkedProperty {
        get => GetPropertyAs<BooleanType>(MarkedKey, typeof(BooleanType));
        set => AddProperty(value);
    }

    public virtual bool? Marked {
        get {
            var bt = MarkedProperty;
            return bt == null ? (bool?)null : bt.Value;
        }
        set {
            var tt = (BooleanType)InstanciateSimple(
                MarkedKey,
                value != null && value.Value ? (object)BooleanType.True : (object)BooleanType.False
            );
            MarkedProperty = tt;
        }
    }

    public virtual void AddUsageTerms(string lang, string value) {
        SetUnqualifiedLanguagePropertyValue(UsagetermsKey, lang, value);
    }

    public virtual ArrayProperty UsageTermsProperty =>
        GetPropertyAs<ArrayProperty>(UsagetermsKey, typeof(ArrayProperty));

    public virtual IList<string> UsageTermsLanguages =>
        GetUnqualifiedLanguagePropertyLanguagesValue(UsagetermsKey);

    public virtual string GetUsageTerms(string lang) {
        return GetUnqualifiedLanguagePropertyValue(UsagetermsKey, lang);
    }

    public virtual string UsageTerms {
        get => GetUsageTerms((string)null);
        set => AddUsageTerms((string)null, value);
    }

    public virtual TextType WebStatementProperty =>
        GetPropertyAs<TextType>(WebstatementKey, typeof(TextType));

    public virtual string WebStatement {
        get {
            var tt = WebStatementProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (URLType)InstanciateSimple(WebstatementKey, value);
            SetWebStatementProperty(tt);
        }
    }

    public virtual void SetWebStatementProperty(URLType url) {
        AddProperty(url);
    }

    public virtual TextType CertificateProperty =>
        GetPropertyAs<TextType>(CertificateKey, typeof(TextType));

    public virtual string Certificate {
        get {
            var tt = CertificateProperty;
            return tt == null ? (string)null : tt.StringValue;
        }
        set {
            var tt = (URLType)InstanciateSimple(CertificateKey, value);
            SetCertificateProperty(tt);
        }
    }

    public virtual void SetCertificateProperty(URLType url) {
        AddProperty(url);
    }
}
