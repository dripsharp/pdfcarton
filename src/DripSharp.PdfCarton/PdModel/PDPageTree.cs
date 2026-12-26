// Mechanically translated from: org/apache/pdfbox/pdmodel/PDPageTree.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel;

public class PDPageTree : IEnumerable<PDPage>, ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDPageTree));

    readonly COSDictionary root = null;

    readonly PDDocument document = null;

    readonly ISet<COSDictionary> pageSet;

    public PDPageTree() {
        this.pageSet = new HashSet<COSDictionary>();

        this.root = new COSDictionary();
        this.root.SetItem(COSName.Type, COSName.Pages);
        this.root.SetItem(COSName.Kids, new COSArray());
        this.root.SetItem(COSName.Count, COSInteger.Zero);
        this.document = null;
    }

    public PDPageTree(COSDictionary root) : this(root, (PDDocument)null) { }

    internal PDPageTree(COSDictionary root, PDDocument document) {
        this.pageSet = new HashSet<COSDictionary>();

        if (root == null) {
            throw new ArgumentException("page tree root cannot be null");
        }
        if (COSName.Page.Equals(root.GetCOSName(COSName.Type))) {
            var kids = new COSArray();
            kids.Add(root);
            this.root = new COSDictionary();
            this.root.SetItem(COSName.Kids, kids);
            this.root.SetInt(COSName.Count, 1);
        } else {
            this.root = root;
        }
        this.document = document;
    }

    public static COSBase GetInheritableAttribute(COSDictionary node, COSName key) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        return GetInheritableAttribute(node, key, new HashSet<COSDictionary>());
    }

    static COSBase GetInheritableAttribute(
        COSDictionary node,
        COSName key,
        ISet<COSDictionary> visited
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (visited.Contains(node)) {
            return null;
        }
        visited.Add(node);
        var value = node.GetDictionaryObject(key);
        if (value != null) {
            return value;
        }
        var parent = node.GetCOSDictionary(COSName.Parent, COSName.P);
        if (parent != null && COSName.Pages.Equals(parent.GetCOSName(COSName.Type))) {
            return GetInheritableAttribute(parent, key, visited);
        }
        return null;
    }

    internal virtual IJavaIterator<PDPage> Iterator() {
        // A file with more pages than allowed is refused when it is loaded, unless its count was too
        // low. Pages added since then are in the count.
        return new PageIterator(this.root, this, Math.Max(PdfCartonSettings.AllowedPages, Count));
    }

    /// <summary>Throws when a file that was just read has more pages than allowed.</summary>
    internal void CheckNumberOfPages() {
        var allowed = PdfCartonSettings.AllowedPages;
        if (Count > allowed) {
            // Damaged files can claim millions of pages that they do not have.
            _ = new PageIterator(this.root, this, allowed);
        }
    }

    IEnumerable<COSDictionary> GetKids(COSDictionary node) {
        var kids = node.GetCOSArray(COSName.Kids);
        if (kids == null) {
            yield break;
        }
        var size = kids.Count;
        for (int i = 0; i < size; i++) {
            var @base = kids.GetObject(i);
            if (@base is COSDictionary) {
                yield return (COSDictionary)@base;
            } else {
                if (@base == null) {
                    LOG.LogWarning("replaced null entry with an empty page");
                    var emptyPage = new COSDictionary();
                    emptyPage.SetItem(COSName.Type, COSName.Page);
                    kids.Set(i, emptyPage);
                    yield return emptyPage;
                } else {
                    LOG.LogWarning(
                        "COSDictionary expected, but got {Name}",
                        ((object)@base).GetType().Name
                    );
                }
            }
        }
    }

    internal sealed class PageIterator : IJavaIterator<PDPage> {
        internal readonly JavaDeque<COSDictionary> queue = new JavaDeque<COSDictionary>();

        internal ISet<COSDictionary> set = new HashSet<COSDictionary>();

        readonly long allowed;

        internal PageIterator(COSDictionary node, PDPageTree outer, long allowed) {
            this.outer = outer;
            this.allowed = allowed;

            EnqueueKids(node);
            this.set = null;
        }

        internal void EnqueueKids(COSDictionary node) {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            if (this.outer.IsPageTreeNode(node)) {
                foreach (var kid in this.outer.GetKids(node)) {
                    if (this.set.Contains(kid)) {
                        LOG.LogError("This page tree node has already been visited");
                        continue;
                    } else {
                        if (kid.ContainsKey(COSName.Kids)) {
                            this.set.Add(kid);
                        }
                    }
                    EnqueueKids(kid);
                }
            } else {
                if (node != null && COSName.Page.Equals(node.GetCOSName(COSName.Type))) {
                    if (this.queue.Count >= this.allowed) {
                        throw PdfCartonSettings.TooManyPages();
                    }
                    this.queue.Add(node);
                } else {
                    LOG.LogError(
                        "Page skipped due to an invalid or missing type {Value}",
                        node == null ? (object)"(null)" : (object)node.GetCOSName(COSName.Type)
                    );
                }
            }
        }

        public bool HasNext => this.queue.Count > 0;

        public PDPage Next() {
            if (!HasNext) {
                throw new InvalidOperationException();
            }
            var next = this.queue.Poll();
            SanitizeType(next);
            IResourceCache resourceCache = this.outer.document != null
                ? this.outer.document.ResourceCache
                : (IResourceCache)null;
            return new PDPage(next, resourceCache);
        }

        public void Remove() {
            throw new NotSupportedException();
        }

        readonly PDPageTree outer;
    }

    public virtual PDPage Get(int index) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var dict = Get(index + 1, this.root, 0);
        SanitizeType(dict);
        IResourceCache resourceCache =
            this.document != null ? this.document.ResourceCache : (IResourceCache)null;
        return new PDPage(dict, resourceCache);
    }

    static void SanitizeType(COSDictionary dictionary) {
        var type = dictionary.GetCOSName(COSName.Type);
        if (type == null) {
            dictionary.SetItem(COSName.Type, COSName.Page);
            return;
        }
        if (!COSName.Page.Equals(type)) {
            throw new InvalidOperationException($"Expected 'Page' but found {type}");
        }
    }

    COSDictionary Get(int pageNum, COSDictionary node, int encountered) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (pageNum < 1) {
            throw new ArgumentOutOfRangeException($"Index out of bounds: {pageNum}");
        }
        if (this.pageSet.Contains(node)) {
            this.pageSet.Clear();
            throw new InvalidOperationException(
                $"Possible recursion found when searching for page {pageNum}"
            );
        } else {
            this.pageSet.Add(node);
        }
        if (IsPageTreeNode(node)) {
            var count = node.GetInt(COSName.Count, 0);
            if (pageNum <= encountered + count) {
                foreach (var kid in GetKids(node)) {
                    if (IsPageTreeNode(kid)) {
                        var kidCount = kid.GetInt(COSName.Count, 0);
                        if (pageNum <= encountered + kidCount) {
                            return Get(pageNum, kid, encountered);
                        } else {
                            encountered += kidCount;
                        }
                    } else {
                        encountered++;
                        if (pageNum == encountered) {
                            return Get(pageNum, kid, encountered);
                        }
                    }
                }
                throw new InvalidOperationException($"1-based index not found: {pageNum}");
            } else {
                throw new ArgumentOutOfRangeException($"1-based index out of bounds: {pageNum}");
            }
        } else {
            if (encountered == pageNum) {
                this.pageSet.Clear();
                return node;
            } else {
                throw new InvalidOperationException($"1-based index not found: {pageNum}");
            }
        }
    }

    bool IsPageTreeNode(COSDictionary node) {
        return node != null
            && (COSName.Pages.Equals(node.GetCOSName(COSName.Type))
                || node.ContainsKey(COSName.Kids)
            );
    }

    public virtual int IndexOf(PDPage page) {
        var context = new SearchContext(page);
        if (FindPage(context, this.root)) {
            return context.index;
        }
        return -1;
    }

    bool FindPage(SearchContext context, COSDictionary node) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        foreach (var kid in GetKids(node)) {
            if (context.found) {
                break;
            }
            if (IsPageTreeNode(kid)) {
                FindPage(context, kid);
            } else {
                context.VisitPage(kid);
            }
        }
        return context.found;
    }

    internal sealed class SearchContext {
        internal readonly COSDictionary searched = null;

        internal int index = -1;

        internal bool found = default;

        internal SearchContext(PDPage page) {
            this.searched = page.COSObject;
        }

        internal void VisitPage(COSDictionary current) {
            this.index++;
            this.found = this.searched == current;
        }
    }

    public virtual int Count => this.root.GetInt(COSName.Count, 0);

    public virtual COSDictionary COSObject => this.root;

    public virtual void Remove(int index) {
        var node = Get(index + 1, this.root, 0);
        Remove(node);
    }

    public virtual void Remove(PDPage page) {
        Remove(page.COSObject);
    }

    void Remove(COSDictionary node) {
        var parent = node.GetCOSDictionary(COSName.Parent, COSName.P);
        var kids = parent.GetCOSArray(COSName.Kids);
        if (kids.RemoveObject(node)) {
            do {
                node = node.GetCOSDictionary(COSName.Parent, COSName.P);
                if (node != null) {
                    node.SetInt(COSName.Count, node.GetInt(COSName.Count) - 1);
                }
            } while (node != null);
        }
    }

    public virtual void Add(PDPage page) {
        var node = page.COSObject;
        node.SetItem(COSName.Parent, this.root);
        var kids = this.root.GetCOSArray(COSName.Kids);
        kids.Add(node);
        do {
            node = node.GetCOSDictionary(COSName.Parent, COSName.P);
            if (node != null) {
                node.SetInt(COSName.Count, node.GetInt(COSName.Count) + 1);
            }
        } while (node != null);
    }

    public virtual void InsertBefore(PDPage newPage, PDPage nextPage) {
        var nextPageDict = nextPage.COSObject;
        var parentDict = nextPageDict.GetCOSDictionary(COSName.Parent, COSName.P);
        var kids = parentDict.GetCOSArray(COSName.Kids);
        bool found = false;
        for (int i = 0; i < kids.Count; ++i) {
            var pageDict = (COSDictionary)kids.GetObject(i);
            if (pageDict == nextPage.COSObject) {
                kids.Add(i, newPage.COSObject);
                newPage.COSObject.SetItem(COSName.Parent, parentDict);
                found = true;
                break;
            }
        }
        if (!found) {
            throw new ArgumentException("attempted to insert before orphan page");
        }
        IncreaseParents(parentDict);
    }

    public virtual void InsertAfter(PDPage newPage, PDPage prevPage) {
        var prevPageDict = prevPage.COSObject;
        var parentDict = prevPageDict.GetCOSDictionary(COSName.Parent, COSName.P);
        var kids = parentDict.GetCOSArray(COSName.Kids);
        bool found = false;
        for (int i = 0; i < kids.Count; ++i) {
            var pageDict = (COSDictionary)kids.GetObject(i);
            if (pageDict == prevPage.COSObject) {
                kids.Add(i + 1, newPage.COSObject);
                newPage.COSObject.SetItem(COSName.Parent, parentDict);
                found = true;
                break;
            }
        }
        if (!found) {
            throw new ArgumentException("attempted to insert before orphan page");
        }
        IncreaseParents(parentDict);
    }

    void IncreaseParents(COSDictionary parentDict) {
        do {
            var cnt = parentDict.GetInt(COSName.Count);
            parentDict.SetInt(COSName.Count, cnt + 1);
            parentDict = parentDict.GetCOSDictionary(COSName.Parent, COSName.P);
        } while (parentDict != null);
    }

    COSBase ICOSObjectable.COSObject => COSObject;

    IEnumerator<PDPage> IEnumerable<PDPage>.GetEnumerator() {
        return JavaCompat.AsEnumerator(Iterator());
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return ((IEnumerable<PDPage>)this).GetEnumerator();
    }
}
