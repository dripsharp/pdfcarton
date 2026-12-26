// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDShadingType2.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public class PDShadingType2 : PDShading {
    COSArray coords;

    COSArray domain;

    COSArray extend;

    public PDShadingType2(COSDictionary shadingDictionary) : base(shadingDictionary) {
        this.coords = null;
        this.domain = null;
        this.extend = null;
    }

    public override int ShadingType => PDShading.ShadingType2;

    public virtual COSArray Extend {
        get {
            if (this.extend == null) {
                this.extend = COSObject.GetCOSArray(COSName.Extend);
            }
            return this.extend;
        }
        set {
            this.extend = value;
            COSObject.SetItem(COSName.Extend, value);
        }
    }

    public virtual COSArray Domain {
        get {
            if (this.domain == null) {
                this.domain = COSObject.GetCOSArray(COSName.Domain);
            }
            return this.domain;
        }
        set {
            this.domain = value;
            COSObject.SetItem(COSName.Domain, value);
        }
    }

    public virtual COSArray Coords {
        get {
            if (this.coords == null) {
                this.coords = COSObject.GetCOSArray(COSName.Coords);
            }
            return this.coords;
        }
        set {
            this.coords = value;
            COSObject.SetItem(COSName.Coords, value);
        }
    }

    public override IPaint ToPaint(Matrix matrix) {
        return new AxialShadingPaint(this, matrix);
    }
}
