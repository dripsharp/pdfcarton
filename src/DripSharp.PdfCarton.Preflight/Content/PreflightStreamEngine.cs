// Mechanically translated from: org/apache/pdfbox/preflight/content/PreflightStreamEngine.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.ContentStream.Operators.Color;
using DripSharp.PdfCarton.ContentStream.Operators.State;
using DripSharp.PdfCarton.ContentStream.Operators.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Content;

public abstract class PreflightStreamEngine : PDFStreamEngine {
    internal sealed class ColorSpaceType {
        [JavaEnumName("RGB")]
        [JavaEnumOrdinal(0)]
        public static readonly ColorSpaceType Rgb = new ColorSpaceType();

        [JavaEnumName("CMYK")]
        [JavaEnumOrdinal(1)]
        public static readonly ColorSpaceType Cmyk = new ColorSpaceType();

        [JavaEnumName("ALL")]
        [JavaEnumOrdinal(2)]
        public static readonly ColorSpaceType All = new ColorSpaceType();

        ColorSpaceType() { }

        public static ColorSpaceType[] Values() => JavaCompat.EnumValues<ColorSpaceType>();

        public static ColorSpaceType ValueOf(string name) => JavaCompat.EnumValueOf<ColorSpaceType>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    protected internal PreflightContext Context;

    protected internal PDPage ProcessedPage;

    public PreflightStreamEngine(PreflightContext context, PDPage page) {
        this.Context = null;
        this.ProcessedPage = null;

        this.Context = context;
        this.ProcessedPage = page;
        AddOperator(new SetLineWidth(this));
        AddOperator(new Concatenate(this));
        AddOperator(new SetStrokingColorSpace(this));
        AddOperator(new SetNonStrokingColorSpace(this));
        AddOperator(new SetLineDashPattern(this));
        AddOperator(new DrawObject(this));
        AddOperator(new SetLineJoinStyle(this));
        AddOperator(new SetLineCapStyle(this));
        AddOperator(new SetStrokingDeviceCMYKColor(this));
        AddOperator(new SetNonStrokingDeviceCMYKColor(this));
        AddOperator(new SetNonStrokingDeviceRGBColor(this));
        AddOperator(new SetStrokingDeviceRGBColor(this));
        AddOperator(new SetNonStrokingDeviceGrayColor(this));
        AddOperator(new SetStrokingDeviceGrayColor(this));
        AddOperator(new SetStrokingColor(this));
        AddOperator(new SetStrokingColorN(this));
        AddOperator(new SetNonStrokingColor(this));
        AddOperator(new SetNonStrokingColorN(this));
        AddOperator(new Restore(this));
        AddOperator(new Save(this));
        AddOperator(new BeginText(this));
        AddOperator(new EndText(this));
        AddOperator(new SetGraphicsStateParameters(this));
        AddOperator(new SetFontAndSize(this));
        AddOperator(new SetTextRenderingMode(this));
        AddOperator(new SetMatrix(this));
        AddOperator(new MoveText(this));
        AddOperator(new NextLine(this));
        AddOperator(new MoveTextSetLeading(this));
        AddOperator(new SetCharSpacing(this));
        AddOperator(new SetTextLeading(this));
        AddOperator(new SetTextRise(this));
        AddOperator(new SetWordSpacing(this));
        AddOperator(new SetTextHorizontalScaling(this));
        AddOperator(new StubOperator(this, OperatorName.LineTo));
        AddOperator(new StubOperator(this, OperatorName.AppendRect));
        AddOperator(new StubOperator(this, OperatorName.CurveTo));
        AddOperator(new StubOperator(this, OperatorName.CurveToReplicateFinalPoint));
        AddOperator(new StubOperator(this, OperatorName.CurveToReplicateInitialPoint));
        AddOperator(new StubOperator(this, OperatorName.Endpath));
        AddOperator(new StubOperator(this, OperatorName.BeginInlineImage));
        AddOperator(new StubOperator(this, OperatorName.BeginInlineImageData));
        AddOperator(new StubOperator(this, OperatorName.EndInlineImage));
        AddOperator(new StubOperator(this, OperatorName.MoveTo));
        AddOperator(new StubOperator(this, OperatorName.ClipEvenOdd));
        AddOperator(new StubOperator(this, OperatorName.ClipNonZero));
        AddOperator(new StubOperator(this, OperatorName.ClosePath));
        AddOperator(new StubOperator(this, OperatorName.ShowText));
        AddOperator(new StubOperator(this, OperatorName.ShowTextAdjusted));
        AddOperator(new StubOperator(this, OperatorName.ShowTextLine));
        AddOperator(new StubOperator(this, OperatorName.ShowTextLineAndSpace));
        AddOperator(new StubOperator(this, OperatorName.CloseFillNonZeroAndStroke));
        AddOperator(new StubOperator(this, OperatorName.FillNonZeroAndStroke));
        AddOperator(new StubOperator(this, OperatorName.CloseFillEvenOddAndStroke));
        AddOperator(new StubOperator(this, OperatorName.FillEvenOddAndStroke));
        AddOperator(new StubOperator(this, OperatorName.BeginMarkedContentSeq));
        AddOperator(new StubOperator(this, OperatorName.BeginMarkedContent));
        AddOperator(new StubOperator(this, OperatorName.MarkedContentPointWithProps));
        AddOperator(new StubOperator(this, OperatorName.EndMarkedContent));
        AddOperator(new StubOperator(this, OperatorName.BeginCompatibilitySection));
        AddOperator(new StubOperator(this, OperatorName.EndCompatibilitySection));
        AddOperator(new StubOperator(this, OperatorName.Type3D0));
        AddOperator(new StubOperator(this, OperatorName.Type3D1));
        AddOperator(new StubOperator(this, OperatorName.FillNonZero));
        AddOperator(new StubOperator(this, OperatorName.LegacyFillNonZero));
        AddOperator(new StubOperator(this, OperatorName.FillEvenOdd));
        AddOperator(new StubOperator(this, OperatorName.SetLineMiterlimit));
        AddOperator(new StubOperator(this, OperatorName.MarkedContentPoint));
        AddOperator(new StubOperator(this, OperatorName.SetFlatness));
        AddOperator(new StubOperator(this, OperatorName.SetRenderingintent));
        AddOperator(new StubOperator(this, OperatorName.CloseAndStroke));
        AddOperator(new StubOperator(this, OperatorName.StrokePath));
        AddOperator(new StubOperator(this, OperatorName.ShadingFill));
    }

