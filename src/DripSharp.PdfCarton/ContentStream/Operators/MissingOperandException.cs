// Mechanically translated from: org/apache/pdfbox/contentstream/operator/MissingOperandException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.ContentStream.Operators;

public sealed class MissingOperandException : IOException {
    public MissingOperandException(Operator @operator, IList<COSBase> operands)
        : base(
            $"Operator {@operator.Name} has too few operands: {JavaCompat.StringValueOf(operands)}") { }
}
