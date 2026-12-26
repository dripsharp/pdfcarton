// Mechanically translated from: org/apache/pdfbox/preflight/font/container/Type0Container.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Font.Container;

public class Type0Container : FontContainer<PDFont> {
    IFontContainer delegateFontContainer = null;

    public Type0Container(PDFont font) : base(font) { }

    public virtual void SetDelegateFontContainer(IFontContainer delegateFontContainer) {
        this.delegateFontContainer = delegateFontContainer;
    }

    public override IList<ValidationResult.ValidationError> AllErrors {
        get {
            if (this.delegateFontContainer != null) {
                JavaCompat.AddAll(this.ErrorBuffer, this.delegateFontContainer.AllErrors);
            }
            return this.ErrorBuffer;
        }
    }

    public override bool IsValid {
        get {
            var result = this.ErrorBuffer.Count == 0 && IsEmbeddedFont;
            if (this.delegateFontContainer != null) {
                result &= this.delegateFontContainer.IsValid;
            }
            return result;
        }
    }

    public override bool IsEmbeddedFont {
        get {
            var result = base.EmbeddedFont;
            if (this.delegateFontContainer != null) {
                result &= this.delegateFontContainer.IsEmbeddedFont;
            }
            return result;
        }
    }

    public override bool HasGlyph(int code) {
        return this.delegateFontContainer.HasGlyph(code);
    }
}
