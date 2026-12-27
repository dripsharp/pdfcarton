// Mechanically translated from: org/apache/pdfbox/cos/COSNull.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;

namespace DripSharp.PdfCarton.Cos;

public sealed class COSNull : COSBase {
    public static readonly byte[] NullBytes;

    public static readonly COSNull Null;

    COSNull() { }

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromNull(this);
    }

    public void WritePDF(Stream output) {
        output.Write(NullBytes, 0, NullBytes.Length);
    }

    public override string ToString() {
        return "COSNull{}";
    }

    static COSNull() {
        NullBytes = new byte[] { (byte)110, (byte)117, (byte)108, (byte)108 };
        Null = new COSNull();
    }
}
