// Mechanically translated from: org/apache/pdfbox/text/TextPosition.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Text;

public sealed class TextPosition {
    static readonly ILogger LOG;

    static readonly IDictionary<int, string> DIACRITICS;

    /// <summary>
    /// What the glyphs of a text usually have in common: everything but the
    /// characters and places. Text extraction keeps the positions of a whole page, so
    /// their size decides how long garbage collections take.
    /// </summary>
    internal sealed class Run {
        // The text matrix without its translation.
        internal float ScaleX;

        internal float ShearY;

        internal float ShearX;

        internal float ScaleY;

        internal int Rotation;

        internal float PageWidth;

        internal float PageHeight;

        internal float MaxHeight;

        internal float WidthOfSpace;

        internal PDFont Font;

        internal float FontSize;

        internal int FontSizeInPt;

        internal float Direction;

        /// <summary>The run itself if it has these values, or a new one.</summary>
        internal static Run For(
            Run run,
            int pageRotation,
            float pageWidth,
            float pageHeight,
            Matrix textMatrix,
            float maxHeight,
            float spaceWidth,
            PDFont font,
            float fontSize,
            int fontSizeInPt
        ) {
            if (run != null
                && Same(run.ScaleX, textMatrix.ScaleX)
                && Same(run.ShearY, textMatrix.ShearY)
                && Same(run.ShearX, textMatrix.ShearX)
                && Same(run.ScaleY, textMatrix.ScaleY)
                && run.Rotation == pageRotation
                && Same(run.PageWidth, pageWidth)
                && Same(run.PageHeight, pageHeight)
                && Same(run.MaxHeight, maxHeight)
                && Same(run.WidthOfSpace, spaceWidth)
                && ReferenceEquals(run.Font, font)
                && Same(run.FontSize, fontSize)
                && run.FontSizeInPt == fontSizeInPt
            ) {
                return run;
            }
            return new Run {
                ScaleX = textMatrix.ScaleX,
                ShearY = textMatrix.ShearY,
                ShearX = textMatrix.ShearX,
                ScaleY = textMatrix.ScaleY,
                Rotation = pageRotation,
                PageWidth = pageWidth,
                PageHeight = pageHeight,
                MaxHeight = maxHeight,
                WidthOfSpace = spaceWidth,
                Font = font,
                FontSize = fontSize,
                FontSizeInPt = fontSizeInPt,
                Direction = FindDirection(
                    textMatrix.ScaleX,
                    textMatrix.ShearY,
                    textMatrix.ShearX,
                    textMatrix.ScaleY
                ),
            };
        }

        // Tells 0 from -0, unlike ==.
        static bool Same(float a, float b) {
            return a == b && (a != 0 || JavaCompat.FloatToIntBits(a) == JavaCompat.FloatToIntBits(b));
        }
    }

    // What few callers ask for, made on demand.
    sealed class Extras {
        // Callers may change the matrix they got, so it then counts instead of our own values.
        internal Matrix Matrix;

        internal int[] CharCodes;

        internal bool HasCharCodes;

        internal float[] Widths;
    }

    readonly Run run;

    Extras extras;

    string unicode = null;

    readonly float translateX;

    readonly float translateY;

    readonly float endX = default;

    readonly float endY = default;

    readonly float x = default;

    readonly float y = default;

    readonly int charCode = default;

    readonly float individualWidth = default;

    float MaxHeight => this.run.MaxHeight;

    public int Rotation => this.run.Rotation;

    public float PageHeight => this.run.PageHeight;

    public float PageWidth => this.run.PageWidth;

    public float WidthOfSpace => this.run.WidthOfSpace;

    public PDFont Font => this.run.Font;

    public float FontSize => this.run.FontSize;

    int FontSizePt => this.run.FontSizeInPt;

