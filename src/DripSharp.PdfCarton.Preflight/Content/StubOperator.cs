// Mechanically translated from: org/apache/pdfbox/preflight/content/StubOperator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Content;

public class StubOperator : OperatorProcessor {
    readonly string name = null;

    static readonly IList<string> CHECK_NO_OPERANDS = JavaCompat.AsList(
        OperatorName.StrokePath,
        OperatorName.FillNonZero,
        OperatorName.LegacyFillNonZero,
        OperatorName.FillEvenOdd,
        OperatorName.FillNonZeroAndStroke,
        OperatorName.FillEvenOddAndStroke,
        OperatorName.CloseFillNonZeroAndStroke,
        OperatorName.CloseFillEvenOddAndStroke,
        OperatorName.CloseAndStroke,
        OperatorName.EndMarkedContent,
        OperatorName.ClosePath,
        OperatorName.ClipNonZero,
        OperatorName.ClipEvenOdd,
        OperatorName.Endpath
    );

    static readonly IList<string> CHECK_STRING_OPERANDS = JavaCompat.AsList(
        OperatorName.BeginMarkedContent,
        OperatorName.SetGraphicsStateParams,
        OperatorName.SetRenderingintent,
        OperatorName.ShadingFill,
        OperatorName.ShowText,
        OperatorName.ShowTextLine,
        OperatorName.MarkedContentPoint
    );

    static readonly IList<string> CHECK_TAG_AND_PROPERTY_OPERANDS = JavaCompat.AsList(
        OperatorName.BeginMarkedContentSeq,
        OperatorName.MarkedContentPointWithProps
    );

    static readonly IList<string> CHECK_NUMBER_OPERANDS_6 =
        JavaCompat.AsList(OperatorName.CurveTo, OperatorName.Type3D1);

    static readonly IList<string> CHECK_NUMBER_OPERANDS_4 = JavaCompat.AsList(
        OperatorName.CurveToReplicateFinalPoint,
        OperatorName.CurveToReplicateInitialPoint,
        OperatorName.AppendRect
    );

    static readonly IList<string> CHECK_NUMBER_OPERANDS_2 =
        JavaCompat.AsList(OperatorName.MoveTo, OperatorName.LineTo, OperatorName.Type3D0);

    static readonly IList<string> CHECK_NUMBER_OPERANDS = JavaCompat.AsList(
        OperatorName.NonStrokingGray,
        OperatorName.StrokingColorGray,
        OperatorName.SetFlatness,
        OperatorName.SetLineMiterlimit
    );

    static readonly IList<string> CHECK_ARRAY_OPERANDS = JavaCompat.AsList(OperatorName.ShowTextAdjusted);

