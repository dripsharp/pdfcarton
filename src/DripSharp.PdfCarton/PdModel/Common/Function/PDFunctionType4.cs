// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/PDFunctionType4.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.Function.Type4;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function;

public class PDFunctionType4 : PDFunction {
    static readonly Operators OPERATORS = new Operators();

    readonly InstructionSequence instructions = null;

    // Kept between calls, as a shading or tint can call for every pixel.
    ExecutionContext spareContext;

    public PDFunctionType4(COSBase functionStream) : base(functionStream) {
        try {
            var bytes = PDStream.ToByteArray();
            var @string = JavaCompat.NewString(bytes, JavaStandardCharsets.ISO88591);
            this.instructions = InstructionSequenceBuilder.Parse(@string);
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException($"Damaged calculator function: {e.Message}", e);
        }
    }

    public override int FunctionType => 4;

    public override float[] Eval(float[] input) {
        // The operators throw what Java does: an InvalidCastException, ArgumentException and others.
        try {
            return Calculate(input);
        } catch (Exception e) when (ExceptionFilters.CanHandle(e)) {
            throw new CalculatorFunctionException(e);
        }
    }

    float[] Calculate(float[] input) {
        var context = System.Threading.Interlocked.Exchange(ref this.spareContext, null)
            ?? new ExecutionContext(OPERATORS);
        context.Stack.Clear();
        for (int i = 0; i < input.Length; i++) {
            var (min, max) = PDRange.Limits(DomainValues, i);
            var value = ClipToRange(input[i], min, max);
            context.Stack.Push(value);
        }
        this.instructions.Execute(context);
        var numberOfOutputValues = NumberOfOutputParameters;
        var numberOfActualOutputValues = context.Stack.Count;
        if (numberOfActualOutputValues < numberOfOutputValues) {
            throw new IOException(
                $"The type 4 function returned {numberOfActualOutputValues} values but the Range entry indicates that {numberOfOutputValues} values be returned."
            );
        }
        var outputValues = new float[numberOfOutputValues];
        for (int i = numberOfOutputValues - 1; i >= 0; i--) {
            var (min, max) = PDRange.Limits(RangeValues, i);
            outputValues[i] = ClipToRange(context.PopReal(), min, max);
        }
        this.spareContext = context;
        return outputValues;
    }
}
