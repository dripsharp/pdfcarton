// Mechanically translated from: org/apache/pdfbox/preflight/process/TrailerValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process;

public class TrailerValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        PDDocument pdfDoc = ctx.Document;
        var linearizedDict = pdfDoc.Document.GetLinearizedDictionary();
        if (linearizedDict != null
            && ctx.XrefTrailerResolver.TrailerCount == 2
            && ctx.FileLen == linearizedDict.GetLong(COSName.L)
        ) {
            CheckLinearizedDictionary(ctx, linearizedDict);
            var pdfVersion = pdfDoc.Version;
            if (pdfVersion <= 1.4F) {
                CheckTrailersForLinearizedPDF14(ctx);
            } else {
                CheckTrailersForLinearizedPDF15(ctx);
            }
        } else {
            CheckMainTrailer(ctx, pdfDoc.Document.Trailer);
        }
    }

    protected internal virtual void CheckTrailersForLinearizedPDF14(PreflightContext ctx) {
        var first = ctx.XrefTrailerResolver.FirstTrailer;
        if (first == null) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailer,
                    "There are no trailer in the PDF file"
                )
            );
        } else {
            var last = ctx.XrefTrailerResolver.LastTrailer;
            CheckMainTrailer(ctx, first);
            if (!CompareIds(first, last)) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerIdConsistency,
                        "ID is different in the first and the last trailer"
                    )
                );
            }
        }
    }

    protected internal virtual void CheckTrailersForLinearizedPDF15(PreflightContext ctx) {
        var cosDocument = ctx.Document.Document;
        var xrefs = cosDocument.GetObjectsByType(COSName.Xref);
        if (xrefs.Count == 0) {
            CheckTrailersForLinearizedPDF14(ctx);
        } else {
            long min = long.MaxValue;
            long max = long.MinValue;
            COSDictionary firstTrailer = null;
            COSDictionary lastTrailer = null;
            foreach (var co in xrefs) {
                var offset = JavaCompat.UnboxObject<long>(
                    JavaCompat.MapGetNullable(cosDocument.XrefTable, co.Key)
                );
                if (offset < min) {
                    min = offset;
                    firstTrailer = (COSDictionary)co.GetObject();
                }
                if (offset > max) {
                    max = offset;
                    lastTrailer = (COSDictionary)co.GetObject();
                }
            }
            CheckMainTrailer(ctx, firstTrailer);
            if (!CompareIds(firstTrailer, lastTrailer)) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerIdConsistency,
                        "ID is different in the first and the last trailer"
                    )
                );
            }
        }
    }

    protected internal virtual bool CompareIds(COSDictionary first, COSDictionary last) {
        var idFirst = first.GetDictionaryObject(COSName.Id);
        var idLast = last.GetDictionaryObject(COSName.Id);
        if (idFirst != null && idLast != null) {
            if (idFirst is not COSArray firstArray || idLast is not COSArray lastArray) {
                return false;
            }
            // An array can have any number of elements, so not each is compared with each.
            var lastStrings = new HashSet<string>();
            for (int i = 0; i < lastArray.Count; i++) {
                if (lastArray.GetObject(i) is not COSString lastString) {
                    return false;
                }
                lastStrings.Add(lastString.String);
            }
            for (int i = 0; i < firstArray.Count; i++) {
                if (firstArray.GetObject(i) is not COSString firstString
                    || !lastStrings.Contains(firstString.String)
                ) {
                    return false;
                }
            }
            return true;
        } else {
            return true;
        }
    }

    protected internal virtual void CheckMainTrailer(PreflightContext ctx, COSDictionary trailer) {
        if (!trailer.ContainsKey(COSName.Id)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerMissingId,
                    "The trailer dictionary doesn't contain ID"
                )
            );
        } else {
            if (trailer.GetCOSArray(COSName.Id) == null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerTypeInvalid,
                        "The trailer dictionary contains an id but it isn't an array"
                    )
                );
            }
        }
        if (trailer.ContainsKey(COSName.Encrypt)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerEncrypt,
                    "The trailer dictionary contains Encrypt"
                )
            );
        }
        if (!trailer.ContainsKey(COSName.Size)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerMissingSize,
                    "The trailer dictionary doesn't contain Size"
                )
            );
        } else {
            if (trailer.GetDictionaryObject(COSName.Size) is not COSInteger) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerTypeInvalid,
                        "The trailer dictionary contains a size but it isn't an integer"
                    )
                );
            }
        }
        if (!trailer.ContainsKey(COSName.Root)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerMissingRoot,
                    "The trailer dictionary doesn't contain Root"
                )
            );
        } else {
            if (trailer.GetCOSDictionary(COSName.Root) == null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerTypeInvalid,
                        "The trailer dictionary contains a root but it isn't a dictionary"
                    )
                );
            }
        }
        if (trailer.ContainsKey(COSName.Prev)
            && trailer.GetDictionaryObject(COSName.Prev) is not COSInteger
        ) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerTypeInvalid,
                    "The trailer dictionary contains a prev but it isn't an integer"
                )
            );
        }
        if (trailer.ContainsKey(COSName.Info) && trailer.GetCOSDictionary(COSName.Info) == null) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerTypeInvalid,
                    "The trailer dictionary contains an info but it isn't a dictionary"
                )
            );
        }
    }

    protected internal virtual void CheckLinearizedDictionary(
        PreflightContext ctx,
        COSDictionary linearizedDict
    ) {
        var l = linearizedDict.GetItem(COSName.L) != null;
        var h = linearizedDict.GetItem(COSName.H) != null;
        var o = linearizedDict.GetItem(COSName.O) != null;
        var e = linearizedDict.GetItem(COSName.E) != null;
        var n = linearizedDict.GetItem(COSName.N) != null;
        var t = linearizedDict.GetItem(COSName.T) != null;
        if (!(l && h && o && e && t && n)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxDictInvalid,
                    "Invalid key in The Linearized dictionary"
                )
            );
        }
    }
}
