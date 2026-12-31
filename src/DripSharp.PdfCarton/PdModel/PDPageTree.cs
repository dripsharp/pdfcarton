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
using System.IO;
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

    public PDPageTree() {
        this.root = new COSDictionary();
        this.root.SetItem(COSName.Type, COSName.Pages);
        this.root.SetItem(COSName.Kids, new COSArray());
        this.root.SetItem(COSName.Count, COSInteger.Zero);
        this.document = null;
    }

    public PDPageTree(COSDictionary root) : this(root, (PDDocument)null) { }

    internal PDPageTree(COSDictionary root, PDDocument document) {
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
        var dict = GetNode(index + 1);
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
            throw new IOException($"Expected 'Page' but found {type}");
        }
    }

    // A damaged page tree is an IOException, where Java throws an IllegalStateException.
    // Each search has its own set, so one that fails leaves nothing behind for the next.
    COSDictionary GetNode(int pageNum) => Get(pageNum, this.root, 0, new HashSet<COSDictionary>());

    COSDictionary Get(
        int pageNum,
        COSDictionary node,
        int encountered,
        ISet<COSDictionary> visited
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (pageNum < 1) {
            throw new ArgumentOutOfRangeException($"Index out of bounds: {pageNum}");
        }
        if (!visited.Add(node)) {
            throw new IOException($"Possible recursion found when searching for page {pageNum}");
        }
        if (IsPageTreeNode(node)) {
            var count = node.GetInt(COSName.Count, 0);
            if (pageNum <= encountered + count) {
                foreach (var kid in GetKids(node)) {
                    if (IsPageTreeNode(kid)) {
                        var kidCount = kid.GetInt(COSName.Count, 0);
                        if (pageNum <= encountered + kidCount) {
                            return Get(pageNum, kid, encountered, visited);
                        } else {
                            encountered += kidCount;
                        }
                    } else {
                        encountered++;
                        if (pageNum == encountered) {
                            return Get(pageNum, kid, encountered, visited);
                        }
                    }
                }
                throw new IOException($"1-based index not found: {pageNum}");
            } else {
                throw new ArgumentOutOfRangeException($"1-based index out of bounds: {pageNum}");
            }
        } else {
            if (encountered == pageNum) {
                return node;
            } else {
                throw new IOException($"1-based index not found: {pageNum}");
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
        if (FindPage(context, this.root) && context.index <= int.MaxValue) {
            return (int)context.index;
        }
        return -1;
    }

    bool FindPage(SearchContext context, COSDictionary node) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var kids = node.GetCOSArray(COSName.Kids);
        if (kids == null) {
            return false;
        }
        // Kids that were searched before do not have the page, but their pages count again. Kids
        // that contain themselves count as none there.
        if (context.searchedKids.TryGetValue(kids, out var pages)) {
            context.Skip(pages);
            return false;
        }
        context.searchedKids.Add(kids, 0);
        var start = context.index;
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
        context.searchedKids[kids] = context.index - start;
        return context.found;
    }

    internal sealed class SearchContext {
        internal readonly COSDictionary searched = null;

        // One more than an int can hold when there are too many pages before this one.
        internal long index = -1;

        // The number of pages under each array of kids.
        internal readonly Dictionary<COSArray, long> searchedKids = new Dictionary<COSArray, long>();

        internal bool found = default;

        internal SearchContext(PDPage page) {
            this.searched = page.COSObject;
        }

        internal void VisitPage(COSDictionary current) {
            Skip(1);
            this.found = this.searched == current;
        }

        internal void Skip(long pages) {
            this.index = Math.Min(this.index + pages, int.MaxValue + 1L);
        }
    }

    public virtual int Count => this.root.GetInt(COSName.Count, 0);

    /// <summary>
    /// The count, or the number of pages that exist if a damaged file claims more than those.
    /// </summary>
    /// <remarks>
    /// This reads the page tree, up to as many pages as the count. The same kids are counted once, however
    /// often the tree has them, so there are never more pages than entries in the arrays of the file.
    /// </remarks>
    internal int CountExistingPages() {
        var claimed = Count;
        var pages = 0;
        var seen = new HashSet<COSArray>();
        var nodes = new Stack<COSDictionary>();
        nodes.Push(this.root);
        while (nodes.Count > 0 && pages < claimed) {
            var kids = nodes.Pop().GetCOSArray(COSName.Kids);
            if (kids == null || !seen.Add(kids)) {
                continue;
            }
            for (var i = 0; i < kids.Count && pages < claimed; i++) {
                var kid = kids.GetObject(i);
                if (kid is COSDictionary node && IsPageTreeNode(node)) {
                    nodes.Push(node);
                } else if (kid is null or COSDictionary) {
                    // A missing page is an empty one, see GetKids.
                    pages++;
                }
            }
        }
        return pages;
    }

    public virtual COSDictionary COSObject => this.root;

    public virtual void Remove(int index) {
        var node = GetNode(index + 1);
        var parent = node.GetCOSDictionary(COSName.Parent, COSName.P);
        if (parent?.GetCOSArray(COSName.Kids) == null) {
            throw new IOException($"The parent of the page at index {index} is missing or has no /Kids");
        }
        Remove(node);
    }

    public virtual void Remove(PDPage page) {
        Remove(page.COSObject);
    }

    void Remove(COSDictionary node) {
        var parent = node.GetCOSDictionary(COSName.Parent, COSName.P);
        var kids = parent.GetCOSArray(COSName.Kids);
        var counts = ChangedCounts(node, parent, -1);
        if (kids.RemoveObject(node)) {
            SetCounts(counts);
        }
    }

    public virtual void Add(PDPage page) {
        var node = page.COSObject;
        // Java sets the parent of the page before it fails.
        var kids = this.root.GetCOSArray(COSName.Kids)
            ?? throw new IOException("The root of the page tree has no /Kids");
        var counts = ChangedCounts(node, this.root, 1);
        node.SetItem(COSName.Parent, this.root);
        kids.Add(node);
        SetCounts(counts);
    }

    public virtual void InsertBefore(PDPage newPage, PDPage nextPage) {
        var nextPageDict = nextPage.COSObject;
        var parentDict = nextPageDict.GetCOSDictionary(COSName.Parent, COSName.P);
        var kids = parentDict.GetCOSArray(COSName.Kids);
        bool found = false;
        for (int i = 0; i < kids.Count; ++i) {
            var pageDict = (COSDictionary)kids.GetObject(i);
            if (pageDict == nextPage.COSObject) {
                var counts = ChangedCounts(newPage.COSObject, parentDict, 1);
                newPage.COSObject.SetItem(COSName.Parent, parentDict);
                kids.Add(i, newPage.COSObject);
                SetCounts(counts);
                found = true;
                break;
            }
        }
        if (!found) {
            throw new ArgumentException("attempted to insert before orphan page");
        }
    }

    public virtual void InsertAfter(PDPage newPage, PDPage prevPage) {
        var prevPageDict = prevPage.COSObject;
        var parentDict = prevPageDict.GetCOSDictionary(COSName.Parent, COSName.P);
        var kids = parentDict.GetCOSArray(COSName.Kids);
        bool found = false;
        for (int i = 0; i < kids.Count; ++i) {
            var pageDict = (COSDictionary)kids.GetObject(i);
            if (pageDict == prevPage.COSObject) {
                var counts = ChangedCounts(newPage.COSObject, parentDict, 1);
                newPage.COSObject.SetItem(COSName.Parent, parentDict);
                kids.Add(i + 1, newPage.COSObject);
                SetCounts(counts);
                found = true;
                break;
            }
        }
        if (!found) {
            throw new ArgumentException("attempted to insert before orphan page");
        }
    }

    /// <summary>
    /// The new count of each node above the page, once for each, also if they are a cycle.
    /// </summary>
    /// <remarks>
    /// Reading the nodes can fail, so this comes before any change to the tree or the page. Otherwise
    /// some of the counts would be changed and others not.
    /// </remarks>
    static List<(COSDictionary Node, int Count)> ChangedCounts(
        COSDictionary page,
        COSDictionary parent,
        int change
    ) {
        var counts = new List<(COSDictionary Node, int Count)>();
        var seen = new HashSet<COSDictionary> { page };
        var node = parent;
        while (node != null && seen.Add(node)) {
            if (node is UnmodifiableCOSDictionary) {
                throw new NotSupportedException("A node of the page tree cannot be changed.");
            }
            counts.Add((node, node.GetInt(COSName.Count) + change));
            node = node.GetCOSDictionary(COSName.Parent, COSName.P);
        }
        return counts;
    }

    static void SetCounts(List<(COSDictionary Node, int Count)> counts) {
        foreach (var (node, count) in counts) {
            node.SetInt(COSName.Count, count);
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;

    IEnumerator<PDPage> IEnumerable<PDPage>.GetEnumerator() {
        return JavaCompat.AsEnumerator(Iterator());
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return ((IEnumerable<PDPage>)this).GetEnumerator();
    }
}
