// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForAalt : IGsubWorker {
    static readonly ILogger LOG = NullLogger.Instance;

    static readonly IList<string> FEATURES_IN_ORDER = JavaCompat.AsList("aalt");

    readonly IGsubData gsubData = null;

    internal GsubWorkerForAalt(IGsubData gsubData) {
        this.gsubData = gsubData;
    }

    public virtual IList<int> ApplyTransforms(IList<int> originalGlyphIds) {
        var intermediateGlyphsFromGsub = originalGlyphIds;
        foreach (var feature in FEATURES_IN_ORDER) {
            if (!this.gsubData.IsFeatureSupported(Support.TestPath("fontbox", feature))) {
                LOG.LogDebug("the feature {Feature} was not found", feature);
                continue;
            }
            LOG.LogDebug("applying the feature {Feature}", feature);
            var scriptFeature = this.gsubData.GetFeature(Support.TestPath("fontbox", feature));
            intermediateGlyphsFromGsub =
                ApplyGsubFeature(scriptFeature, intermediateGlyphsFromGsub);
        }
        return JavaCompat.UnmodifiableList(intermediateGlyphsFromGsub);
    }

    IList<int> ApplyGsubFeature(IScriptFeature scriptFeature, IList<int> originalGlyphs) {
        if (scriptFeature.AllGlyphIdsForSubstitution.Count == 0) {
            LOG.LogDebug(
                "getAllGlyphIdsForSubstitution() for {ScriptFeatureName} is empty",
                scriptFeature.Name
            );
            return originalGlyphs;
        }
        IGlyphArraySplitter glyphArraySplitter =
            new GlyphArraySplitterRegexImpl(scriptFeature.AllGlyphIdsForSubstitution);
        var tokens = glyphArraySplitter.Split(originalGlyphs);
        IList<int> gsubProcessedGlyphs = new List<int>();
        foreach (var chunk in tokens) {
            if (scriptFeature.CanReplaceGlyphs(chunk)) {
                var glyphId =
                    JavaCompat.UnboxObject<int>(scriptFeature.GetReplacementForGlyphs(chunk));
                gsubProcessedGlyphs.Add(glyphId);
            } else {
                JavaCompat.AddAll(gsubProcessedGlyphs, chunk);
            }
        }
        LOG.LogDebug(
            "originalGlyphs: {OriginalGlyphs}, gsubProcessedGlyphs: {GsubProcessedGlyphs}",
            originalGlyphs,
            gsubProcessedGlyphs
        );
        return gsubProcessedGlyphs;
    }
}
