// Mechanically translated from: org/apache/xmpbox/type/ResourceEventType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/sType/ResourceEvent#", "stEvt")]
public class ResourceEventType : AbstractStructuredType {
    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string ActionKey = "action";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ChangedKey = "changed";

    [PropertyType(XmpType.GUID, Cardinality.Simple)]
    public const string InstanceIdKey = "instanceID";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ParametersKey = "parameters";

    [PropertyType(XmpType.AgentName, Cardinality.Simple)]
    public const string SoftwareAgentKey = "softwareAgent";

    [PropertyType(XmpType.Date, Cardinality.Simple)]
    public const string WhenKey = "when";

    public ResourceEventType(XMPMetadata metadata) : base(metadata) {
        AddNamespace(Namespace, PreferedPrefix);
    }

    public virtual string InstanceID {
        get => GetPropertyValueAsString(InstanceIdKey);
        set => AddSimpleProperty(InstanceIdKey, value);
    }

    public virtual string SoftwareAgent {
        get => GetPropertyValueAsString(SoftwareAgentKey);
        set => AddSimpleProperty(SoftwareAgentKey, value);
    }

    public virtual DateTimeOffset? When {
        get => GetDatePropertyAsCalendar(WhenKey);
        set => AddSimpleProperty(WhenKey, value);
    }

    public virtual string Action {
        get => GetPropertyValueAsString(ActionKey);
        set => AddSimpleProperty(ActionKey, value);
    }

    public virtual string Changed {
        get => GetPropertyValueAsString(ChangedKey);
        set => AddSimpleProperty(ChangedKey, value);
    }

    public virtual string Parameters {
        get => GetPropertyValueAsString(ParametersKey);
        set => AddSimpleProperty(ParametersKey, value);
    }
}
