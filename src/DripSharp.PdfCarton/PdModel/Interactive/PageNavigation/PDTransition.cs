// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDTransition.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

/// <summary>
/// How a page appears in a presentation. Entries that are missing or unknown read as the default of
/// the PDF specification.
/// </summary>
public sealed class PDTransition : PDDictionaryWrapper {
    public PDTransition() : this(PDTransitionStyle.R) { }

    public PDTransition(PDTransitionStyle style) : base() {
        COSObject.SetName(COSName.Type, COSName.Trans.Value);
        COSObject.SetName(COSName.S, style.ToString());
    }

    public PDTransition(COSDictionary dictionary) : base(dictionary) { }

    public PDTransitionStyle Style {
        get => Get(COSName.S, PDTransitionStyle.R);
        set => COSObject.SetName(COSName.S, value.ToString());
    }

    public PDTransitionDimension Dimension {
        get => Get(COSName.Dm, PDTransitionDimension.H);
        set => COSObject.SetName(COSName.Dm, value.ToString());
    }

    public PDTransitionMotion Motion {
        get => Get(COSName.M, PDTransitionMotion.I);
        set => COSObject.SetName(COSName.M, value.ToString());
    }

    public PDTransitionDirection Direction {
        get => COSObject.GetDictionaryObject(COSName.Di) switch {
            COSNumber angle
                when angle.IntValue >= 0
                    && Enum.IsDefined(typeof(PDTransitionDirection), angle.IntValue) =>
                (PDTransitionDirection)angle.IntValue,
            COSName name when name.Equals(COSName.None) => PDTransitionDirection.None,
            _ => PDTransitionDirection.LeftToRight,
        };
        set => COSObject.SetItem(
            COSName.Di,
            value == PDTransitionDirection.None ? COSName.None : COSInteger.Get((int)value)
        );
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

    T Get<T>(COSName key, T defaultValue)
        where T : struct, Enum =>
        EnumNames.TryParse(COSObject.GetNameAsString(key), out T value) ? value : defaultValue;
}
