// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDNameTreeNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Common;

public abstract class PDNameTreeNode<T> : ICOSObjectable
    where T : ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDNameTreeNode<>));

    readonly COSDictionary node = null;

    PDNameTreeNode<T> parent = null;

    protected internal PDNameTreeNode() {
        this.node = new COSDictionary();
    }

    protected internal PDNameTreeNode(COSDictionary dict) {
        this.node = dict;
    }

    public virtual COSDictionary COSObject => this.node;

    public virtual PDNameTreeNode<T> Parent {
        get => this.parent;
        set {
            this.parent = value;
            CalculateLimits();
        }
    }

    public virtual bool IsRootNode => this.parent == null;

    public virtual IList<PDNameTreeNode<T>> Kids {
        get {
            IList<PDNameTreeNode<T>> retval = null;
            var kids = this.node.GetCOSArray(COSName.Kids);
            if (kids != null) {
                IList<PDNameTreeNode<T>> pdObjects = new List<PDNameTreeNode<T>>(kids.Count);
                for (int i = 0; i < kids.Count; i++) {
                    var @base = kids.GetObject(i);
                    PDNameTreeNode<T> childNode;
                    if (@base is COSDictionary) {
                        childNode = CreateChildNode((COSDictionary)@base);
                    } else {
                        PDNameTreeNode<ICOSObjectable>.LOG.LogWarning(
                            "Bad child node at position {I}",
                            i
                        );
                        childNode = CreateChildNode(new COSDictionary());
                    }
                    pdObjects.Add(childNode);
                }
                retval = new COSArrayList<PDNameTreeNode<T>>(pdObjects, kids);
            }
            return retval;
        }
    }

    public virtual void SetKids(IEnumerable<PDNameTreeNode<T>> kids) {
        if (kids != null && !JavaCompat.ListIsEmpty(kids)) {
            JavaCompat.ForEach(kids, (kidsNode) => kidsNode.Parent = this);
            this.node.SetItem(COSName.Kids, new COSArray(JavaCompat.ToListValues(kids)));
            if (IsRootNode) {
                this.node.SetItem(COSName.Names, (COSBase)null);
            }
        } else {
            this.node.SetItem(COSName.Kids, (COSBase)null);
            this.node.SetItem(COSName.Limits, (COSBase)null);
        }
        CalculateLimits();
    }

    void CalculateLimits() {
        if (IsRootNode) {
            this.node.SetItem(COSName.Limits, (COSBase)null);
        } else {
            var kids = Kids;
            if (kids != null && kids.Count > 0) {
                var firstKid = kids[0];
                var lastKid = kids[kids.Count - 1];
                var lowerLimit = firstKid.LowerLimit;
                LowerLimit = lowerLimit;
                var upperLimit = lastKid.UpperLimit;
                UpperLimit = upperLimit;
            } else {
                try {
                    var names = Names;
                    if (names != null && names.Count > 0) {
                        var strings = JavaCompat.MapKeySet(names);
                        var keys = JavaCompat.CollectionToArray(strings, new string[strings.Count]);
                        var lowerLimit = keys[0];
                        LowerLimit = lowerLimit;
                        var upperLimit = keys[keys.Length - 1];
                        UpperLimit = upperLimit;
                    } else {
                        this.node.SetItem(COSName.Limits, (COSBase)null);
                    }
                } catch (IOException exception) {
                    this.node.SetItem(COSName.Limits, (COSBase)null);
                    PDNameTreeNode<ICOSObjectable>.LOG.LogError(
                        exception,
                        "Error while calculating the Limits of a PageNameTreeNode:"
                    );
                }
            }
        }
    }

    public virtual T GetValue(string name) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var names = Names;
        if (names != null) {
            return JavaCompat.MapGet(names, name);
        }
        var kids = Kids;
        if (kids != null) {
            for (int i = 0; i < kids.Count; i++) {
                var childNode = kids[i];
                var upperLimit = childNode.UpperLimit;
                var lowerLimit = childNode.LowerLimit;
                if (upperLimit == null
                    || lowerLimit == null
                    || JavaCompat.StringCompareTo(upperLimit, lowerLimit) < 0
                    || (JavaCompat.StringCompareTo(lowerLimit, name) <= 0
                        && JavaCompat.StringCompareTo(upperLimit, name) >= 0
                    )
                ) {
                    return childNode.GetValue(name);
                }
            }
        } else {
            PDNameTreeNode<ICOSObjectable>.LOG.LogWarning(
                "NameTreeNode does not have \"names\" nor \"kids\" objects."
            );
        }
        return default;
    }

    public virtual IDictionary<string, T> Names {
        get {
            var namesArray = this.node.GetCOSArray(COSName.Names);
            if (namesArray != null) {
                var size = namesArray.Count;
                IDictionary<string, T> names = new JavaLinkedHashMap<string, T>(size);
                if ((namesArray.Count % 2) != 0) {
                    PDNameTreeNode<ICOSObjectable>.LOG.LogWarning(
                        "Names array has odd size: {Size}",
                        size
                    );
                }
                for (int i = 0; i + 1 < size; i += 2) {
                    var @base = namesArray.GetObject(i);
                    if (@base is not COSString) {
                        throw new IOException($"Expected string, found {@base} in name tree at index {i}");
                    }
                    var key = (COSString)@base;
                    var cosValue = namesArray.GetObject(i + 1);
                    names[key.String] = ConvertCOSToPD(cosValue);
                }
                return JavaCompat.UnmodifiableMap(JavaCompat.CastDictionary<string, T>(names));
            } else {
                return null;
            }
        }
        set {
            if (value == null) {
                this.node.SetItem(COSName.Names, (ICOSObjectable)null);
                this.node.SetItem(COSName.Limits, (ICOSObjectable)null);
            } else {
                var array = new COSArray();
                IList<string> keys = new List<string>(JavaCompat.MapKeySet(value));
                JavaCompat.SortList(keys);
                foreach (var key in keys) {
                    array.Add(new COSString(key));
                    array.Add(JavaCompat.MapGet(value, key));
                }
                this.node.SetItem(COSName.Names, array);
                CalculateLimits();
            }
        }
    }

    protected internal abstract T ConvertCOSToPD(COSBase @base);

    protected internal abstract PDNameTreeNode<T> CreateChildNode(COSDictionary dic);

    public virtual string UpperLimit {
        get {
            string retval = null;
            var arr = this.node.GetCOSArray(COSName.Limits);
            if (arr != null) {
                retval = arr.GetString(1);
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
            arr.SetString(1, value);
        }
    }

    public virtual string LowerLimit {
        get {
            string retval = null;
            var arr = this.node.GetCOSArray(COSName.Limits);
            if (arr != null) {
                retval = arr.GetString(0);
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
            arr.SetString(0, value);
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
