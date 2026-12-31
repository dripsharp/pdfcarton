// Mechanically translated from: org/apache/fontbox/cff/Type1CharString.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Encodings;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class Type1CharString {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Type1CharString));

    // Glyphs that add the next one twice double the path at every level. The commands of
    // a glyph are not limited by this but by the parsers: Type1CharStringParser.MaxSteps.
    internal const int MaxSeacSegments = 1 << 16;

    readonly IType1CharStringReader font = null;

    // One for all glyphs of a font. Drawing a glyph can draw others of the same font, so
    // with one for each glyph, two threads could wait for each other.
    readonly object renderLock = null;

    readonly string fontName = null;

    readonly string glyphName = null;

    Path2D path = null;

    int width = 0;

    Point2D leftSideBearing = null;

    Point2D current = null;

    bool isFlex = false;

    readonly IList<Point2D> flexPoints = new List<Point2D>();

    readonly IList<object> type1Sequence = new List<object>();

    int commandCount = 0;

    bool isRendering = false;

    bool hasSeac = false;

    public Type1CharString(
        IType1CharStringReader font,
        string fontName,
        string glyphName,
        IList<object> sequence
    )
        : this(font, fontName, glyphName) {
        JavaCompat.AddAll(this.type1Sequence, sequence);
    }

    protected internal Type1CharString(
        IType1CharStringReader font,
        string fontName,
        string glyphName
    ) {
        this.font = font;
        this.renderLock = font ?? (object)this;
        this.fontName = fontName;
        this.glyphName = glyphName;
        this.current = new Point2D((float)0, (float)0);
    }

    public virtual string Name => this.glyphName;

    public virtual SKRect Bounds {
        get {
            lock (this.renderLock) {
                if (this.path == null) {
                    Render();
                }
            }
            return this.path.Bounds;
        }
    }

    public virtual int Width {
        get {
            lock (this.renderLock) {
                if (this.path == null) {
                    Render();
                }
            }
            return this.width;
        }
    }

    public virtual Path2D Path {
        get {
            lock (this.renderLock) {
                if (this.path == null) {
                    Render();
                }
            }
            return this.path;
        }
    }

    void Render() {
        this.path = PathHelpers.CreatePath();
        this.leftSideBearing = new Point2D((float)0, (float)0);
        this.width = 0;
        IList<IConvertible> numbers = new List<IConvertible>();
        this.isRendering = true;
        try {
            JavaCompat.ForEach(
                this.type1Sequence,
                (obj) => {
                    if (obj is CharStringCommand) {
                        HandleType1Command(numbers, (CharStringCommand)obj);
                    } else {
                        numbers.Add((IConvertible)obj);
                    }
                }
            );
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            LOG.LogWarning(
                e,
                "Damaged glyph {GlyphName} of font {FontName} ends at command {CommandCount}",
                this.glyphName,
                this.fontName,
                this.commandCount
            );
        } finally {
            this.isRendering = false;
        }
    }

    void HandleType1Command(IList<IConvertible> numbers, CharStringCommand command) {
        this.commandCount++;
        var type1KeyWord = command.Type1KeyWord;
        if (type1KeyWord == null) {
            LOG.LogWarning(
                "Unknown charstring command in glyph {GlyphName} of font {FontName}",
                this.glyphName,
                this.fontName
            );
            numbers.Clear();
            return;
        }
        switch (type1KeyWord) {
            case Type1KeyWord.Rmoveto:
                if (numbers.Count >= 2) {
                    if (this.isFlex) {
                        this.flexPoints.Add(
                            new Point2D(
                                Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture),
                                Convert.ToSingle(numbers[1], CultureInfo.InvariantCulture)
                            )
                        );
                    } else {
                        RmoveTo(numbers[0], numbers[1]);
                    }
                }
                break;
            case Type1KeyWord.Vmoveto:
                if (numbers.Count > 0) {
                    if (this.isFlex) {
                        this.flexPoints.Add(
                            new Point2D(
                                0.0F,
                                Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture)
                            )
                        );
                    } else {
                        RmoveTo(0, numbers[0]);
                    }
                }
                break;
            case Type1KeyWord.Hmoveto:
                if (numbers.Count > 0) {
                    if (this.isFlex) {
                        this.flexPoints.Add(
                            new Point2D(
                                Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture),
                                0.0F
                            )
                        );
                    } else {
                        RmoveTo(numbers[0], 0);
                    }
                }
                break;
            case Type1KeyWord.Rlineto:
                if (numbers.Count >= 2) {
                    RlineTo(numbers[0], numbers[1]);
                }
                break;
            case Type1KeyWord.Hlineto:
                if (numbers.Count > 0) {
                    RlineTo(numbers[0], 0);
                }
                break;
            case Type1KeyWord.Vlineto:
                if (numbers.Count > 0) {
                    RlineTo(0, numbers[0]);
                }
                break;
            case Type1KeyWord.Rrcurveto:
                if (numbers.Count >= 6) {
                    RrcurveTo(
                        numbers[0],
                        numbers[1],
                        numbers[2],
                        numbers[3],
                        numbers[4],
                        numbers[5]
                    );
                }
                break;
            case Type1KeyWord.Closepath:
                CloseCharString1Path();
                break;
            case Type1KeyWord.Sbw:
                if (numbers.Count >= 3) {
                    this.leftSideBearing = new Point2D(
                        Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture),
                        Convert.ToSingle(numbers[1], CultureInfo.InvariantCulture)
                    );
                    this.width = JavaCompat.NumberIntValue(numbers[2]);
                    this.current.SetLocation(this.leftSideBearing);
                }
                break;
            case Type1KeyWord.Hsbw:
                if (numbers.Count >= 2) {
                    this.leftSideBearing = new Point2D(
                        Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture),
                        (float)0
                    );
                    this.width = JavaCompat.NumberIntValue(numbers[1]);
                    this.current.SetLocation(this.leftSideBearing);
                }
                break;
            case Type1KeyWord.Vhcurveto:
                if (numbers.Count >= 4) {
                    RrcurveTo(0, numbers[0], numbers[1], numbers[2], numbers[3], 0);
                }
                break;
            case Type1KeyWord.Hvcurveto:
                if (numbers.Count >= 4) {
                    RrcurveTo(numbers[0], 0, numbers[1], numbers[2], 0, numbers[3]);
                }
                break;
            case Type1KeyWord.Seac:
                if (numbers.Count >= 5) {
                    Seac(numbers[0], numbers[1], numbers[2], numbers[3], numbers[4]);
                }
                break;
            case Type1KeyWord.Setcurrentpoint:
                if (numbers.Count >= 2) {
                    SetCurrentPoint(numbers[0], numbers[1]);
                }
                break;
            case Type1KeyWord.Callothersubr:
                if (numbers.Count > 0) {
                    CallOtherSubr(JavaCompat.NumberIntValue(numbers[0]));
                }
                break;
            case Type1KeyWord.Div:
                if (numbers.Count >= 2) {
                    var b =
                        Convert.ToSingle(numbers[numbers.Count - 1], CultureInfo.InvariantCulture);
                    var a =
                        Convert.ToSingle(numbers[numbers.Count - 2], CultureInfo.InvariantCulture);
                    var result = a / b;
                    JavaCompat.ListRemove(numbers, numbers.Count - 1);
                    JavaCompat.ListRemove(numbers, numbers.Count - 1);
                    numbers.Add(result);
                    return;
                }
                break;
            case Type1KeyWord.Hstem:
            case Type1KeyWord.Vstem:
            case Type1KeyWord.Hstem3:
            case Type1KeyWord.Vstem3:
            case Type1KeyWord.Dotsection:
                break;
            case Type1KeyWord.Endchar:
                break;
            case Type1KeyWord.Ret:
            case Type1KeyWord.Callsubr:
                LOG.LogWarning(
                    "Unexpected charstring command: {Type1KeyWord} in glyph {GlyphName} of font {FontName}",
                    type1KeyWord,
                    this.glyphName,
                    this.fontName
                );
                break;
            default:
                throw new ArgumentException($"Unhandled command: {type1KeyWord}");
        }
        numbers.Clear();
    }

    void SetCurrentPoint(IConvertible x, IConvertible y) {
        this.current.SetLocation(
            Convert.ToSingle(x, CultureInfo.InvariantCulture),
            Convert.ToSingle(y, CultureInfo.InvariantCulture)
        );
    }

    void CallOtherSubr(int num) {
        if (num == 0) {
            this.isFlex = false;
            if (this.flexPoints.Count < 7) {
                LOG.LogWarning(
                    "flex without moveTo in font {FontName}, glyph {GlyphName}, command {CommandCount}",
                    this.fontName,
                    this.glyphName,
                    this.commandCount
                );
                return;
            }
            var reference = this.flexPoints[0];
            reference.SetLocation(this.current.X + reference.X, this.current.Y + reference.Y);
            var first = this.flexPoints[1];
            first.SetLocation(reference.X + first.X, reference.Y + first.Y);
            first.SetLocation(first.X - this.current.X, first.Y - this.current.Y);
            var p1 = this.flexPoints[1];
            var p2 = this.flexPoints[2];
            var p3 = this.flexPoints[3];
            RrcurveTo(p1.X, p1.Y, p2.X, p2.Y, p3.X, p3.Y);
            var p4 = this.flexPoints[4];
            var p5 = this.flexPoints[5];
            var p6 = this.flexPoints[6];
            RrcurveTo(p4.X, p4.Y, p5.X, p5.Y, p6.X, p6.Y);
            this.flexPoints.Clear();
        } else {
            if (num == 1) {
                this.isFlex = true;
            } else {
                LOG.LogWarning("Invalid callothersubr parameter: {Num}", num);
            }
        }
    }

    void RmoveTo(IConvertible dx, IConvertible dy) {
        var x = (float)this.current.X + Convert.ToSingle(dx, CultureInfo.InvariantCulture);
        var y = (float)this.current.Y + Convert.ToSingle(dy, CultureInfo.InvariantCulture);
        PathHelpers.MoveTo(this.path, x, y);
        this.current.SetLocation(x, y);
    }

    void RlineTo(IConvertible dx, IConvertible dy) {
        var x = (float)this.current.X + Convert.ToSingle(dx, CultureInfo.InvariantCulture);
        var y = (float)this.current.Y + Convert.ToSingle(dy, CultureInfo.InvariantCulture);
        if (PathHelpers.CurrentPoint(this.path) == null) {
            LOG.LogWarning(
                "rlineTo without initial moveTo in font {FontName}, glyph {GlyphName}",
                this.fontName,
                this.glyphName
            );
            PathHelpers.MoveTo(this.path, x, y);
        } else {
            PathHelpers.LineTo(this.path, x, y);
        }
        this.current.SetLocation(x, y);
    }

    void RrcurveTo(
        IConvertible dx1,
        IConvertible dy1,
        IConvertible dx2,
        IConvertible dy2,
        IConvertible dx3,
        IConvertible dy3
    ) {
        var x1 = (float)this.current.X + Convert.ToSingle(dx1, CultureInfo.InvariantCulture);
        var y1 = (float)this.current.Y + Convert.ToSingle(dy1, CultureInfo.InvariantCulture);
        var x2 = x1 + Convert.ToSingle(dx2, CultureInfo.InvariantCulture);
        var y2 = y1 + Convert.ToSingle(dy2, CultureInfo.InvariantCulture);
        var x3 = x2 + Convert.ToSingle(dx3, CultureInfo.InvariantCulture);
        var y3 = y2 + Convert.ToSingle(dy3, CultureInfo.InvariantCulture);
        if (PathHelpers.CurrentPoint(this.path) == null) {
            LOG.LogWarning(
                "rrcurveTo without initial moveTo in font {FontName}, glyph {GlyphName}",
                this.fontName,
                this.glyphName
            );
            PathHelpers.MoveTo(this.path, x3, y3);
        } else {
            PathHelpers.CurveTo(this.path, x1, y1, x2, y2, x3, y3);
        }
        this.current.SetLocation(x3, y3);
    }

    void CloseCharString1Path() {
        if (PathHelpers.CurrentPoint(this.path) == null) {
            LOG.LogWarning(
                "closepath without initial moveTo in font {FontName}, glyph {GlyphName}",
                this.fontName,
                this.glyphName
            );
        } else {
            PathHelpers.Close(this.path);
        }
        PathHelpers.MoveTo(this.path, this.current.X, this.current.Y);
    }

    void Seac(
        IConvertible asb,
        IConvertible adx,
        IConvertible ady,
        IConvertible bchar,
        IConvertible achar
    ) {
        if (this.hasSeac) {
            WarnDamaged("it has more than one seac");
            return;
        }
        this.hasSeac = true;
        AppendGlyph(bchar, null);
        AppendGlyph(
            achar,
            PathHelpers.Translation(
                this.leftSideBearing.X
                    + Convert.ToSingle(adx, CultureInfo.InvariantCulture)
                    - Convert.ToSingle(asb, CultureInfo.InvariantCulture),
                this.leftSideBearing.Y + Convert.ToSingle(ady, CultureInfo.InvariantCulture)
            )
        );
    }

    void AppendGlyph(IConvertible code, object transform) {
        var name = StandardEncoding.Instance.GetName(JavaCompat.NumberIntValue(code));
        try {
            var glyph = this.font.GetType1CharString(name);
            // This glyph, or one that is being drawn because this one is a part of it.
            if (glyph.isRendering) {
                WarnDamaged("its seac leads back to a glyph that is being drawn");
                return;
            }
            var glyphPath = glyph.Path;
            if (this.path.SegmentCount + glyphPath.SegmentCount > MaxSeacSegments) {
                WarnDamaged("its seac makes the path too long");
                return;
            }
            PathHelpers.AppendPath(
                this.path,
                PathHelpers.PathIterator(glyphPath, transform),
                false
            );
        } catch (IOException e) {
            LOG.LogWarning(
                e,
                "invalid seac character in glyph {GlyphName} of font {FontName}",
                this.glyphName,
                this.fontName
            );
        }
    }

    void WarnDamaged(string reason) {
        LOG.LogWarning(
            "Damaged glyph {GlyphName} of font {FontName}: {Reason}, ignored",
            this.glyphName,
            this.fontName,
            reason
        );
    }

    protected internal virtual void AddCommand(
        IList<IConvertible> numbers,
        CharStringCommand command
    ) {
        JavaCompat.AddAll(this.type1Sequence, numbers);
        this.type1Sequence.Add(command);
    }

    protected internal virtual bool IsSequenceEmpty => this.type1Sequence.Count == 0;

    protected internal virtual object LastSequenceEntry {
        get {
            if (this.type1Sequence.Count > 0) {
                return this.type1Sequence[this.type1Sequence.Count - 1];
            }
            return null;
        }
    }

    public override string ToString() {
        return JavaCompat.ReplaceOrdinal(
            JavaCompat.ReplaceOrdinal(JavaCompat.StringValueOf(this.type1Sequence), "|", "\n"),
            ",",
            " "
        );
    }
}
