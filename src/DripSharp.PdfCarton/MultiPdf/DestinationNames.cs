// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.MultiPdf;

/// <summary>
/// The named destinations of a document that does not change meanwhile. Each array of the name tree
/// is read once, and not for every name that is looked up. Nodes can share an array, so what was
/// read is kept per array and not per node.
/// </summary>
sealed class DestinationNames : PDDestinationNameTreeNode {
    readonly Dictionary<COSArray, IDictionary<string, PDPageDestination>> names;
    readonly Dictionary<COSArray, IList<PDNameTreeNode<PDPageDestination>>> kids;

    (string? Lower, string? Upper)? limits;

    internal DestinationNames(COSDictionary root) : this(root, [], []) { }

    DestinationNames(
        COSDictionary node,
        Dictionary<COSArray, IDictionary<string, PDPageDestination>> names,
        Dictionary<COSArray, IList<PDNameTreeNode<PDPageDestination>>> kids
    )
        : base(node) {
        this.names = names;
        this.kids = kids;
    }

    public override IDictionary<string, PDPageDestination>? Names {
        get {
            var array = COSObject.GetCOSArray(COSName.Names);
            if (array == null) {
                return null;
            }
            if (!this.names.TryGetValue(array, out var read)) {
                this.names[array] = read = base.Names;
            }
            return read;
        }
    }

    public override IList<PDNameTreeNode<PDPageDestination>>? Kids {
        get {
            var array = COSObject.GetCOSArray(COSName.Kids);
            if (array == null) {
                return null;
            }
            if (!this.kids.TryGetValue(array, out var read)) {
                this.kids[array] = read = base.Kids;
            }
            return read;
        }
    }

    public override string? LowerLimit => Limits.Lower;

    public override string? UpperLimit => Limits.Upper;

    (string? Lower, string? Upper) Limits => this.limits ??= (base.LowerLimit, base.UpperLimit);

    protected internal override PDNameTreeNode<PDPageDestination> CreateChildNode(COSDictionary dic) =>
        new DestinationNames(dic, this.names, this.kids);
}
