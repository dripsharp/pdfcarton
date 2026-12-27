// Mechanically translated from: org/apache/xmpbox/type/ResourceRefType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/sType/ResourceRef#", "stRef")]
public class ResourceRefType : AbstractStructuredType {
    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string DocumentIdKey = "documentID";

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string FilePathKey = "filePath";

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string InstanceIdKey = "instanceID";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string LastModifyDateKey = "lastModifyDate";

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string ManageToKey = "manageTo";

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string ManageUiKey = "manageUI";

    [PropertyType(XmpType.AgentName, Cardinality.Simple)]
    public const string ManagerKey = "manager";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ManagerVariantKey = "managerVariant";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string PartMappingKey = "partMapping";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string RenditionParamsKey = "renditionParams";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string VersionIdKey = "versionID";

    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string MaskMarkersKey = "maskMarkers";

    [PropertyType(XmpType.RenditionClass, Cardinality.Simple)]
    public const string RenditionClassKey = "renditionClass";

    [PropertyType(XmpType.Part, Cardinality.Simple)]
    public const string FromPartKey = "fromPart";

    [PropertyType(XmpType.Part, Cardinality.Simple)]
    public const string ToPartKey = "toPart";

    public const string AlternatePathsKey = "alternatePaths";

    public ResourceRefType(XMPMetadata metadata) : base(metadata) {
        AddNamespace(Namespace, PreferedPrefix);
    }

    public virtual string DocumentID {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(DocumentIdKey, typeof(URIType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(DocumentIdKey, value);
    }

    public virtual string FilePath {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(FilePathKey, typeof(URIType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(FilePathKey, value);
    }

    public virtual string InstanceID {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(InstanceIdKey, typeof(URIType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(InstanceIdKey, value);
    }

    public virtual DateTimeOffset? LastModifyDate {
        get {
            var absProp = (DateType)GetFirstEquivalentProperty(LastModifyDateKey, typeof(DateType));
            if (absProp != null) {
                return absProp.Value;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(LastModifyDateKey, value);
    }

    public virtual string ManageUI {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(ManageUiKey, typeof(URIType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(ManageUiKey, value);
    }

    public virtual string ManageTo {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(ManageToKey, typeof(URIType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(ManageToKey, value);
    }

    public virtual string Manager {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(ManagerKey, typeof(AgentNameType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(ManagerKey, value);
    }

    public virtual string ManagerVariant {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(ManagerVariantKey, typeof(TextType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(ManagerVariantKey, value);
    }

    public virtual string PartMapping {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(PartMappingKey, typeof(TextType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(PartMappingKey, value);
    }

    public virtual string RenditionParams {
        get {
            var absProp =
                (TextType)GetFirstEquivalentProperty(RenditionParamsKey, typeof(TextType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(RenditionParamsKey, value);
    }

    public virtual string VersionID {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(VersionIdKey, typeof(TextType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(VersionIdKey, value);
    }

    public virtual string MaskMarkers {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(MaskMarkersKey, typeof(ChoiceType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(MaskMarkersKey, value);
    }

    public virtual string RenditionClass {
        get {
            var absProp =
                (TextType)GetFirstEquivalentProperty(RenditionClassKey, typeof(RenditionClassType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(RenditionClassKey, value);
    }

    public virtual string FromPart {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(FromPartKey, typeof(PartType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(FromPartKey, value);
    }

    public virtual string ToPart {
        get {
            var absProp = (TextType)GetFirstEquivalentProperty(ToPartKey, typeof(PartType));
            if (absProp != null) {
                return absProp.StringValue;
            } else {
                return null;
            }
        }
        set => AddSimpleProperty(ToPartKey, value);
    }

    public virtual void AddAlternatePath(string value) {
        var seq =
            (ArrayProperty)GetFirstEquivalentProperty(AlternatePathsKey, typeof(ArrayProperty));
        if (seq == null) {
            seq = Metadata.TypeMapping.CreateArrayProperty(
                (string)null,
                PreferedPrefix,
                AlternatePathsKey,
                Cardinality.Seq
            );
            AddProperty(seq);
        }
        var tm = Metadata.TypeMapping;
        var tt =
            (TextType)tm.InstanciateSimpleProperty((string)null, "rdf", "li", value, XmpType.Text);
        seq.AddProperty(tt);
    }

    public virtual ArrayProperty AlternatePathsProperty =>
        (ArrayProperty)GetFirstEquivalentProperty(AlternatePathsKey, typeof(ArrayProperty));

    public virtual IList<string> AlternatePaths {
        get {
            var seq =
                (ArrayProperty)GetFirstEquivalentProperty(AlternatePathsKey, typeof(ArrayProperty));
            if (seq != null) {
                return seq.ElementsAsString;
            } else {
                return null;
            }
        }
    }
}
