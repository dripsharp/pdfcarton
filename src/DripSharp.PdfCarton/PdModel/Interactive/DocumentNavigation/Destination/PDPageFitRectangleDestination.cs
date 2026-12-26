// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/destination/PDPageFitRectangleDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

public class PDPageFitRectangleDestination : PDPageDestination {
    protected internal const string Type = "FitR";

    public PDPageFitRectangleDestination() {
        base.Array.GrowToSize(6);
        base.Array.SetName(1, Type);
    }

    public PDPageFitRectangleDestination(COSArray arr) : base(arr) { }

    public virtual int Left {
        get => base.Array.GetInt(2);
        set {
            base.Array.GrowToSize(6);
            if (value == -1) {
                base.Array.Set(2, (COSBase)null);
            } else {
                base.Array.SetInt(2, value);
            }
        }
    }

    public virtual int Bottom {
        get => base.Array.GetInt(3);
        set {
            base.Array.GrowToSize(6);
            if (value == -1) {
                base.Array.Set(3, (COSBase)null);
            } else {
                base.Array.SetInt(3, value);
            }
        }
    }

    public virtual int Right {
        get => base.Array.GetInt(4);
        set {
            base.Array.GrowToSize(6);
            if (value == -1) {
                base.Array.Set(4, (COSBase)null);
            } else {
                base.Array.SetInt(4, value);
            }
        }
    }

    public virtual int Top {
        get => base.Array.GetInt(5);
        set {
            base.Array.GrowToSize(6);
            if (value == -1) {
                base.Array.Set(5, (COSBase)null);
            } else {
                base.Array.SetInt(5, value);
            }
        }
    }
}
