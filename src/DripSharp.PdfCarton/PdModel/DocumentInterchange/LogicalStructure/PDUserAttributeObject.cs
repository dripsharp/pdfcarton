// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDUserAttributeObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDUserAttributeObject : PDAttributeObject {
    public const string OwnerUserProperties = "UserProperties";

    public PDUserAttributeObject() {
        Owner = OwnerUserProperties;
    }

    public PDUserAttributeObject(COSDictionary dictionary) : base(dictionary) { }

    public virtual IList<PDUserProperty> GetOwnerUserProperties() {
        var p = COSObject.GetCOSArray(COSName.P);
        IList<PDUserProperty> properties = new List<PDUserProperty>(p.Count);
        for (int i = 0; i < p.Count; i++) {
            properties.Add(new PDUserProperty((COSDictionary)p.GetObject(i), this));
        }
        return properties;
    }

    public virtual void SetUserProperties(IList<PDUserProperty> userProperties) {
        var p = new COSArray();
        foreach (var userProperty in userProperties) {
            p.Add(userProperty);
        }
        COSObject.SetItem(COSName.P, p);
    }

    public virtual void AddUserProperty(PDUserProperty userProperty) {
        var p = COSObject.GetCOSArray(COSName.P);
        p.Add(userProperty);
        NotifyChanged();
    }

    public virtual void RemoveUserProperty(PDUserProperty userProperty) {
        if (userProperty == null) {
            return;
        }
        var p = COSObject.GetCOSArray(COSName.P);
        if (p.Remove(userProperty.COSObject)) {
            NotifyChanged();
        }
    }

    public virtual void UserPropertyChanged(PDUserProperty userProperty) { }

    public override string ToString() {
        return $"{base.ToString()}, userProperties={JavaCompat.StringValueOf(GetOwnerUserProperties())}";
    }
}
