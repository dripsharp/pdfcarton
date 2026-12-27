// Mechanically translated from: org/apache/fontbox/ttf/gsub/CompoundCharacterTokenizer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class CompoundCharacterTokenizer {
    const string GLYPH_ID_SEPARATOR = "_";

    readonly Regex regexExpression = null;

    public CompoundCharacterTokenizer(ISet<string> compoundWords) {
        ValidateCompoundWords(compoundWords);
        this.regexExpression = JavaCompat.CompileRegex(GetRegexFromTokens(compoundWords));
    }

    public CompoundCharacterTokenizer(Regex pattern) {
        this.regexExpression = pattern;
    }

    void ValidateCompoundWords(ISet<string> compoundWords) {
        if (compoundWords == null || compoundWords.Count == 0) {
            throw new ArgumentException("Compound words cannot be null or empty");
        }
        JavaCompat.ForEach(
            compoundWords,
            (word) => {
                if (!word.StartsWith(GLYPH_ID_SEPARATOR, StringComparison.Ordinal)
                    || !word.EndsWith(GLYPH_ID_SEPARATOR, StringComparison.Ordinal)
                ) {
                    throw new ArgumentException(
                        $"Compound words should start and end with {GLYPH_ID_SEPARATOR}"
                    );
                }
            }
        );
    }

    public virtual IList<string> Tokenize(string text) {
        IList<string> tokens = new List<string>();
        var regexMatcher = JavaCompat.RegexMatcher(this.regexExpression, text);
        int lastIndexOfPrevMatch = 0;
        while (regexMatcher.Find(lastIndexOfPrevMatch)) {
            var beginIndexOfNextMatch = regexMatcher.Start();
            var prevToken =
                text.Substring(lastIndexOfPrevMatch, beginIndexOfNextMatch - lastIndexOfPrevMatch);
            if (prevToken.Length != 0) {
                tokens.Add(prevToken);
            }
            var currentMatch = regexMatcher.Group();
            tokens.Add(currentMatch);
            lastIndexOfPrevMatch = regexMatcher.End();
            if (lastIndexOfPrevMatch < text.Length && (int)text[lastIndexOfPrevMatch] != (int)'_') {
                --lastIndexOfPrevMatch;
            }
        }
        var tail = text.Substring(lastIndexOfPrevMatch);
        if (tail.Length != 0) {
            tokens.Add(tail);
        }
        return tokens;
    }

    string GetRegexFromTokens(ISet<string> compoundWords) {
        var sj = new JavaStringJoiner(")|(", "(", ")");
        JavaCompat.ForEach(compoundWords, (value0) => { sj.add(value0); });
        return sj.toString();
    }
}
