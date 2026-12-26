// Mechanically translated from: org/apache/pdfbox/util/StringUtil.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text.RegularExpressions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util;

public sealed class StringUtil {
    public static readonly Regex PatternSpace = JavaCompat.CompileRegex("\\s");

    public static string[] SplitOnSpace(string s) {
        // Every line of a cross-reference table comes here, so plain ASCII does without
        // the regular expression. The rules are those of String.split.
        int parts = 1;
        int start = 0;
        int i = 0;
        while (i < s.Length && s[i] < 128) {
            if (IsSpace(s[i])) {
                parts++;
            }
            i++;
        }
        if (i == s.Length) {
            if (parts == 1) {
                return new string[] { s };
            }
            var end = s.Length;
            while (end > 0 && IsSpace(s[end - 1])) {
                end--;
                parts--;
            }
            if (end == 0) {
                return new string[0];
            }
            var result = new string[parts];
            for (int part = 0; part < parts; part++) {
                i = start;
                while (i < end && !IsSpace(s[i])) {
                    i++;
                }
                result[part] = s.Substring(start, i - start);
                start = i + 1;
            }
            return result;
        }
        return JavaCompat.RegexSplit(PatternSpace, s, 0);
    }

    static bool IsSpace(char c) {
        return c == ' ' || (c >= '\t' && c <= '\r');
    }

    public static string[] TokenizeOnSpace(string s) {
        return JavaCompat.StringSplit(
            s,
            $"(?<={JavaCompat.StringValueOf(PatternSpace)})|(?={JavaCompat.StringValueOf(PatternSpace)})",
            0
        );
    }
}
