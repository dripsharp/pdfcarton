// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDShadingType1.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public class PDShadingType1 : PDShading {
    COSArray domain;

    public PDShadingType1(COSDictionary shadingDictionary) : base(shadingDictionary) {
        this.domain = null;
    }

    public override int ShadingType => PDShading.ShadingType1;

    public virtual Matrix Matrix =>
        Matrix.CreateMatrix(COSObject.GetDictionaryObject(COSName.Matrix));

    public virtual void SetMatrix(SKMatrix transform) {
        var matrix = new COSArray();
        var values = new double[6];
        DrawingHelpers.GetMatrix(transform, values);
        foreach (var v in values) {
            matrix.Add(new COSFloat((float)v));
        }
        COSObject.SetItem(COSName.Matrix, matrix);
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

    public override IPaint ToPaint(Matrix matrix) {
        return new Type1ShadingPaint(this, matrix);
    }
}
