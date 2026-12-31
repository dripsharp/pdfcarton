// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDStructureElement.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDStructureElement : PDStructureNode {
    public const string TypeValue = "StructElem";

    public PDStructureElement(string structureType, PDStructureNode parent) : base(TypeValue) {
        StructureType = structureType;
        Parent = parent;
    }

    public PDStructureElement(COSDictionary dic) : base(dic) { }

    public virtual string StructureType {
        get => COSObject.GetNameAsString(COSName.S);
        set => COSObject.SetName(COSName.S, value);
    }

    public virtual PDStructureNode Parent {
        get {
            var parent = COSObject.GetCOSDictionary(COSName.P);
            return parent != null ? PDStructureNode.Create(parent) : (PDStructureNode)null;
        }
        set => COSObject.SetItem(COSName.P, value);
    }

    public virtual string ElementIdentifier {
        get => COSObject.GetString(COSName.Id);
        set => COSObject.SetString(COSName.Id, value);
    }

    public virtual PDPage Page {
        get {
            var page = COSObject.GetCOSDictionary(COSName.Pg);
            return page != null ? new PDPage(page) : (PDPage)null;
        }
        set => COSObject.SetItem(COSName.Pg, value);
    }

    public virtual Revisions<PDAttributeObject> Attributes {
        get {
            var attributes = new Revisions<PDAttributeObject>();
            var a = COSObject.GetDictionaryObject(COSName.A);
            if (a is COSArray) {
                var array = (COSArray)a;
                PDAttributeObject ao = null;
                for (int i = 0; i < array.Count; ++i) {
                    var item = array.GetObject(i);
                    if (item is COSDictionary) {
                        ao = PDAttributeObject.Create((COSDictionary)item);
                        ao.StructureElement = this;
                        attributes.AddObject(ao, 0);
                    } else {
                        if (item is COSInteger) {
                            attributes.SetRevisionNumber(ao, ((COSNumber)item).IntValue);
                        }
                    }
                }
            }
            if (a is COSDictionary) {
                var ao = PDAttributeObject.Create((COSDictionary)a);
                ao.StructureElement = this;
                attributes.AddObject(ao, 0);
            }
            return attributes;
        }
        set {
            var key = COSName.A;
            if (value.Count == 1 && value.GetRevisionNumber(0) == 0) {
                var attributeObject = value.GetObject(0);
                attributeObject.StructureElement = this;
                COSObject.SetItem(key, attributeObject);
                return;
            }
            var array = new COSArray();
            for (int i = 0; i < value.Count; i++) {
                var attributeObject = value.GetObject(i);
                attributeObject.StructureElement = this;
                var revisionNumber = value.GetRevisionNumber(i);
                if (revisionNumber < 0) {
                    throw new ArgumentException("The revision number shall be > -1");
                }
                array.Add(attributeObject);
                array.Add(COSInteger.Get(revisionNumber));
            }
            COSObject.SetItem(key, array);
        }
    }

    public virtual void AddAttribute(PDAttributeObject attributeObject) {
        var key = COSName.A;
        attributeObject.StructureElement = this;
        var a = COSObject.GetDictionaryObject(key);
        COSArray array;
        if (a is COSArray) {
            array = (COSArray)a;
        } else {
            array = new COSArray();
            if (a != null) {
                array.Add(a);
                array.Add(COSInteger.Get(0));
            }
        }
        COSObject.SetItem(key, array);
        array.Add(attributeObject);
        array.Add(COSInteger.Get(RevisionNumber));
    }

    public virtual void RemoveAttribute(PDAttributeObject attributeObject) {
        var key = COSName.A;
        var a = COSObject.GetDictionaryObject(key);
        if (a is COSArray) {
            var array = (COSArray)a;
            array.Remove(attributeObject.COSObject);
            if (array.Count == 2 && array.GetInt(1) == 0) {
                COSObject.SetItem(key, array.GetObject(0));
            }
        } else {
            var directA = a;
            if (a is COSObject) {
                directA = ((COSObject)a).GetObject();
            }
            if (object.Equals(attributeObject.COSObject, directA)) {
                COSObject.SetItem(key, (COSBase)null);
            }
        }
        attributeObject.StructureElement = (PDStructureElement)null;
    }

    public virtual void AttributeChanged(PDAttributeObject attributeObject) {
        var key = COSName.A;
        var a = COSObject.GetDictionaryObject(key);
        if (a is COSArray) {
            var array = (COSArray)a;
            for (int i = 0; i < array.Count; i++) {
                var entry = array.GetObject(i);
                if (object.Equals(entry, attributeObject.COSObject)) {
                    var next = array.Get(i + 1);
                    if (next is COSInteger) {
                        array.Set(i + 1, COSInteger.Get(RevisionNumber));
                    }
                }
            }
        } else {
            var array = new COSArray();
            array.Add(a);
            array.Add(COSInteger.Get(RevisionNumber));
            COSObject.SetItem(key, array);
        }
    }

    public virtual Revisions<string> ClassNames {
        get {
            var key = COSName.C;
            var classNames = new Revisions<string>();
            var c = COSObject.GetDictionaryObject(key);
            if (c is COSName) {
                classNames.AddObject(((COSName)c).Value, 0);
            }
            if (c is COSArray) {
                var array = (COSArray)c;
                string className = null;
                for (int i = 0; i < array.Count; ++i) {
                    var item = array.GetObject(i);
                    if (item is COSName) {
                        className = ((COSName)item).Value;
                        classNames.AddObject(className, 0);
                    } else {
                        if (item is COSInteger) {
                            classNames.SetRevisionNumber(className, ((COSNumber)item).IntValue);
                        }
                    }
                }
            }
            return classNames;
        }
        set {
            if (value == null) {
                return;
            }
            var key = COSName.C;
            if (value.Count == 1 && value.GetRevisionNumber(0) == 0) {
                var className = value.GetObject(0);
                COSObject.SetName(key, className);
                return;
            }
            var array = new COSArray();
            for (int i = 0; i < value.Count; i++) {
                var className = value.GetObject(i);
                var revisionNumber = value.GetRevisionNumber(i);
                if (revisionNumber < 0) {
                    throw new ArgumentException("The revision number shall be > -1");
                }
                array.Add(COSName.GetPDFName(className));
                array.Add(COSInteger.Get(revisionNumber));
            }
            COSObject.SetItem(key, array);
        }
    }

    public virtual void AddClassName(string className) {
        if (className == null) {
            return;
        }
        var key = COSName.C;
        var c = COSObject.GetDictionaryObject(key);
        COSArray array;
        if (c is COSArray) {
            array = (COSArray)c;
        } else {
            array = new COSArray();
            if (c != null) {
                array.Add(c);
                array.Add(COSInteger.Get(0));
            }
        }
        COSObject.SetItem(key, array);
        array.Add(COSName.GetPDFName(className));
        array.Add(COSInteger.Get(RevisionNumber));
    }

    public virtual void RemoveClassName(string className) {
        if (className == null) {
            return;
        }
        var key = COSName.C;
        var c = COSObject.GetDictionaryObject(key);
        var name = COSName.GetPDFName(className);
        if (c is COSArray) {
            var array = (COSArray)c;
            array.Remove(name);
            if (array.Count == 2 && array.GetInt(1) == 0) {
                COSObject.SetItem(key, array.GetObject(0));
            }
        } else {
            var directC = c;
            if (c is COSObject) {
                directC = ((COSObject)c).GetObject();
            }
            if (name.Equals(directC)) {
                COSObject.SetItem(key, (COSBase)null);
            }
        }
    }

    public virtual int RevisionNumber {
        get => COSObject.GetInt(COSName.R, 0);
        set {
            if (value < 0) {
                throw new ArgumentException("The revision number shall be > -1");
            }
            COSObject.SetInt(COSName.R, value);
        }
    }

    public virtual void IncrementRevisionNumber() {
        RevisionNumber = RevisionNumber + 1;
    }

    public virtual string Title {
        get => COSObject.GetString(COSName.T);
        set => COSObject.SetString(COSName.T, value);
    }

    public virtual string Language {
        get => COSObject.GetString(COSName.Lang);
        set => COSObject.SetString(COSName.Lang, value);
    }

    public virtual string AlternateDescription {
        get => COSObject.GetString(COSName.Alt);
        set => COSObject.SetString(COSName.Alt, value);
    }

    public virtual string ExpandedForm {
        get => COSObject.GetString(COSName.E);
        set => COSObject.SetString(COSName.E, value);
    }

    public virtual string ActualText {
        get => COSObject.GetString(COSName.ActualText);
        set => COSObject.SetString(COSName.ActualText, value);
    }

    public virtual string StandardStructureType {
        get {
            var type = StructureType;
            var mappedValue = JavaCompat.MapGet(RoleMap, type);
            if (mappedValue is string) {
                type = (string)mappedValue;
            }
            return type;
        }
    }

    public virtual void AppendKid(int mcid) {
        if (mcid < 0) {
            throw new ArgumentException("MCID should not be negative");
        }
        AppendKid(COSInteger.Get(mcid));
    }

    public virtual void AppendKid(PDMarkedContent markedContent) {
        if (markedContent == null) {
            return;
        }
        var mcid = markedContent.MCID;
        if (mcid < 0) {
            throw new ArgumentException("MCID is negative or doesn't exist");
        }
        AppendKid(COSInteger.Get(mcid));
    }

    public virtual void AppendKid(PDMarkedContentReference markedContentReference) {
        AppendObjectableKid(markedContentReference);
    }

    public virtual void AppendKid(PDObjectReference objectReference) {
        AppendObjectableKid(objectReference);
    }

    public virtual void InsertBefore(COSInteger markedContentIdentifier, object refKid) {
        InsertBefore((COSBase)markedContentIdentifier, refKid);
    }

    public virtual void InsertBefore(
        PDMarkedContentReference markedContentReference,
        object refKid
    ) {
        InsertObjectableBefore(markedContentReference, refKid);
    }

    public virtual void InsertBefore(PDObjectReference objectReference, object refKid) {
        InsertObjectableBefore(objectReference, refKid);
    }

    public virtual void RemoveKid(COSInteger markedContentIdentifier) {
        RemoveKid((COSBase)markedContentIdentifier);
    }

    public virtual void RemoveKid(PDMarkedContentReference markedContentReference) {
        RemoveObjectableKid(markedContentReference);
    }

    public virtual void RemoveKid(PDObjectReference objectReference) {
        RemoveObjectableKid(objectReference);
    }

    PDStructureTreeRoot StructureTreeRoot {
        get {
            var parent = Parent;
            var seen = new HashSet<COSDictionary>();
            while (parent is PDStructureElement) {
                if (!seen.Add(parent.COSObject)) {
                    // The parents are a cycle, so there is no root.
                    return null;
                }
                parent = ((PDStructureElement)parent).Parent;
            }
            if (parent is PDStructureTreeRoot) {
                return (PDStructureTreeRoot)parent;
            }
            return null;
        }
    }

    IDictionary<string, object> RoleMap {
        get {
            var root = StructureTreeRoot;
            if (root != null) {
                return root.RoleMap;
            }
            return JavaCompat.EmptyMap<string, object>();
        }
    }
}
