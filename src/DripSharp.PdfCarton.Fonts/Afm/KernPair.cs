// Mechanically translated from: org/apache/fontbox/afm/KernPair.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Afm;

public class KernPair {
    readonly string firstKernCharacter = null;

    readonly string secondKernCharacter = null;

    readonly float x = default;

    readonly float y = default;

    public KernPair(string firstKernCharacter, string secondKernCharacter, float x, float y) {
        this.firstKernCharacter = firstKernCharacter;
        this.secondKernCharacter = secondKernCharacter;
        this.x = x;
        this.y = y;
    }

    public virtual string FirstKernCharacter => this.firstKernCharacter;

    public virtual string SecondKernCharacter => this.secondKernCharacter;

    public virtual float X => this.x;

    public virtual float Y => this.y;
}
