// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationPolyline.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationPolyline : PDAnnotationMarkup {
    public const string SubType = "PolyLine";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationPolyline() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationPolyline(COSDictionary dict) : base(dict) { }

    public virtual string StartPointEndingStyle {
        get {
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array != null && array.Count >= 2) {
                return array.GetName(0, PDAnnotationLine.LeNone);
            }
            return PDAnnotationLine.LeNone;
        }
        set {
            string actualStyle = value == null ? PDAnnotationLine.LeNone : value;
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array == null || array.Count == 0) {
                array = new COSArray();
                array.Add(COSName.GetPDFName(actualStyle));
                array.Add(COSName.GetPDFName(PDAnnotationLine.LeNone));
                COSObject.SetItem(COSName.Le, array);
            } else {
                array.SetName(0, actualStyle);
            }
        }
    }

    public virtual string EndPointEndingStyle {
        get {
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array != null && array.Count >= 2) {
                return array.GetName(1, PDAnnotationLine.LeNone);
            }
            return PDAnnotationLine.LeNone;
        }
        set {
            string actualStyle = value == null ? PDAnnotationLine.LeNone : value;
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array == null || array.Count < 2) {
                array = new COSArray();
                array.Add(COSName.GetPDFName(PDAnnotationLine.LeNone));
                array.Add(COSName.GetPDFName(actualStyle));
                COSObject.SetItem(COSName.Le, array);
            } else {
                array.SetName(1, actualStyle);
            }
        }
    }

    public virtual PDColor InteriorColor {
        get => GetColor(COSName.Ic);
        set => COSObject.SetItem(COSName.Ic, value.ToCOSArray());
    }

    public virtual float[] Vertices {
        get {
            var vertices = COSObject.GetCOSArray(COSName.Vertices);
            return vertices != null ? vertices.ToFloatArray() : (float[])null;
        }
        set {
            var ar = new COSArray();
            ar.SetFloatArray(value);
            COSObject.SetItem(COSName.Vertices, ar);
        }
    }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDPolylineAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
