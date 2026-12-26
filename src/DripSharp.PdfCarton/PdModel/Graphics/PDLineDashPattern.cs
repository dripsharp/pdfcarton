// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/PDLineDashPattern.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics;

public sealed class PDLineDashPattern : COSObjectable {
    readonly int phase = default;

    readonly float[] array = null;

    public PDLineDashPattern() {
        this.array = new float[] { };
        this.phase = 0;
    }

    public PDLineDashPattern(COSArray array, int phase) {
        this.array = array.ToFloatArray();
        if (phase < 0) {
            float sum2 = 0;
            foreach (var f in this.array) {
                sum2 += f;
            }
            sum2 *= 2;
            if (sum2 > 0) {
                JavaCompat.CompoundAssign(
                    ref phase,
                    __dripsharpValue_68_17_0 => JavaCompat.AddAssign(
                        ref __dripsharpValue_68_17_0,
                        -phase < sum2 ? sum2 : (Math.Floor(-phase / sum2) + 1) * sum2
                    )
                );
            } else {
                phase = 0;
            }
        }
        this.phase = phase;
    }

    public COSBase COSObject {
        get {
            var cos = new COSArray();
            var patternArray = new COSArray();
            patternArray.SetFloatArray(this.array);
            cos.Add(patternArray);
            cos.Add(COSInteger.Get(this.phase));
            return cos;
        }
    }

    public int Phase => this.phase;

    public float[] DashArray => JavaCompat.Clone(this.array);

    public override string ToString() {
        return $"PDLineDashPattern{{array={JavaCompat.ArrayToString(this.array)}, phase={this.phase}}}";
    }
}
