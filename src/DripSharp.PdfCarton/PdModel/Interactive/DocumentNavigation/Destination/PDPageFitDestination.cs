// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/destination/PDPageFitDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

public class PDPageFitDestination : PDPageDestination {
    protected internal const string Type = "Fit";

    protected internal const string TypeBounded = "FitB";

    public PDPageFitDestination() {
        base.Array.GrowToSize(2);
        base.Array.SetName(1, Type);
    }

    public PDPageFitDestination(COSArray arr) : base(arr) { }

    public virtual bool FitBoundingBox {
        get => TypeBounded == base.Array.GetName(1);
        set {
            base.Array.GrowToSize(2);
            if (value) {
                base.Array.SetName(1, TypeBounded);
            } else {
                base.Array.SetName(1, Type);
            }
        }
    }
}
