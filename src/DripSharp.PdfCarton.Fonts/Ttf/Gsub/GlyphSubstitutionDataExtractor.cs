// Mechanically translated from: org/apache/fontbox/ttf/gsub/GlyphSubstitutionDataExtractor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.Fonts.Ttf.Table.Common;
using DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GlyphSubstitutionDataExtractor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GlyphSubstitutionDataExtractor));

    public virtual IGsubData GetGsubData(
        IDictionary<string, ScriptTable> scriptList,
        FeatureListTable featureListTable,
        LookupListTable lookupListTable
    ) {
        var scriptTableDetails = GetSupportedLanguage(scriptList);
        if (scriptTableDetails == null) {
            return GsubDataStatics.NoDataFound;
        }
        return BuildMapBackedGsubData(featureListTable, lookupListTable, scriptTableDetails);
    }

    public virtual IGsubData GetGsubData(
        string scriptName,
        ScriptTable scriptTable,
        FeatureListTable featureListTable,
        LookupListTable lookupListTable
    ) {
        var scriptTableDetails =
            new ScriptTableDetails(Language.Unspecified, scriptName, scriptTable);
        return BuildMapBackedGsubData(featureListTable, lookupListTable, scriptTableDetails);
    }

    MapBackedGsubData BuildMapBackedGsubData(
        FeatureListTable featureListTable,
        LookupListTable lookupListTable,
        ScriptTableDetails scriptTableDetails
    ) {
        var scriptTable = scriptTableDetails.ScriptTable;
        IDictionary<string, IDictionary<IList<int>, int>> gsubData =
            new JavaLinkedHashMap<string, IDictionary<IList<int>, int>>();
        if (scriptTable.DefaultLangSysTable != null) {
            PopulateGsubData(
                gsubData,
                scriptTable.DefaultLangSysTable,
                featureListTable,
                lookupListTable
            );
        }
        foreach (var langSysTable in scriptTable.LangSysTables.Values) {
            PopulateGsubData(gsubData, langSysTable, featureListTable, lookupListTable);
        }
        return new MapBackedGsubData(
            scriptTableDetails.Language,
            scriptTableDetails.FeatureName,
            gsubData
        );
    }

    ScriptTableDetails GetSupportedLanguage(IDictionary<string, ScriptTable> scriptList) {
        foreach (var lang in (Language[])Enum.GetValues(typeof(Language))) {
            foreach (var scriptName in lang.GetScriptNames()) {
                var value = JavaCompat.MapGet(scriptList, scriptName);
                if (value != null) {
                    if (LOG.IsEnabled(LogLevel.Debug)) {
                        LOG.LogDebug("Language decided: {Lang} {ScriptName}", lang, scriptName);
                    }
                    return new ScriptTableDetails(lang, scriptName, value);
                }
            }
        }
        return null;
    }

    void PopulateGsubData(
        IDictionary<string, IDictionary<IList<int>, int>> gsubData,
        LangSysTable langSysTable,
        FeatureListTable featureListTable,
        LookupListTable lookupListTable
    ) {
        var featureRecords = featureListTable.FeatureRecords;
        foreach (var featureIndex in langSysTable.FeatureIndices) {
            if (featureIndex < featureRecords.Length) {
                PopulateGsubData(gsubData, featureRecords[featureIndex], lookupListTable);
            }
        }
    }

    void PopulateGsubData(
        IDictionary<string, IDictionary<IList<int>, int>> gsubData,
        FeatureRecord featureRecord,
        LookupListTable lookupListTable
    ) {
        var lookups = lookupListTable.Lookups;
        IDictionary<IList<int>, int> glyphSubstitutionMap = new JavaLinkedHashMap<IList<int>, int>();
        foreach (var lookupIndex in featureRecord.FeatureTable.LookupListIndices) {
            if (lookupIndex < lookups.Length) {
                ExtractData(glyphSubstitutionMap, lookups[lookupIndex]);
            }
        }
        if (LOG.IsEnabled(LogLevel.Debug)) {
            LOG.LogDebug(
                "*********** extracting GSUB data for the feature: {FeatureTag}, glyphSubstitutionMap: {GlyphSubstitutionMap}",
                featureRecord.FeatureTag,
                glyphSubstitutionMap
            );
        }
        gsubData[featureRecord.FeatureTag] = JavaCompat.UnmodifiableMap(
            JavaCompat.CastDictionary<IList<int>, int>(glyphSubstitutionMap)
        );
    }

    void ExtractData(IDictionary<IList<int>, int> glyphSubstitutionMap, LookupTable lookupTable) {
        foreach (var lookupSubTable in lookupTable.SubTables) {
            if (lookupSubTable is LookupTypeLigatureSubstitutionSubstFormat1) {
                ExtractDataFromLigatureSubstitutionSubstFormat1Table(
                    glyphSubstitutionMap,
                    (LookupTypeLigatureSubstitutionSubstFormat1)lookupSubTable
                );
            } else {
                if (lookupSubTable is LookupTypeAlternateSubstitutionFormat1) {
                    ExtractDataFromAlternateSubstitutionSubstFormat1Table(
                        glyphSubstitutionMap,
                        (LookupTypeAlternateSubstitutionFormat1)lookupSubTable
                    );
                } else {
                    if (lookupSubTable is LookupTypeSingleSubstFormat1) {
                        ExtractDataFromSingleSubstTableFormat1Table(
                            glyphSubstitutionMap,
                            (LookupTypeSingleSubstFormat1)lookupSubTable
                        );
                    } else {
                        if (lookupSubTable is LookupTypeSingleSubstFormat2) {
                            ExtractDataFromSingleSubstTableFormat2Table(
                                glyphSubstitutionMap,
                                (LookupTypeSingleSubstFormat2)lookupSubTable
                            );
                        } else {
                            if (lookupSubTable is LookupTypeMultipleSubstitutionFormat1) {
                                ExtractDataFromMultipleSubstitutionFormat1Table(
                                    glyphSubstitutionMap,
                                    (LookupTypeMultipleSubstitutionFormat1)lookupSubTable
                                );
                            } else {
                                if (LOG.IsEnabled(LogLevel.Debug)) {
                                    LOG.LogDebug(
                                        "The type {LookupSubTable} is not yet supported, will be ignored",
                                        lookupSubTable
                                    );
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    void ExtractDataFromSingleSubstTableFormat1Table(
        IDictionary<IList<int>, int> glyphSubstitutionMap,
        LookupTypeSingleSubstFormat1 singleSubstTableFormat1
    ) {
        var coverageTable = singleSubstTableFormat1.CoverageTable;
        for (int i = 0; i < coverageTable.Size; i++) {
            var coverageGlyphId = coverageTable.GetGlyphId(i);
            var substituteGlyphId = coverageGlyphId + singleSubstTableFormat1.DeltaGlyphID;
            PutNewSubstitutionEntry(
                glyphSubstitutionMap,
                substituteGlyphId,
                JavaCompat.ListOf(coverageGlyphId)
            );
        }
    }

    void ExtractDataFromSingleSubstTableFormat2Table(
        IDictionary<IList<int>, int> glyphSubstitutionMap,
        LookupTypeSingleSubstFormat2 singleSubstTableFormat2
    ) {
        var coverageTable = singleSubstTableFormat2.CoverageTable;
        if (coverageTable.Size != singleSubstTableFormat2.SubstituteGlyphIDs.Length) {
            LOG.LogWarning(
                "The coverage table size ({Size}) should be the same as the count of the substituteGlyphIDs tables ({SubstituteGlyphIDsLength})",
                coverageTable.Size,
                singleSubstTableFormat2.SubstituteGlyphIDs.Length
            );
            return;
        }
        for (int i = 0; i < coverageTable.Size; i++) {
            var coverageGlyphId = coverageTable.GetGlyphId(i);
            var substituteGlyphId = singleSubstTableFormat2.SubstituteGlyphIDs[i];
            PutNewSubstitutionEntry(
                glyphSubstitutionMap,
                substituteGlyphId,
                JavaCompat.ListOf(coverageGlyphId)
            );
        }
    }

    void ExtractDataFromMultipleSubstitutionFormat1Table(
        IDictionary<IList<int>, int> glyphSubstitutionMap,
        LookupTypeMultipleSubstitutionFormat1 multipleSubstFormat1Subtable
    ) {
        var coverageTable = multipleSubstFormat1Subtable.CoverageTable;
        if (coverageTable.Size != multipleSubstFormat1Subtable.SequenceTables.Length) {
            LOG.LogWarning(
                "The coverage table size ({Size}) should be the same as the count of the sequence tables ({SequenceTablesLength})",
                coverageTable.Size,
                multipleSubstFormat1Subtable.SequenceTables.Length
            );
            return;
        }
    }

    void ExtractDataFromLigatureSubstitutionSubstFormat1Table(
        IDictionary<IList<int>, int> glyphSubstitutionMap,
        LookupTypeLigatureSubstitutionSubstFormat1 ligatureSubstitutionTable
    ) {
        foreach (var ligatureSetTable in ligatureSubstitutionTable.LigatureSetTables) {
            foreach (var ligatureTable in ligatureSetTable.LigatureTables) {
                ExtractDataFromLigatureTable(glyphSubstitutionMap, ligatureTable);
            }
        }
    }

    void ExtractDataFromAlternateSubstitutionSubstFormat1Table(
        IDictionary<IList<int>, int> glyphSubstitutionMap,
        LookupTypeAlternateSubstitutionFormat1 alternateSubstitutionFormat1
    ) {
        var coverageTable = alternateSubstitutionFormat1.CoverageTable;
        if (coverageTable.Size != alternateSubstitutionFormat1.AlternateSetTables.Length) {
            LOG.LogWarning(
                "The coverage table size ({Size}) should be the same as the count of the atlternate set tables ({AlternateSetTablesLength})",
                coverageTable.Size,
                alternateSubstitutionFormat1.AlternateSetTables.Length
            );
            return;
        }
        for (int i = 0; i < coverageTable.Size; i++) {
            var coverageGlyphId = coverageTable.GetGlyphId(i);
            var sequenceTable = alternateSubstitutionFormat1.AlternateSetTables[i];
            foreach (var alternateGlyphId in sequenceTable.AlternateGlyphIDs) {
                if (alternateGlyphId != coverageGlyphId) {
                    PutNewSubstitutionEntry(
                        glyphSubstitutionMap,
                        alternateGlyphId,
                        JavaCompat.ListOf(coverageGlyphId)
                    );
                    break;
                }
            }
        }
    }

    void ExtractDataFromLigatureTable(
        IDictionary<IList<int>, int> glyphSubstitutionMap,
        LigatureTable ligatureTable
    ) {
        var componentGlyphIDs = ligatureTable.ComponentGlyphIDs;
        IList<int> glyphsToBeSubstituted = new List<int>(componentGlyphIDs.Length);
        foreach (var componentGlyphID in componentGlyphIDs) {
            glyphsToBeSubstituted.Add(componentGlyphID);
        }
        if (LOG.IsEnabled(LogLevel.Debug)) {
            LOG.LogDebug("glyphsToBeSubstituted: {GlyphsToBeSubstituted}", glyphsToBeSubstituted);
        }
        PutNewSubstitutionEntry(
            glyphSubstitutionMap,
            ligatureTable.LigatureGlyph,
            glyphsToBeSubstituted
        );
    }

    void PutNewSubstitutionEntry(
        IDictionary<IList<int>, int> glyphSubstitutionMap,
        int newGlyph,
        IList<int> glyphsToBeSubstituted
    ) {
        var oldValue = JavaCompat.MapPut(glyphSubstitutionMap, glyphsToBeSubstituted, newGlyph);
        if (oldValue != default && LOG.IsEnabled(LogLevel.Debug)) {
            var message =
                $"For the newGlyph: {newGlyph}, newValue: {JavaCompat.StringValueOf(glyphsToBeSubstituted)} is trying to override the oldValue: {oldValue}";
            LOG.LogDebug("{Message}", message);
        }
    }

    internal class ScriptTableDetails {
        internal readonly Language language;

        internal readonly string featureName = null;

        internal readonly ScriptTable scriptTable = null;

        internal ScriptTableDetails(
            Language language,
            string featureName,
            ScriptTable scriptTable
        ) {
            this.language = language;
            this.featureName = featureName;
            this.scriptTable = scriptTable;
        }

        public virtual Language Language => this.language;

        public virtual string FeatureName => this.featureName;

        public virtual ScriptTable ScriptTable => this.scriptTable;
    }
}
