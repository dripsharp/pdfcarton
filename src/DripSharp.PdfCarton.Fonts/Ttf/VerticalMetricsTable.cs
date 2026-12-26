// Mechanically translated from: org/apache/fontbox/ttf/VerticalMetricsTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class VerticalMetricsTable : TTFTable {
    public const string TableTag = "vmtx";

    int[] advanceHeight = null;

    short[] topSideBearing = null;

    short[] additionalTopSideBearing = null;

    int numVMetrics = default;

    internal VerticalMetricsTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        var vHeader = ttf.VerticalHeader;
        if (vHeader == null) {
            throw new IOException("Could not get vhea table");
        }
        this.numVMetrics = vHeader.NumberOfVMetrics;
        var numGlyphs = ttf.NumberOfGlyphs;
        int bytesRead = 0;
        this.advanceHeight = new int[this.numVMetrics];
        this.topSideBearing = new short[this.numVMetrics];
        for (int i = 0; i < this.numVMetrics; i++) {
            this.advanceHeight[i] = data.ReadUnsignedShort();
            this.topSideBearing[i] = data.ReadSignedShort();
            bytesRead += 4;
        }
        if (bytesRead < Length) {
            var numberNonVertical = numGlyphs - this.numVMetrics;
            if (numberNonVertical < 0) {
                numberNonVertical = numGlyphs;
            }
            this.additionalTopSideBearing = new short[numberNonVertical];
            for (int i = 0; i < numberNonVertical; i++) {
                if (bytesRead < Length) {
                    this.additionalTopSideBearing[i] = data.ReadSignedShort();
                    bytesRead += 2;
                }
            }
        }
        base.initialized = true;
    }

    public virtual int GetTopSideBearing(int gid) {
        if (gid < this.numVMetrics) {
            return this.topSideBearing[gid];
        } else {
            return this.additionalTopSideBearing[gid - this.numVMetrics];
        }
    }

    public virtual int GetAdvanceHeight(int gid) {
        if (gid < this.numVMetrics) {
            return this.advanceHeight[gid];
        } else {
            return this.advanceHeight[this.advanceHeight.Length - 1];
        }
    }
}
