// Mechanically translated from: org/apache/pdfbox/pdmodel/font/CIDSystemInfo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class CIDSystemInfo {
    readonly string registry = null;

    readonly string ordering = null;

    readonly int supplement = default;

    public CIDSystemInfo(string registry, string ordering, int supplement) {
        this.registry = registry;
        this.ordering = ordering;
        this.supplement = supplement;
    }

    public string Registry => this.registry;

    public string Ordering => this.ordering;

    public int Supplement => this.supplement;

    public override string ToString() {
        return $"{Registry}-{Ordering}-{Supplement}";
    }
}
