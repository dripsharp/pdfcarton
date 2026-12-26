// Mechanically translated from: org/apache/pdfbox/cos/COSFloat.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public class COSFloat : COSNumber {
    readonly float value = default;

    string valueAsString = null;

    public static readonly COSFloat Zero;

    public static readonly COSFloat One;

    public COSFloat(float aFloat) {
        this.value = aFloat;
    }

    COSFloat(float aFloat, string valueString) {
        this.value = aFloat;
        this.valueAsString = valueString;
    }

    // Up to eight ASCII characters of the text, the first in the lowest byte, or 0.
    ulong shortText;

    internal bool HasShortText(ulong text) {
        return this.shortText == text;
    }

    /// <summary>
    /// The number for a text of up to eight characters with a decimal point: its
    /// digits without the point, and how many of them come after it.
    /// </summary>
    internal static COSFloat FromShortText(ulong text, int number, int fraction) {
        // At most seven digits, so this is as exact as tryParseShort.
        float value = number;
        if (fraction > 0) {
            value /= PowersOfTen[fraction];
        }
        // As in coerce, there is no negative zero.
        if ((text & 255) == '-' && number != 0) {
            value = -value;
        }
        return new COSFloat(value) { shortText = text };
    }

    // Plain decimals with a few digits. Both numbers in the division are exact, so
    // its result is the float closest to the text, as in a full parser.
    static bool TryParseShort(string text, out float value) {
        value = 0;
        int start = text.Length > 0 && (text[0] == '-' || text[0] == '+') ? 1 : 0;
        int digits = 0;
        int fraction = -1;
        int number = 0;
        for (int i = start; i < text.Length; i++) {
            var c = text[i];
            if (c == '.') {
                if (fraction >= 0) {
                    return false;
                }
                fraction = 0;
                continue;
            }
            if (c < '0' || c > '9' || ++digits > 7) {
                return false;
            }
            number = number * 10 + (c - '0');
            if (fraction >= 0) {
                fraction++;
            }
        }
        if (digits == 0 || number > 16777216) {
            return false;
        }
        value = number;
        if (fraction > 0) {
            value /= PowersOfTen[fraction];
        }
        if (text[0] == '-') {
            value = -value;
        }
        return true;
    }

    static readonly float[] PowersOfTen = new float[] {
        1F,
        10F,
        100F,
        1000F,
        10000F,
        100000F,
        1000000F,
        10000000F,
    };

    public COSFloat(string aFloat) {
        if (TryParseShort(aFloat, out float shortValue)) {
            this.value = Coerce(shortValue);
            this.valueAsString = aFloat;
            return;
        }
        float parsedValue;
        string stringValue = null;
        try {
            var f = JavaCompat.ParseFloat(aFloat);
            parsedValue = Coerce(f);
            stringValue = f == parsedValue ? aFloat : (string)null;
        } catch (JavaNumberFormatException e) {
            if (aFloat.StartsWith("--", StringComparison.Ordinal)) {
                aFloat = aFloat.Substring(1);
            } else {
                if (JavaCompat.StringMatches(aFloat, "^0\\.0*-\\d+")) {
                    aFloat = $"-{JavaCompat.StringReplaceFirst(aFloat, "-", "")}";
                } else {
                    if (JavaCompat.StringMatches(aFloat, "^-\\d+\\.-\\d+")) {
                        aFloat = $"-{JavaCompat.ReplaceOrdinal(aFloat, "-", "")}";
                    } else {
                        throw new IOException(
                            $"Error expected floating point number actual='{aFloat}'",
                            e
                        );
                    }
                }
            }
            try {
                parsedValue = Coerce(JavaCompat.ParseFloat(aFloat));
            } catch (JavaNumberFormatException e2) {
                throw new IOException(
                    $"Error expected floating point number actual='{aFloat}'",
                    e2
                );
            }
        }
        this.value = parsedValue;
        this.valueAsString = stringValue;
    }

    float Coerce(float floatValue) {
        if (floatValue == float.PositiveInfinity) {
            return float.MaxValue;
        }
        if (floatValue == float.NegativeInfinity) {
            return -float.MaxValue;
        }
        if (Math.Abs(floatValue) < 1.17549435E-38f) {
            return 0.0F;
        }
        return floatValue;
    }

    public override float FloatValue => this.value;

    public override long LongValue => JavaCompat.NumberLongValue(this.value);

    public override int IntValue => JavaCompat.NumberIntValue(this.value);

    public override bool Equals(object o) {
        return o is COSFloat
            && JavaCompat.FloatToIntBits(((COSFloat)o).value)
                == JavaCompat.FloatToIntBits(this.value);
    }

    public override int GetHashCode() {
        return JavaCompat.FloatToIntBits(this.value);
    }

    public override string ToString() {
        return $"COSFloat{{{FormatString()}}}";
    }

    string FormatString() {
        if (this.valueAsString == null && this.shortText != 0) {
            var text = new StringBuilder(8);
            for (ulong rest = this.shortText; rest != 0; rest >>= 8) {
                text.Append((char)(rest & 255));
            }
            this.valueAsString = text.ToString();
        }
        if (this.valueAsString == null) {
            var s = JavaCompat.StringValueOf(this.value);
            var simpleFormat = JavaCompat.StringIndexOf(s, (int)'E') < 0;
            this.valueAsString = simpleFormat
                ? s
                : JavaCompat.JavaBigDecimalToPlainString(
                    JavaCompat.JavaBigDecimalStripTrailingZeros(JavaCompat.JavaBigDecimalParse(s))
                );
        }
        return this.valueAsString;
    }

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromFloat(this);
    }

    public virtual void WritePDF(Stream output) {
        JavaCompat.OutputStreamWrite(
            output,
            JavaCompat.StringGetBytes(FormatString(), JavaStandardCharsets.ISO88591)
        );
    }

    static COSFloat() {
        Zero = new COSFloat(0.0F, "0.0");
        One = new COSFloat(1.0F, "1.0");
    }
}
