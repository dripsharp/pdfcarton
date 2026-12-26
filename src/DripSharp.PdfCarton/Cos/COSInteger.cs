// Mechanically translated from: org/apache/pdfbox/cos/COSInteger.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public sealed class COSInteger : COSNumber {
    const int LOW = -100;

    const int HIGH = 256;

    static readonly COSInteger[] STATIC;

    public static readonly COSInteger Zero;

    public static readonly COSInteger One;

    public static readonly COSInteger Two;

    public static readonly COSInteger Three;

    internal static readonly COSInteger OUT_OF_RANGE_MAX;

    internal static readonly COSInteger OUT_OF_RANGE_MIN;

    public static COSInteger Get(long val) {
        if (LOW <= val && val <= HIGH) {
            var index = (int)val - LOW;
            if (STATIC[index] == null) {
                STATIC[index] = new COSInteger(val, true);
            }
            return STATIC[index];
        }
        return new COSInteger(val, true);
    }

    static COSInteger GetInvalid(bool maxValue) {
        return maxValue
            ? new COSInteger(long.MaxValue, false)
            : new COSInteger(long.MinValue, false);
    }

    readonly long value = default;

    readonly bool isValid = default;

    COSInteger(long val, bool valid) {
        this.value = val;
        this.isValid = valid;
    }

    public override bool Equals(object o) {
        return o is COSInteger && ((COSInteger)o).IntValue == IntValue;
    }

    public override int GetHashCode() {
        return (int)(this.value ^ (this.value >> 32));
    }

    public override string ToString() {
        return $"COSInt{{{this.value}}}";
    }

    public override float FloatValue => this.value;

    public override int IntValue => (int)this.value;

    public override long LongValue => this.value;

    public bool IsValid => this.isValid;

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromInt(this);
    }

    public void WritePDF(Stream output) {
        JavaCompat.OutputStreamWrite(
            output,
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(this.value),
                JavaStandardCharsets.ISO88591
            )
        );
    }

    static COSInteger() {
        STATIC = new COSInteger[unchecked(unchecked(HIGH - LOW) + 1)];
        Zero = Get(0);
        One = Get(1);
        Two = Get(2);
        Three = Get(3);
        OUT_OF_RANGE_MAX = GetInvalid(true);
        OUT_OF_RANGE_MIN = GetInvalid(false);
    }
}
