// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/RenderingMode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public sealed class RenderingMode {
    [JavaEnumName("FILL")]
    [JavaEnumOrdinal(0)]
    public static readonly RenderingMode Fill = new RenderingMode(0);

    [JavaEnumName("STROKE")]
    [JavaEnumOrdinal(1)]
    public static readonly RenderingMode Stroke = new RenderingMode(1);

    [JavaEnumName("FILL_STROKE")]
    [JavaEnumOrdinal(2)]
    public static readonly RenderingMode FillStroke = new RenderingMode(2);

    [JavaEnumName("NEITHER")]
    [JavaEnumOrdinal(3)]
    public static readonly RenderingMode Neither = new RenderingMode(3);

    [JavaEnumName("FILL_CLIP")]
    [JavaEnumOrdinal(4)]
    public static readonly RenderingMode FillClip = new RenderingMode(4);

    [JavaEnumName("STROKE_CLIP")]
    [JavaEnumOrdinal(5)]
    public static readonly RenderingMode StrokeClip = new RenderingMode(5);

    [JavaEnumName("FILL_STROKE_CLIP")]
    [JavaEnumOrdinal(6)]
    public static readonly RenderingMode FillStrokeClip = new RenderingMode(6);

    [JavaEnumName("NEITHER_CLIP")]
    [JavaEnumOrdinal(7)]
    public static readonly RenderingMode NeitherClip = new RenderingMode(7);

    static readonly RenderingMode[] VALUES = Values();

    public static RenderingMode FromInt(int value) {
        return VALUES[value];
    }

    readonly int value = default;

    RenderingMode(int value) {
        this.value = value;
    }

    public int IntValue => this.value;

    public bool IsFill => this == Fill || this == FillStroke || this == FillClip || this == FillStrokeClip;

    public bool IsStroke =>
        this == Stroke || this == FillStroke || this == StrokeClip || this == FillStrokeClip;

    public bool IsClip =>
        this == FillClip || this == StrokeClip || this == FillStrokeClip || this == NeitherClip;

    public static RenderingMode[] Values() => JavaCompat.EnumValues<RenderingMode>();

    public static RenderingMode ValueOf(string name) => JavaCompat.EnumValueOf<RenderingMode>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
