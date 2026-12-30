// Mechanically translated from: org/apache/fontbox/ttf/GlyphSubstitutionTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.Fonts.Ttf.Gsub;
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.Fonts.Ttf.Table.Common;
using DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyphSubstitutionTable : TTFTable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GlyphSubstitutionTable));

    public const string TableTag = "GSUB";

    /// <summary>
    /// Allowed on top of the numbers that the table has room for. A range of glyphs takes six bytes
    /// for up to 65536 of them, and ligatures are read again for each glyph that they start with.
    /// </summary>
    const int EXTRA_ENTRIES = 1 << 20;

    /// <summary>Far more than any real font has. A large table can come from a small file.</summary>
    const int MAX_ENTRIES = 1 << 22;

    IDictionary<string, ScriptTable> scriptList = null;

    FeatureListTable featureListTable = null;

    LookupListTable lookupListTable = null;

    readonly IDictionary<int, int> lookupCache;

    readonly IDictionary<int, int> reverseLookup;

    string lastUsedSupportedScript = null;

    IGsubData gsubData = null;

    // Only while the table is read. Offsets can lead to the same data any number of times.
    Dictionary<(Type Type, long Offset, int Variant), object> tablesRead = null;

    long entriesLeft;

    static readonly Regex WORDPATTERN = JavaCompat.CompileRegex("\\w{4}");

    internal GlyphSubstitutionTable() {
        this.lookupCache = JavaCompat.NewJavaDictionary<int, int>();
        this.reverseLookup = JavaCompat.NewJavaDictionary<int, int>();
    }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.tablesRead = new Dictionary<(Type Type, long Offset, int Variant), object>();
        this.entriesLeft = Math.Min(Length / 2 + EXTRA_ENTRIES, MAX_ENTRIES);
        try {
            ReadTables(data);
        } catch (LimitExceededException e) {
            // The glyphs of the font can still be used.
            LOG.LogWarning(e, "Leaving out the glyph substitutions of the font");
            this.scriptList = new JavaLinkedHashMap<string, ScriptTable>();
            this.featureListTable = new FeatureListTable(0, new FeatureRecord[0]);
            this.lookupListTable = new LookupListTable(0, new LookupTable[0]);
            this.gsubData = GsubDataStatics.NoDataFound;
        } finally {
            this.tablesRead = null;
        }
        base.initialized = true;
    }

    /// <summary>Call before keeping so many numbers of the table.</summary>
    void CountEntries(long count) {
        this.entriesLeft -= count;
        if (this.entriesLeft < 0) {
            throw new LimitExceededException("GSUB table has more entries than its length allows");
        }
    }

    /// <summary>
    /// Reads the table at the offset, or returns it if it was read before. The variant is
    /// whatever else the result depends on.
    /// </summary>
    T ReadOnce<T>(TTFDataStream data, long offset, int variant, Func<TTFDataStream, long, T> read)
        where T : class {
        var key = (typeof(T), offset, variant);
        if (this.tablesRead.TryGetValue(key, out var known)) {
            return (T)known;
        }
        CountEntries(2);
        var table = read(data, offset);
        this.tablesRead[key] = table;
        return table;
    }

    void ReadTables(TTFDataStream data) {
        var start = data.CurrentPosition;
        var majorVersion = data.ReadUnsignedShort();
        var minorVersion = data.ReadUnsignedShort();
        var scriptListOffset = data.ReadUnsignedShort();
        var featureListOffset = data.ReadUnsignedShort();
        var lookupListOffset = data.ReadUnsignedShort();
        long featureVariationsOffset = -1L;
        if (minorVersion == 1L) {
            featureVariationsOffset = data.ReadUnsignedInt();
        }
        this.scriptList = ReadScriptList(data, start + scriptListOffset);
        this.featureListTable = ReadFeatureList(data, start + featureListOffset);
        if (lookupListOffset > 0) {
            this.lookupListTable = ReadLookupList(data, start + lookupListOffset);
        } else {
            LOG.LogWarning("lookupListOffset is 0, LookupListTable is considered empty");
            this.lookupListTable = new LookupListTable(0, new LookupTable[0]);
        }
        var glyphSubstitutionDataExtractor = new GlyphSubstitutionDataExtractor();
        this.gsubData = glyphSubstitutionDataExtractor.GetGsubData(
            this.scriptList,
            this.featureListTable,
            this.lookupListTable
        );
    }

    IDictionary<string, ScriptTable> ReadScriptList(TTFDataStream data, long offset) {
        data.Seek(offset);
        var scriptCount = data.ReadUnsignedShort();
        CountEntries(3L * scriptCount);
        var scriptOffsets = new int[scriptCount];
        var scriptTags = new string[scriptCount];
        IDictionary<string, ScriptTable> resultScriptList =
            new JavaLinkedHashMap<string, ScriptTable>(scriptCount);
        for (int i = 0; i < scriptCount; i++) {
            scriptTags[i] = data.ReadString(4);
            scriptOffsets[i] = data.ReadUnsignedShort();
            if (scriptOffsets[i] < data.CurrentPosition - offset) {
                LOG.LogError(
                    "scriptOffsets[{I}]: {ScriptOffsets} implausible: data.getCurrentPosition() - offset = {Value}",
                    i,
                    scriptOffsets[i],
                    data.CurrentPosition - offset
                );
                return JavaCompat.UnmodifiableMap(
                    JavaCompat.CastDictionary<string, ScriptTable>(resultScriptList)
                );
            }
        }
        for (int i = 0; i < scriptCount; i++) {
            if (JavaCompat.MapGet(resultScriptList, scriptTags[i]) != null) {
                continue;
            }
            var scriptTable = ReadOnce(data, offset + scriptOffsets[i], 0, ReadScriptTable);
            resultScriptList[scriptTags[i]] = scriptTable;
        }
        return JavaCompat.UnmodifiableMap(
            JavaCompat.CastDictionary<string, ScriptTable>(resultScriptList)
        );
    }

    ScriptTable ReadScriptTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var defaultLangSysOffset = data.ReadUnsignedShort();
        var langSysCount = data.ReadUnsignedShort();
        CountEntries(3L * langSysCount);
        var langSysTags = new string[langSysCount];
        var langSysOffsets = new int[langSysCount];
        for (int i = 0; i < langSysCount; i++) {
            langSysTags[i] = data.ReadString(4);
            langSysOffsets[i] = data.ReadUnsignedShort();
            if (langSysOffsets[i] < data.CurrentPosition - offset) {
                LOG.LogError(
                    "langSysOffsets[{I}]: {LangSysOffsets} implausible: data.getCurrentPosition() - offset = {Value}",
                    i,
                    langSysOffsets[i],
                    data.CurrentPosition - offset
                );
                return new ScriptTable(
                    (LangSysTable)null,
                    new JavaLinkedHashMap<string, LangSysTable>()
                );
            }
            if (i > 0 && JavaCompat.StringCompareTo(langSysTags[i], langSysTags[i - 1]) < 0) {
                LOG.LogError(
                    "LangSysRecords not alphabetically sorted by LangSys tag: {LangSysTags} < {LangSysTags2}",
                    langSysTags[i],
                    langSysTags[i - 1]
                );
                return new ScriptTable(
                    (LangSysTable)null,
                    new JavaLinkedHashMap<string, LangSysTable>()
                );
            }
        }
        LangSysTable defaultLangSysTable = null;
        if (defaultLangSysOffset != 0) {
            defaultLangSysTable =
                ReadOnce(data, offset + defaultLangSysOffset, 0, ReadLangSysTable);
        }
        IDictionary<string, LangSysTable> langSysTables =
            new JavaLinkedHashMap<string, LangSysTable>(langSysCount);
        for (int i = 0; i < langSysCount; i++) {
            var langSysTable = ReadOnce(data, offset + langSysOffsets[i], 0, ReadLangSysTable);
            langSysTables[langSysTags[i]] = langSysTable;
        }
        return new ScriptTable(
            defaultLangSysTable,
            JavaCompat.UnmodifiableMap(JavaCompat.CastDictionary<string, LangSysTable>(langSysTables))
        );
    }

    LangSysTable ReadLangSysTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var lookupOrder = data.ReadUnsignedShort();
        var requiredFeatureIndex = data.ReadUnsignedShort();
        var featureIndexCount = data.ReadUnsignedShort();
        CountEntries(featureIndexCount);
        var featureIndices = new int[featureIndexCount];
        for (int i = 0; i < featureIndexCount; i++) {
            featureIndices[i] = data.ReadUnsignedShort();
        }
        return new LangSysTable(
            lookupOrder,
            requiredFeatureIndex,
            featureIndexCount,
            featureIndices
        );
    }

    FeatureListTable ReadFeatureList(TTFDataStream data, long offset) {
        data.Seek(offset);
        var featureCount = data.ReadUnsignedShort();
        CountEntries(3L * featureCount);
        var featureRecords = new FeatureRecord[featureCount];
        var featureOffsets = new int[featureCount];
        var featureTags = new string[featureCount];
        for (int i = 0; i < featureCount; i++) {
            featureTags[i] = data.ReadString(4);
            if (i > 0 && JavaCompat.StringCompareTo(featureTags[i], featureTags[i - 1]) < 0) {
                if (JavaCompat.RegexMatcher(WORDPATTERN, featureTags[i]).Matches()
                    && JavaCompat.RegexMatcher(WORDPATTERN, featureTags[i - 1]).Matches()
                ) {
                    LOG.LogDebug(
                        "FeatureRecord array not alphabetically sorted by FeatureTag: {FeatureTags} < {FeatureTags2}",
                        featureTags[i],
                        featureTags[i - 1]
                    );
                } else {
                    LOG.LogWarning(
                        "FeatureRecord array not alphabetically sorted by FeatureTag: {FeatureTags} < {FeatureTags2}",
                        featureTags[i],
                        featureTags[i - 1]
                    );
                    return new FeatureListTable(0, new FeatureRecord[0]);
                }
            }
            featureOffsets[i] = data.ReadUnsignedShort();
        }
        for (int i = 0; i < featureCount; i++) {
            var featureTable = ReadOnce(data, offset + featureOffsets[i], 0, ReadFeatureTable);
            featureRecords[i] = new FeatureRecord(featureTags[i], featureTable);
        }
        return new FeatureListTable(featureCount, featureRecords);
    }

    FeatureTable ReadFeatureTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var featureParams = data.ReadUnsignedShort();
        var lookupIndexCount = data.ReadUnsignedShort();
        CountEntries(lookupIndexCount);
        var lookupListIndices = new int[lookupIndexCount];
        for (int i = 0; i < lookupIndexCount; i++) {
            lookupListIndices[i] = data.ReadUnsignedShort();
        }
        return new FeatureTable(featureParams, lookupIndexCount, lookupListIndices);
    }

    LookupListTable ReadLookupList(TTFDataStream data, long offset) {
        data.Seek(offset);
        var lookupCount = data.ReadUnsignedShort();
        CountEntries(lookupCount);
        var lookups = new int[lookupCount];
        for (int i = 0; i < lookupCount; i++) {
            lookups[i] = data.ReadUnsignedShort();
            if (lookups[i] == 0) {
                LOG.LogError("lookups[{I}] is 0 at offset {Value}", i, data.CurrentPosition - 2);
            } else {
                if (offset + lookups[i] > data.OriginalDataSize) {
                    LOG.LogError(
                        "{Value} > {OriginalDataSize}",
                        offset + lookups[i],
                        data.OriginalDataSize
                    );
                }
            }
        }
        var lookupTables = new LookupTable[lookupCount];
        for (int i = 0; i < lookupCount; i++) {
            lookupTables[i] = ReadOnce(data, offset + lookups[i], 0, ReadLookupTable);
        }
        return new LookupListTable(lookupCount, lookupTables);
    }

    LookupSubTable ReadLookupSubtable(TTFDataStream data, long offset, int lookupType) {
        switch (lookupType) {
            case 1:
                return ReadOnce(data, offset, lookupType, ReadSingleLookupSubTable);
            case 2:
                return ReadOnce(data, offset, lookupType, ReadMultipleSubstitutionSubtable);
            case 3:
                return ReadOnce(data, offset, lookupType, ReadAlternateSubstitutionSubtable);
            case 4:
                return ReadOnce(data, offset, lookupType, ReadLigatureSubstitutionSubtable);
            default:
                LOG.LogDebug(
                    "Type {LookupType} GSUB lookup table is not supported and will be ignored",
                    lookupType
                );
                return null;
        }
    }

    LookupTable ReadLookupTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var lookupType = data.ReadUnsignedShort();
        var lookupFlag = data.ReadUnsignedShort();
        var subTableCount = data.ReadUnsignedShort();
        CountEntries(subTableCount);
        var subTableOffsets = new int[subTableCount];
        for (int i = 0; i < subTableCount; i++) {
            subTableOffsets[i] = data.ReadUnsignedShort();
            if (subTableOffsets[i] == 0) {
                LOG.LogError(
                    "subTableOffsets[{I}] is 0 at offset {Value}",
                    i,
                    data.CurrentPosition - 2
                );
                return new LookupTable(lookupType, lookupFlag, 0, new LookupSubTable[0]);
            }
            if (offset + subTableOffsets[i] > data.OriginalDataSize) {
                LOG.LogError(
                    "{Value} > {OriginalDataSize}",
                    offset + subTableOffsets[i],
                    data.OriginalDataSize
                );
                return new LookupTable(lookupType, lookupFlag, 0, new LookupSubTable[0]);
            }
        }
        int markFilteringSet;
        if ((lookupFlag & 16) != 0) {
            markFilteringSet = data.ReadUnsignedShort();
        } else {
            markFilteringSet = 0;
        }
        var subTables = new LookupSubTable[subTableCount];
        switch (lookupType) {
            case 1:
            case 2:
            case 3:
            case 4:
                for (int i = 0; i < subTableCount; i++) {
                    subTables[i] =
                        ReadLookupSubtable(data, offset + subTableOffsets[i], lookupType);
                }
                break;
            case 7:
                for (int i = 0; i < subTableCount; i++) {
                    data.Seek(offset + subTableOffsets[i]);
                    var substFormat = data.ReadUnsignedShort();
                    if (substFormat != 1) {
                        LOG.LogError(
                            "The expected SubstFormat for ExtensionSubstFormat1 subtable is {SubstFormat} but should be 1 at offset {Value}",
                            substFormat,
                            offset + subTableOffsets[i]
                        );
                        continue;
                    }
                    var extensionLookupType = data.ReadUnsignedShort();
                    if (lookupType != 7 && lookupType != extensionLookupType) {
                        LOG.LogError(
                            "extensionLookupType changed from {LookupType} to {ExtensionLookupType} at offset {Value}",
                            lookupType,
                            extensionLookupType,
                            offset + subTableOffsets[i] + 2
                        );
                        continue;
                    }
                    lookupType = extensionLookupType;
                    var extensionOffset = data.ReadUnsignedInt();
                    var extensionLookupTableAddress = offset + subTableOffsets[i] + extensionOffset;
                    subTables[i] =
                        ReadLookupSubtable(data, extensionLookupTableAddress, extensionLookupType);
                }
                break;
            default:
                LOG.LogDebug(
                    "Type {LookupType} GSUB lookup table is not supported and will be ignored",
                    lookupType
                );
                break;
        }
        return new LookupTable(lookupType, lookupFlag, markFilteringSet, subTables);
    }

    LookupSubTable ReadSingleLookupSubTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var substFormat = data.ReadUnsignedShort();
        switch (substFormat) {
            case 1: {
                var coverageOffset = data.ReadUnsignedShort();
                var deltaGlyphID = data.ReadSignedShort();
                var coverageTable = ReadOnce(data, offset + coverageOffset, 0, ReadCoverageTable);
                return new LookupTypeSingleSubstFormat1(substFormat, coverageTable, deltaGlyphID);
            }
            case 2: {
                var coverageOffset = data.ReadUnsignedShort();
                var glyphCount = data.ReadUnsignedShort();
                CountEntries(glyphCount);
                var substituteGlyphIDs = new int[glyphCount];
                for (int i = 0; i < glyphCount; i++) {
                    substituteGlyphIDs[i] = data.ReadUnsignedShort();
                }
                var coverageTable = ReadOnce(data, offset + coverageOffset, 0, ReadCoverageTable);
                return new LookupTypeSingleSubstFormat2(
                    substFormat,
                    coverageTable,
                    substituteGlyphIDs
                );
            }
            default:
                LOG.LogWarning("Unknown substFormat: {SubstFormat}", substFormat);
                return null;
        }
    }

    LookupSubTable ReadMultipleSubstitutionSubtable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var substFormat = data.ReadUnsignedShort();
        if (substFormat != 1) {
            throw new IOException("The expected SubstFormat for LigatureSubstitutionTable is 1");
        }
        var coverage = data.ReadUnsignedShort();
        var sequenceCount = data.ReadUnsignedShort();
        CountEntries(sequenceCount);
        var sequenceOffsets = new int[sequenceCount];
        for (int i = 0; i < sequenceCount; i++) {
            sequenceOffsets[i] = data.ReadUnsignedShort();
        }
        var coverageTable = ReadOnce(data, offset + coverage, 0, ReadCoverageTable);
        if (sequenceCount != coverageTable.Size) {
            throw new IOException(
                "According to the OpenTypeFont specifications, the coverage count should be equal to the no. of SequenceTables"
            );
        }
        var sequenceTables = new SequenceTable[sequenceCount];
        for (int i = 0; i < sequenceCount; i++) {
            sequenceTables[i] = ReadOnce(data, offset + sequenceOffsets[i], 0, ReadSequenceTable);
        }
        return new LookupTypeMultipleSubstitutionFormat1(
            substFormat,
            coverageTable,
            sequenceTables
        );
    }

    SequenceTable ReadSequenceTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var glyphCount = data.ReadUnsignedShort();
        CountEntries(glyphCount);
        return new SequenceTable(glyphCount, data.ReadUnsignedShortArray(glyphCount));
    }

    LookupSubTable ReadAlternateSubstitutionSubtable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var substFormat = data.ReadUnsignedShort();
        if (substFormat != 1) {
            throw new IOException("The expected SubstFormat for AlternateSubstitutionTable is 1");
        }
        var coverage = data.ReadUnsignedShort();
        var altSetCount = data.ReadUnsignedShort();
        CountEntries(altSetCount);
        var alternateOffsets = new int[altSetCount];
        for (int i = 0; i < altSetCount; i++) {
            alternateOffsets[i] = data.ReadUnsignedShort();
        }
        var coverageTable = ReadOnce(data, offset + coverage, 0, ReadCoverageTable);
        if (altSetCount != coverageTable.Size) {
            throw new IOException(
                "According to the OpenTypeFont specifications, the coverage count should be equal to the no. of AlternateSetTable"
            );
        }
        var alternateSetTables = new AlternateSetTable[altSetCount];
        for (int i = 0; i < altSetCount; i++) {
            alternateSetTables[i] =
                ReadOnce(data, offset + alternateOffsets[i], 0, ReadAlternateSetTable);
        }
        return new LookupTypeAlternateSubstitutionFormat1(
            substFormat,
            coverageTable,
            alternateSetTables
        );
    }

    AlternateSetTable ReadAlternateSetTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var glyphCount = data.ReadUnsignedShort();
        CountEntries(glyphCount);
        return new AlternateSetTable(glyphCount, data.ReadUnsignedShortArray(glyphCount));
    }

    LookupSubTable ReadLigatureSubstitutionSubtable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var substFormat = data.ReadUnsignedShort();
        if (substFormat != 1) {
            throw new IOException("The expected SubstFormat for LigatureSubstitutionTable is 1");
        }
        var coverage = data.ReadUnsignedShort();
        var ligSetCount = data.ReadUnsignedShort();
        CountEntries(ligSetCount);
        var ligatureOffsets = new int[ligSetCount];
        for (int i = 0; i < ligSetCount; i++) {
            ligatureOffsets[i] = data.ReadUnsignedShort();
        }
        var coverageTable = ReadOnce(data, offset + coverage, 0, ReadCoverageTable);
        if (ligSetCount != coverageTable.Size) {
            throw new IOException(
                "According to the OpenTypeFont specifications, the coverage count should be equal to the no. of LigatureSetTables"
            );
        }
        var ligatureSetTables = new LigatureSetTable[ligSetCount];
        for (int i = 0; i < ligSetCount; i++) {
            var coverageGlyphId = coverageTable.GetGlyphId(i);
            ligatureSetTables[i] = ReadOnce(
                data,
                offset + ligatureOffsets[i],
                coverageGlyphId,
                (stream, location) => ReadLigatureSetTable(stream, location, coverageGlyphId)
            );
        }
        return new LookupTypeLigatureSubstitutionSubstFormat1(
            substFormat,
            coverageTable,
            ligatureSetTables
        );
    }

    LigatureSetTable ReadLigatureSetTable(
        TTFDataStream data,
        long ligatureSetTableLocation,
        int coverageGlyphId
    ) {
        data.Seek(ligatureSetTableLocation);
        var ligatureCount = data.ReadUnsignedShort();
        // An offset, and at least two numbers where it leads to.
        CountEntries(3L * ligatureCount);
        var ligatureOffsets = new int[ligatureCount];
        var ligatureTables = new LigatureTable[ligatureCount];
        for (int i = 0; i < ligatureOffsets.Length; i++) {
            ligatureOffsets[i] = data.ReadUnsignedShort();
        }
        for (int i = 0; i < ligatureOffsets.Length; i++) {
            var ligatureOffset = ligatureOffsets[i];
            ligatureTables[i] =
                ReadLigatureTable(data, ligatureSetTableLocation + ligatureOffset, coverageGlyphId);
        }
        return new LigatureSetTable(ligatureCount, ligatureTables);
    }

    LigatureTable ReadLigatureTable(
        TTFDataStream data,
        long ligatureTableLocation,
        int coverageGlyphId
    ) {
        data.Seek(ligatureTableLocation);
        var ligatureGlyph = data.ReadUnsignedShort();
        var componentCount = data.ReadUnsignedShort();
        if (componentCount > 100) {
            throw new IOException(
                $"componentCount in ligature table is {componentCount}, font likely corrupt"
            );
        }
        CountEntries(componentCount);
        var componentGlyphIDs = new int[componentCount];
        if (componentCount > 0) {
            componentGlyphIDs[0] = coverageGlyphId;
        }
        for (int i = 1; i <= componentCount - 1; i++) {
            componentGlyphIDs[i] = data.ReadUnsignedShort();
        }
        return new LigatureTable(ligatureGlyph, componentCount, componentGlyphIDs);
    }

    CoverageTable ReadCoverageTable(TTFDataStream data, long offset) {
        data.Seek(offset);
        var coverageFormat = data.ReadUnsignedShort();
        switch (coverageFormat) {
            case 1: {
                var glyphCount = data.ReadUnsignedShort();
                CountEntries(glyphCount);
                var glyphArray = new int[glyphCount];
                for (int i = 0; i < glyphCount; i++) {
                    glyphArray[i] = data.ReadUnsignedShort();
                }
                return new CoverageTableFormat1(coverageFormat, glyphArray);
            }
            case 2: {
                var rangeCount = data.ReadUnsignedShort();
                CountEntries(3L * rangeCount);
                var rangeRecords = new RangeRecord[rangeCount];
                for (int i = 0; i < rangeCount; i++) {
                    var range = ReadRangeRecord(data);
                    CountEntries(Math.Max(0, range.EndGlyphID - range.StartGlyphID + 1));
                    rangeRecords[i] = range;
                }
                return new CoverageTableFormat2(coverageFormat, rangeRecords);
            }
            default:
                throw new IOException($"Unknown coverage format: {coverageFormat}");
        }
    }

    string SelectScriptTag(string[] tags) {
        if (tags.Length == 1) {
            var tag = tags[0];
            if (OpenTypeScript.Inherited == tag
                || (OpenTypeScript.TagDefault == tag
                    && !JavaCompat.MapContainsKey(this.scriptList, tag)
                )
            ) {
                if (this.lastUsedSupportedScript == null) {
                    this.lastUsedSupportedScript =
                        JavaCompat.Iterator(JavaCompat.MapKeySet(this.scriptList)).Next();
                }
                return this.lastUsedSupportedScript;
            }
        }
        foreach (var tag in tags) {
            if (JavaCompat.MapContainsKey(this.scriptList, tag)) {
                this.lastUsedSupportedScript = tag;
                return this.lastUsedSupportedScript;
            }
        }
        return tags[0];
    }

    ICollection<LangSysTable> GetLangSysTables(string scriptTag) {
        ICollection<LangSysTable> result = Array.Empty<LangSysTable>();
        var scriptTable = JavaCompat.MapGet(this.scriptList, scriptTag);
        if (scriptTable != null) {
            if (scriptTable.DefaultLangSysTable == null) {
                result = scriptTable.LangSysTables.Values;
            } else {
                result = new List<LangSysTable>(scriptTable.LangSysTables.Values);
                result.Add(scriptTable.DefaultLangSysTable);
            }
        }
        return result;
    }

    IList<FeatureRecord> GetFeatureRecords(
        ICollection<LangSysTable> langSysTables,
        IList<string> enabledFeatures
    ) {
        if (langSysTables.Count == 0) {
            return Array.Empty<FeatureRecord>();
        }
        IList<FeatureRecord> result = new List<FeatureRecord>();
        JavaCompat.ForEach(
            langSysTables,
            (langSysTable) => {
                var required = langSysTable.RequiredFeatureIndex;
                var featureRecords = this.featureListTable.FeatureRecords;
                if (required != 65535 && required < featureRecords.Length) {
                    result.Add(featureRecords[required]);
                }
                foreach (var featureIndex in langSysTable.FeatureIndices) {
                    if (featureIndex < featureRecords.Length
                        && (enabledFeatures == null
                            || enabledFeatures.Contains(featureRecords[featureIndex].FeatureTag)
                        )
                    ) {
                        result.Add(featureRecords[featureIndex]);
                    }
                }
            }
        );
        if (ContainsFeature(result, "vrt2")) {
            RemoveFeature(result, "vert");
        }
        if (enabledFeatures != null && result.Count > 1) {
            JavaCompat.SortList(
                result,
                Comparer<FeatureRecord>.Create((o1, o2) => JavaCompat.CompareInt(
                    JavaCompat.ListIndexOf(enabledFeatures, o1.FeatureTag),
                    JavaCompat.ListIndexOf(enabledFeatures, o2.FeatureTag)
                ))
            );
        }
        return result;
    }

    bool ContainsFeature(IList<FeatureRecord> featureRecords, string featureTag) {
        return JavaCompat.Any(
            JavaCompat.Stream(featureRecords),
            (featureRecord) => featureRecord.FeatureTag == featureTag
        );
    }

    void RemoveFeature(IList<FeatureRecord> featureRecords, string featureTag) {
        var iter = JavaCompat.Iterator(featureRecords);
        while (iter.HasNext) {
            if (iter.Next().FeatureTag == featureTag) {
                iter.Remove();
            }
        }
    }

    int ApplyFeature(FeatureRecord featureRecord, int gid) {
        var lookupResult = gid;
        var lookups = this.lookupListTable.Lookups;
        foreach (var lookupListIndex in featureRecord.FeatureTable.LookupListIndices) {
            if (lookupListIndex < 0 || lookupListIndex >= lookups.Length) {
                LOG.LogWarning(
                    "Skipping GSUB feature '{FeatureTag}' with invalid lookupListIndex {LookupListIndex} (len: {LookupsLength})",
                    featureRecord.FeatureTag,
                    lookupListIndex,
                    lookups.Length
                );
                continue;
            }
            var lookupTable = lookups[lookupListIndex];
            if (lookupTable.LookupType != 1) {
                LOG.LogWarning(
                    "Skipping GSUB feature '{FeatureTag}' because it requires unsupported lookup table type {LookupType}",
                    featureRecord.FeatureTag,
                    lookupTable.LookupType
                );
                continue;
            }
            lookupResult = DoLookup(lookupTable, lookupResult);
        }
        return lookupResult;
    }

    int DoLookup(LookupTable lookupTable, int gid) {
        foreach (var lookupSubtable in lookupTable.SubTables) {
            var coverageIndex = lookupSubtable.CoverageTable.GetCoverageIndex(gid);
            if (coverageIndex >= 0) {
                return lookupSubtable.DoSubstitution(gid, coverageIndex);
            }
        }
        return gid;
    }

    public virtual int GetSubstitution(
        int gid,
        string[] scriptTags,
        IList<string> enabledFeatures
    ) {
        if (gid == -1) {
            return -1;
        }
        if (this.scriptList.Count == 0) {
            return gid;
        }
        var cached = JavaCompat.MapGetNullable(this.lookupCache, gid);
        if (cached != null) {
            return JavaCompat.UnboxObject<int>(cached);
        }
        var scriptTag = SelectScriptTag(scriptTags);
        var langSysTables = GetLangSysTables(scriptTag);
        var featureRecords = GetFeatureRecords(langSysTables, enabledFeatures);
        var sgid = gid;
        foreach (var featureRecord in featureRecords) {
            sgid = ApplyFeature(featureRecord, sgid);
        }
        this.lookupCache[gid] = sgid;
        this.reverseLookup[sgid] = gid;
        return sgid;
    }

    public virtual int GetUnsubstitution(int sgid) {
        var gid = JavaCompat.MapGetNullable(this.reverseLookup, sgid);
        if (gid == null) {
            LOG.LogWarning("Trying to un-substitute a never-before-seen gid: {Sgid}", sgid);
            return sgid;
        }
        return JavaCompat.UnboxObject<int>(gid);
    }

    public virtual IGsubData GsubData => this.gsubData;

    public virtual IGsubData GetGsubData(string scriptTag) {
        var scriptTable = JavaCompat.MapGet(this.scriptList, scriptTag);
        if (scriptTable == null) {
            return null;
        }
        return new GlyphSubstitutionDataExtractor().GetGsubData(
            scriptTag,
            scriptTable,
            this.featureListTable,
            this.lookupListTable
        );
    }

    public virtual ISet<string> SupportedScriptTags =>
        JavaCompat.UnmodifiableSet(JavaCompat.MapKeySet(this.scriptList));

    RangeRecord ReadRangeRecord(TTFDataStream data) {
        var startGlyphID = data.ReadUnsignedShort();
        var endGlyphID = data.ReadUnsignedShort();
        var startCoverageIndex = data.ReadUnsignedShort();
        return new RangeRecord(startGlyphID, endGlyphID, startCoverageIndex);
    }
}
