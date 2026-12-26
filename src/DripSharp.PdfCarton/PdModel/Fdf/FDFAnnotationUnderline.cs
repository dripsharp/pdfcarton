// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationUnderline.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Xml;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationUnderline : FDFAnnotationTextMarkup {
    public const string Subtype = "Underline";

    public FDFAnnotationUnderline() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationUnderline(COSDictionary a) : base(a) { }

    public FDFAnnotationUnderline(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }
}
