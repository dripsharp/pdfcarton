// Mechanically translated from: org/apache/pdfbox/preflight/PreflightDocument.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public class PreflightDocument : PDDocument {
    readonly ValidationResult result;

    readonly PreflightConfiguration config = null;

    PreflightContext context = null;

    readonly Format specification;

    public PreflightDocument(COSDocument doc, Format format)
        : this(doc, format, (PreflightConfiguration)null, (IRandomAccessRead)null) { }

    public PreflightDocument(COSDocument doc, Format format, PreflightConfiguration config)
        : this(doc, format, config, (IRandomAccessRead)null) { }

    public PreflightDocument(
        COSDocument doc,
        Format format,
        PreflightConfiguration config,
        IRandomAccessRead source
    )
        : base(doc, source) {
        this.specification = format;
        this.config = config == null ? PreflightConfiguration.CreatePdfA1BConfiguration() : config;
        this.result = new ValidationResult(true, this.config);
    }

    public virtual IList<ValidationResult.ValidationError> ValidationErrors =>
        JavaCompat.UnmodifiableList(this.result.ErrorsList);

    internal ValidationResult Result => this.result;

    public virtual void AddValidationError(ValidationResult.ValidationError error) {
        if (error != null) {
            this.result.AddError(error);
        }
    }

    public virtual void AddValidationErrors(IList<ValidationResult.ValidationError> errorList) {
        if (errorList != null) {
            this.result.AddErrors(errorList);
        }
    }

    public virtual PreflightContext Context {
        get => this.context;
        set => this.context = value;
    }

    public virtual ValidationResult Validate() {
        this.context.Config = this.config;
        var processes = this.config.ProcessNames;
        foreach (var name in processes) {
            ContextHelper.ValidateElement(this.context, name);
        }
        return this.result;
    }

    public virtual Format Specification => this.specification;
}
