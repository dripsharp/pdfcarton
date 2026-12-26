// Mechanically translated from: org/apache/pdfbox/preflight/exception/MissingValidationProcessException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Preflight.Exceptions;

public class MissingValidationProcessException : ValidationException {
    readonly string processName = null;

    public MissingValidationProcessException(string process)
        : base($"{process} is missing, validation can't be done") {
        this.processName = process;
    }

    public virtual string ProcessName => this.processName;
}
