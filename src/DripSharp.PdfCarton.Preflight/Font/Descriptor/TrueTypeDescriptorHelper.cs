// Mechanically translated from: org/apache/pdfbox/preflight/font/descriptor/TrueTypeDescriptorHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;

namespace DripSharp.PdfCarton.Preflight.Font.Descriptor;

public class TrueTypeDescriptorHelper : FontDescriptorHelper<TrueTypeContainer> {
    readonly PDTrueTypeFont pdTrueTypeFont = null;

    public TrueTypeDescriptorHelper(
        PreflightContext context,
        PDTrueTypeFont font,
        TrueTypeContainer fontContainer
    )
        : base(context, font, fontContainer) {
        this.pdTrueTypeFont = font;
    }

    public override PDStream ExtractFontFile(PDFontDescriptor fontDescriptor) {
        var fontFile = fontDescriptor.FontFile2;
        COSStream stream = fontFile == null ? (COSStream)null : fontFile.COSObject;
        if (stream == null) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsFontFilexInvalid,
                    $"{fontDescriptor.FontName}: The FontFile2 is missing"
                )
            );
            this.FContainer.NotEmbedded();
            return null;
        }
        if (stream.GetInt(COSName.Length1) <= 0) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsFontFilexInvalid,
                    $"{fontDescriptor.FontName}: The FontFile entry /Length1 is invalid"
                )
            );
            return null;
        }
        return fontFile;
    }

    protected internal override void ProcessFontFile(
        PDFontDescriptor fontDescriptor,
        PDStream fontFile
    ) {
        if (base.Font.IsDamaged) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsTruetypeDamaged,
                    $"{this.Font.Name}: The FontFile can't be read"
                )
            );
        } else {
            var ttf = this.pdTrueTypeFont.TrueTypeFont;
            try {
                if (this.pdTrueTypeFont.IsSymbolic && ttf.Cmap.Cmaps.Length != 1) {
                    this.FContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsEncoding,
                            $"{this.Font.Name}: Symbolic TrueType font has more than one 'cmap' entry"
                        )
                    );
                }
            } catch (IOException) {
                this.FContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsTruetypeDamaged,
                        $"{this.Font.Name}: The TTF 'cmap' could not be read"
                    )
                );
            }
        }
    }
}