    public TextPosition(
        int pageRotation,
        float pageWidth,
        float pageHeight,
        Matrix textMatrix,
        float endX,
        float endY,
        float maxHeight,
        float individualWidth,
        float spaceWidth,
        string unicode,
        int[] charCodes,
        PDFont font,
        float fontSize,
        int fontSizeInPt
    )
        : this(
            Run.For(
                null,
                pageRotation,
                pageWidth,
                pageHeight,
                textMatrix,
                maxHeight,
                spaceWidth,
                font,
                fontSize,
                fontSizeInPt
            ),
            textMatrix,
            endX,
            endY,
            individualWidth,
            unicode,
            0) {
        this.extras = new Extras {
            Matrix = textMatrix,
            CharCodes = charCodes,
            HasCharCodes = true,
        };
    }

    // Copies the matrix, so the caller can use it again.
    internal TextPosition(
        Run run,
        Matrix textMatrix,
        float endX,
        float endY,
        float individualWidth,
        string unicode,
        int charCode
    ) {
        this.run = run;
        this.translateX = textMatrix.TranslateX;
        this.translateY = textMatrix.TranslateY;
        if (!textMatrix.IsAffine) {
            this.extras = new Extras { Matrix = textMatrix.Clone() };
        }
        this.endX = endX;
        this.endY = endY;
        this.individualWidth = individualWidth;
        this.unicode = unicode;
        this.charCode = charCode;
        this.x = GetXRot(Rotation);
        if (Rotation == 0 || Rotation == 180) {
            this.y = PageHeight - GetYLowerLeftRot(Rotation);
        } else {
            this.y = PageWidth - GetYLowerLeftRot(Rotation);
        }
    }

    static IDictionary<int, string> CreateDiacritics() {
        IDictionary<int, string> map = JavaCompat.NewJavaDictionary<int, string>(31);
        map[96] = "\u0300";
        map[715] = "\u0300";
        map[39] = "\u0301";
        map[697] = "\u0301";
        map[714] = "\u0301";
        map[94] = "\u0302";
        map[710] = "\u0302";
        map[126] = "\u0303";
        map[713] = "\u0304";
        map[176] = "\u030A";
        map[698] = "\u030B";
        map[711] = "\u030C";
        map[712] = "\u030D";
        map[34] = "\u030E";
        map[699] = "\u0312";
        map[700] = "\u0313";
        map[1158] = "\u0313";
        map[1370] = "\u0313";
        map[701] = "\u0314";
        map[1157] = "\u0314";
        map[1369] = "\u0314";
        map[724] = "\u031D";
        map[725] = "\u031E";
        map[726] = "\u031F";
        map[727] = "\u0320";
        map[690] = "\u0321";
        map[716] = "\u0329";
        map[695] = "\u032B";
        map[717] = "\u0331";
        map[95] = "\u0332";
        map[8270] = "\u0359";
        return map;
    }

    public string Unicode {
        get => this.unicode;
        internal set => this.unicode = value;
    }

    public string GetVisuallyOrderedUnicode() {
        var text = Unicode;
        var length = text.Length;
        if (length == 1) {
            return text;
        }
        int nextIndex;
        for (int index = 0; index < length; index = nextIndex) {
            var codePoint = JavaCompat.CodePointAt(text, index);
            nextIndex = index + JavaCompat.CharacterCharCount(codePoint);
            var directionality = DrawingHelpers.CharacterDirectionality(codePoint);
            if ((directionality == 2 || directionality == 1) && (index != 0 || nextIndex < length)) {
                return JavaCompat.Reverse(new StringBuilder(text)).ToString();
            }
        }
        return text;
    }

    public int[] CharacterCodes {
        get {
            var extras = this.extras ??= new Extras();
            if (!extras.HasCharCodes) {
                extras.CharCodes = new int[] { this.charCode };
                extras.HasCharCodes = true;
            }
            return extras.CharCodes;
        }
    }

    public Matrix TextMatrix {
        get {
            var extras = this.extras ??= new Extras();
            return extras.Matrix ??= new Matrix(
                this.run.ScaleX,
                this.run.ShearY,
                this.run.ShearX,
                this.run.ScaleY,
                this.translateX,
                this.translateY
            );
        }
    }

