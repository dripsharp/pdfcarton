// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/PDFunctionType0.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Common.Function;

public class PDFunctionType0 : PDFunction {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFunctionType0));

    COSArray encode;

    COSArray decode;

    COSArray size;

    // The decoded stream. A sample is read from it when needed: /Size can promise far more
    // samples than there are.
    byte[] samples;

    long sampleCount;

    int sampleBits;

    int sampleOutputs;

    public PDFunctionType0(COSBase function) : base(function) {
        this.encode = null;
        this.decode = null;
        this.size = null;
        this.samples = null;
    }

    public override int FunctionType => 0;

    public virtual COSArray Size {
        get {
            if (this.size == null) {
                this.size = COSObject.GetCOSArray(COSName.Size);
            }
            return this.size;
        }
    }

    public virtual int BitsPerSample {
        get => COSObject.GetInt(COSName.BitsPerSample);
        set => COSObject.SetInt(COSName.BitsPerSample, value);
    }

    public virtual int Order => COSObject.GetInt(COSName.Order, 1);

    public virtual COSArray EncodeValues {
        get {
            if (this.encode == null) {
                this.encode = COSObject.GetCOSArray(COSName.Encode);
                if (this.encode == null) {
                    this.encode = new COSArray();
                    var sizeValues = Size;
                    var sizeValuesSize = sizeValues.Count;
                    for (int i = 0; i < sizeValuesSize; i++) {
                        this.encode.Add(COSInteger.Zero);
                        this.encode.Add(COSInteger.Get(sizeValues.GetInt(i) - 1L));
                    }
                }
            }
            return this.encode;
        }
        set {
            this.encode = value;
            COSObject.SetItem(COSName.Encode, value);
        }
    }

    public virtual COSArray DecodeValues {
        get {
            if (this.decode == null) {
                this.decode = COSObject.GetCOSArray(COSName.Decode);
                if (this.decode == null) {
                    this.decode = RangeValues;
                }
            }
            return this.decode;
        }
        set {
            this.decode = value;
            COSObject.SetItem(COSName.Decode, value);
        }
    }

    public virtual PDRange GetEncodeForParameter(int paramNum) {
        PDRange retval = null;
        var encodeValues = EncodeValues;
        if (encodeValues != null && encodeValues.Count >= paramNum * 2 + 1) {
            retval = new PDRange(encodeValues, paramNum);
        }
        return retval;
    }

    public virtual PDRange GetDecodeForParameter(int paramNum) {
        PDRange retval = null;
        var decodeValues = DecodeValues;
        if (decodeValues != null && decodeValues.Count >= paramNum * 2 + 1) {
            retval = new PDRange(decodeValues, paramNum);
        }
        return retval;
    }

    internal class Rinterpol {
        internal readonly float[] @in = null;

        internal readonly int[] inPrev = null;

        internal readonly int[] inNext = null;

        internal readonly int numberOfInputValues = default;

        internal readonly int numberOfOutputValues;

        internal Rinterpol(
            float[] input,
            int[] inputPrev,
            int[] inputNext,
            PDFunctionType0 __outer
        ) {
            this.outer = __outer;
            this.numberOfOutputValues = this.outer.NumberOfOutputParameters;

            this.@in = input;
            this.inPrev = inputPrev;
            this.inNext = inputNext;
            this.numberOfInputValues = input.Length;
        }

        internal virtual float[] Rinterpolate() {
            return rinterpol(new int[this.numberOfInputValues], 0);
        }

        internal float[] rinterpol(int[] coord, int step) {
            PageBudget.Check();
            var resultSample = new float[this.numberOfOutputValues];
            if (step == this.@in.Length - 1) {
                if (this.inPrev[step] == this.inNext[step]) {
                    coord[step] = this.inPrev[step];
                    var tmpSample = CalcSampleIndex(coord);
                    for (int i = 0; i < this.numberOfOutputValues; ++i) {
                        resultSample[i] = this.outer.GetSample(tmpSample, i);
                    }
                    return resultSample;
                }
                coord[step] = this.inPrev[step];
                var sample1 = CalcSampleIndex(coord);
                coord[step] = this.inNext[step];
                var sample2 = CalcSampleIndex(coord);
                for (int i = 0; i < this.numberOfOutputValues; ++i) {
                    resultSample[i] = this.outer.Interpolate(
                        this.@in[step],
                        this.inPrev[step],
                        this.inNext[step],
                        this.outer.GetSample(sample1, i),
                        this.outer.GetSample(sample2, i)
                    );
                }
                return resultSample;
            } else {
                if (this.inPrev[step] == this.inNext[step]) {
                    coord[step] = this.inPrev[step];
                    return rinterpol(coord, step + 1);
                }
                coord[step] = this.inPrev[step];
                var sample1 = rinterpol(coord, step + 1);
                coord[step] = this.inNext[step];
                var sample2 = rinterpol(coord, step + 1);
                for (int i = 0; i < this.numberOfOutputValues; ++i) {
                    resultSample[i] = this.outer.Interpolate(
                        this.@in[step],
                        this.inPrev[step],
                        this.inNext[step],
                        sample1[i],
                        sample2[i]
                    );
                }
                return resultSample;
            }
        }

        internal int CalcSampleIndex(int[] vector) {
            var sizeValues = this.outer.Size.ToFloatArray();
            int index = 0;
            int sizeProduct = 1;
            var dimension = vector.Length;
            for (int i = dimension - 2; i >= 0; --i) {
                JavaCompat.CompoundAssign(
                    ref sizeProduct,
                    __dripsharpValue_361_17_0 =>
                        JavaCompat.MultiplyAssign(ref __dripsharpValue_361_17_0, sizeValues[i])
                );
            }
            for (int i = dimension - 1; i >= 0; --i) {
                index += sizeProduct * vector[i];
                if (i - 1 >= 0) {
                    JavaCompat.CompoundAssign(
                        ref sizeProduct,
                        __dripsharpValue_368_21_0 => JavaCompat.DivideAssign(
                            ref __dripsharpValue_368_21_0,
                            sizeValues[i - 1]
                        )
                    );
                }
            }
            return index;
        }

        readonly PDFunctionType0 outer;
    }

    // Missing samples are 0. The index throws when it is outside /Size.
    int GetSample(int index, int output) {
        if (this.samples == null) {
            ReadSamples();
        }
        if (index < 0 || index >= this.sampleCount) {
            throw new IndexOutOfRangeException("Sample outside the size of the function");
        }
        var bits = this.sampleBits;
        var bit = ((long)index * this.sampleOutputs + output) * bits;
        if (bit + bits > this.samples.LongLength * 8) {
            return 0;
        }
        var position = bit >> 3;
        if ((bit & 7) == 0 && (bits & 7) == 0) {
            int value = 0;
            for (int i = 0; i < bits; i += 8) {
                value = (value << 8) | this.samples[position++];
            }
            return value;
        }
        int result = 0;
        for (int i = 0; i < bits; i++, bit++) {
            result = (result << 1) | ((this.samples[bit >> 3] >> (int)(7 - (bit & 7))) & 1);
        }
        return result;
    }

    void ReadSamples() {
        var bits = BitsPerSample;
        if (bits < 0 || bits > 64) {
            throw new ArgumentException("Bit count must be between 0 and 64.");
        }
        long count = 1;
        var nIn = NumberOfInputParameters;
        for (int i = 0; i < nIn; i++) {
            count = Math.Min(count * Size.GetInt(i), int.MaxValue);
        }
        this.sampleCount = count;
        this.sampleBits = bits;
        this.sampleOutputs = NumberOfOutputParameters;
        var data = Array.Empty<byte>();
        try {
            data = (byte[])(object)PDStream.ToByteArray();
            if (data.LongLength * 8 < count * this.sampleOutputs * bits) {
                LOG.LogError(
                    "The function has fewer sample values than its size needs; the others are 0."
                );
            }
        } catch (IOException exception) {
            LOG.LogError(
                exception,
                "IOException while reading the sample values of this function."
            );
        }
        this.samples = data;
    }

    public override float[] Eval(float[] input) {
        var sizeValues = Size.ToFloatArray();
        var bitsPerSample = BitsPerSample;
        var maxSample = (float)(Math.Pow(2, bitsPerSample) - 1.0D);
        var numberOfInputValues = input.Length;
        var numberOfOutputValues = NumberOfOutputParameters;
        var inputPrev = new int[numberOfInputValues];
        var inputNext = new int[numberOfInputValues];
        input = JavaCompat.Clone(input);
        for (int i = 0; i < numberOfInputValues; i++) {
            var domain = GetDomainForInput(i);
            var encodeValues = GetEncodeForParameter(i);
            var min = domain.Min;
            var max = domain.Max;
            input[i] = ClipToRange(input[i], min, max);
            input[i] = Interpolate(input[i], min, max, encodeValues.Min, encodeValues.Max);
            input[i] = ClipToRange(input[i], 0, sizeValues[i] - 1);
            inputPrev[i] = JavaCompat.NumberIntValue(Math.Floor(input[i]));
            inputNext[i] = JavaCompat.NumberIntValue(Math.Ceiling(input[i]));
        }
        var outputValues = new Rinterpol(input, inputPrev, inputNext, this).Rinterpolate();
        for (int i = 0; i < numberOfOutputValues; i++) {
            var range = GetRangeForOutput(i);
            var decodeValues = GetDecodeForParameter(i);
            if (decodeValues == null) {
                throw new IOException("Range missing in function /Decode entry");
            }
            outputValues[i] =
                Interpolate(outputValues[i], 0, maxSample, decodeValues.Min, decodeValues.Max);
            outputValues[i] = ClipToRange(outputValues[i], range.Min, range.Max);
        }
        return outputValues;
    }
}
