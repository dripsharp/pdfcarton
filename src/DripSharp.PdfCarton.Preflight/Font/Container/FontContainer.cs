// Mechanically translated from: org/apache/pdfbox/preflight/font/container/FontContainer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Font.Container;

public abstract class FontContainer<T> : IFontContainer
    where T : IPDFontLike {
    protected internal readonly IList<ValidationResult.ValidationError> ErrorBuffer =
        new List<ValidationResult.ValidationError>();

    protected internal bool EmbeddedFont = true;

    readonly IDictionary<int, GlyphDetail> codeToDetail = JavaCompat.NewJavaDictionary<int, GlyphDetail>();

    bool errorsAlreadyMerged = false;

    protected internal readonly T Font = default;

    public FontContainer(T font) {
        this.Font = font;
    }

    public virtual void Push(ValidationResult.ValidationError error) {
        this.ErrorBuffer.Add(error);
    }

    public virtual void Push(IList<ValidationResult.ValidationError> errors) {
        JavaCompat.AddAll(this.ErrorBuffer, errors);
    }

    public virtual IList<ValidationResult.ValidationError> AllErrors => this.ErrorBuffer;

    public virtual bool IsValid => this.ErrorBuffer.Count == 0 && IsEmbeddedFont;

    public virtual bool ErrorsAlreadyMerged => this.errorsAlreadyMerged;

    public virtual void SetErrorsAlreadyMerged(bool errorsAlreadyMerged) {
        this.errorsAlreadyMerged = errorsAlreadyMerged;
    }

    public virtual bool IsEmbeddedFont => this.EmbeddedFont;

    public virtual void NotEmbedded() {
        this.EmbeddedFont = false;
    }

    public virtual void CheckGlyphWidth(int code) {
        if (IsAlreadyProcessed(code)) {
            return;
        }
        try {
            if (!HasGlyph(code)) {
                var e = new GlyphException(
                    PreflightConstants.ErrorFontsGlyphMissing,
                    code,
                    $"The character code {code} in the font program \"{this.Font.Name}\" is missing from the Character Encoding"
                );
                MarkAsInvalid(code, e);
                throw e;
            }
            var expectedWidth = this.Font.GetWidth(code);
            var foundWidth = this.Font.GetWidthFromFont(code);
            CheckWidthsConsistency(code, expectedWidth, foundWidth);
        } catch (IOException e) {
            throw new GlyphException(
                PreflightConstants.ErrorFontsGlyph,
                code,
                $"Unexpected error during the width validation for the character code {code} : {e.Message}",
                e
            );
        }
    }

    public abstract bool HasGlyph(int code);

    bool IsAlreadyProcessed(int code) {
        bool already = false;
        var detail = JavaCompat.MapGet(this.codeToDetail, code);
        if (detail != null) {
            detail.ThrowExceptionIfNotValid();
            already = true;
        }
        return already;
    }

    void CheckWidthsConsistency(int code, float expectedWidth, float foundWidth) {
        if (Math.Abs(foundWidth - expectedWidth) > 1) {
            var e = new GlyphException(
                PreflightConstants.ErrorFontsMetrics,
                code,
                $"Width ({JavaCompat.StringValueOf(foundWidth)}) of the character \"{code}\" in the font program \"{this.Font.Name}\" is inconsistent with the width ({JavaCompat.StringValueOf(expectedWidth)}) in the PDF dictionary."
            );
            MarkAsInvalid(code, e);
            throw e;
        }
        MarkAsValid(code);
    }

    public void MarkAsValid(int code) {
        this.codeToDetail[code] = new GlyphDetail(code);
    }

    public void MarkAsInvalid(int code, GlyphException e) {
        this.codeToDetail[code] = new GlyphDetail(code, e);
    }

    bool IFontContainer.HasGlyph(int code) => HasGlyph(code);
}

public interface IFontContainer {
    void Push(ValidationResult.ValidationError error);
    void Push(IList<ValidationResult.ValidationError> errors);
    IList<ValidationResult.ValidationError> AllErrors { get; }
    bool IsValid { get; }
    bool ErrorsAlreadyMerged { get; }
    void SetErrorsAlreadyMerged(bool errorsAlreadyMerged);
    bool IsEmbeddedFont { get; }
    void NotEmbedded();
    void CheckGlyphWidth(int code);
    bool HasGlyph(int code);
    void MarkAsValid(int code);
    void MarkAsInvalid(int code, GlyphException e);
}
