// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDCIDFontType2Embedder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

sealed class PDCIDFontType2Embedder : TrueTypeEmbedder {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDCIDFontType2Embedder));

    readonly PDDocument document = null;

    readonly PDType0Font parent = null;

    readonly COSDictionary dict = null;

    readonly COSDictionary cidFont = null;

    readonly bool vertical = default;

    internal PDCIDFontType2Embedder(
        PDDocument document,
        COSDictionary dict,
        TrueTypeFont ttf,
        bool embedSubset,
        PDType0Font parent,
        bool vertical
    )
        : base(document, dict, ttf, embedSubset) {
        this.document = document;
        this.dict = dict;
        this.parent = parent;
        this.vertical = vertical;
        dict.SetItem(COSName.Subtype, COSName.Type0);
        dict.SetName(COSName.BaseFont, base.fontDescriptor.FontName);
        dict.SetItem(
            COSName.Encoding,
            vertical ? (COSBase)COSName.IdentityV : (COSBase)COSName.IdentityH
        );
        this.cidFont = CreateCIDFont();
        var descendantFonts = new COSArray();
        descendantFonts.Add(this.cidFont);
        dict.SetItem(COSName.DescendantFonts, descendantFonts);
        if (!embedSubset) {
            BuildToUnicodeCMap((IDictionary<int, int>)null);
        }
    }

    protected internal override void BuildSubset(
        Stream ttfSubset,
        string tag,
        IDictionary<int, int> gidToCid
    ) {
        var cidToGid = new JavaTreeMap<int, int>();
        JavaCompat.ForEach(
            gidToCid,
            (newGID, oldGID) => JavaCompat.MapPut(cidToGid, oldGID, newGID)
        );
        BuildToUnicodeCMap(gidToCid);
        if (this.vertical) {
            BuildVerticalMetrics(cidToGid);
        }
        BuildFontFile2(ttfSubset);
        AddNameTag(tag);
        BuildWidths(cidToGid);
        BuildCIDToGIDMap(cidToGid);
        BuildCIDSet(cidToGid);
    }

    void BuildToUnicodeCMap(IDictionary<int, int> newGIDToOldCID) {
        IDictionary<int, int> inputCodePointByGID = JavaCompat.NewJavaDictionary<int, int>();
        foreach (var codePoint in SubsetCodePoints) {
            var inputGid = base.CmapLookup.GetGlyphId(codePoint);
            if (inputGid > 0) {
                JavaCompat.MapPutIfAbsent(inputCodePointByGID, inputGid, codePoint);
            }
        }
        var toUniWriter = new ToUnicodeWriter();
        bool hasSurrogates = false;
        for (int gid = 1, max = base.Ttf.MaximumProfile.NumGlyphs; gid <= max; gid++) {
            int cid;
            if (newGIDToOldCID != null) {
                if (!newGIDToOldCID.ContainsKey(gid)) {
                    continue;
                } else {
                    cid =
                        JavaCompat.UnboxObject<int>(JavaCompat.MapGetNullable(newGIDToOldCID, gid));
                }
            } else {
                cid = gid;
            }
            var codes = base.CmapLookup.GetCharCodes(cid);
            var inputCodePoint = JavaCompat.MapGetNullable(inputCodePointByGID, cid);
            if (inputCodePoint != null || codes != null) {
                var codePoint = JavaCompat.UnboxObject<int>(
                    inputCodePoint != null ? inputCodePoint : (int?)codes[0]
                );
                if (codePoint > 65535) {
                    hasSurrogates = true;
                }
                toUniWriter.Add(cid, JavaCompat.NewString(new int[] { codePoint }, 0, 1));
            }
        }
        var @out = new JavaByteArrayOutputStream();
        toUniWriter.WriteTo(@out);
        Stream cMapStream = JavaCompat.NewMemoryStream(@out.ToArray());
        var stream = new PDStream(this.document, cMapStream, COSName.FlateDecode);
        if (hasSurrogates) {
            var version = this.document.Version;
            if (version < 1.5D) {
                this.document.Version = 1.5F;
            }
        }
        this.dict.SetItem(COSName.ToUnicode, stream);
    }

    COSDictionary ToCIDSystemInfo(string registry, string ordering, int supplement) {
        var info = new COSDictionary();
        info.SetString(COSName.Registry, registry);
        info.SetString(COSName.Ordering, ordering);
        info.SetInt(COSName.Supplement, supplement);
        return info;
    }

    COSDictionary CreateCIDFont() {
        var cidFont = new COSDictionary();
        cidFont.SetItem(COSName.Type, COSName.Font);
        cidFont.SetItem(COSName.Subtype, COSName.CidFontType2);
        cidFont.SetName(COSName.BaseFont, base.fontDescriptor.FontName);
        var info = ToCIDSystemInfo("Adobe", "Identity", 0);
        cidFont.SetItem(COSName.Cidsysteminfo, info);
        cidFont.SetItem(COSName.FontDesc, base.fontDescriptor.COSObject);
        BuildWidths(cidFont);
        if (this.vertical) {
            BuildVerticalMetrics(cidFont);
        }
        if (base.Ttf is OpenTypeFont && !NeedsSubset) {
            CheckForCidGidIdentity();
        }
        cidFont.SetItem(COSName.CidToGidMap, COSName.Identity);
        return cidFont;
    }

    void CheckForCidGidIdentity() {
        var otf = (OpenTypeFont)base.Ttf;
        var cffTable = otf.CFF;
        if (cffTable == null) {
            return;
        }
        var cff = cffTable.Font;
        if (cff is not CFFCIDFont) {
            return;
        }
        var charset = cff.Charset;
        if (charset == null) {
            return;
        }
        var glyphCount = otf.NumberOfGlyphs;
        for (int gid = 0; gid < glyphCount; gid++) {
            var cid = charset.GetCIDForGID(gid);
            if (gid != cid) {
                throw new InvalidOperationException(
                    $"CID and GID not identical: CID {cid} != GID {gid}, use a ttf font instead"
                );
            }
        }
    }

    void AddNameTag(string tag) {
        var name = base.fontDescriptor.FontName;
        var newName = $"{tag}{name}";
        this.dict.SetName(COSName.BaseFont, newName);
        base.fontDescriptor.FontName = newName;
        this.cidFont.SetName(COSName.BaseFont, newName);
    }

    void BuildCIDToGIDMap(JavaTreeMap<int, int> cidToGid) {
        var cidMax = JavaCompat.UnboxObject<int>(JavaCompat.SortedLastKey(cidToGid));
        var buffer = new byte[(cidMax * 2 + 2)];
        int bi = 0;
        for (int i = 0; i <= cidMax; i++) {
            var gid = JavaCompat.MapGetNullable(cidToGid, i);
            if (gid != null) {
                buffer[bi] = (byte)((gid.Value >> 8) & 255);
                buffer[bi + 1] = (byte)(gid.Value & 255);
            }
            bi += 2;
        }
        Stream input = JavaCompat.NewMemoryStream(buffer);
        var stream = new PDStream(this.document, input, COSName.FlateDecode);
        this.cidFont.SetItem(COSName.CidToGidMap, stream);
    }

    void BuildCIDSet(JavaTreeMap<int, int> cidToGid) {
        var cidMax = JavaCompat.UnboxObject<int>(JavaCompat.SortedLastKey(cidToGid));
        var bytes = new byte[(cidMax / 8 + 1)];
        for (int cid = 0; cid <= cidMax; cid++) {
            var mask = 1 << (7 - (cid % 8));
            JavaCompat.CompoundAssign(
                ref bytes[cid / 8],
                __dripsharpValue_327_13_0 => (byte)(__dripsharpValue_327_13_0 | mask)
            );
        }
        Stream input = JavaCompat.NewMemoryStream(bytes);
        var stream = new PDStream(this.document, input, COSName.FlateDecode);
        base.fontDescriptor.CIDSet = stream;
    }

    void BuildWidths(JavaTreeMap<int, int> cidToGid) {
        var scaling = 1000.0F / base.Ttf.Header.UnitsPerEm;
        var widths = new COSArray();
        var ws = new COSArray();
        int prev = int.MinValue;
        var horizontalMetricsTable = base.Ttf.HorizontalMetrics;
        foreach (var entry in JavaCompat.MapEntrySet(cidToGid)) {
            var cid = JavaCompat.UnboxObject<int>(entry.Key);
            var gid = JavaCompat.UnboxObject<int>(entry.Value);
            long width =
                JavaCompat.MathRoundFloat(horizontalMetricsTable.GetAdvanceWidth(gid) * scaling);
            if (width == 1000) {
                continue;
            }
            if (prev != cid - 1) {
                ws = new COSArray();
                widths.Add(COSInteger.Get(cid));
                widths.Add(ws);
            }
            ws.Add(COSInteger.Get(width));
            prev = cid;
        }
        this.cidFont.SetItem(COSName.W, widths);
    }

    bool BuildVerticalHeader(COSDictionary cidFont) {
        var vhea = base.Ttf.VerticalHeader;
        if (vhea == null) {
            LOG.LogWarning("Font to be subset is set to vertical, but has no 'vhea' table");
            return false;
        }
        var scaling = 1000.0F / base.Ttf.Header.UnitsPerEm;
        long v = JavaCompat.MathRoundFloat(vhea.Ascender * scaling);
        long w1 = JavaCompat.MathRoundFloat(-vhea.AdvanceHeightMax * scaling);
        if (v != 880 || w1 != -1000) {
            var cosDw2 = new COSArray();
            cosDw2.Add(COSInteger.Get(v));
            cosDw2.Add(COSInteger.Get(w1));
            cidFont.SetItem(COSName.Dw2, cosDw2);
        }
        return true;
    }

    void BuildVerticalMetrics(JavaTreeMap<int, int> cidToGid) {
        if (!BuildVerticalHeader(this.cidFont)) {
            return;
        }
        var scaling = 1000.0F / base.Ttf.Header.UnitsPerEm;
        var vhea = base.Ttf.VerticalHeader;
        var vmtx = base.Ttf.VerticalMetrics;
        var glyf = base.Ttf.Glyph;
        var hmtx = base.Ttf.HorizontalMetrics;
        long v_y = JavaCompat.MathRoundFloat(vhea.Ascender * scaling);
        long w1 = JavaCompat.MathRoundFloat(-vhea.AdvanceHeightMax * scaling);
        var heights = new COSArray();
        var w2 = new COSArray();
        int prev = int.MinValue;
        var keys = JavaCompat.MapKeySet(cidToGid);
        foreach (var cid in keys) {
            var glyph = glyf.GetGlyph(cid);
            if (glyph == null) {
                continue;
            }
            long height =
                JavaCompat.MathRoundFloat((glyph.YMaximum + vmtx.GetTopSideBearing(cid)) * scaling);
            long advance = JavaCompat.MathRoundFloat(-vmtx.GetAdvanceHeight(cid) * scaling);
            if (height == v_y && advance == w1) {
                continue;
            }
            if (prev != cid - 1) {
                w2 = new COSArray();
                heights.Add(COSInteger.Get(cid));
                heights.Add(w2);
            }
            w2.Add(COSInteger.Get(advance));
            long width = JavaCompat.MathRoundFloat(hmtx.GetAdvanceWidth(cid) * scaling);
            w2.Add(COSInteger.Get(width / 2));
            w2.Add(COSInteger.Get(height));
            prev = cid;
        }
        this.cidFont.SetItem(COSName.W2, heights);
    }

    void BuildWidths(COSDictionary cidFont) {
        var cidMax = base.Ttf.NumberOfGlyphs;
        var gidwidths = new int[(cidMax * 2)];
        var horizontalMetricsTable = base.Ttf.HorizontalMetrics;
        for (int cid = 0; cid < cidMax; cid++) {
            gidwidths[cid * 2] = cid;
            gidwidths[cid * 2 + 1] = horizontalMetricsTable.GetAdvanceWidth(cid);
        }
        cidFont.SetItem(COSName.W, GetWidths(gidwidths));
    }

    internal sealed class State {
        [JavaEnumName("FIRST")]
        [JavaEnumOrdinal(0)]
        public static readonly State First = new State();

        [JavaEnumName("BRACKET")]
        [JavaEnumOrdinal(1)]
        public static readonly State Bracket = new State();

        [JavaEnumName("SERIAL")]
        [JavaEnumOrdinal(2)]
        public static readonly State Serial = new State();

        State() { }

        public static State[] Values() => JavaCompat.EnumValues<State>();

        public static State ValueOf(string name) => JavaCompat.EnumValueOf<State>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    COSArray GetWidths(int[] widths) {
        if (widths.Length < 2) {
            throw new ArgumentException("length of widths must be >= 2");
        }
        var scaling = 1000.0F / base.Ttf.Header.UnitsPerEm;
        long lastCid = widths[0];
        long lastValue = JavaCompat.MathRoundFloat(widths[1] * scaling);
        var inner = new COSArray();
        var outer = new COSArray();
        outer.Add(COSInteger.Get(lastCid));
        var state = State.First;
        for (int i = 2; i < widths.Length - 1; i += 2) {
            long cid = widths[i];
            long value = JavaCompat.MathRoundFloat(widths[i + 1] * scaling);
            switch (JavaCompat.EnumOrdinal(state)) {
                case 0:
                    if (cid == lastCid + 1 && value == lastValue) {
                        state = State.Serial;
                    } else {
                        if (cid == lastCid + 1) {
                            state = State.Bracket;
                            inner = new COSArray();
                            inner.Add(COSInteger.Get(lastValue));
                        } else {
                            inner = new COSArray();
                            inner.Add(COSInteger.Get(lastValue));
                            outer.Add(inner);
                            outer.Add(COSInteger.Get(cid));
                        }
                    }
                    break;
                case 1:
                    if (cid == lastCid + 1 && value == lastValue) {
                        state = State.Serial;
                        outer.Add(inner);
                        outer.Add(COSInteger.Get(lastCid));
                    } else {
                        if (cid == lastCid + 1) {
                            inner.Add(COSInteger.Get(lastValue));
                        } else {
                            state = State.First;
                            inner.Add(COSInteger.Get(lastValue));
                            outer.Add(inner);
                            outer.Add(COSInteger.Get(cid));
                        }
                    }
                    break;
                case 2:
                    if (cid != lastCid + 1 || value != lastValue) {
                        outer.Add(COSInteger.Get(lastCid));
                        outer.Add(COSInteger.Get(lastValue));
                        outer.Add(COSInteger.Get(cid));
                        state = State.First;
                    }
                    break;
            }
            lastValue = value;
            lastCid = cid;
        }
        switch (JavaCompat.EnumOrdinal(state)) {
            case 0:
                inner = new COSArray();
                inner.Add(COSInteger.Get(lastValue));
                outer.Add(inner);
                break;
            case 1:
                inner.Add(COSInteger.Get(lastValue));
                outer.Add(inner);
                break;
            case 2:
                outer.Add(COSInteger.Get(lastCid));
                outer.Add(COSInteger.Get(lastValue));
                break;
        }
        return outer;
    }

    void BuildVerticalMetrics(COSDictionary cidFont) {
        if (!BuildVerticalHeader(cidFont)) {
            return;
        }
        var cidMax = base.Ttf.NumberOfGlyphs;
        var gidMetrics = new int[(cidMax * 4)];
        var glyphTable = base.Ttf.Glyph;
        var verticalMetricsTable = base.Ttf.VerticalMetrics;
        var htable = base.Ttf.HorizontalMetrics;
        for (int cid = 0; cid < cidMax; cid++) {
            var glyph = glyphTable.GetGlyph(cid);
            if (glyph == null) {
                gidMetrics[cid * 4] = int.MinValue;
            } else {
                gidMetrics[cid * 4] = cid;
                gidMetrics[cid * 4 + 1] = verticalMetricsTable.GetAdvanceHeight(cid);
                gidMetrics[cid * 4 + 2] = htable.GetAdvanceWidth(cid);
                gidMetrics[cid * 4 + 3] = glyph.YMaximum + verticalMetricsTable.GetTopSideBearing(cid);
            }
        }
        cidFont.SetItem(COSName.W2, GetVerticalMetrics(gidMetrics));
    }

    COSArray GetVerticalMetrics(int[] values) {
        if (values.Length < 4) {
            throw new ArgumentException("length of values must be at least 4");
        }
        var scaling = 1000.0F / base.Ttf.Header.UnitsPerEm;
        long lastCid = values[0];
        long lastW1Value = JavaCompat.MathRoundFloat(-values[1] * scaling);
        long lastVxValue = JavaCompat.MathRoundFloat(values[2] * scaling / 2.0F);
        long lastVyValue = JavaCompat.MathRoundFloat(values[3] * scaling);
        var inner = new COSArray();
        var outer = new COSArray();
        outer.Add(COSInteger.Get(lastCid));
        var state = State.First;
        for (int i = 4; i < values.Length - 3; i += 4) {
            long cid = values[i];
            if (cid == int.MinValue) {
                continue;
            }
            long w1Value = JavaCompat.MathRoundFloat(-values[i + 1] * scaling);
            long vxValue = JavaCompat.MathRoundFloat(values[i + 2] * scaling / 2);
            long vyValue = JavaCompat.MathRoundFloat(values[i + 3] * scaling);
            switch (JavaCompat.EnumOrdinal(state)) {
                case 0:
                    if (cid == lastCid + 1
                        && w1Value == lastW1Value
                        && vxValue == lastVxValue
                        && vyValue == lastVyValue
                    ) {
                        state = State.Serial;
                    } else {
                        if (cid == lastCid + 1) {
                            state = State.Bracket;
                            inner = new COSArray();
                            inner.Add(COSInteger.Get(lastW1Value));
                            inner.Add(COSInteger.Get(lastVxValue));
                            inner.Add(COSInteger.Get(lastVyValue));
                        } else {
                            inner = new COSArray();
                            inner.Add(COSInteger.Get(lastW1Value));
                            inner.Add(COSInteger.Get(lastVxValue));
                            inner.Add(COSInteger.Get(lastVyValue));
                            outer.Add(inner);
                            outer.Add(COSInteger.Get(cid));
                        }
                    }
                    break;
                case 1:
                    if (cid == lastCid + 1
                        && w1Value == lastW1Value
                        && vxValue == lastVxValue
                        && vyValue == lastVyValue
                    ) {
                        state = State.Serial;
                        outer.Add(inner);
                        outer.Add(COSInteger.Get(lastCid));
                    } else {
                        if (cid == lastCid + 1) {
                            inner.Add(COSInteger.Get(lastW1Value));
                            inner.Add(COSInteger.Get(lastVxValue));
                            inner.Add(COSInteger.Get(lastVyValue));
                        } else {
                            state = State.First;
                            inner.Add(COSInteger.Get(lastW1Value));
                            inner.Add(COSInteger.Get(lastVxValue));
                            inner.Add(COSInteger.Get(lastVyValue));
                            outer.Add(inner);
                            outer.Add(COSInteger.Get(cid));
                        }
                    }
                    break;
                case 2:
                    if (cid != lastCid + 1
                        || w1Value != lastW1Value
                        || vxValue != lastVxValue
                        || vyValue != lastVyValue
                    ) {
                        outer.Add(COSInteger.Get(lastCid));
                        outer.Add(COSInteger.Get(lastW1Value));
                        outer.Add(COSInteger.Get(lastVxValue));
                        outer.Add(COSInteger.Get(lastVyValue));
                        outer.Add(COSInteger.Get(cid));
                        state = State.First;
                    }
                    break;
            }
            lastW1Value = w1Value;
            lastVxValue = vxValue;
            lastVyValue = vyValue;
            lastCid = cid;
        }
        switch (JavaCompat.EnumOrdinal(state)) {
            case 0:
                inner = new COSArray();
                inner.Add(COSInteger.Get(lastW1Value));
                inner.Add(COSInteger.Get(lastVxValue));
                inner.Add(COSInteger.Get(lastVyValue));
                outer.Add(inner);
                break;
            case 1:
                inner.Add(COSInteger.Get(lastW1Value));
                inner.Add(COSInteger.Get(lastVxValue));
                inner.Add(COSInteger.Get(lastVyValue));
                outer.Add(inner);
                break;
            case 2:
                outer.Add(COSInteger.Get(lastCid));
                outer.Add(COSInteger.Get(lastW1Value));
                outer.Add(COSInteger.Get(lastVxValue));
                outer.Add(COSInteger.Get(lastVyValue));
                break;
        }
        return outer;
    }

    public PDCIDFont CIDFont => new PDCIDFontType2(this.cidFont, this.parent, base.Ttf);
}
