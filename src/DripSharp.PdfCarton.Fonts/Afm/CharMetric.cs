// Mechanically translated from: org/apache/fontbox/afm/CharMetric.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class CharMetric {
    int characterCode = default;

    float wx = default;

    float w0x = default;

    float w1x = default;

    float wy = default;

    float w0y = default;

    float w1y = default;

    float[] w = null;

    float[] w0 = null;

    float[] w1 = null;

    float[] vv = null;

    string name = null;

    BoundingBox boundingBox = null;

    readonly IList<Ligature> ligatures = new List<Ligature>();

    public virtual BoundingBox BoundingBox {
        get => this.boundingBox;
        set => this.boundingBox = value;
    }

    public virtual int CharacterCode {
        get => this.characterCode;
        set => this.characterCode = value;
    }

    public virtual void AddLigature(Ligature ligature) {
        this.ligatures.Add(ligature);
    }

    public virtual IList<Ligature> Ligatures => JavaCompat.UnmodifiableList(this.ligatures);

    public virtual string Name {
        get => this.name;
        set => this.name = value;
    }

    public virtual float[] Vv {
        get => this.vv;
        set => this.vv = value;
    }

    public virtual float[] W {
        get => this.w;
        set => this.w = value;
    }

    public virtual float[] W0 {
        get => this.w0;
        set => this.w0 = value;
    }

    public virtual float W0x {
        get => this.w0x;
        set => this.w0x = value;
    }

    public virtual float W0y {
        get => this.w0y;
        set => this.w0y = value;
    }

    public virtual float[] W1 {
        get => this.w1;
        set => this.w1 = value;
    }

    public virtual float W1x {
        get => this.w1x;
        set => this.w1x = value;
    }

    public virtual float W1y {
        get => this.w1y;
        set => this.w1y = value;
    }

    public virtual float Wx {
        get => this.wx;
        set => this.wx = value;
    }

    public virtual float Wy {
        get => this.wy;
        set => this.wy = value;
    }
}
