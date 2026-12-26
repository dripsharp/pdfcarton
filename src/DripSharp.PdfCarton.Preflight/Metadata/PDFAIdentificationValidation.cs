// Mechanically translated from: org/apache/pdfbox/preflight/metadata/PDFAIdentificationValidation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Metadata;

public class PDFAIdentificationValidation {
    public virtual IList<ValidationResult.ValidationError> ValidatePDFAIdentifer(XMPMetadata metadata) {
        IList<ValidationResult.ValidationError> ve = new List<ValidationResult.ValidationError>();
        var id = metadata.PDFAIdentificationSchema;
        if (id == null) {
            ve.Add(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataPdfaIdMissing,
                    $"PDF/A identification schema {JavaCompat.ClassGetAnnotation<IStructuredType>(typeof(PDFAIdentificationSchema),
        typeof(IStructuredType)).@Namespace()} is missing"
                )
            );
            return ve;
        }
        var stBasic = JavaCompat.ClassGetAnnotation<IStructuredType>(
            typeof(XMPBasicSchema),
            typeof(IStructuredType)
        );
        var stPdfaIdent = JavaCompat.ClassGetAnnotation<IStructuredType>(
            typeof(PDFAIdentificationSchema),
            typeof(IStructuredType)
        );
        if (id.Prefix != stPdfaIdent.PreferredPrefix) {
            if (metadata.GetSchema(stPdfaIdent.PreferredPrefix, stBasic.@Namespace()) == null) {
                ve.Add(
                    UnexpectedPrefixFoundError(
                        id.Prefix,
                        stPdfaIdent.PreferredPrefix,
                        JavaCompat.ClassName(
                            typeof(PDFAIdentificationSchema),
                            "DripSharp.PdfCarton.Preflight",
                            "org.apache.pdfbox.preflight"
                        )
                    )
                );
            } else {
                id = (PDFAIdentificationSchema)
                    metadata.GetSchema(stPdfaIdent.PreferredPrefix, stPdfaIdent.@Namespace());
            }
        }
        CheckConformanceLevel(ve, id.Conformance);
        CheckPartNumber(ve, id.Part == null ? -1 : id.Part.Value);
        if (id.RevProperty != null) {
            ve.Add(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataPropertyUnknown,
                    "'rev' isn't defined for PDF/A-1"
                )
            );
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

    protected internal virtual void CheckConformanceLevel(
        IList<ValidationResult.ValidationError> ve,
        string value
    ) {
        if (value == null || !(value == "A" || value == "B")) {
            ve.Add(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataInvalidPdfaConformance,
                    "conformance level must be A or B"
                )
            );
        }
    }

    protected internal virtual void CheckPartNumber(
        IList<ValidationResult.ValidationError> ve,
        int value
    ) {
        if (value != 1) {
            ve.Add(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataInvalidPdfaVersionId,
                    "part must be 1"
                )
            );
        }
    }
}
