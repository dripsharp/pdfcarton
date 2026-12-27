// Mechanically translated from: org/apache/fontbox/cff/CFFExpertSubsetCharset.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public sealed class CFFExpertSubsetCharset : CFFCharsetType1 {
    const int CHAR_CODE = 0;

    const int CHAR_NAME = 1;

    CFFExpertSubsetCharset() {
        var cffExpertSubsetCharsetTable = new object[][] {
            new object[] { 0, ".notdef" },
            new object[] { 1, "space" },
            new object[] { 231, "dollaroldstyle" },
            new object[] { 232, "dollarsuperior" },
            new object[] { 235, "parenleftsuperior" },
            new object[] { 236, "parenrightsuperior" },
            new object[] { 237, "twodotenleader" },
            new object[] { 238, "onedotenleader" },
            new object[] { 13, "comma" },
            new object[] { 14, "hyphen" },
            new object[] { 15, "period" },
            new object[] { 99, "fraction" },
            new object[] { 239, "zerooldstyle" },
            new object[] { 240, "oneoldstyle" },
            new object[] { 241, "twooldstyle" },
            new object[] { 242, "threeoldstyle" },
            new object[] { 243, "fouroldstyle" },
            new object[] { 244, "fiveoldstyle" },
            new object[] { 245, "sixoldstyle" },
            new object[] { 246, "sevenoldstyle" },
            new object[] { 247, "eightoldstyle" },
            new object[] { 248, "nineoldstyle" },
            new object[] { 27, "colon" },
            new object[] { 28, "semicolon" },
            new object[] { 249, "commasuperior" },
            new object[] { 250, "threequartersemdash" },
            new object[] { 251, "periodsuperior" },
            new object[] { 253, "asuperior" },
            new object[] { 254, "bsuperior" },
            new object[] { 255, "centsuperior" },
            new object[] { 256, "dsuperior" },
            new object[] { 257, "esuperior" },
            new object[] { 258, "isuperior" },
            new object[] { 259, "lsuperior" },
            new object[] { 260, "msuperior" },
            new object[] { 261, "nsuperior" },
            new object[] { 262, "osuperior" },
            new object[] { 263, "rsuperior" },
            new object[] { 264, "ssuperior" },
            new object[] { 265, "tsuperior" },
            new object[] { 266, "ff" },
            new object[] { 109, "fi" },
            new object[] { 110, "fl" },
            new object[] { 267, "ffi" },
            new object[] { 268, "ffl" },
            new object[] { 269, "parenleftinferior" },
            new object[] { 270, "parenrightinferior" },
            new object[] { 272, "hyphensuperior" },
            new object[] { 300, "colonmonetary" },
            new object[] { 301, "onefitted" },
            new object[] { 302, "rupiah" },
            new object[] { 305, "centoldstyle" },
            new object[] { 314, "figuredash" },
            new object[] { 315, "hypheninferior" },
            new object[] { 158, "onequarter" },
            new object[] { 155, "onehalf" },
            new object[] { 163, "threequarters" },
            new object[] { 320, "oneeighth" },
            new object[] { 321, "threeeighths" },
            new object[] { 322, "fiveeighths" },
            new object[] { 323, "seveneighths" },
            new object[] { 324, "onethird" },
            new object[] { 325, "twothirds" },
            new object[] { 326, "zerosuperior" },
            new object[] { 150, "onesuperior" },
            new object[] { 164, "twosuperior" },
            new object[] { 169, "threesuperior" },
            new object[] { 327, "foursuperior" },
            new object[] { 328, "fivesuperior" },
            new object[] { 329, "sixsuperior" },
            new object[] { 330, "sevensuperior" },
            new object[] { 331, "eightsuperior" },
            new object[] { 332, "ninesuperior" },
            new object[] { 333, "zeroinferior" },
            new object[] { 334, "oneinferior" },
            new object[] { 335, "twoinferior" },
            new object[] { 336, "threeinferior" },
            new object[] { 337, "fourinferior" },
            new object[] { 338, "fiveinferior" },
            new object[] { 339, "sixinferior" },
            new object[] { 340, "seveninferior" },
            new object[] { 341, "eightinferior" },
            new object[] { 342, "nineinferior" },
            new object[] { 343, "centinferior" },
            new object[] { 344, "dollarinferior" },
            new object[] { 345, "periodinferior" },
            new object[] { 346, "commainferior" },
        };
        int gid = 0;
        foreach (var charsetEntry in cffExpertSubsetCharsetTable) {
            AddSID(
                gid++,
                ((int?)charsetEntry[CHAR_CODE]).Value,
                JavaCompat.StringValueOf(charsetEntry[CHAR_NAME])
            );
        }
    }

    public static CFFExpertSubsetCharset Instance => INSTANCE;

    static readonly CFFExpertSubsetCharset INSTANCE;

    static CFFExpertSubsetCharset() {
        INSTANCE = new CFFExpertSubsetCharset();
    }
}
