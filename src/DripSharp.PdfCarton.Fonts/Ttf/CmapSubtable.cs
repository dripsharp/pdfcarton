// Mechanically translated from: org/apache/fontbox/ttf/CmapSubtable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class CmapSubtable : ICmapLookup {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(CmapSubtable));

    const long LEAD_OFFSET = unchecked(55296L - (65536 >> 10));

    const long SURROGATE_OFFSET = unchecked(unchecked(65536L - (55296 << 10)) - 56320);

    // As many as Unicode has. No valid subtable maps more codes, or has more groups.
    const int MAX_CODES = 0x110000;

    int platformId = default;

    int platformEncodingId = default;

    long subTableOffset = default;

    // An entry of a map takes more memory than this many ints.
    const int INTS_PER_ENTRY = 8;

    int[] glyphIdToCharacterCode = null;

    IDictionary<int, IList<int>> glyphIdToCharacterCodeMultiple =
        JavaCompat.NewJavaDictionary<int, IList<int>>();

    IDictionary<int, int> characterCodeToGlyphId = JavaCompat.EmptyMap<int, int>();

    // Formats 12 and 13 use this instead of the maps.
    CmapRanges ranges = null;

    internal long SubtableOffset => this.subTableOffset;

    internal virtual void InitData(TTFDataStream data) {
        this.platformId = data.ReadUnsignedShort();
        this.platformEncodingId = data.ReadUnsignedShort();
        this.subTableOffset = data.ReadUnsignedInt();
    }

    internal virtual void InitSubtable(CmapTable cmap, int numGlyphs, TTFDataStream data) {
        data.Seek(cmap.Offset + this.subTableOffset);
        var subtableFormat = data.ReadUnsignedShort();
        long length;
        long version;
        if (subtableFormat < 8) {
            length = data.ReadUnsignedShort();
            version = data.ReadUnsignedShort();
        } else {
            data.ReadUnsignedShort();
            length = data.ReadUnsignedInt();
            version = data.ReadUnsignedInt();
        }
        switch (subtableFormat) {
            case 0:
                ProcessSubtype0(cmap, data);
                break;
            case 2:
                ProcessSubtype2(cmap, data, numGlyphs);
                break;
            case 4:
                ProcessSubtype4(cmap, data, numGlyphs);
                break;
            case 6:
                ProcessSubtype6(cmap, data, numGlyphs);
                break;
            case 8:
                ProcessSubtype8(cmap, data, numGlyphs);
                break;
            case 10:
                ProcessSubtype10(data, numGlyphs);
                break;
            case 12:
                ProcessSubtype12(cmap, data, numGlyphs);
                break;
            case 13:
                ProcessSubtype13(cmap, data, numGlyphs);
                break;
            case 14:
                ProcessSubtype14(data, numGlyphs);
                break;
            default:
                throw new IOException($"Unknown cmap format:{subtableFormat}");
        }
    }

    /// <summary>Uses what was read for another record with the same offset.</summary>
    internal void ShareSubtable(CmapSubtable other) {
        this.glyphIdToCharacterCode = other.glyphIdToCharacterCode;
        this.glyphIdToCharacterCodeMultiple = other.glyphIdToCharacterCodeMultiple;
        this.characterCodeToGlyphId = other.characterCodeToGlyphId;
        this.ranges = other.ranges;
    }

    internal virtual void ProcessSubtype8(CmapTable cmap, TTFDataStream data, int numGlyphs) {
        cmap.CountEntries(8192 / INTS_PER_ENTRY);
        var is32 = data.ReadUnsignedByteArray(8192);
        var nbGroups = data.ReadUnsignedInt();
        if (nbGroups > 65536) {
            throw new IOException("CMap ( Subtype8 ) is invalid");
        }
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(cmap, numGlyphs);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>();
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        // Groups may overlap, so each could map all the codes again.
        long codes = 0;
        for (long i = 0; i < nbGroups; ++i) {
            PageBudget.Check();
            var firstCode = data.ReadUnsignedInt();
            var endCode = data.ReadUnsignedInt();
            var startGlyph = data.ReadUnsignedInt();
            if (firstCode > endCode || 0 > firstCode) {
                throw new IOException("Range invalid");
            }
            var groupCodes = endCode - firstCode + 1;
            codes += groupCodes;
            CheckCodes(codes);
            cmap.CountEntries(groupCodes);
            for (long j = firstCode; j <= endCode; ++j) {
                if (j > int.MaxValue) {
                    throw new IOException($"[Sub Format 8] Invalid character code {j}");
                }
                if ((int)j / 8 >= is32.Length) {
                    throw new IOException($"[Sub Format 8] Invalid character code {j}");
                }
                int currentCharCode;
                if ((is32[(int)j / 8] & (1 << ((int)j % 8))) == 0) {
                    currentCharCode = (int)j;
                } else {
                    var lead = LEAD_OFFSET + (j >> 10);
                    var trail = 56320 + (j & 1023);
                    var codepoint = (lead << 10) + trail + SURROGATE_OFFSET;
                    if (codepoint > int.MaxValue) {
                        throw new IOException($"[Sub Format 8] Invalid character code {codepoint}");
                    }
                    currentCharCode = (int)codepoint;
                }
                var glyphIndex = startGlyph + (j - firstCode);
                if (glyphIndex >= numGlyphs || glyphIndex > int.MaxValue) {
                    throw new IOException("CMap contains an invalid glyph index");
                }
                this.glyphIdToCharacterCode[(int)glyphIndex] = currentCharCode;
                this.characterCodeToGlyphId[currentCharCode] = (int)glyphIndex;
            }
        }
    }

    internal virtual void ProcessSubtype10(TTFDataStream data, int numGlyphs) {
        var startCode = data.ReadUnsignedInt();
        var numChars = data.ReadUnsignedInt();
        if (numChars > int.MaxValue) {
            throw new IOException("Invalid number of Characters");
        }
        if (startCode < 0
            || startCode > 1114111
            || startCode + numChars > 1114111
            || (startCode + numChars >= 55296 && startCode + numChars <= 57343)
        ) {
            throw new IOException(
                $"Invalid character codes, {JavaCompat.JavaStringFormat("startCode: 0x%X, numChars: %d",
        startCode, numChars)}"
            );
        }
    }

    internal virtual void ProcessSubtype12(CmapTable cmap, TTFDataStream data, int numGlyphs) {
        var nbGroups = data.ReadUnsignedInt();
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        CheckCodes(nbGroups);
        cmap.CountEntries(nbGroups);
        var groups = new List<CmapRanges.Range>();
        for (long i = 0; i < nbGroups; ++i) {
            PageBudget.Check();
            var firstCode = data.ReadUnsignedInt();
            var endCode = data.ReadUnsignedInt();
            var startGlyph = data.ReadUnsignedInt();
            if (firstCode < 0 || firstCode > 1114111 || (firstCode >= 55296 && firstCode <= 57343)) {
                throw new IOException(
                    $"Invalid character code {JavaCompat.JavaStringFormat("0x%X",
          firstCode)}"
                );
            }
            if ((endCode > 0 && endCode < firstCode)
                || endCode > 1114111
                || (endCode >= 55296 && endCode <= 57343)
            ) {
                throw new IOException(
                    $"Invalid character code {JavaCompat.JavaStringFormat("0x%X", endCode)}"
                );
            }
            if (endCode < firstCode) {
                continue;
            }
            // The group ends where the glyphs do.
            var lastCode = Math.Min(endCode, firstCode + (numGlyphs - 1 - startGlyph));
            if (lastCode < endCode) {
                LOG.LogWarning("Format 12 cmap contains an invalid glyph index");
            }
            if (lastCode >= firstCode) {
                groups.Add(new CmapRanges.Range((int)firstCode, (int)lastCode, (int)startGlyph));
            }
        }
        this.ranges = new CmapRanges(groups, consecutive: true);
    }

    internal virtual void ProcessSubtype13(CmapTable cmap, TTFDataStream data, int numGlyphs) {
        var nbGroups = data.ReadUnsignedInt();
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        CheckCodes(nbGroups);
        cmap.CountEntries(nbGroups);
        var groups = new List<CmapRanges.Range>();
        for (long i = 0; i < nbGroups; ++i) {
            PageBudget.Check();
            var firstCode = data.ReadUnsignedInt();
            var endCode = data.ReadUnsignedInt();
            var glyphId = data.ReadUnsignedInt();
            if (glyphId >= numGlyphs) {
                LOG.LogWarning("Format 13 cmap contains an invalid glyph index");
                break;
            }
            if (firstCode < 0 || firstCode > 1114111 || (firstCode >= 55296 && firstCode <= 57343)) {
                throw new IOException(
                    $"Invalid character code {JavaCompat.JavaStringFormat("0x%X",
          firstCode)}"
                );
            }
            if ((endCode > 0 && endCode < firstCode)
                || endCode > 1114111
                || (endCode >= 55296 && endCode <= 57343)
            ) {
                throw new IOException(
                    $"Invalid character code {JavaCompat.JavaStringFormat("0x%X", endCode)}"
                );
            }
            if (endCode >= firstCode) {
                groups.Add(new CmapRanges.Range((int)firstCode, (int)endCode, (int)glyphId));
            }
        }
        this.ranges = new CmapRanges(groups, consecutive: false);
    }

    internal virtual void ProcessSubtype14(TTFDataStream data, int numGlyphs) {
        LOG.LogWarning("Format 14 cmap table is not supported and will be ignored");
    }

    internal virtual void ProcessSubtype6(CmapTable cmap, TTFDataStream data, int numGlyphs) {
        var firstCode = data.ReadUnsignedShort();
        var entryCount = data.ReadUnsignedShort();
        if (entryCount == 0) {
            return;
        }
        cmap.CountEntries(entryCount);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(entryCount);
        var glyphIdArray = data.ReadUnsignedShortArray(entryCount);
        int maxGlyphId = 0;
        for (int i = 0; i < entryCount; i++) {
            maxGlyphId = Math.Max(maxGlyphId, glyphIdArray[i]);
            this.characterCodeToGlyphId[firstCode + i] = glyphIdArray[i];
        }
        BuildGlyphIdToCharacterCodeLookup(cmap, maxGlyphId);
    }

    internal virtual void ProcessSubtype4(CmapTable cmap, TTFDataStream data, int numGlyphs) {
        var segCountX2 = data.ReadUnsignedShort();
        var segCount = segCountX2 / 2;
        cmap.CountEntries(segCount);
        var searchRange = data.ReadUnsignedShort();
        var entrySelector = data.ReadUnsignedShort();
        var rangeShift = data.ReadUnsignedShort();
        var endCount = data.ReadUnsignedShortArray(segCount);
        var reservedPad = data.ReadUnsignedShort();
        var startCount = data.ReadUnsignedShortArray(segCount);
        var idDelta = data.ReadUnsignedShortArray(segCount);
        var idRangeOffsetPosition = data.CurrentPosition;
        var idRangeOffset = data.ReadUnsignedShortArray(segCount);
        // Segments may overlap, so a few bytes for each could map all the codes again.
        long codes = 0;
        for (int i = 0; i < segCount; i++) {
            if (startCount[i] != 65535 && endCount[i] != 65535) {
                codes += Math.Max(0, endCount[i] - startCount[i] + 1);
            }
        }
        CheckCodes(codes);
        cmap.CountEntries(codes);
        this.characterCodeToGlyphId =
            JavaCompat.NewJavaDictionary<int, int>((int)Math.Min(codes, numGlyphs));
        int maxGlyphId = 0;
        for (int i = 0; i < segCount; i++) {
            PageBudget.Check();
            var start = startCount[i];
            var end = endCount[i];
            if (start != 65535 && end != 65535) {
                var delta = idDelta[i];
                var rangeOffset = idRangeOffset[i];
                var segmentRangeOffset = idRangeOffsetPosition + i * 2L + rangeOffset;
                for (int j = start; j <= end; j++) {
                    if (rangeOffset == 0) {
                        var glyphid = j + delta & 65535;
                        maxGlyphId = Math.Max(glyphid, maxGlyphId);
                        this.characterCodeToGlyphId[j] = glyphid;
                    } else {
                        var glyphOffset = segmentRangeOffset + (j - start) * 2L;
                        data.Seek(glyphOffset);
                        var glyphIndex = data.ReadUnsignedShort();
                        if (glyphIndex != 0) {
                            glyphIndex = glyphIndex + delta & 65535;
                            maxGlyphId = Math.Max(glyphIndex, maxGlyphId);
                            this.characterCodeToGlyphId[j] = glyphIndex;
                        }
                    }
                }
            }
        }
        if (this.characterCodeToGlyphId.Count == 0) {
            LOG.LogWarning("cmap format 4 subtable is empty");
            return;
        }
        BuildGlyphIdToCharacterCodeLookup(cmap, maxGlyphId);
    }

    static void CheckCodes(long count) {
        if (count > MAX_CODES) {
            throw new LimitExceededException($"cmap subtable maps more than {MAX_CODES} codes");
        }
    }

    void BuildGlyphIdToCharacterCodeLookup(CmapTable cmap, int maxGlyphId) {
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(cmap, maxGlyphId + 1);
        JavaCompat.ForEach(
            this.characterCodeToGlyphId,
            (key, value) => {
                if (this.glyphIdToCharacterCode[value] == -1) {
                    this.glyphIdToCharacterCode[value] = JavaCompat.UnboxObject<int>(key);
                } else {
                    var mappedValues =
                        JavaCompat.MapGet(this.glyphIdToCharacterCodeMultiple, value);
                    if (mappedValues == null) {
                        mappedValues = new List<int>(2);
                        this.glyphIdToCharacterCodeMultiple[value] = mappedValues;
                        mappedValues.Add(this.glyphIdToCharacterCode[value]);
                        this.glyphIdToCharacterCode[value] = int.MinValue;
                    }
                    mappedValues.Add(key);
                }
            }
        );
    }

    internal virtual void ProcessSubtype2(CmapTable cmap, TTFDataStream data, int numGlyphs) {
        cmap.CountEntries(256 / INTS_PER_ENTRY);
        var subHeaderKeys = new int[256];
        int maxSubHeaderIndex = 0;
        for (int i = 0; i < 256; i++) {
            subHeaderKeys[i] = data.ReadUnsignedShort();
            maxSubHeaderIndex = Math.Max(maxSubHeaderIndex, subHeaderKeys[i] / 8);
        }
        cmap.CountEntries(maxSubHeaderIndex + 1);
        var subHeaders = new SubHeader[(maxSubHeaderIndex + 1)];
        for (int i = 0; i <= maxSubHeaderIndex; ++i) {
            var firstCode = data.ReadUnsignedShort();
            var entryCount = data.ReadUnsignedShort();
            var idDelta = data.ReadSignedShort();
            var idRangeOffset = data.ReadUnsignedShort() - (maxSubHeaderIndex + 1 - i - 1) * 8 - 2;
            subHeaders[i] = new SubHeader(firstCode, entryCount, idDelta, idRangeOffset);
        }
        var startGlyphIndexOffset = data.CurrentPosition;
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(cmap, numGlyphs);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>();
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        // The codes and glyphs of subheaders may overlap, so each could map 65535 codes again.
        long codes = 0;
        foreach (var subHeader in subHeaders) {
            codes += subHeader.EntryCount;
        }
        CheckCodes(codes);
        cmap.CountEntries(codes);
        ISet<int> logged = new HashSet<int>();
        bool maxLoggingReached = false;
        for (int i = 0; i <= maxSubHeaderIndex; ++i) {
            PageBudget.Check();
            var sh = subHeaders[i];
            var firstCode = sh.FirstCode;
            var idRangeOffset = sh.IdRangeOffset;
            int idDelta = sh.IdDelta;
            var entryCount = sh.EntryCount;
            data.Seek(startGlyphIndexOffset + idRangeOffset);
            for (int j = 0; j < entryCount; ++j) {
                var charCode = i;
                charCode = (charCode << 8) + firstCode + j;
                var p = data.ReadUnsignedShort();
                if (p > 0) {
                    p = (p + idDelta) % 65536;
                    if (p < 0) {
                        p += 65536;
                    }
                }
                if (p >= numGlyphs) {
                    if (!maxLoggingReached && !logged.Contains(p)) {
                        LOG.LogWarning(
                            "glyphId {P} for charcode {CharCode} ignored, numGlyphs is {NumGlyphs}",
                            p,
                            charCode,
                            numGlyphs
                        );
                        logged.Add(p);
                        if (logged.Count > 10) {
                            LOG.LogWarning("too many bad glyphIds, more won't be reported for this table");
                            maxLoggingReached = true;
                        }
                    }
                    continue;
                }
                this.glyphIdToCharacterCode[p] = charCode;
                this.characterCodeToGlyphId[charCode] = p;
            }
        }
    }

    internal virtual void ProcessSubtype0(CmapTable cmap, TTFDataStream data) {
        cmap.CountEntries(256);
        var glyphMapping = data.Read(256);
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(cmap, 256);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(glyphMapping.Length);
        for (int i = 0; i < glyphMapping.Length; i++) {
            var glyphIndex = (int)glyphMapping[i];
            this.glyphIdToCharacterCode[glyphIndex] = i;
            this.characterCodeToGlyphId[i] = glyphIndex;
        }
    }

    static int[] NewGlyphIdToCharacterCode(CmapTable cmap, int size) {
        cmap.CountEntries(size / INTS_PER_ENTRY);
        var gidToCode = new int[size];
        JavaCompat.Fill(gidToCode, -1);
        return gidToCode;
    }

    public virtual int PlatformEncodingId {
        get => this.platformEncodingId;
        set => this.platformEncodingId = value;
    }

    public virtual int PlatformId {
        get => this.platformId;
        set => this.platformId = value;
    }

    public virtual int GetGlyphId(int characterCode) {
        if (this.ranges != null) {
            return this.ranges.GetGlyphId(characterCode);
        }
        var glyphId = JavaCompat.MapGetNullable(this.characterCodeToGlyphId, characterCode);
        return glyphId == null ? 0 : glyphId.Value;
    }

    int GetCharCode(int gid) {
        if (gid < 0 || this.glyphIdToCharacterCode == null || gid >= this.glyphIdToCharacterCode.Length) {
            return -1;
        }
        return this.glyphIdToCharacterCode[gid];
    }

    public virtual IList<int> GetCharCodes(int gid) {
        if (this.ranges != null) {
            return this.ranges.GetCharCodes(gid);
        }
        var code = GetCharCode(gid);
        if (code == -1) {
            return null;
        }
        IList<int> codes = null;
        if (code == int.MinValue) {
            var mappedValues = JavaCompat.MapGet(this.glyphIdToCharacterCodeMultiple, gid);
            if (mappedValues != null) {
                codes = new List<int>(mappedValues);
                JavaCompat.SortList(codes);
            }
        } else {
            codes = JavaCompat.ListOf(code);
        }
        return codes;
    }

    public override string ToString() {
        return $"{{{PlatformId} {PlatformEncodingId}}}";
    }

    internal class SubHeader {
        internal readonly int firstCode = default;

        internal readonly int entryCount = default;

        internal readonly short idDelta = default;

        internal readonly int idRangeOffset = default;

        internal SubHeader(
            int firstCodeValue,
            int entryCountValue,
            short idDeltaValue,
            int idRangeOffsetValue
        ) {
            this.firstCode = firstCodeValue;
            this.entryCount = entryCountValue;
            this.idDelta = idDeltaValue;
            this.idRangeOffset = idRangeOffsetValue;
        }

        internal int FirstCode => this.firstCode;

        internal int EntryCount => this.entryCount;

        internal short IdDelta => this.idDelta;

        internal int IdRangeOffset => this.idRangeOffset;
    }
}
