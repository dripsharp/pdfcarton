// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDRectangle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDRectangle : ICOSObjectable {
    const float POINTS_PER_INCH = 72;

    static readonly float POINTS_PER_MM;

    public static readonly PDRectangle Letter;

    public static readonly PDRectangle Tabloid;

    public static readonly PDRectangle Legal;

    public static readonly PDRectangle A0;

    public static readonly PDRectangle A1;

    public static readonly PDRectangle A2;

    public static readonly PDRectangle A3;

    public static readonly PDRectangle A4;

    public static readonly PDRectangle A5;

    public static readonly PDRectangle A6;

    readonly COSArray rectArray = null;

    public PDRectangle() : this(0.0F, 0.0F, 0.0F, 0.0F) { }

    public PDRectangle(float width, float height) : this(0.0F, 0.0F, width, height) { }

    public PDRectangle(float x, float y, float width, float height) {
        this.rectArray = new COSArray();
        this.rectArray.Add(new COSFloat(x));
        this.rectArray.Add(new COSFloat(y));
        this.rectArray.Add(new COSFloat(x + width));
        this.rectArray.Add(new COSFloat(y + height));
    }

    public PDRectangle(BoundingBox box) {
        this.rectArray = new COSArray();
        this.rectArray.Add(new COSFloat(box.LowerLeftX));
        this.rectArray.Add(new COSFloat(box.LowerLeftY));
        this.rectArray.Add(new COSFloat(box.UpperRightX));
        this.rectArray.Add(new COSFloat(box.UpperRightY));
    }

    public PDRectangle(COSArray array) {
        var values = JavaCompat.CopyOf(array.ToFloatArray(), 4);
        for (int i = 0; i < values.Length; i++) {
            if (Math.Abs(values[i]) > int.MaxValue) {
                values[i] = values[i] > 0 ? int.MaxValue : unchecked(-int.MaxValue);
            }
        }
        this.rectArray = new COSArray();
        this.rectArray.Add(new COSFloat(Math.Min(values[0], values[2])));
        this.rectArray.Add(new COSFloat(Math.Min(values[1], values[3])));
        this.rectArray.Add(new COSFloat(Math.Max(values[0], values[2])));
        this.rectArray.Add(new COSFloat(Math.Max(values[1], values[3])));
    }

    public virtual bool Contains(float x, float y) {
        var llx = LowerLeftX;
        var urx = UpperRightX;
        var lly = LowerLeftY;
        var ury = UpperRightY;
        return x >= llx && x <= urx && y >= lly && y <= ury;
    }

    public virtual PDRectangle CreateRetranslatedRectangle() {
        var retval = new PDRectangle();
        retval.UpperRightX = Width;
        retval.UpperRightY = Height;
        return retval;
    }

    public virtual COSArray COSArray => this.rectArray;

    public virtual float LowerLeftX {
        get => ((COSNumber)this.rectArray.Get(0)).FloatValue;
        set => this.rectArray.Set(0, new COSFloat(value));
    }

    public virtual float LowerLeftY {
        get => ((COSNumber)this.rectArray.Get(1)).FloatValue;
        set => this.rectArray.Set(1, new COSFloat(value));
    }

    public virtual float UpperRightX {
        get => ((COSNumber)this.rectArray.Get(2)).FloatValue;
        set => this.rectArray.Set(2, new COSFloat(value));
    }

    public virtual float UpperRightY {
        get => ((COSNumber)this.rectArray.Get(3)).FloatValue;
        set => this.rectArray.Set(3, new COSFloat(value));
    }

    public virtual float Width => UpperRightX - LowerLeftX;

    public virtual float Height => UpperRightY - LowerLeftY;

    public virtual Path2D Transform(Matrix matrix) {
        var x1 = LowerLeftX;
        var y1 = LowerLeftY;
        var x2 = UpperRightX;
        var y2 = UpperRightY;
        var p0 = matrix.TransformPoint(x1, y1);
        var p1 = matrix.TransformPoint(x2, y1);
        var p2 = matrix.TransformPoint(x2, y2);
        var p3 = matrix.TransformPoint(x1, y2);
        var path = PathHelpers.CreatePath();
        PathHelpers.MoveTo(path, p0.X, p0.Y);
        PathHelpers.LineTo(path, p1.X, p1.Y);
        PathHelpers.LineTo(path, p2.X, p2.Y);
        PathHelpers.LineTo(path, p3.X, p3.Y);
        PathHelpers.Close(path);
        return path;
    }

    public virtual COSBase COSObject => this.rectArray;

    public virtual Path2D ToGeneralPath() {
        var x1 = LowerLeftX;
        var y1 = LowerLeftY;
        var x2 = UpperRightX;
        var y2 = UpperRightY;
        var path = PathHelpers.CreatePath();
        PathHelpers.MoveTo(path, x1, y1);
        PathHelpers.LineTo(path, x2, y1);
        PathHelpers.LineTo(path, x2, y2);
        PathHelpers.LineTo(path, x1, y2);
        PathHelpers.Close(path);
        return path;
    }

    public override string ToString() {
        return $"[{JavaCompat.StringValueOf(LowerLeftX)},{JavaCompat.StringValueOf(LowerLeftY)},{JavaCompat.StringValueOf(UpperRightX)},{JavaCompat.StringValueOf(UpperRightY)}]";
    }

    static PDRectangle() {
        POINTS_PER_MM = 1 / (10 * 2.54F) * POINTS_PER_INCH;
        Letter = new PDImmutableRectangle(8.5F * POINTS_PER_INCH, 11.0F * POINTS_PER_INCH);
        Tabloid = new PDImmutableRectangle(11.0F * POINTS_PER_INCH, 17.0F * POINTS_PER_INCH);
        Legal = new PDImmutableRectangle(8.5F * POINTS_PER_INCH, 14.0F * POINTS_PER_INCH);
        A0 = new PDImmutableRectangle(841 * POINTS_PER_MM, 1189 * POINTS_PER_MM);
        A1 = new PDImmutableRectangle(594 * POINTS_PER_MM, 841 * POINTS_PER_MM);
        A2 = new PDImmutableRectangle(420 * POINTS_PER_MM, 594 * POINTS_PER_MM);
        A3 = new PDImmutableRectangle(297 * POINTS_PER_MM, 420 * POINTS_PER_MM);
        A4 = new PDImmutableRectangle(210 * POINTS_PER_MM, 297 * POINTS_PER_MM);
        A5 = new PDImmutableRectangle(148 * POINTS_PER_MM, 210 * POINTS_PER_MM);
        A6 = new PDImmutableRectangle(105 * POINTS_PER_MM, 148 * POINTS_PER_MM);
    }
}
