// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDRange.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDRange : ICOSObjectable {
    readonly COSArray rangeArray = null;

    int startingIndex = default;

    public PDRange() {
        this.rangeArray = new COSArray();
        this.rangeArray.Add(new COSFloat(0.0F));
        this.rangeArray.Add(new COSFloat(1.0F));
        this.startingIndex = 0;
    }

    public PDRange(COSArray range) {
        this.rangeArray = range;
    }

    public PDRange(COSArray range, int index) {
        this.rangeArray = range;
        this.startingIndex = index;
    }

    /// <summary>The minimum and maximum of one range, for code that reads many.</summary>
    internal static (float Min, float Max) Limits(COSArray range, int index) =>
        (
            ((COSNumber)range.GetObject(index * 2)).FloatValue,
            ((COSNumber)range.GetObject(index * 2 + 1)).FloatValue
        );

    public virtual COSBase COSObject => this.rangeArray;

    public virtual COSArray COSArray => this.rangeArray;

    public virtual float Min {
        get {
            var min = (COSNumber)this.rangeArray.GetObject(this.startingIndex * 2);
            return min.FloatValue;
        }
        set => this.rangeArray.Set(this.startingIndex * 2, new COSFloat(value));
    }

    public virtual float Max {
        get {
            var max = (COSNumber)this.rangeArray.GetObject(this.startingIndex * 2 + 1);
            return max.FloatValue;
        }
        set => this.rangeArray.Set(this.startingIndex * 2 + 1, new COSFloat(value));
    }

    public override string ToString() {
        return $"PDRange{{{JavaCompat.StringValueOf(Min)}, {JavaCompat.StringValueOf(Max)}}}";
    }
}
