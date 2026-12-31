// Mechanically translated from: org/apache/pdfbox/preflight/xobject/XObjImageValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Preflight.XObject;

public class XObjImageValidator : AbstractXObjValidator {
    static readonly ILogger LOGGER = PdfCartonLogger.For(typeof(XObjImageValidator));

    protected internal PDImageXObject XImage;

    public XObjImageValidator(PreflightContext context, PDImageXObject xobj)
        : base(context, xobj.COSObject) {
        this.XImage = null;

        this.XImage = xobj;
    }

    protected internal override void CheckMandatoryFields() {
        var res = this.Xobject.GetItem(COSName.Width) != null;
        res = res && this.Xobject.GetItem(COSName.Height) != null;
        if (!res) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(PreflightConstants.ErrorGraphicMissingField)
            );
        }
    }

    protected internal virtual void CheckAlternates() {
        if (this.Xobject.GetItem("Alternates") != null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedKey,
                    "Unexpected 'Alternates' Key"
                )
            );
        }
    }

    protected internal virtual void CheckInterpolate() {
        if (this.Xobject.GetItem(COSName.Interpolate) != null
            && this.Xobject.GetBoolean(COSName.Interpolate, true)
        ) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                    "Unexpected 'true' value for 'Interpolate' Key"
                )
            );
        }
    }

    protected internal virtual void CheckIntent() {
        var renderingIntent = base.Xobject.GetCOSName(COSName.Intent);
        if (renderingIntent != null && !RenderingIntents.Contains(renderingIntent)) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                    $"Unexpected value '{renderingIntent.Value}' for Intent key in image"
                )
            );
        }
    }

    protected internal virtual void CheckBPC() {
        var bpc = this.XImage.BitsPerComponent;
        if (bpc != 1 && bpc != 2 && bpc != 4 && bpc != 8) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                    $"Unexpected value {bpc} for BitsPerComponent key in image"
                )
            );
        }
    }

    protected internal virtual void CheckColorSpaceAndImageMask() {
        var csImg = this.Xobject.GetItem(COSName.Colorspace);
        var bitsPerComp = this.Xobject.GetDictionaryObject(COSName.BitsPerComponent);
        var mask = this.Xobject.GetItem(COSName.Mask);
        if (IsImageMaskTrue) {
            if (csImg != null || mask != null) {
                base.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicUnexpectedKey,
                        "ImageMask entry is true, ColorSpace and Mask are forbidden."
                    )
                );
            }
            if (bitsPerComp is COSInteger && ((COSInteger)bitsPerComp).IntValue != 1) {
                base.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                        "ImageMask entry is true, BitsPerComponent must be absent or 1."
                    )
                );
            }
        } else {
            try {
                var config = base.Context.Config;
                var csFact = config.ColorSpaceHelperFact;
                var pdCS = base.Context.Memory.CreateColorSpace(csImg);
                var csh = csFact.GetColorSpaceHelper(
                    base.Context,
                    pdCS,
                    ColorSpaceHelperFactory.ColorSpaceRestriction.NoPattern
                );
                csh.Validate();
            } catch (IOException e) {
                LOGGER.LogDebug(e, "Couldn't create PDColorSpace {CsImg}", csImg?.ShortText);
                base.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalidUnknownColorSpace
                    )
                );
            }
        }
    }

    bool IsImageMaskTrue {
        get {
            var imgMask = this.Xobject.GetItem("ImageMask");
            if (imgMask is COSBoolean) {
                return ((COSBoolean)imgMask).Value;
            } else {
                return false;
            }
        }
    }

    public override void Validate() {
        base.Validate();
        CheckAlternates();
        CheckInterpolate();
        CheckIntent();
        CheckBPC();
        CheckColorSpaceAndImageMask();
    }
}
