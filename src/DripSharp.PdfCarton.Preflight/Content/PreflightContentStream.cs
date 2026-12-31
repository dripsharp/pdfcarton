// Mechanically translated from: org/apache/pdfbox/preflight/content/PreflightContentStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Font.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Content;

public class PreflightContentStream : PreflightStreamEngine {
    public PreflightContentStream(PreflightContext _context, PDPage _page)
        : base(_context, _page) { }

    public virtual void ValidatePageContentStream() {
        try {
            if (base.ProcessedPage.HasContents) {
                ProcessPage(base.ProcessedPage);
            }
        } catch (ContentStreamException e) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(e.ErrorCode, e.Message)
            );
        } catch (IOException e) {
            throw new ValidationException(
                $"Unable to check the Page ContentStream : {e.Message}",
                e
            );
        }
    }

    public virtual void ValidateXObjContentStream(PDFormXObject form) {
        try {
            if (base.ProcessedPage == null) {
                ProcessChildStream(form, new PDPage());
            } else {
                ProcessChildStream(form, base.ProcessedPage);
            }
        } catch (ContentStreamException e) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(e.ErrorCode, e.Message)
            );
        } catch (IOException e) {
            throw new ValidationException(
                $"Unable to check the XObject ContentStream : {e.Message}",
                e
            );
        }
    }

    public virtual void ValidatePatternContentStream(PDTilingPattern pattern) {
        try {
            // The appearance of a form field is validated without a page.
            ProcessChildStream(pattern, base.ProcessedPage ?? new PDPage());
        } catch (ContentStreamException e) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(e.ErrorCode, e.Message)
            );
        } catch (IOException e) {
            throw new ValidationException(
                $"Unable to check the Pattern ContentStream : {e.Message}",
                e
            );
        }
    }

    protected internal override void ProcessOperator(Operator @operator, IList<COSBase> operands) {
        base.ProcessOperator(@operator, operands);
        if (OperatorName.BeginInlineImage == @operator.Name) {
            ValidateInlineImageFilter(@operator);
            ValidateInlineImageColorSpace(@operator);
        }
        CheckShowTextOperators(@operator, JavaCompat.CastObjects(operands));
        CheckColorOperators(@operator.Name);
        ValidateRenderingIntent(@operator, operands);
        CheckSetColorSpaceOperators(@operator, operands);
        ValidateNumberOfGraphicStates(@operator);
        ValidateDefaultColorSpace(@operator);
    }

    protected internal override void UnsupportedOperator(
        Operator @operator,
        IList<COSBase> arguments
    ) {
        RegisterError(
            $"The operator \"{@operator.Name}\" isn't supported.",
            PreflightConstants.ErrorSyntaxContentStreamUnsupportedOp
        );
    }

    protected internal virtual void CheckShowTextOperators(
        Operator @operator,
        IEnumerable<object> arguments
    ) {
        var op = @operator.Name;
        if (OperatorName.ShowText == op
            || OperatorName.ShowTextLine == op
            || OperatorName.ShowTextLineAndSpace == op
        ) {
            ValidateStringDefinition(@operator, JavaCompat.CastObjects(arguments));
        }
        if (OperatorName.ShowTextAdjusted == op) {
            ValidateStringArray(@operator, JavaCompat.CastObjects(arguments));
        }
    }

    void ValidateStringDefinition(Operator @operator, IEnumerable<object> arguments) {
        if (OperatorName.ShowTextLineAndSpace == @operator.Name) {
            if (JavaCompat.CollectionCount(arguments) != 3) {
                RegisterError(
                    $"Invalid argument for the operator : {@operator.Name}",
                    PreflightConstants.ErrorSyntaxContentStreamInvalidArgument
                );
                return;
            }
            var arg0 = JavaCompat.ListGet(arguments, 0);
            var arg1 = JavaCompat.ListGet(arguments, 1);
            var arg2 = JavaCompat.ListGet(arguments, 2);
            if (!(arg0 is COSInteger || arg0 is COSFloat) || !(arg1 is COSInteger || arg1 is COSFloat)) {
                RegisterError(
                    $"Invalid argument for the operator : {@operator.Name}",
                    PreflightConstants.ErrorSyntaxContentStreamInvalidArgument
                );
                return;
            }
            if (arg2 is COSString) {
                ValidateText(((COSString)arg2).GetBytes());
            } else {
                RegisterError(
                    $"Invalid argument for the operator : {@operator.Name}",
                    PreflightConstants.ErrorSyntaxContentStreamInvalidArgument
                );
            }
        } else {
            var objStr = JavaCompat.ListGet(arguments, 0);
            if (objStr is COSString) {
                ValidateText(((COSString)objStr).GetBytes());
            } else {
                if (objStr is not COSInteger) {
                    RegisterError(
                        $"Invalid argument for the operator : {@operator.Name}",
                        PreflightConstants.ErrorSyntaxContentStreamInvalidArgument
                    );
                }
            }
        }
    }

    void ValidateStringArray(Operator @operator, IEnumerable<object> arguments) {
        foreach (var @object in arguments) {
            if (@object is COSArray) {
                ValidateStringArray(
                    @operator,
                    JavaCompat.CastObjects(((COSArray)@object).ToList())
                );
            } else {
                if (@object is COSString) {
                    ValidateText(((COSString)@object).GetBytes());
                } else {
                    if (!(@object is COSInteger || @object is COSFloat)) {
                        RegisterError(
                            $"Invalid argument for the operator : {@operator.Name}",
                            PreflightConstants.ErrorSyntaxContentStreamInvalidArgument
                        );
                        return;
                    }
                }
            }
        }
    }

    public virtual void ValidateText(byte[] @string) {
        var textState = GraphicsState.TextState;
        var renderingMode = textState.RenderingMode;
        var font = textState.Font;
        if (font == null) {
            RegisterError(
                "Text operator can't be processed without a Font",
                PreflightConstants.ErrorFontsUnknownFontRef
            );
            return;
        }
        var fontContainer = base.Context.GetFontContainer(font.COSObject);
        if (renderingMode == RenderingMode.Neither
            && (fontContainer == null || !fontContainer.IsEmbeddedFont)
        ) {
            return;
        } else {
            if (fontContainer == null) {
                if (font.Name == null) {
                    RegisterError(
                        "invalid font dictionary",
                        PreflightConstants.ErrorFontsUnknownFontRef
                    );
                } else {
                    RegisterError(
                        $"font '{font.Name}' is missing",
                        PreflightConstants.ErrorFontsUnknownFontRef
                    );
                }
                return;
            } else {
                if (!fontContainer.IsValid && !fontContainer.ErrorsAlreadyMerged) {
                    base.Context.AddValidationErrors(fontContainer.AllErrors);
                    fontContainer.SetErrorsAlreadyMerged(true);
                    return;
                }
            }
        }
        if (!fontContainer.IsValid && fontContainer.ErrorsAlreadyMerged) {
            return;
        }
        Stream @in = JavaCompat.NewMemoryStream(@string);
        while (JavaCompat.InputStreamAvailable(@in) > 0) {
            try {
                var code = font.ReadCode(@in);
                fontContainer.CheckGlyphWidth(code);
            } catch (IOException e) {
                RegisterError(
                    "Encoding can't interpret the character code",
                    PreflightConstants.ErrorFontsEncodingError,
                    e
                );
                return;
            } catch (GlyphException e) {
                if (renderingMode != RenderingMode.Neither) {
                    RegisterError(e.Message, e.ErrorCode, e);
                    return;
                }
            }
        }
    }
}
