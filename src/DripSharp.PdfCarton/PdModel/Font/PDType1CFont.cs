// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDType1CFont.java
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
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDType1CFont : PDSimpleFont, IPDVectorFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDType1CFont));

    readonly IDictionary<string, float> glyphHeights;

    readonly SKMatrix fontMatrixTransform = default;

    readonly CFFType1Font cffFont = null;

    readonly IFontBoxFont genericFont = null;

    readonly bool isEmbedded = default;

    readonly bool isDamaged = default;

    float? avgWidth;

    Matrix fontMatrix = null;

    BoundingBox fontBBox = null;

    public PDType1CFont(COSDictionary fontDictionary) : base(fontDictionary) {
        this.glyphHeights = JavaCompat.NewJavaDictionary<string, float>();
        this.avgWidth = null;

        bool fontIsDamaged = false;
        CFFType1Font cffEmbedded = null;
        var fd = FontDescriptor;
        if (fd != null) {
            var ff3Stream = fd.FontFile3;
            if (ff3Stream != null) {
                try {
                    using (var randomAccessRead = ff3Stream.COSObject.CreateView()) {
                        if (randomAccessRead.Length == 0) {
                            LOG.LogError("Invalid data for embedded Type1C font {Name}", Name);
                        } else {
                            var cffParser = new CFFParser();
                            var parsedCffFont = cffParser.ParseFirst(randomAccessRead);
                            if (parsedCffFont is CFFType1Font) {
                                cffEmbedded = (CFFType1Font)parsedCffFont;
                            } else {
                                LOG.LogError(
                                    "Expected CFFType1Font, got {Name}",
                                    ((object)parsedCffFont).GetType().Name
                                );
                                fontIsDamaged = true;
                            }
                        }
                    }
                } catch (IOException e) {
                    LOG.LogError(e, "Can't read the embedded Type1C font {Name}", Name);
                    fontIsDamaged = true;
                }
            }
        }
        this.isDamaged = fontIsDamaged;
        this.cffFont = cffEmbedded;
        if (this.cffFont != null) {
            this.genericFont = this.cffFont;
            this.isEmbedded = true;
        } else {
            var baseFont = BaseFont;
            var mapping = FontMappers.Instance.GetFontBoxFont(baseFont, fd);
            this.genericFont = mapping.Font;
            if (mapping.IsFallback) {
                LOG.LogWarning(
                    "Using fallback font {GenericFontName} for {BaseFont}",
                    this.genericFont.Name,
                    baseFont
                );
            }
            this.isEmbedded = false;
        }
        ReadEncoding();
        this.fontMatrixTransform = FontMatrix.CreateAffineTransform();
        DrawingHelpers.ScaleInPlace(ref this.fontMatrixTransform, 1000, 1000);
    }

    public override IFontBoxFont FontBoxFont => this.genericFont;

    public string BaseFont => base.Dict.GetNameAsString(COSName.BaseFont);

    public override Path2D GetPath(string name) {
        if (name == ".notdef" && !IsEmbedded && !IsStandard14) {
            return PathHelpers.CreatePath();
        }
        if ("sfthyphen" == name) {
            return this.genericFont.GetPath("hyphen");
        }
        if ("nbspace" == name) {
            if (!HasGlyph("space")) {
                return PathHelpers.CreatePath();
            }
            return this.genericFont.GetPath("space");
        }
        return this.genericFont.GetPath(name);
    }

    public virtual bool HasGlyph(int code) {
        var name = Encoding.GetName(code);
        name = GetNameInFont(name);
        if ("sfthyphen" == name) {
            return HasGlyph("hyphen");
        }
        if ("nbspace" == name) {
            return HasGlyph("space");
        }
        return HasGlyph(name);
    }

    public virtual Path2D GetPath(int code) {
        var name = Encoding.GetName(code);
        name = GetNameInFont(name);
        if ("sfthyphen" == name) {
            return GetPath("hyphen");
        }
        if ("nbspace" == name) {
            if (!HasGlyph("space")) {
                return PathHelpers.CreatePath();
            }
            return GetPath("space");
        }
        return GetPath(name);
    }

    public virtual Path2D GetNormalizedPath(int code) {
        var name = Encoding.GetName(code);
        name = GetNameInFont(name);
        if ("nbspace" == name) {
            if (!HasGlyph("space")) {
                return PathHelpers.CreatePath();
            }
            name = "space";
        } else {
            if ("sfthyphen" == name) {
                name = "hyphen";
            }
        }
        var path = GetPath(name);
        if (path == null) {
            return GetPath(".notdef");
        }
        return path;
    }

    public override bool HasGlyph(string name) {
        return this.genericFont.HasGlyph(name);
    }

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
        return Encoding.GetName(code);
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

    public override int ReadCode(Stream @in) {
        return JavaCompat.InputStreamRead(@in);
    }

    public override Matrix FontMatrix {
        get {
            if (this.fontMatrix == null) {
                IList<IConvertible> numbers = null;
                try {
                    numbers = this.genericFont.FontMatrix;
                } catch (IOException e) {
                    LOG.LogDebug(e, "Couldn't get font matrix - returning default value");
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

    public override float GetWidthFromFont(int code) {
        var name = CodeToName(code);
        name = GetNameInFont(name);
        var width = this.genericFont.GetWidth(name);
        var p = new Point2D(width, (float)0);
        DrawingHelpers.TransformPoint(this.fontMatrixTransform, p, p);
        return (float)p.X;
    }

    public override bool IsEmbedded => this.isEmbedded;

    public override float GetHeight(int code) {
        var name = CodeToName(code);
        float height;
        if (!JavaCompat.MapContainsKey(this.glyphHeights, name)) {
            if (this.cffFont == null) {
                LOG.LogWarning("No embedded CFF font, returning 0");
                return 0;
            }
            height = this.cffFont.GetType1CharString(name).Bounds.Height;
            this.glyphHeights[name] = height;
        } else {
            height =
                JavaCompat.UnboxObject<float>(JavaCompat.MapGetNullable(this.glyphHeights, name));
        }
        return height;
    }

    protected internal override byte[] Encode(int unicode) {
        var name = GlyphList.CodePointToName(unicode);
        if (!base.encoding.Contains(name)) {
            throw new ArgumentException(
                JavaCompat.JavaStringFormat(
                    "U+%04X ('%s') is not available in font %s encoding: %s",
                    unicode,
                    name,
                    Name,
                    base.encoding.EncodingName
                )
            );
        }
        var nameInFont = GetNameInFont(name);
        var inverted = base.encoding.NameToCodeMap;
        if (nameInFont == ".notdef" || !this.genericFont.HasGlyph(nameInFont)) {
            throw new ArgumentException(
                JavaCompat.JavaStringFormat("No glyph for U+%04X in font %s", unicode, Name)
            );
        }
        var code = JavaCompat.UnboxObject<int>(JavaCompat.MapGetNullable(inverted, name));
        return new byte[] { (byte)code };
    }

    public override float GetStringWidth(string @string) {
        if (this.cffFont == null) {
            LOG.LogWarning("No embedded CFF font, returning 0");
            return 0;
        }
        float width = 0;
        for (int i = 0; i < @string.Length; i++) {
            var codePoint = JavaCompat.CodePointAt(@string, i);
            var name = GlyphList.CodePointToName(codePoint);
            if (!this.cffFont.HasGlyph(name)) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat(
                        "U+%04X ('%s') is not available in font %s",
                        codePoint,
                        name,
                        Name
                    )
                );
            }
            width += this.cffFont.GetType1CharString(name).Width;
        }
        return width;
    }

    public override float AverageFontWidth {
        get {
            if (this.avgWidth == null) {
                this.avgWidth = AverageCharacterWidth;
            }
            return JavaCompat.UnboxObject<float>(this.avgWidth);
        }
    }

    public virtual CFFType1Font CFFType1Font => this.cffFont;

    float AverageCharacterWidth => 500;

    string GetNameInFont(string name) {
        if (IsEmbedded || this.genericFont.HasGlyph(name)) {
            return name;
        } else {
            var unicodes = GlyphList.ToUnicode(name);
            if (unicodes != null && unicodes.Length == 1) {
                var uniName = UniUtil.GetUniNameOfCodePoint(JavaCompat.CodePointAt(unicodes, 0));
                if (this.genericFont.HasGlyph(uniName)) {
                    return uniName;
                }
            }
        }
        return ".notdef";
    }
}
