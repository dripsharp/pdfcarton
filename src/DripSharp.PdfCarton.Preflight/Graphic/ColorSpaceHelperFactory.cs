// Mechanically translated from: org/apache/pdfbox/preflight/graphic/ColorSpaceHelperFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.Preflight.Graphic;

public class ColorSpaceHelperFactory {
    public virtual IColorSpaceHelper GetColorSpaceHelper(
        PreflightContext context,
        PDColorSpace cs,
        ColorSpaceRestriction csr
    ) {
        switch (csr) {
            case ColorSpaceRestriction.NoPattern:
                return new NoPatternColorSpaceHelper(context, cs);
            case ColorSpaceRestriction.OnlyDevice:
                return new DeviceColorSpaceHelper(context, cs);
            default:
                return new StandardColorSpaceHelper(context, cs);
        }
    }

    public enum ColorSpaceRestriction {
        NoRestriction,
        NoPattern,
        OnlyDevice,
    }
}
