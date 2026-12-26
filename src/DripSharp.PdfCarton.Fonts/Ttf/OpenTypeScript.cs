// Mechanically translated from: org/apache/fontbox/ttf/OpenTypeScript.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public sealed class OpenTypeScript {
    static readonly ILogger LOG;

    public const string Inherited = "Inherited";

    public const string Unknown = "Unknown";

    public const string TagDefault = "DFLT";

    static readonly IDictionary<string, string[]> UNICODE_SCRIPT_TO_OPENTYPE_TAG_MAP = null;

    static OpenTypeScript() {
        LOG = PdfCartonLogger.For(typeof(OpenTypeScript));
        {
            var table = new object[][] {
                new object[] { "Adlam", new string[] { "adlm" } },
                new object[] { "Ahom", new string[] { "ahom" } },
                new object[] { "Anatolian_Hieroglyphs", new string[] { "hluw" } },
                new object[] { "Arabic", new string[] { "arab" } },
                new object[] { "Armenian", new string[] { "armn" } },
                new object[] { "Avestan", new string[] { "avst" } },
                new object[] { "Balinese", new string[] { "bali" } },
                new object[] { "Bamum", new string[] { "bamu" } },
                new object[] { "Bassa_Vah", new string[] { "bass" } },
                new object[] { "Batak", new string[] { "batk" } },
                new object[] { "Bengali", new string[] { "bng2", "beng" } },
                new object[] { "Bhaiksuki", new string[] { "bhks" } },
                new object[] { "Bopomofo", new string[] { "bopo" } },
                new object[] { "Brahmi", new string[] { "brah" } },
                new object[] { "Braille", new string[] { "brai" } },
                new object[] { "Buginese", new string[] { "bugi" } },
                new object[] { "Buhid", new string[] { "buhd" } },
                new object[] { "Canadian_Aboriginal", new string[] { "cans" } },
                new object[] { "Carian", new string[] { "cari" } },
                new object[] { "Caucasian_Albanian", new string[] { "aghb" } },
                new object[] { "Chakma", new string[] { "cakm" } },
                new object[] { "Cham", new string[] { "cham" } },
                new object[] { "Cherokee", new string[] { "cher" } },
                new object[] { "Common", new string[] { TagDefault } },
                new object[] { "Coptic", new string[] { "copt" } },
                new object[] { "Cuneiform", new string[] { "xsux" } },
                new object[] { "Cypriot", new string[] { "cprt" } },
                new object[] { "Cyrillic", new string[] { "cyrl" } },
                new object[] { "Deseret", new string[] { "dsrt" } },
                new object[] { "Devanagari", new string[] { "dev2", "deva" } },
                new object[] { "Duployan", new string[] { "dupl" } },
                new object[] { "Egyptian_Hieroglyphs", new string[] { "egyp" } },
                new object[] { "Elbasan", new string[] { "elba" } },
                new object[] { "Ethiopic", new string[] { "ethi" } },
                new object[] { "Georgian", new string[] { "geor" } },
                new object[] { "Glagolitic", new string[] { "glag" } },
                new object[] { "Gothic", new string[] { "goth" } },
                new object[] { "Grantha", new string[] { "gran" } },
                new object[] { "Greek", new string[] { "grek" } },
                new object[] { "Gujarati", new string[] { "gjr2", "gujr" } },
                new object[] { "Gurmukhi", new string[] { "gur2", "guru" } },
                new object[] { "Han", new string[] { "hani" } },
                new object[] { "Hangul", new string[] { "hang" } },
                new object[] { "Hanunoo", new string[] { "hano" } },
                new object[] { "Hatran", new string[] { "hatr" } },
                new object[] { "Hebrew", new string[] { "hebr" } },
                new object[] { "Hiragana", new string[] { "kana" } },
                new object[] { "Imperial_Aramaic", new string[] { "armi" } },
                new object[] { Inherited, new string[] { Inherited } },
                new object[] { "Inscriptional_Pahlavi", new string[] { "phli" } },
                new object[] { "Inscriptional_Parthian", new string[] { "prti" } },
                new object[] { "Javanese", new string[] { "java" } },
                new object[] { "Kaithi", new string[] { "kthi" } },
                new object[] { "Kannada", new string[] { "knd2", "knda" } },
                new object[] { "Katakana", new string[] { "kana" } },
                new object[] { "Kayah_Li", new string[] { "kali" } },
                new object[] { "Kharoshthi", new string[] { "khar" } },
                new object[] { "Khmer", new string[] { "khmr" } },
                new object[] { "Khojki", new string[] { "khoj" } },
                new object[] { "Khudawadi", new string[] { "sind" } },
                new object[] { "Lao", new string[] { "lao " } },
                new object[] { "Latin", new string[] { "latn" } },
                new object[] { "Lepcha", new string[] { "lepc" } },
                new object[] { "Limbu", new string[] { "limb" } },
                new object[] { "Linear_A", new string[] { "lina" } },
                new object[] { "Linear_B", new string[] { "linb" } },
                new object[] { "Lisu", new string[] { "lisu" } },
                new object[] { "Lycian", new string[] { "lyci" } },
                new object[] { "Lydian", new string[] { "lydi" } },
                new object[] { "Mahajani", new string[] { "mahj" } },
                new object[] { "Malayalam", new string[] { "mlm2", "mlym" } },
                new object[] { "Mandaic", new string[] { "mand" } },
                new object[] { "Manichaean", new string[] { "mani" } },
                new object[] { "Marchen", new string[] { "marc" } },
                new object[] { "Meetei_Mayek", new string[] { "mtei" } },
                new object[] { "Mende_Kikakui", new string[] { "mend" } },
                new object[] { "Meroitic_Cursive", new string[] { "merc" } },
                new object[] { "Meroitic_Hieroglyphs", new string[] { "mero" } },
                new object[] { "Miao", new string[] { "plrd" } },
                new object[] { "Modi", new string[] { "modi" } },
                new object[] { "Mongolian", new string[] { "mong" } },
                new object[] { "Mro", new string[] { "mroo" } },
                new object[] { "Multani", new string[] { "mult" } },
                new object[] { "Myanmar", new string[] { "mym2", "mymr" } },
                new object[] { "Nabataean", new string[] { "nbat" } },
                new object[] { "Newa", new string[] { "newa" } },
                new object[] { "New_Tai_Lue", new string[] { "talu" } },
                new object[] { "Nko", new string[] { "nko " } },
                new object[] { "Ogham", new string[] { "ogam" } },
                new object[] { "Ol_Chiki", new string[] { "olck" } },
                new object[] { "Old_Italic", new string[] { "ital" } },
                new object[] { "Old_Hungarian", new string[] { "hung" } },
                new object[] { "Old_North_Arabian", new string[] { "narb" } },
                new object[] { "Old_Permic", new string[] { "perm" } },
                new object[] { "Old_Persian", new string[] { "xpeo" } },
                new object[] { "Old_South_Arabian", new string[] { "sarb" } },
                new object[] { "Old_Turkic", new string[] { "orkh" } },
                new object[] { "Oriya", new string[] { "ory2", "orya" } },
                new object[] { "Osage", new string[] { "osge" } },
                new object[] { "Osmanya", new string[] { "osma" } },
                new object[] { "Pahawh_Hmong", new string[] { "hmng" } },
                new object[] { "Palmyrene", new string[] { "palm" } },
                new object[] { "Pau_Cin_Hau", new string[] { "pauc" } },
                new object[] { "Phags_Pa", new string[] { "phag" } },
                new object[] { "Phoenician", new string[] { "phnx" } },
                new object[] { "Psalter_Pahlavi", new string[] { "phlp" } },
                new object[] { "Rejang", new string[] { "rjng" } },
                new object[] { "Runic", new string[] { "runr" } },
                new object[] { "Samaritan", new string[] { "samr" } },
                new object[] { "Saurashtra", new string[] { "saur" } },
                new object[] { "Sharada", new string[] { "shrd" } },
                new object[] { "Shavian", new string[] { "shaw" } },
                new object[] { "Siddham", new string[] { "sidd" } },
                new object[] { "SignWriting", new string[] { "sgnw" } },
                new object[] { "Sinhala", new string[] { "sinh" } },
                new object[] { "Sora_Sompeng", new string[] { "sora" } },
                new object[] { "Sundanese", new string[] { "sund" } },
                new object[] { "Syloti_Nagri", new string[] { "sylo" } },
                new object[] { "Syriac", new string[] { "syrc" } },
                new object[] { "Tagalog", new string[] { "tglg" } },
                new object[] { "Tagbanwa", new string[] { "tagb" } },
                new object[] { "Tai_Le", new string[] { "tale" } },
                new object[] { "Tai_Tham", new string[] { "lana" } },
                new object[] { "Tai_Viet", new string[] { "tavt" } },
                new object[] { "Takri", new string[] { "takr" } },
                new object[] { "Tamil", new string[] { "tml2", "taml" } },
                new object[] { "Tangut", new string[] { "tang" } },
                new object[] { "Telugu", new string[] { "tel2", "telu" } },
                new object[] { "Thaana", new string[] { "thaa" } },
                new object[] { "Thai", new string[] { "thai" } },
                new object[] { "Tibetan", new string[] { "tibt" } },
                new object[] { "Tifinagh", new string[] { "tfng" } },
                new object[] { "Tirhuta", new string[] { "tirh" } },
                new object[] { "Ugaritic", new string[] { "ugar" } },
                new object[] { Unknown, new string[] { TagDefault } },
                new object[] { "Vai", new string[] { "vai " } },
                new object[] { "Warang_Citi", new string[] { "wara" } },
                new object[] { "Yi", new string[] { "yi  " } },
            };
            UNICODE_SCRIPT_TO_OPENTYPE_TAG_MAP =
                JavaCompat.NewJavaDictionary<string, string[]>(table.Length);
            foreach (var array in table) {
                UNICODE_SCRIPT_TO_OPENTYPE_TAG_MAP[(string)array[0]] = (string[])array[1];
            }
        }
        {
            string path = "/org/apache/fontbox/unicode/Scripts.txt";
            try {
                using (var resourceAsStream =
                    JavaCompat.ClassGetResourceAsStream(typeof(OpenTypeScript), path)
                )
                using (Stream input = new BufferedStream(resourceAsStream)) {
                    ParseScriptsFile(input);
                }
            } catch (IOException e) {
                LOG.LogWarning(
                    e,
                    "Could not parse Scripts.txt, mirroring char map will be empty: {Message}",
                    e.Message
                );
            }
        }
    }

    static int[] unicodeRangeStarts = null;

    static string[] unicodeRangeScripts = null;

    /* merged static initializer */

    OpenTypeScript() { }

    static void ParseScriptsFile(Stream inputStream) {
        IDictionary<int[], string> unicodeRanges = new JavaTreeMap<int[], string>(
            Comparer<int[]>.Create((o1, o2) => JavaCompat.CompareInt(o1[0], o2[0]))
        );
        using (var rd = new JavaLineNumberReader(
            new StreamReader(inputStream, JavaStandardCharsets.USASCII)
        )) {
            var lastRange = new int[] { int.MinValue, int.MinValue };
            string lastScript = null;
            do {
                var s = rd.ReadLine();
                if (s == null) {
                    break;
                }
                var comment = JavaCompat.StringIndexOf(s, (int)'#');
                if (comment != -1) {
                    s = s.Substring(0, comment);
                }
                if (s.Length < 2) {
                    continue;
                }
                var st = new JavaStringTokenizer(s, ";");
                var nFields = st.countTokens();
                if (nFields < 2) {
                    continue;
                }
                var characters = JavaCompat.StringTrim(st.nextToken());
                var script = JavaCompat.StringTrim(st.nextToken());
                var range = new int[2];
                var rangeDelim = characters.IndexOf("..", StringComparison.Ordinal);
                if (rangeDelim == -1) {
                    range[0] = range[1] = JavaCompat.ParseInt(characters, 16);
                } else {
                    range[0] = JavaCompat.ParseInt(characters.Substring(0, rangeDelim), 16);
                    range[1] = JavaCompat.ParseInt(characters.Substring(rangeDelim + 2), 16);
                }
                if (range[0] == lastRange[1] + 1 && script == lastScript) {
                    lastRange[1] = range[1];
                } else {
                    unicodeRanges[range] = script;
                    lastRange = range;
                    lastScript = script;
                }
            } while (true);
        }
        unicodeRangeStarts = new int[unicodeRanges.Count];
        unicodeRangeScripts = new string[unicodeRanges.Count];
        int i = 0;
        foreach (var e in JavaCompat.MapEntrySet(unicodeRanges)) {
            unicodeRangeStarts[i] = e.Key[0];
            unicodeRangeScripts[i] = e.Value;
            i++;
        }
    }

    static string GetUnicodeScript(int codePoint) {
        EnsureValidCodePoint(codePoint);
        var type = JavaCompat.CharacterType(codePoint);
        if (type == 0) {
            return Unknown;
        }
        var scriptIndex = JavaCompat.BinarySearch(unicodeRangeStarts, codePoint);
        if (scriptIndex < 0) {
            scriptIndex = -scriptIndex - 2;
        }
        return unicodeRangeScripts[scriptIndex];
    }

    public static string[] GetScriptTags(int codePoint) {
        EnsureValidCodePoint(codePoint);
        var unicode = GetUnicodeScript(codePoint);
        return JavaCompat.MapGet(UNICODE_SCRIPT_TO_OPENTYPE_TAG_MAP, unicode);
    }

    static void EnsureValidCodePoint(int codePoint) {
        if (codePoint < 0 || codePoint > 0x10ffff) {
            throw new ArgumentException($"Invalid codepoint: {codePoint}");
        }
    }
}
