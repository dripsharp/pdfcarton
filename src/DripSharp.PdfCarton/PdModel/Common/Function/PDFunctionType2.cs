// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/PDFunctionType2.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function;

public class PDFunctionType2 : PDFunction {
    readonly COSArray c0 = null;

    readonly COSArray c1 = null;

    readonly float exponent = default;

    public PDFunctionType2(COSBase function) : base(function) {
        var cosObject = COSObject;
        var cosArray0 = cosObject.GetCOSArray(COSName.C0);
        if (cosArray0 != null) {
            this.c0 = cosArray0;
        } else {
            this.c0 = new COSArray();
        }
        if (this.c0.Count == 0) {
            this.c0.Add(new COSFloat(0));
        }
        var cosArray1 = cosObject.GetCOSArray(COSName.C1);
        if (cosArray1 != null) {
            this.c1 = cosArray1;
        } else {
            this.c1 = new COSArray();
        }
        if (this.c1.Count == 0) {
            this.c1.Add(new COSFloat(1));
        }
        this.exponent = COSObject.GetFloat(COSName.N);
    }

    public override int FunctionType => 2;

    public override float[] Eval(float[] input) {
        var xToN = (float)Math.Pow(input[0], this.exponent);
        var result = new float[Math.Min(this.c0.Count, this.c1.Count)];
        for (int j = 0; j < result.Length; j++) {
            var c0j = ((COSNumber)this.c0.Get(j)).FloatValue;
            var c1j = ((COSNumber)this.c1.Get(j)).FloatValue;
            result[j] = c0j + xToN * (c1j - c0j);
        }
        return ClipToRange(result);
    }

    public virtual COSArray C0 => this.c0;

    public virtual COSArray C1 => this.c1;

    public virtual float N => this.exponent;

    public override string ToString() {
        return $"FunctionType2{{C0: {JavaCompat.StringValueOf(C0)} C1: {JavaCompat.StringValueOf(C1)} N: {JavaCompat.StringValueOf(N)}}}";
    }
}
