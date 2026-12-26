// Mechanically translated from: org/apache/pdfbox/pdmodel/font/TrueTypeEmbedder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

abstract class TrueTypeEmbedder : Subsetter {
    const int ITALIC = 1;

    const int OBLIQUE = 512;

    const string BASE25 = "BCDEFGHIJKLMNOPQRSTUVWXYZ";

    static readonly IList<string> TABLES = JavaCompat.AsList(
        "head",
        "hhea",
        "loca",
        "maxp",
        "cvt ",
        "prep",
        "glyf",
        "hmtx",
        "fpgm",
        "gasp"
    );

    readonly PDDocument document = null;

    protected internal TrueTypeFont Ttf = null;

    protected internal PDFontDescriptor fontDescriptor = null;

    protected internal readonly CmapLookup CmapLookup = null;

    readonly ISet<int> subsetCodePoints = new HashSet<int>();

    readonly bool embedSubset = default;

    readonly ISet<int> allGlyphIds = new HashSet<int>();

    internal TrueTypeEmbedder(
        PDDocument document,
        COSDictionary dict,
        TrueTypeFont ttf,
        bool embedSubset
    ) {
        this.document = document;
        this.embedSubset = embedSubset;
        this.Ttf = ttf;
        this.fontDescriptor = CreateFontDescriptor(ttf);
        if (!IsEmbeddingPermitted(ttf)) {
            throw new IOException("This font does not permit embedding");
        }
        if (!embedSubset) {
            var @is = ttf.GetOriginalData();
            var b = new byte[4];
            JavaCompat.InputStreamMark(@is, b.Length);
            if (JavaCompat.InputStreamRead(@is, b) == b.Length
                && JavaCompat.NewString(b, JavaStandardCharsets.USASCII) == "ttcf"
            ) {
                @is.Dispose();
                throw new IOException("Full embedding of TrueType font collections not supported");
            }
            if (JavaCompat.InputStreamMarkSupported(@is)) {
                JavaCompat.InputStreamReset(@is);
            } else {
                @is.Dispose();
                @is = ttf.GetOriginalData();
            }
            var stream = new PDStream(document, @is, COSName.FlateDecode);
            stream.COSObject.SetLong(COSName.Length1, ttf.OriginalDataSize);
            this.fontDescriptor.FontFile2 = stream;
        }
        dict.SetName(COSName.BaseFont, ttf.Name);
        this.CmapLookup = ttf.UnicodeCmapLookup;
    }

    public void BuildFontFile2(Stream ttfStream) {
        var stream = new PDStream(this.document, ttfStream, COSName.FlateDecode);
        using (Stream input = stream.CreateInputStream()) {
            this.Ttf = new TTFParser().ParseEmbedded(input);
            if (!IsEmbeddingPermitted(this.Ttf)) {
                throw new IOException("This font does not permit embedding");
            }
            if (this.fontDescriptor == null) {
                this.fontDescriptor = CreateFontDescriptor(this.Ttf);
            }
        }
        stream.COSObject.SetLong(COSName.Length1, this.Ttf.OriginalDataSize);
        this.fontDescriptor.FontFile2 = stream;
    }

    internal bool IsEmbeddingPermitted(TrueTypeFont ttf) {
        var os2 = ttf.OS2Windows;
        if (os2 != null) {
            int fsType = os2.FsType;
            var maskedFsType = fsType & 15;
            if (maskedFsType == OS2WindowsMetricsTable.FstypeRestricted) {
                return false;
            } else {
                if ((fsType & OS2WindowsMetricsTable.FstypeBitmapOnly)
                    == OS2WindowsMetricsTable.FstypeBitmapOnly
                ) {
                    return false;
                }
            }
        }
        return true;
    }

    bool IsSubsettingPermitted(TrueTypeFont ttf) {
        var os2 = ttf.OS2Windows;
        if (os2 != null) {
            int fsType = os2.FsType;
            if ((fsType & OS2WindowsMetricsTable.FstypeNoSubsetting)
                == OS2WindowsMetricsTable.FstypeNoSubsetting
            ) {
                return false;
            }
        }
        return true;
    }

