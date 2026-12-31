// Mechanically translated from: org/apache/pdfbox/preflight/ValidationResult.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.Xmp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public class ValidationResult {
    bool isValid = false;

    IList<ValidationError> lErrors = new List<ValidationError>();

    XMPMetadata xmpMetaData = null;

    // Its MaxErrors is the most errors that this keeps. Without one there is no limit.
    readonly PreflightConfiguration config = null;

    // Takes the last place in a full list, for the errors that did not fit.
    ValidationError limitError = null;

    long leftOut = 0;

    public ValidationResult(bool isValid) {
        this.isValid = isValid;
    }

    public ValidationResult(ValidationError error) {
        this.isValid = false;
        if (error != null) {
            this.lErrors.Add(error);
        }
    }

    public ValidationResult(IList<ValidationError> errors) {
        this.isValid = false;
        this.lErrors = errors;
    }

    internal ValidationResult(bool isValid, PreflightConfiguration config) {
        this.isValid = isValid;
        this.config = config;
    }

    public virtual void MergeResult(ValidationResult otherResult) {
        if (otherResult != null) {
            this.isValid &= otherResult.IsValid;
            JavaCompat.ForEach(otherResult.ErrorsList, Keep);
            this.leftOut += otherResult.leftOut;
        }
    }

    public virtual XMPMetadata XmpMetaData {
        get => this.xmpMetaData;
        internal set => this.xmpMetaData = value;
    }

    public virtual bool IsValid => this.isValid;

    public virtual void AddError(ValidationError error) {
        if (error != null) {
            this.isValid &= error.IsWarning;
            Keep(error);
        }
    }

    void Keep(ValidationError error) {
        if (this.config == null || this.lErrors.Count < this.config.MaxErrors) {
            this.lErrors.Add(error);
            return;
        }
        this.leftOut++;
        if (this.limitError == null || this.lErrors.Count > this.config.MaxErrors) {
            EndWith(
                new ValidationError(
                    PreflightConstants.ErrorUnknownError,
                    $"Over {this.config.MaxErrors} errors, the others are left out"
                )
            );
        }
        // Only a warning if all that was added, and may be left out, are warnings.
        this.limitError.IsWarning = this.isValid;
    }

    // Puts the error in the last place of a full list.
    void EndWith(ValidationError error) {
        var count = this.lErrors.Count;
        while (this.lErrors.Count > 0 && this.lErrors.Count >= this.config.MaxErrors) {
            this.lErrors.RemoveAt(this.lErrors.Count - 1);
        }
        if (this.config.MaxErrors > 0) {
            this.lErrors.Add(error);
        }
        this.leftOut += count - this.lErrors.Count;
        this.limitError = error;
    }

    // Says why the validation stopped at the limit, in place of the error that says it was reached.
    internal void StopAtLimit(ValidationError error) {
        this.isValid = false;
        EndWith(error);
    }

    internal bool LeavesOutErrors => this.leftOut > 0;

    // How many errors there were, with those that were left out.
    internal long ErrorCount => this.lErrors.Count + this.leftOut;

    public virtual void AddErrors(IList<ValidationError> errors) {
        if (errors != null) {
            JavaCompat.ForEach(errors, AddError);
        }
    }

    public virtual IList<ValidationError> ErrorsList => this.lErrors;

    public class ValidationError {
        internal readonly string errorCode = null;

        internal string details = null;

        internal bool isWarning = false;

        internal Exception t = null;

        public virtual Exception Throwable => this.t;

        internal Exception cause = null;

        internal int? pageNumber = null;

        public virtual Exception Cause => this.cause;

        public virtual int? PageNumber {
            get => this.pageNumber;
            set => this.pageNumber = value;
        }

        public ValidationError(string errorCode) {
            this.errorCode = errorCode;
            if (errorCode.StartsWith(PreflightConstants.ErrorSyntaxCommon, StringComparison.Ordinal)) {
                this.details = "Syntax error";
            } else {
                if (errorCode.StartsWith(PreflightConstants.ErrorSyntaxHeader, StringComparison.Ordinal)) {
                    this.details = "Header Syntax error";
                } else {
                    if (errorCode.StartsWith(PreflightConstants.ErrorSyntaxBody, StringComparison.Ordinal)) {
                        this.details = "Body Syntax error";
                    } else {
                        if (errorCode.StartsWith(
                            PreflightConstants.ErrorSyntaxCrossRef,
                            StringComparison.Ordinal
                        )) {
                            this.details = "CrossRef Syntax error";
                        } else {
                            if (errorCode.StartsWith(
                                PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                                StringComparison.Ordinal
                            )) {
                                this.details = "Outlines invalid";
                            } else {
                                if (errorCode.StartsWith(
                                    PreflightConstants.ErrorSyntaxTrailer,
                                    StringComparison.Ordinal
                                )) {
                                    this.details = "Trailer Syntax error";
                                } else {
                                    if (errorCode.StartsWith(
                                        PreflightConstants.ErrorGraphicInvalid,
                                        StringComparison.Ordinal
                                    )) {
                                        this.details = "Invalid graphics object";
                                    } else {
                                        if (errorCode.StartsWith(
                                            PreflightConstants.ErrorGraphicTransparency,
                                            StringComparison.Ordinal
                                        )) {
                                            this.details = "Invalid graphics transparency";
                                        } else {
                                            if (errorCode.StartsWith(
                                                PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                                                StringComparison.Ordinal
                                            )) {
                                                this.details =
                                                    "Unexpected value for key in Graphic object definition";
                                            } else {
                                                if (errorCode.StartsWith(
                                                    PreflightConstants.ErrorGraphicUnexpectedKey,
                                                    StringComparison.Ordinal
                                                )) {
                                                    this.details =
                                                        "Unexpected key in Graphic object definition";
                                                } else {
                                                    if (errorCode.StartsWith(
                                                        PreflightConstants.ErrorGraphicInvalidColorSpace,
                                                        StringComparison.Ordinal
                                                    )) {
                                                        this.details = "Invalid Color space";
                                                    } else {
                                                        if (errorCode.StartsWith(
                                                            PreflightConstants.ErrorGraphicMain,
                                                            StringComparison.Ordinal
                                                        )) {
                                                            this.details = "Unknown graphics error";
                                                        } else {
                                                            if (errorCode.StartsWith(
                                                                PreflightConstants.ErrorFontsInvalidData,
                                                                StringComparison.Ordinal
                                                            )) {
                                                                this.details = "Invalid Font definition";
                                                            } else {
                                                                if (errorCode.StartsWith(
                                                                    PreflightConstants.ErrorFontsDamaged,
                                                                    StringComparison.Ordinal
                                                                )) {
                                                                    this.details = "Font damaged";
                                                                } else {
                                                                    if (errorCode.StartsWith(
                                                                        PreflightConstants.ErrorFontsGlyph,
                                                                        StringComparison.Ordinal
                                                                    )) {
                                                                        this.details = "Glyph error";
                                                                    } else {
                                                                        if (errorCode.StartsWith(
                                                                            PreflightConstants.ErrorTransparencyExtGraphicalState,
                                                                            StringComparison.Ordinal
                                                                        )) {
                                                                            this.details =
                                                                                "Transparency error";
                                                                        } else {
                                                                            if (errorCode.StartsWith(
                                                                                PreflightConstants.ErrorAnnotMissingFields,
                                                                                StringComparison.Ordinal
                                                                            )) {
                                                                                this.details =
                                                                                    "Missing field in an annotation definition";
                                                                            } else {
                                                                                if (errorCode.StartsWith(
                                                                                    PreflightConstants.ErrorAnnotForbiddenElement,
                                                                                    StringComparison.Ordinal
                                                                                )) {
                                                                                    this.details =
                                                                                        "Forbidden field in an annotation definition";
                                                                                } else {
                                                                                    if (errorCode.StartsWith(
                                                                                        PreflightConstants.ErrorAnnotInvalidElement,
                                                                                        StringComparison.Ordinal
                                                                                    )) {
                                                                                        this.details =
                                                                                            "Invalid field value in an annotation definition";
                                                                                    } else {
                                                                                        if (errorCode.StartsWith(
                                                                                            PreflightConstants.ErrorActionInvalidActions,
                                                                                            StringComparison.Ordinal
                                                                                        )) {
                                                                                            this.details =
                                                                                                "Invalid action definition";
                                                                                        } else {
                                                                                            if (errorCode.StartsWith(
                                                                                                PreflightConstants.ErrorActionForbiddenActions,
                                                                                                StringComparison.Ordinal
                                                                                            )) {
                                                                                                this.details =
                                                                                                    "Action is forbidden";
                                                                                            } else {
                                                                                                if (errorCode.StartsWith(
                                                                                                    PreflightConstants.ErrorMetadataMain,
                                                                                                    StringComparison.Ordinal
                                                                                                )) {
                                                                                                    this.details =
                                                                                                        "Error on MetaData";
                                                                                                } else {
                                                                                                    if (errorCode.StartsWith(
                                                                                                        PreflightConstants.ErrorPdfProcessingMissing,
                                                                                                        StringComparison.Ordinal
                                                                                                    )) {
                                                                                                        this.details =
                                                                                                            "A Mandatory element is missing";
                                                                                                    } else {
                                                                                                        this.details =
                                                                                                            "Unknown error";
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            this.t = JavaCompat.NewThrowable();
        }

        public ValidationError(string errorCode, string details, Exception cause)
            : this(errorCode) {
            if (details != null) {
                var sb = new StringBuilder(this.details.Length + details.Length + 2);
                sb.Append(this.details).Append(", ").Append(details);
                this.details = sb.Length > 400 ? sb.ToString().Substring(0, 400) : sb.ToString();
            }
            this.cause = cause;
            this.t = JavaCompat.NewThrowable();
        }

        public ValidationError(string errorCode, string details)
            : this(errorCode, details, (Exception)null) { }

        public virtual string ErrorCode => this.errorCode;

        internal ValidationError Copy() => (ValidationError)MemberwiseClone();

        public virtual string Details {
            get => this.details;
            set => this.details = value;
        }

        public virtual bool IsWarning {
            get => this.isWarning;
            set => this.isWarning = value;
        }

        public override int GetHashCode() {
            return JavaCompat.HashCode(this.errorCode);
        }

        public override bool Equals(object o) {
            if (o is ValidationError) {
                var ve = (ValidationError)o;
                if (this.errorCode != ve.errorCode) {
                    return false;
                } else {
                    if (this.details != ve.details) {
                        return false;
                    } else {
                        if (this.pageNumber != null && ve.pageNumber == null) {
                            return false;
                        } else {
                            if (this.pageNumber == null && ve.pageNumber != null) {
                                return false;
                            } else {
                                if (this.pageNumber != null
                                    && ve.pageNumber != null
                                    && this.pageNumber.Value.CompareTo(ve.pageNumber.Value) != 0
                                ) {
                                    return false;
                                }
                            }
                        }
                    }
                }
                return this.isWarning == ve.isWarning;
            } else {
                return false;
            }
        }
    }
}
