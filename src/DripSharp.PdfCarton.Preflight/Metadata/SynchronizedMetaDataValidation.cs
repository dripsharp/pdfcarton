// Mechanically translated from: org/apache/pdfbox/preflight/metadata/SynchronizedMetaDataValidation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Metadata;

public class SynchronizedMetaDataValidation {
    protected internal virtual void AnalyzeTitleProperty(
        PDDocumentInformation dico,
        DublinCoreSchema dc,
        IList<ValidationResult.ValidationError> ve
    ) {
        var title = dico.Title;
        if (title != null) {
            title = RemoveTrailingNul(title);
            if (dc != null) {
                try {
                    if (dc.Title != null) {
                        if (dc.GetTitle("x-default") != null) {
                            if (dc.GetTitle("x-default") != title) {
                                ve.Add(UnsynchronizedMetaDataError("Title"));
                            }
                        } else {
                            var it = JavaCompat.Iterator(dc.TitleProperty.Container.AllProperties);
                            if (it.HasNext) {
                                var tmp = it.Next();
                                if (tmp is TextType) {
                                    if (((TextType)tmp).StringValue != title) {
                                        ve.Add(UnsynchronizedMetaDataError("Title"));
                                    }
                                } else {
                                    ve.Add(
                                        AbsentXMPPropertyError("Title", "Property is badly defined")
                                    );
                                }
                            } else {
                                ve.Add(AbsentXMPPropertyError("Title", "Property is not defined"));
                            }
                        }
                    } else {
                        ve.Add(AbsentXMPPropertyError("Title", "Property is not defined"));
                    }
                } catch (BadFieldValueException ex) {
                    ve.Add(BadFieldXMPPropertyError("Title", ex.Message));
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("Title", "Dublin Core"));
            }
        }
    }

    protected internal virtual void AnalyzeAuthorProperty(
        PDDocumentInformation dico,
        DublinCoreSchema dc,
        IList<ValidationResult.ValidationError> ve
    ) {
        var author = dico.Author;
        if (author != null) {
            author = RemoveTrailingNul(author);
            if (dc != null) {
                if (dc.CreatorsProperty != null) {
                    if (dc.Creators.Count != 1) {
                        ve.Add(
                            AbsentXMPPropertyError(
                                "Author",
                                "In XMP metadata, Author(s) must be represented by a single entry in a text array (dc:creator) "
                            )
                        );
                    } else {
                        if (dc.Creators[0] == null) {
                            ve.Add(AbsentXMPPropertyError("Author", "Property is defined as null"));
                        } else {
                            if (dc.Creators[0] != author) {
                                ve.Add(UnsynchronizedMetaDataError("Author"));
                            }
                        }
                    }
                } else {
                    ve.Add(
                        AbsentXMPPropertyError("Author", "Property is not defined in XMP Metadata")
                    );
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("Author", "Dublin Core"));
            }
        }
    }

    protected internal virtual void AnalyzeSubjectProperty(
        PDDocumentInformation dico,
        DublinCoreSchema dc,
        IList<ValidationResult.ValidationError> ve
    ) {
        var subject = dico.Subject;
        if (subject != null) {
            subject = RemoveTrailingNul(subject);
            if (dc != null) {
                if (dc.DescriptionProperty != null) {
                    try {
                        if (dc.GetDescription("x-default") == null) {
                            ve.Add(
                                AbsentXMPPropertyError(
                                    "Subject",
                                    "Subject not found in XMP (dc:description[\"x-default\"] not found)"
                                )
                            );
                        } else {
                            if (dc.GetDescription("x-default") != subject) {
                                ve.Add(UnsynchronizedMetaDataError("Subject"));
                            }
                        }
                    } catch (BadFieldValueException ex) {
                        ve.Add(BadFieldXMPPropertyError("Subject", ex.Message));
                    }
                } else {
                    ve.Add(AbsentXMPPropertyError("Subject", "Property is defined as null"));
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("Subject", "Dublin Core"));
            }
        }
    }

    protected internal virtual void AnalyzeKeywordsProperty(
        PDDocumentInformation dico,
        AdobePDFSchema pdf,
        IList<ValidationResult.ValidationError> ve
    ) {
        var keyword = dico.Keywords;
        if (keyword != null) {
            keyword = RemoveTrailingNul(keyword);
            if (pdf != null) {
                if (pdf.KeywordsProperty == null) {
                    ve.Add(AbsentXMPPropertyError("Keywords", "Property is not defined"));
                } else {
                    if (pdf.Keywords != keyword) {
                        ve.Add(UnsynchronizedMetaDataError("Keywords"));
                    }
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("Keywords", "PDF"));
            }
        }
    }

