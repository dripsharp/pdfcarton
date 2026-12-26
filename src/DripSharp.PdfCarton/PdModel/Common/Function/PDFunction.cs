// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/PDFunction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common.Function;

public abstract class PDFunction : COSObjectable {
    PDStream functionStream = null;

    COSDictionary functionDictionary = null;

    COSArray domain = null;

    COSArray range = null;

    int numberOfInputValues = -1;

    int numberOfOutputValues = -1;

    public PDFunction(COSBase function) {
        if (function is COSStream) {
            this.functionStream = new PDStream((COSStream)function);
            this.functionStream.COSObject.SetItem(COSName.Type, COSName.Function);
        } else {
            if (function is COSDictionary) {
                this.functionDictionary = (COSDictionary)function;
            }
        }
    }

    public abstract int FunctionType { get; }

    public COSDictionary COSObject {
        get {
            if (this.functionStream != null) {
                return this.functionStream.COSObject;
            } else {
                return this.functionDictionary;
            }
        }
    }

    protected internal virtual PDStream PDStream => this.functionStream;

    public static PDFunction Create(COSBase function) {
        if (function == COSName.Identity) {
            return new PDFunctionTypeIdentity((COSBase)null);
        }
        var @base = function;
        if (function is COSObject) {
            @base = ((COSObject)function).GetObject();
        }
        if (@base is not COSDictionary) {
            throw new IOException(
                $"Error: Function must be a Dictionary, but is {(@base == null ? "(null)" : ((object)@base).GetType().Name)}"
            );
        }
        var functionDictionary = (COSDictionary)@base;
        var functionType = functionDictionary.GetInt(COSName.FunctionType);
        switch (functionType) {
            case var __case_136_18_0 when __case_136_18_0 == 0:
                return new PDFunctionType0(functionDictionary);
            case var __case_138_18_0 when __case_138_18_0 == 2:
                return new PDFunctionType2(functionDictionary);
            case var __case_140_18_0 when __case_140_18_0 == 3:
                return new PDFunctionType3(functionDictionary);
            case var __case_142_18_0 when __case_142_18_0 == 4:
                return new PDFunctionType4(functionDictionary);
            default:
                throw new IOException($"Error: Unknown function type {functionType}");
        }
    }

    public virtual int NumberOfOutputParameters {
        get {
            if (this.numberOfOutputValues == -1) {
                var rangeValues = RangeValues;
                if (rangeValues == null) {
                    this.numberOfOutputValues = 0;
                } else {
                    this.numberOfOutputValues = rangeValues.Count / 2;
                }
            }
            return this.numberOfOutputValues;
        }
    }

    public virtual PDRange GetRangeForOutput(int n) {
        var rangeValues = RangeValues;
        return new PDRange(rangeValues, n);
    }

    public virtual int NumberOfInputParameters {
        get {
            if (this.numberOfInputValues == -1) {
                var array = DomainValues;
                this.numberOfInputValues = array.Count / 2;
            }
            return this.numberOfInputValues;
        }
    }

    public virtual PDRange GetDomainForInput(int n) {
        var domainValues = DomainValues;
        return new PDRange(domainValues, n);
    }

    public abstract float[] Eval(float[] input);

    public virtual COSArray RangeValues {
        get {
            if (this.range == null) {
                this.range = COSObject.GetCOSArray(COSName.Range);
            }
            return this.range;
        }
        set {
            this.range = value;
            COSObject.SetItem(COSName.Range, value);
        }
    }

    public virtual COSArray DomainValues {
        get {
            if (this.domain == null) {
                this.domain = COSObject.GetCOSArray(COSName.Domain);
            }
            return this.domain;
        }
        set {
            this.domain = value;
            COSObject.SetItem(COSName.Domain, value);
        }
    }

    protected internal virtual float[] ClipToRange(float[] inputValues) {
        var rangesArray = RangeValues;
        float[] result;
        if (rangesArray != null && rangesArray.Count > 0) {
            var rangeValues = rangesArray.ToFloatArray();
            var numberOfRanges = rangeValues.Length / 2;
            result = new float[numberOfRanges];
            for (int i = 0; i < numberOfRanges; i++) {
                var index = i << 1;
                result[i] = ClipToRange(inputValues[i], rangeValues[index], rangeValues[index + 1]);
            }
        } else {
            result = inputValues;
        }
        return result;
    }

    protected internal virtual float ClipToRange(float x, float rangeMin, float rangeMax) {
        if (x < rangeMin) {
            return rangeMin;
        } else {
            if (x > rangeMax) {
                return rangeMax;
            }
        }
        return x;
    }

    protected internal virtual float Interpolate(
        float x,
        float xRangeMin,
        float xRangeMax,
        float yRangeMin,
        float yRangeMax
    ) {
        if (xRangeMax == xRangeMin) {
            return yRangeMin;
        }
        return yRangeMin + (x - xRangeMin) * (yRangeMax - yRangeMin) / (xRangeMax - xRangeMin);
    }

    public override string ToString() {
        return $"FunctionType{FunctionType}";
    }

    COSBase COSObjectable.COSObject => COSObject;
}
