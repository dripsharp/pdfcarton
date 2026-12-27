// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDStructureTreeRoot.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDStructureTreeRoot : PDStructureNode {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDStructureTreeRoot));

    const string TYPE = "StructTreeRoot";

    public PDStructureTreeRoot() : base(TYPE) { }

    public PDStructureTreeRoot(COSDictionary dic) : base(dic) { }

    public virtual COSBase K {
        get => COSObject.GetDictionaryObject(COSName.K);
        set => COSObject.SetItem(COSName.K, value);
    }

    public virtual PDNameTreeNode<PDStructureElement> IDTree {
        get {
            var idTree = COSObject.GetCOSDictionary(COSName.IdTree);
            return idTree != null
                ? (PDNameTreeNode<PDStructureElement>)new PDStructureElementNameTreeNode(idTree)
                : (PDNameTreeNode<PDStructureElement>)null;
        }
        set => COSObject.SetItem(COSName.IdTree, value);
    }

    public virtual PDNumberTreeNode ParentTree {
        get {
            var parentTree = COSObject.GetCOSDictionary(COSName.ParentTree);
            return parentTree != null
                ? new PDNumberTreeNode(parentTree, typeof(PDParentTreeValue))
                : (PDNumberTreeNode)null;
        }
        set => COSObject.SetItem(COSName.ParentTree, value);
    }

    public virtual int ParentTreeNextKey {
        get => COSObject.GetInt(COSName.ParentTreeNextKey);
        set => COSObject.SetInt(COSName.ParentTreeNextKey, value);
    }

    public virtual IDictionary<string, object> RoleMap {
        get {
            var rm = COSObject.GetCOSDictionary(COSName.RoleMap);
            if (rm != null) {
                try {
                    return COSDictionaryMap<object, object>.ConvertBasicTypesToMap(rm);
                } catch (IOException e) {
                    LOG.LogError(e, "{E}", e);
                }
            }
            return JavaCompat.NewJavaDictionary<string, object>();
        }
    }

    public virtual void SetRoleMap(IDictionary<string, string> roleMap) {
        var rmDic = new COSDictionary();
        JavaCompat.ForEach(roleMap, rmDic.SetName);
        COSObject.SetItem(COSName.RoleMap, rmDic);
    }

    public virtual IDictionary<string, object> ClassMap {
        get {
            IDictionary<string, object> classMap = JavaCompat.NewJavaDictionary<string, object>();
            var classMapDictionary = COSObject.GetCOSDictionary(COSName.ClassMap);
            if (classMapDictionary == null) {
                return classMap;
            }
            classMapDictionary.ForEach((name, @base) => {
                if (@base is COSObject) {
                    @base = ((COSObject)@base).GetObject();
                }
                if (@base is COSDictionary) {
                    classMap[name.Value] = PDAttributeObject.Create((COSDictionary)@base);
                } else {
                    if (@base is COSArray) {
                        var array = (COSArray)@base;
                        IList<PDAttributeObject> list = new List<PDAttributeObject>();
                        for (int i = 0; i < array.Count; ++i) {
                            var base2 = array.GetObject(i);
                            if (base2 is COSDictionary) {
                                list.Add(PDAttributeObject.Create((COSDictionary)base2));
                            }
                        }
                        classMap[name.Value] = list;
                    }
                }
            });
            return classMap;
        }
        set {
            if (value == null || value.Count == 0) {
                COSObject.RemoveItem(COSName.ClassMap);
                return;
            }
            var classMapDictionary = new COSDictionary();
            JavaCompat.ForEach(
                value,
                (name, @object) => {
                    if (@object is PDAttributeObject) {
                        classMapDictionary.SetItem(name, ((PDAttributeObject)@object).COSObject);
                    } else {
                        if (@object is IList) {
                            classMapDictionary.SetItem(
                                name,
                                new COSArray(JavaCompat.CastList<PDAttributeObject>(@object))
                            );
                        }
                    }
                }
            );
            COSObject.SetItem(COSName.ClassMap, classMapDictionary);
        }
    }
}
