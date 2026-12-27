// Mechanically translated from: org/apache/fontbox/ttf/gsub/GsubWorkerForDevanagari.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForDevanagari : IGsubWorker {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GsubWorkerForDevanagari));

    const string RKRF_FEATURE = "rkrf";

    const string VATU_FEATURE = "vatu";

    static readonly IList<string> FEATURES_IN_ORDER = JavaCompat.AsList(
        "locl",
        "nukt",
        "akhn",
        "rphf",
        RKRF_FEATURE,
        "blwf",
        "half",
        VATU_FEATURE,
        "cjct",
        "pres",
        "abvs",
        "blws",
        "psts",
        "haln",
        "calt"
    );

    static readonly char[] REPH_CHARS = new char[] { '\u0930', '\u094D' };

    static readonly char[] BEFORE_REPH_CHARS = new char[] { '\u093E', '\u0940' };

    const char BEFORE_HALF_CHAR = '\u093F';

    readonly ICmapLookup cmapLookup = null;

    readonly IGsubData gsubData = null;

    readonly IList<int> rephGlyphIds = null;

    readonly IList<int> beforeRephGlyphIds = null;

    readonly IList<int> beforeHalfGlyphIds = null;

    internal GsubWorkerForDevanagari(ICmapLookup cmapLookup, IGsubData gsubData) {
        this.cmapLookup = cmapLookup;
        this.gsubData = gsubData;
        this.beforeHalfGlyphIds = BeforeHalfGlyphIds;
        this.rephGlyphIds = GetRephGlyphIds();
        this.beforeRephGlyphIds = GetBeforeRephGlyphIds();
    }

    public virtual IList<int> ApplyTransforms(IList<int> originalGlyphIds) {
        var intermediateGlyphsFromGsub = AdjustRephPosition(originalGlyphIds);
        intermediateGlyphsFromGsub = RepositionGlyphs(intermediateGlyphsFromGsub);
        foreach (var feature in FEATURES_IN_ORDER) {
            if (!this.gsubData.IsFeatureSupported(feature)) {
                if (feature == RKRF_FEATURE && this.gsubData.IsFeatureSupported(VATU_FEATURE)) {
                    intermediateGlyphsFromGsub = ApplyRKRFFeature(
                        this.gsubData.GetFeature(VATU_FEATURE),
                        intermediateGlyphsFromGsub
                    );
                }
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug("the feature {Feature} was not found", feature);
                }
                continue;
            }
            if (LOG.IsEnabled(LogLevel.Debug)) {
                LOG.LogDebug("applying the feature {Feature}", feature);
            }
            var scriptFeature = this.gsubData.GetFeature(feature);
            intermediateGlyphsFromGsub =
                ApplyGsubFeature(scriptFeature, intermediateGlyphsFromGsub);
        }
        return JavaCompat.UnmodifiableList(intermediateGlyphsFromGsub);
    }

    IList<int> ApplyRKRFFeature(
        IScriptFeature rkrfGlyphsForSubstitution,
        IList<int> originalGlyphIds
    ) {
        var rkrfGlyphIds = rkrfGlyphsForSubstitution.AllGlyphIdsForSubstitution;
        if (rkrfGlyphIds.Count == 0) {
            if (LOG.IsEnabled(LogLevel.Debug)) {
                LOG.LogDebug(
                    "Glyph substitution list for {RkrfGlyphsForSubstitutionName} is empty.",
                    rkrfGlyphsForSubstitution.Name
                );
            }
            return originalGlyphIds;
        }
        int rkrfReplacement = 0;
        foreach (var firstList in rkrfGlyphIds) {
            if (firstList.Count > 1) {
                rkrfReplacement = JavaCompat.UnboxObject<int>(firstList[1]);
                break;
            }
        }
        if (rkrfReplacement == 0) {
            LOG.LogDebug(
                "Cannot find rkrf candidate. The rkrfGlyphIds doesn't contain lists of two elements."
            );
            return originalGlyphIds;
        }
        IList<int> rkrfList = new List<int>(originalGlyphIds);
        for (int index = originalGlyphIds.Count - 1; index > 1; index--) {
            var raGlyph = JavaCompat.UnboxObject<int>(originalGlyphIds[index]);
            if (raGlyph == this.rephGlyphIds[0]) {
                var viramaGlyph = JavaCompat.UnboxObject<int>(originalGlyphIds[index - 1]);
                if (viramaGlyph == this.rephGlyphIds[1]) {
                    rkrfList[index - 1] = rkrfReplacement;
                    JavaCompat.ListRemove(rkrfList, index);
                }
            }
        }
        return rkrfList;
    }

    IList<int> AdjustRephPosition(IList<int> originalGlyphIds) {
        IList<int> rephAdjustedList = new List<int>(originalGlyphIds);
        for (int index = 0; index < originalGlyphIds.Count - 2; index++) {
            var raGlyph = JavaCompat.UnboxObject<int>(originalGlyphIds[index]);
            var viramaGlyph = JavaCompat.UnboxObject<int>(originalGlyphIds[index + 1]);
            if (raGlyph == this.rephGlyphIds[0] && viramaGlyph == this.rephGlyphIds[1]) {
                var nextConsonantGlyph = JavaCompat.UnboxObject<int>(originalGlyphIds[index + 2]);
                rephAdjustedList[index] = nextConsonantGlyph;
                rephAdjustedList[index + 1] = raGlyph;
                rephAdjustedList[index + 2] = viramaGlyph;
                if (index + 3 < originalGlyphIds.Count) {
                    var matraGlyph = JavaCompat.UnboxObject<int>(originalGlyphIds[index + 3]);
                    if (this.beforeRephGlyphIds.Contains(matraGlyph)) {
                        rephAdjustedList[index + 1] = matraGlyph;
                        rephAdjustedList[index + 2] = raGlyph;
                        rephAdjustedList[index + 3] = viramaGlyph;
                    }
                }
            }
        }
        return rephAdjustedList;
    }

    IList<int> RepositionGlyphs(IList<int> originalGlyphIds) {
        IList<int> repositionedGlyphIds = new List<int>(originalGlyphIds);
        var listSize = repositionedGlyphIds.Count;
        var foundIndex = listSize - 1;
        var nextIndex = listSize - 2;
        while (nextIndex > -1) {
            var glyph = JavaCompat.UnboxObject<int>(repositionedGlyphIds[foundIndex]);
            var prevIndex = foundIndex + 1;
            if (this.beforeHalfGlyphIds.Contains(glyph)) {
                JavaCompat.ListRemove(repositionedGlyphIds, foundIndex);
                JavaCompat.ListAdd(repositionedGlyphIds, nextIndex--, glyph);
            } else {
                if (this.rephGlyphIds[1] == glyph && prevIndex < listSize) {
                    var prevGlyph = JavaCompat.UnboxObject<int>(repositionedGlyphIds[prevIndex]);
                    if (this.beforeHalfGlyphIds.Contains(prevGlyph)) {
                        JavaCompat.ListRemove(repositionedGlyphIds, prevIndex);
                        JavaCompat.ListAdd(repositionedGlyphIds, nextIndex--, prevGlyph);
                    }
                }
            }
            foundIndex = nextIndex--;
        }
        return repositionedGlyphIds;
    }

    IList<int> ApplyGsubFeature(IScriptFeature scriptFeature, IList<int> originalGlyphs) {
        var allGlyphIdsForSubstitution = scriptFeature.AllGlyphIdsForSubstitution;
        if (allGlyphIdsForSubstitution.Count == 0) {
            if (LOG.IsEnabled(LogLevel.Debug)) {
                LOG.LogDebug(
                    "getAllGlyphIdsForSubstitution() for {ScriptFeatureName} is empty",
                    scriptFeature.Name
                );
            }
            return originalGlyphs;
        }
        IGlyphArraySplitter glyphArraySplitter =
            new GlyphArraySplitterRegexImpl(allGlyphIdsForSubstitution);
        var tokens = glyphArraySplitter.Split(originalGlyphs);
        IList<int> gsubProcessedGlyphs = new List<int>(tokens.Count);
        JavaCompat.ForEach(
            tokens,
            (chunk) => {
                if (scriptFeature.CanReplaceGlyphs(chunk)) {
                    var glyphId = scriptFeature.GetReplacementForGlyphs(chunk);
                    gsubProcessedGlyphs.Add(glyphId.Value);
                } else {
                    JavaCompat.AddAll(gsubProcessedGlyphs, chunk);
                }
            }
        );
        if (LOG.IsEnabled(LogLevel.Debug)) {
            LOG.LogDebug(
                "originalGlyphs: {OriginalGlyphs} gsubProcessedGlyphs: {GsubProcessedGlyphs}",
                originalGlyphs,
                gsubProcessedGlyphs
            );
        }
        return gsubProcessedGlyphs;
    }

    IList<int> BeforeHalfGlyphIds {
        get {
            IList<int> glyphIds = new List<int>();
            glyphIds.Add(GetGlyphId(BEFORE_HALF_CHAR).Value);
            return JavaCompat.UnmodifiableList(glyphIds);
        }
    }

    IList<int> GetRephGlyphIds() {
        IList<int> result = new List<int>(REPH_CHARS.Length);
        foreach (var character in REPH_CHARS) {
            result.Add(GetGlyphId(character).Value);
        }
        return JavaCompat.UnmodifiableList(result);
    }

    IList<int> GetBeforeRephGlyphIds() {
        IList<int> glyphIds = new List<int>(BEFORE_REPH_CHARS.Length);
        foreach (var character in BEFORE_REPH_CHARS) {
            glyphIds.Add(GetGlyphId(character).Value);
        }
        return JavaCompat.UnmodifiableList(glyphIds);
    }

    int? GetGlyphId(char character) {
        return this.cmapLookup.GetGlyphId((int)character);
    }
}
