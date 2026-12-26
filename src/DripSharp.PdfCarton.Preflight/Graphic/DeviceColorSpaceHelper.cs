// Mechanically translated from: org/apache/pdfbox/preflight/graphic/DeviceColorSpaceHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Graphic;

public class DeviceColorSpaceHelper : StandardColorSpaceHelper {
    public DeviceColorSpaceHelper(PreflightContext _context, PDColorSpace _cs)
        : base(_context, _cs) { }

    protected internal override void ProcessPatternColorSpace(PDColorSpace colorSpace) {
        base.Context.AddValidationError(
            new ValidationResult.ValidationError(
                PreflightConstants.ErrorGraphicInvalidColorSpaceForbidden,
                "Pattern ColorSpace is forbidden"
            )
        );
    }

    protected internal override void ProcessDeviceNColorSpace(PDColorSpace colorSpace) {
        base.Context.AddValidationError(
            new ValidationResult.ValidationError(
                PreflightConstants.ErrorGraphicInvalidColorSpaceForbidden,
                "DeviceN ColorSpace is forbidden"
            )
        );
    }

    protected internal override void ProcessIndexedColorSpace(PDColorSpace colorSpace) {
        var indexed = (PDIndexed)colorSpace;
        var baseColorSpace = indexed.BaseColorSpace;
        var colorSpaces = ColorSpaces.ValueOf(baseColorSpace.Name);
        switch (JavaCompat.EnumOrdinal(colorSpaces)) {
            case 4:
            case 5:
            case 6:
                base.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidColorSpaceForbidden,
                        $"{colorSpaces.Label} ColorSpace is forbidden"
                    )
                );
                break;
            default:
                ProcessAllColorSpace(baseColorSpace);
                break;
        }
    }
}
