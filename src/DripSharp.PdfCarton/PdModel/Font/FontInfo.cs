// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FontInfo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

public abstract class FontInfo {
    public abstract string PostScriptName { get; }

    public abstract FontFormat Format { get; }

    public abstract CIDSystemInfo CIDSystemInfo { get; }

    public abstract FontBoxFont Font { get; }

    public abstract int FamilyClass { get; }

    public abstract int WeightClass { get; }

    internal int WeightClassAsPanose {
        get {
            var usWeightClass = WeightClass;
            switch (usWeightClass) {
                case var __case_82_18_0 when __case_82_18_0 == -1:
                    return 0;
                case var __case_83_18_0 when __case_83_18_0 == 0:
                    return 0;
                case var __case_84_18_0 when __case_84_18_0 == 100:
                    return 2;
                case var __case_85_18_0 when __case_85_18_0 == 200:
                    return 3;
                case var __case_86_18_0 when __case_86_18_0 == 300:
                    return 4;
                case var __case_87_18_0 when __case_87_18_0 == 400:
                    return 5;
                case var __case_88_18_0 when __case_88_18_0 == 500:
                    return 6;
                case var __case_89_18_0 when __case_89_18_0 == 600:
                    return 7;
                case var __case_90_18_0 when __case_90_18_0 == 700:
                    return 8;
                case var __case_91_18_0 when __case_91_18_0 == 800:
                    return 9;
                case var __case_92_18_0 when __case_92_18_0 == 900:
                    return 10;
                default:
                    return 0;
            }
        }
    }

    public abstract int CodePageRange1 { get; }

    public abstract int CodePageRange2 { get; }

    internal long CodePageRange {
        get {
            var range1 = CodePageRange1 & 4294967295L;
            var range2 = CodePageRange2 & 4294967295L;
            return (range2 << 32) | range1;
        }
    }

    public abstract int MacStyle { get; }

    public abstract PDPanoseClassification Panose { get; }

    public override string ToString() {
        return $"{PostScriptName} ({Format}, mac: 0x{JavaCompat.ToHexString(MacStyle)}, os/2: 0x{JavaCompat.ToHexString(FamilyClass)}, cid: {CIDSystemInfo})";
    }

    public FontInfo() { }
}
