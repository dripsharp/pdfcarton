// Mechanically translated from: org/apache/fontbox/cff/CFFOperator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public sealed class CFFOperator {
    CFFOperator() { }

    static void Register(int b0, string name) {
        Register(b0, 0, name);
    }

    static void Register(int b0, int b1, string name) {
        keyMap[CalculateKey(b0, b1)] = name;
    }

    public static string GetOperator(int b0) {
        return GetOperator(b0, 0);
    }

    public static string GetOperator(int b0, int b1) {
        return JavaCompat.MapGet(keyMap, CalculateKey(b0, b1));
    }

    static int CalculateKey(int b0, int b1) {
        return (b1 << 8) + b0;
    }

    static readonly IDictionary<int, string> keyMap;

    static CFFOperator() {
        keyMap = new JavaLinkedHashMap<int, string>(52);
        {
            Register(0, "version");
            Register(1, "Notice");
            Register(12, 0, "Copyright");
            Register(2, "FullName");
            Register(3, "FamilyName");
            Register(4, "Weight");
            Register(12, 1, "isFixedPitch");
            Register(12, 2, "ItalicAngle");
            Register(12, 3, "UnderlinePosition");
            Register(12, 4, "UnderlineThickness");
            Register(12, 5, "PaintType");
            Register(12, 6, "CharstringType");
            Register(12, 7, "FontMatrix");
            Register(13, "UniqueID");
            Register(5, "FontBBox");
            Register(12, 8, "StrokeWidth");
            Register(14, "XUID");
            Register(15, "charset");
            Register(16, "Encoding");
            Register(17, "CharStrings");
            Register(18, "Private");
            Register(12, 20, "SyntheticBase");
            Register(12, 21, "PostScript");
            Register(12, 22, "BaseFontName");
            Register(12, 23, "BaseFontBlend");
            Register(12, 30, "ROS");
            Register(12, 31, "CIDFontVersion");
            Register(12, 32, "CIDFontRevision");
            Register(12, 33, "CIDFontType");
            Register(12, 34, "CIDCount");
            Register(12, 35, "UIDBase");
            Register(12, 36, "FDArray");
            Register(12, 37, "FDSelect");
            Register(12, 38, "FontName");
            Register(6, "BlueValues");
            Register(7, "OtherBlues");
            Register(8, "FamilyBlues");
            Register(9, "FamilyOtherBlues");
            Register(12, 9, "BlueScale");
            Register(12, 10, "BlueShift");
            Register(12, 11, "BlueFuzz");
            Register(10, "StdHW");
            Register(11, "StdVW");
            Register(12, 12, "StemSnapH");
            Register(12, 13, "StemSnapV");
            Register(12, 14, "ForceBold");
            Register(12, 15, "LanguageGroup");
            Register(12, 16, "ExpansionFactor");
            Register(12, 17, "initialRandomSeed");
            Register(19, "Subrs");
            Register(20, "defaultWidthX");
            Register(21, "nominalWidthX");
        }
    }
}
