// Mechanically translated from: org/apache/pdfbox/preflight/graphic/ColorSpaceHelperFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Graphic;

public class ColorSpaceHelperFactory {
    public virtual IColorSpaceHelper GetColorSpaceHelper(
        PreflightContext context,
        PDColorSpace cs,
        ColorSpaceRestriction csr
    ) {
        switch (JavaCompat.EnumOrdinal(csr)) {
            case 1:
                return new NoPatternColorSpaceHelper(context, cs);
            case 2:
                return new DeviceColorSpaceHelper(context, cs);
            default:
                return new StandardColorSpaceHelper(context, cs);
        }
    }

    public sealed class ColorSpaceRestriction {
        [JavaEnumName("NO_RESTRICTION")]
        [JavaEnumOrdinal(0)]
        public static readonly ColorSpaceRestriction NoRestriction = new ColorSpaceRestriction();

        [JavaEnumName("NO_PATTERN")]
        [JavaEnumOrdinal(1)]
        public static readonly ColorSpaceRestriction NoPattern = new ColorSpaceRestriction();

        [JavaEnumName("ONLY_DEVICE")]
        [JavaEnumOrdinal(2)]
        public static readonly ColorSpaceRestriction OnlyDevice = new ColorSpaceRestriction();

        ColorSpaceRestriction() { }

        public static ColorSpaceRestriction[] Values() => JavaCompat.EnumValues<ColorSpaceRestriction>();

        public static ColorSpaceRestriction ValueOf(string name) =>
            JavaCompat.EnumValueOf<ColorSpaceRestriction>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }
}
