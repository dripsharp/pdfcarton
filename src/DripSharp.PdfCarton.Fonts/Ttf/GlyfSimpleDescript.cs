// Mechanically translated from: org/apache/fontbox/ttf/GlyfSimpleDescript.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyfSimpleDescript : GlyfDescript {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GlyfSimpleDescript));

    int[] endPtsOfContours = null;

    byte[] flags = null;

    short[] xCoordinates = null;

    short[] yCoordinates = null;

    readonly int pointCount = default;

    internal GlyfSimpleDescript() : base((short)0) {
        this.pointCount = 0;
    }

    internal GlyfSimpleDescript(short numberOfContours, TTFDataStream bais, short x0)
        : base(numberOfContours) {
        if (numberOfContours == 0) {
            this.pointCount = 0;
            return;
        }
        this.endPtsOfContours = bais.ReadUnsignedShortArray(numberOfContours);
        var lastEndPt = this.endPtsOfContours[numberOfContours - 1];
        if (numberOfContours == 1 && lastEndPt == 65535) {
            this.pointCount = 0;
            return;
        }
        this.pointCount = lastEndPt + 1;
        this.flags = new byte[this.pointCount];
        this.xCoordinates = new short[this.pointCount];
        this.yCoordinates = new short[this.pointCount];
        var instructionCount = bais.ReadUnsignedShort();
        ReadInstructions(bais, instructionCount);
        ReadFlags(this.pointCount, bais);
        ReadCoords(this.pointCount, bais, x0);
    }

    public override int GetEndPtOfContours(int i) {
        return this.endPtsOfContours[i];
    }

    public override byte GetFlags(int i) {
        return this.flags[i];
    }

    public override short GetXCoordinate(int i) {
        return this.xCoordinates[i];
    }

    public override short GetYCoordinate(int i) {
        return this.yCoordinates[i];
    }

    public override bool IsComposite => false;

    public override int PointCount => this.pointCount;

    void ReadCoords(int count, TTFDataStream bais, short x0) {
        var x = x0;
        short y = (short)0;
        for (int i = 0; i < count; i++) {
            if ((this.flags[i] & GlyfDescript.XDual) != 0) {
                if ((this.flags[i] & GlyfDescript.XShortVector) != 0) {
                    JavaCompat.CompoundAssign(
                        ref x,
                        __dripsharpValue_163_21_0 =>
                            (short)(__dripsharpValue_163_21_0 + (short)bais.ReadUnsignedByte())
                    );
                }
            } else {
                if ((this.flags[i] & GlyfDescript.XShortVector) != 0) {
                    JavaCompat.CompoundAssign(
                        ref x,
                        __dripsharpValue_170_21_0 =>
                            (short)(__dripsharpValue_170_21_0 - (short)bais.ReadUnsignedByte())
                    );
                } else {
                    JavaCompat.CompoundAssign(
                        ref x,
                        __dripsharpValue_174_21_0 =>
                            (short)(__dripsharpValue_174_21_0 + bais.ReadSignedShort())
                    );
                }
            }
            this.xCoordinates[i] = x;
        }
        for (int i = 0; i < count; i++) {
            if ((this.flags[i] & GlyfDescript.YDual) != 0) {
                if ((this.flags[i] & GlyfDescript.YShortVector) != 0) {
                    JavaCompat.CompoundAssign(
                        ref y,
                        __dripsharpValue_186_21_0 =>
                            (short)(__dripsharpValue_186_21_0 + (short)bais.ReadUnsignedByte())
                    );
                }
            } else {
                if ((this.flags[i] & GlyfDescript.YShortVector) != 0) {
                    JavaCompat.CompoundAssign(
                        ref y,
                        __dripsharpValue_193_21_0 =>
                            (short)(__dripsharpValue_193_21_0 - (short)bais.ReadUnsignedByte())
                    );
                } else {
                    JavaCompat.CompoundAssign(
                        ref y,
                        __dripsharpValue_197_21_0 =>
                            (short)(__dripsharpValue_197_21_0 + bais.ReadSignedShort())
                    );
                }
            }
            this.yCoordinates[i] = y;
        }
    }

    void ReadFlags(int flagCount, TTFDataStream bais) {
        for (int index = 0; index < flagCount; index++) {
            this.flags[index] = (byte)bais.ReadUnsignedByte();
            if ((this.flags[index] & GlyfDescript.Repeat) != 0) {
                var repeats = bais.ReadUnsignedByte();
                for (int i = 1; i <= repeats; i++) {
                    if (index + i >= this.flags.Length) {
                        throw new IOException($"repeat count ({repeats}) higher than remaining space");
                    }
                    this.flags[index + i] = this.flags[index];
                }
                index += repeats;
            }
        }
    }
}
