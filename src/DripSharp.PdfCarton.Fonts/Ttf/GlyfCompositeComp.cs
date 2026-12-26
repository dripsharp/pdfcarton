// Mechanically translated from: org/apache/fontbox/ttf/GlyfCompositeComp.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyfCompositeComp {
    protected internal const short Arg1And2AreWords = (short)1;

    protected internal const short ArgsAreXyValues = (short)2;

    protected internal const short RoundXyToGrid = (short)4;

    protected internal const short WeHaveAScale = (short)8;

    protected internal const short MoreComponents = (short)32;

    protected internal const short WeHaveAnXAndYScale = (short)64;

    protected internal const short WeHaveATwoByTwo = (short)128;

    protected internal const short WeHaveInstructions = (short)256;

    protected internal const short UseMyMetrics = (short)512;

    int firstIndex = default;

    int firstContour = default;

    readonly short argument1 = default;

    readonly short argument2 = default;

    readonly short flags = default;

    readonly int glyphIndex = default;

    double xscale = 1.0D;

    double yscale = 1.0D;

    double scale01 = 0.0D;

    double scale10 = 0.0D;

    int xtranslate = 0;

    int ytranslate = 0;

    int point1 = 0;

    int point2 = 0;

    internal GlyfCompositeComp(TTFDataStream bais) {
        this.flags = bais.ReadSignedShort();
        this.glyphIndex = bais.ReadUnsignedShort();
        if ((this.flags & Arg1And2AreWords) != 0) {
            this.argument1 = bais.ReadSignedShort();
            this.argument2 = bais.ReadSignedShort();
        } else {
            this.argument1 = (short)bais.ReadSignedByte();
            this.argument2 = (short)bais.ReadSignedByte();
        }
        if ((this.flags & ArgsAreXyValues) != 0) {
            this.xtranslate = this.argument1;
            this.ytranslate = this.argument2;
        } else {
            this.point1 = this.argument1;
            this.point2 = this.argument2;
        }
        if ((this.flags & WeHaveAScale) != 0) {
            int i = bais.ReadSignedShort();
            this.xscale = this.yscale = i / (double)16384;
        } else {
            if ((this.flags & WeHaveAnXAndYScale) != 0) {
                var i = bais.ReadSignedShort();
                this.xscale = i / (double)16384;
                i = bais.ReadSignedShort();
                this.yscale = i / (double)16384;
            } else {
                if ((this.flags & WeHaveATwoByTwo) != 0) {
                    int i = bais.ReadSignedShort();
                    this.xscale = i / (double)16384;
                    i = bais.ReadSignedShort();
                    this.scale01 = i / (double)16384;
                    i = bais.ReadSignedShort();
                    this.scale10 = i / (double)16384;
                    i = bais.ReadSignedShort();
                    this.yscale = i / (double)16384;
                }
            }
        }
    }

    public virtual int FirstIndex {
        get => this.firstIndex;
        protected internal set => this.firstIndex = value;
    }

    public virtual int FirstContour {
        get => this.firstContour;
        protected internal set => this.firstContour = value;
    }

    public virtual short Argument1 => this.argument1;

    public virtual short Argument2 => this.argument2;

    public virtual short Flags => this.flags;

    public virtual int GlyphIndex => this.glyphIndex;

    public virtual double Scale01 => this.scale01;

    public virtual double Scale10 => this.scale10;

    public virtual double XScale => this.xscale;

    public virtual double YScale => this.yscale;

    public virtual int XTranslate => this.xtranslate;

    public virtual int YTranslate => this.ytranslate;

    public virtual int ScaleX(int x, int y) {
        return JavaCompat.MathRoundFloat((float)(x * this.xscale + y * this.scale10));
    }

    public virtual int ScaleY(int x, int y) {
        return JavaCompat.MathRoundFloat((float)(x * this.scale01 + y * this.yscale));
    }
}
