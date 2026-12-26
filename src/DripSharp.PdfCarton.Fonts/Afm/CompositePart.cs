// Mechanically translated from: org/apache/fontbox/afm/CompositePart.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Afm;

public class CompositePart {
    readonly string name = null;

    readonly int xDisplacement = default;

    readonly int yDisplacement = default;

    public CompositePart(string name, int xDisplacement, int yDisplacement) {
        this.name = name;
        this.xDisplacement = xDisplacement;
        this.yDisplacement = yDisplacement;
    }

    public virtual string Name => this.name;

    public virtual int XDisplacement => this.xDisplacement;

    public virtual int YDisplacement => this.yDisplacement;
}
