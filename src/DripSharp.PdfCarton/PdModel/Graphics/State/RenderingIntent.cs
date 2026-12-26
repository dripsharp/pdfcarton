// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/RenderingIntent.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public sealed class RenderingIntent {
    [JavaEnumName("ABSOLUTE_COLORIMETRIC")]
    [JavaEnumOrdinal(0)]
    public static readonly RenderingIntent AbsoluteColorimetric =
        new RenderingIntent("AbsoluteColorimetric");

    [JavaEnumName("RELATIVE_COLORIMETRIC")]
    [JavaEnumOrdinal(1)]
    public static readonly RenderingIntent RelativeColorimetric =
        new RenderingIntent("RelativeColorimetric");

    [JavaEnumName("SATURATION")]
    [JavaEnumOrdinal(2)]
    public static readonly RenderingIntent Saturation = new RenderingIntent("Saturation");

    [JavaEnumName("PERCEPTUAL")]
    [JavaEnumOrdinal(3)]
    public static readonly RenderingIntent Perceptual = new RenderingIntent("Perceptual");

    public static RenderingIntent FromString(string value) {
        foreach (var instance in Values()) {
            if (instance.value == value) {
                return instance;
            }
        }
        return RelativeColorimetric;
    }

    readonly string value = null;

    RenderingIntent(string value) {
        this.value = value;
    }

    public string StringValue => this.value;

    public static RenderingIntent[] Values() => JavaCompat.EnumValues<RenderingIntent>();

    public static RenderingIntent ValueOf(string name) => JavaCompat.EnumValueOf<RenderingIntent>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
