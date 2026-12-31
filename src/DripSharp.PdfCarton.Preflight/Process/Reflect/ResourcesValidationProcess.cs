// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/ResourcesValidationProcess.java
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
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class ResourcesValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        var vPath = ctx.ValidationPath;
        if (vPath.IsEmpty) { } else {
            if (!vPath.IsExpectedType(typeof(PDResources))) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorPdfProcessingMissing,
                        "Resources validation process needs at least one PDResources object"
                    )
                );
            } else {
                var resources = (PDResources)vPath.Peek();
                ValidateFonts(ctx, resources);
                ValidateExtGStates(ctx, resources);
                ValidateShadingPattern(ctx, resources);
                ValidateTilingPattern(ctx, resources);
                ValidateXObjects(ctx, resources);
            }
        }
    }

    protected internal virtual void ValidateFonts(PreflightContext context, PDResources resources) {
        var mapOfFonts = GetFonts(resources.COSObject, context);
        foreach (var entry in JavaCompat.MapEntrySet(mapOfFonts)) {
            ContextHelper.ValidateElement(context, entry.Value, PreflightConfiguration.FontProcess);
        }
    }

    IDictionary<string, PDFont> GetFonts(COSDictionary resources, PreflightContext context) {
        IDictionary<string, PDFont> fonts = JavaCompat.NewJavaDictionary<string, PDFont>();
        var fontsObject = resources.GetDictionaryObject(COSName.Font);
        var fontsDictionary = fontsObject as COSDictionary;
        if (fontsObject != null && fontsDictionary == null) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsInvalidData,
                    $"The Font entry of the resources must be a dictionary, but is {fontsObject.ShortText}"
                )
            );
            return fonts;
        }
        if (fontsDictionary == null) {
            fontsDictionary = new COSDictionary();
            resources.SetItem(COSName.Font, fontsDictionary);
        }
        foreach (var fontName in fontsDictionary.KeySet()) {
            var font = fontsDictionary.GetDictionaryObject(fontName);
            if (font is COSDictionary) {
                PDFont newFont = null;
                try {
                    newFont = PDFontFactory.CreateFont((COSDictionary)font);
                } catch (IOException e) {
                    AddFontError((COSDictionary)font, context, e);
                }
                if (newFont != null) {
                    fonts[fontName.Value] = newFont;
                }
            }
        }
        return fonts;
    }

    protected internal virtual void ValidateExtGStates(
        PreflightContext context,
        PDResources resources
    ) {
        var extGState = resources.COSObject.GetCOSDictionary(COSName.ExtGState);
        if (extGState != null) {
            ContextHelper.ValidateElement(
                context,
                extGState,
                PreflightConfiguration.ExtgstateProcess
            );
        }
    }

    protected internal virtual void ValidateShadingPattern(
        PreflightContext context,
        PDResources resources
    ) {
        try {
            foreach (var name in resources.ShadingNames) {
                var shading = resources.GetShading(name);
                ContextHelper.ValidateElement(
                    context,
                    shading,
                    PreflightConfiguration.ShadingPatternProcess
                );
            }
        } catch (IOException e) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidPatternDefinition,
                    e.Message,
                    e
                )
            );
        }
    }

    protected internal virtual void ValidateTilingPattern(
        PreflightContext context,
        PDResources resources
    ) {
        try {
            foreach (var name in resources.PatternNames) {
                var pattern = resources.GetPattern(name);
                if (pattern is PDTilingPattern) {
                    ContextHelper.ValidateElement(
                        context,
                        pattern,
                        PreflightConfiguration.TilingPatternProcess
                    );
                }
            }
        } catch (IOException e) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidPatternDefinition,
                    e.Message,
                    e
                )
            );
        }
    }

    protected internal virtual void ValidateXObjects(
        PreflightContext context,
        PDResources resources
    ) {
        var mapOfXObj = resources.COSObject.GetCOSDictionary(COSName.Xobject);
        if (mapOfXObj == null) {
            return;
        }
        foreach (var entry in mapOfXObj.Items) {
            var xobj = entry.Value;
            if (xobj is COSObject) {
                xobj = ((COSObject)xobj).GetObject();
            }
            if (xobj is COSStream) {
                try {
                    var pdXObject = PDXObject.CreateXObject(xobj, resources);
                    ContextHelper.ValidateElement(
                        context,
                        pdXObject,
                        PreflightConfiguration.GraphicProcess
                    );
                } catch (IOException e) {
                    context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicMain,
                            $"{e.Message} for entry '{entry.Key.Value}'",
                            e
                        )
                    );
                }
            }
        }
    }
}
