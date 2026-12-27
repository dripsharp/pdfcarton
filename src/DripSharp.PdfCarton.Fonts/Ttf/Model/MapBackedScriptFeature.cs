// Mechanically translated from: org/apache/fontbox/ttf/model/MapBackedScriptFeature.java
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

public class MapBackedScriptFeature : IScriptFeature {
    readonly string name = null;

    readonly IDictionary<IList<int>, int> featureMap = null;

    public MapBackedScriptFeature(string name, IDictionary<IList<int>, int> featureMap) {
        this.name = name;
        this.featureMap = featureMap;
    }

    public virtual string Name => this.name;

    public virtual ISet<IList<int>> AllGlyphIdsForSubstitution => JavaCompat.MapKeySet(this.featureMap);

    public virtual bool CanReplaceGlyphs(IList<int> glyphIds) {
        return JavaCompat.MapContainsKey(this.featureMap, glyphIds);
    }

    public virtual int? GetReplacementForGlyphs(IList<int> glyphIds) {
        if (!CanReplaceGlyphs(glyphIds)) {
            throw new NotSupportedException(
                $"The glyphs {JavaCompat.StringValueOf(glyphIds)} cannot be replaced"
            );
        }
        return JavaCompat.MapGetNullable(this.featureMap, glyphIds);
    }

    public override int GetHashCode() {
        return JavaCompat.Hash(this.featureMap, this.name);
    }

    public override bool Equals(object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || ((object)this).GetType() != obj.GetType()) {
            return false;
        }
        var other = (MapBackedScriptFeature)obj;
        return other.name == this.name && JavaCompat.Equals(other.featureMap, this.featureMap);
    }
}
