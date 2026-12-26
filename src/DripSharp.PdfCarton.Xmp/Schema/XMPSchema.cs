// Mechanically translated from: org/apache/xmpbox/schema/XMPSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XMPSchema : AbstractStructuredType {
    public XMPSchema(XMPMetadata metadata, string namespaceURI, string prefix, string name)
        : base(metadata, namespaceURI, prefix, name) {
        AddNamespace(Namespace, Prefix);
    }

    public XMPSchema(XMPMetadata metadata)
        : this(metadata, (string)null, (string)null, (string)null) { }

    public XMPSchema(XMPMetadata metadata, string prefix)
        : this(metadata, (string)null, prefix, (string)null) { }

    public XMPSchema(XMPMetadata metadata, string namespaceURI, string prefix)
        : this(metadata, namespaceURI, prefix, (string)null) { }

    public virtual AbstractField GetAbstractProperty(string qualifiedName) {
        foreach (var child in Container.AllProperties) {
            if (child.PropertyName == qualifiedName) {
                return child;
            }
        }
        return null;
    }

    public virtual Types.Attribute AboutAttribute => GetAttribute(XmpConstants.AboutName);

    public virtual string AboutValue {
        get {
            var prop = GetAttribute(XmpConstants.AboutName);
            if (prop != null) {
                return prop.Value;
            }
            return "";
        }
    }

    public virtual void SetAbout(Types.Attribute about) {
        if (XmpConstants.RdfNamespace == about.Namespace && XmpConstants.AboutName == about.Name) {
            SetAttribute(about);
            return;
        }
        throw new BadFieldValueException("Attribute 'about' must be named 'rdf:about' or 'about'");
    }

    public virtual void SetAboutAsSimple(string about) {
        if (about == null) {
            RemoveAttribute(XmpConstants.AboutName);
        } else {
            SetAttribute(
                new Types.Attribute(XmpConstants.RdfNamespace, XmpConstants.AboutName, about)
            );
        }
    }

    void SetSpecifiedSimpleTypeProperty(
        Types.Types type,
        string qualifiedName,
        object propertyValue
    ) {
        if (propertyValue == null) {
            foreach (var child in Container.AllProperties) {
                if (child.PropertyName == qualifiedName) {
                    Container.RemoveProperty(child);
                    return;
                }
            }
        } else {
            AbstractSimpleProperty specifiedTypeProperty;
            try {
                var tm = Metadata.TypeMapping;
                specifiedTypeProperty = tm.InstanciateSimpleProperty(
                    (string)null,
                    Prefix,
                    qualifiedName,
                    propertyValue,
                    type
                );
            } catch (Exception e) when (e is not TypeInitializationException) {
                throw new ArgumentException(
                    "Failed to create property with the specified type given in parameters",
                    e
                );
            }
            foreach (var child in AllProperties) {
                if (child.PropertyName == qualifiedName) {
                    RemoveProperty(child);
                    AddProperty(specifiedTypeProperty);
                    return;
                }
            }
            AddProperty(specifiedTypeProperty);
        }
    }

    void SetSpecifiedSimpleTypeProperty(AbstractSimpleProperty prop) {
        foreach (var child in AllProperties) {
            if (child.PropertyName == prop.PropertyName) {
                RemoveProperty(child);
                AddProperty(prop);
                return;
            }
        }
        AddProperty(prop);
    }

    public virtual void SetTextProperty(TextType prop) {
        SetSpecifiedSimpleTypeProperty(prop);
    }

    public virtual void SetTextPropertyValue(string qualifiedName, string propertyValue) {
        SetSpecifiedSimpleTypeProperty(Types.Types.Text, qualifiedName, propertyValue);
    }

    public virtual void SetTextPropertyValueAsSimple(string simpleName, string propertyValue) {
        SetTextPropertyValue(simpleName, propertyValue);
    }

    public virtual TextType GetUnqualifiedTextProperty(string name) {
        var prop = GetAbstractProperty(name);
        if (prop != null) {
            if (prop is TextType) {
                return (TextType)prop;
            }
            throw new BadFieldValueException("Property asked is not a Text Property");
        }
        return null;
    }

    public virtual string GetUnqualifiedTextPropertyValue(string name) {
        var tt = GetUnqualifiedTextProperty(name);
        return tt == null ? (string)null : tt.StringValue;
    }

    public virtual DateType GetDateProperty(string qualifiedName) {
        var prop = GetAbstractProperty(qualifiedName);
        if (prop != null) {
            if (prop is DateType) {
                return (DateType)prop;
            }
            throw new BadFieldValueException("Property asked is not a Date Property");
        }
        return null;
    }

    public virtual DateTimeOffset? GetDatePropertyValueAsSimple(string simpleName) {
        return GetDatePropertyValue(simpleName);
    }

    public virtual DateTimeOffset? GetDatePropertyValue(string qualifiedName) {
        var prop = GetAbstractProperty(qualifiedName);
        if (prop != null) {
            if (prop is DateType) {
                return ((DateType)prop).Value;
            }
            throw new BadFieldValueException("Property asked is not a Date Property");
        }
        return null;
    }

    public virtual void SetDateProperty(DateType date) {
        SetSpecifiedSimpleTypeProperty(date);
    }

    public virtual void SetDatePropertyValueAsSimple(string simpleName, DateTimeOffset? date) {
        SetDatePropertyValue(simpleName, date);
    }

    public virtual void SetDatePropertyValue(string qualifiedName, DateTimeOffset? date) {
        SetSpecifiedSimpleTypeProperty(Types.Types.Date, qualifiedName, date);
    }

    public virtual BooleanType GetBooleanProperty(string qualifiedName) {
        var prop = GetAbstractProperty(qualifiedName);
        if (prop != null) {
            if (prop is BooleanType) {
                return (BooleanType)prop;
            } else {
                throw new BadFieldValueException("Property asked is not a Boolean Property");
            }
        }
        return null;
    }

    public virtual bool? GetBooleanPropertyValueAsSimple(string simpleName) {
        return GetBooleanPropertyValue(simpleName);
    }

    public virtual bool? GetBooleanPropertyValue(string qualifiedName) {
        var prop = GetAbstractProperty(qualifiedName);
        if (prop != null) {
            if (prop is BooleanType) {
                return ((BooleanType)prop).Value;
            } else {
                throw new BadFieldValueException("Property asked is not a Boolean Property");
            }
        }
        return null;
    }

    public virtual void SetBooleanProperty(BooleanType @bool) {
        SetSpecifiedSimpleTypeProperty(@bool);
    }

    public virtual void SetBooleanPropertyValueAsSimple(string simpleName, bool? @bool) {
        SetBooleanPropertyValue(simpleName, @bool);
    }

    public virtual void SetBooleanPropertyValue(string qualifiedName, bool? @bool) {
        SetSpecifiedSimpleTypeProperty(Types.Types.Boolean, qualifiedName, @bool);
    }

    public virtual IntegerType GetIntegerProperty(string qualifiedName) {
        var prop = GetAbstractProperty(qualifiedName);
        if (prop != null) {
            if (prop is IntegerType) {
                return (IntegerType)prop;
            }
            throw new BadFieldValueException("Property asked is not an Integer Property");
        }
        return null;
    }

    public virtual int? GetIntegerPropertyValueAsSimple(string simpleName) {
        return GetIntegerPropertyValue(simpleName);
    }

    public virtual int? GetIntegerPropertyValue(string qualifiedName) {
        var prop = GetAbstractProperty(qualifiedName);
        if (prop != null) {
            if (prop is IntegerType) {
                return ((IntegerType)prop).Value;
            }
            throw new BadFieldValueException("Property asked is not an Integer Property");
        }
        return null;
    }

    public virtual void SetIntegerProperty(IntegerType prop) {
        SetSpecifiedSimpleTypeProperty(prop);
    }

    public virtual void SetIntegerPropertyValueAsSimple(string simpleName, int? intValue) {
        SetIntegerPropertyValue(simpleName, intValue);
    }

    public virtual void SetIntegerPropertyValue(string qualifiedName, int? intValue) {
        SetSpecifiedSimpleTypeProperty(Types.Types.Integer, qualifiedName, intValue);
    }

    void RemoveUnqualifiedArrayValue(string arrayName, string fieldValue) {
        var abstractProperty = GetAbstractProperty(arrayName);
        if (abstractProperty is not ArrayProperty) {
            return;
        }
        var array = (ArrayProperty)abstractProperty;
        IList<AbstractField> toDelete = new List<AbstractField>();
        foreach (var abstractField in array.Container.AllProperties) {
            var tmp = (AbstractSimpleProperty)abstractField;
            if (tmp.StringValue == fieldValue) {
                toDelete.Add(tmp);
            }
        }
        JavaCompat.ForEach(toDelete, array.Container.RemoveProperty);
    }

    public virtual void RemoveUnqualifiedBagValue(string bagName, string bagValue) {
        RemoveUnqualifiedArrayValue(bagName, bagValue);
    }

    public virtual void AddBagValueAsSimple(string simpleName, string bagValue) {
        InternalAddBagValue(simpleName, bagValue);
    }

    void InternalAddBagValue(string qualifiedBagName, string bagValue) {
        var bag = (ArrayProperty)GetAbstractProperty(qualifiedBagName);
        var li = CreateTextType(XmpConstants.ListName, bagValue);
        if (bag != null) {
            bag.Container.AddProperty(li);
        } else {
            var newBag = CreateArrayProperty(qualifiedBagName, Cardinality.Bag);
            newBag.Container.AddProperty(li);
            AddProperty(newBag);
        }
    }

    public virtual void AddQualifiedBagValue(string simpleName, string bagValue) {
        InternalAddBagValue(simpleName, bagValue);
    }

    public virtual IList<string> GetUnqualifiedBagValueList(string bagName) {
        var abstractProperty = GetAbstractProperty(bagName);
        if (abstractProperty is ArrayProperty) {
            return ((ArrayProperty)abstractProperty).ElementsAsString;
        }
        return null;
    }

    public virtual void RemoveUnqualifiedSequenceValue(string qualifiedSeqName, string seqValue) {
        RemoveUnqualifiedArrayValue(qualifiedSeqName, seqValue);
    }

    public virtual void RemoveUnqualifiedArrayValue(string arrayName, AbstractField fieldValue) {
        var abstractProperty = GetAbstractProperty(arrayName);
        if (abstractProperty is not ArrayProperty) {
            return;
        }
        var array = (ArrayProperty)abstractProperty;
        IList<AbstractField> toDelete = new List<AbstractField>();
        foreach (var abstractField in array.Container.AllProperties) {
            var tmp = (AbstractSimpleProperty)abstractField;
            if (object.Equals(tmp, fieldValue)) {
                toDelete.Add(tmp);
            }
        }
        JavaCompat.ForEach(toDelete, array.Container.RemoveProperty);
    }

    public virtual void RemoveUnqualifiedSequenceValue(
        string qualifiedSeqName,
        AbstractField seqValue
    ) {
        RemoveUnqualifiedArrayValue(qualifiedSeqName, seqValue);
    }

    public virtual void AddUnqualifiedSequenceValue(string simpleSeqName, string seqValue) {
        var seq = (ArrayProperty)GetAbstractProperty(simpleSeqName);
        var li = CreateTextType(XmpConstants.ListName, seqValue);
        if (seq != null) {
            seq.Container.AddProperty(li);
        } else {
            var newSeq = CreateArrayProperty(simpleSeqName, Cardinality.Seq);
            newSeq.Container.AddProperty(li);
            AddProperty(newSeq);
        }
    }

    public virtual void AddBagValue(string qualifiedSeqName, AbstractField seqValue) {
        var bag = (ArrayProperty)GetAbstractProperty(qualifiedSeqName);
        if (bag != null) {
            bag.Container.AddProperty(seqValue);
        } else {
            var newBag = CreateArrayProperty(qualifiedSeqName, Cardinality.Bag);
            newBag.Container.AddProperty(seqValue);
            AddProperty(newBag);
        }
    }

    public virtual void AddUnqualifiedSequenceValue(string seqName, AbstractField seqValue) {
        var seq = (ArrayProperty)GetAbstractProperty(seqName);
        if (seq != null) {
            seq.Container.AddProperty(seqValue);
        } else {
            var newSeq = CreateArrayProperty(seqName, Cardinality.Seq);
            newSeq.Container.AddProperty(seqValue);
            AddProperty(newSeq);
        }
    }

    public virtual IList<string> GetUnqualifiedSequenceValueList(string seqName) {
        var abstractProperty = GetAbstractProperty(seqName);
        if (abstractProperty is ArrayProperty) {
            return ((ArrayProperty)abstractProperty).ElementsAsString;
        }
        return null;
    }

    public virtual void RemoveUnqualifiedSequenceDateValue(string seqName, DateTimeOffset? date) {
        var abstractProperty = GetAbstractProperty(seqName);
        if (abstractProperty is not ArrayProperty) {
            return;
        }
        var seq = (ArrayProperty)abstractProperty;
        IList<AbstractField> toDelete = new List<AbstractField>();
        foreach (var tmp in seq.Container.AllProperties) {
            if (tmp is DateType && JavaCompat.Equals(((DateType)tmp).Value, date)) {
                toDelete.Add(tmp);
            }
        }
        JavaCompat.ForEach(toDelete, seq.Container.RemoveProperty);
    }

    public virtual void AddSequenceDateValueAsSimple(string simpleName, DateTimeOffset? date) {
        AddUnqualifiedSequenceDateValue(simpleName, date);
    }

    public virtual void AddUnqualifiedSequenceDateValue(string seqName, DateTimeOffset? date) {
        AddUnqualifiedSequenceValue(
            seqName,
            Metadata.TypeMapping.CreateDate(
                (string)null,
                XmpConstants.DefaultRdfLocalName,
                XmpConstants.ListName,
                date
            )
        );
    }

    public virtual IList<DateTimeOffset?> GetUnqualifiedSequenceDateValueList(string seqName) {
        var abstractProperty = GetAbstractProperty(seqName);
        if (abstractProperty is not ArrayProperty) {
            return null;
        }
        var seq = (ArrayProperty)abstractProperty;
        IList<DateTimeOffset?> retval = new List<DateTimeOffset?>();
        foreach (var child in seq.Container.AllProperties) {
            if (child is DateType) {
                retval.Add(((DateType)child).Value);
            }
        }
        return retval;
    }

    public virtual void ReorganizeAltOrder(ComplexPropertyContainer alt) {
        var it = JavaCompat.Iterator(alt.AllProperties);
        AbstractField xdefault = null;
        bool xdefaultFound = false;
        if (it.HasNext && it.Next().GetAttribute(XmpConstants.LangName).Value == XmpConstants.XDefault) {
            return;
        }
        while (it.HasNext && !xdefaultFound) {
            xdefault = it.Next();
            if (xdefault.GetAttribute(XmpConstants.LangName).Value == XmpConstants.XDefault) {
                alt.RemoveProperty(xdefault);
                xdefaultFound = true;
            }
        }
        if (xdefaultFound) {
            it = JavaCompat.Iterator(alt.AllProperties);
            IList<AbstractField> reordered = new List<AbstractField>();
            IList<AbstractField> toDelete = new List<AbstractField>();
            reordered.Add(xdefault);
            while (it.HasNext) {
                var tmp = it.Next();
                reordered.Add(tmp);
                toDelete.Add(tmp);
            }
            JavaCompat.ForEach(toDelete, alt.RemoveProperty);
            it = JavaCompat.Iterator(reordered);
            while (it.HasNext) {
                alt.AddProperty(it.Next());
            }
        }
    }

    public virtual void SetUnqualifiedLanguagePropertyValue(
        string name,
        string language,
        string value
    ) {
        if (language == null || language.Length == 0) {
            language = XmpConstants.XDefault;
        }
        var property = GetAbstractProperty(name);
        ArrayProperty arrayProp;
        if (property != null) {
            if (property is ArrayProperty) {
                arrayProp = (ArrayProperty)property;
                foreach (var child in arrayProp.Container.AllProperties) {
                    if (child.GetAttribute(XmpConstants.LangName).Value == language) {
                        arrayProp.Container.RemoveProperty(child);
                        if (value != null) {
                            var langValue = CreateTextType(XmpConstants.ListName, value);
                            langValue.SetAttribute(
                                new Types.Attribute(
                                    "http://www.w3.org/XML/1998/namespace",
                                    XmpConstants.LangName,
                                    language
                                )
                            );
                            arrayProp.Container.AddProperty(langValue);
                        }
                        ReorganizeAltOrder(arrayProp.Container);
                        return;
                    }
                }
                var langValue2 = CreateTextType(XmpConstants.ListName, value);
                langValue2.SetAttribute(
                    new Types.Attribute(
                        "http://www.w3.org/XML/1998/namespace",
                        XmpConstants.LangName,
                        language
                    )
                );
                arrayProp.Container.AddProperty(langValue2);
                ReorganizeAltOrder(arrayProp.Container);
            }
        } else {
            arrayProp = CreateArrayProperty(name, Cardinality.Alt);
            var langValue = CreateTextType(XmpConstants.ListName, value);
            langValue.SetAttribute(
                new Types.Attribute(
                    "http://www.w3.org/XML/1998/namespace",
                    XmpConstants.LangName,
                    language
                )
            );
            arrayProp.Container.AddProperty(langValue);
            AddProperty(arrayProp);
        }
    }

    public virtual string GetUnqualifiedLanguagePropertyValue(
        string name,
        string expectedLanguage
    ) {
        string language = expectedLanguage != null ? expectedLanguage : XmpConstants.XDefault;
        var property = GetAbstractProperty(name);
        if (property != null) {
            if (property is ArrayProperty) {
                var arrayProp = (ArrayProperty)property;
                foreach (var child in arrayProp.Container.AllProperties) {
                    var text = child.GetAttribute(XmpConstants.LangName);
                    if (text != null && text.Value == language) {
                        return ((TextType)child).StringValue;
                    }
                }
                return null;
            }
            throw new BadFieldValueException($"The property '{name}' is not of Lang Alt type");
        }
        return null;
    }

    public virtual IList<string> GetUnqualifiedLanguagePropertyLanguagesValue(string name) {
        var property = GetAbstractProperty(name);
        if (property != null) {
            if (property is ArrayProperty) {
                var arrayProp = (ArrayProperty)property;
                var allProperties = arrayProp.Container.AllProperties;
                IList<string> retval = new List<string>(allProperties.Count);
                foreach (var child in allProperties) {
                    var text = child.GetAttribute(XmpConstants.LangName);
                    retval.Add(text != null ? text.Value : XmpConstants.XDefault);
                }
                return retval;
            }
            throw new BadFieldValueException($"The property '{name}' is not of Lang Alt type");
        }
        return null;
    }

    public virtual void Merge(XMPSchema xmpSchema) {
        if (!JavaCompat.Equals(((object)xmpSchema).GetType(), ((object)this).GetType())) {
            throw new IOException("Can only merge schemas of the same type.");
        }
        foreach (var att in xmpSchema.AllAttributes) {
            if (att.Namespace == Namespace) {
                SetAttribute(att);
            }
        }
        string analyzedPropQualifiedName;
        foreach (var child in xmpSchema.Container.AllProperties) {
            if (child.Prefix == Prefix) {
                if (child is ArrayProperty) {
                    analyzedPropQualifiedName = child.PropertyName;
                    foreach (var tmpEmbeddedProperty in AllProperties) {
                        if (tmpEmbeddedProperty is ArrayProperty
                            && tmpEmbeddedProperty.PropertyName == analyzedPropQualifiedName
                        ) {
                            var itNewValues =
                                JavaCompat.Iterator(((ArrayProperty)child).Container.AllProperties);
                            if (MergeComplexProperty(itNewValues, (ArrayProperty)tmpEmbeddedProperty)) {
                                return;
                            }
                        }
                    }
                } else {
                    AddProperty(child);
                }
            }
        }
    }

    bool MergeComplexProperty(
        IJavaIterator<AbstractField> itNewValues,
        ArrayProperty arrayProperty
    ) {
        while (itNewValues.HasNext) {
            var tmpNewValue = (TextType)itNewValues.Next();
            foreach (var abstractField in arrayProperty.Container.AllProperties) {
                var tmpOldValue = (TextType)abstractField;
                if (tmpOldValue.StringValue == tmpNewValue.StringValue) {
                    return true;
                }
            }
            arrayProperty.Container.AddProperty(tmpNewValue);
        }
        return false;
    }

    public virtual IList<AbstractField> GetUnqualifiedArrayList(string name) {
        ArrayProperty array = null;
        foreach (var child in AllProperties) {
            if (child.PropertyName == name) {
                if (child is ArrayProperty) {
                    array = (ArrayProperty)child;
                    break;
                }
                throw new BadFieldValueException("Property asked is not an array");
            }
        }
        if (array != null) {
            return new List<AbstractField>(array.Container.AllProperties);
        }
        return null;
    }

    protected internal virtual AbstractSimpleProperty InstanciateSimple(
        string propertyName,
        object value
    ) {
        var tm = Metadata.TypeMapping;
        return tm.InstanciateSimpleField(
            ((object)this).GetType(),
            (string)null,
            Prefix,
            propertyName,
            value
        );
    }

    internal virtual T GetPropertyAs<T>(string name, Type type) {
        var property = GetProperty(name);
        return type.IsInstanceOfType(property) ? JavaCompat.ClassCast<T>(type, property) : default;
    }
}
