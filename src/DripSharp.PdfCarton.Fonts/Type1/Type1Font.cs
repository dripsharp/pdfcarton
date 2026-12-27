// Mechanically translated from: org/apache/fontbox/type1/Type1Font.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.Fonts.Encodings;
using DripSharp.PdfCarton.Fonts.Pfb;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Type1;

public sealed class Type1Font : IEncodedFont, IFontBoxFont, IType1CharStringReader {
    public static Type1Font CreateWithPFB(Stream pfbStream) {
        var pfb = new PfbParser(pfbStream);
        var parser = new Type1Parser();
        return parser.Parse(pfb.Segment1, pfb.Segment2);
    }

    public static Type1Font CreateWithPFB(byte[] pfbBytes) {
        var pfb = new PfbParser(pfbBytes);
        var parser = new Type1Parser();
        return parser.Parse(pfb.Segment1, pfb.Segment2);
    }

    public static Type1Font CreateWithSegments(byte[] segment1, byte[] segment2) {
        var parser = new Type1Parser();
        return parser.Parse(segment1, segment2);
    }

    internal string fontName = "";

    internal Encoding encoding = null;

    internal int paintType = default;

    internal int fontType = default;

    internal IList<IConvertible> fontMatrix = Array.Empty<IConvertible>();

    internal IList<IConvertible> fontBBox = Array.Empty<IConvertible>();

    internal int uniqueID = default;

    internal float strokeWidth = default;

    internal string fontID = "";

    internal string version = "";

    internal string notice = "";

    internal string fullName = "";

    internal string familyName = "";

    internal string weight = "";

    internal float italicAngle = default;

    internal bool isFixedPitch = default;

    internal float underlinePosition = default;

    internal float underlineThickness = default;

    internal IList<IConvertible> blueValues = Array.Empty<IConvertible>();

    internal IList<IConvertible> otherBlues = Array.Empty<IConvertible>();

    internal IList<IConvertible> familyBlues = Array.Empty<IConvertible>();

    internal IList<IConvertible> familyOtherBlues = Array.Empty<IConvertible>();

    internal float blueScale = default;

    internal int blueShift = default;

    internal int blueFuzz = default;

    internal IList<IConvertible> stdHW = Array.Empty<IConvertible>();

    internal IList<IConvertible> stdVW = Array.Empty<IConvertible>();

    internal IList<IConvertible> stemSnapH = Array.Empty<IConvertible>();

    internal IList<IConvertible> stemSnapV = Array.Empty<IConvertible>();

    internal bool forceBold = default;

    internal int languageGroup = default;

    internal readonly IList<byte[]> subrs = new List<byte[]>();

    internal readonly IDictionary<string, byte[]> charstrings = new JavaLinkedHashMap<string, byte[]>();

    readonly IDictionary<string, Type1CharString> charStringCache =
        new ConcurrentDictionary<string, Type1CharString>();

    Type1CharStringParser charStringParser = null;

    readonly byte[] segment1 = null;

    readonly byte[] segment2 = null;

    internal Type1Font(byte[] segment1, byte[] segment2) {
        this.segment1 = segment1;
        this.segment2 = segment2;
    }

    public IList<byte[]> SubrsArray => JavaCompat.UnmodifiableList(this.subrs);

    public IDictionary<string, byte[]> CharStringsDict =>
        JavaCompat.UnmodifiableMap(JavaCompat.CastDictionary<string, byte[]>(this.charstrings));

    public string Name => this.fontName;

    public Path2D GetPath(string name) {
        return GetType1CharString(name).Path;
    }

    public float GetWidth(string name) {
        return GetType1CharString(name).Width;
    }

    public bool HasGlyph(string name) {
        return JavaCompat.MapGet(this.charstrings, name) != null;
    }

    public Type1CharString GetType1CharString(string name) {
        var type1 = JavaCompat.MapGet(this.charStringCache, name);
        if (type1 == null) {
            var bytes = JavaCompat.MapGet(this.charstrings, name);
            if (bytes == null) {
                bytes = JavaCompat.MapGet(this.charstrings, ".notdef");
                if (bytes == null) {
                    throw new IOException(".notdef is not defined");
                }
            }
            var sequence = Parser.Parse(bytes, this.subrs, name);
            type1 = new Type1CharString(this, this.fontName, name, sequence);
            this.charStringCache[name] = type1;
        }
        return type1;
    }

    Type1CharStringParser Parser {
        get {
            if (this.charStringParser == null) {
                this.charStringParser = new Type1CharStringParser(this.fontName);
            }
            return this.charStringParser;
        }
    }

    public string FontName => this.fontName;

    public Encoding Encoding => this.encoding;

    public int PaintType => this.paintType;

    public int FontType => this.fontType;

    public IList<IConvertible> FontMatrix => JavaCompat.UnmodifiableList(this.fontMatrix);

    public BoundingBox FontBBox {
        get {
            if (this.fontBBox.Count < 4) {
                throw new IOException(
                    $"FontBBox must have 4 numbers, but is {JavaCompat.StringValueOf(this.fontBBox)}"
                );
            }
            return new BoundingBox(this.fontBBox);
        }
    }

    public int UniqueID => this.uniqueID;

    public float StrokeWidth => this.strokeWidth;

    public string FontID => this.fontID;

    public string Version => this.version;

    public string Notice => this.notice;

    public string FullName => this.fullName;

    public string FamilyName => this.familyName;

    public string Weight => this.weight;

    public float ItalicAngle => this.italicAngle;

    public bool IsFixedPitch => this.isFixedPitch;

    public float UnderlinePosition => this.underlinePosition;

    public float UnderlineThickness => this.underlineThickness;

    public IList<IConvertible> BlueValues => JavaCompat.UnmodifiableList(this.blueValues);

    public IList<IConvertible> OtherBlues => JavaCompat.UnmodifiableList(this.otherBlues);

    public IList<IConvertible> FamilyBlues => JavaCompat.UnmodifiableList(this.familyBlues);

    public IList<IConvertible> FamilyOtherBlues => JavaCompat.UnmodifiableList(this.familyOtherBlues);

    public float BlueScale => this.blueScale;

    public int BlueShift => this.blueShift;

    public int BlueFuzz => this.blueFuzz;

    public IList<IConvertible> StdHW => JavaCompat.UnmodifiableList(this.stdHW);

    public IList<IConvertible> StdVW => JavaCompat.UnmodifiableList(this.stdVW);

    public IList<IConvertible> StemSnapH => JavaCompat.UnmodifiableList(this.stemSnapH);

    public IList<IConvertible> StemSnapV => JavaCompat.UnmodifiableList(this.stemSnapV);

    public bool IsForceBold => this.forceBold;

    public int LanguageGroup => this.languageGroup;

    public byte[] ASCIISegment => this.segment1;

    public byte[] BinarySegment => this.segment2;

    public override string ToString() {
        return $"{JavaCompat.ClassName(((object)this).GetType(),
      "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[fontName={this.fontName}, fullName={this.fullName}, encoding={this.encoding}, charStringsDict={JavaCompat.StringValueOf(this.charstrings)}]";
    }
}
