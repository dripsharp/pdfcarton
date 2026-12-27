// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDType0Font.java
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
using DripSharp.PdfCarton.Fonts.Cmap;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDType0Font : PDFont, IPDVectorFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDType0Font));

    readonly PDCIDFont descendantFont = null;

    readonly ISet<int> noUnicode;

    readonly IGsubData gsubData = null;

    readonly ICmapLookup cmapLookup = null;

    CMap cMap = null;

    CMap cMapUCS2 = null;

    bool isCMapPredefined = default;

    bool isDescendantCJK = default;

    PDCIDFontType2Embedder embedder = null;

    TrueTypeFont ttf = null;

    public PDType0Font(COSDictionary fontDictionary) : base(fontDictionary) {
        this.noUnicode = new HashSet<int>();

        this.gsubData = GsubDataStatics.NoDataFound;
        this.cmapLookup = null;
        var descendantFonts = base.Dict.GetCOSArray(COSName.DescendantFonts);
        if (descendantFonts == null) {
            throw new IOException("Missing descendant font array");
        }
        if (descendantFonts.Count == 0) {
            throw new IOException("Descendant font array is empty");
        }
        var descendantFontDictBase = descendantFonts.GetObject(0);
        if (descendantFontDictBase is not COSDictionary) {
            throw new IOException("Missing descendant font dictionary");
        }
        var descendantFontDict = (COSDictionary)descendantFontDictBase;
        if (!COSName.Font.Equals(descendantFontDict.GetCOSName(COSName.Type, COSName.Font))) {
            throw new IOException("Missing or wrong type in descendant font dictionary");
        }
        this.descendantFont = PDFontFactory.CreateDescendantFont(descendantFontDict, this);
        ReadEncoding();
        FetchCMapUCS2();
    }

    PDType0Font(
        PDDocument document,
        TrueTypeFont ttf,
        bool embedSubset,
        bool closeTTF,
        bool vertical
    ) {
        this.noUnicode = new HashSet<int>();

        if (vertical) {
            ttf.EnableVerticalSubstitutions();
        }
        this.gsubData = ttf.GsubData;
        this.cmapLookup = ttf.UnicodeCmapLookup;
        this.embedder =
            new PDCIDFontType2Embedder(document, base.Dict, ttf, embedSubset, this, vertical);
        this.descendantFont = this.embedder.CIDFont;
        ReadEncoding();
        FetchCMapUCS2();
        if (closeTTF) {
            if (embedSubset) {
                this.ttf = ttf;
                document.RegisterTrueTypeFontForClosing(ttf);
            } else {
                ttf.Dispose();
            }
        }
    }

    public static PDType0Font Load(PDDocument doc, FileInfo file) {
        return Load(doc, new RandomAccessReadBufferedFile(file), true, false);
    }

    public static PDType0Font Load(PDDocument doc, Stream input) {
        return Load(doc, input, true);
    }

    public static PDType0Font Load(PDDocument doc, Stream input, bool embedSubset) {
        return Load(doc, RandomAccessReadBuffer.CreateBufferFromStream(input), embedSubset, false);
    }

    public static PDType0Font Load(
        PDDocument doc,
        IRandomAccessRead randomAccessRead,
        bool embedSubset,
        bool vertical
    ) {
        return new PDType0Font(
            doc,
            new TTFParser().Parse(randomAccessRead),
            embedSubset,
            true,
            vertical
        );
    }

    public static PDType0Font Load(PDDocument doc, TrueTypeFont ttf, bool embedSubset) {
        return new PDType0Font(doc, ttf, embedSubset, false, false);
    }

    public static PDType0Font LoadVertical(PDDocument doc, FileInfo file) {
        return Load(doc, new RandomAccessReadBufferedFile(file), true, true);
    }

    public static PDType0Font LoadVertical(PDDocument doc, Stream input) {
        return Load(doc, RandomAccessReadBuffer.CreateBufferFromStream(input), true, true);
    }

    public static PDType0Font LoadVertical(PDDocument doc, Stream input, bool embedSubset) {
        return Load(doc, RandomAccessReadBuffer.CreateBufferFromStream(input), embedSubset, true);
    }

    public static PDType0Font LoadVertical(PDDocument doc, TrueTypeFont ttf, bool embedSubset) {
        return new PDType0Font(doc, ttf, embedSubset, false, true);
    }

    public override void AddToSubset(int codePoint) {
        if (!WillBeSubset) {
            throw new InvalidOperationException("This font was created with subsetting disabled");
        }
        this.embedder.AddToSubset(codePoint);
    }

    public virtual void AddGlyphsToSubset(ISet<int> glyphIds) {
        if (!WillBeSubset) {
            throw new InvalidOperationException("This font was created with subsetting disabled");
        }
        this.embedder.AddGlyphIds(glyphIds);
    }

    public override void Subset() {
        if (!WillBeSubset) {
            throw new InvalidOperationException("This font was created with subsetting disabled");
        }
        this.embedder.Subset();
        if (this.ttf != null) {
            this.ttf.Dispose();
            this.ttf = null;
        }
    }

    public override bool WillBeSubset => this.embedder != null && this.embedder.NeedsSubset;

    void ReadEncoding() {
        var encoding = base.Dict.GetDictionaryObject(COSName.Encoding);
        if (encoding is COSName) {
            var encodingName = (COSName)encoding;
            this.cMap = CMapManager.GetPredefinedCMap(encodingName.Value);
            this.isCMapPredefined = true;
        } else {
            if (encoding != null) {
                this.cMap = ReadCMap(encoding);
                if (this.cMap == null) {
                    throw new IOException("Missing required CMap");
                } else {
                    if (!this.cMap.HasCIDMappings) {
                        LOG.LogWarning("Invalid Encoding CMap in font {Name}", Name);
                    }
                }
            }
        }
        var ros = this.descendantFont.CIDSystemInfo;
        if (ros != null) {
            var ordering = ros.Ordering;
            this.isDescendantCJK = "Adobe" == ros.Registry
                && ("GB1" == ordering
                    || "CNS1" == ordering
                    || "Japan1" == ordering
                    || "Korea1" == ordering
                );
        }
    }

    void FetchCMapUCS2() {
        var name = base.Dict.GetCOSName(COSName.Encoding);
        if ((this.isCMapPredefined && !(name == COSName.IdentityH || name == COSName.IdentityV))
            || this.isDescendantCJK
        ) {
            string strName = null;
            if (this.isDescendantCJK) {
                var cidSystemInfo = this.descendantFont.CIDSystemInfo;
                if (cidSystemInfo != null) {
                    strName = $"{cidSystemInfo.Registry}-{cidSystemInfo.Ordering}-{cidSystemInfo.Supplement}";
                }
            } else {
                if (name != null) {
                    strName = name.Value;
                }
            }
            if (strName != null) {
                try {
                    var prdCMap = CMapManager.GetPredefinedCMap(strName);
                    var ucs2Name = $"{prdCMap.Registry}-{prdCMap.Ordering}-UCS2";
                    this.cMapUCS2 = CMapManager.GetPredefinedCMap(ucs2Name);
                } catch (IOException ex) {
                    LOG.LogWarning(
                        ex,
                        "Could not get {StrName} UC2 map for font {Name}",
                        strName,
                        Name
                    );
                }
            }
        }
    }

    public virtual string BaseFont => base.Dict.GetNameAsString(COSName.BaseFont);

    public virtual PDCIDFont DescendantFont => this.descendantFont;

    public virtual CMap CMap => this.cMap;

    public virtual CMap CMapUCS2 => this.cMapUCS2;

    public override PDFontDescriptor FontDescriptor => this.descendantFont.FontDescriptor;

    public override Matrix FontMatrix => this.descendantFont.FontMatrix;

    public override bool IsVertical => this.cMap != null && this.cMap.WMode == 1;

    public override float GetHeight(int code) {
        return this.descendantFont.GetHeight(code);
    }

    protected internal override byte[] Encode(int unicode) {
        return this.descendantFont.Encode(unicode);
    }

    public override bool HasExplicitWidth(int code) {
        return this.descendantFont.HasExplicitWidth(code);
    }

    public override float AverageFontWidth => this.descendantFont.AverageFontWidth;

    public override Vector GetPositionVector(int code) {
        return this.descendantFont.GetPositionVector(code).Scale(-1 / 1000.0F);
    }

    public override Vector GetDisplacement(int code) {
        if (IsVertical) {
            return new Vector(
                0,
                this.descendantFont.GetVerticalDisplacementVectorY(code) / 1000.0F
            );
        } else {
            return base.GetDisplacement(code);
        }
    }

    public override float GetWidth(int code) {
        return this.descendantFont.GetWidth(code);
    }

    protected internal override float GetStandard14Width(int code) {
        throw new NotSupportedException("not supported");
    }

    public override float GetWidthFromFont(int code) {
        return this.descendantFont.GetWidthFromFont(code);
    }

    public override bool IsEmbedded => this.descendantFont.IsEmbedded;

    public override string ToUnicode(int code) {
        var unicode = base.ToUnicode(code);
        if (unicode != null) {
            return unicode;
        }
        if (ToUnicodeCMap != null && !this.isCMapPredefined) {
            return JavaCompat.CodePointToString((char)code);
        }
        if ((this.isCMapPredefined || this.isDescendantCJK) && this.cMapUCS2 != null) {
            var cid = CodeToCID(code);
            return this.cMapUCS2.ToUnicode(cid);
        }
        if (this.descendantFont is PDCIDFontType2) {
            var font = ((PDCIDFontType2)this.descendantFont).TrueTypeFont;
            if (font != null) {
                try {
                    var cmap = font.GetUnicodeCmapLookup(false);
                    if (cmap != null) {
                        int gid;
                        if (this.descendantFont.IsEmbedded) {
                            gid = this.descendantFont.CodeToGID(code);
                        } else {
                            gid = this.descendantFont.CodeToCID(code);
                        }
                        var codes = cmap.GetCharCodes(gid);
                        if (codes != null && codes.Count > 0) {
                            return JavaCompat.CodePointToString((char)codes[0]);
                        }
                    }
                } catch (IOException e) {
                    LOG.LogWarning(e, "get unicode from font cmap fail");
                }
            }
        }
        if (LOG.IsEnabled(LogLevel.Warning) && !this.noUnicode.Contains(code)) {
            var cid = $"CID+{CodeToCID(code)}";
            LOG.LogWarning("No Unicode mapping for {Cid} ({Code}) in font {Name}", cid, code, Name);
            this.noUnicode.Add(code);
        }
        return null;
    }

    public override string Name => BaseFont;

    public override BoundingBox BoundingBox => this.descendantFont.BoundingBox;

    public override int ReadCode(Stream @in) {
        if (this.cMap == null) {
            throw new IOException("required cmap is null");
        }
        return this.cMap.ReadCode(@in);
    }

    public virtual int CodeToCID(int code) {
        return this.descendantFont.CodeToCID(code);
    }

    public virtual int CodeToGID(int code) {
        return this.descendantFont.CodeToGID(code);
    }

    public override bool IsStandard14 => false;

    public override bool IsDamaged => this.descendantFont.IsDamaged;

    public override string ToString() {
        string descendant = null;
        if (DescendantFont != null) {
            descendant = ((object)DescendantFont).GetType().Name;
        }
        return $"{((object)this).GetType().Name}/{descendant}, PostScript name: {BaseFont}";
    }

    public virtual Path2D GetPath(int code) {
        return this.descendantFont.GetPath(code);
    }

    public virtual Path2D GetNormalizedPath(int code) {
        return this.descendantFont.GetNormalizedPath(code);
    }

    public virtual bool HasGlyph(int code) {
        return this.descendantFont.HasGlyph(code);
    }

    public virtual IGsubData GsubData => this.gsubData;

    public virtual byte[] EncodeGlyphId(int glyphId) {
        return this.descendantFont.EncodeGlyphId(glyphId);
    }

    public virtual ICmapLookup CmapLookup => this.cmapLookup;
}
