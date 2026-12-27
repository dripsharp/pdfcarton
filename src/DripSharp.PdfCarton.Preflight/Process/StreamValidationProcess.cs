// Mechanically translated from: org/apache/pdfbox/preflight/process/StreamValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process;

public class StreamValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        var cosDocument = ctx.Document.Document;
        var objectKeys = JavaCompat.ToListValues(
            JavaCompat.Map(
                JavaCompat.StreamSorted(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(JavaCompat.MapEntrySet(cosDocument.XrefTable)),
                        (e) => e.Value > 0L
                    ),
                    JavaCompat.ComparatorComparing<JavaMapEntry<COSObjectKey, long>, long>((value0) =>
                        value0.Value
                    )
                ),
                (value0) => value0.Key
            )
        );
        foreach (var objectKey in objectKeys) {
            var cBase = cosDocument.GetObjectFromPool(objectKey).GetObject();
            if (cBase is COSStream) {
                ValidateStreamObject(ctx, cBase);
            }
        }
    }

    public virtual void ValidateStreamObject(PreflightContext context, COSBase cObj) {
        var streamObj = (COSStream)cObj;
        CheckDictionaryEntries(context, streamObj);
        CheckFilters(streamObj, context);
    }

    protected internal virtual void CheckFilters(COSStream stream, PreflightContext context) {
        var bFilter = stream.GetDictionaryObject(COSName.Filter);
        if (bFilter is COSArray) {
            var afName = (COSArray)bFilter;
            for (int i = 0; i < afName.Count; ++i) {
                FilterHelper.IsAuthorizedFilter(context, afName.GetString(i));
            }
        } else {
            if (bFilter is COSName) {
                var fName = ((COSName)bFilter).Value;
                FilterHelper.IsAuthorizedFilter(context, fName);
            } else {
                if (bFilter != null) {
                    AddValidationError(
                        context,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxStreamInvalidFilter,
                            "Filter should be a Name or an Array"
                        )
                    );
                }
            }
        }
    }

    protected internal virtual void CheckDictionaryEntries(
        PreflightContext context,
        COSStream streamObj
    ) {
        var len = streamObj.ContainsKey(COSName.Length);
        var f = streamObj.ContainsKey(COSName.F);
        var ffilter = streamObj.ContainsKey(COSName.FFilter);
        var fdecParams = streamObj.ContainsKey(COSName.FDecodeParms);
        if (!len) {
            AddValidationError(
                context,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxStreamLengthMissing,
                    "Stream length is missing"
                )
            );
        }
        if (f || ffilter || fdecParams) {
            AddValidationError(
                context,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxStreamFxKeys,
                    "F, FFilter or FDecodeParms keys are present in the stream dictionary"
                )
            );
        }
    }
}
