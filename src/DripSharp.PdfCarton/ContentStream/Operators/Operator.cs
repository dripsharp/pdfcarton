// Mechanically translated from: org/apache/pdfbox/contentstream/operator/Operator.java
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

namespace DripSharp.PdfCarton.ContentStream.Operators;

public sealed class Operator {
    readonly string theOperator = null;

    byte[] imageData = null;

    COSDictionary imageParameters = null;

    // The operators of the PDF specification. Only these are shared: a file can hold millions of
    // others. BI and ID are not among them, as each has an image of its own.
    static readonly Dictionary<string, Operator> operators = Shared(
        OperatorName.NonStrokingColor,
        OperatorName.NonStrokingColorN,
        OperatorName.NonStrokingRgb,
        OperatorName.NonStrokingGray,
        OperatorName.NonStrokingCmyk,
        OperatorName.NonStrokingColorspace,
        OperatorName.StrokingColor,
        OperatorName.StrokingColorN,
        OperatorName.StrokingColorRgb,
        OperatorName.StrokingColorGray,
        OperatorName.StrokingColorCmyk,
        OperatorName.StrokingColorspace,
        OperatorName.BeginMarkedContentSeq,
        OperatorName.BeginMarkedContent,
        OperatorName.EndMarkedContent,
        OperatorName.MarkedContentPointWithProps,
        OperatorName.MarkedContentPoint,
        OperatorName.DrawObject,
        OperatorName.Concat,
        OperatorName.Restore,
        OperatorName.Save,
        OperatorName.SetFlatness,
        OperatorName.SetGraphicsStateParams,
        OperatorName.SetLineCapstyle,
        OperatorName.SetLineDashpattern,
        OperatorName.SetLineJoinstyle,
        OperatorName.SetLineMiterlimit,
        OperatorName.SetLineWidth,
        OperatorName.SetMatrix,
        OperatorName.SetRenderingintent,
        OperatorName.AppendRect,
        OperatorName.EndInlineImage,
        OperatorName.ClipEvenOdd,
        OperatorName.ClipNonZero,
        OperatorName.CloseAndStroke,
        OperatorName.CloseFillEvenOddAndStroke,
        OperatorName.CloseFillNonZeroAndStroke,
        OperatorName.ClosePath,
        OperatorName.CurveTo,
        OperatorName.CurveToReplicateFinalPoint,
        OperatorName.CurveToReplicateInitialPoint,
        OperatorName.Endpath,
        OperatorName.FillEvenOddAndStroke,
        OperatorName.FillEvenOdd,
        OperatorName.FillNonZeroAndStroke,
        OperatorName.FillNonZero,
        OperatorName.LegacyFillNonZero,
        OperatorName.LineTo,
        OperatorName.MoveTo,
        OperatorName.ShadingFill,
        OperatorName.StrokePath,
        OperatorName.BeginText,
        OperatorName.EndText,
        OperatorName.MoveText,
        OperatorName.MoveTextSetLeading,
        OperatorName.NextLine,
        OperatorName.SetCharSpacing,
        OperatorName.SetFontAndSize,
        OperatorName.SetTextHorizontalScaling,
        OperatorName.SetTextLeading,
        OperatorName.SetTextRenderingmode,
        OperatorName.SetTextRise,
        OperatorName.SetWordSpacing,
        OperatorName.ShowText,
        OperatorName.ShowTextAdjusted,
        OperatorName.ShowTextLine,
        OperatorName.ShowTextLineAndSpace,
        OperatorName.Type3D0,
        OperatorName.Type3D1,
        OperatorName.BeginCompatibilitySection,
        OperatorName.EndCompatibilitySection
    );

    static readonly Operator[] Known = BySlot(operators.Values);

    Operator(string aOperator) {
        this.theOperator = aOperator;
        if (aOperator.StartsWith("/", StringComparison.Ordinal)) {
            throw new ArgumentException($"Operators are not allowed to start with / '{aOperator}'");
        }
    }

    static Dictionary<string, Operator> Shared(params string[] names) {
        var shared = new Dictionary<string, Operator>(names.Length, StringComparer.Ordinal);
        foreach (var name in names) {
            shared.Add(name, new Operator(name));
        }
        return shared;
    }

    static Operator[] BySlot(IEnumerable<Operator> shared) {
        var slots = new Operator[1024];
        foreach (var known in shared) {
            slots[Slot(new StringBuilder(known.theOperator))] = known;
        }
        return slots;
    }

    /// <summary>
    /// The operator with this name. Those of the PDF specification are shared, except
    /// for BI and ID. Any other is a new object for each call.
    /// </summary>
    public static Operator GetOperator(string @operator) =>
        operators.TryGetValue(@operator, out var known) ? known : new Operator(@operator);

    /// <summary>
    /// The operator in the text, if it is one that is shared. Allocates nothing.
    /// </summary>
    internal static Operator FindKnown(StringBuilder text) {
        if (text.Length == 0 || text.Length > 3) {
            return null;
        }
        var known = Known[Slot(text)];
        if (known == null || known.theOperator.Length != text.Length) {
            return null;
        }
        for (int i = 0; i < text.Length; i++) {
            if (known.theOperator[i] != text[i]) {
                return null;
            }
        }
        return known;
    }

    // This factor gives each operator of the PDF specification a slot of its own.
    static int Slot(StringBuilder text) {
        uint key = 0;
        for (int i = 0; i < text.Length; i++) {
            key = (key << 8) | text[i];
        }
        return (int)(key * 2654436153U >> 22);
    }

    public string Name => this.theOperator;

    public override string ToString() {
        return $"PDFOperator{{{this.theOperator}}}";
    }

    public byte[] ImageData {
        get => this.imageData;
        set => this.imageData = value;
    }

    public COSDictionary ImageParameters {
        get => this.imageParameters;
        set => this.imageParameters = value;
    }
}
