// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDTransition.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public sealed class PDTransition : PDDictionaryWrapper {
    public PDTransition() : this(PDTransitionStyle.R) { }

    public PDTransition(PDTransitionStyle style) : base() {
        COSObject.SetName(COSName.Type, COSName.Trans.Value);
        COSObject.SetName(COSName.S, JavaCompat.EnumName(style));
    }

    public PDTransition(COSDictionary dictionary) : base(dictionary) { }

    public string Style =>
        COSObject.GetNameAsString(COSName.S, JavaCompat.EnumName(PDTransitionStyle.R));

    public string Dimension =>
        COSObject.GetNameAsString(COSName.Dm, JavaCompat.EnumName(PDTransitionDimension.H));

    public void SetDimension(PDTransitionDimension dimension) {
        COSObject.SetName(COSName.Dm, JavaCompat.EnumName(dimension));
    }

    public string Motion =>
        COSObject.GetNameAsString(COSName.M, JavaCompat.EnumName(PDTransitionMotion.I));

    public void SetMotion(PDTransitionMotion motion) {
        COSObject.SetName(COSName.M, JavaCompat.EnumName(motion));
    }

    public COSBase Direction {
        get {
            var item = COSObject.GetItem(COSName.Di);
            if (item == null) {
                return COSInteger.Zero;
            }
            return item;
        }
    }

    public void SetDirection(PDTransitionDirection direction) {
        COSObject.SetItem(COSName.Di, direction.COSBase);
    }

    public float Duration {
        get => COSObject.GetFloat(COSName.D, 1);
        set => COSObject.SetItem(COSName.D, new COSFloat(value));
    }

    public float FlyScale {
        get => COSObject.GetFloat(COSName.Ss, 1);
        set => COSObject.SetItem(COSName.Ss, new COSFloat(value));
    }

    public bool IsFlyAreaOpaque {
        get => COSObject.GetBoolean(COSName.B, false);
        set => COSObject.SetItem(COSName.B, COSBoolean.GetBoolean(value));
    }
}
