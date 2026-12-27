// Mechanically translated from: org/apache/pdfbox/contentstream/operator/state/EmptyGraphicsStackException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;

namespace DripSharp.PdfCarton.ContentStream.Operators.State;

public sealed class EmptyGraphicsStackException : IOException {
    internal const long serialVersionUID = 1L;

    internal EmptyGraphicsStackException()
        : base("Cannot execute restore, the graphics stack is empty") { }
}
