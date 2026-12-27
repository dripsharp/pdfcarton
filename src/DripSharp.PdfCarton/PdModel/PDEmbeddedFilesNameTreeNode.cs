// Mechanically translated from: org/apache/pdfbox/pdmodel/PDEmbeddedFilesNameTreeNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;

namespace DripSharp.PdfCarton.PdModel;

public class PDEmbeddedFilesNameTreeNode : PDNameTreeNode<PDComplexFileSpecification> {
    public PDEmbeddedFilesNameTreeNode() { }

    public PDEmbeddedFilesNameTreeNode(COSDictionary dic) : base(dic) { }

    protected internal override PDComplexFileSpecification ConvertCOSToPD(COSBase @base) {
        if (@base != null && @base is not COSDictionary) {
            throw new IOException($"dictionary expected here, but got {@base}");
        }
        return new PDComplexFileSpecification((COSDictionary)@base);
    }

    protected internal override PDNameTreeNode<PDComplexFileSpecification> CreateChildNode(
        COSDictionary dic
    ) {
        return new PDEmbeddedFilesNameTreeNode(dic);
    }
}
