// Mechanically translated from: org/apache/pdfbox/pdmodel/PDDestinationNameTreeNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.PdModel;

public class PDDestinationNameTreeNode : PDNameTreeNode<PDPageDestination> {
    public PDDestinationNameTreeNode() { }

    public PDDestinationNameTreeNode(COSDictionary dic) : base(dic) { }

    protected internal override PDPageDestination ConvertCOSToPD(COSBase @base) {
        var destination = @base;
        if (@base is COSDictionary) {
            destination = ((COSDictionary)@base).GetDictionaryObject(COSName.D);
        }
        var dest = PDDestination.Create(destination);
        if (dest is PDPageDestination) {
            return (PDPageDestination)dest;
        }
        return null;
    }

    protected internal override PDNameTreeNode<PDPageDestination> CreateChildNode(COSDictionary dic) {
        return new PDDestinationNameTreeNode(dic);
    }
}
