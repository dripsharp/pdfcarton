// Mechanically translated from: org/apache/pdfbox/pdmodel/PDStructureElementNameTreeNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

namespace DripSharp.PdfCarton.PdModel;

public class PDStructureElementNameTreeNode : PDNameTreeNode<PDStructureElement> {
    public PDStructureElementNameTreeNode() { }

    public PDStructureElementNameTreeNode(COSDictionary dic) : base(dic) { }

    protected internal override PDStructureElement ConvertCOSToPD(COSBase @base) {
        if (@base != null && @base is not COSDictionary) {
            throw new IOException($"dictionary expected here, but got {@base}");
        }
        return new PDStructureElement((COSDictionary)@base);
    }

    protected internal override PDNameTreeNode<PDStructureElement> CreateChildNode(COSDictionary dic) {
        return new PDStructureElementNameTreeNode(dic);
    }
}
