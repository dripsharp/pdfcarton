// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/ShadingPatternValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class ShadingPatternValidationProcess : AbstractProcess {
    static readonly ILogger LOGGER = PdfCartonLogger.For(typeof(ShadingPatternValidationProcess));

    public override void Validate(PreflightContext context) {
        var vPath = context.ValidationPath;
        if (vPath.IsEmpty) {
            return;
        }
        if (!vPath.IsExpectedType(typeof(PDShading))) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicMissingObject,
                    "ShadingPattern validation required at least a PDResources"
                )
            );
        } else {
            var shadingResource = (PDShading)vPath.Peek();
            var page = vPath.GetClosestPathElement<PDPage>(typeof(PDPage));
            CheckColorSpace(context, page, shadingResource);
            CheckGraphicState(context, page, shadingResource);
        }
    }

    protected internal virtual void CheckColorSpace(
        PreflightContext context,
        PDPage page,
        PDShading shadingRes
    ) {
        try {
            var pColorSpace = context.Memory.CreateColorSpace(
                shadingRes.COSObject.GetDictionaryObject(COSName.Cs, COSName.Colorspace)
            );
            var config = context.Config;
            var csFact = config.ColorSpaceHelperFact;
            var csh = csFact.GetColorSpaceHelper(
                context,
                pColorSpace,
                ColorSpaceHelperFactory.ColorSpaceRestriction.NoPattern
            );
            csh.Validate();
        } catch (IOException e) {
            LOGGER.LogDebug(e, "Unable to get the color space");
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidUnknownColorSpace,
                    e.Message
                )
            );
        }
    }

    protected internal virtual void CheckGraphicState(
        PreflightContext context,
        PDPage page,
        PDShading shadingRes
    ) {
        var resources = (COSDictionary)shadingRes.COSObject.GetDictionaryObject(COSName.ExtGState);
        if (resources != null) {
            ContextHelper.ValidateElement(
                context,
                resources,
                PreflightConfiguration.ExtgstateProcess
            );
        }
    }
}
