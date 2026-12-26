// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/destination/PDPageXYZDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

public class PDPageXYZDestination : PDPageDestination {
    protected internal const string Type = "XYZ";

    public PDPageXYZDestination() {
        base.Array.GrowToSize(5);
        base.Array.SetName(1, Type);
    }

    public PDPageXYZDestination(COSArray arr) : base(arr) { }

    public virtual int Left {
        get => base.Array.GetInt(2);
        set {
            base.Array.GrowToSize(5);
            if (value == -1) {
                base.Array.Set(2, (COSBase)null);
            } else {
                base.Array.SetInt(2, value);
            }
        }
    }

    public virtual int Top {
        get => base.Array.GetInt(3);
        set {
            base.Array.GrowToSize(5);
            if (value == -1) {
                base.Array.Set(3, (COSBase)null);
            } else {
                base.Array.SetInt(3, value);
            }
        }
    }

    public virtual float Zoom {
        get {
            var obj = base.Array.GetObject(4);
            if (obj is COSNumber) {
                return ((COSNumber)obj).FloatValue;
            }
            return -1;
        }
        set {
            base.Array.GrowToSize(5);
            if (JavaCompat.CompareFloat(value, -1) == 0) {
                base.Array.Set(4, (COSBase)null);
            } else {
                base.Array.Set(4, new COSFloat(value));
            }
        }
    }
}