    protected internal virtual void AnalyzeProducerProperty(
        PDDocumentInformation dico,
        AdobePDFSchema pdf,
        IList<ValidationResult.ValidationError> ve
    ) {
        var producer = dico.Producer;
        if (producer != null) {
            producer = RemoveTrailingNul(producer);
            if (pdf != null) {
                if (pdf.ProducerProperty == null) {
                    ve.Add(AbsentXMPPropertyError("Producer", "Property is not defined"));
                } else {
                    if (pdf.Producer != producer) {
                        ve.Add(UnsynchronizedMetaDataError("Producer"));
                    }
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("Producer", "PDF"));
            }
        }
    }

    protected internal virtual void AnalyzeCreatorToolProperty(
        PDDocumentInformation dico,
        XMPBasicSchema xmp,
        IList<ValidationResult.ValidationError> ve
    ) {
        var creatorTool = dico.Creator;
        if (creatorTool != null) {
            creatorTool = RemoveTrailingNul(creatorTool);
            if (xmp != null) {
                if (xmp.CreatorToolProperty == null) {
                    ve.Add(AbsentXMPPropertyError("CreatorTool", "Property is not defined"));
                } else {
                    if (xmp.CreatorTool != creatorTool) {
                        ve.Add(UnsynchronizedMetaDataError("CreatorTool"));
                    }
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("CreatorTool", "PDF"));
            }
        }
    }

    protected internal virtual void AnalyzeCreationDateProperty(
        PDDocumentInformation dico,
        XMPBasicSchema xmp,
        IList<ValidationResult.ValidationError> ve
    ) {
        var creationDate = dico.CreationDate;
        var item = dico.COSObject.GetItem(COSName.CreationDate);
        if (creationDate != null && IsValidPDFDateFormat(item)) {
            if (xmp != null) {
                var xmpCreationDate = xmp.CreateDate;
                if (xmpCreationDate == null) {
                    ve.Add(AbsentXMPPropertyError("CreationDate", "Property is not defined"));
                } else {
                    if (JavaCompat.CalendarCompareTo(xmpCreationDate, creationDate) != 0) {
                        ve.Add(UnsynchronizedMetaDataError("CreationDate"));
                    } else {
                        if (HasTimeZone(xmp.CreateDateProperty.RawValue)
                            != HasTimeZone(dico.GetPropertyStringValue("CreationDate"))
                        ) {
                            ve.Add(UnsynchronizedMetaDataError("CreationDate"));
                        }
                    }
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("CreationDate", "Basic XMP"));
            }
        }
    }

    protected internal virtual void AnalyzeModifyDateProperty(
        PDDocumentInformation dico,
        XMPBasicSchema xmp,
        IList<ValidationResult.ValidationError> ve
    ) {
        var modifyDate = dico.ModificationDate;
        var item = dico.COSObject.GetItem(COSName.ModDate);
        if (modifyDate != null && IsValidPDFDateFormat(item)) {
            if (xmp != null) {
                var xmpModifyDate = xmp.ModifyDate;
                if (xmpModifyDate == null) {
                    ve.Add(AbsentXMPPropertyError("ModifyDate", "Property is not defined"));
                } else {
                    if (JavaCompat.CalendarCompareTo(xmpModifyDate, modifyDate) != 0) {
                        ve.Add(UnsynchronizedMetaDataError("ModificationDate"));
                    } else {
                        if (HasTimeZone(xmp.ModifyDateProperty.RawValue)
                            != HasTimeZone(dico.GetPropertyStringValue("ModDate"))
                        ) {
                            ve.Add(UnsynchronizedMetaDataError("ModificationDate"));
                        }
                    }
                }
            } else {
                ve.Add(AbsentSchemaMetaDataError("ModifyDate", "Basic XMP"));
            }
        }
    }

