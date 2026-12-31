// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable
using System.Collections.Generic;
using System.Linq;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.MultiPdf;

/// <summary>
/// Which kids of a structure tree the splitter has to look at for some of the pages, so that it
/// does not walk the whole tree for every part. The kids it leaves out are those that
/// <see cref="Splitter.KCloner"/> would drop. It may be given some that are dropped after all.
/// </summary>
sealed class StructureTreeIndex {
    /// <summary>A place in an array, or the /K entry of a dictionary, which is its place 0.</summary>
    readonly record struct Place(COSBase Container, int Position);

    /// <summary>Places that lead to something to keep.</summary>
    internal sealed class Selection {
        internal readonly Dictionary<COSBase, List<int>> Places = [];
        internal readonly HashSet<COSBase> Marked = [];

        internal void Add(COSBase container, int position) {
            if (!this.Places.TryGetValue(container, out var positions)) {
                this.Places[container] = positions = [];
            }
            positions.Add(position);
        }
    }

    readonly Dictionary<COSBase, List<Place>> placesOf = [];
    readonly Dictionary<COSDictionary, List<COSDictionary>> elementsOfPage = [];
    readonly Dictionary<COSArray, bool> arraysWithMCIDs = [];

    // Without their page, these are dropped along with all that is in them.
    readonly HashSet<COSBase> needTheirPage = [];

    // Kept in every part, such as marked content that names no page.
    readonly Selection always = new();

    // Kept in every part where an element further up has its page.
    readonly Selection belowPage = new();

    /// <param name="root">The structure tree root.</param>
    /// <param name="pages">The source pages that are in any of the parts.</param>
    internal StructureTreeIndex(COSDictionary root, HashSet<COSDictionary> pages) {
        var kept = new List<COSBase>();
        var keptBelowPage = new List<COSBase>();
        var keptInElementWithPage = new List<COSBase>();
        var seen = new HashSet<COSBase> { root };
        // Not recursive: only the parts of the tree that are cloned have to fit on the stack.
        var rest = new Stack<COSBase>();
        rest.Push(root);

        // Returns whether it is a value that is copied as it is.
        bool AddKid(COSBase container, int position, COSBase? kid) {
            if (kid is COSArray or COSDictionary) {
                if (!this.placesOf.TryGetValue(kid, out var places)) {
                    this.placesOf[kid] = places = [];
                }
                places.Add(new Place(container, position));
                if (seen.Add(kid)) {
                    rest.Push(kid);
                }
                return false;
            }
            if (kid is null) {
                return false;
            }
            this.always.Add(container, position);
            this.belowPage.Add(container, position);
            return true;
        }

        while (rest.Count > 0) {
            var node = rest.Pop();
            if (node is COSArray array) {
                var hasValue = false;
                for (var i = 0; i < array.Count; i++) {
                    var item = array.Get(i);
                    hasValue |=
                        AddKid(array, i, item is COSObject indirect ? indirect.GetObject() : item);
                }
                if (hasValue) {
                    kept.Add(array);
                }
                continue;
            }

            var element = (COSDictionary)node;
            var page = element.GetCOSDictionary(COSName.Pg);
            var type = element.GetCOSName(COSName.Type);
            var kid = element.GetDictionaryObject(COSName.K);
            var isReference = COSName.Mcr.Equals(type) || COSName.Objr.Equals(type);
            var needsItsPage = isReference || (page != null && HasMCIDs(kid));
            if (needsItsPage) {
                this.needTheirPage.Add(element);
            }
            if (page != null) {
                if (pages.Contains(page)) {
                    if (!this.elementsOfPage.TryGetValue(page, out var elements)) {
                        this.elementsOfPage[page] = elements = [];
                    }
                    elements.Add(element);
                } else if (needsItsPage) {
                    continue;
                }
            } else if (isReference) {
                keptInElementWithPage.Add(element);
            }
            var isValue = AddKid(element, 0, kid);
            if (!needsItsPage) {
                if (isValue) {
                    kept.Add(element);
                } else if (kid == null) {
                    keptBelowPage.Add(element);
                }
            }
        }

        foreach (var node in kept) {
            Mark(this.always, node);
            Mark(this.belowPage, node);
        }
        foreach (var node in keptBelowPage) {
            Mark(this.belowPage, node);
        }
        // Last, because these do not mark all that is above them.
        foreach (var node in keptInElementWithPage) {
            Mark(this.belowPage, node, upToElement: true);
        }
        foreach (var positions in this.always.Places.Values.Concat(this.belowPage.Places.Values)) {
            positions.Sort();
        }
    }

    /// <summary>
    /// What to look at for a part with these source pages. The parent tree entries it uses count too:
    /// they can name elements that are cloned without being kept.
    /// </summary>
    internal Selection Select(
        IEnumerable<COSDictionary> pages,
        IEnumerable<COSBase> parentTreeEntries
    ) {
        var selection = new Selection();
        foreach (var page in pages) {
            if (this.elementsOfPage.TryGetValue(page, out var elements)) {
                foreach (var element in elements) {
                    Mark(selection, element);
                }
            }
        }
        foreach (var entry in parentTreeEntries) {
            Mark(selection, entry);
        }
        return selection;
    }

    /// <summary>The places to look at in an array, or place 0 for the /K entry of a dictionary, in order.</summary>
    internal IReadOnlyList<int> Positions(
        COSBase container,
        Selection selection,
        bool isBelowPage
    ) {
        (isBelowPage ? this.belowPage : this.always).Places.TryGetValue(container, out var shared);
        if (!selection.Places.TryGetValue(container, out var own)) {
            return shared ?? (IReadOnlyList<int>)[];
        }
        var all = shared == null ? own : own.Union(shared);
        return [.. all.OrderBy(position => position)];
    }

    /// <summary>Whether a /K entry is or has a marked-content identifier.</summary>
    internal bool HasMCIDs(COSBase? kid) {
        if (kid is not COSArray array) {
            return kid is COSInteger;
        }
        if (!this.arraysWithMCIDs.TryGetValue(array, out var has)) {
            for (var i = 0; i < array.Count && !has; i++) {
                has = array.GetObject(i) is COSInteger;
            }
            this.arraysWithMCIDs[array] = has;
        }
        return has;
    }

    void Mark(Selection selection, COSBase node, bool upToElement = false) {
        if (!selection.Marked.Add(node)) {
            return;
        }
        var rest = new Stack<COSBase>();
        rest.Push(node);
        while (rest.Count > 0) {
            if (!this.placesOf.TryGetValue(rest.Pop(), out var places)) {
                continue;
            }
            foreach (var (container, position) in places) {
                selection.Add(container, position);
                if (!this.needTheirPage.Contains(container)
                    && !(upToElement && container is COSDictionary)
                    && selection.Marked.Add(container)
                ) {
                    rest.Push(container);
                }
            }
        }
    }
}