    protected internal virtual void ValidateRenderingIntent(
        Operator @operator,
        IList<COSBase> arguments
    ) {
        if (OperatorName.SetRenderingintent == @operator.Name
            && arguments[0] is COSName
            && !RenderingIntents.Contains((COSName)arguments[0])
        ) {
            RegisterError(
                $"Unexpected value '{arguments[0]}' for ri operand. ",
                PreflightConstants.ErrorGraphicUnexpectedValueForKey
            );
        }
    }

    protected internal virtual void ValidateNumberOfGraphicStates(Operator @operator) {
        if (OperatorName.Save == @operator.Name) {
            var numberOfGraphicStates = GraphicsStackSize;
            if (numberOfGraphicStates > PreflightConstants.MaxGraphicStates) {
                RegisterError(
                    "Too many graphic states",
                    PreflightConstants.ErrorGraphicTooManyGraphicStates
                );
            }
        }
    }

    protected internal virtual void ValidateInlineImageFilter(Operator @operator) {
        var dict = @operator.ImageParameters;
        var filter = dict.GetDictionaryObject(COSName.F, COSName.Filter);
        FilterHelper.IsAuthorizedFilter(
            this.Context,
            filter is COSName ? ((COSName)filter).Value : (string)null
        );
    }

    protected internal virtual void ValidateInlineImageColorSpace(Operator @operator) {
        var dict = @operator.ImageParameters;
        var csInlinedBase = dict.GetDictionaryObject(COSName.Cs, COSName.Colorspace);
        IColorSpaceHelper csHelper = null;
        if (csInlinedBase != null) {
            if (csInlinedBase is COSName) {
                var colorSpace = ((COSName)csInlinedBase).Value;
                ColorSpaces cs = null;
                try {
                    cs = ColorSpaces.ValueOf(colorSpace);
                } catch (ArgumentException) {
                    var pdCS = Resources.GetColorSpace(COSName.GetPDFName(colorSpace));
                    if (pdCS != null) {
                        cs = ColorSpaces.ValueOf(pdCS.Name);
                        csHelper = GetColorSpaceHelper(pdCS);
                    }
                }
                if (cs == null) {
                    RegisterError(
                        $"The ColorSpace {colorSpace} is unknown",
                        PreflightConstants.ErrorGraphicUnexpectedValueForKey
                    );
                    return;
                }
            }
            if (csHelper == null) {
                csInlinedBase = ToLongName(csInlinedBase);
                if (csInlinedBase is COSArray && ((COSArray)csInlinedBase).Count > 1) {
                    var srcArray = (COSArray)csInlinedBase;
                    var csType = srcArray.Get(0);
                    if (COSName.I.Equals(csType) || COSName.Indexed.Equals(csType)) {
                        var dstArray = new COSArray();
                        dstArray.AddAll(srcArray);
                        dstArray.Set(0, COSName.Indexed);
                        dstArray.Set(1, ToLongName(srcArray.Get(1)));
                        csInlinedBase = dstArray;
                    }
                }
                var pdCS = PDColorSpace.Create(csInlinedBase);
                csHelper = GetColorSpaceHelper(pdCS);
            }
            csHelper.Validate();
        }
    }