    public virtual IList<ValidationResult.ValidationError> ValidateMetadataSynchronization(
        PDDocument document,
        XMPMetadata metadata
    ) {
        IList<ValidationResult.ValidationError> ve = new List<ValidationResult.ValidationError>();
        if (document == null) {
            throw new ValidationException("Document provided is null");
        } else {
            var dico = document.DocumentInformation;
            if (metadata == null) {
                throw new ValidationException("Metadata provided are null");
            } else {
                var dc = metadata.DublinCoreSchema;
                AnalyzeTitleProperty(dico, dc, ve);
                AnalyzeAuthorProperty(dico, dc, ve);
                AnalyzeSubjectProperty(dico, dc, ve);
                var pdf = metadata.AdobePDFSchema;
                AnalyzeKeywordsProperty(dico, pdf, ve);
                AnalyzeProducerProperty(dico, pdf, ve);
                var xmp = metadata.XMPBasicSchema;
                AnalyzeCreatorToolProperty(dico, xmp, ve);
                AnalyzeCreationDateProperty(dico, xmp, ve);
                AnalyzeModifyDateProperty(dico, xmp, ve);
            }
        }
        return ve;
    }

    protected internal virtual ValidationResult.ValidationError UnexpectedPrefixFoundError(
        string prefFound,
        string prefExpected,
        string schema
    ) {
        var sb = new StringBuilder(80);
        sb.Append(schema)
            .Append(" found but prefix used is '")
            .Append(prefFound)
            .Append("', prefix '")
            .Append(prefExpected)
            .Append("' is expected.");
        return new ValidationResult.ValidationError(
            PreflightConstants.ErrorMetadataWrongNsPrefix,
            sb.ToString()
        );
    }

    protected internal virtual ValidationException SchemaAccessException(
        string target,
        Exception cause
    ) {
        var sb = new StringBuilder(80);
        sb.Append("Cannot access to the ").Append(target).Append(" schema");
        return new ValidationException(sb.ToString(), cause);
    }

    protected internal virtual ValidationResult.ValidationError UnsynchronizedMetaDataError(
        string target
    ) {
        return new ValidationResult.ValidationError(
            PreflightConstants.ErrorMetadataMismatch,
            $"{target} present in the document catalog dictionary doesn't match with XMP information"
        );
    }

    protected internal virtual ValidationResult.ValidationError AbsentSchemaMetaDataError(
        string target,
        string schema
    ) {
        var sb = new StringBuilder(80);
        sb.Append(target)
            .Append(" present in the document catalog dictionary can't be found in XMP information (")
            .Append(schema)
            .Append(" schema not declared)");
        return new ValidationResult.ValidationError(
            PreflightConstants.ErrorMetadataMismatch,
            sb.ToString()
        );
    }

    protected internal virtual ValidationResult.ValidationError AbsentXMPPropertyError(
        string target,
        string details
    ) {
        var sb = new StringBuilder(80);
        sb.Append(target)
            .Append(" present in the document catalog dictionary can't be found in XMP information (")
            .Append(details)
            .Append(")");
        return new ValidationResult.ValidationError(
            PreflightConstants.ErrorMetadataMismatch,
            sb.ToString()
        );
    }

    protected internal virtual ValidationResult.ValidationError BadFieldXMPPropertyError(
        string target,
        string details
    ) {
        var sb = new StringBuilder(80);
        sb.Append(target)
            .Append(" property is not a multi-lingual property in XMP information(")
            .Append(details)
            .Append(")");
        return new ValidationResult.ValidationError(
            PreflightConstants.ErrorMetadataMismatch,
            sb.ToString()
        );
    }

    string RemoveTrailingNul(string @string) {
        var length = @string.Length;
        while (length > 0 && (int)@string[length - 1] == 0) {
            length--;
        }
        return @string.Substring(0, length);
    }

    bool HasTimeZone(object date) {
        string datePattern =
            "^D:.*[Z]$|^D:.*[+-].*|^\\d{4}.*T.*Z(\\d{2}:\\d{2}){0,1}$|^\\d{4}.*T.*[+-]\\d{2}.*$";
        if (date is DateTimeOffset?) {
            return true;
        } else {
            if (date is string) {
                return JavaCompat.StringMatches((string)date, datePattern);
            }
        }
        return false;
    }

    bool IsValidPDFDateFormat(COSBase item) {
        if (item is COSString) {
            var date = ((COSString)item).String;
            if (JavaCompat.StringMatches(
                date,
                "D:\\d{4}(\\d{2}(\\d{2}(\\d{2}(\\d{2}(\\d{2}([\\+\\-Z](\\d{2}'\\d{2}')?)?)?)?)?)?)?"
            )) {
                return true;
            }
        }
        return false;
    }
}
