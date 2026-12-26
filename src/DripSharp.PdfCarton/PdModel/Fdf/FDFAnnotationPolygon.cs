// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationPolygon.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Xml;
using System.Xml.XPath;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationPolygon : FDFAnnotation {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFAnnotationPolygon));

    public const string Subtype = "Polygon";

    public FDFAnnotationPolygon() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationPolygon(COSDictionary a) : base(a) { }

    public FDFAnnotationPolygon(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        InitVertices(element);
        var color = element.GetAttribute("interior-color");
        if (color != null && color.Length == 7 && (int)color[0] == (int)'#') {
            var colorValue = JavaCompat.ParseInt(color.Substring(1, 7 - 1), 16);
            InteriorColor = DrawingHelpers.ColorFromRgb(colorValue);
        }
    }

    void InitVertices(XmlElement element) {
        var xpath = JavaXPathFactory.Instance.NewXPath();
        try {
            var vertices = xpath.Evaluate("vertices", element);
            if (vertices == null || vertices.Length == 0) {
                throw new IOException("Error: missing element 'vertices'");
            }
            var verticesValues = JavaCompat.StringSplit(vertices, "[,;]", 0);
            var values = ParseFloats(verticesValues);
            Vertices = values;
        } catch (XPathException e) {
            LOG.LogDebug(e, "Error while evaluating XPath expression for polygon vertices");
        }
    }

    public virtual float[] Vertices {
        get {
            var array = base.Annot.GetCOSArray(COSName.Vertices);
            return array != null ? array.ToFloatArray() : (float[])null;
        }
        set {
            var newVertices = new COSArray();
            newVertices.SetFloatArray(value);
            base.Annot.SetItem(COSName.Vertices, newVertices);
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
}
