// Mechanically translated from: org/apache/pdfbox/preflight/utils/FilterHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Utils;

public sealed class FilterHelper {
    static readonly ISet<string> ALLOWED_FILTERS;

    static FilterHelper() {
        ALLOWED_FILTERS = new HashSet<string>();
        {
            ALLOWED_FILTERS.Add(PreflightConstants.StreamDictionaryValueFilterFlateDecode);
            ALLOWED_FILTERS.Add(PreflightConstants.StreamDictionaryValueFilterAsciiHex);
            ALLOWED_FILTERS.Add(PreflightConstants.StreamDictionaryValueFilterAscii85);
            ALLOWED_FILTERS.Add(PreflightConstants.StreamDictionaryValueFilterCcittff);
            ALLOWED_FILTERS.Add(PreflightConstants.StreamDictionaryValueFilterDct);
            ALLOWED_FILTERS.Add(PreflightConstants.StreamDictionaryValueFilterJbig);
            ALLOWED_FILTERS.Add(PreflightConstants.StreamDictionaryValueFilterRun);
            ALLOWED_FILTERS.Add(PreflightConstants.InlineDictionaryValueFilterFlateDecode);
            ALLOWED_FILTERS.Add(PreflightConstants.InlineDictionaryValueFilterAsciiHex);
            ALLOWED_FILTERS.Add(PreflightConstants.InlineDictionaryValueFilterAscii85);
            ALLOWED_FILTERS.Add(PreflightConstants.InlineDictionaryValueFilterCcittff);
            ALLOWED_FILTERS.Add(PreflightConstants.InlineDictionaryValueFilterDct);
            ALLOWED_FILTERS.Add(PreflightConstants.InlineDictionaryValueFilterRun);
        }
    }

    FilterHelper() { }

    public static void IsAuthorizedFilter(PreflightContext context, string filter) {
        var preflightDocument = context.Document;
        switch (JavaCompat.EnumOrdinal(preflightDocument.Specification)) {
            case 1:
                IsAuthorizedFilterInPDFA(context, filter);
                break;
            default:
                IsAuthorizedFilterInPDFA(context, filter);
                break;
        }
    }

    public static void IsAuthorizedFilterInPDFA(PreflightContext context, string filter) {
        if (filter != null) {
            if (PreflightConstants.StreamDictionaryValueFilterLzw == filter
                || PreflightConstants.InlineDictionaryValueFilterLzw == filter
            ) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxStreamInvalidFilter,
                        "LZWDecode is forbidden"
                    )
                );
                return;
            }
            if (!ALLOWED_FILTERS.Contains(filter)) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxStreamUndefinedFilter,
                        $"This filter isn't defined in the PDF Reference Third Edition : {filter}"
                    )
                );
            }
        }
    }
}
