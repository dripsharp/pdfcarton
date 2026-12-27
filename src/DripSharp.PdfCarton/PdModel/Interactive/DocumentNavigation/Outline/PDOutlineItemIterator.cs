// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/outline/PDOutlineItemIterator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

class PDOutlineItemIterator : IJavaIterator<PDOutlineItem> {
    PDOutlineItem currentItem = null;

    readonly PDOutlineItem startingItem = null;

    readonly ISet<COSDictionary> visited = new HashSet<COSDictionary>();

    internal PDOutlineItemIterator(PDOutlineItem startingItem) {
        this.startingItem = startingItem;
    }

    public virtual bool HasNext {
        get {
            if (this.startingItem == null) {
                return false;
            }
            if (this.currentItem == null) {
                return true;
            }
            var sibling = this.currentItem.NextSibling;
            return sibling != null && !this.visited.Contains(sibling.COSObject);
        }
    }

    public virtual PDOutlineItem Next() {
        if (!HasNext) {
            throw new InvalidOperationException();
        }
        if (this.currentItem == null) {
            this.currentItem = this.startingItem;
        } else {
            this.currentItem = this.currentItem.NextSibling;
        }
        this.visited.Add(this.currentItem.COSObject);
        return this.currentItem;
    }

    public virtual void Remove() {
        throw new NotSupportedException();
    }
}
