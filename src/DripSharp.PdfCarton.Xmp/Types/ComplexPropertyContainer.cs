// Mechanically translated from: org/apache/xmpbox/type/ComplexPropertyContainer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class ComplexPropertyContainer {
    readonly IList<AbstractField> properties = null;

    public ComplexPropertyContainer() {
        this.properties = new List<AbstractField>();
    }

    protected internal virtual AbstractField GetFirstEquivalentProperty(
        string localName,
        Type type
    ) {
        var list = GetPropertiesByLocalName(localName);
        if (list != null) {
            foreach (var abstractField in list) {
                if (JavaCompat.Equals(((object)abstractField).GetType(), type)) {
                    return abstractField;
                }
            }
        }
        return null;
    }

    public virtual void AddProperty(AbstractField obj) {
        RemoveProperty(obj);
        this.properties.Add(obj);
    }

    /// <summary>
    /// Adds a property that was just created. <see cref="AddProperty"/> first looks through all the
    /// others for it.
    /// </summary>
    internal void AddNewProperty(AbstractField obj) {
        this.properties.Add(obj);
    }

    public virtual IList<AbstractField> AllProperties => this.properties;

    public virtual IList<AbstractField> GetPropertiesByLocalName(string localName) {
        var list = JavaCompat.ToListValues(
            JavaCompat.StreamFilter(
                JavaCompat.Stream(AllProperties),
                (abstractField) => abstractField.PropertyName == localName
            )
        );
        if (list.Count == 0) {
            return null;
        } else {
            return list;
        }
    }

    public virtual bool IsSameProperty(AbstractField prop1, AbstractField prop2) {
        if (JavaCompat.Equals(((object)prop1).GetType(), ((object)prop2).GetType())) {
            var pn1 = prop1.PropertyName;
            var pn2 = prop2.PropertyName;
            if (pn1 == null) {
                return pn2 == null;
            } else {
                if (pn1 == pn2) {
                    return object.Equals(prop1, prop2);
                }
            }
        }
        return false;
    }

    public virtual bool ContainsProperty(AbstractField property) {
        var it = JavaCompat.Iterator(AllProperties);
        AbstractField tmp;
        while (it.HasNext) {
            tmp = it.Next();
            if (IsSameProperty(tmp, property)) {
                return true;
            }
        }
        return false;
    }

    public virtual void RemoveProperty(AbstractField property) {
        JavaCompat.CollectionRemove(this.properties, property);
    }

    public virtual void RemovePropertiesByName(string localName) {
        if (this.properties.Count == 0) {
            return;
        }
        var propList = GetPropertiesByLocalName(localName);
        if (propList == null) {
            return;
        }
        JavaCompat.ForEach(propList, (value0) => { this.properties.Remove(value0); });
    }
}