    IColorSpaceHelper GetColorSpaceHelper(PDColorSpace pdCS) {
        var cfg = this.Context.Config;
        var csFact = cfg.ColorSpaceHelperFact;
        return csFact.GetColorSpaceHelper(
            this.Context,
            pdCS,
            ColorSpaceHelperFactory.ColorSpaceRestriction.OnlyDevice
        );
    }

    COSBase ToLongName(COSBase cs) {
        if (COSName.Rgb.Equals(cs)) {
            return COSName.Devicergb;
        }
        if (COSName.Cmyk.Equals(cs)) {
            return COSName.Devicecmyk;
        }
        if (COSName.G.Equals(cs)) {
            return COSName.Devicegray;
        }
        return cs;
    }

    protected internal virtual void CheckColorOperators(string operation) {
        var cs = GetColorSpace(operation);
        if ((OperatorName.NonStrokingRgb == operation || OperatorName.StrokingColorRgb == operation)
            && !ValidColorSpace(cs, ColorSpaceType.Rgb)
        ) {
            RegisterError(
                $"The operator \"{operation}\" can't be used without RGB Color Profile",
                PreflightConstants.ErrorGraphicInvalidColorSpaceRgb
            );
            return;
        }
        if ((OperatorName.NonStrokingCmyk == operation
                || OperatorName.StrokingColorCmyk == operation
            ) && !ValidColorSpace(cs, ColorSpaceType.Cmyk)
        ) {
            RegisterError(
                $"The operator \"{operation}\" can't be used without CMYK Color Profile",
                PreflightConstants.ErrorGraphicInvalidColorSpaceCmyk
            );
            return;
        }
        if ((OperatorName.NonStrokingGray == operation
                || OperatorName.StrokingColorGray == operation
                || OperatorName.FillNonZero == operation
                || OperatorName.LegacyFillNonZero == operation
                || OperatorName.FillEvenOdd == operation
                || OperatorName.FillNonZeroAndStroke == operation
                || OperatorName.FillEvenOddAndStroke == operation
                || OperatorName.CloseFillNonZeroAndStroke == operation
                || OperatorName.CloseFillEvenOddAndStroke == operation
            ) && !ValidColorSpace(cs, ColorSpaceType.All)
        ) {
            RegisterError(
                $"The operator \"{operation}\" can't be used without Color Profile",
                PreflightConstants.ErrorGraphicInvalidColorSpaceMissing
            );
        }
    }

    internal virtual void ValidateDefaultColorSpace(Operator @operator) {
        bool v = false;
        var op = @operator.Name;
        if (OperatorName.ShowText == op
            || OperatorName.ShowTextAdjusted == op
            || OperatorName.ShowTextLine == op
            || OperatorName.ShowTextLineAndSpace == op
        ) {
            var rm = GraphicsState.TextState.RenderingMode;
            if (rm.IsFill && GraphicsState.NonStrokingColor.ColorSpace is PDDeviceGray) {
                v = true;
            }
            if (rm.IsStroke && GraphicsState.StrokingColor.ColorSpace is PDDeviceGray) {
                v = true;
            }
        }
        if ((OperatorName.FillNonZero == op
                || OperatorName.LegacyFillNonZero == op
                || OperatorName.FillEvenOdd == op
                || OperatorName.FillNonZeroAndStroke == op
                || OperatorName.FillEvenOddAndStroke == op
                || OperatorName.CloseFillNonZeroAndStroke == op
                || OperatorName.CloseFillEvenOddAndStroke == op
            )
            && GraphicsState.NonStrokingColor.ColorSpace is PDDeviceGray
        ) {
            v = true;
        }
        if ((OperatorName.FillNonZeroAndStroke == op
                || OperatorName.FillEvenOddAndStroke == op
                || OperatorName.CloseFillNonZeroAndStroke == op
                || OperatorName.CloseFillEvenOddAndStroke == op
                || OperatorName.CloseAndStroke == op
                || OperatorName.StrokePath == op
            )
            && GraphicsState.StrokingColor.ColorSpace is PDDeviceGray
        ) {
            v = true;
        }
        if (v && !ValidColorSpaceDestOutputProfile(ColorSpaceType.All)) {
            RegisterError(
                $"/DeviceGray default for operator \"{op}\" can't be used without Color Profile",
                PreflightConstants.ErrorGraphicInvalidColorSpaceMissing
            );
        }
    }

