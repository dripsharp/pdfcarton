// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDPanose.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDPanose {
    public const int Length = 12;

    readonly byte[] bytes = null;

    public PDPanose(byte[] bytes) {
        this.bytes = bytes;
    }

    public virtual int FamilyClass => ((sbyte)this.bytes[0] << 8) | this.bytes[1];

    public virtual PDPanoseClassification Panose {
        get {
            var panose = JavaCompat.CopyOfRange(this.bytes, 2, 12);
            return new PDPanoseClassification(panose);
        }
    }
}
