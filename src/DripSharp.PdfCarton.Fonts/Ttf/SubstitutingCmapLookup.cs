// Mechanically translated from: org/apache/fontbox/ttf/SubstitutingCmapLookup.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class SubstitutingCmapLookup : ICmapLookup {
    readonly CmapSubtable cmap = null;

    readonly GlyphSubstitutionTable gsub = null;

    readonly IList<string> enabledFeatures = null;

    public SubstitutingCmapLookup(
        CmapSubtable cmap,
        GlyphSubstitutionTable gsub,
        IList<string> enabledFeatures
    ) {
        this.cmap = cmap;
        this.gsub = gsub;
        this.enabledFeatures = enabledFeatures;
    }

    public virtual int GetGlyphId(int characterCode) {
        var gid = this.cmap.GetGlyphId(characterCode);
        var scriptTags = OpenTypeScript.GetScriptTags(characterCode);
        return this.gsub.GetSubstitution(gid, scriptTags, this.enabledFeatures);
    }

    public virtual IList<int> GetCharCodes(int gid) {
        return this.cmap.GetCharCodes(this.gsub.GetUnsubstitution(gid));
    }
}