    PDFontDescriptor CreateFontDescriptor(TrueTypeFont ttf) {
        var ttfName = ttf.Name;
        var os2 = ttf.OS2Windows;
        if (os2 == null) {
            throw new IOException($"os2 table is missing in font {ttfName}");
        }
        var post = ttf.PostScript;
        if (post == null) {
            throw new IOException($"post table is missing in font {ttfName}");
        }
        var fd = new PDFontDescriptor();
        fd.FontName = ttfName;
        var hhea = ttf.HorizontalHeader;
        fd.IsFixedPitch = post.IsFixedPitch > 0 || hhea.NumberOfHMetrics == 1;
        var fsSelection = os2.FsSelection;
        fd.IsItalic = (fsSelection & (ITALIC | OBLIQUE)) != 0;
        switch (os2.FamilyClass) {
            case var __case_218_18_0
                when __case_218_18_0 == OS2WindowsMetricsTable.FamilyClassClaredonSerifs:
            case var __case_219_18_0
                when __case_219_18_0 == OS2WindowsMetricsTable.FamilyClassFreeformSerifs:
            case var __case_220_18_0
                when __case_220_18_0 == OS2WindowsMetricsTable.FamilyClassModernSerifs:
            case var __case_221_18_0
                when __case_221_18_0 == OS2WindowsMetricsTable.FamilyClassOldstyleSerifs:
            case var __case_222_18_0
                when __case_222_18_0 == OS2WindowsMetricsTable.FamilyClassSlabSerifs:
                fd.IsSerif = true;
                break;
            case var __case_225_18_0
                when __case_225_18_0 == OS2WindowsMetricsTable.FamilyClassScripts:
                fd.IsScript = true;
                break;
            default:
                break;
        }
        fd.FontWeight = os2.WeightClass;
        fd.IsSymbolic = true;
        fd.IsNonSymbolic = false;
        fd.ItalicAngle = post.ItalicAngle;
        var header = ttf.Header;
        var rect = new PDRectangle();
        var scaling = 1000.0F / header.UnitsPerEm;
        rect.LowerLeftX = header.XMin * scaling;
        rect.LowerLeftY = header.YMin * scaling;
        rect.UpperRightX = header.XMax * scaling;
        rect.UpperRightY = header.YMax * scaling;
        fd.FontBoundingBox = rect;
        fd.Ascent = hhea.Ascender * scaling;
        fd.Descent = hhea.Descender * scaling;
        if (os2.Version >= 1.2D) {
            fd.CapHeight = os2.CapHeight * scaling;
            fd.XHeight = os2.Height * scaling;
        } else {
            var capHPath = ttf.GetPath("H");
            if (capHPath != null) {
                fd.CapHeight = JavaCompat.MathRound(capHPath.Bounds.Bottom) * scaling;
            } else {
                fd.CapHeight = (os2.TypoAscender + os2.TypoDescender) * scaling;
            }
            var xPath = ttf.GetPath("x");
            if (xPath != null) {
                fd.XHeight = JavaCompat.MathRound(xPath.Bounds.Bottom) * scaling;
            } else {
                fd.XHeight = os2.TypoAscender / 2.0F * scaling;
            }
        }
        fd.StemV = fd.FontBoundingBox.Width * 0.13F;
        return fd;
    }

    public virtual PDFontDescriptor FontDescriptor => this.fontDescriptor;

    public virtual void AddToSubset(int codePoint) {
        this.subsetCodePoints.Add(codePoint);
    }

    internal virtual ISet<int> SubsetCodePoints => this.subsetCodePoints;

    public virtual void AddGlyphIds(ISet<int> glyphIds) {
        JavaCompat.AddAll(this.allGlyphIds, glyphIds);
    }

    public virtual void Subset() {
        if (!IsSubsettingPermitted(this.Ttf)) {
            throw new IOException("This font does not permit subsetting");
        }
        if (!this.embedSubset) {
            throw new InvalidOperationException("Subsetting is disabled");
        }
        var subsetter = new TTFSubsetter(this.Ttf, TABLES);
        subsetter.AddAll(this.subsetCodePoints);
        subsetter.ForceInvisible((int)'\u200B');
        subsetter.ForceInvisible((int)'\u200C');
        subsetter.ForceInvisible((int)'\u2060');
        subsetter.ForceInvisible((int)'\uFEFF');
        if (this.allGlyphIds.Count > 0) {
            subsetter.AddGlyphIds(this.allGlyphIds);
        }
        var gidToCid = subsetter.GetGIDMap();
        var tag = GetTag(gidToCid);
        subsetter.SetPrefix(tag);
        var @out = new JavaByteArrayOutputStream();
        subsetter.WriteToStream(@out);
        BuildSubset(JavaCompat.NewMemoryStream(@out.ToArray()), tag, gidToCid);
        this.Ttf.Dispose();
    }

    public virtual bool NeedsSubset => this.embedSubset;

    protected internal abstract void BuildSubset(
        Stream ttfSubset,
        string tag,
        IDictionary<int, int> gidToCid
    );

    public virtual string GetTag(IDictionary<int, int> gidToCid) {
        long num = Math.Abs(JavaCompat.HashCode(gidToCid));
        var sb = new StringBuilder();
        do {
            var div = num / 25;
            var mod = (int)(num % 25);
            sb.Append(BASE25[mod]);
            num = div;
        } while (num != 0 && sb.Length < 6);
        while (sb.Length < 6) {
            sb.Insert(0, 'A');
        }
        sb.Append('+');
        return sb.ToString();
    }
}
