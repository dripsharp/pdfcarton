// Mechanically translated from: org/apache/pdfbox/preflight/metadata/UniquePropertiesValidation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Linq;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Metadata;

public class UniquePropertiesValidation {
    public virtual IList<ValidationResult.ValidationError> ValidatePropertiesUniqueness(
        PDDocument document,
        XMPMetadata metadata
    ) {
        if (document == null) {
            throw new ValidationException("Document provided is null");
        }
        IList<ValidationResult.ValidationError> ve = new List<ValidationResult.ValidationError>();
        AnalyzePropertyUniqueness(metadata.DublinCoreSchema, DublinCoreSchema.CreatorKey, ve);
        AnalyzePropertyUniqueness(metadata.DublinCoreSchema, DublinCoreSchema.TitleKey, ve);
        AnalyzePropertyUniqueness(metadata.DublinCoreSchema, DublinCoreSchema.DescriptionKey, ve);
        AnalyzePropertyUniqueness(metadata.AdobePDFSchema, AdobePDFSchema.ProducerKey, ve);
        AnalyzePropertyUniqueness(metadata.AdobePDFSchema, AdobePDFSchema.KeywordsKey, ve);
        AnalyzePropertyUniqueness(metadata.XMPBasicSchema, XMPBasicSchema.CreatortoolKey, ve);
        AnalyzePropertyUniqueness(metadata.XMPBasicSchema, XMPBasicSchema.CreatedateKey, ve);
        AnalyzePropertyUniqueness(metadata.XMPBasicSchema, XMPBasicSchema.ModifydateKey, ve);
        return ve;
    }

    static void AnalyzePropertyUniqueness(
        XMPSchema schema,
        string propertyName,
        IList<ValidationResult.ValidationError> ve
    ) {
        if (schema == null) {
            return;
        }
        if (Enumerable.LongCount(
                JavaCompat.StreamFilter(
                    JavaCompat.Stream(schema.AllProperties),
                    (field) => propertyName == field.PropertyName
                )
            ) > 1
        ) {
            ve.Add(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorMetadataPropertyFormat,
                    $"property '{schema.Prefix}:{propertyName}' occurs multiple times"
                )
            );
        }
    }
}
