// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/layout/AppearanceStyle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Font;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Layout;

public class AppearanceStyle {
    PDFont font = null;

    float fontSize = 12.0F;

    float leading = 14.4F;

    public virtual PDFont Font {
        get => this.font;
        set => this.font = value;
    }

    public virtual float FontSize {
        get => this.fontSize;
        set {
            this.fontSize = value;
            this.leading = value * 1.2F;
        }
    }

    internal virtual float Leading {
        get => this.leading;
        set => this.leading = value;
    }
}
