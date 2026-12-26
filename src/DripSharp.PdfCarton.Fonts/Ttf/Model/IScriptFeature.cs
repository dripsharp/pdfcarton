// Mechanically translated from: org/apache/fontbox/ttf/model/ScriptFeature.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Fonts.Ttf.Model;

public interface IScriptFeature {
    public string Name { get; }

    public ISet<IList<int>> AllGlyphIdsForSubstitution { get; }

    public bool CanReplaceGlyphs(IList<int> glyphIds);

    public int? GetReplacementForGlyphs(IList<int> glyphIds);
}