    float TranslateX => this.extras?.Matrix?.TranslateX ?? this.translateX;

    float TranslateY => this.extras?.Matrix?.TranslateY ?? this.translateY;

    public float Dir {
        get {
            Matrix matrix = this.extras?.Matrix;
            return matrix == null
                ? this.run.Direction
                : FindDirection(matrix.ScaleX, matrix.ShearY, matrix.ShearX, matrix.ScaleY);
        }
    }

    static float FindDirection(float d, float b, float c, float a) {
        if (a > 0 && Math.Abs(b) < d && Math.Abs(c) < a && d > 0) {
            return 0;
        }
        if (a < 0 && Math.Abs(b) < Math.Abs(d) && Math.Abs(c) < Math.Abs(a) && d < 0) {
            return 180;
        }
        if (Math.Abs(a) < Math.Abs(c) && b > 0 && c < 0 && Math.Abs(d) < b) {
            return 90;
        }
        if (Math.Abs(a) < c && b < 0 && c > 0 && Math.Abs(d) < Math.Abs(b)) {
            return 270;
        }
        return 0;
    }

    float GetXRot(float rotation) {
        if (JavaCompat.CompareFloat(rotation, 0) == 0) {
            return TranslateX;
        } else {
            if (JavaCompat.CompareFloat(rotation, 90) == 0) {
                return TranslateY;
            } else {
                if (JavaCompat.CompareFloat(rotation, 180) == 0) {
                    return PageWidth - TranslateX;
                } else {
                    if (JavaCompat.CompareFloat(rotation, 270) == 0) {
                        return PageHeight - TranslateY;
                    }
                }
            }
        }
        return 0;
    }

    public float X => this.x;

    public float XDirAdj => GetXRot(Dir);

    float GetYLowerLeftRot(float rotation) {
        if (JavaCompat.CompareFloat(rotation, 0) == 0) {
            return TranslateY;
        } else {
            if (JavaCompat.CompareFloat(rotation, 90) == 0) {
                return PageWidth - TranslateX;
            } else {
                if (JavaCompat.CompareFloat(rotation, 180) == 0) {
                    return PageHeight - TranslateY;
                } else {
                    if (JavaCompat.CompareFloat(rotation, 270) == 0) {
                        return TranslateX;
                    }
                }
            }
        }
        return 0;
    }

    public float Y => this.y;

    public float YDirAdj {
        get {
            var dir = Dir;
            if (JavaCompat.CompareFloat(dir, 0) == 0 || JavaCompat.CompareFloat(dir, 180) == 0) {
                return PageHeight - GetYLowerLeftRot(dir);
            } else {
                return PageWidth - GetYLowerLeftRot(dir);
            }
        }
    }

    float GetWidthRot(float rotation) {
        if (JavaCompat.CompareFloat(rotation, 90) == 0 || JavaCompat.CompareFloat(rotation, 270) == 0) {
            return Math.Abs(this.endY - TranslateY);
        } else {
            return Math.Abs(this.endX - TranslateX);
        }
    }

    public float Width => GetWidthRot(Rotation);

    public float WidthDirAdj => GetWidthRot(Dir);

    public float Height => MaxHeight;

    public float HeightDir => MaxHeight;

    public float FontSizeInPt => FontSizePt;

    public float XScale => this.extras?.Matrix?.ScalingFactorX
        ?? Matrix.ScalingFactor(this.run.ScaleX, this.run.ShearY);

    public float YScale => this.extras?.Matrix?.ScalingFactorY
        ?? Matrix.ScalingFactor(this.run.ScaleY, this.run.ShearX);

    public float[] IndividualWidths =>
        (this.extras ??= new Extras()).Widths ??= new float[] { this.individualWidth };

    internal int IndividualWidthCount => this.extras?.Widths?.Length ?? 1;