    public StubOperator(PDFStreamEngine context, string name) : base(context) {
        this.name = name;
    }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        var opName = @operator.Name;
        if (CHECK_NO_OPERANDS.Contains(opName)) {
            CheckNoOperands(arguments);
        } else {
            if (CHECK_STRING_OPERANDS.Contains(opName)) {
                CheckStringOperands(arguments, 1);
            } else {
                if (CHECK_TAG_AND_PROPERTY_OPERANDS.Contains(opName)) {
                    CheckTagAndPropertyOperands(arguments);
                } else {
                    if (CHECK_NUMBER_OPERANDS_6.Contains(opName)) {
                        CheckNumberOperands(arguments, 6);
                    } else {
                        if (CHECK_NUMBER_OPERANDS_4.Contains(opName)) {
                            CheckNumberOperands(arguments, 4);
                        } else {
                            if (CHECK_NUMBER_OPERANDS_2.Contains(opName)) {
                                CheckNumberOperands(arguments, 2);
                            } else {
                                if (CHECK_NUMBER_OPERANDS.Contains(opName)) {
                                    CheckNumberOperands(arguments, 1);
                                } else {
                                    if (CHECK_ARRAY_OPERANDS.Contains(opName)) {
                                        CheckArrayOperands(arguments, 1);
                                    } else {
                                        if (OperatorName.ShowTextLineAndSpace == opName) {
                                            CheckNumberOperands(
                                                JavaCompat.SubList(arguments, 0, 2),
                                                2
                                            );
                                            CheckStringOperands(
                                                JavaCompat.SubList(arguments, 2, arguments.Count),
                                                1
                                            );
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

    void CheckNoOperands(IList<COSBase> arguments) {
        if (arguments != null && arguments.Count > 0) {
            throw CreateInvalidArgumentsError();
        }
    }

    void CheckStringOperands(IList<COSBase> arguments, int length) {
        if (arguments == null || arguments.Count == 0 || arguments.Count != length) {
            throw CreateInvalidArgumentsError();
        }
        for (int i = 0; i < length; ++i) {
            var arg = arguments[i];
            if (arg is not COSName && arg is not COSString) {
                throw CreateInvalidArgumentsError();
            }
            if (arg is COSName && ((COSName)arg).Value.Length > PreflightConstants.MaxNameSize) {
                throw CreateLimitError(
                    PreflightConstants.ErrorSyntaxNameTooLong,
                    "A Name operand is too long"
                );
            }
            if (arg is COSString
                && JavaCompat.StringGetBytes(((COSString)arg).String, Encoding.UTF8).Length
                    > PreflightConstants.MaxStringLength
            ) {
                throw CreateLimitError(
                    PreflightConstants.ErrorSyntaxLiteralTooLong,
                    "A String operand is too long"
                );
            }
        }
    }

    void CheckArrayOperands(IList<COSBase> arguments, int length) {
        if (arguments == null || arguments.Count == 0 || arguments.Count != length) {
            throw CreateInvalidArgumentsError();
        }
        for (int i = 0; i < length; ++i) {
            var arg = arguments[i];
            if (arg is not COSArray) {
                throw CreateInvalidArgumentsError();
            }
            if (((COSArray)arg).Count > PreflightConstants.MaxArrayElements) {
                throw CreateLimitError(
                    PreflightConstants.ErrorSyntaxArrayTooLong,
                    $"Array has {((COSArray)arg).Count} elements"
                );
            }
        }
    }

    void CheckNumberOperands(IList<COSBase> arguments, int length) {
        if (arguments == null || arguments.Count == 0 || arguments.Count != length) {
            throw CreateInvalidArgumentsError();
        }
        foreach (var arg in arguments) {
            if (arg is not COSFloat && arg is not COSInteger) {
                throw CreateInvalidArgumentsError();
            }
            if (arg is COSInteger
                && (((COSInteger)arg).LongValue > int.MaxValue
                    || ((COSInteger)arg).LongValue < int.MinValue
                )
            ) {
                throw CreateLimitError(
                    PreflightConstants.ErrorSyntaxNumericRange,
                    "Invalid integer range in a Number operand"
                );
            }
            if (arg is COSFloat
                && (((COSFloat)arg).FloatValue > PreflightConstants.MaxPositiveFloat
                    || ((COSFloat)arg).FloatValue < PreflightConstants.MaxNegativeFloat
                )
            ) {
                throw CreateLimitError(
                    PreflightConstants.ErrorSyntaxNumericRange,
                    "Invalid float range in a Number operand"
                );
            }
        }
    }

    void CheckTagAndPropertyOperands(IList<COSBase> arguments) {
        if (arguments == null || arguments.Count == 0 || arguments.Count != 2) {
            throw CreateInvalidArgumentsError();
        }
        var arg = arguments[0];
        if (arg is not COSName && arg is not COSString) {
            throw CreateInvalidArgumentsError();
        }
        if (arg is COSName && ((COSName)arg).Value.Length > PreflightConstants.MaxNameSize) {
            throw CreateLimitError(
                PreflightConstants.ErrorSyntaxNameTooLong,
                "A Name operand is too long"
            );
        }
        if (arg is COSString
            && JavaCompat.StringGetBytes(((COSString)arg).String, Encoding.UTF8).Length
                > PreflightConstants.MaxStringLength
        ) {
            throw CreateLimitError(
                PreflightConstants.ErrorSyntaxLiteralTooLong,
                "A String operand is too long"
            );
        }
        var arg2 = arguments[1];
        if (arg2 is not COSName && arg2 is not COSString && arg2 is not COSDictionary) {
            throw CreateInvalidArgumentsError();
        }
        if (arg2 is COSName && ((COSName)arg2).Value.Length > PreflightConstants.MaxNameSize) {
            throw CreateLimitError(
                PreflightConstants.ErrorSyntaxNameTooLong,
                "A Name operand is too long"
            );
        }
        if (arg2 is COSString
            && JavaCompat.StringGetBytes(((COSString)arg2).String, Encoding.UTF8).Length
                > PreflightConstants.MaxStringLength
        ) {
            throw CreateLimitError(
                PreflightConstants.ErrorSyntaxLiteralTooLong,
                "A String operand is too long"
            );
        }
        if (arg2 is COSDictionary && ((COSDictionary)arg2).Count > PreflightConstants.MaxDictEntries) {
            throw CreateLimitError(
                PreflightConstants.ErrorSyntaxTooManyEntries,
                $"Dictionary has {((COSDictionary)arg2).Count} entries"
            );
        }
    }

    ContentStreamException CreateInvalidArgumentsError() {
        var ex = new ContentStreamException("Invalid arguments");
        ex.ErrorCode = PreflightConstants.ErrorSyntaxContentStreamInvalidArgument;
        return ex;
    }

    ContentStreamException CreateLimitError(string errorCode, string details) {
        var ex = new ContentStreamException(details);
        ex.ErrorCode = errorCode;
        return ex;
    }

    public override string Name => this.name;
}
