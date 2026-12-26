// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationStrikeOut.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Xml;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationStrikeOut : FDFAnnotationTextMarkup {
    public const string Subtype = "StrikeOut";

    public FDFAnnotationStrikeOut() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationStrikeOut(COSDictionary a) : base(a) { }

    public FDFAnnotationStrikeOut(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }
}
