// Mechanically translated from: org/apache/pdfbox/preflight/font/descriptor/FontDescriptorHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Font.Util;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Font.Descriptor;

public abstract class FontDescriptorHelper<T>
    where T : IFontContainer {
    protected internal T FContainer = default;

    protected internal PreflightContext Context = null;

    protected internal IPDFontLike Font = null;

    protected internal PDFontDescriptor FontDescriptor = null;

    static readonly ISet<string> MANDATORYFIELDS = null;

    static FontDescriptorHelper() {
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS = new HashSet<string>();
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.Flags.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.ItalicAngle.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.CapHeight.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.FontBbox.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.Ascent.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.Descent.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.StemV.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.FontName.Value);
        FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS.Add(COSName.Type.Value);
    }

    public FontDescriptorHelper(PreflightContext context, IPDFontLike font, T fontContainer)
        : base() {
        this.FContainer = fontContainer;
        this.Context = context;
        this.Font = font;
    }

    public virtual void Validate() {
        var fd = this.Font.FontDescriptor;
        bool isStandard14 = false;
        if (this.Font is PDFont) {
            isStandard14 = ((PDFont)this.Font).IsStandard14;
        }
        if (fd != null) {
            this.FontDescriptor = fd;
            if (!isStandard14) {
                CheckMandatoryFields(this.FontDescriptor.COSObject);
            }
            if (HasOnlyOneFontFile(this.FontDescriptor)) {
                var fontFile = ExtractFontFile(this.FontDescriptor);
                if (fontFile != null) {
                    ProcessFontFile(this.FontDescriptor, fontFile);
                    CheckFontFileMetaData(this.FontDescriptor, fontFile);
                }
            } else {
                if (FontFileNotEmbedded(this.FontDescriptor)) {
                    this.FContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsFontFilexInvalid,
                            $"{this.FontDescriptor.FontName}: FontFile entry is missing from FontDescriptor"
                        )
                    );
                    this.FContainer.NotEmbedded();
                } else {
                    this.FContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsFontFilexInvalid,
                            $"{this.FontDescriptor.FontName}: They is more than one FontFile"
                        )
                    );
                }
            }
        } else {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDescriptorInvalid,
                    $"{this.Font.Name}: FontDescriptor is null or is an AFM Descriptor"
                )
            );
            this.FContainer.NotEmbedded();
        }
    }

    protected internal virtual bool CheckMandatoryFields(COSDictionary fDescriptor) {
        bool result = true;
        var missingFields = new StringBuilder();
        foreach (var field in FontDescriptorHelper<IFontContainer>.MANDATORYFIELDS) {
            if (!fDescriptor.ContainsKey(field)) {
                if (missingFields.Length > 1) {
                    missingFields.Append(", ");
                }
                missingFields.Append(field);
            }
        }
        if (fDescriptor.ContainsKey(COSName.Type)) {
            var type = fDescriptor.GetItem(COSName.Type);
            if (!COSName.FontDesc.Equals(type)) {
                this.FContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsDescriptorInvalid,
                        $"{this.Font.Name}: /Type in FontDescriptor must be /FontDescriptor, but is {type?.ShortText}"
                    )
                );
                result = false;
            }
        }
        if (missingFields.Length > 0) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDescriptorInvalid,
                    $"{this.Font.Name}: some mandatory fields are missing from the FontDescriptor: {JavaCompat.StringValueOf(missingFields)}."
                )
            );
            result = false;
        }
        return result;
    }

    public abstract PDStream ExtractFontFile(PDFontDescriptor fontDescriptor);

    protected internal virtual bool HasOnlyOneFontFile(PDFontDescriptor fontDescriptor) {
        var ff1 = fontDescriptor.FontFile;
        var ff2 = fontDescriptor.FontFile2;
        var ff3 = fontDescriptor.FontFile3;
        return ((ff1 != null) ^ (ff2 != null)) ^ (ff3 != null);
    }

    protected internal virtual bool FontFileNotEmbedded(PDFontDescriptor fontDescriptor) {
        var ff1 = fontDescriptor.FontFile;
        var ff2 = fontDescriptor.FontFile2;
        var ff3 = fontDescriptor.FontFile3;
        return ff1 == null && ff2 == null && ff3 == null;
    }

    protected internal abstract void ProcessFontFile(
        PDFontDescriptor fontDescriptor,
        PDStream fontFile
    );

    protected internal virtual void CheckFontFileMetaData(
        PDFontDescriptor fontDescriptor,
        PDStream fontFile
    ) {
        try {
            var metadata = fontFile.Metadata;
            if (metadata != null) {
                var mdAsBytes = GetMetaDataStreamAsBytes(metadata);
                try {
                    var xmpBuilder = new DomXmpParser();
                    var xmpMeta = xmpBuilder.Parse(mdAsBytes);
                    var fontMDval = new FontMetaDataValidation();
                    IList<ValidationResult.ValidationError> ve =
                        new List<ValidationResult.ValidationError>();
                    fontMDval.AnalyseFontName(xmpMeta, fontDescriptor, ve);
                    fontMDval.AnalyseRights(xmpMeta, fontDescriptor, ve);
                    this.FContainer.Push(ve);
                } catch (XmpParsingException e) {
                    if (e.ErrorType == XmpErrorType.NoValueType) {
                        this.FContainer.Push(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorMetadataUnknownValuetype,
                                e.Message,
                                e
                            )
                        );
                    } else {
                        if (e.ErrorType == XmpErrorType.XpacketBadEnd) {
                            this.FContainer.Push(
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorMetadataFormatXpacket,
                                    $"{this.Font.Name}: Unable to parse font metadata due to : {e.Message}",
                                    e
                                )
                            );
                        } else {
                            this.FContainer.Push(
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorMetadataFormat,
                                    e.Message,
                                    e
                                )
                            );
                        }
                    }
                }
            }
        } catch (InvalidOperationException e) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormatUnknown,
                    $"{this.Font.Name}: The Metadata entry doesn't reference a stream object",
                    e
                )
            );
        }
    }

    protected internal byte[] GetMetaDataStreamAsBytes(PDMetadata metadata) {
        try {
            using (Stream metaDataContent = metadata.CreateInputStream()) {
                return IOUtils.ToByteArray(metaDataContent);
            }
        } catch (IOException e) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormatStream,
                    $"{this.Font.Name}: Unable to read font metadata due to : {e.Message}",
                    e
                )
            );
            return null;
        }
    }

    public static bool IsSubSet(string fontName) {
        return fontName != null && JavaCompat.StringMatches(fontName, "^[A-Z]{6}\\+.*");
    }
}
