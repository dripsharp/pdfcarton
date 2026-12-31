// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDNumberTreeNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDNumberTreeNode : ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDNumberTreeNode));

    readonly COSDictionary node = null;

    Type valueType = null;

    public PDNumberTreeNode(Type valueClass) {
        this.node = new COSDictionary();
        this.valueType = valueClass;
    }

    public PDNumberTreeNode(COSDictionary dict, Type valueClass) {
        this.node = dict;
        this.valueType = valueClass;
    }

    public virtual COSDictionary COSObject => this.node;

    public virtual IList<PDNumberTreeNode> Kids {
        get {
            IList<PDNumberTreeNode> retval = null;
            var kids = this.node.GetCOSArray(COSName.Kids);
            if (kids != null) {
                IList<PDNumberTreeNode> pdObjects = new List<PDNumberTreeNode>(kids.Count);
                for (int i = 0; i < kids.Count; i++) {
                    var @base = kids.GetObject(i);
                    PDNumberTreeNode childNode;
                    if (@base is COSDictionary) {
                        childNode = CreateChildNode((COSDictionary)@base);
                    } else {
                        LOG.LogWarning("Bad child node at position {I}", i);
                        childNode = new PDNumberTreeNode(this.valueType);
                    }
                    pdObjects.Add(childNode);
                }
                retval = new COSArrayList<PDNumberTreeNode>(pdObjects, kids);
            }
            return retval;
        }
    }

    public virtual void SetKids(IEnumerable<PDNumberTreeNode> kids) {
        if (kids != null && !JavaCompat.ListIsEmpty(kids)) {
            var firstKid = JavaCompat.ListGet(kids, 0);
            var lastKid = JavaCompat.ListGet(kids, JavaCompat.CollectionCount(kids) - 1);
            var lowerLimit = firstKid.LowerLimit;
            LowerLimit = lowerLimit;
            var upperLimit = lastKid.UpperLimit;
            UpperLimit = upperLimit;
            this.node.SetItem(COSName.Kids, new COSArray(JavaCompat.ToListValues(kids)));
        } else {
            if (this.node.GetDictionaryObject(COSName.Nums) == null) {
                this.node.SetItem(COSName.Limits, (COSBase)null);
                this.node.SetItem(COSName.Kids, (COSBase)null);
            }
        }
    }

    public virtual object GetValue(int? index) {
        return FindValue(index, new HashSet<COSDictionary>());
    }

    // Kids can name the same node many times, so each is searched once.
    object FindValue(int? index, ISet<COSDictionary> searched) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var numbers = Numbers;
        if (numbers != null) {
            return JavaCompat.MapGet(numbers, index);
        }
        object retval = null;
        var kids = Kids;
        if (kids != null) {
            for (int i = 0; i < kids.Count && retval == null; i++) {
                var childNode = kids[i];
                if (childNode.LowerLimit.Value.CompareTo(index.Value) <= 0
                    && childNode.UpperLimit.Value.CompareTo(index.Value) >= 0
                    && searched.Add(childNode.node)
                ) {
                    retval = childNode.FindValue(index, searched);
                }
            }
        } else {
            LOG.LogWarning("NumberTreeNode does not have \"nums\" nor \"kids\" objects.");
        }
        return retval;
    }

    public virtual IDictionary<int, ICOSObjectable> Numbers {
        get {
            IDictionary<int, ICOSObjectable> indices = null;
            var numbersArray = this.node.GetCOSArray(COSName.Nums);
            if (numbersArray != null) {
                var size = numbersArray.Count;
                indices = JavaCompat.NewJavaDictionary<int, ICOSObjectable>();
                if ((size % 2) != 0) {
                    LOG.LogWarning("Numbers array has odd size: {Size}", size);
                }
                for (int i = 0; i + 1 < size; i += 2) {
                    var @base = numbersArray.GetObject(i);
                    if (@base is not COSInteger) {
                        LOG.LogError(
                            "page labels ignored, index {I} should be a number, but is {Base}",
                            i,
                            @base
                        );
                        return null;
                    }
                    var key = (COSInteger)@base;
                    var cosValue = numbersArray.GetObject(i + 1);
                    indices[key.IntValue] =
                        cosValue == null ? (ICOSObjectable)null : ConvertCOSToPD(cosValue);
                }
                indices = JavaCompat.UnmodifiableMap(
                    JavaCompat.CastDictionary<int, ICOSObjectable>(indices)
                );
            }
            return indices;
        }
        set {
            if (value == null) {
                this.node.SetItem(COSName.Nums, (ICOSObjectable)null);
                this.node.SetItem(COSName.Limits, (ICOSObjectable)null);
            } else {
                IList<int> keys = new List<int>(JavaCompat.MapKeySet(value));
                JavaCompat.SortList(keys);
                var array = new COSArray();
                foreach (var key in keys) {
                    array.Add(COSInteger.Get(key));
                    var obj = JavaCompat.MapGet(value, key);
                    array.Add(obj == null ? (ICOSObjectable)COSNull.Null : obj);
                }
                int? lower = null;
                int? upper = null;
                if (keys.Count > 0) {
                    lower = keys[0];
                    upper = keys[keys.Count - 1];
                }
                UpperLimit = upper;
                LowerLimit = lower;
                this.node.SetItem(COSName.Nums, array);
            }
        }
    }

    protected internal virtual ICOSObjectable ConvertCOSToPD(COSBase @base) {
        try {
            return JavaCompat.ConstructorInvoke<ICOSObjectable>(
                JavaCompat.ClassGetDeclaredConstructor(this.valueType, ((object)@base).GetType()),
                @base
            );
        } catch (TargetInvocationException t)
            when (t.InnerException is { } cause && !ExceptionFilters.CanHandle(cause)) {
            ExceptionDispatchInfo.Capture(t.InnerException).Throw();
            throw;
        } catch (Exception t) when (ExceptionFilters.CanHandle(t)) {
            throw new IOException(
                $"Error while trying to create value in number tree:{t.Message}",
                t
            );
        }
    }

    protected internal virtual PDNumberTreeNode CreateChildNode(COSDictionary dic) {
        return new PDNumberTreeNode(dic, this.valueType);
    }

    public virtual int? UpperLimit {
        get {
            int? retval = null;
            var arr = this.node.GetCOSArray(COSName.Limits);
            if (arr != null && arr.Get(1) != null) {
                retval = arr.GetInt(1);
            }
            return retval;
        }
        private set {
            var arr = this.node.GetCOSArray(COSName.Limits);
            if (arr == null) {
                arr = new COSArray();
                arr.Add((COSBase)null);
                arr.Add((COSBase)null);
                this.node.SetItem(COSName.Limits, arr);
            }
            if (value != null) {
                arr.SetInt(1, value.Value);
            } else {
                arr.Set(1, (COSBase)null);
            }
        }
    }

    public virtual int? LowerLimit {
        get {
            int? retval = null;
            var arr = this.node.GetCOSArray(COSName.Limits);
            if (arr != null && arr.Get(0) != null) {
                retval = arr.GetInt(0);
            }
            return retval;
        }
        private set {
            var arr = this.node.GetCOSArray(COSName.Limits);
            if (arr == null) {
                arr = new COSArray();
                arr.Add((COSBase)null);
                arr.Add((COSBase)null);
                this.node.SetItem(COSName.Limits, arr);
            }
            if (value != null) {
                arr.SetInt(0, value.Value);
            } else {
                arr.Set(0, (COSBase)null);
            }
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
