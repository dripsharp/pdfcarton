// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/PDTextState.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.PdModel.Font;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public class PDTextState {
    float characterSpacing = 0;

    float wordSpacing = 0;

    float horizontalScaling = 100;

    float leading = 0;

    PDFont font = null;

    float fontSize = default;

    RenderingMode renderingMode = RenderingMode.Fill;

    float rise = 0;

    bool knockout = true;

    public virtual float CharacterSpacing {
        get => this.characterSpacing;
        set => this.characterSpacing = value;
    }

    public virtual float WordSpacing {
        get => this.wordSpacing;
        set => this.wordSpacing = value;
    }

    public virtual float HorizontalScaling {
        get => this.horizontalScaling;
        set => this.horizontalScaling = value;
    }

    public virtual float Leading {
        get => this.leading;
        set => this.leading = value;
    }

    public virtual PDFont Font {
        get => this.font;
        set => this.font = value;
    }

    public virtual float FontSize {
        get => this.fontSize;
        set => this.fontSize = value;
    }

    public virtual RenderingMode RenderingMode {
        get => this.renderingMode;
        set => this.renderingMode = value;
    }

    public virtual float Rise {
        get => this.rise;
        set => this.rise = value;
    }

    public virtual bool KnockoutFlag {
        get => this.knockout;
        set => this.knockout = value;
    }

    public virtual PDTextState Clone() {
        try {
            return (PDTextState)MemberwiseClone();
        } catch (NotSupportedException e) {
            throw new Exception(null, e);
        }
    }
}
