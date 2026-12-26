// Mechanically translated from: org/apache/fontbox/ttf/gsub/GlyphArraySplitterRegexImpl.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GlyphArraySplitterRegexImpl : GlyphArraySplitter {
    const string GLYPH_ID_SEPARATOR = "_";

    readonly CompoundCharacterTokenizer compoundCharacterTokenizer = null;

    public GlyphArraySplitterRegexImpl(ISet<IList<int>> matchers) {
        this.compoundCharacterTokenizer = new CompoundCharacterTokenizer(GetMatchersAsStrings(matchers));
    }

    public virtual IList<IList<int>> Split(IList<int> glyphIds) {
        var originalGlyphsAsText = ConvertGlyphIdsToString(glyphIds);
        var tokens = this.compoundCharacterTokenizer.Tokenize(originalGlyphsAsText);
        IList<IList<int>> modifiedGlyphs = new List<IList<int>>(tokens.Count);
        JavaCompat.ForEach(
            tokens,
            (token) => JavaCompat.Add(modifiedGlyphs, ConvertGlyphIdsToList(token))
        );
        return modifiedGlyphs;
    }

    ISet<string> GetMatchersAsStrings(ISet<IList<int>> matchers) {
        ISet<string> stringMatchers = new SortedSet<string>(
            Comparer<string>.Create((s1, s2) => {
                if (s1.Length == s2.Length) {
                    return JavaCompat.StringCompareTo(s2, s1);
                }
                return s2.Length - s1.Length;
            })
        );
        JavaCompat.ForEach(
            matchers,
            (glyphIds) => stringMatchers.Add(ConvertGlyphIdsToString(glyphIds))
        );
        return stringMatchers;
    }

    string ConvertGlyphIdsToString(IList<int> glyphIds) {
        var sb = new StringBuilder(20);
        sb.Append(GLYPH_ID_SEPARATOR);
        JavaCompat.ForEach(
            glyphIds,
            (glyphId) => sb.Append(JavaCompat.StringValueOf(glyphId)).Append(GLYPH_ID_SEPARATOR)
        );
        return sb.ToString();
    }

    IList<int> ConvertGlyphIdsToList(string glyphIdsAsString) {
        IList<int> gsubProcessedGlyphsIds = new List<int>();
        foreach (var __foreachValue_glyphId in JavaCompat.StringSplit(
            glyphIdsAsString,
            GLYPH_ID_SEPARATOR,
            0
        )) {
            var glyphId = __foreachValue_glyphId;
            {
                glyphId = JavaCompat.StringTrim(glyphId);
                if (glyphId.Length == 0) {
                    continue;
                }
                gsubProcessedGlyphsIds.Add(JavaCompat.ParseInt(glyphId, 10));
            }
        }
        return gsubProcessedGlyphsIds;
    }
}
