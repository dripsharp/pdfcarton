// Mechanically translated from: org/apache/xmpbox/type/VersionType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/sType/Version#", "stVer")]
public class VersionType : AbstractStructuredType {
    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string CommentsKey = "comments";

    [PropertyType(XmpType.ResourceEvent, Cardinality.Simple)]
    public const string EventKey = "event";

    [PropertyType(XmpType.ProperName, Cardinality.Simple)]
    public const string ModifierKey = "modifier";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string ModifyDateKey = "modifyDate";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string VersionKey = "version";

    public VersionType(XMPMetadata metadata) : base(metadata) {
        AddNamespace(Namespace, PreferedPrefix);
    }

    public virtual string Comments {
        get => GetPropertyValueAsString(CommentsKey);
        set => AddSimpleProperty(CommentsKey, value);
    }

    public virtual ResourceEventType Event {
        get => (ResourceEventType)GetFirstEquivalentProperty(EventKey, typeof(ResourceEventType));
        set => AddProperty(value);
    }

    public virtual DateTimeOffset? ModifyDate {
        get => GetDatePropertyAsCalendar(ModifyDateKey);
        set => AddSimpleProperty(ModifyDateKey, value);
    }

    public virtual string Version {
        get => GetPropertyValueAsString(VersionKey);
        set => AddSimpleProperty(VersionKey, value);
    }

    public virtual string Modifier {
        get => GetPropertyValueAsString(ModifierKey);
        set => AddSimpleProperty(ModifierKey, value);
    }
}
