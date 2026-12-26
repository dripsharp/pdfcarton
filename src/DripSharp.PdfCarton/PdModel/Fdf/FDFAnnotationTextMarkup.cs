// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationTextMarkup.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public abstract class FDFAnnotationTextMarkup : FDFAnnotation {
    public FDFAnnotationTextMarkup() : base() { }

    public FDFAnnotationTextMarkup(COSDictionary a) : base(a) { }

    public FDFAnnotationTextMarkup(XmlElement element) : base(element) {
        var coords = element.GetAttribute("coords");
        if (coords == null || coords.Length == 0) {
            throw new IOException("Error: missing attribute 'coords'");
        }
        var coordsValues = JavaCompat.StringSplit(coords, ",", 0);
        if (coordsValues.Length < 8) {
            throw new IOException("Error: too little numbers in attribute 'coords'");
        }
        var values = ParseFloats(coordsValues);
        Coords = values;
    }

    public virtual float[] Coords {
        get {
            var quadPoints = base.Annot.GetCOSArray(COSName.Quadpoints);
            if (quadPoints != null) {
                return quadPoints.ToFloatArray();
            } else {
                return null;
            }
        }
        set {
            var newQuadPoints = new COSArray();
            newQuadPoints.SetFloatArray(value);
            base.Annot.SetItem(COSName.Quadpoints, newQuadPoints);
        }
    }
}
