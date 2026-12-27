// Mechanically translated from: org/apache/fontbox/ttf/gsub/GsubWorkerForBengali.java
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

public class GsubWorkerForBengali : IGsubWorker {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GsubWorkerForBengali));

    const string INIT_FEATURE = "init";

    static readonly IList<string> FEATURES_IN_ORDER = JavaCompat.AsList(
        "locl",
        "nukt",
        "akhn",
        "rphf",
        "blwf",
        "pstf",
        "half",
        "vatu",
        "cjct",
        INIT_FEATURE,
        "pres",
        "abvs",
        "blws",
        "psts",
        "haln",
        "calt"
    );

    static readonly char[] BEFORE_HALF_CHARS = new char[] { '\u09BF', '\u09C7', '\u09C8' };

    static readonly BeforeAndAfterSpanComponent[] BEFORE_AND_AFTER_SPAN_CHARS = new BeforeAndAfterSpanComponent[] {
        new BeforeAndAfterSpanComponent('\u09CB', '\u09C7', '\u09BE'),
        new BeforeAndAfterSpanComponent('\u09CC', '\u09C7', '\u09D7'),
    };

    readonly ICmapLookup cmapLookup = null;

    readonly IGsubData gsubData = null;

    readonly IList<int> beforeHalfGlyphIds = null;

    readonly IDictionary<int, BeforeAndAfterSpanComponent> beforeAndAfterSpanGlyphIds = null;

    internal GsubWorkerForBengali(ICmapLookup cmapLookup, IGsubData gsubData) {
        this.cmapLookup = cmapLookup;
        this.gsubData = gsubData;
        this.beforeHalfGlyphIds = GetBeforeHalfGlyphIds();
        this.beforeAndAfterSpanGlyphIds = GetBeforeAndAfterSpanGlyphIds();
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
        return JavaCompat.UnmodifiableList(RepositionGlyphs(intermediateGlyphsFromGsub));
    }

    IList<int> RepositionGlyphs(IList<int> originalGlyphIds) {
        var glyphsRepositionedByBeforeHalf = RepositionBeforeHalfGlyphIds(originalGlyphIds);
        return RepositionBeforeAndAfterSpanGlyphIds(glyphsRepositionedByBeforeHalf);
    }

    IList<int> RepositionBeforeHalfGlyphIds(IList<int> originalGlyphIds) {
        IList<int> repositionedGlyphIds = new List<int>(originalGlyphIds);
        for (int index = 1; index < originalGlyphIds.Count; index++) {
            var glyphId = JavaCompat.UnboxObject<int>(originalGlyphIds[index]);
            if (this.beforeHalfGlyphIds.Contains(glyphId)) {
                var previousGlyphId = JavaCompat.UnboxObject<int>(originalGlyphIds[index - 1]);
                repositionedGlyphIds[index] = previousGlyphId;
                repositionedGlyphIds[index - 1] = glyphId;
            }
        }
        return repositionedGlyphIds;
    }

    IList<int> RepositionBeforeAndAfterSpanGlyphIds(IList<int> originalGlyphIds) {
        IList<int> repositionedGlyphIds = new List<int>(originalGlyphIds);
        for (int index = 1; index < originalGlyphIds.Count; index++) {
            var glyphId = JavaCompat.UnboxObject<int>(originalGlyphIds[index]);
            var beforeAndAfterSpanComponent =
                JavaCompat.MapGet(this.beforeAndAfterSpanGlyphIds, glyphId);
            if (beforeAndAfterSpanComponent != null) {
                var previousGlyphId = JavaCompat.UnboxObject<int>(originalGlyphIds[index - 1]);
                repositionedGlyphIds[index] = previousGlyphId;
                repositionedGlyphIds[index - 1] =
                    GetGlyphId(beforeAndAfterSpanComponent.beforeComponentCharacter).Value;
                JavaCompat.ListAdd(
                    repositionedGlyphIds,
                    index + 1,
                    GetGlyphId(beforeAndAfterSpanComponent.afterComponentCharacter).Value
                );
            }
        }
        return repositionedGlyphIds;
    }

    IList<int> ApplyGsubFeature(IScriptFeature scriptFeature, IList<int> originalGlyphs) {
        var allGlyphIdsForSubstitution = scriptFeature.AllGlyphIdsForSubstitution;
        if (allGlyphIdsForSubstitution.Count == 0) {
            LOG.LogDebug(
                "getAllGlyphIdsForSubstitution() for {ScriptFeatureName} is empty",
                scriptFeature.Name
            );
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
        LOG.LogDebug(
            "originalGlyphs: {OriginalGlyphs}, gsubProcessedGlyphs: {GsubProcessedGlyphs}",
            originalGlyphs,
            gsubProcessedGlyphs
        );
        return gsubProcessedGlyphs;
    }

    IList<int> GetBeforeHalfGlyphIds() {
        IList<int> glyphIds = new List<int>(BEFORE_HALF_CHARS.Length);
        foreach (var character in BEFORE_HALF_CHARS) {
            glyphIds.Add(GetGlyphId(character).Value);
        }
        if (this.gsubData.IsFeatureSupported(INIT_FEATURE)) {
            var feature = this.gsubData.GetFeature(INIT_FEATURE);
            foreach (var glyphCluster in feature.AllGlyphIdsForSubstitution) {
                glyphIds.Add(feature.GetReplacementForGlyphs(glyphCluster).Value);
            }
        }
        return JavaCompat.UnmodifiableList(glyphIds);
    }

    int? GetGlyphId(char character) {
        return this.cmapLookup.GetGlyphId((int)character);
    }

    IDictionary<int, BeforeAndAfterSpanComponent> GetBeforeAndAfterSpanGlyphIds() {
        IDictionary<int, BeforeAndAfterSpanComponent> result =
            JavaCompat.NewJavaDictionary<int, BeforeAndAfterSpanComponent>();
        foreach (var beforeAndAfterSpanComponent in BEFORE_AND_AFTER_SPAN_CHARS) {
            result[GetGlyphId(beforeAndAfterSpanComponent.originalCharacter).Value] =
                beforeAndAfterSpanComponent;
        }
        return JavaCompat.UnmodifiableMap(
            JavaCompat.CastDictionary<int, BeforeAndAfterSpanComponent>(result)
        );
    }

    internal class BeforeAndAfterSpanComponent {
        internal readonly char originalCharacter = default;

        internal readonly char beforeComponentCharacter = default;

        internal readonly char afterComponentCharacter = default;

        internal BeforeAndAfterSpanComponent(
            char originalCharacter,
            char beforeComponentCharacter,
            char afterComponentCharacter
        ) {
            this.originalCharacter = originalCharacter;
            this.beforeComponentCharacter = beforeComponentCharacter;
            this.afterComponentCharacter = afterComponentCharacter;
        }
    }
}
