// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationLine.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationLine : FDFAnnotation {
    public const string Subtype = "Line";

    public FDFAnnotationLine() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationLine(COSDictionary a) : base(a) { }

    public FDFAnnotationLine(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        var startCoords = element.GetAttribute("start");
        if (startCoords == null || startCoords.Length == 0) {
            throw new IOException("Error: missing attribute 'start'");
        }
        var endCoords = element.GetAttribute("end");
        if (endCoords == null || endCoords.Length == 0) {
            throw new IOException("Error: missing attribute 'end'");
        }
        var line = $"{startCoords},{endCoords}";
        var values = ParseRectangleAttributes(line, "Error: wrong amount of line coordinates");
        Line = values;
        var leaderLine = element.GetAttribute("leaderLength");
        if (leaderLine != null && leaderLine.Length != 0) {
            LeaderLength = JavaCompat.ParseFloat(leaderLine);
        }
        var leaderLineExtension = element.GetAttribute("leaderExtend");
        if (leaderLineExtension != null && leaderLineExtension.Length != 0) {
            LeaderExtend = JavaCompat.ParseFloat(leaderLineExtension);
        }
        var leaderLineOffset = element.GetAttribute("leaderOffset");
        if (leaderLineOffset != null && leaderLineOffset.Length != 0) {
            LeaderOffset = JavaCompat.ParseFloat(leaderLineOffset);
        }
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
        var caption = element.GetAttribute("caption");
        if ("yes" == caption) {
            Caption = true;
            var captionH = element.GetAttribute("caption-offset-h");
            if (captionH != null && captionH.Length != 0) {
                CaptionHorizontalOffset = JavaCompat.ParseFloat(captionH);
            }
            var captionV = element.GetAttribute("caption-offset-v");
            if (captionV != null && captionV.Length != 0) {
                CaptionVerticalOffset = JavaCompat.ParseFloat(captionV);
            }
            var captionStyle = element.GetAttribute("caption-style");
            if (captionStyle != null && captionStyle.Length != 0) {
                CaptionStyle = captionStyle;
            }
        }
    }

    public virtual float[] Line {
        get {
            var array = base.Annot.GetCOSArray(COSName.L);
            return array != null ? array.ToFloatArray() : (float[])null;
        }
        set {
            var newLine = new COSArray();
            newLine.SetFloatArray(value);
            base.Annot.SetItem(COSName.L, newLine);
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

    public virtual bool Caption {
        get => base.Annot.GetBoolean(COSName.Cap, false);
        set => base.Annot.SetBoolean(COSName.Cap, value);
    }

    public virtual float LeaderLength {
        get => base.Annot.GetFloat(COSName.Ll);
        set => base.Annot.SetFloat(COSName.Ll, value);
    }

    public virtual float LeaderExtend {
        get => base.Annot.GetFloat(COSName.Lle);
        set => base.Annot.SetFloat(COSName.Lle, value);
    }

    public virtual float LeaderOffset {
        get => base.Annot.GetFloat(COSName.Llo);
        set => base.Annot.SetFloat(COSName.Llo, value);
    }

    public virtual string CaptionStyle {
        get => base.Annot.GetString(COSName.Cp);
        set => base.Annot.SetString(COSName.Cp, value);
    }

    public virtual float CaptionHorizontalOffset {
        get {
            var array = base.Annot.GetCOSArray(COSName.Co);
            return array != null ? array.ToFloatArray()[0] : 0.0F;
        }
        set {
            var array = base.Annot.GetCOSArray(COSName.Co);
            if (array == null) {
                array = new COSArray();
                array.SetFloatArray(new float[] { value, 0.0F });
                base.Annot.SetItem(COSName.Co, array);
            } else {
                array.Set(0, new COSFloat(value));
            }
        }
    }

    public virtual float CaptionVerticalOffset {
        get {
            var array = base.Annot.GetCOSArray(COSName.Co);
            return array != null ? array.ToFloatArray()[1] : 0.0F;
        }
        set {
            var array = base.Annot.GetCOSArray(COSName.Co);
            if (array == null) {
                array = new COSArray();
                array.SetFloatArray(new float[] { 0.0F, value });
                base.Annot.SetItem(COSName.Co, array);
            } else {
                array.Set(1, new COSFloat(value));
            }
        }
    }
}
