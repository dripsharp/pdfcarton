// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/SinglePageValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Preflight.Content;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class SinglePageValidationProcess : AbstractProcess {
    static readonly ILogger LOGGER = PdfCartonLogger.For(typeof(SinglePageValidationProcess));

    public override void Validate(PreflightContext context) {
        var vPath = context.ValidationPath;
        if (vPath.IsEmpty) {
            return;
        }
        if (!vPath.IsExpectedType(typeof(PDPage))) {
            AddValidationError(
                context,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorPdfProcessingMissing,
                    "Page validation required at least a PDPage"
                )
            );
        } else {
            var page = (PDPage)vPath.Peek();
            ValidateActions(context, page);
            ValidateAnnotation(context, page);
            ValidateColorSpaces(context, page);
            ValidateResources(context, page);
            ValidateGraphicObjects(context, page);
            ValidateGroupTransparency(context, page);
            ValidateContent(context, page);
        }
    }

    protected internal virtual void ValidateActions(PreflightContext context, PDPage page) {
        ContextHelper.ValidateElement(
            context,
            page.COSObject,
            PreflightConfiguration.ActionsProcess
        );
    }

    protected internal virtual void ValidateColorSpaces(PreflightContext context, PDPage page) {
        var resources = page.Resources;
        if (resources != null) {
            var config = context.Config;
            var colorSpaceFactory = config.ColorSpaceHelperFact;
            foreach (var name in resources.ColorSpaceNames) {
                try {
                    var pdCS = context.Memory.GetColorSpace(resources, name);
                    var csHelper = colorSpaceFactory.GetColorSpaceHelper(
                        context,
                        pdCS,
                        ColorSpaceHelperFactory.ColorSpaceRestriction.NoRestriction
                    );
                    csHelper.Validate();
                } catch (ColorSpaceNestingException e) {
                    context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicInvalidColorSpace,
                            e.Message,
                            e
                        )
                    );
                } catch (IOException e) {
                    LOGGER.LogDebug(e, "Unable to create colorspace");
                }
            }
        }
    }

    protected internal virtual void ValidateGraphicObjects(PreflightContext context, PDPage page) {
        var thumbBase = page.COSObject.GetItem(COSName.Thumb);
        if (thumbBase != null) {
            try {
                if (thumbBase is COSObject) {
                    thumbBase = ((COSObject)thumbBase).GetObject();
                }
                if (thumbBase is not COSStream) {
                    context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicInvalid,
                            "Thumb image must be a stream"
                        )
                    );
                    return;
                }
                PDXObject thumbImg = PDImageXObject.CreateThumbnail((COSStream)thumbBase);
                ContextHelper.ValidateElement(
                    context,
                    thumbImg,
                    PreflightConfiguration.GraphicProcess
                );
            } catch (IOException e) {
                LOGGER.LogDebug(e, "Unable to read Thumb image");
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicInvalid,
                        $"Unable to read Thumb image : {e.Message}"
                    )
                );
            }
        }
    }

    protected internal virtual void ValidateResources(PreflightContext context, PDPage page) {
        ContextHelper.ValidateElement(
            context,
            page.Resources,
            PreflightConfiguration.ResourcesProcess
        );
    }

    protected internal virtual void ValidateContent(PreflightContext context, PDPage page) {
        try {
            var csWrapper = new PreflightContentStream(context, page);
            csWrapper.ValidatePageContentStream();
        } catch (IOException e) {
            LOGGER.LogDebug(e, "Unable to read page content stream");
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorUnknownError,
                    e.Message,
                    e
                )
            );
        }
    }

    protected internal virtual void ValidateAnnotation(PreflightContext context, PDPage page) {
        try {
            IEnumerable<object> lAnnots = page.Annotations;
            foreach (var @object in lAnnots) {
                if (@object is PDAnnotation) {
                    var cosAnnot = ((PDAnnotation)@object).COSObject;
                    ContextHelper.ValidateElement(
                        context,
                        cosAnnot,
                        PreflightConfiguration.AnnotationsProcess
                    );
                }
            }
        } catch (ValidationException) {
            throw;
        } catch (IOException e) {
            throw new ValidationException("Unable to access Annotation", e);
        }
    }

    protected internal virtual void ValidateGroupTransparency(
        PreflightContext context,
        PDPage page
    ) {
        var groupDictionary = page.COSObject.GetCOSDictionary(COSName.Group);
        if (groupDictionary != null) {
            var sVal = groupDictionary.GetCOSName(COSName.S);
            if (COSName.Transparency.Equals(sVal)) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicTransparencyGroup,
                        "Group has a transparency S entry or the S entry is null"
                    )
                );
            }
        }
    }
}
