// Mechanically translated from: org/apache/pdfbox/preflight/process/AbstractProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process;

public abstract class AbstractProcess : IValidationProcess {
    protected internal virtual void AddValidationError(
        PreflightContext ctx,
        ValidationResult.ValidationError error
    ) {
        ctx.AddValidationError(error);
    }

    protected internal virtual void AddValidationErrors(
        PreflightContext ctx,
        IList<ValidationResult.ValidationError> errors
    ) {
        JavaCompat.ForEach(errors, (error) => AddValidationError(ctx, error));
    }

    protected internal virtual void AddFontError(
        COSDictionary dictionary,
        PreflightContext context,
        IOException e
    ) {
        var type = dictionary.GetCOSName(COSName.Type, COSName.Font);
        if (!COSName.Font.Equals(type)) {
            AddValidationError(
                context,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsUnknownFontType,
                    $"Expected 'Font' dictionary but found '{type.Value}'"
                )
            );
        }
        string fontName = "Unknown";
        if (dictionary.ContainsKey(COSName.BaseFont)) {
            fontName = dictionary.GetNameAsString(COSName.BaseFont);
        }
        var subType = dictionary.GetCOSName(COSName.Subtype);
        if (COSName.Type1.Equals(subType)) {
            AddValidationError(
                context,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsType1Damaged,
                    $"The FontFile can't be read for {fontName}: {e.Message}"
                )
            );
        } else {
            if (COSName.MmType1.Equals(subType)) {
                AddValidationError(
                    context,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsType1Damaged,
                        $"The FontFile can't be read for {fontName}: {e.Message}"
                    )
                );
            } else {
                if (COSName.TrueType.Equals(subType)) {
                    AddValidationError(
                        context,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsTruetypeDamaged,
                            $"The FontFile can't be read for {fontName}: {e.Message}"
                        )
                    );
                } else {
                    if (COSName.Type3.Equals(subType)) {
                        AddValidationError(
                            context,
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorFontsType3Damaged,
                                $"The FontFile can't be read for {fontName}: {e.Message}"
                            )
                        );
                    } else {
                        if (COSName.Type0.Equals(subType)) {
                            AddValidationError(
                                context,
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorFontsCidDamaged,
                                    $"The FontFile can't be read for {fontName}: {e.Message}"
                                )
                            );
                        } else {
                            if (COSName.CidFontType0.Equals(subType)) {
                                AddValidationError(
                                    context,
                                    new ValidationResult.ValidationError(
                                        PreflightConstants.ErrorFontsUnknownFontType,
                                        $"Unexpected CIDFontType0 descendant font for {fontName}: {e.Message}"
                                    )
                                );
                            } else {
                                if (COSName.CidFontType2.Equals(subType)) {
                                    AddValidationError(
                                        context,
                                        new ValidationResult.ValidationError(
                                            PreflightConstants.ErrorFontsUnknownFontType,
                                            $"Unexpected CIDFontType2 descendant font for {fontName}: {e.Message}"
                                        )
                                    );
                                } else {
                                    AddValidationError(
                                        context,
                                        new ValidationResult.ValidationError(
                                            PreflightConstants.ErrorFontsUnknownFontType,
                                            $"Unknown font type for {fontName}"
                                        )
                                    );
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    public abstract void Validate(PreflightContext ctx);

    public AbstractProcess() { }
}
