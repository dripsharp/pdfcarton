// Mechanically translated from: org/apache/fontbox/ttf/GlyphTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyphTable : TTFTable {
    public const string TableTag = "glyf";

    GlyphData[] glyphs = null;

    TTFDataStream data = null;

    IndexToLocationTable loca = null;

    int numGlyphs = default;

    int cached;

    HorizontalMetricsTable hmt;

    MaximumProfileTable maxp;

    const int MAX_CACHE_SIZE = 5000;

    const int MAX_CACHED_GLYPHS = 100;

    internal GlyphTable() {
        this.cached = 0;
        this.hmt = null;
        this.maxp = null;
    }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.loca = ttf.IndexToLocation;
        this.numGlyphs = ttf.NumberOfGlyphs;
        if (this.numGlyphs < MAX_CACHE_SIZE) {
            this.glyphs = new GlyphData[this.numGlyphs];
        }
        var dataBytes = data.Read((int)Length);
        using (var read = new RandomAccessReadBuffer(dataBytes)) {
            this.data = new RandomAccessReadDataStream(read);
        }
        this.hmt = ttf.HorizontalMetrics;
        this.maxp = ttf.MaximumProfile;
        base.initialized = true;
    }

    public virtual void SetGlyphs(GlyphData[] glyphsValue) {
        this.glyphs = glyphsValue;
    }

    public virtual GlyphData GetGlyph(int gid) {
        return GetGlyph(gid, 0);
    }

    internal virtual GlyphData GetGlyph(int gid, int level) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (gid < 0 || gid >= this.numGlyphs) {
            return null;
        }
        if (this.glyphs != null && this.glyphs[gid] != null) {
            return this.glyphs[gid];
        }
        GlyphData glyph;
        lock (this.data) {
            var offsets = this.loca.Offsets;
            if (offsets[gid] == offsets[gid + 1] || offsets[gid] == this.data.OriginalDataSize) {
                glyph = new GlyphData();
                glyph.InitEmptyData();
            } else {
                var currentPosition = this.data.CurrentPosition;
                this.data.Seek(offsets[gid]);
                glyph = GetGlyphData(gid, level);
                this.data.Seek(currentPosition);
            }
            if (this.glyphs != null && this.glyphs[gid] == null && this.cached < MAX_CACHED_GLYPHS) {
                this.glyphs[gid] = glyph;
                ++this.cached;
            }
            return glyph;
        }
    }

    GlyphData GetGlyphData(int gid, int level) {
        if (level > this.maxp.MaxComponentDepth) {
            throw new IOException(
                $"composite glyph maximum level ({this.maxp.MaxComponentDepth}) reached"
            );
        }
        var glyph = new GlyphData();
        int leftSideBearing = this.hmt == null ? 0 : this.hmt.GetLeftSideBearing(gid);
        glyph.InitData(this, this.data, leftSideBearing, level);
        if (glyph.Description.IsComposite) {
            glyph.Description.Resolve();
        }
        return glyph;
    }
}
