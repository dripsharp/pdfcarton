// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDCIDFontType0.java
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
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDCIDFontType0 : PDCIDFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDCIDFontType0));

    readonly CFFCIDFont cidFont = null;

    readonly IFontBoxFont t1Font = null;

    readonly IDictionary<int, float> glyphHeights;

    readonly bool isEmbedded = default;

    readonly bool isDamaged = default;

    readonly SKMatrix fontMatrixTransform = default;

    float? avgWidth;

    Matrix fontMatrix = null;

    BoundingBox fontBBox = null;

    int[] cid2gid;

    public PDCIDFontType0(COSDictionary fontDictionary, PDType0Font parent)
        : base(fontDictionary, parent) {
        this.glyphHeights = JavaCompat.NewJavaDictionary<int, float>();
        this.avgWidth = null;
        this.cid2gid = null;

        bool fontIsDamaged = false;
        CFFFont cffFont = null;
        var fd = FontDescriptor;
        if (fd != null) {
            var ff3Stream = fd.FontFile3;
            if (ff3Stream != null) {
                try {
                    using (var randomAccessRead = ff3Stream.COSObject.CreateView()) {
                        if (randomAccessRead.Length > 0 && randomAccessRead.Peek() == (int)'%') {
                            LOG.LogWarning(
                                "Found PFB but expected embedded CFF font {FontName}",
                                fd.FontName
                            );
                            fontIsDamaged = true;
                        } else {
                            var cffParser = new CFFParser();
                            cffFont = cffParser.ParseFirst(randomAccessRead);
                        }
                    }
                } catch (IOException e) {
                    LOG.LogError(e, "Can't read the embedded CFF font {FontName}", fd.FontName);
                    fontIsDamaged = true;
                }
            }
        }
        if (cffFont != null) {
            if (cffFont is CFFCIDFont) {
                this.cidFont = (CFFCIDFont)cffFont;
                this.t1Font = null;
            } else {
                this.cidFont = null;
                this.t1Font = cffFont;
            }
            this.cid2gid = ReadCIDToGIDMap();
            this.isEmbedded = true;
            this.isDamaged = false;
        } else {
            var mapping = FontMappers.Instance.GetCIDFont(BaseFont, FontDescriptor, CIDSystemInfo);
            IFontBoxFont font;
            if (mapping.IsCIDFont) {
                cffFont = mapping.Font.CFF.Font;
                if (cffFont is CFFCIDFont) {
                    this.cidFont = (CFFCIDFont)cffFont;
                    this.t1Font = null;
                    font = this.cidFont;
                } else {
                    var f = (CFFType1Font)cffFont;
                    this.cidFont = null;
                    this.t1Font = f;
                    font = f;
                }
            } else {
                this.cidFont = null;
                this.t1Font = mapping.TrueTypeFont;
                font = this.t1Font;
            }
            if (mapping.IsFallback) {
                LOG.LogWarning(
                    "Using fallback {FontName} for CID-keyed font {BaseFont}",
                    font.Name,
                    BaseFont
                );
            }
            this.isEmbedded = false;
            this.isDamaged = fontIsDamaged;
        }
        this.fontMatrixTransform = FontMatrix.CreateAffineTransform();
        DrawingHelpers.ScaleInPlace(ref this.fontMatrixTransform, 1000, 1000);
    }

    public override Matrix FontMatrix {
        get {
            if (this.fontMatrix == null) {
                IList<IConvertible> numbers;
                if (this.cidFont != null) {
                    numbers = this.cidFont.FontMatrix;
                } else {
                    try {
                        numbers = this.t1Font.FontMatrix;
                    } catch (IOException e) {
                        LOG.LogDebug(e, "Couldn't get font matrix - returning default value");
                        return new Matrix(0.001F, 0, 0, 0.001F, 0, 0);
                    }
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
                    this.fontMatrix = new Matrix(0.001F, 0, 0, 0.001F, 0, 0);
                }
            }
            return this.fontMatrix;
        }
    }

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
            if (bbox != null
                && (JavaCompat.CompareFloat(bbox.LowerLeftX, 0) != 0
                    || JavaCompat.CompareFloat(bbox.LowerLeftY, 0) != 0
                    || JavaCompat.CompareFloat(bbox.UpperRightX, 0) != 0
                    || JavaCompat.CompareFloat(bbox.UpperRightY, 0) != 0
                )
            ) {
                return new BoundingBox(
                    bbox.LowerLeftX,
                    bbox.LowerLeftY,
                    bbox.UpperRightX,
                    bbox.UpperRightY
                );
            }
        }
        try {
            return this.cidFont != null ? this.cidFont.FontBBox : this.t1Font.FontBBox;
        } catch (IOException e) {
            LOG.LogDebug(e, "Couldn't get font bounding box - returning default value");
            return new BoundingBox();
        }
    }

    public virtual CFFFont CFFFont {
        get {
            if (this.cidFont != null) {
                return this.cidFont;
            } else {
                if (this.t1Font is CFFType1Font) {
                    return (CFFType1Font)this.t1Font;
                } else {
                    return null;
                }
            }
        }
    }

    public virtual IFontBoxFont FontBoxFont {
        get {
            if (this.cidFont != null) {
                return this.cidFont;
            } else {
                return this.t1Font;
            }
        }
    }

    public virtual Type2CharString GetType2CharString(int cid) {
        if (this.cidFont != null) {
            return this.cidFont.GetType2CharString(cid);
        } else {
            if (this.t1Font is CFFType1Font) {
                return ((CFFType1Font)this.t1Font).GetType2CharString(cid);
            } else {
                return null;
            }
        }
    }

    string GetGlyphName(int code) {
        var unicodes = base.parent.ToUnicode(code);
        if (unicodes == null) {
            return ".notdef";
        }
        return UniUtil.GetUniNameOfCodePoint(JavaCompat.CodePointAt(unicodes, 0));
    }

    public override Path2D GetPath(int code) {
        var cid = CodeToCID(code);
        if (this.cid2gid != null && this.isEmbedded) {
            cid = this.cid2gid[cid];
        }
        var charstring = GetType2CharString(cid);
        if (charstring != null) {
            return charstring.Path;
        } else {
            if (this.isEmbedded && this.t1Font is CFFType1Font) {
                return ((CFFType1Font)this.t1Font).GetType2CharString(cid).Path;
            } else {
                return this.t1Font.GetPath(GetGlyphName(code));
            }
        }
    }

    public override Path2D GetNormalizedPath(int code) {
        return GetPath(code);
    }

    public override bool HasGlyph(int code) {
        var cid = CodeToCID(code);
        var charstring = GetType2CharString(cid);
        if (charstring != null) {
            return charstring.GID != 0;
        } else {
            if (this.isEmbedded && this.t1Font is CFFType1Font) {
                return ((CFFType1Font)this.t1Font).GetType2CharString(cid).GID != 0;
            } else {
                return this.t1Font.HasGlyph(GetGlyphName(code));
            }
        }
    }

    public override int CodeToCID(int code) {
        return base.parent.CMap.ToCID(code);
    }

    public override int CodeToGID(int code) {
        var cid = CodeToCID(code);
        if (this.cidFont != null) {
            return this.cidFont.Charset.GetGIDForCID(cid);
        } else {
            return cid;
        }
    }

    public override byte[] Encode(int unicode) {
        throw new NotSupportedException();
    }

    public override byte[] EncodeGlyphId(int glyphId) {
        throw new NotSupportedException();
    }

    public override float GetWidthFromFont(int code) {
        var cid = CodeToCID(code);
        float width;
        if (this.cidFont != null) {
            width = GetType2CharString(cid).Width;
        } else {
            if (this.isEmbedded && this.t1Font is CFFType1Font) {
                width = ((CFFType1Font)this.t1Font).GetType2CharString(cid).Width;
            } else {
                width = this.t1Font.GetWidth(GetGlyphName(code));
            }
        }
        var p = new Point2D(width, (float)0);
        DrawingHelpers.TransformPoint(this.fontMatrixTransform, p, p);
        return (float)p.X;
    }

    public override bool IsEmbedded => this.isEmbedded;

    public override bool IsDamaged => this.isDamaged;

    public override float GetHeight(int code) {
        var cid = CodeToCID(code);
        float height;
        if (!this.glyphHeights.ContainsKey(cid)) {
            height = GetType2CharString(cid).Bounds.Height;
            this.glyphHeights[cid] = height;
        } else {
            height =
                JavaCompat.UnboxObject<float>(JavaCompat.MapGetNullable(this.glyphHeights, cid));
        }
        return height;
    }

    public override float AverageFontWidth {
        get {
            if (this.avgWidth == null) {
                this.avgWidth = AverageCharacterWidth;
            }
            return JavaCompat.UnboxObject<float>(this.avgWidth);
        }
    }

    float AverageCharacterWidth => 500;
}
