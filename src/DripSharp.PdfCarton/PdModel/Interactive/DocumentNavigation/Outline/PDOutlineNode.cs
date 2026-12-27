// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/outline/PDOutlineNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public abstract class PDOutlineNode : PDDictionaryWrapper {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDOutlineNode));

    public PDOutlineNode() { }

    public PDOutlineNode(COSDictionary dict) : base(dict) { }

    internal virtual PDOutlineNode Parent {
        get {
            var parent = COSObject.GetCOSDictionary(COSName.Parent);
            if (parent != null) {
                if (COSName.Outlines.Equals(parent.GetCOSName(COSName.Type))) {
                    return new PDDocumentOutline(parent);
                }
                return new PDOutlineItem(parent);
            }
            return null;
        }
        set => COSObject.SetItem(COSName.Parent, value);
    }

    public virtual void AddLast(PDOutlineItem newChild) {
        RequireSingleNode(newChild);
        Append(newChild);
        UpdateParentOpenCountForAddedChild(newChild);
    }

    public virtual void AddFirst(PDOutlineItem newChild) {
        RequireSingleNode(newChild);
        Prepend(newChild);
        UpdateParentOpenCountForAddedChild(newChild);
    }

    internal virtual void RequireSingleNode(PDOutlineItem node) {
        if (node.NextSibling != null || node.PreviousSibling != null) {
            throw new ArgumentException("A single node with no siblings is required");
        }
    }

    void Append(PDOutlineItem newChild) {
        newChild.Parent = this;
        if (!HasChildren) {
            SetFirstChild(newChild);
        } else {
            var previousLastChild = LastChild;
            previousLastChild.SetNextSibling(newChild);
            newChild.SetPreviousSibling(previousLastChild);
        }
        SetLastChild(newChild);
    }

    void Prepend(PDOutlineItem newChild) {
        newChild.Parent = this;
        if (!HasChildren) {
            SetLastChild(newChild);
        } else {
            var previousFirstChild = FirstChild;
            newChild.SetNextSibling(previousFirstChild);
            previousFirstChild.SetPreviousSibling(newChild);
        }
        SetFirstChild(newChild);
    }

    internal virtual void UpdateParentOpenCountForAddedChild(PDOutlineItem newChild) {
        int delta = 1;
        if (newChild.IsNodeOpen) {
            delta += newChild.OpenCount;
        }
        newChild.UpdateParentOpenCount(delta);
    }

    public virtual bool HasChildren => COSObject.GetCOSDictionary(COSName.First) != null;

    internal virtual PDOutlineItem GetOutlineItem(COSName name) {
        var outline = COSObject.GetCOSDictionary(name);
        return outline != null ? new PDOutlineItem(outline) : (PDOutlineItem)null;
    }

    public virtual PDOutlineItem FirstChild => GetOutlineItem(COSName.First);

    internal virtual void SetFirstChild(PDOutlineNode outlineNode) {
        COSObject.SetItem(COSName.First, outlineNode);
    }

    public virtual PDOutlineItem LastChild => GetOutlineItem(COSName.Last);

    internal virtual void SetLastChild(PDOutlineNode outlineNode) {
        COSObject.SetItem(COSName.Last, outlineNode);
    }

    public virtual int OpenCount {
        get => COSObject.GetInt(COSName.Count, 0);
        internal set => COSObject.SetInt(COSName.Count, value);
    }

    public virtual void OpenNode() {
        if (!IsNodeOpen) {
            SwitchNodeCount();
        }
    }

    public virtual void CloseNode() {
        if (IsNodeOpen) {
            SwitchNodeCount();
        }
    }

    void SwitchNodeCount() {
        var openCount = OpenCount;
        OpenCount = -openCount;
        UpdateParentOpenCount(-openCount);
    }

    public virtual bool IsNodeOpen => OpenCount > 0;

    internal virtual void UpdateParentOpenCount(int delta) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var parent = Parent;
        if (parent != null) {
            if (COSObject == parent.COSObject) {
                LOG.LogWarning("Outline parent points to itself");
                return;
            }
            if (parent.IsNodeOpen) {
                parent.OpenCount = parent.OpenCount + delta;
                parent.UpdateParentOpenCount(delta);
            } else {
                parent.OpenCount = parent.OpenCount - delta;
            }
        }
    }

    public virtual IEnumerable<PDOutlineItem> Children() {
        return new JavaIterableAdapter<PDOutlineItem>(() => new PDOutlineItemIterator(FirstChild));
    }
}
