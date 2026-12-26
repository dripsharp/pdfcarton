// Mechanically translated from: org/apache/fontbox/ttf/model/MapBackedGsubData.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Model;

public class MapBackedGsubData : IGsubData {
    readonly Language language = null;

    readonly string activeScriptName = null;

    readonly IDictionary<string, IDictionary<IList<int>, int>> glyphSubstitutionMap = null;

    public MapBackedGsubData(
        Language language,
        string activeScriptName,
        IDictionary<string, IDictionary<IList<int>, int>> glyphSubstitutionMap
    ) {
        this.language = language;
        this.activeScriptName = activeScriptName;
        this.glyphSubstitutionMap = glyphSubstitutionMap;
    }

    public virtual Language Language => this.language;

    public virtual string ActiveScriptName => this.activeScriptName;

    public virtual bool IsFeatureSupported(string featureName) {
        return JavaCompat.MapContainsKey(this.glyphSubstitutionMap, featureName);
    }

    public virtual IScriptFeature GetFeature(string featureName) {
        if (!IsFeatureSupported(featureName)) {
            throw new NotSupportedException($"The feature {featureName} is not supported!");
        }
        return new MapBackedScriptFeature(
            featureName,
            JavaCompat.MapGet(this.glyphSubstitutionMap, featureName)
        );
    }

    public virtual ISet<string> SupportedFeatures => JavaCompat.MapKeySet(this.glyphSubstitutionMap);
}
