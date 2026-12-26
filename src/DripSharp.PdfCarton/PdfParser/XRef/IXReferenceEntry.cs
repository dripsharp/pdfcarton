// Mechanically translated from: org/apache/pdfbox/pdfparser/xref/XReferenceEntry.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdfParser.XRef;

public interface IXReferenceEntry : IComparable<IXReferenceEntry> {
    public XReferenceType Type { get; }

    public COSObjectKey ReferencedKey { get; }

    public long FirstColumnValue { get; }

    public long SecondColumnValue { get; }

    public long ThirdColumnValue { get; }
}