    public bool Contains(TextPosition tp2) {
        double thisXstart = XDirAdj;
        double thisWidth = WidthDirAdj;
        var thisXend = thisXstart + thisWidth;
        double tp2Xstart = tp2.XDirAdj;
        var tp2Xend = tp2Xstart + tp2.WidthDirAdj;
        if (tp2Xend <= thisXstart || tp2Xstart >= thisXend) {
            return false;
        }
        double thisYstart = YDirAdj;
        double tp2Ystart = tp2.YDirAdj;
        if (tp2Ystart + tp2.HeightDir < thisYstart || tp2Ystart > thisYstart + HeightDir) {
            return false;
        } else {
            if (tp2Xstart > thisXstart && tp2Xend > thisXend) {
                var overlap = thisXend - tp2Xstart;
                var overlapPercent = overlap / thisWidth;
                return overlapPercent > 0.15D;
            } else {
                if (tp2Xstart < thisXstart && tp2Xend < thisXend) {
                    var overlap = tp2Xend - thisXstart;
                    var overlapPercent = overlap / thisWidth;
                    return overlapPercent > 0.15D;
                }
            }
        }
        return true;
    }

    public bool CompletelyContains(TextPosition tp2) {
        var thisLeft = XDirAdj;
        var thisWidth = WidthDirAdj;
        var thisRight = thisLeft + thisWidth;
        var tp2Left = tp2.XDirAdj;
        var tp2Width = tp2.WidthDirAdj;
        var tp2Right = tp2Left + tp2Width;
        if (thisLeft > tp2Left || tp2Right > thisRight) {
            return false;
        }
        var thisTop = YDirAdj;
        var thisHeight = HeightDir;
        var thisBottom = thisTop + thisHeight;
        var tp2Top = tp2.YDirAdj;
        var tp2Height = tp2.HeightDir;
        var tp2Bottom = tp2Top + tp2Height;
        if (thisTop > tp2Top || tp2Bottom > thisBottom) {
            return false;
        }
        return true;
    }

    public void MergeDiacritic(TextPosition diacritic) {
        if (diacritic.Unicode.Length > 1) {
            return;
        }
        var diacXStart = diacritic.XDirAdj;
        var diacXEnd = diacXStart + diacritic.IndividualWidths[0];
        var currCharXStart = XDirAdj;
        var strLen = this.unicode.Length;
        bool wasAdded = false;
        for (int i = 0; i < strLen && !wasAdded; i++) {
            if (i >= IndividualWidths.Length) {
                LOG.LogInformation(
                    "diacritic {Unicode} on ligature {Unicode2} is not supported yet and is ignored (PDFBOX-2831)",
                    diacritic.Unicode,
                    this.unicode
                );
                break;
            }
            var currCharXEnd = currCharXStart + IndividualWidths[i];
            if (diacXStart < currCharXStart && diacXEnd <= currCharXEnd) {
                if (i == 0) {
                    InsertDiacritic(i, diacritic);
                } else {
                    var distanceOverlapping1 = diacXEnd - currCharXStart;
                    var percentage1 = distanceOverlapping1 / IndividualWidths[i];
                    var distanceOverlapping2 = currCharXStart - diacXStart;
                    var percentage2 = distanceOverlapping2 / IndividualWidths[i - 1];
                    if (percentage1 >= percentage2) {
                        InsertDiacritic(i, diacritic);
                    } else {
                        InsertDiacritic(i - 1, diacritic);
                    }
                }
                wasAdded = true;
            } else {
                if (diacXStart < currCharXStart) {
                    InsertDiacritic(i, diacritic);
                    wasAdded = true;
                } else {
                    if (diacXEnd <= currCharXEnd) {
                        InsertDiacritic(i, diacritic);
                        wasAdded = true;
                    } else {
                        if (i == strLen - 1) {
                            InsertDiacritic(i, diacritic);
                            wasAdded = true;
                        }
                    }
                }
            }
            currCharXStart += IndividualWidths[i];
        }
    }

