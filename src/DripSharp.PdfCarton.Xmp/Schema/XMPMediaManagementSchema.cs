// Mechanically translated from: org/apache/xmpbox/schema/XMPMediaManagementSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/xap/1.0/mm/", "xmpMM")]
public class XMPMediaManagementSchema : XMPSchema {
    [PropertyType(XmpType.URL, Cardinality.Simple)]
    public const string LastUrlKey = "LastURL";

    [PropertyType(XmpType.ResourceRef, Cardinality.Simple)]
    public const string RenditionOfKey = "RenditionOf";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string SaveIdKey = "SaveID";

    public XMPMediaManagementSchema(XMPMetadata metadata) : base(metadata) { }

    public XMPMediaManagementSchema(XMPMetadata metadata, string ownPrefix)
        : base(metadata, ownPrefix) { }

    [PropertyType(XmpType.ResourceRef, Cardinality.Simple)]
    public const string DerivedFromKey = "DerivedFrom";

    public virtual ResourceRefType ResourceRefProperty => DerivedFromProperty;

    public virtual ResourceRefType DerivedFromProperty {
        get => GetPropertyAs<ResourceRefType>(DerivedFromKey, typeof(ResourceRefType));
        set => AddProperty(value);
    }

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string DocumentidKey = "DocumentID";

    public virtual void SetDocumentIDProperty(URIType tt) {
        AddProperty(tt);
    }

    public virtual TextType DocumentIDProperty =>
        GetPropertyAs<TextType>(DocumentidKey, typeof(TextType));

    public virtual string DocumentID {
        get {
            var tt = DocumentIDProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (URIType)InstanciateSimple(DocumentidKey, value);
            SetDocumentIDProperty(tt);
        }
    }

    public virtual URLType LastURLProperty {
        get => GetPropertyAs<URLType>(LastUrlKey, typeof(URLType));
        set => AddProperty(value);
    }

    public virtual string LastURL {
        get {
            var tt = LastURLProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (URLType)InstanciateSimple(LastUrlKey, value);
            LastURLProperty = tt;
        }
    }

    public virtual void SetSaveId(int? url) {
        var tt = (IntegerType)InstanciateSimple(SaveIdKey, url);
        SaveIDProperty = tt;
    }

    public virtual IntegerType SaveIDProperty {
        get => GetPropertyAs<IntegerType>(SaveIdKey, typeof(IntegerType));
        set => AddProperty(value);
    }

    public virtual int? SaveID {
        get {
            var tt = SaveIDProperty;
            return tt != null ? tt.Value : (int?)null;
        }
    }

    [PropertyType(XmpType.AgentName, Cardinality.Simple)]
    public const string ManagerKey = "Manager";

    public virtual void SetManagerProperty(AgentNameType tt) {
        AddProperty(tt);
    }

    public virtual TextType ManagerProperty =>
        GetPropertyAs<TextType>(ManagerKey, typeof(TextType));

    public virtual string Manager {
        get {
            var tt = ManagerProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (AgentNameType)InstanciateSimple(ManagerKey, value);
            SetManagerProperty(tt);
        }
    }

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string ManagetoKey = "ManageTo";

    public virtual void SetManageToProperty(URIType tt) {
        AddProperty(tt);
    }

    public virtual TextType ManageToProperty =>
        GetPropertyAs<TextType>(ManagetoKey, typeof(TextType));

    public virtual string ManageTo {
        get {
            var tt = ManageToProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (URIType)InstanciateSimple(ManagetoKey, value);
            SetManageToProperty(tt);
        }
    }

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string ManageuiKey = "ManageUI";

    public virtual void SetManageUIProperty(URIType tt) {
        AddProperty(tt);
    }

    public virtual TextType ManageUIProperty =>
        GetPropertyAs<TextType>(ManageuiKey, typeof(TextType));

    public virtual string ManageUI {
        get {
            var tt = ManageUIProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (URIType)InstanciateSimple(ManageuiKey, value);
            SetManageUIProperty(tt);
        }
    }

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ManagervariantKey = "ManagerVariant";

