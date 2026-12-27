// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationFreeText.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Xml;
using System.Xml.XPath;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationFreeText : FDFAnnotation {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFAnnotationFreeText));

    public const string Subtype = "FreeText";

    public FDFAnnotationFreeText() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationFreeText(COSDictionary a) : base(a) { }

    public FDFAnnotationFreeText(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        Justification = element.GetAttribute("justification");
        var xpath = JavaXPathFactory.Instance.NewXPath();
        try {
            DefaultAppearance = xpath.Evaluate("defaultappearance", element);
            DefaultStyle = xpath.Evaluate("defaultstyle", element);
        } catch (XPathException ex) {
            LOG.LogDebug(ex, "Error while evaluating XPath expression");
        }
        InitCallout(element);
        var rotation = element.GetAttribute("rotation");
        if (rotation != null && rotation.Length != 0) {
            SetRotation(JavaCompat.ParseInt(rotation, 10));
        }
        InitFringe(element);
        var lineEndingStyle = element.GetAttribute("head");
        if (lineEndingStyle != null && lineEndingStyle.Length != 0) {
            LineEndingStyle = lineEndingStyle;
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

    void InitCallout(XmlElement element) {
        var callout = element.GetAttribute("callout");
        if (callout != null && callout.Length != 0) {
            var calloutValues = JavaCompat.StringSplit(callout, ",", 0);
            var values = ParseFloats(calloutValues);
            Callout = values;
        }
    }

    public virtual float[] Callout {
        get {
            var array = base.Annot.GetCOSArray(COSName.Cl);
            return array != null ? array.ToFloatArray() : (float[])null;
        }
        set {
            var newCallout = new COSArray();
            newCallout.SetFloatArray(value);
            base.Annot.SetItem(COSName.Cl, newCallout);
        }
    }

    public virtual string Justification {
        get => $"{base.Annot.GetInt(COSName.Q, 0)}";
        set {
            int quadding = 0;
            if ("centered" == value) {
                quadding = 1;
            } else {
                if ("right" == value) {
                    quadding = 2;
                }
            }
            base.Annot.SetInt(COSName.Q, quadding);
        }
    }

    public void SetRotation(int rotation) {
        base.Annot.SetInt(COSName.Rotate, rotation);
    }

    public virtual string Rotation => base.Annot.GetString(COSName.Rotate);

    public virtual string DefaultAppearance {
        get => base.Annot.GetString(COSName.Da);
        set => base.Annot.SetString(COSName.Da, value);
    }

    public virtual string DefaultStyle {
        get => base.Annot.GetString(COSName.Ds);
        set => base.Annot.SetString(COSName.Ds, value);
    }

    public virtual PDRectangle Fringe {
        get {
            var rd = base.Annot.GetCOSArray(COSName.Rd);
            return rd != null ? new PDRectangle(rd) : (PDRectangle)null;
        }
        set => base.Annot.SetItem(COSName.Rd, value);
    }

    public virtual string LineEndingStyle {
        get => base.Annot.GetNameAsString(COSName.Le);
        set => base.Annot.SetName(COSName.Le, value);
    }
}
