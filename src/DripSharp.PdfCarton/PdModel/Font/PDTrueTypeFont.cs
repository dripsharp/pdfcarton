// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDTrueTypeFont.java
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
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDTrueTypeFont : PDSimpleFont, IPDVectorFont {
    static readonly ILogger LOG;

    const int START_RANGE_F000 = 61440;

    const int START_RANGE_F100 = 61696;

    const int START_RANGE_F200 = 61952;

    static readonly IDictionary<string, int> INVERTED_MACOS_ROMAN;

    static PDTrueTypeFont() {
        LOG = PdfCartonLogger.For(typeof(PDTrueTypeFont));
        INVERTED_MACOS_ROMAN = JavaCompat.NewJavaDictionary<string, int>(250);
        {
            JavaCompat.ForEach(
                MacOSRomanEncoding.Instance.CodeToNameMap,
                (key, value) => JavaCompat.MapPutIfAbsent(INVERTED_MACOS_ROMAN, value, key)
            );
        }
    }

    readonly TrueTypeFont ttf = null;

    readonly OpenTypeFont otf = null;

    readonly bool isEmbedded = default;

    readonly bool isDamaged = default;

    CmapSubtable cmapWinUnicode;

    CmapSubtable cmapWinSymbol;

    CmapSubtable cmapMacRoman;

    bool cmapInitialized;

    readonly IDictionary<int, int> gidToCode;

    BoundingBox fontBBox = null;

    public PDTrueTypeFont(COSDictionary fontDictionary) : base(fontDictionary) {
        this.cmapWinUnicode = null;
        this.cmapWinSymbol = null;
        this.cmapMacRoman = null;
        this.cmapInitialized = false;
        this.gidToCode = JavaCompat.NewJavaDictionary<int, int>();

        TrueTypeFont ttfFont = null;
        bool fontIsDamaged = false;
        if (FontDescriptor != null) {
            var fd = base.FontDescriptor;
            var ff2Stream = fd.FontFile2;
            if (ff2Stream != null) {
                IRandomAccessRead view = null;
                try {
                    view = ff2Stream.COSObject.CreateView();
                    var ttfParser = GetParser(view, true);
                    ttfFont = ttfParser.Parse(view);
                    ttfFont.Dispose();
                } catch (IOException e) when (e is not PageLimitException) {
                    LOG.LogWarning(e, "Could not read embedded TTF for font {BaseFont}", BaseFont);
                    fontIsDamaged = true;
                    IOUtils.CloseQuietly(view);
                }
            }
        }
        this.isEmbedded = ttfFont != null;
        this.isDamaged = fontIsDamaged;
        if (ttfFont == null) {
            var mapping = FontMappers.Instance.GetTrueTypeFont(BaseFont, FontDescriptor);
            ttfFont = mapping.Font;
            if (mapping.IsFallback) {
                LOG.LogWarning("Using fallback font {TtfFont} for {BaseFont}", ttfFont, BaseFont);
            }
        }
        this.otf = ttfFont is OpenTypeFont && ((OpenTypeFont)ttfFont).IsSupportedOTF
            ? (OpenTypeFont)ttfFont
            : (OpenTypeFont)null;
        this.ttf = ttfFont;
        ReadEncoding();
    }

    PDTrueTypeFont(PDDocument document, TrueTypeFont ttf, Encoding encoding, bool closeTTF) {
        this.cmapWinUnicode = null;
        this.cmapWinSymbol = null;
        this.cmapMacRoman = null;
        this.cmapInitialized = false;
        this.gidToCode = JavaCompat.NewJavaDictionary<int, int>();

        var embedder = new PDTrueTypeFontEmbedder(document, base.Dict, ttf, encoding);
        this.encoding = encoding;
        this.ttf = ttf;
        this.otf = null;
        FontDescriptor = embedder.FontDescriptor;
        this.isEmbedded = true;
        this.isDamaged = false;
        base.glyphList = GlyphList.AdobeGlyphList;
        if (closeTTF) {
            ttf.Dispose();
        }
    }

    public static PDTrueTypeFont Load(PDDocument doc, FileInfo file, Encoding encoding) {
        return Load(doc, new RandomAccessReadBufferedFile(file), encoding);
    }

    public static PDTrueTypeFont Load(PDDocument doc, Stream input, Encoding encoding) {
        return Load(doc, RandomAccessReadBuffer.CreateBufferFromStream(input), encoding);
    }

    public static PDTrueTypeFont Load(PDDocument doc, TrueTypeFont ttf, Encoding encoding) {
        return new PDTrueTypeFont(doc, ttf, encoding, false);
    }

    public static PDTrueTypeFont Load(
        PDDocument doc,
        IRandomAccessRead randomAccessRead,
        Encoding encoding
    ) {
        return new PDTrueTypeFont(doc, new TTFParser().Parse(randomAccessRead), encoding, true);
    }

    public string BaseFont => base.Dict.GetNameAsString(COSName.BaseFont);

    protected internal override Encoding ReadEncodingFromFont() {
        if (!IsEmbedded && Standard14AFM != null) {
            return new Type1Encoding(Standard14AFM);
        } else {
            if (JavaCompat.Equals(false, SymbolicFlag)) {
                return StandardEncoding.Instance;
            }
            var standard14Name = Standard14Fonts.GetMappedFontName(Name);
            if (IsStandard14
                && standard14Name != Standard14Fonts.FontName.Symbol
                && standard14Name != Standard14Fonts.FontName.ZapfDingbats
            ) {
                return StandardEncoding.Instance;
            }
            var post = this.ttf.PostScript;
            IDictionary<int, string> codeToName = JavaCompat.NewJavaDictionary<int, string>();
            for (int code = 0; code <= 256; code++) {
                var gid = CodeToGID(code);
                if (gid > 0) {
                    string name = null;
                    if (post != null) {
                        name = post.GetName(gid);
                    }
                    if (name == null) {
                        name = JavaCompat.StringValueOf(gid);
                    }
                    codeToName[code] = name;
                }
            }
            return new BuiltInEncoding(codeToName);
        }
    }

    public override int ReadCode(Stream @in) {
        return JavaCompat.InputStreamRead(@in);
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
            if (bbox != null) {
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

    public override bool IsDamaged => this.isDamaged;

    public virtual TrueTypeFont TrueTypeFont => this.ttf;

    public override float GetWidthFromFont(int code) {
        var gid = CodeToGID(code);
        float width = this.ttf.GetAdvanceWidth(gid);
        float unitsPerEM = this.ttf.UnitsPerEm;
        if (JavaCompat.CompareFloat(unitsPerEM, 1000) != 0) {
            width *= 1000.0F / unitsPerEM;
        }
        return width;
    }

    public override float GetHeight(int code) {
        var gid = CodeToGID(code);
        var glyph = this.ttf.Glyph.GetGlyph(gid);
        if (glyph != null) {
            return glyph.BoundingBox.Height;
        }
        return 0;
    }

    protected internal override byte[] Encode(int unicode) {
        if (base.encoding != null) {
            if (!base.encoding.Contains(GlyphList.CodePointToName(unicode))) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat(
                        "U+%04X is not available in font %s encoding: %s",
                        unicode,
                        Name,
                        base.encoding.EncodingName
                    )
                );
            }
            var name = GlyphList.CodePointToName(unicode);
            var inverted = base.encoding.NameToCodeMap;
            if (!this.ttf.HasGlyph(name)) {
                var uniName = UniUtil.GetUniNameOfCodePoint(unicode);
                if (!this.ttf.HasGlyph(uniName)) {
                    throw new ArgumentException(
                        JavaCompat.JavaStringFormat("No glyph for U+%04X in font %s", unicode, Name)
                    );
                }
            }
            var code = JavaCompat.UnboxObject<int>(JavaCompat.MapGetNullable(inverted, name));
            return new byte[] { (byte)code };
        } else {
            var name = GlyphList.CodePointToName(unicode);
            if (!this.ttf.HasGlyph(name)) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat("No glyph for U+%04X in font %s", unicode, Name)
                );
            }
            var gid = this.ttf.NameToGID(name);
            var code = JavaCompat.MapGetNullable(GetGIDToCode(), gid);
            if (code == null) {
                throw new ArgumentException(
                    JavaCompat.JavaStringFormat(
                        "U+%04X is not available in font %s encoding",
                        unicode,
                        Name
                    )
                );
            }
            return new byte[] { (byte)(int)code };
        }
    }

    protected internal virtual IDictionary<int, int> GetGIDToCode() {
        if (this.gidToCode.Count > 0) {
            return this.gidToCode;
        }
        for (int code = 0; code <= 255; code++) {
            var gid = CodeToGID(code);
            JavaCompat.MapPutIfAbsent(this.gidToCode, gid, code);
        }
        return this.gidToCode;
    }

    public override bool IsEmbedded => this.isEmbedded;

    public virtual Path2D GetPath(int code) {
        if (this.otf != null && this.otf.IsPostScript) {
            var path = GetPathFromOutlines(code);
            return path == null ? PathHelpers.CreatePath() : path;
        }
        var gid = CodeToGID(code);
        var glyphTable = this.ttf.Glyph;
        if (glyphTable == null) {
            throw new IOException($"glyf table is missing in font {Name}, please report this file");
        }
        var glyph = glyphTable.GetGlyph(gid);
        if (glyph == null) {
            return PathHelpers.CreatePath();
        } else {
            return glyph.Path;
        }
    }

    public override Path2D GetPath(string name) {
        var gid = this.ttf.NameToGID(name);
        if (gid == 0) {
            try {
                gid = JavaCompat.ParseInt(name, 10);
                if (gid > this.ttf.NumberOfGlyphs) {
                    gid = 0;
                }
            } catch (JavaNumberFormatException) {
                gid = 0;
            }
        }
        if (gid == 0) {
            return PathHelpers.CreatePath();
        }
        var glyph = this.ttf.Glyph.GetGlyph(gid);
        if (glyph != null) {
            return glyph.Path;
        } else {
            return PathHelpers.CreatePath();
        }
    }

    public virtual Path2D GetNormalizedPath(int code) {
        Path2D path = null;
        if (this.otf != null && this.otf.IsPostScript) {
            path = GetPathFromOutlines(code);
        } else {
            var gid = CodeToGID(code);
            path = GetPath(code);
            if (gid == 0 && !IsEmbedded && !IsStandard14) {
                path = null;
            }
        }
        if (path == null) {
            return PathHelpers.CreatePath();
        }
        if (this.ttf.UnitsPerEm != 1000) {
            var scale = 1000.0F / this.ttf.UnitsPerEm;
            PathHelpers.TransformPath(path, DrawingHelpers.Scale(scale, scale));
        }
        return path;
    }

    Path2D GetPathFromOutlines(int code) {
        var cffFont = this.otf.RequiredCFFFont;
        var name = Encoding.GetName(code);
        var sid = cffFont.Charset.GetSID(name);
        var gid = cffFont.Charset.GetGIDForSID(sid);
        var type2CharString = cffFont.GetType2CharString(gid);
        return type2CharString != null ? type2CharString.Path : (Path2D)null;
    }

    public override bool HasGlyph(string name) {
        var gid = this.ttf.NameToGID(name);
        return !(gid == 0 || gid >= this.ttf.MaximumProfile.NumGlyphs);
    }

    public override IFontBoxFont FontBoxFont => this.ttf;

    public virtual bool HasGlyph(int code) {
        return CodeToGID(code) != 0;
    }

    public virtual int CodeToGID(int code) {
        ExtractCmapTable();
        int gid = 0;
        if (!IsSymbolic) {
            var name = base.encoding.GetName(code);
            if (".notdef" == name) {
                return 0;
            } else {
                if (this.cmapWinUnicode != null) {
                    var unicode = GlyphList.AdobeGlyphList.ToUnicode(name);
                    if (unicode != null) {
                        var uni = JavaCompat.CodePointAt(unicode, 0);
                        gid = this.cmapWinUnicode.GetGlyphId(uni);
                    }
                }
                if (gid == 0 && this.cmapMacRoman != null) {
                    var macCode = JavaCompat.MapGetNullable(INVERTED_MACOS_ROMAN, name);
                    if (macCode != null) {
                        gid = this.cmapMacRoman.GetGlyphId(macCode.Value);
                    }
                }
                if (gid == 0) {
                    gid = this.ttf.NameToGID(name);
                }
            }
        } else {
            if (this.cmapWinUnicode != null) {
                if (base.encoding is WinAnsiEncoding || base.encoding is MacRomanEncoding) {
                    var name = base.encoding.GetName(code);
                    if (".notdef" == name) {
                        return 0;
                    }
                    var unicode = GlyphList.AdobeGlyphList.ToUnicode(name);
                    if (unicode != null) {
                        var uni = JavaCompat.CodePointAt(unicode, 0);
                        gid = this.cmapWinUnicode.GetGlyphId(uni);
                    }
                } else {
                    gid = this.cmapWinUnicode.GetGlyphId(code);
                }
            }
            if (gid == 0 && this.cmapWinSymbol != null) {
                gid = this.cmapWinSymbol.GetGlyphId(code);
                if (code >= 0 && code <= 255) {
                    if (gid == 0) {
                        gid = this.cmapWinSymbol.GetGlyphId(code + START_RANGE_F000);
                    }
                    if (gid == 0) {
                        gid = this.cmapWinSymbol.GetGlyphId(code + START_RANGE_F100);
                    }
                    if (gid == 0) {
                        gid = this.cmapWinSymbol.GetGlyphId(code + START_RANGE_F200);
                    }
                }
            }
            if (gid == 0 && this.cmapMacRoman != null) {
                gid = this.cmapMacRoman.GetGlyphId(code);
            }
        }
        return gid;
    }

    void ExtractCmapTable() {
        if (this.cmapInitialized) {
            return;
        }
        var cmapTable = this.ttf.Cmap;
        if (cmapTable != null) {
            var cmaps = cmapTable.Cmaps;
            foreach (var cmap in cmaps) {
                if (CmapTable.PlatformWindows == cmap.PlatformId) {
                    if (CmapTable.EncodingWinUnicodeBmp == cmap.PlatformEncodingId) {
                        this.cmapWinUnicode = cmap;
                    } else {
                        if (CmapTable.EncodingWinSymbol == cmap.PlatformEncodingId) {
                            this.cmapWinSymbol = cmap;
                        }
                    }
                } else {
                    if (CmapTable.PlatformMacintosh == cmap.PlatformId
                        && CmapTable.EncodingMacRoman == cmap.PlatformEncodingId
                    ) {
                        this.cmapMacRoman = cmap;
                    } else {
                        if (CmapTable.PlatformUnicode == cmap.PlatformId
                            && CmapTable.EncodingUnicode10 == cmap.PlatformEncodingId
                        ) {
                            this.cmapWinUnicode = cmap;
                        } else {
                            if (CmapTable.PlatformUnicode == cmap.PlatformId
                                && CmapTable.EncodingUnicode20Bmp == cmap.PlatformEncodingId
                            ) {
                                this.cmapWinUnicode = cmap;
                            }
                        }
                    }
                }
            }
        }
        this.cmapInitialized = true;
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
