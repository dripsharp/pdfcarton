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

public class CmapSubtable : CmapLookup {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(CmapSubtable));

    const long LEAD_OFFSET = unchecked(55296L - (65536 >> 10));

    const long SURROGATE_OFFSET = unchecked(unchecked(65536L - (55296 << 10)) - 56320);

    int platformId = default;

    int platformEncodingId = default;

    long subTableOffset = default;

    int[] glyphIdToCharacterCode = null;

    readonly IDictionary<int, IList<int>> glyphIdToCharacterCodeMultiple =
        JavaCompat.NewJavaDictionary<int, IList<int>>();

    IDictionary<int, int> characterCodeToGlyphId = JavaCompat.EmptyMap<int, int>();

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
            case var __case_93_14_0 when __case_93_14_0 == 0:
                ProcessSubtype0(data);
                break;
            case var __case_96_14_0 when __case_96_14_0 == 2:
                ProcessSubtype2(data, numGlyphs);
                break;
            case var __case_99_14_0 when __case_99_14_0 == 4:
                ProcessSubtype4(data, numGlyphs);
                break;
            case var __case_102_14_0 when __case_102_14_0 == 6:
                ProcessSubtype6(data, numGlyphs);
                break;
            case var __case_105_14_0 when __case_105_14_0 == 8:
                ProcessSubtype8(data, numGlyphs);
                break;
            case var __case_108_14_0 when __case_108_14_0 == 10:
                ProcessSubtype10(data, numGlyphs);
                break;
            case var __case_111_14_0 when __case_111_14_0 == 12:
                ProcessSubtype12(data, numGlyphs);
                break;
            case var __case_114_14_0 when __case_114_14_0 == 13:
                ProcessSubtype13(data, numGlyphs);
                break;
            case var __case_117_14_0 when __case_117_14_0 == 14:
                ProcessSubtype14(data, numGlyphs);
                break;
            default:
                throw new IOException($"Unknown cmap format:{subtableFormat}");
        }
    }

    internal virtual void ProcessSubtype8(TTFDataStream data, int numGlyphs) {
        var is32 = data.ReadUnsignedByteArray(8192);
        var nbGroups = data.ReadUnsignedInt();
        if (nbGroups > 65536) {
            throw new IOException("CMap ( Subtype8 ) is invalid");
        }
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(numGlyphs);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(numGlyphs);
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        for (long i = 0; i < nbGroups; ++i) {
            var firstCode = data.ReadUnsignedInt();
            var endCode = data.ReadUnsignedInt();
            var startGlyph = data.ReadUnsignedInt();
            if (firstCode > endCode || 0 > firstCode) {
                throw new IOException("Range invalid");
            }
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
                if (glyphIndex > numGlyphs || glyphIndex > int.MaxValue) {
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

    internal virtual void ProcessSubtype12(TTFDataStream data, int numGlyphs) {
        int maxGlyphId = 0;
        var nbGroups = data.ReadUnsignedInt();
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(numGlyphs);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(numGlyphs);
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        for (long i = 0; i < nbGroups; ++i) {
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
            for (long j = 0; j <= endCode - firstCode; ++j) {
                var glyphIndex = startGlyph + j;
                if (glyphIndex >= numGlyphs) {
                    LOG.LogWarning("Format 12 cmap contains an invalid glyph index");
                    break;
                }
                if (firstCode + j > 1114111) {
                    LOG.LogWarning("Format 12 cmap contains character beyond UCS-4");
                }
                maxGlyphId = Math.Max(maxGlyphId, (int)glyphIndex);
                this.characterCodeToGlyphId[(int)(firstCode + j)] = (int)glyphIndex;
            }
        }
        BuildGlyphIdToCharacterCodeLookup(maxGlyphId);
    }

    internal virtual void ProcessSubtype13(TTFDataStream data, int numGlyphs) {
        var nbGroups = data.ReadUnsignedInt();
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(numGlyphs);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(numGlyphs);
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        for (long i = 0; i < nbGroups; ++i) {
            var firstCode = data.ReadUnsignedInt();
            var endCode = data.ReadUnsignedInt();
            var glyphId = data.ReadUnsignedInt();
            if (glyphId > numGlyphs) {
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
            for (long j = 0; j <= endCode - firstCode; ++j) {
                if (firstCode + j > int.MaxValue) {
                    throw new IOException("Character Code greater than Integer.MAX_VALUE");
                }
                if (firstCode + j > 1114111) {
                    LOG.LogWarning("Format 13 cmap contains character beyond UCS-4");
                }
                this.glyphIdToCharacterCode[(int)glyphId] = (int)(firstCode + j);
                this.characterCodeToGlyphId[(int)(firstCode + j)] = (int)glyphId;
            }
        }
    }

    internal virtual void ProcessSubtype14(TTFDataStream data, int numGlyphs) {
        LOG.LogWarning("Format 14 cmap table is not supported and will be ignored");
    }

    internal virtual void ProcessSubtype6(TTFDataStream data, int numGlyphs) {
        var firstCode = data.ReadUnsignedShort();
        var entryCount = data.ReadUnsignedShort();
        if (entryCount == 0) {
            return;
        }
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(numGlyphs);
        var glyphIdArray = data.ReadUnsignedShortArray(entryCount);
        int maxGlyphId = 0;
        for (int i = 0; i < entryCount; i++) {
            maxGlyphId = Math.Max(maxGlyphId, glyphIdArray[i]);
            this.characterCodeToGlyphId[firstCode + i] = glyphIdArray[i];
        }
        BuildGlyphIdToCharacterCodeLookup(maxGlyphId);
    }

    internal virtual void ProcessSubtype4(TTFDataStream data, int numGlyphs) {
        var segCountX2 = data.ReadUnsignedShort();
        var segCount = segCountX2 / 2;
        var searchRange = data.ReadUnsignedShort();
        var entrySelector = data.ReadUnsignedShort();
        var rangeShift = data.ReadUnsignedShort();
        var endCount = data.ReadUnsignedShortArray(segCount);
        var reservedPad = data.ReadUnsignedShort();
        var startCount = data.ReadUnsignedShortArray(segCount);
        var idDelta = data.ReadUnsignedShortArray(segCount);
        var idRangeOffsetPosition = data.CurrentPosition;
        var idRangeOffset = data.ReadUnsignedShortArray(segCount);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(numGlyphs);
        int maxGlyphId = 0;
        for (int i = 0; i < segCount; i++) {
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
        BuildGlyphIdToCharacterCodeLookup(maxGlyphId);
    }

    void BuildGlyphIdToCharacterCodeLookup(int maxGlyphId) {
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(maxGlyphId + 1);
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

    internal virtual void ProcessSubtype2(TTFDataStream data, int numGlyphs) {
        var subHeaderKeys = new int[256];
        int maxSubHeaderIndex = 0;
        for (int i = 0; i < 256; i++) {
            subHeaderKeys[i] = data.ReadUnsignedShort();
            maxSubHeaderIndex = Math.Max(maxSubHeaderIndex, subHeaderKeys[i] / 8);
        }
        var subHeaders = new SubHeader[(maxSubHeaderIndex + 1)];
        for (int i = 0; i <= maxSubHeaderIndex; ++i) {
            var firstCode = data.ReadUnsignedShort();
            var entryCount = data.ReadUnsignedShort();
            var idDelta = data.ReadSignedShort();
            var idRangeOffset = data.ReadUnsignedShort() - (maxSubHeaderIndex + 1 - i - 1) * 8 - 2;
            subHeaders[i] = new SubHeader(firstCode, entryCount, idDelta, idRangeOffset);
        }
        var startGlyphIndexOffset = data.CurrentPosition;
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(numGlyphs);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(numGlyphs);
        if (numGlyphs == 0) {
            LOG.LogWarning("subtable has no glyphs");
            return;
        }
        ISet<int> logged = new HashSet<int>();
        bool maxLoggingReached = false;
        for (int i = 0; i <= maxSubHeaderIndex; ++i) {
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

    internal virtual void ProcessSubtype0(TTFDataStream data) {
        var glyphMapping = data.Read(256);
        this.glyphIdToCharacterCode = NewGlyphIdToCharacterCode(256);
        this.characterCodeToGlyphId = JavaCompat.NewJavaDictionary<int, int>(glyphMapping.Length);
        for (int i = 0; i < glyphMapping.Length; i++) {
            var glyphIndex = (int)glyphMapping[i];
            this.glyphIdToCharacterCode[glyphIndex] = i;
            this.characterCodeToGlyphId[i] = glyphIndex;
        }
    }

    int[] NewGlyphIdToCharacterCode(int size) {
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
