// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationLink.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Xml;
using System.Xml.XPath;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationLink : FDFAnnotation {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFAnnotationLink));

    public const string Subtype = "Link";

    public FDFAnnotationLink() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationLink(COSDictionary a) : base(a) { }

    public FDFAnnotationLink(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        var xpath = JavaXPathFactory.Instance.NewXPath();
        try {
            var uri = (XmlNodeList)
                xpath.Evaluate("OnActivation/Action/URI", element, JavaXPathConstants.NODESET);
            if (uri.Count > 0) {
                var namedItem = uri.Item(0).Attributes.GetNamedItem("Name");
                if (namedItem != null && namedItem.Value != null) {
                    var actionURI = new PDActionURI();
                    actionURI.URI = namedItem.Value;
                    base.Annot.SetItem(COSName.A, actionURI);
                }
            }
        } catch (XPathException e) {
            LOG.LogDebug(e, "Error while evaluating XPath expression");
        }
    }
}
