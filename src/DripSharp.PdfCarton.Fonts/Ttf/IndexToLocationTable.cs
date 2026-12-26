// Mechanically translated from: org/apache/fontbox/ttf/IndexToLocationTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class IndexToLocationTable : TTFTable {
    const short SHORT_OFFSETS = (short)0;

    const short LONG_OFFSETS = (short)1;

    public const string TableTag = "loca";

    long[] offsets = null;

    internal IndexToLocationTable() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        var head = ttf.Header;
        if (head == null) {
            throw new IOException("Could not get head table");
        }
        var numGlyphs = ttf.NumberOfGlyphs;
        this.offsets = new long[(numGlyphs + 1)];
        for (int i = 0; i < numGlyphs + 1; i++) {
            if (head.IndexToLocFormat == SHORT_OFFSETS) {
                this.offsets[i] = data.ReadUnsignedShort() * 2L;
            } else {
                if (head.IndexToLocFormat == LONG_OFFSETS) {
                    this.offsets[i] = data.ReadUnsignedInt();
                } else {
                    throw new IOException(
                        $"Error:TTF.loca unknown offset format: {head.IndexToLocFormat}"
                    );
                }
            }
        }
        if (numGlyphs == 1 && this.offsets[0] == 0 && this.offsets[1] == 0) {
            throw new IOException("The font has no glyphs");
        }
        base.initialized = true;
    }

    public virtual long[] Offsets {
        get => this.offsets;
        set => this.offsets = value;
    }
}