    void InsertDiacritic(int i, TextPosition diacritic) {
        var sb = new StringBuilder();
        sb.Append(this.unicode, 0, i - 0);
        var widths2 = new float[(IndividualWidths.Length + 1)];
        JavaCompat.ArrayCopy(IndividualWidths, 0, widths2, 0, i);
        widths2[i] = IndividualWidths[i];
        widths2[i + 1] = 0;
        JavaCompat.ArrayCopy(
            IndividualWidths,
            i + 1,
            widths2,
            i + 2,
            IndividualWidths.Length - i - 1
        );
        sb.Append(this.unicode[i]);
        if (i < this.unicode.Length - 1 && char.IsSurrogatePair(this.unicode[i], this.unicode[i + 1])) {
            sb.Append(this.unicode[i + 1]);
            i++;
        }
        sb.Append(CombineDiacritic(diacritic.Unicode));
        sb.Append(this.unicode.Substring(i + 1));
        this.unicode = sb.ToString();
        this.extras.Widths = widths2;
    }

    string CombineDiacritic(string str) {
        var codePoint = JavaCompat.CodePointAt(str, 0);
        if (DIACRITICS.ContainsKey(codePoint)) {
            return JavaCompat.MapGet(DIACRITICS, codePoint);
        } else {
            return JavaCompat.StringTrim(CompatibilityCharacters.Normalize(str));
        }
    }

    public bool IsDiacritic {
        get {
            var text = Unicode;
            if (text.Length != 1) {
                return false;
            }
            if ("\u30FC" == text) {
                return false;
            }
            var type = JavaCompat.CharacterType(text[0]);
            return type == 6 || type == 27 || type == 4;
        }
    }

    public override string ToString() {
        return Unicode;
    }

    public float EndX => this.endX;

    public float EndY => this.endY;

    public override bool Equals(object o) {
        if (this == o) {
            return true;
        }
        if (o is not TextPosition) {
            return false;
        }
        var that = (TextPosition)o;
        if (JavaCompat.CompareFloat(that.endX, this.endX) != 0) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.endY, this.endY) != 0) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.MaxHeight, MaxHeight) != 0) {
            return false;
        }
        if (Rotation != that.Rotation) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.x, this.x) != 0) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.y, this.y) != 0) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.PageHeight, PageHeight) != 0) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.PageWidth, PageWidth) != 0) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.WidthOfSpace, WidthOfSpace) != 0) {
            return false;
        }
        if (JavaCompat.CompareFloat(that.FontSize, FontSize) != 0) {
            return false;
        }
        if (FontSizePt != that.FontSizePt) {
            return false;
        }
        if (!TextMatrix.Equals(that.TextMatrix)) {
            return false;
        }
        if (!JavaCompat.ArrayEquals(CharacterCodes, that.CharacterCodes)) {
            return false;
        }
        return object.Equals(Font, that.Font);
    }

    public override int GetHashCode() {
        var result = TextMatrix.GetHashCode();
        result = 31 * result + JavaCompat.FloatToIntBits(this.endX);
        result = 31 * result + JavaCompat.FloatToIntBits(this.endY);
        result = 31 * result + JavaCompat.FloatToIntBits(MaxHeight);
        result = 31 * result + Rotation;
        result = 31 * result + JavaCompat.FloatToIntBits(this.x);
        result = 31 * result + JavaCompat.FloatToIntBits(this.y);
        result = 31 * result + JavaCompat.FloatToIntBits(PageHeight);
        result = 31 * result + JavaCompat.FloatToIntBits(PageWidth);
        result = 31 * result + JavaCompat.FloatToIntBits(WidthOfSpace);
        result = 31 * result + JavaCompat.ArrayHash(CharacterCodes);
        result = 31 * result + (Font != null ? Font.GetHashCode() : 0);
        result = 31 * result + JavaCompat.FloatToIntBits(FontSize);
        result = 31 * result + FontSizePt;
        return result;
    }

    static TextPosition() {
        LOG = PdfCartonLogger.For(typeof(TextPosition));
        DIACRITICS = CreateDiacritics();
    }
}
