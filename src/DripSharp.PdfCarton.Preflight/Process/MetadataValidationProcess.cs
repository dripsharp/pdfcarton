// Mechanically translated from: org/apache/pdfbox/preflight/process/MetadataValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Metadata;
using DripSharp.PdfCarton.Util;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process;

public class MetadataValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        try {
            PDDocument document = ctx.Document;
            XMPMetadata metadata;
            var builder = new DomXmpParser();
            using (var @is = GetXpacket(document, ctx)) {
                metadata = builder.Parse(@is);
            }
            ctx.Metadata = metadata;
            if (metadata.XpacketBytes != null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataXpacketDeprecated,
                        "bytes attribute is forbidden"
                    )
                );
            }
            if (metadata.XpacketEncoding != null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataXpacketDeprecated,
                        "encoding attribute is forbidden"
                    )
                );
            }
            CheckThumbnails(ctx, metadata);
            AddValidationErrors(
                ctx,
                new SynchronizedMetaDataValidation().ValidateMetadataSynchronization(
                    document,
                    metadata
                )
            );
            AddValidationErrors(
                ctx,
                new UniquePropertiesValidation().ValidatePropertiesUniqueness(document, metadata)
            );
            AddValidationErrors(
                ctx,
                new PDFAIdentificationValidation().ValidatePDFAIdentifer(metadata)
            );
            try {
                new RDFAboutAttributeConcordanceValidation().ValidateRDFAboutAttributes(metadata);
            } catch (RDFAboutAttributeConcordanceValidation.DifferentRDFAboutException e) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataRdfAboutAttributeInequalValue,
                        e.Message,
                        e
                    )
                );
            }
        } catch (XpacketParsingException e) {
            if (e.Error != null) {
                AddValidationError(ctx, e.Error);
            } else {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataMain,
                        "Unexpected error",
                        e
                    )
                );
            }
        } catch (XmpParsingException e) {
            if (e.ErrorType == XmpErrorType.NoValueType) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorMetadataUnknownValuetype,
                        e.Message,
                        e
                    )
                );
            } else {
                if (e.ErrorType == XmpErrorType.RequiredProperty) {
                    AddValidationError(
                        ctx,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorMetadataPropertyMissing,
                            e.Message,
                            e
                        )
                    );
                } else {
                    if (e.ErrorType == XmpErrorType.InvalidPrefix) {
                        AddValidationError(
                            ctx,
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorMetadataAbsentDescriptionSchema,
                                e.Message,
                                e
                            )
                        );
                    } else {
                        if (e.ErrorType == XmpErrorType.InvalidType) {
                            AddValidationError(
                                ctx,
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorMetadataPropertyUnknown,
                                    e.Message,
                                    e
                                )
                            );
                        } else {
                            if (e.ErrorType == XmpErrorType.XpacketBadEnd) {
                                throw new ValidationException(
                                    $"Unable to parse font metadata due to : {e.Message}",
                                    e
                                );
                            } else {
                                if (e.ErrorType == XmpErrorType.NoSchema) {
                                    AddValidationError(
                                        ctx,
                                        new ValidationResult.ValidationError(
                                            PreflightConstants.ErrorMetadataAbsentDescriptionSchema,
                                            e.Message,
                                            e
                                        )
                                    );
                                } else {
                                    if (e.ErrorType == XmpErrorType.InvalidPdfaSchema) {
                                        AddValidationError(
                                            ctx,
                                            new ValidationResult.ValidationError(
                                                PreflightConstants.ErrorMetadataWrongNsUri,
                                                e.Message,
                                                e
                                            )
                                        );
                                    } else {
                                        AddValidationError(
                                            ctx,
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
                    }
                }
            }
        } catch (IOException e) {
            throw new ValidationException("Failed while validating", e);
        }
    }

    void CheckThumbnails(PreflightContext ctx, XMPMetadata metadata) {
        var xmp = metadata.XMPBasicSchema;
        if (xmp == null) {
            return;
        }
        IList<ThumbnailType> tbProp;
        try {
            tbProp = xmp.GetThumbnailsProperty();
        } catch (BadFieldValueException e) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    e.Message,
                    e
                )
            );
            return;
        }
        if (tbProp == null) {
            return;
        }
        JavaCompat.ForEach(tbProp, (tb) => CheckThumbnail(tb, ctx));
    }

    void CheckThumbnail(ThumbnailType tb, PreflightContext ctx) {
        byte[] binImage;
        try {
            binImage = Hex.DecodeBase64(tb.Image);
        } catch (ArgumentException) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "xapGImg:image is not correct base64 encoding"
                )
            );
            return;
        }
        if (!HasJpegMagicNumber(binImage)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "xapGImg:image decoded base64 content is not in JPEG format"
                )
            );
            return;
        }
        Bitmap bim;
        try {
            bim = DrawingHelpers.ReadImage(JavaCompat.NewMemoryStream(binImage));
        } catch (Exception e) when (e is IOException or ArgumentException or OutOfMemoryException) {
            // Without a limit on its pixels, an image can be too large for a bitmap.
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    e.Message,
                    e
                )
            );
            return;
        }
        if ("JPEG" != tb.Format) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "xapGImg:format must be 'JPEG'"
                )
            );
        }
        if (DrawingHelpers.GetImageHeight(bim) != tb.Height.Value) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "xapGImg:height does not match the actual base64-encoded thumbnail image data"
                )
            );
        }
        if (DrawingHelpers.GetImageWidth(bim) != tb.Width.Value) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "xapGImg:width does not match the actual base64-encoded thumbnail image data"
                )
            );
        }
    }

    internal static bool HasJpegMagicNumber(byte[] binImage) {
        if (binImage.Length < 4) {
            return false;
        }
        return binImage[0] == 0xFF
            && binImage[1] == 0xD8
            && binImage[binImage.Length - 2] == 0xFF
            && binImage[binImage.Length - 1] == 0xD9;
    }

    Stream GetXpacket(PDDocument document, PreflightContext ctx) {
        var catalog = document.DocumentCatalog;
        var metadata = catalog.Metadata;
        if (metadata == null) {
            var metaObject = catalog.COSObject.GetDictionaryObject(COSName.Metadata);
            if (metaObject is not COSStream) {
                var error = new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "Metadata is not a stream"
                );
                throw new XpacketParsingException("Failed while retrieving xpacket", error);
            }
            var error2 = new ValidationResult.ValidationError(
                PreflightConstants.ErrorMetadataFormat,
                "Missing Metadata Key in catalog"
            );
            throw new XpacketParsingException("Failed while retrieving xpacket", error2);
        }
        COSDictionary metadataDict = metadata.COSObject;
        if (metadataDict.ContainsKey(COSName.Filter)) {
            var error = new ValidationResult.ValidationError(
                PreflightConstants.ErrorSyntaxStreamInvalidFilter,
                "Filter specified in metadata dictionary"
            );
            throw new XpacketParsingException("Failed while retrieving xpacket", error);
        }
        var type = metadataDict.GetNameAsString(COSName.Type);
        if ("Metadata" != type) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "Missing or wrong /Type key in Metadata stream dictionary"
                )
            );
        }
        var subType = metadataDict.GetNameAsString(COSName.Subtype);
        if ("XML" != subType) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataFormat,
                    "Missing or wrong /Subtype key in Metadata stream dictionary"
                )
            );
        }
        return metadata.ExportXMPMetadata();
    }

    protected internal virtual IList<ValidationResult.ValidationError> CheckStreamFilterUsage(
        PDDocument doc
    ) {
        IList<ValidationResult.ValidationError> ve = new List<ValidationResult.ValidationError>();
        IEnumerable<object> filters = doc.DocumentCatalog.Metadata.Filters;
        if (!JavaCompat.ListIsEmpty(filters)) {
            ve.Add(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataMain,
                    "Using stream filter on metadata dictionary is forbidden"
                )
            );
        }
        return ve;
    }
}
