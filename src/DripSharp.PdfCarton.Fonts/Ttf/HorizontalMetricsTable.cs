// Mechanically translated from: org/apache/fontbox/ttf/HorizontalMetricsTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class HorizontalMetricsTable : TTFTable {
    public const string TableTag = "hmtx";

    int[] advanceWidth = null;

    short[] leftSideBearing = null;

    short[] nonHorizontalLeftSideBearing = null;

    int numHMetrics = default;

    internal HorizontalMetricsTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        var hHeader = ttf.HorizontalHeader;
        if (hHeader == null) {
            throw new IOException("Could not get hmtx table");
        }
        this.numHMetrics = hHeader.NumberOfHMetrics;
        var numGlyphs = ttf.NumberOfGlyphs;
        int bytesRead = 0;
        this.advanceWidth = new int[this.numHMetrics];
        this.leftSideBearing = new short[this.numHMetrics];
        for (int i = 0; i < this.numHMetrics; i++) {
            this.advanceWidth[i] = data.ReadUnsignedShort();
            this.leftSideBearing[i] = data.ReadSignedShort();
            bytesRead += 4;
        }
        var numberNonHorizontal = numGlyphs - this.numHMetrics;
        if (numberNonHorizontal < 0) {
            numberNonHorizontal = numGlyphs;
        }
        this.nonHorizontalLeftSideBearing = new short[numberNonHorizontal];
        if (bytesRead < Length) {
            for (int i = 0; i < numberNonHorizontal; i++) {
                if (bytesRead < Length) {
                    this.nonHorizontalLeftSideBearing[i] = data.ReadSignedShort();
                    bytesRead += 2;
                }
            }
        }
        base.initialized = true;
    }

    public virtual int GetAdvanceWidth(int gid) {
        if (this.advanceWidth.Length == 0) {
            return 250;
        }
        if (gid < this.numHMetrics) {
            return this.advanceWidth[gid];
        } else {
            return this.advanceWidth[this.advanceWidth.Length - 1];
        }
    }

    public virtual int GetLeftSideBearing(int gid) {
        if (this.leftSideBearing.Length == 0) {
            return 0;
        }
        if (gid < this.numHMetrics) {
            return this.leftSideBearing[gid];
        } else {
            return this.nonHorizontalLeftSideBearing[gid - this.numHMetrics];
        }
    }
}
