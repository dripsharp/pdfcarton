// Mechanically translated from: org/apache/fontbox/ttf/GlyfDescript.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public abstract class GlyfDescript : IGlyphDescription {
    public const byte OnCurve = (byte)1;

    public const byte XShortVector = (byte)2;

    public const byte YShortVector = (byte)4;

    public const byte Repeat = (byte)8;

    public const byte XDual = (byte)16;

    public const byte YDual = (byte)32;

    int[] instructions = null;

    readonly int contourCount = default;

    internal GlyfDescript(short numberOfContours) {
        this.contourCount = numberOfContours;
    }

    public virtual void Resolve() { }

    public virtual int ContourCount => this.contourCount;

    public virtual int[] Instructions => this.instructions;

    internal virtual void ReadInstructions(TTFDataStream bais, int count) {
        this.instructions = bais.ReadUnsignedByteArray(count);
    }

    public abstract int GetEndPtOfContours(int i);

    public abstract byte GetFlags(int i);

    public abstract int PointCount { get; }

    public abstract short GetXCoordinate(int i);

    public abstract short GetYCoordinate(int i);

    public abstract bool IsComposite { get; }
}
