// Mechanically translated from: org/apache/pdfbox/preflight/graphic/ColorSpaces.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Graphic;

public sealed class ColorSpaces {
    [JavaEnumName("Lab")]
    [JavaEnumOrdinal(0)]
    public static readonly ColorSpaces Lab = new ColorSpaces("Lab");

    [JavaEnumName("CalRGB")]
    [JavaEnumOrdinal(1)]
    public static readonly ColorSpaces CalRGB = new ColorSpaces("CalRGB");

    [JavaEnumName("CalGray")]
    [JavaEnumOrdinal(2)]
    public static readonly ColorSpaces CalGray = new ColorSpaces("CalGray");

    [JavaEnumName("DeviceN")]
    [JavaEnumOrdinal(3)]
    public static readonly ColorSpaces DeviceN = new ColorSpaces("DeviceN");

    [JavaEnumName("Indexed")]
    [JavaEnumOrdinal(4)]
    public static readonly ColorSpaces Indexed = new ColorSpaces("Indexed");

    [JavaEnumName("I")]
    [JavaEnumOrdinal(5)]
    public static readonly ColorSpaces I = new ColorSpaces("I");

    [JavaEnumName("Pattern")]
    [JavaEnumOrdinal(6)]
    public static readonly ColorSpaces Pattern = new ColorSpaces("Pattern");

    [JavaEnumName("ICCBased")]
    [JavaEnumOrdinal(7)]
    public static readonly ColorSpaces ICCBased = new ColorSpaces("ICCBased");

    [JavaEnumName("DeviceRGB")]
    [JavaEnumOrdinal(8)]
    public static readonly ColorSpaces DeviceRGB = new ColorSpaces("DeviceRGB");

    [JavaEnumName("RGB")]
    [JavaEnumOrdinal(9)]
    public static readonly ColorSpaces Rgb = new ColorSpaces("RGB");

    [JavaEnumName("DeviceGray")]
    [JavaEnumOrdinal(10)]
    public static readonly ColorSpaces DeviceGray = new ColorSpaces("DeviceGray");

    [JavaEnumName("G")]
    [JavaEnumOrdinal(11)]
    public static readonly ColorSpaces G = new ColorSpaces("G");

    [JavaEnumName("DeviceCMYK")]
    [JavaEnumOrdinal(12)]
    public static readonly ColorSpaces DeviceCMYK = new ColorSpaces("DeviceCMYK");

    [JavaEnumName("CMYK")]
    [JavaEnumOrdinal(13)]
    public static readonly ColorSpaces Cmyk = new ColorSpaces("CMYK");

    [JavaEnumName("Separation")]
    [JavaEnumOrdinal(14)]
    public static readonly ColorSpaces Separation = new ColorSpaces("Separation");

    readonly string label = null;

    ColorSpaces(string _label) {
        this.label = _label;
    }

    public string Label => this.label;

    public static ColorSpaces[] Values() => JavaCompat.EnumValues<ColorSpaces>();

    public static ColorSpaces ValueOf(string name) => JavaCompat.EnumValueOf<ColorSpaces>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
