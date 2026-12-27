// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationPolygon.java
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

public class PDAnnotationPolygon : PDAnnotationMarkup {
    public const string SubType = "Polygon";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationPolygon() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationPolygon(COSDictionary dict) : base(dict) { }

    public virtual PDColor InteriorColor {
        get => GetColor(COSName.Ic);
        set => COSObject.SetItem(COSName.Ic, value.ToCOSArray());
    }

    public virtual PDBorderEffectDictionary BorderEffect {
        get {
            var be = COSObject.GetCOSDictionary(COSName.Be);
            return be != null ? new PDBorderEffectDictionary(be) : (PDBorderEffectDictionary)null;
        }
        set => COSObject.SetItem(COSName.Be, value);
    }

    public virtual float[] Vertices {
        get {
            var array = COSObject.GetCOSArray(COSName.Vertices);
            return array != null ? array.ToFloatArray() : (float[])null;
        }
        set {
            var ar = new COSArray();
            ar.SetFloatArray(value);
            COSObject.SetItem(COSName.Vertices, ar);
        }
    }

    public virtual float[][] GetPath() {
        var array = COSObject.GetCOSArray(COSName.Path);
        if (array != null) {
            var pathArray = new float[array.Count][];
            var emptyArray = new float[0];
            for (int i = 0; i < array.Count; ++i) {
                var base2 = array.GetObject(i);
                if (base2 is COSArray) {
                    pathArray[i] = ((COSArray)base2).ToFloatArray();
                } else {
                    pathArray[i] = emptyArray;
                }
            }
            return pathArray;
        }
        return null;
    }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDPolygonAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
