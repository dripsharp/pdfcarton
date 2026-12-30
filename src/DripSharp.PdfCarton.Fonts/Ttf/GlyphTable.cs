// Mechanically translated from: org/apache/fontbox/ttf/GlyphTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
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

    /// <summary>Far deeper than any real font. The font's own limit can be 65535.</summary>
    const int MAX_COMPONENT_DEPTH = 16;

    /// <summary>For one glyph, with the components of its components and so on.</summary>
    const int MAX_COMPONENTS = 4096;

    int componentsRead;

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
        this.data = new RandomAccessReadDataStream(dataBytes);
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
            if (level == 0) {
                this.componentsRead = 0;
            }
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
        var maxLevel = Math.Min(this.maxp.MaxComponentDepth, MAX_COMPONENT_DEPTH);
        if (level > maxLevel) {
            throw new IOException($"composite glyph maximum level ({maxLevel}) reached");
        }
        var glyph = new GlyphData();
        int leftSideBearing = this.hmt == null ? 0 : this.hmt.GetLeftSideBearing(gid);
        glyph.InitData(this, this.data, leftSideBearing, level);
        return glyph;
    }

    /// <summary>Called for every component, before it is read. Throws if the glyph has too many.</summary>
    internal void CountComponent() {
        PageBudget.Check();
        if (++this.componentsRead > MAX_COMPONENTS) {
            throw new LimitExceededException($"Composite glyph has more than {MAX_COMPONENTS} components");
        }
    }
}
