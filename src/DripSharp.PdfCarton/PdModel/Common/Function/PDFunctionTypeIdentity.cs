// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/PDFunctionTypeIdentity.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common.Function;

public class PDFunctionTypeIdentity : PDFunction {
    public PDFunctionTypeIdentity(COSBase function) : base((COSBase)null) { }

    public override int FunctionType {
        get { throw new NotSupportedException(); }
    }

    public override float[] Eval(float[] input) {
        return input;
    }

    public override COSArray RangeValues => null;

    public override string ToString() {
        return "FunctionTypeIdentity";
    }
}
