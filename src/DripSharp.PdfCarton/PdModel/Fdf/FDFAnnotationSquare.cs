// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationSquare.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationSquare : FDFAnnotation {
    public const string Subtype = "Square";

    public FDFAnnotationSquare() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationSquare(COSDictionary a) : base(a) { }

    public FDFAnnotationSquare(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        var color = element.GetAttribute("interior-color");
        if (color != null && color.Length == 7 && (int)color[0] == (int)'#') {
            var colorValue = JavaCompat.ParseInt(color.Substring(1, 7 - 1), 16);
            InteriorColor = DrawingHelpers.ColorFromRgb(colorValue);
        }
        InitFringe(element);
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

    public virtual RgbColor InteriorColor {
        get => GetColor(COSName.Ic);
        set {
            COSArray array = null;
            if (value != null) {
                var colors = DrawingHelpers.GetRgbColorComponents(value, (float[])null);
                array = new COSArray();
                array.SetFloatArray(colors);
            }
            base.Annot.SetItem(COSName.Ic, array);
        }
    }

    public virtual PDRectangle Fringe {
        get {
            var rd = base.Annot.GetCOSArray(COSName.Rd);
            return rd != null ? new PDRectangle(rd) : (PDRectangle)null;
        }
        set => base.Annot.SetItem(COSName.Rd, value);
    }
}