    bool ValidColorSpace(PDColorSpace colorSpace, ColorSpaceType expectedIccType) {
        if (colorSpace == null) {
            return ValidColorSpaceDestOutputProfile(expectedIccType);
        } else {
            return IsDeviceIndependent(colorSpace, expectedIccType)
                || ValidColorSpaceDestOutputProfile(expectedIccType);
        }
    }

    bool ValidColorSpaceDestOutputProfile(ColorSpaceType expectedType) {
        try {
            var profileWrapper = ICCProfileWrapper.GetOrSearchICCProfile(this.Context);
            if (profileWrapper == null) {
                return false;
            }
            switch (JavaCompat.EnumOrdinal(expectedType)) {
                case 0:
                    return profileWrapper.IsRGBColorSpace;
                case 1:
                    return profileWrapper.IsCMYKColorSpace;
                default:
                    return true;
            }
        } catch (ValidationException e) {
            throw new ContentStreamException(e);
        }
    }

    bool IsDeviceIndependent(PDColorSpace cs, ColorSpaceType expectedIccType) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (cs is PDICCBased) {
            var type = ((PDICCBased)cs).ColorSpaceType;
            switch (JavaCompat.EnumOrdinal(expectedIccType)) {
                case 0:
                    return type == ColorSpace.TYPE_RGB;
                case 1:
                    return type == ColorSpace.TYPE_CMYK;
                default:
                    return true;
            }
        } else {
            if (cs is PDSeparation) {
                return IsDeviceIndependent(((PDSeparation)cs).AlternateColorSpace, expectedIccType);
            } else {
                return cs is PDCIEBasedColorSpace;
            }
        }
    }

    PDColorSpace GetColorSpace(string operation) {
        if (GraphicsState == null) {
            return null;
        }
        if (operation == "rg"
            || operation == "g"
            || operation == "k"
            || operation == "f"
            || operation == "F"
            || operation == "f*"
        ) {
            return GraphicsState.NonStrokingColorSpace;
        } else {
            return GraphicsState.StrokingColorSpace;
        }
    }

    protected internal virtual void CheckSetColorSpaceOperators(
        Operator @operator,
        IList<COSBase> arguments
    ) {
        if (OperatorName.StrokingColorspace != @operator.Name
            && OperatorName.NonStrokingColorspace != @operator.Name
        ) {
            return;
        }
        string colorSpaceName;
        if (arguments[0] is COSString) {
            colorSpaceName = JavaCompat.StringValueOf(arguments[0]);
        } else {
            if (arguments[0] is COSName) {
                colorSpaceName = ((COSName)arguments[0]).Value;
            } else {
                RegisterError(
                    $"The operand {arguments[0]} for colorSpace operator {@operator.Name} doesn't have the expected type",
                    PreflightConstants.ErrorGraphicUnexpectedValueForKey
                );
                return;
            }
        }
        IColorSpaceHelper csHelper = null;
        ColorSpaces cs = null;
        try {
            cs = ColorSpaces.ValueOf(colorSpaceName);
        } catch (ArgumentException) {
            var pdCS = Resources.GetColorSpace(COSName.GetPDFName(colorSpaceName));
            if (pdCS != null) {
                cs = ColorSpaces.ValueOf(pdCS.Name);
                var cfg = this.Context.Config;
                var csFact = cfg.ColorSpaceHelperFact;
                csHelper = csFact.GetColorSpaceHelper(
                    this.Context,
                    pdCS,
                    ColorSpaceHelperFactory.ColorSpaceRestriction.NoRestriction
                );
            }
        }
        if (cs == null) {
            RegisterError(
                $"The ColorSpace {colorSpaceName} is unknown",
                PreflightConstants.ErrorGraphicUnexpectedValueForKey
            );
            return;
        }
        if (csHelper == null) {
            var pdCS = PDColorSpace.Create(COSName.GetPDFName(colorSpaceName));
            var cfg = this.Context.Config;
            var csFact = cfg.ColorSpaceHelperFact;
            csHelper = csFact.GetColorSpaceHelper(
                this.Context,
                pdCS,
                ColorSpaceHelperFactory.ColorSpaceRestriction.NoRestriction
            );
        }
        csHelper.Validate();
    }

    protected internal virtual void RegisterError(string msg, string errorCode) {
        RegisterError(msg, errorCode, (Exception)null);
    }

    public virtual void RegisterError(string msg, string errorCode, Exception cause) {
        RegisterError(msg, errorCode, false, cause);
    }

    protected internal virtual void RegisterError(string msg, string errorCode, bool warning) {
        RegisterError(msg, errorCode, warning, (Exception)null);
    }

    public virtual void RegisterError(string msg, string errorCode, bool warning, Exception cause) {
        var error = new ValidationResult.ValidationError(errorCode, msg, cause);
        error.IsWarning = warning;
        this.Context.AddValidationError(error);
    }
}
