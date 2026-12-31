// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDType1Font.java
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
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDType1Font : PDSimpleFont, IPDVectorFont {
    static readonly ILogger LOG;

    static readonly IDictionary<string, string> ALT_NAMES;

    const int PFB_START_MARKER = 128;

    // Not 0, as text extraction drops equal glyphs at the same place.
    const float DefaultWidth = 250;

    static PDType1Font() {
        LOG = PdfCartonLogger.For(typeof(PDType1Font));
        ALT_NAMES = JavaCompat.NewJavaDictionary<string, string>();
        {
            ALT_NAMES["ff"] = "f_f";
            ALT_NAMES["ffi"] = "f_f_i";
            ALT_NAMES["ffl"] = "f_f_l";
            ALT_NAMES["fi"] = "f_i";
            ALT_NAMES["fl"] = "f_l";
            ALT_NAMES["st"] = "s_t";
            ALT_NAMES["IJ"] = "I_J";
            ALT_NAMES["ij"] = "i_j";
            ALT_NAMES["ellipsis"] = "elipsis";
        }
    }

    readonly Type1Font type1font = null;

    readonly IFontBoxFont genericFont = null;

    readonly bool isEmbedded = default;

    readonly bool isDamaged = default;

    readonly SKMatrix fontMatrixTransform = default;

    readonly IDictionary<int, byte[]> codeToBytesMap;

    Matrix fontMatrix = null;

    BoundingBox fontBBox = null;

    public PDType1Font(Standard14Fonts.FontName baseFont) : base(baseFont) {
        this.codeToBytesMap = JavaCompat.NewJavaDictionary<int, byte[]>();

        base.Dict.SetItem(COSName.Subtype, COSName.Type1);
        base.Dict.SetName(COSName.BaseFont, baseFont.GetName());
        switch (baseFont) {
            case Standard14Fonts.FontName.ZapfDingbats:
                base.encoding = ZapfDingbatsEncoding.Instance;
                break;
            case Standard14Fonts.FontName.Symbol:
                base.encoding = SymbolEncoding.Instance;
                break;
            default:
                base.encoding = WinAnsiEncoding.Instance;
                base.Dict.SetItem(COSName.Encoding, COSName.WinAnsiEncoding);
                break;
        }
        this.type1font = null;
        var mapping = FontMappers.Instance.GetFontBoxFont(BaseFont, FontDescriptor);
        this.genericFont = mapping.Font;
        if (mapping.IsFallback) {
            string fontName;
            try {
                fontName = this.genericFont.Name;
            } catch (IOException e) {
                LOG.LogDebug(e, "Couldn't get font name - setting to '?'");
                fontName = "?";
            }
            LOG.LogWarning(
                "Using fallback font {FontName} for base font {BaseFont}",
                fontName,
                BaseFont
            );
        }
        this.isEmbedded = false;
        this.isDamaged = false;
        this.fontMatrixTransform = DrawingHelpers.Identity();
    }

    public PDType1Font(PDDocument doc, Stream pfbIn) : this(doc, pfbIn, (Encoding)null) { }

    public PDType1Font(PDDocument doc, Stream pfbIn, Encoding encoding) {
        this.codeToBytesMap = JavaCompat.NewJavaDictionary<int, byte[]>();

        var embedder = new PDType1FontEmbedder(doc, base.Dict, pfbIn, encoding);
        this.encoding = encoding == null ? embedder.FontEncoding : encoding;
        base.glyphList = embedder.GlyphList;
        this.type1font = embedder.Type1Font;
        this.genericFont = embedder.Type1Font;
        this.isEmbedded = true;
        this.isDamaged = false;
        this.fontMatrixTransform = DrawingHelpers.Identity();
    }

    public PDType1Font(COSDictionary fontDictionary) : base(fontDictionary) {
        this.codeToBytesMap = JavaCompat.NewJavaDictionary<int, byte[]>();

        var fd = FontDescriptor;
        Type1Font t1 = null;
        bool fontIsDamaged = false;
        if (fd != null) {
            var fontFile3 = fd.FontFile3;
            if (fontFile3 != null) {
                LOG.LogWarning("/FontFile3 for Type1 font not supported");
            }
            var fontFile = fd.FontFile;
            if (fontFile != null) {
                try {
                    var stream = fontFile.COSObject;
                    var length1 = stream.GetInt(COSName.Length1);
                    var length2 = stream.GetInt(COSName.Length2);
                    var bytes = fontFile.ToByteArray();
                    if (bytes.Length == 0) {
                        throw new IOException("Font data unavailable");
                    }
                    length1 = RepairLength1(bytes, length1);
                    length2 = RepairLength2(bytes, length1, length2);
                    if (bytes[0] == PFB_START_MARKER) {
                        t1 = Type1Font.CreateWithPFB(bytes);
                    } else {
                        if (length1 < 0 || length1 > length1 + length2) {
                            throw new IOException(
                                $"Invalid length data, actual length: {bytes.Length}, /Length1: {length1}, /Length2: {length2}"
                            );
                        }
                        var segment1 = JavaCompat.CopyOfRange(bytes, 0, length1);
                        var segment2 = JavaCompat.CopyOfRange(bytes, length1, length1 + length2);
                        if (length1 > 0 && length2 > 0) {
                            t1 = Type1Font.CreateWithSegments(segment1, segment2);
                        }
                    }
                } catch (DamagedFontException e) {
                    LOG.LogWarning(
                        e,
                        "Can't read damaged embedded Type1 font {FontName}",
                        fd.FontName
                    );
                    fontIsDamaged = true;
                } catch (IOException e) {
                    LOG.LogError(e, "Can't read the embedded Type1 font {FontName}", fd.FontName);
                    fontIsDamaged = true;
                }
            }
        }
        this.isEmbedded = t1 != null;
        this.isDamaged = fontIsDamaged;
        this.type1font = t1;
        if (this.type1font != null) {
            this.genericFont = this.type1font;
        } else {
            var mapping = FontMappers.Instance.GetFontBoxFont(BaseFont, fd);
            this.genericFont = mapping.Font;
            if (mapping.IsFallback) {
                LOG.LogWarning(
                    "Using fallback font {GenericFontName} for {BaseFont}",
                    this.genericFont.Name,
                    BaseFont
                );
            }
        }
        ReadEncoding();
        this.fontMatrixTransform = FontMatrix.CreateAffineTransform();
        DrawingHelpers.ScaleInPlace(ref this.fontMatrixTransform, 1000, 1000);
    }

    int RepairLength1(byte[] bytes, int length1) {
        var offset = Math.Max(0, length1 - 4);
        if (offset <= 0 || offset > bytes.Length - 4) {
            offset = bytes.Length - 4;
        }
        offset = FindBinaryOffsetAfterExec(bytes, offset);
        if (offset == 0 && length1 > 0) {
            offset = FindBinaryOffsetAfterExec(bytes, bytes.Length - 4);
        }
        if (length1 - offset != 0 && offset > 0) {
            if (LOG.IsEnabled(LogLevel.Warning)) {
                LOG.LogWarning(
                    "Ignored invalid Length1 {Length1} for Type 1 font {Name}",
                    length1,
                    Name
                );
            }
            return offset;
        }
        return length1;
    }

    static int FindBinaryOffsetAfterExec(byte[] bytes, int startOffset) {
        var offset = startOffset;
        while (offset > 0) {
            if (bytes[offset + 0] == (int)'e'
                && bytes[offset + 1] == (int)'x'
                && bytes[offset + 2] == (int)'e'
                && bytes[offset + 3] == (int)'c'
            ) {
                offset += 4;
                while (offset < bytes.Length
                    && (bytes[offset] == (int)'\r'
                        || bytes[offset] == (int)'\n'
                        || bytes[offset] == (int)' '
                        || bytes[offset] == (int)'\t'
                    )
                ) {
                    offset++;
                }
                break;
            }
            offset--;
        }
        return offset;
    }

    int RepairLength2(byte[] bytes, int length1, int length2) {
        if (length2 < 0 || length2 > bytes.Length - length1) {
            LOG.LogWarning(
                "Ignored invalid Length2 {Length2} for Type 1 font {Name}",
                length2,
                Name
            );
            return bytes.Length - length1;
        }
        return length2;
    }

    public string BaseFont => base.Dict.GetNameAsString(COSName.BaseFont);

    public override float GetHeight(int code) {
        if (Standard14AFM != null) {
            var afmName = Encoding.GetName(code);
            return Standard14AFM.GetCharacterHeight(afmName);
        } else {
            var name = CodeToName(code);
            try {
                return (float)DrawingHelpers.PathBounds(this.genericFont.GetPath(name)).Height;
            } catch (Exception e) when (ExceptionFilters.CanHandle(e)) {
                LOG.LogWarning(
                    e,
                    "No height for damaged glyph {GlyphName} of font {FontName}, 0 is used",
                    name,
                    Name
                );
                return 0;
            }
        }
    }

    protected internal override byte[] Encode(int unicode) {
        var bytes = JavaCompat.MapGet(this.codeToBytesMap, unicode);
        if (bytes != null) {
            return bytes;
        }
        var name = GlyphList.CodePointToName(unicode);
        if (IsStandard14) {
            if (!base.encoding.Contains(name)) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat(
                        "U+%04X ('%s') is not available in the font %s, encoding: %s",
                        unicode,
                        name,
                        Name,
                        base.encoding.EncodingName
                    )
                );
            }
            if (".notdef" == name) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat("No glyph for U+%04X in the font %s", unicode, Name)
                );
            }
        } else {
            if (!base.encoding.Contains(name)) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat(
                        "U+%04X ('%s') is not available in the font %s (generic: %s), encoding: %s",
                        unicode,
                        name,
                        Name,
                        this.genericFont.Name,
                        base.encoding.EncodingName
                    )
                );
            }
            var nameInFont = GetNameInFont(name);
            if (".notdef" == nameInFont || !this.genericFont.HasGlyph(nameInFont)) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat(
                        "No glyph for U+%04X in the font %s (generic: %s)",
                        unicode,
                        Name,
                        this.genericFont.Name
                    )
                );
            }
        }
        var inverted = base.encoding.NameToCodeMap;
        var code = JavaCompat.UnboxObject<int>(JavaCompat.MapGetNullable(inverted, name));
        if (code < 0) {
            throw new ArgumentException(
                JavaCompat.JavaStringFormat(
                    "U+%04X ('%s') is not available in the font %s (generic: %s), encoding: %s",
                    unicode,
                    name,
                    Name,
                    this.genericFont.Name,
                    base.encoding.EncodingName
                )
            );
        }
        bytes = new byte[] { (byte)code };
        this.codeToBytesMap[unicode] = bytes;
        return bytes;
    }

    public override float GetWidthFromFont(int code) {
        var name = CodeToName(code);
        if (!this.isEmbedded && name == ".notdef") {
            return DefaultWidth;
        }
        float width;
        try {
            width = this.genericFont.GetWidth(name);
        } catch (Exception e) when (!this.isEmbedded && ExceptionFilters.CanHandle(e)) {
            // Drawing asks for this width even if the PDF font has widths.
            return WidthOfDamagedGlyph(code, e);
        }
        var p = new Point2D(width, (float)0);
        DrawingHelpers.TransformPoint(this.fontMatrixTransform, p, p);
        return (float)p.X;
    }

    private protected override float GetWidthToShow(int code) {
        try {
            return GetWidthFromFont(code);
        } catch (Exception e) when (ExceptionFilters.CanHandle(e)) {
            return WidthOfDamagedGlyph(code, e);
        }
    }

    float WidthOfDamagedGlyph(int code, Exception error) {
        LOG.LogWarning(
            error,
            "No width for damaged glyph {GlyphName} of font {FontName}, {Width} is used",
            CodeToName(code),
            Name,
            DefaultWidth
        );
        return DefaultWidth;
    }

    public override bool IsEmbedded => this.isEmbedded;

    public override float AverageFontWidth {
        get {
            if (Standard14AFM != null) {
                return Standard14AFM.AverageCharacterWidth;
            } else {
                return base.AverageFontWidth;
            }
        }
    }

    public override int ReadCode(Stream @in) {
        return JavaCompat.InputStreamRead(@in);
    }

    protected internal override Encoding ReadEncodingFromFont() {
        if (!IsEmbedded && Standard14AFM != null) {
            return new Type1Encoding(Standard14AFM);
        } else {
            if (this.genericFont is IEncodedFont) {
                return Type1Encoding.FromFontBox(((IEncodedFont)this.genericFont).Encoding);
            } else {
                return StandardEncoding.Instance;
            }
        }
    }

    public virtual Type1Font Type1Font => this.type1font;

    public override IFontBoxFont FontBoxFont => this.genericFont;

    public override string Name => BaseFont;

    public override BoundingBox BoundingBox {
        get {
            if (this.fontBBox == null) {
                this.fontBBox = GenerateBoundingBox();
            }
            return this.fontBBox;
        }
    }

    BoundingBox GenerateBoundingBox() {
        if (FontDescriptor != null) {
            var bbox = FontDescriptor.FontBoundingBox;
            if (IsNonZeroBoundingBox(bbox)) {
                return new BoundingBox(
                    bbox.LowerLeftX,
                    bbox.LowerLeftY,
                    bbox.UpperRightX,
                    bbox.UpperRightY
                );
            }
        }
        return this.genericFont.FontBBox;
    }

    public virtual string CodeToName(int code) {
        string name = Encoding != null ? Encoding.GetName(code) : ".notdef";
        return GetNameInFont(name);
    }

    string GetNameInFont(string name) {
        if (IsEmbedded || this.genericFont.HasGlyph(name)) {
            return name;
        }
        var altName = JavaCompat.MapGet(ALT_NAMES, name);
        if (altName != null && name != ".notdef" && this.genericFont.HasGlyph(altName)) {
            return altName;
        }
        var unicodes = GlyphList.ToUnicode(name);
        if (unicodes != null && unicodes.Length == 1) {
            var uniName = UniUtil.GetUniNameOfCodePoint(JavaCompat.CodePointAt(unicodes, 0));
            if (this.genericFont.HasGlyph(uniName)) {
                return uniName;
            }
            if ("SymbolMT" == this.genericFont.Name) {
                var code = JavaCompat.MapGetNullable(SymbolEncoding.Instance.NameToCodeMap, name);
                if (code != null) {
                    uniName = UniUtil.GetUniNameOfCodePoint(code.Value + 61440);
                    if (this.genericFont.HasGlyph(uniName)) {
                        return uniName;
                    }
                }
            }
        }
        return ".notdef";
    }

    public override Path2D GetPath(string name) {
        if (name == ".notdef" && !this.isEmbedded) {
            return PathHelpers.CreatePath();
        } else {
            return this.genericFont.GetPath(GetNameInFont(name));
        }
    }

    public virtual Path2D GetPath(int code) {
        var name = Encoding.GetName(code);
        return GetPath(name);
    }

    public virtual Path2D GetNormalizedPath(int code) {
        var name = Encoding.GetName(code);
        var path = GetPath(name);
        if (path == null) {
            return GetPath(".notdef");
        }
        return path;
    }

    public override bool HasGlyph(string name) {
        return this.genericFont.HasGlyph(GetNameInFont(name));
    }

    public virtual bool HasGlyph(int code) {
        return Encoding.GetName(code) != ".notdef";
    }

    public override Matrix FontMatrix {
        get {
            if (this.fontMatrix == null) {
                IList<IConvertible> numbers = null;
                try {
                    numbers = this.genericFont.FontMatrix;
                } catch (IOException e) {
                    LOG.LogDebug(e, "Couldn't get font matrix box - returning default value");
                    this.fontMatrix = PDFont.DefaultFontMatrix;
                }
                if (numbers != null && numbers.Count == 6) {
                    this.fontMatrix = new Matrix(
                        Convert.ToSingle(numbers[0], CultureInfo.InvariantCulture),
                        Convert.ToSingle(numbers[1], CultureInfo.InvariantCulture),
                        Convert.ToSingle(numbers[2], CultureInfo.InvariantCulture),
                        Convert.ToSingle(numbers[3], CultureInfo.InvariantCulture),
                        Convert.ToSingle(numbers[4], CultureInfo.InvariantCulture),
                        Convert.ToSingle(numbers[5], CultureInfo.InvariantCulture)
                    );
                } else {
                    return base.FontMatrix;
                }
            }
            return this.fontMatrix;
        }
    }

    public override bool IsDamaged => this.isDamaged;
}
