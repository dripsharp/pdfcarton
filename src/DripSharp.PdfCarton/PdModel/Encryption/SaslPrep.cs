// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/SaslPrep.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Text;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

class SaslPrep {
    SaslPrep() { }

    internal static string SaslPrepQuery(string str) {
        return saslPrep(str, true);
    }

    internal static string SaslPrepStored(string str) {
        return saslPrep(str, false);
    }

    static string saslPrep(string str, bool allowUnassigned) {
        var chars = str.ToCharArray();
        for (int i = 0; i < str.Length; i++) {
            var ch = str[i];
            if (NonAsciiSpace(ch)) {
                chars[i] = ' ';
            }
        }
        int length = 0;
        for (int i = 0; i < str.Length; i++) {
            var ch = chars[i];
            if (!MappedToNothing(ch)) {
                chars[length++] = ch;
            }
        }
        var normalized = JavaCompat.Normalize(
            JavaCompat.CharBufferWrap(chars, 0, length),
            NormalizationForm.FormKC
        );
        bool containsRandALCat = false;
        bool containsLCat = false;
        bool initialRandALCat = false;
        int i2 = 0;
        while (i2 < normalized.Length) {
            var codepoint = JavaCompat.CodePointAt(normalized, i2);
            if (Prohibited(codepoint)) {
                throw new ArgumentException(
                    $"Prohibited character '{JavaCompat.CharacterName(codepoint)}' at position {i2}"
                );
            }
            var directionality = DrawingHelpers.CharacterDirectionality(codepoint);
            var isRandALcat = directionality == 1 || directionality == 2;
            containsRandALCat |= isRandALcat;
            containsLCat |= directionality == 0;
            initialRandALCat |= i2 == 0 && isRandALcat;
            if (!allowUnassigned && !JavaCompat.CharacterIsDefined(codepoint)) {
                throw new ArgumentException($"Character at position {i2} is unassigned");
            }
            i2 += JavaCompat.CharacterCharCount(codepoint);
            if (initialRandALCat && i2 >= normalized.Length && !isRandALcat) {
                throw new ArgumentException("First character is RandALCat, but last character is not");
            }
        }
        if (containsRandALCat && containsLCat) {
            throw new ArgumentException("Contains both RandALCat characters and LCat characters");
        }
        return normalized;
    }

    internal static bool Prohibited(int codepoint) {
        return NonAsciiSpace((char)codepoint)
            || AsciiControl((char)codepoint)
            || NonAsciiControl(codepoint)
            || PrivateUse(codepoint)
            || NonCharacterCodePoint(codepoint)
            || SurrogateCodePoint(codepoint)
            || InappropriateForPlainText(codepoint)
            || InappropriateForCanonical(codepoint)
            || ChangeDisplayProperties(codepoint)
            || Tagging(codepoint);
    }

    static bool Tagging(int codepoint) {
        return codepoint == 917505 || (917536 <= codepoint && codepoint <= 917631);
    }

    static bool ChangeDisplayProperties(int codepoint) {
        return codepoint == 832
            || codepoint == 833
            || codepoint == 8206
            || codepoint == 8207
            || codepoint == 8234
            || codepoint == 8235
            || codepoint == 8236
            || codepoint == 8237
            || codepoint == 8238
            || codepoint == 8298
            || codepoint == 8299
            || codepoint == 8300
            || codepoint == 8301
            || codepoint == 8302
            || codepoint == 8303;
    }

    static bool InappropriateForCanonical(int codepoint) {
        return 12272 <= codepoint && codepoint <= 12283;
    }

    static bool InappropriateForPlainText(int codepoint) {
        return codepoint == 65529
            || codepoint == 65530
            || codepoint == 65531
            || codepoint == 65532
            || codepoint == 65533;
    }

    static bool SurrogateCodePoint(int codepoint) {
        return 55296 <= codepoint && codepoint <= 57343;
    }

    static bool NonCharacterCodePoint(int codepoint) {
        return (64976 <= codepoint && codepoint <= 65007)
            || (65534 <= codepoint && codepoint <= 65535)
            || (131070 <= codepoint && codepoint <= 131071)
            || (196606 <= codepoint && codepoint <= 196607)
            || (262142 <= codepoint && codepoint <= 262143)
            || (327678 <= codepoint && codepoint <= 327679)
            || (393214 <= codepoint && codepoint <= 393215)
            || (458750 <= codepoint && codepoint <= 458751)
            || (524286 <= codepoint && codepoint <= 524287)
            || (589822 <= codepoint && codepoint <= 589823)
            || (655358 <= codepoint && codepoint <= 655359)
            || (720894 <= codepoint && codepoint <= 720895)
            || (786430 <= codepoint && codepoint <= 786431)
            || (851966 <= codepoint && codepoint <= 851967)
            || (917502 <= codepoint && codepoint <= 917503)
            || (983038 <= codepoint && codepoint <= 983039)
            || (1048574 <= codepoint && codepoint <= 1048575)
            || (1114110 <= codepoint && codepoint <= 1114111);
    }

    static bool PrivateUse(int codepoint) {
        return (57344 <= codepoint && codepoint <= 63743)
            || (983040 <= codepoint && codepoint <= 1048573)
            || (1048576 <= codepoint && codepoint <= 1114109);
    }

    static bool NonAsciiControl(int codepoint) {
        return (128 <= codepoint && codepoint <= 159)
            || codepoint == 1757
            || codepoint == 1807
            || codepoint == 6158
            || codepoint == 8204
            || codepoint == 8205
            || codepoint == 8232
            || codepoint == 8233
            || codepoint == 8288
            || codepoint == 8289
            || codepoint == 8290
            || codepoint == 8291
            || (8298 <= codepoint && codepoint <= 8303)
            || codepoint == 65279
            || (65529 <= codepoint && codepoint <= 65532)
            || (119155 <= codepoint && codepoint <= 119162);
    }

    static bool AsciiControl(char ch) {
        return ((int)'\u0000' <= (int)ch && (int)ch <= (int)'\u001F') || (int)ch == (int)'\u007F';
    }

    static bool NonAsciiSpace(char ch) {
        return (int)ch == (int)'\u00A0'
            || (int)ch == (int)'\u1680'
            || ((int)'\u2000' <= (int)ch && (int)ch <= (int)'\u200B')
            || (int)ch == (int)'\u202F'
            || (int)ch == (int)'\u205F'
            || (int)ch == (int)'\u3000';
    }

    static bool MappedToNothing(char ch) {
        return (int)ch == (int)'\u00AD'
            || (int)ch == (int)'\u034F'
            || (int)ch == (int)'\u1806'
            || (int)ch == (int)'\u180B'
            || (int)ch == (int)'\u180C'
            || (int)ch == (int)'\u180D'
            || (int)ch == (int)'\u200B'
            || (int)ch == (int)'\u200C'
            || (int)ch == (int)'\u200D'
            || (int)ch == (int)'\u2060'
            || ((int)'\uFE00' <= (int)ch && (int)ch <= (int)'\uFE0F')
            || (int)ch == (int)'\uFEFF';
    }
}
