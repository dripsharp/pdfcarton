// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/destination/PDPageFitHeightDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

public class PDPageFitHeightDestination : PDPageDestination {
    protected internal const string Type = "FitV";

    protected internal const string TypeBounded = "FitBV";

    public PDPageFitHeightDestination() {
        base.Array.GrowToSize(3);
        base.Array.SetName(1, Type);
    }

    public PDPageFitHeightDestination(COSArray arr) : base(arr) { }

    public virtual int Left {
        get => base.Array.GetInt(2);
        set {
            base.Array.GrowToSize(3);
            if (value == -1) {
                base.Array.Set(2, (COSBase)null);
            } else {
                base.Array.SetInt(2, value);
            }
        }
    }

    public virtual bool FitBoundingBox {
        get => TypeBounded == base.Array.GetName(1);
        set {
            base.Array.GrowToSize(3);
            if (value) {
                base.Array.SetName(1, TypeBounded);
            } else {
                base.Array.SetName(1, Type);
            }
        }
    }
}
