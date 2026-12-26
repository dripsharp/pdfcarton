// Mechanically translated from: org/apache/pdfbox/pdmodel/PDJavascriptNameTreeNode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;

namespace DripSharp.PdfCarton.PdModel;

public class PDJavascriptNameTreeNode : PDNameTreeNode<PDActionJavaScript> {
    public PDJavascriptNameTreeNode() { }

    public PDJavascriptNameTreeNode(COSDictionary dic) : base(dic) { }

    protected internal override PDActionJavaScript ConvertCOSToPD(COSBase @base) {
        if (@base is not COSDictionary) {
            throw new IOException(
                $"Error creating Javascript object, expected a COSDictionary and not {@base}"
            );
        }
        return (PDActionJavaScript)PDActionFactory.CreateAction((COSDictionary)@base);
    }

    protected internal override PDNameTreeNode<PDActionJavaScript> CreateChildNode(COSDictionary dic) {
        return new PDJavascriptNameTreeNode(dic);
    }
}