    public virtual TextType ManagerVariantProperty {
        get => GetPropertyAs<TextType>(ManagervariantKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string ManagerVariant {
        get {
            var tt = ManagerVariantProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (TextType)InstanciateSimple(ManagervariantKey, value);
            ManagerVariantProperty = tt;
        }
    }

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string InstanceidKey = "InstanceID";

    public virtual void SetInstanceIDProperty(URIType tt) {
        AddProperty(tt);
    }

    public virtual TextType InstanceIDProperty =>
        GetPropertyAs<TextType>(InstanceidKey, typeof(TextType));

    public virtual string InstanceID {
        get {
            var tt = InstanceIDProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (URIType)InstanciateSimple(InstanceidKey, value);
            SetInstanceIDProperty(tt);
        }
    }

    [PropertyType(XmpType.ResourceRef, Cardinality.Simple)]
    public const string ManagedFromKey = "ManagedFrom";

    public virtual ResourceRefType ManagedFromProperty {
        get => GetPropertyAs<ResourceRefType>(ManagedFromKey, typeof(ResourceRefType));
        set => AddProperty(value);
    }

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string OriginaldocumentidKey = "OriginalDocumentID";

    public virtual TextType OriginalDocumentIDProperty {
        get => GetPropertyAs<TextType>(OriginaldocumentidKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string OriginalDocumentID {
        get {
            var tt = OriginalDocumentIDProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (TextType)InstanciateSimple(OriginaldocumentidKey, value);
            OriginalDocumentIDProperty = tt;
        }
    }

    [PropertyType(XmpType.RenditionClass, Cardinality.Simple)]
    public const string RenditionclassKey = "RenditionClass";

    public virtual void SetRenditionClassProperty(RenditionClassType tt) {
        AddProperty(tt);
    }

    public virtual TextType RenditionClassProperty =>
        GetPropertyAs<TextType>(RenditionclassKey, typeof(TextType));

    public virtual string RenditionClass {
        get {
            var tt = RenditionClassProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (RenditionClassType)InstanciateSimple(RenditionclassKey, value);
            SetRenditionClassProperty(tt);
        }
    }

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string RenditionparamsKey = "RenditionParams";

    public virtual TextType RenditionParamsProperty {
        get => GetPropertyAs<TextType>(RenditionparamsKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string RenditionParams {
        get {
            var tt = RenditionParamsProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (TextType)InstanciateSimple(RenditionparamsKey, value);
            RenditionParamsProperty = tt;
        }
    }

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string VersionidKey = "VersionID";

    public virtual TextType VersionIDProperty {
        get => GetPropertyAs<TextType>(VersionidKey, typeof(TextType));
        set => AddProperty(value);
    }

    public virtual string VersionID {
        get {
            var tt = VersionIDProperty;
            return tt != null ? tt.StringValue : (string)null;
        }
        set {
            var tt = (TextType)InstanciateSimple(VersionidKey, value);
            VersionIDProperty = tt;
        }
    }

    [PropertyType(XmpType.Version, Cardinality.Seq)]
    public const string VersionsKey = "Versions";

    public virtual void AddVersions(string value) {
        AddQualifiedBagValue(VersionsKey, value);
    }

    public virtual ArrayProperty VersionsProperty =>
        GetPropertyAs<ArrayProperty>(VersionsKey, typeof(ArrayProperty));

    public virtual IList<string> Versions => GetUnqualifiedBagValueList(VersionsKey);

    [PropertyType(XmpType.ResourceEvent, Cardinality.Seq)]
    public const string HistoryKey = "History";

    public virtual void AddHistory(string history) {
        AddUnqualifiedSequenceValue(HistoryKey, history);
    }

    public virtual ArrayProperty HistoryProperty =>
        GetPropertyAs<ArrayProperty>(HistoryKey, typeof(ArrayProperty));

    public virtual IList<string> History => GetUnqualifiedSequenceValueList(HistoryKey);

    [PropertyType(XmpType.Text, Cardinality.Bag)]
    public const string IngredientsKey = "Ingredients";

    public virtual void AddIngredients(string ingredients) {
        AddQualifiedBagValue(IngredientsKey, ingredients);
    }

    public virtual ArrayProperty IngredientsProperty =>
        GetPropertyAs<ArrayProperty>(IngredientsKey, typeof(ArrayProperty));

    public virtual IList<string> Ingredients => GetUnqualifiedBagValueList(IngredientsKey);
}
