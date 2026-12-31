// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDCIDFontType2.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDCIDFontType2 : PDCIDFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDCIDFontType2));

    readonly TrueTypeFont ttf = null;

    readonly OpenTypeFont otf = null;

    readonly int[] cid2gid = null;

    readonly bool isEmbedded = default;

    readonly bool isDamaged = default;

    readonly ICmapLookup cmap = null;

    Matrix fontMatrix = null;

    BoundingBox fontBBox = null;

    readonly ISet<int> noMapping;

    public PDCIDFontType2(COSDictionary fontDictionary, PDType0Font parent)
        : this(fontDictionary, parent, (TrueTypeFont)null) { }

    public PDCIDFontType2(
        COSDictionary fontDictionary,
        PDType0Font parent,
        TrueTypeFont trueTypeFont
    )
        : base(fontDictionary, parent) {
        this.noMapping = new HashSet<int>();

        var fd = FontDescriptor;
        if (trueTypeFont != null) {
            this.ttf = trueTypeFont;
            this.otf = trueTypeFont is OpenTypeFont && ((OpenTypeFont)trueTypeFont).IsSupportedOTF
                ? (OpenTypeFont)trueTypeFont
                : (OpenTypeFont)null;
            this.isEmbedded = true;
            this.isDamaged = false;
        } else {
            bool fontIsDamaged = false;
            TrueTypeFont ttfFont = null;
            PDStream stream = null;
            if (fd != null) {
                stream = fd.FontFile2;
                if (stream == null) {
                    stream = fd.FontFile3;
                }
                if (stream == null) {
                    stream = fd.FontFile;
                }
            }
            if (stream != null) {
                try {
                    var view = stream.COSObject.CreateView();
                    var ttfParser = GetParser(view, true);
                    ttfFont = ttfParser.Parse(view);
                    ttfFont.Dispose();
                } catch (IOException e) when (e is not PageLimitException) {
                    fontIsDamaged = true;
                    LOG.LogWarning(e, "Could not read embedded OTF for font {BaseFont}", BaseFont);
                }
                if (ttfFont is OpenTypeFont && !((OpenTypeFont)ttfFont).IsSupportedOTF) {
                    ttfFont = null;
                    fontIsDamaged = true;
                    LOG.LogWarning(
                        "Found an OpenType font using CFF2 outlines which are not supported {FontName}",
                        fd.FontName
                    );
                }
            }
            this.isEmbedded = ttfFont != null;
            this.isDamaged = fontIsDamaged;
            if (ttfFont == null) {
                ttfFont = FindFontOrSubstitute();
            }
            this.otf = ttfFont is OpenTypeFont && ((OpenTypeFont)ttfFont).IsSupportedOTF
                ? (OpenTypeFont)ttfFont
                : (OpenTypeFont)null;
            this.ttf = ttfFont;
        }
        this.cmap = this.ttf.GetUnicodeCmapLookup(false);
        this.cid2gid = ReadCIDToGIDMap();
    }

    TrueTypeFont FindFontOrSubstitute() {
        TrueTypeFont ttfFont;
        var mapping = FontMappers.Instance.GetCIDFont(BaseFont, FontDescriptor, CIDSystemInfo);
        if (mapping.IsCIDFont) {
            ttfFont = mapping.Font;
        } else {
            ttfFont = (TrueTypeFont)mapping.TrueTypeFont;
            if (ttfFont == null) {
                throw new IOException("mapping.getTrueTypeFont() returns null, please report");
            }
        }
        if (mapping.IsFallback) {
            LOG.LogWarning(
                "Using fallback font {TtfFontName} for CID-keyed TrueType font {BaseFont}",
                ttfFont.Name,
                BaseFont
            );
        }
        return ttfFont;
    }

    public override Matrix FontMatrix {
        get {
            if (this.fontMatrix == null) {
                this.fontMatrix = new Matrix(0.001F, 0, 0, 0.001F, 0, 0);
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
        return this.ttf.FontBBox;
    }

    public override int CodeToCID(int code) {
        var cMap = base.parent.CMap;
        if (!cMap.HasCIDMappings && cMap.HasUnicodeMappings) {
            var unicode = cMap.ToUnicode(code);
            if (unicode != null) {
                return JavaCompat.CodePointAt(unicode, 0);
            }
        }
        return cMap.ToCID(code);
    }

    public override int CodeToGID(int code) {
        if (!this.isEmbedded) {
            var name = Name;
            if (this.cid2gid != null && !this.isDamaged && name != null && name == this.ttf.Name) {
                LOG.LogWarning("Using non-embedded GIDs in font {Name}", Name);
                var cid = CodeToCID(code);
                if (cid < this.cid2gid.Length) {
                    return this.cid2gid[cid];
                } else {
                    return 0;
                }
            } else {
                var unicode = base.parent.ToUnicode(code);
                if (unicode == null) {
                    if (!this.noMapping.Contains(code)) {
                        this.noMapping.Add(code);
                        LOG.LogWarning(
                            "Failed to find a character mapping for {Code} in {Name}",
                            code,
                            Name
                        );
                    }
                    return CodeToCID(code);
                } else {
                    if (unicode.Length > 1) {
                        LOG.LogWarning(
                            "Trying to map multi-byte character using 'cmap', result will be poor"
                        );
                    }
                }
                return this.cmap.GetGlyphId(JavaCompat.CodePointAt(unicode, 0));
            }
        } else {
            var cid = CodeToCID(code);
            if (this.cid2gid != null) {
                if (cid < this.cid2gid.Length) {
                    return this.cid2gid[cid];
                } else {
                    return 0;
                }
            } else {
                if (this.otf != null && this.otf.IsPostScript) {
                    return cid;
                }
                return cid < this.ttf.NumberOfGlyphs ? cid : 0;
            }
        }
    }

    public override float GetHeight(int code) {
        return (this.ttf.HorizontalHeader.Ascender + -this.ttf.HorizontalHeader.Descender)
            / (float)this.ttf.UnitsPerEm;
    }

    public override float GetWidthFromFont(int code) {
        var gid = CodeToGID(code);
        float width = this.ttf.GetAdvanceWidth(gid);
        var unitsPerEM = this.ttf.UnitsPerEm;
        if (unitsPerEM != 1000) {
            width *= 1000.0F / unitsPerEM;
        }
        return width;
    }

    public override byte[] Encode(int unicode) {
        int cid = -1;
        if (this.isEmbedded) {
            if (base.parent.CMap.Name.StartsWith("Identity-", StringComparison.Ordinal)) {
                if (this.cmap != null) {
                    cid = this.cmap.GetGlyphId(unicode);
                }
            } else {
                if (base.parent.CMapUCS2 != null) {
                    cid = base.parent.CMapUCS2.ToCID(unicode);
                }
            }
            if (cid == -1) {
                var toUnicodeCMap = base.parent.ToUnicodeCMap;
                if (toUnicodeCMap != null) {
                    var codes = toUnicodeCMap.GetCodesFromUnicode(
                        JavaCompat.CodePointToString((char)unicode)
                    );
                    if (codes != null) {
                        return codes;
                    }
                }
                cid = 0;
            }
        } else {
            cid = this.cmap.GetGlyphId(unicode);
        }
        if (cid == 0) {
            throw new ArgumentException(
                JavaCompat.JavaStringFormat(
                    "No glyph for U+%04X (%c) in font %s",
                    unicode,
                    (char)unicode,
                    Name
                )
            );
        }
        return EncodeGlyphId(cid);
    }

    public override byte[] EncodeGlyphId(int glyphId) {
        return new byte[] { (byte)((glyphId >> 8) & 255), (byte)(glyphId & 255) };
    }

    public override bool IsEmbedded => this.isEmbedded;

    public override bool IsDamaged => this.isDamaged;

    public virtual TrueTypeFont TrueTypeFont => this.ttf;

    public override Path2D GetPath(int code) {
        if (this.otf != null && this.otf.IsPostScript) {
            var path = GetPathFromOutlines(code);
            return path == null ? PathHelpers.CreatePath() : path;
        }
        var gid = CodeToGID(code);
        var glyph = this.ttf.Glyph.GetGlyph(gid);
        if (glyph != null) {
            return glyph.Path;
        }
        return PathHelpers.CreatePath();
    }

    public override Path2D GetNormalizedPath(int code) {
        Path2D path = null;
        if (this.otf != null && this.otf.IsPostScript) {
            path = GetPathFromOutlines(code);
        } else {
            var gid = CodeToGID(code);
            path = GetPath(code);
            if (gid == 0 && !IsEmbedded) {
                path = null;
            }
        }
        if (path == null) {
            return PathHelpers.CreatePath();
        }
        if (this.ttf.UnitsPerEm != 1000) {
            var scale = 1000.0F / this.ttf.UnitsPerEm;
            path = PathHelpers.ClonePath(path);
            PathHelpers.TransformPath(path, DrawingHelpers.Scale(scale, scale));
        }
        return path;
    }

    Path2D GetPathFromOutlines(int code) {
        var cffFont = this.otf.RequiredCFFFont;
        var gid = CodeToGID(code);
        var type2CharString = cffFont.GetType2CharString(gid);
        return type2CharString != null ? type2CharString.Path : (Path2D)null;
    }

    public override bool HasGlyph(int code) {
        return CodeToGID(code) != 0;
    }

    TTFParser GetParser(IRandomAccessRead randomAccessRead, bool isEmbedded) {
        var startPos = randomAccessRead.Position;
        var tagBytes = new byte[4];
        var remainingBytes = tagBytes.Length;
        int amountRead;
        while ((amountRead = randomAccessRead.Read(
                    tagBytes,
                    tagBytes.Length - remainingBytes,
                    remainingBytes
                )
            ) > 0
        ) {
            remainingBytes -= amountRead;
        }
        randomAccessRead.Seek(startPos);
        if ("OTTO" == JavaCompat.NewString(tagBytes, JavaStandardCharsets.USASCII)) {
            return new OTFParser(isEmbedded);
        } else {
            return new TTFParser(isEmbedded);
        }
    }
}
