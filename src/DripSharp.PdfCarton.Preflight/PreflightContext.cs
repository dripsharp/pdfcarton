// Mechanically translated from: org/apache/pdfbox/preflight/PreflightContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Xmp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public class PreflightContext : IDisposable {
    readonly IDictionary<COSBase, IFontContainer> fontContainers =
        JavaCompat.NewJavaDictionary<COSBase, IFontContainer>();

    PreflightDocument document = null;

    XrefTrailerResolver xrefTrailerResolver = null;

    ICCProfileWrapper iccProfileWrapper = null;

    bool iccProfileAlreadySearched = false;

    XMPMetadata metadata = null;

    PreflightConfiguration config = null;

    PreflightPath validationPath = new PreflightPath();

    readonly ISet<ICOSObjectable> processedSet = new HashSet<ICOSObjectable>();

    int? currentPageNumber = null;

    long fileLen = default;

    // How often the resources of Type 3 fonts name an invalid font. Each is an error of the font.
    internal long InvalidFontsInType3Fonts = 0;

    /// <summary>What was read and validated, and does not have to be again.</summary>
    internal ValidationMemory Memory { get; }

    public PreflightContext() : this(null) { }

    public PreflightContext(PreflightConfiguration configuration) {
        this.config = configuration;
        this.Memory = new ValidationMemory(this);
    }

    public virtual XMPMetadata Metadata {
        get => this.metadata;
        set => this.metadata = value;
    }

    public virtual PreflightDocument Document {
        get => this.document;
        set => this.document = value;
    }

    public virtual XrefTrailerResolver XrefTrailerResolver {
        get => this.xrefTrailerResolver;
        set => this.xrefTrailerResolver = value;
    }

    public virtual void AddFontContainer(COSBase cBase, IFontContainer fc) {
        this.fontContainers[cBase] = fc;
    }

    public virtual IFontContainer GetFontContainer(COSBase cBase) {
        return JavaCompat.MapGet(this.fontContainers, cBase);
    }

    public virtual ICCProfileWrapper IccProfileWrapper {
        get => this.iccProfileWrapper;
        set => this.iccProfileWrapper = value;
    }

    public virtual PreflightConfiguration Config {
        get => this.config;
        set => this.config = value;
    }

    public virtual void Dispose() {
        IOUtils.CloseQuietly(this.document);
    }

    /// <summary>
    /// The field type of each annotation and parent that was looked at, or whether its parents are
    /// a cycle. Annotations can share a long chain of parents, which is followed once.
    /// </summary>
    internal Dictionary<COSDictionary, (COSBase Type, bool IsCycle)> FieldTypes { get; } =
        new Dictionary<COSDictionary, (COSBase Type, bool IsCycle)>();

    /// <summary>The annotations whose popup is being validated now, each the popup of another.</summary>
    internal HashSet<COSDictionary> AnnotationsOfPopup { get; } = new HashSet<COSDictionary>();

    public virtual void AddValidationError(ValidationResult.ValidationError error) {
        var pfDoc = this.document;
        error.PageNumber = this.currentPageNumber;
        pfDoc.AddValidationError(error);
        Memory.Record(error);
    }

    public virtual void AddValidationErrors(IList<ValidationResult.ValidationError> errors) {
        JavaCompat.ForEach(errors, this.document.AddValidationError);
        JavaCompat.ForEach(errors, Memory.Record);
    }

    public virtual PreflightPath ValidationPath {
        get => this.validationPath;
        set => this.validationPath = value;
    }

    public virtual bool IsIccProfileAlreadySearched {
        get => this.iccProfileAlreadySearched;
        set => this.iccProfileAlreadySearched = value;
    }

    public virtual int? CurrentPageNumber {
        get => this.currentPageNumber;
        set => this.currentPageNumber = value;
    }

    public virtual long FileLen {
        get => this.fileLen;
        set => this.fileLen = value;
    }

    /// <summary>
    /// The resources, graphics states, shadings and tiling patterns validated on the current page,
    /// each with what it was validated for. Null outside a page. Every page starts again, as its
    /// own resources can matter, and its errors have its number.
    /// </summary>
    internal HashSet<(
        string Process,
        COSBase Element,
        COSDictionary ColorSpaces
    )> ValidatedOnPage { get; set; }

    public virtual void AddToProcessedSet(ICOSObjectable cos) {
        this.processedSet.Add(cos);
    }

    public virtual bool IsInProcessedSet(ICOSObjectable cos) {
        return this.processedSet.Contains(cos);
    }
}
