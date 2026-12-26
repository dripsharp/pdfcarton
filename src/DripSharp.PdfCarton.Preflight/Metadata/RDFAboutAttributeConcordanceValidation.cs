// Mechanically translated from: org/apache/pdfbox/preflight/metadata/RDFAboutAttributeConcordanceValidation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Xmp;

namespace DripSharp.PdfCarton.Preflight.Metadata;

public class RDFAboutAttributeConcordanceValidation {
    public virtual void ValidateRDFAboutAttributes(XMPMetadata metadata) {
        var schemas = metadata.AllSchemas;
        if (schemas.Count == 0) {
            throw new ValidationException("No schema found in the given metadata representation");
        }
        var about = schemas[0].AboutValue;
        foreach (var xmpSchema in schemas) {
            var schemaAboutValue = xmpSchema.AboutValue;
            if (!("" == schemaAboutValue || "" == about || about == schemaAboutValue)) {
                throw new DifferentRDFAboutException();
            }
            if ("" == about) {
                about = schemaAboutValue;
            }
        }
    }

    public class DifferentRDFAboutException : Exception {
        internal const long serialVersionUID = 1L;

        public DifferentRDFAboutException()
            : base("all rdf:about in RDF:rdf must have the same value") { }
    }
}
