// Mechanically translated from: org/apache/fontbox/afm/TrackKern.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Afm;

public class TrackKern {
    readonly int degree = default;

    readonly float minPointSize = default;

    readonly float minKern = default;

    readonly float maxPointSize = default;

    readonly float maxKern = default;

    public TrackKern(
        int degree,
        float minPointSize,
        float minKern,
        float maxPointSize,
        float maxKern
    ) {
        this.degree = degree;
        this.minPointSize = minPointSize;
        this.minKern = minKern;
        this.maxPointSize = maxPointSize;
        this.maxKern = maxKern;
    }

    public virtual int Degree => this.degree;

    public virtual float MaxKern => this.maxKern;

    public virtual float MaxPointSize => this.maxPointSize;

    public virtual float MinKern => this.minKern;

    public virtual float MinPointSize => this.minPointSize;
}
