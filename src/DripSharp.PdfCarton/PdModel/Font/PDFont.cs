// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDFont.java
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
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Afm;
using DripSharp.PdfCarton.Fonts.Cmap;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public abstract class PDFont : ICOSObjectable, IPDFontLike {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFont));

    protected internal static readonly Matrix DefaultFontMatrix =
        new Matrix(0.001F, 0, 0, 0.001F, 0, 0);

    protected internal readonly COSDictionary Dict = null;

    readonly CMap toUnicodeCMap = null;

    readonly FontMetrics afmStandard14 = null;

    PDFontDescriptor fontDescriptor = null;

    IList<float?> widths = null;

    float avgFontWidth = default;

    float fontWidthOfSpace = -1.0F;

    readonly IDictionary<int, float> codeToWidthMap = null;

    internal PDFont() {
        this.Dict = new COSDictionary();
        this.Dict.SetItem(COSName.Type, COSName.Font);
        this.toUnicodeCMap = null;
        this.fontDescriptor = null;
        this.afmStandard14 = null;
        this.codeToWidthMap = JavaCompat.NewJavaDictionary<int, float>();
    }

    internal PDFont(Standard14Fonts.FontName baseFont) {
        this.Dict = new COSDictionary();
        this.Dict.SetItem(COSName.Type, COSName.Font);
        this.toUnicodeCMap = null;
        this.afmStandard14 = Standard14Fonts.GetAFM(baseFont.GetName());
        if (this.afmStandard14 == null) {
            throw new ArgumentException($"No AFM for font {baseFont}");
        }
        this.fontDescriptor = PDType1FontEmbedder.BuildFontDescriptor(this.afmStandard14);
        this.codeToWidthMap = new ConcurrentDictionary<int, float>();
    }

    protected internal PDFont(COSDictionary fontDictionary) {
        this.Dict = fontDictionary;
        this.codeToWidthMap = JavaCompat.NewJavaDictionary<int, float>();
        this.afmStandard14 = Standard14Fonts.GetAFM(Name);
        this.fontDescriptor = LoadFontDescriptor();
        this.toUnicodeCMap = LoadUnicodeCmap();
    }

    PDFontDescriptor LoadFontDescriptor() {
        var fd = this.Dict.GetCOSDictionary(COSName.FontDesc);
        if (fd != null) {
            return new PDFontDescriptor(fd);
        } else {
            if (this.afmStandard14 != null) {
                return PDType1FontEmbedder.BuildFontDescriptor(this.afmStandard14);
            }
        }
        return null;
    }

    CMap LoadUnicodeCmap() {
        var toUnicode = this.Dict.GetDictionaryObject(COSName.ToUnicode);
        if (toUnicode == null) {
            return null;
        }
        CMap cmap = null;
        try {
            cmap = ReadCMap(toUnicode);
            if (cmap != null && !cmap.HasUnicodeMappings) {
                var name = Name;
                LOG.LogWarning("Invalid ToUnicode CMap in font {Name}", name);
                string cmapName = cmap.Name != null ? cmap.Name : "";
                string ordering = cmap.Ordering != null ? cmap.Ordering : "";
                var encoding = this.Dict.GetCOSName(COSName.Encoding);
                if (cmapName.Contains("Identity")
                    || ordering.Contains("Identity")
                    || COSName.IdentityH.Equals(encoding)
                    || COSName.IdentityV.Equals(encoding)
                ) {
                    var encodingDict = this.Dict.GetCOSDictionary(COSName.Encoding);
                    if (encodingDict == null || !encodingDict.ContainsKey(COSName.Differences)) {
                        cmap = CMapManager.GetPredefinedCMap(COSName.IdentityH.Value);
                        LOG.LogWarning("Using predefined identity CMap instead");
                    }
                }
            }
        } catch (IOException ex) {
            LOG.LogError(ex, "Could not read ToUnicode CMap in font {Name}", Name);
        }
        return cmap;
    }

    protected internal FontMetrics Standard14AFM => this.afmStandard14;

    public virtual PDFontDescriptor FontDescriptor {
        get => this.fontDescriptor;
        protected internal set => this.fontDescriptor = value;
    }

    protected internal CMap ReadCMap(COSBase @base) {
        if (@base is COSName) {
            var name = ((COSName)@base).Value;
            return CMapManager.GetPredefinedCMap(name);
        } else {
            if (@base is COSStream) {
                using (var input = ((COSStream)@base).CreateView()) {
                    return CMapManager.ParseCMap(input);
                }
            } else {
                throw new IOException("Expected Name or Stream");
            }
        }
    }

    public virtual COSDictionary COSObject => this.Dict;

    public virtual Vector GetPositionVector(int code) {
        throw new NotSupportedException("Horizontal fonts have no position vector");
    }

    public virtual Vector GetDisplacement(int code) {
        var x = GetWidth(code) / 1000;
        ref Vector recent = ref (this.recentDisplacements ??= new Vector[128])[code & 127];
        var displacement = recent;
        // Equals also finds NaN.
        if (displacement == null || !displacement.X.Equals(x)) {
            displacement = new Vector(x, 0);
            recent = displacement;
        }
        return displacement;
    }

    /// <summary>Whether ReadCode reads one byte, which a class outside this library could change.</summary>
    internal bool HasSingleByteCodes =>
        this.singleByteCodes ??=
            (this is PDSimpleFont && ((object)this).GetType().Assembly == typeof(PDFont).Assembly);

    bool? singleByteCodes;

    // One for each of the last codes shown, as vectors cannot change.
    Vector[] recentDisplacements;

    public virtual float GetWidth(int code) {
        if (this.codeToWidthMap.TryGetValue(code, out float knownWidth)) {
            return knownWidth;
        }
        float? width;
        if (this.Dict.GetDictionaryObject(COSName.Widths) != null
            || this.Dict.ContainsKey(COSName.MissingWidth)
        ) {
            var firstChar = this.Dict.GetInt(COSName.FirstChar, -1);
            var lastChar = this.Dict.GetInt(COSName.LastChar, -1);
            var siz = Widths.Count;
            var idx = code - firstChar;
            if (siz > 0 && code >= firstChar && code <= lastChar && idx < siz) {
                width = Widths[idx];
                if (width == null) {
                    width = 0.0F;
                }
                this.codeToWidthMap[code] = width.Value;
                return JavaCompat.UnboxObject<float>(width);
            }
            var fd = FontDescriptor;
            if (fd != null) {
                width = fd.MissingWidth;
                this.codeToWidthMap[code] = width.Value;
                return JavaCompat.UnboxObject<float>(width);
            }
        }
        if (IsStandard14) {
            width = GetStandard14Width(code);
            this.codeToWidthMap[code] = width.Value;
            return JavaCompat.UnboxObject<float>(width);
        }
        width = GetWidthToShow(code);
        this.codeToWidthMap[code] = width.Value;
        return JavaCompat.UnboxObject<float>(width);
    }

    /// <summary>
    /// The width of the font program for text whose PDF font has no widths. A font can give one for a
    /// damaged glyph, so that the page goes on. GetWidthFromFont fails for it, as Preflight reports that.
    /// </summary>
    private protected virtual float GetWidthToShow(int code) => GetWidthFromFont(code);

    protected internal abstract float GetStandard14Width(int code);

    public byte[] Encode(string text) {
        var @out = new JavaByteArrayOutputStream(Math.Max(32, text.Length));
        int offset = 0;
        while (offset < text.Length) {
            var codePoint = JavaCompat.CodePointAt(text, offset);
            var bytes = Encode(codePoint);
            @out.Write(bytes, 0, bytes.Length);
            offset += JavaCompat.CharacterCharCount(codePoint);
        }
        return @out.ToArray();
    }

    protected internal abstract byte[] Encode(int unicode);

    public virtual float GetStringWidth(string text) {
        var bytes = Encode(text);
        var @in = JavaCompat.NewMemoryStream(bytes);
        float width = 0;
        while (JavaCompat.InputStreamAvailable(@in) > 0) {
            var code = ReadCode(@in);
            width += GetWidth(code);
        }
        return width;
    }

    public virtual float AverageFontWidth {
        get {
            float average;
            if (JavaCompat.CompareFloat(this.avgFontWidth, 0.0F) != 0) {
                average = this.avgFontWidth;
            } else {
                float totalWidth = 0.0F;
                float characterCount = 0.0F;
                var widths = this.Dict.GetCOSArray(COSName.Widths);
                if (widths != null) {
                    for (int i = 0; i < widths.Count; i++) {
                        var @base = widths.GetObject(i);
                        if (@base is COSNumber) {
                            var fontWidth = (COSNumber)@base;
                            var floatValue = fontWidth.FloatValue;
                            if (floatValue > 0) {
                                totalWidth += floatValue;
                                characterCount += 1;
                            }
                        }
                    }
                }
                if (totalWidth > 0) {
                    average = totalWidth / characterCount;
                } else {
                    average = 0;
                }
                this.avgFontWidth = average;
            }
            return average;
        }
    }

    public abstract int ReadCode(Stream @in);

    public virtual string ToUnicode(int code, GlyphList customGlyphList) {
        return ToUnicode(code);
    }

    public virtual string ToUnicode(int code) {
        if (this.toUnicodeCMap != null) {
            if (this.toUnicodeCMap.Name != null
                && this.toUnicodeCMap.Name.StartsWith("Identity-", StringComparison.Ordinal)
                && (this.Dict.GetCOSName(COSName.ToUnicode) != null
                    || !this.toUnicodeCMap.HasUnicodeMappings
                )
            ) {
                return new string(new char[] { (char)code });
            } else {
                if (code < 256 && this is not PDType0Font) {
                    var encoding = this.Dict.GetCOSName(COSName.Encoding);
                    if (encoding != null
                        && !encoding.Value.StartsWith("Identity", StringComparison.Ordinal)
                    ) {
                        return this.toUnicodeCMap.ToUnicode(code, 1);
                    }
                }
                return this.toUnicodeCMap.ToUnicode(code);
            }
        }
        return null;
    }

    public virtual string Type => this.Dict.GetNameAsString(COSName.Type);

    public virtual string SubType => this.Dict.GetNameAsString(COSName.Subtype);

    protected internal IList<float?> Widths {
        get {
            if (this.widths == null) {
                var array = this.Dict.GetCOSArray(COSName.Widths);
                if (array != null) {
                    this.widths = JavaCompat.CastList<float?>(array.ToCOSNumberFloatList());
                } else {
                    this.widths = JavaCompat.CastList<float?>(Array.Empty<float>());
                }
            }
            return JavaCompat.CastList<float?>(this.widths);
        }
    }

    public virtual Matrix FontMatrix => DefaultFontMatrix;

    public virtual float SpaceWidth {
        get {
            if (JavaCompat.CompareFloat(this.fontWidthOfSpace, -1.0F) == 0) {
                try {
                    if (this.toUnicodeCMap != null && this.Dict.ContainsKey(COSName.ToUnicode)) {
                        var spaceMapping = this.toUnicodeCMap.SpaceMapping;
                        if (spaceMapping > -1) {
                            this.fontWidthOfSpace = GetWidth(spaceMapping);
                        }
                    } else {
                        try {
                            this.fontWidthOfSpace = GetStringWidth(" ");
                        } catch (Exception ex)
                            when (ex is ArgumentException or NotSupportedException) {
                            LOG.LogDebug(ex, "{Message}", ex.Message);
                        }
                        if (this.fontWidthOfSpace <= 0) {
                            this.fontWidthOfSpace = GetWidth(32);
                        }
                    }
                    if (this.fontWidthOfSpace <= 0) {
                        this.fontWidthOfSpace = GetWidthFromFont(32);
                        if (this.fontWidthOfSpace <= 0) {
                            this.fontWidthOfSpace = AverageFontWidth;
                        }
                    }
                } catch (Exception e) when (ExceptionFilters.CanHandle(e)) {
                    LOG.LogError(
                        e,
                        "Can't determine the width of the space character for font {Name}, assuming 250",
                        Name
                    );
                    this.fontWidthOfSpace = 250.0F;
                }
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug(
                        "Space width for font {Name} is {FontWidthOfSpace}",
                        Name,
                        this.fontWidthOfSpace
                    );
                }
            }
            return this.fontWidthOfSpace;
        }
    }

    public abstract bool IsVertical { get; }

    public virtual bool IsStandard14 {
        get {
            if (IsEmbedded) {
                return false;
            }
            return Standard14Fonts.ContainsName(Name);
        }
    }

    public abstract void AddToSubset(int codePoint);

    public abstract void Subset();

    public abstract bool WillBeSubset { get; }

    public override bool Equals(object other) {
        return other is PDFont && ((PDFont)other).COSObject == COSObject;
    }

    public override int GetHashCode() {
        return COSObject.GetHashCode();
    }

    public override string ToString() {
        return $"{((object)this).GetType().Name} {Name}";
    }

    protected internal virtual CMap ToUnicodeCMap => this.toUnicodeCMap;

    public abstract BoundingBox BoundingBox { get; }

    COSBase ICOSObjectable.COSObject => COSObject;

    public abstract float GetHeight(int code);

    public abstract string Name { get; }

    public abstract float GetWidthFromFont(int code);

    public abstract bool HasExplicitWidth(int code);

    public abstract bool IsDamaged { get; }

    public abstract bool IsEmbedded { get; }
}
