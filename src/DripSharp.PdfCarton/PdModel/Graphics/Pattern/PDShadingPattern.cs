// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/pattern/PDShadingPattern.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.PdModel.Graphics.State;

namespace DripSharp.PdfCarton.PdModel.Graphics.Pattern;

public class PDShadingPattern : PDAbstractPattern {
    PDExtendedGraphicsState extendedGraphicsState = null;

    PDShading shading = null;

    public PDShadingPattern() {
        COSObject.SetInt(COSName.PatternType, PDAbstractPattern.TypeShadingPattern);
    }

    public PDShadingPattern(COSDictionary resourceDictionary) : base(resourceDictionary) { }

    public override int PatternType => PDAbstractPattern.TypeShadingPattern;

    public virtual PDExtendedGraphicsState ExtendedGraphicsState {
        get {
            if (this.extendedGraphicsState == null) {
                var @base = COSObject.GetCOSDictionary(COSName.ExtGState);
                if (@base != null) {
                    this.extendedGraphicsState = new PDExtendedGraphicsState(@base);
                }
            }
            return this.extendedGraphicsState;
        }
        set {
            this.extendedGraphicsState = value;
            COSObject.SetItem(COSName.ExtGState, value);
        }
    }

    public virtual PDShading Shading {
        get {
            if (this.shading == null) {
                var @base = COSObject.GetCOSDictionary(COSName.Shading);
                if (@base != null) {
                    this.shading = PDShading.Create(@base);
                }
            }
            return this.shading;
        }
        set {
            this.shading = value;
            COSObject.SetItem(COSName.Shading, value);
        }
    }
}
