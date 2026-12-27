// Mechanically translated from: org/apache/pdfbox/contentstream/operator/OperatorProcessor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.ContentStream.Operators;

public abstract class OperatorProcessor {
    readonly PDFStreamEngine context = null;

    protected internal OperatorProcessor(PDFStreamEngine context) {
        this.context = context;
    }

    protected internal PDFStreamEngine Context => this.context;

    public abstract void Process(Operator @operator, IList<COSBase> operands);

    public abstract string Name { get; }

    public virtual bool CheckArrayTypesClass(IList<COSBase> operands, Type clazz) {
        return JavaCompat.AllValues(
            JavaCompat.Stream(operands),
            (value0) => clazz.IsInstanceOfType(value0)
        );
    }
}
