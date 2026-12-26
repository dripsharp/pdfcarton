// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/PDFunctionType3.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function;

public class PDFunctionType3 : PDFunction {
    COSArray functions;

    COSArray encode;

    COSArray bounds;

    PDFunction[] functionsArray;

    float[] boundsValues;

    public PDFunctionType3(COSBase functionStream) : base(functionStream) {
        this.functions = null;
        this.encode = null;
        this.bounds = null;
        this.functionsArray = null;
        this.boundsValues = null;
    }

    public override int FunctionType => 3;

    public override float[] Eval(float[] input) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        PDFunction function = null;
        var x = input[0];
        var domain = GetDomainForInput(0);
        x = ClipToRange(x, domain.Min, domain.Max);
        if (this.functionsArray == null) {
            var ar = Functions;
            this.functionsArray = new PDFunction[ar.Count];
            for (int i = 0; i < ar.Count; ++i) {
                this.functionsArray[i] = PDFunction.Create(ar.GetObject(i));
            }
        }
        if (this.functionsArray.Length == 1) {
            function = this.functionsArray[0];
            var encRange = GetEncodeForParameter(0);
            x = Interpolate(x, domain.Min, domain.Max, encRange.Min, encRange.Max);
        } else {
            if (this.boundsValues == null) {
                this.boundsValues = Bounds.ToFloatArray();
            }
            var boundsSize = this.boundsValues.Length;
            var partitionValues = new float[(boundsSize + 2)];
            var partitionValuesSize = partitionValues.Length;
            partitionValues[0] = domain.Min;
            partitionValues[partitionValuesSize - 1] = domain.Max;
            JavaCompat.ArrayCopy(this.boundsValues, 0, partitionValues, 1, boundsSize);
            for (int i = 0; i < partitionValuesSize - 1; i++) {
                if (x >= partitionValues[i]
                    && (x < partitionValues[i + 1]
                        || (i == partitionValuesSize - 2
                            && JavaCompat.CompareFloat(x, partitionValues[i + 1]) == 0
                        )
                    )
                ) {
                    function = this.functionsArray[i];
                    var encRange = GetEncodeForParameter(i);
                    x = Interpolate(
                        x,
                        partitionValues[i],
                        partitionValues[i + 1],
                        encRange.Min,
                        encRange.Max
                    );
                    break;
                }
            }
        }
        if (function == null) {
            throw new IOException("partition not found in type 3 function");
        }
        var functionValues = new float[] { x };
        var functionResult = function.Eval(functionValues);
        return ClipToRange(functionResult);
    }

    public virtual COSArray Functions {
        get {
            if (this.functions == null) {
                this.functions = COSObject.GetCOSArray(COSName.Functions);
            }
            return this.functions;
        }
    }

    public virtual COSArray Bounds {
        get {
            if (this.bounds == null) {
                this.bounds = COSObject.GetCOSArray(COSName.Bounds);
            }
            return this.bounds;
        }
    }

    public virtual COSArray Encode {
        get {
            if (this.encode == null) {
                this.encode = COSObject.GetCOSArray(COSName.Encode);
            }
            return this.encode;
        }
    }

    PDRange GetEncodeForParameter(int n) {
        var encodeValues = Encode;
        return new PDRange(encodeValues, n);
    }
}
