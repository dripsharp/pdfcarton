// Mechanically translated from: org/apache/pdfbox/cos/COSBoolean.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public sealed class COSBoolean : COSBase {
    static readonly byte[] TRUE_BYTES;

    static readonly byte[] FALSE_BYTES;

    public static readonly COSBoolean True;

    public static readonly COSBoolean False;

    readonly bool value = default;

    COSBoolean(bool aValue) {
        this.value = aValue;
    }

    public bool Value => this.value;

    public bool? ValueAsObject => this.value ? (bool?)true : (bool?)false;

    public static COSBoolean GetBoolean(bool value) {
        return value ? True : False;
    }

    public static COSBoolean GetBoolean(bool? value) {
        return GetBoolean(value.Value);
    }

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromBoolean(this);
    }

    public override string ToString() {
        return JavaCompat.StringValueOf(this.value);
    }

    public override int GetHashCode() {
        return this.value ? 1231 : 1237;
    }

    public override bool Equals(object obj) {
        return this == obj;
    }

    public void WritePDF(Stream output) {
        if (this.value) {
            output.Write(TRUE_BYTES, 0, TRUE_BYTES.Length);
        } else {
            output.Write(FALSE_BYTES, 0, FALSE_BYTES.Length);
        }
    }

    static COSBoolean() {
        TRUE_BYTES = new byte[] { (byte)116, (byte)114, (byte)117, (byte)101 };
        FALSE_BYTES = new byte[] { (byte)102, (byte)97, (byte)108, (byte)115, (byte)101 };
        True = new COSBoolean(true);
        False = new COSBoolean(false);
    }
}
