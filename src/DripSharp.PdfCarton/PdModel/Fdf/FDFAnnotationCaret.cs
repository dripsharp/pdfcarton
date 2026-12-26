// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationCaret.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationCaret : FDFAnnotation {
    public const string Subtype = "Caret";

    public FDFAnnotationCaret() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationCaret(COSDictionary a) : base(a) { }

    public FDFAnnotationCaret(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        InitFringe(element);
        var symbol = element.GetAttribute("symbol");
        if (symbol != null && symbol.Length != 0) {
            Symbol = symbol;
        }
    }

    void InitFringe(XmlElement element) {
        var fringe = element.GetAttribute("fringe");
        if (fringe != null && fringe.Length != 0) {
            var rect = CreateRectangleFromAttributes(
                fringe,
                "Error: wrong amount of numbers in attribute 'fringe'"
            );
            Fringe = rect;
        }
    }

    public virtual PDRectangle Fringe {
        get {
            var rd = base.Annot.GetCOSArray(COSName.Rd);
            return rd != null ? new PDRectangle(rd) : (PDRectangle)null;
        }
        set => base.Annot.SetItem(COSName.Rd, value);
    }

    public virtual string Symbol {
        get => base.Annot.GetString(COSName.Sy);
        set {
            string newSymbol = "None";
            if ("paragraph" == value) {
                newSymbol = "P";
            }
            base.Annot.SetString(COSName.Sy, newSymbol);
        }
    }
}
