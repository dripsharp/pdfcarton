// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDStructureNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public abstract class PDStructureNode : COSObjectable {
    protected internal PDStructureNode(string type) {
        this.dictionary = new COSDictionary();
        this.dictionary.SetName(COSName.Type, type);
    }

    protected internal PDStructureNode(COSDictionary dictionary) {
        this.dictionary = dictionary;
    }

    public static PDStructureNode Create(COSDictionary node) {
        var type = node.GetNameAsString(COSName.Type);
        if ("StructTreeRoot" == type) {
            return new PDStructureTreeRoot(node);
        }
        if (type == null || "StructElem" == type) {
            return new PDStructureElement(node);
        }
        throw new ArgumentException(
            "Dictionary must not include a Type entry with a value that is neither StructTreeRoot nor StructElem."
        );
    }

    readonly COSDictionary dictionary = null;

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual string Type => COSObject.GetNameAsString(COSName.Type);

    public virtual IList<object> Kids {
        get {
            IList<object> kidObjects = new List<object>();
            var k = COSObject.GetDictionaryObject(COSName.K);
            if (k is COSArray) {
                foreach (var kid in (COSArray)k) {
                    var kidObject = CreateObject(kid);
                    if (kidObject != null) {
                        kidObjects.Add(kidObject);
                    }
                }
            } else {
                var kidObject = CreateObject(k);
                if (kidObject != null) {
                    kidObjects.Add(kidObject);
                }
            }
            return kidObjects;
        }
        set => COSObject.SetItem(
            COSName.K,
            COSArrayList<object>.ConverterToCOSArray(JavaCompat.CastObjects(value))
        );
    }

    public virtual void AppendKid(PDStructureElement structureElement) {
        AppendObjectableKid(structureElement);
        structureElement.Parent = this;
    }

    protected internal virtual void AppendObjectableKid(COSObjectable objectable) {
        if (objectable == null) {
            return;
        }
        AppendKid(objectable.COSObject);
    }

    protected internal virtual void AppendKid(COSBase @object) {
        if (@object == null) {
            return;
        }
        var k = COSObject.GetDictionaryObject(COSName.K);
        if (k == null) {
            COSObject.SetItem(COSName.K, @object);
        } else {
            if (k is COSArray) {
                var array = (COSArray)k;
                array.Add(@object);
            } else {
                var array = new COSArray();
                array.Add(k);
                array.Add(@object);
                COSObject.SetItem(COSName.K, array);
            }
        }
    }

    public virtual void InsertBefore(PDStructureElement newKid, object refKid) {
        InsertObjectableBefore(newKid, refKid);
    }

    protected internal virtual void InsertObjectableBefore(COSObjectable newKid, object refKid) {
        if (newKid == null) {
            return;
        }
        InsertBefore(newKid.COSObject, refKid);
    }

    protected internal virtual void InsertBefore(COSBase newKid, object refKid) {
        if (newKid == null || refKid == null) {
            return;
        }
        var k = COSObject.GetDictionaryObject(COSName.K);
        if (k == null) {
            return;
        }
        COSBase refKidBase = null;
        if (refKid is COSObjectable) {
            refKidBase = ((COSObjectable)refKid).COSObject;
        }
        if (k is COSArray) {
            var array = (COSArray)k;
            var refIndex = array.IndexOfObject(refKidBase);
            array.Add(refIndex, newKid.COSObject);
        } else {
            var onlyKid = object.Equals(k, refKidBase);
            if (!onlyKid && k is COSObject) {
                var kObj = ((COSObject)k).GetObject();
                onlyKid = object.Equals(kObj, refKidBase);
            }
            if (onlyKid) {
                var array = new COSArray();
                array.Add(newKid);
                array.Add(refKidBase);
                COSObject.SetItem(COSName.K, array);
            }
        }
    }

    public virtual bool RemoveKid(PDStructureElement structureElement) {
        var removed = RemoveObjectableKid(structureElement);
        if (removed) {
            structureElement.Parent = (PDStructureNode)null;
        }
        return removed;
    }

    protected internal virtual bool RemoveObjectableKid(COSObjectable objectable) {
        if (objectable == null) {
            return false;
        }
        return RemoveKid(objectable.COSObject);
    }

    protected internal virtual bool RemoveKid(COSBase @object) {
        if (@object == null) {
            return false;
        }
        var k = COSObject.GetDictionaryObject(COSName.K);
        if (k == null) {
            return false;
        } else {
            if (k is COSArray) {
                var array = (COSArray)k;
                var removed = array.RemoveObject(@object);
                if (array.Count == 1) {
                    COSObject.SetItem(COSName.K, array.GetObject(0));
                }
                return removed;
            } else {
                var onlyKid = object.Equals(k, @object);
                if (!onlyKid && k is COSObject) {
                    var kObj = ((COSObject)k).GetObject();
                    onlyKid = object.Equals(kObj, @object);
                }
                if (onlyKid) {
                    COSObject.SetItem(COSName.K, (COSBase)null);
                    return true;
                }
                return false;
            }
        }
    }

    protected internal virtual object CreateObject(COSBase kid) {
        COSDictionary kidDic = null;
        if (kid is COSDictionary) {
            kidDic = (COSDictionary)kid;
        } else {
            if (kid is COSObject) {
                var @base = ((COSObject)kid).GetObject();
                if (@base is COSDictionary) {
                    kidDic = (COSDictionary)@base;
                }
            }
        }
        if (kidDic != null) {
            return CreateObjectFromDic(kidDic);
        } else {
            if (kid is COSInteger) {
                var mcid = (COSInteger)kid;
                return mcid.IntValue;
            }
        }
        return null;
    }

    COSObjectable CreateObjectFromDic(COSDictionary kidDic) {
        var type = kidDic.GetNameAsString(COSName.Type);
        if (type == null) {
            return new PDStructureElement(kidDic);
        }
        switch (type) {
            case var __case_405_18_0
                when object.Equals(__case_405_18_0, PDStructureElement.TypeValue):
                return new PDStructureElement(kidDic);
            case var __case_408_18_0 when object.Equals(__case_408_18_0, PDObjectReference.Type):
                return new PDObjectReference(kidDic);
            case var __case_411_18_0
                when object.Equals(__case_411_18_0, PDMarkedContentReference.Type):
                return new PDMarkedContentReference(kidDic);
            default:
                return null;
        }
    }

    COSBase COSObjectable.COSObject => COSObject;
}
