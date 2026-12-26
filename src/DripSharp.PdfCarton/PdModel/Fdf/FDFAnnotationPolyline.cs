// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationPolyline.java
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
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationPolyline : FDFAnnotation {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFAnnotationPolyline));

    public const string Subtype = "Polyline";

    public FDFAnnotationPolyline() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationPolyline(COSDictionary a) : base(a) { }

    public FDFAnnotationPolyline(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        InitVertices(element);
        InitStyles(element);
    }

    void InitVertices(XmlElement element) {
        var xpath = JavaXPathFactory.Instance.NewXPath();
        try {
            var vertices = xpath.Evaluate("vertices[1]", element);
            if (vertices == null || vertices.Length == 0) {
                throw new IOException("Error: missing element 'vertices'");
            }
            var verticesValues = JavaCompat.StringSplit(vertices, "[,;]", 0);
            var values = ParseFloats(verticesValues);
            Vertices = values;
        } catch (XPathException e) {
            LOG.LogDebug(e, "Error while evaluating XPath expression for polyline vertices");
        }
    }

    void InitStyles(XmlElement element) {
        var startStyle = element.GetAttribute("head");
        if (startStyle != null && startStyle.Length != 0) {
            StartPointEndingStyle = startStyle;
        }
        var endStyle = element.GetAttribute("tail");
        if (endStyle != null && endStyle.Length != 0) {
            EndPointEndingStyle = endStyle;
        }
        var color = element.GetAttribute("interior-color");
        if (color != null && color.Length == 7 && (int)color[0] == (int)'#') {
            var colorValue = JavaCompat.ParseInt(color.Substring(1, 7 - 1), 16);
            InteriorColor = DrawingHelpers.ColorFromRgb(colorValue);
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

    public virtual string StartPointEndingStyle {
        get {
            var array = base.Annot.GetCOSArray(COSName.Le);
            return array != null ? array.GetName(0) : PDAnnotationLine.LeNone;
        }
        set {
            string actualStyle = value == null ? PDAnnotationLine.LeNone : value;
            var array = base.Annot.GetCOSArray(COSName.Le);
            if (array == null) {
                array = new COSArray();
                array.Add(COSName.GetPDFName(actualStyle));
                array.Add(COSName.GetPDFName(PDAnnotationLine.LeNone));
                base.Annot.SetItem(COSName.Le, array);
            } else {
                array.SetName(0, actualStyle);
            }
        }
    }

    public virtual string EndPointEndingStyle {
        get {
            var array = base.Annot.GetCOSArray(COSName.Le);
            return array != null ? array.GetName(1) : PDAnnotationLine.LeNone;
        }
        set {
            string actualStyle = value == null ? PDAnnotationLine.LeNone : value;
            var array = base.Annot.GetCOSArray(COSName.Le);
            if (array == null) {
                array = new COSArray();
                array.Add(COSName.GetPDFName(PDAnnotationLine.LeNone));
                array.Add(COSName.GetPDFName(actualStyle));
                base.Annot.SetItem(COSName.Le, array);
            } else {
                array.SetName(1, actualStyle);
            }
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
