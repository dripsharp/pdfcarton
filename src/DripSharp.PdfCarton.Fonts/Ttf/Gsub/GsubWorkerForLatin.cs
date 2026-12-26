// Mechanically translated from: org/apache/fontbox/ttf/gsub/GsubWorkerForLatin.java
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

public class GsubWorkerForLatin : IGsubWorker {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GsubWorkerForLatin));

    static readonly IList<string> FEATURES_IN_ORDER = JavaCompat.AsList("ccmp", "liga", "clig");

    readonly IGsubData gsubData = null;

    internal GsubWorkerForLatin(IGsubData gsubData) {
        this.gsubData = gsubData;
    }

    public virtual IList<int> ApplyTransforms(IList<int> originalGlyphIds) {
        var intermediateGlyphsFromGsub = originalGlyphIds;
        foreach (var feature in FEATURES_IN_ORDER) {
            if (!this.gsubData.IsFeatureSupported(feature)) {
                LOG.LogDebug("the feature {Feature} was not found", feature);
                continue;
            }
            LOG.LogDebug("applying the feature {Feature}", feature);
            var scriptFeature = this.gsubData.GetFeature(feature);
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
