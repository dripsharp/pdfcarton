// Mechanically translated from: org/apache/fontbox/ttf/CmapTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class CmapTable : TTFTable {
    public const string TableTag = "cmap";

    public const int PlatformUnicode = 0;

    public const int PlatformMacintosh = 1;

    public const int PlatformWindows = 3;

    public const int EncodingMacRoman = 0;

    public const int EncodingWinSymbol = 0;

    public const int EncodingWinUnicodeBmp = 1;

    public const int EncodingWinShiftJis = 2;

    public const int EncodingWinBig5 = 3;

    public const int EncodingWinPrc = 4;

    public const int EncodingWinWansung = 5;

    public const int EncodingWinJohab = 6;

    public const int EncodingWinUnicodeFull = 10;

    public const int EncodingUnicode10 = 0;

    public const int EncodingUnicode11 = 1;

    public const int EncodingUnicode20Bmp = 3;

    public const int EncodingUnicode20Full = 4;

    // All of Unicode once, with room for the glyphs, or the 65535 codes of format 4 about 16 times.
    // The subtables of real fonts have far fewer together.
    const int MAX_ENTRIES = 0x120000;

    CmapSubtable[] cmaps = null;

    // Only used while the table is read.
    int entriesLeft;

    internal CmapTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        var version = data.ReadUnsignedShort();
        var numberOfTables = data.ReadUnsignedShort();
        this.cmaps = new CmapSubtable[numberOfTables];
        for (int i = 0; i < numberOfTables; i++) {
            var cmap = new CmapSubtable();
            cmap.InitData(data);
            this.cmaps[i] = cmap;
        }
        var numberOfGlyphs = ttf.NumberOfGlyphs;
        this.entriesLeft = MAX_ENTRIES;
        // Records may name the same subtable. It is read and kept only once.
        var subtables = new Dictionary<long, CmapSubtable>();
        foreach (var cmap in this.cmaps) {
            if (subtables.TryGetValue(cmap.SubtableOffset, out var subtable)) {
                cmap.ShareSubtable(subtable);
            } else {
                cmap.InitSubtable(this, numberOfGlyphs, data);
                subtables.Add(cmap.SubtableOffset, cmap);
            }
        }
        base.initialized = true;
    }

    /// <summary>
    /// Call before keeping so many codes, groups or segments of a subtable. Subtables may overlap, so a
    /// few bytes for each could otherwise take any amount of memory together.
    /// </summary>
    internal void CountEntries(long count) {
        if (count > this.entriesLeft) {
            throw new LimitExceededException(
                $"The subtables of a cmap table have more than {MAX_ENTRIES} entries together"
            );
        }
        this.entriesLeft -= (int)count;
    }

    public virtual CmapSubtable[] Cmaps {
        get => this.cmaps;
        set => this.cmaps = value;
    }

    public virtual CmapSubtable GetSubtable(int platformId, int platformEncodingId) {
        foreach (var cmap in this.cmaps) {
            if (cmap.PlatformId == platformId && cmap.PlatformEncodingId == platformEncodingId) {
                return cmap;
            }
        }
        return null;
    }
}
