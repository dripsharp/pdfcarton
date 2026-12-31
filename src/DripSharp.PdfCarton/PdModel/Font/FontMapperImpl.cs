// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FontMapperImpl.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

sealed class FontMapperImpl : IFontMapper {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FontMapperImpl));

    static readonly FontCache fontCache = new FontCache();

    FontProvider fontProvider = null;

    IDictionary<string, FontInfo> fontInfoByName = null;

    readonly TrueTypeFont lastResortFont = null;

    readonly IDictionary<string, IList<string>> substitutes =
        JavaCompat.NewJavaDictionary<string, IList<string>>();

    internal FontMapperImpl() {
        AddSubstitutes(
            "Courier",
            new List<string>(
                JavaCompat.AsList(
                    "CourierNew",
                    "CourierNewPSMT",
                    "LiberationMono",
                    "NimbusMonL-Regu"
                )
            )
        );
        AddSubstitutes(
            "Courier-Bold",
            new List<string>(
                JavaCompat.AsList(
                    "CourierNewPS-BoldMT",
                    "CourierNew-Bold",
                    "LiberationMono-Bold",
                    "NimbusMonL-Bold"
                )
            )
        );
        AddSubstitutes(
            "Courier-Oblique",
            new List<string>(
                JavaCompat.AsList(
                    "CourierNewPS-ItalicMT",
                    "CourierNew-Italic",
                    "LiberationMono-Italic",
                    "NimbusMonL-ReguObli"
                )
            )
        );
        AddSubstitutes(
            "Courier-BoldOblique",
            new List<string>(
                JavaCompat.AsList(
                    "CourierNewPS-BoldItalicMT",
                    "CourierNew-BoldItalic",
                    "LiberationMono-BoldItalic",
                    "NimbusMonL-BoldObli"
                )
            )
        );
        AddSubstitutes(
            "Helvetica",
            new List<string>(
                JavaCompat.AsList("ArialMT", "Arial", "LiberationSans", "NimbusSanL-Regu")
            )
        );
        AddSubstitutes(
            "Helvetica-Bold",
            new List<string>(
                JavaCompat.AsList(
                    "Arial-BoldMT",
                    "Arial-Bold",
                    "LiberationSans-Bold",
                    "NimbusSanL-Bold"
                )
            )
        );
        AddSubstitutes(
            "Helvetica-Oblique",
            new List<string>(
                JavaCompat.AsList(
                    "Arial-ItalicMT",
                    "Arial-Italic",
                    "Helvetica-Italic",
                    "LiberationSans-Italic",
                    "NimbusSanL-ReguItal"
                )
            )
        );
        AddSubstitutes(
            "Helvetica-BoldOblique",
            new List<string>(
                JavaCompat.AsList(
                    "Arial-BoldItalicMT",
                    "Helvetica-BoldItalic",
                    "LiberationSans-BoldItalic",
                    "NimbusSanL-BoldItal"
                )
            )
        );
        AddSubstitutes(
            "Times-Roman",
            new List<string>(
                JavaCompat.AsList(
                    "TimesNewRomanPSMT",
                    "TimesNewRoman",
                    "TimesNewRomanPS",
                    "LiberationSerif",
                    "NimbusRomNo9L-Regu"
                )
            )
        );
        AddSubstitutes(
            "Times-Bold",
            new List<string>(
                JavaCompat.AsList(
                    "TimesNewRomanPS-BoldMT",
                    "TimesNewRomanPS-Bold",
                    "TimesNewRoman-Bold",
                    "LiberationSerif-Bold",
                    "NimbusRomNo9L-Medi"
                )
            )
        );
        AddSubstitutes(
            "Times-Italic",
            new List<string>(
                JavaCompat.AsList(
                    "TimesNewRomanPS-ItalicMT",
                    "TimesNewRomanPS-Italic",
                    "TimesNewRoman-Italic",
                    "LiberationSerif-Italic",
                    "NimbusRomNo9L-ReguItal"
                )
            )
        );
        AddSubstitutes(
            "Times-BoldItalic",
            new List<string>(
                JavaCompat.AsList(
                    "TimesNewRomanPS-BoldItalicMT",
                    "TimesNewRomanPS-BoldItalic",
                    "TimesNewRoman-BoldItalic",
                    "LiberationSerif-BoldItalic",
                    "NimbusRomNo9L-MediItal"
                )
            )
        );
        AddSubstitutes(
            "Symbol",
            new List<string>(JavaCompat.AsList("Symbol", "SymbolMT", "StandardSymL"))
        );
        AddSubstitutes(
            "ZapfDingbats",
            new List<string>(
                JavaCompat.AsList(
                    "ZapfDingbatsITCbyBT-Regular",
                    "ZapfDingbatsITC",
                    "Dingbats",
                    "MS-Gothic",
                    "DejaVuSans"
                )
            )
        );
        foreach (var baseName in Standard14Fonts.Names) {
            if (GetSubstitutes(baseName).Count == 0) {
                var mappedName = Standard14Fonts.GetMappedFontName(baseName);
                AddSubstitutes(
                    baseName,
                    new List<string>(GetSubstitutes(mappedName.Value.GetName()))
                );
            }
        }
        try {
            string resourceName = "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf";
            var resourceAsStream =
                JavaCompat.ClassGetResourceAsStream(typeof(IFontMapper), resourceName);
            if (resourceAsStream == null) {
                throw new IOException($"resource '{resourceName}' not found");
            }
            var randomAccessReadBuffer = RandomAccessReadBuffer.CreateBufferFromStream(resourceAsStream);
            var ttfParser = new TTFParser();
            // This runs once, in a static initializer, often while a page is being read.
            using var suspension = PageBudget.Suspend();
            this.lastResortFont = ttfParser.Parse(randomAccessReadBuffer);
        } catch (IOException e) {
            throw new Exception(null, e);
        }
    }

    internal class DefaultFontProvider {
        internal static readonly FontProvider INSTANCE = new FileSystemFontProvider(fontCache);
    }

    public FontProvider Provider {
        get {
            if (this.fontProvider == null) {
                Provider = DefaultFontProvider.INSTANCE;
            }
            return this.fontProvider;
        }
        set {
            this.fontInfoByName = CreateFontInfoByName(JavaCompat.ToListValues(value.FontInfo));
            this.fontProvider = value;
        }
    }

    public FontCache FontCache => fontCache;

    IDictionary<string, FontInfo> CreateFontInfoByName(IEnumerable<FontInfo> fontInfoList) {
        IDictionary<string, FontInfo> map = new JavaLinkedHashMap<string, FontInfo>();
        foreach (var info in fontInfoList) {
            foreach (var name in GetPostScriptNames(info.PostScriptName)) {
                map[name.ToLowerInvariant()] = info;
            }
        }
        return map;
    }

    ISet<string> GetPostScriptNames(string postScriptName) {
        ISet<string> names = new HashSet<string>();
        names.Add(postScriptName);
        names.Add(JavaCompat.ReplaceOrdinal(postScriptName, "-", ""));
        return names;
    }

    public void AddSubstitute(string match, string replace) {
        var lowerCaseMatch = match.ToLowerInvariant();
        JavaCompat
            .ComputeIfAbsent(this.substitutes, lowerCaseMatch, (key) => new List<string>())
            .Add(replace);
    }

    void AddSubstitutes(string match, IList<string> replacements) {
        this.substitutes[match.ToLowerInvariant()] = replacements;
    }

    IList<string> GetSubstitutes(string postScriptName) {
        return JavaCompat.MapGetOrDefault(
            this.substitutes,
            JavaCompat.ReplaceOrdinal(postScriptName, " ", "").ToLowerInvariant(),
            Array.Empty<string>()
        );
    }

    string GetFallbackFontName(PDFontDescriptor fontDescriptor) {
        string fontName;
        if (fontDescriptor != null) {
            bool isBold = false;
            var name = fontDescriptor.FontName;
            if (name != null) {
                var lower = fontDescriptor.FontName.ToLowerInvariant();
                isBold =
                    lower.Contains("bold") || lower.Contains("black") || lower.Contains("heavy");
            }
            if (fontDescriptor.IsFixedPitch) {
                fontName = "Courier";
                if (isBold && fontDescriptor.IsItalic) {
                    fontName += "-BoldOblique";
                } else {
                    if (isBold) {
                        fontName += "-Bold";
                    } else {
                        if (fontDescriptor.IsItalic) {
                            fontName += "-Oblique";
                        }
                    }
                }
            } else {
                if (fontDescriptor.IsSerif) {
                    fontName = "Times";
                    if (isBold && fontDescriptor.IsItalic) {
                        fontName += "-BoldItalic";
                    } else {
                        if (isBold) {
                            fontName += "-Bold";
                        } else {
                            if (fontDescriptor.IsItalic) {
                                fontName += "-Italic";
                            } else {
                                fontName += "-Roman";
                            }
                        }
                    }
                } else {
                    fontName = "Helvetica";
                    if (isBold && fontDescriptor.IsItalic) {
                        fontName += "-BoldOblique";
                    } else {
                        if (isBold) {
                            fontName += "-Bold";
                        } else {
                            if (fontDescriptor.IsItalic) {
                                fontName += "-Oblique";
                            }
                        }
                    }
                }
            }
        } else {
            fontName = "Times-Roman";
        }
        return fontName;
    }

    public FontMapping<TrueTypeFont> GetTrueTypeFont(
        string baseFont,
        PDFontDescriptor fontDescriptor
    ) => LookUp(() => SearchTrueTypeFont(baseFont, fontDescriptor));

    FontMapping<TrueTypeFont> SearchTrueTypeFont(string baseFont, PDFontDescriptor fontDescriptor) {
        var ttf = (TrueTypeFont)FindFont(FontFormat.Ttf, baseFont);
        if (ttf != null) {
            return new FontMapping<TrueTypeFont>(ttf, false);
        } else {
            var fontName = GetFallbackFontName(fontDescriptor);
            ttf = (TrueTypeFont)FindFont(FontFormat.Ttf, fontName);
            if (ttf == null) {
                ttf = this.lastResortFont;
            }
            return new FontMapping<TrueTypeFont>(ttf, true);
        }
    }

    public FontMapping<IFontBoxFont> GetFontBoxFont(
        string baseFont,
        PDFontDescriptor fontDescriptor
    ) => LookUp(() => SearchFontBoxFont(baseFont, fontDescriptor));

    FontMapping<IFontBoxFont> SearchFontBoxFont(string baseFont, PDFontDescriptor fontDescriptor) {
        var font = FindFontBoxFont(baseFont);
        if (font != null) {
            return new FontMapping<IFontBoxFont>(font, false);
        } else {
            var fallbackName = GetFallbackFontName(fontDescriptor);
            font = FindFontBoxFont(fallbackName);
            if (font == null) {
                font = this.lastResortFont;
            }
            return new FontMapping<IFontBoxFont>(font, true);
        }
    }

    IFontBoxFont FindFontBoxFont(string postScriptName) {
        var t1 = (Type1Font)FindFont(FontFormat.Pfb, postScriptName);
        if (t1 != null) {
            return t1;
        }
        var ttf = (TrueTypeFont)FindFont(FontFormat.Ttf, postScriptName);
        if (ttf != null) {
            return ttf;
        }
        var otf = (OpenTypeFont)FindFont(FontFormat.Otf, postScriptName);
        if (otf != null) {
            return otf;
        }
        return null;
    }

    IFontBoxFont FindFont(FontFormat format, string postScriptName) =>
        Checked(FindFontInfo(format, postScriptName))?.Font;

    /// <summary>
    /// Null if the disk cache was wrong about the font. All fonts have then been read again, and
    /// <see cref="LookUp"/> repeats the search.
    /// </summary>
    FontInfo Checked(FontInfo info) {
        if (this.fontProvider is FileSystemFontProvider files && !files.Check(info)) {
            this.fontInfoByName = CreateFontInfoByName(files.FontInfo);
            return null;
        }
        return info;
    }

    /// <summary>
    /// Searches again if the fonts were read again meanwhile. Once is enough: that happens only once.
    /// </summary>
    T LookUp<T>(Func<T> search) {
        _ = Provider;
        var before = this.fontInfoByName;
        var found = search();
        return ReferenceEquals(before, this.fontInfoByName) ? found : search();
    }

    FontInfo FindFontInfo(FontFormat format, string postScriptName) {
        if (postScriptName == null) {
            return null;
        }
        _ = Provider;
        var info = GetFont(format, postScriptName);
        if (info != null) {
            return info;
        }
        info = GetFont(format, JavaCompat.ReplaceOrdinal(postScriptName, "-", ""));
        if (info != null) {
            return info;
        }
        foreach (var substituteName in GetSubstitutes(postScriptName)) {
            info = GetFont(format, substituteName);
            if (info != null) {
                return info;
            }
        }
        info = GetFont(format, JavaCompat.ReplaceOrdinal(postScriptName, ",", "-"));
        if (info != null) {
            return info;
        }
        if (postScriptName.Contains(",")) {
            postScriptName =
                postScriptName.Substring(0, postScriptName.IndexOf(",", StringComparison.Ordinal));
            info = GetFont(format, postScriptName);
            if (info != null) {
                return info;
            }
        }
        info = GetFont(format, $"{postScriptName}-Regular");
        if (info != null) {
            return info;
        }
        return null;
    }

    FontInfo GetFont(FontFormat format, string postScriptName) {
        var index = JavaCompat.StringIndexOf(postScriptName, (int)'+');
        if (index > -1) {
            postScriptName = postScriptName.Substring(index + 1);
        }
        var info = JavaCompat.MapGet(this.fontInfoByName, postScriptName.ToLowerInvariant());
        if (info != null && info.Format == format) {
            if (LOG.IsEnabled(LogLevel.Debug)) {
                LOG.LogDebug(
                    "{Value}",
                    JavaCompat.JavaStringFormat(
                        "getFont('%s','%s') returns %s",
                        format,
                        postScriptName,
                        info
                    )
                );
            }
            return info;
        }
        return null;
    }

    public CIDFontMapping GetCIDFont(
        string baseFont,
        PDFontDescriptor fontDescriptor,
        PDCIDSystemInfo cidSystemInfo
    ) => LookUp(() => SearchCIDFont(baseFont, fontDescriptor, cidSystemInfo));

    CIDFontMapping SearchCIDFont(
        string baseFont,
        PDFontDescriptor fontDescriptor,
        PDCIDSystemInfo cidSystemInfo
    ) {
        var otf1 = (OpenTypeFont)FindFont(FontFormat.Otf, baseFont);
        if (otf1 != null) {
            return new CIDFontMapping(otf1, (IFontBoxFont)null, false);
        }
        var ttf = (TrueTypeFont)FindFont(FontFormat.Ttf, baseFont);
        if (ttf != null) {
            return new CIDFontMapping((OpenTypeFont)null, ttf, false);
        }
        if (cidSystemInfo != null && fontDescriptor != null) {
            var collection = $"{cidSystemInfo.Registry}-{cidSystemInfo.Ordering}";
            if (collection == "Adobe-GB1"
                || collection == "Adobe-CNS1"
                || collection == "Adobe-Japan1"
                || collection == "Adobe-Korea1"
            ) {
                var bestMatch = Checked(GetFontMatches(fontDescriptor, cidSystemInfo).Poll()?.info);
                if (bestMatch != null) {
                    if (LOG.IsEnabled(LogLevel.Debug)) {
                        LOG.LogDebug("Best match for '{BaseFont}': {Info}", baseFont, bestMatch);
                    }
                    var font = bestMatch.Font;
                    if (font is OpenTypeFont) {
                        return new CIDFontMapping((OpenTypeFont)font, (IFontBoxFont)null, true);
                    } else {
                        if (font != null) {
                            return new CIDFontMapping((OpenTypeFont)null, font, true);
                        }
                    }
                }
            }
        }
        return new CIDFontMapping((OpenTypeFont)null, this.lastResortFont, true);
    }

    JavaPriorityQueue<FontMatch> GetFontMatches(
        PDFontDescriptor fontDescriptor,
        PDCIDSystemInfo cidSystemInfo
    ) {
        _ = Provider;
        var queue = new JavaPriorityQueue<FontMatch>(20);
        foreach (var info in this.fontInfoByName.Values) {
            if (cidSystemInfo != null && !IsCharSetMatch(cidSystemInfo, info)) {
                continue;
            }
            var match = new FontMatch(info);
            if (fontDescriptor.Panose != null && info.Panose != null) {
                var panose = fontDescriptor.Panose.Panose;
                if (panose.FamilyKind == info.Panose.FamilyKind) {
                    if (panose.FamilyKind == 0
                        && (info.PostScriptName.ToLowerInvariant().Contains("barcode")
                            || info.PostScriptName.StartsWith("Code", StringComparison.Ordinal)
                        )
                        && !ProbablyBarcodeFont(fontDescriptor)
                    ) {
                        continue;
                    }
                    if (panose.SerifStyle == info.Panose.SerifStyle) {
                        match.score += 2;
                    } else {
                        if (panose.SerifStyle >= 2
                            && panose.SerifStyle <= 5
                            && info.Panose.SerifStyle >= 2
                            && info.Panose.SerifStyle <= 5
                        ) {
                            match.score += 1;
                        } else {
                            if (panose.SerifStyle >= 11
                                && panose.SerifStyle <= 13
                                && info.Panose.SerifStyle >= 11
                                && info.Panose.SerifStyle <= 13
                            ) {
                                match.score += 1;
                            } else {
                                if (panose.SerifStyle != 0 && info.Panose.SerifStyle != 0) {
                                    match.score -= 1;
                                }
                            }
                        }
                    }
                    var weight = info.Panose.Weight;
                    var weightClass = info.WeightClassAsPanose;
                    if (Math.Abs(weight - weightClass) > 2) {
                        weight = weightClass;
                    }
                    if (panose.Weight == weight) {
                        match.score += 2;
                    } else {
                        if (panose.Weight > 1 && weight > 1) {
                            float dist = Math.Abs(panose.Weight - weight);
                            match.score += 1 - dist * 0.5D;
                        }
                    }
                }
            } else {
                if (fontDescriptor.FontWeight > 0 && info.WeightClass > 0) {
                    var dist = Math.Abs(fontDescriptor.FontWeight - info.WeightClass);
                    match.score += 1 - dist / 100 * 0.5D;
                }
            }
            queue.Add(match);
        }
        return queue;
    }

    bool ProbablyBarcodeFont(PDFontDescriptor fontDescriptor) {
        var ff = fontDescriptor.FontFamily;
        if (ff == null) {
            ff = "";
        }
        var fn = fontDescriptor.FontName;
        if (fn == null) {
            fn = "";
        }
        return ff.StartsWith("Code", StringComparison.Ordinal)
            || ff.ToLowerInvariant().Contains("barcode")
            || fn.StartsWith("Code", StringComparison.Ordinal)
            || fn.ToLowerInvariant().Contains("barcode");
    }

    bool IsCharSetMatch(PDCIDSystemInfo cidSystemInfo, FontInfo info) {
        var ordering = cidSystemInfo.Ordering;
        if (ordering == null) {
            return false;
        }
        if (info.CIDSystemInfo != null) {
            return info.CIDSystemInfo.Registry == cidSystemInfo.Registry
                && info.CIDSystemInfo.Ordering == ordering;
        } else {
            var codePageRange = info.CodePageRange;
            long JIS_JAPAN = 1 << 17;
            long CHINESE_SIMPLIFIED = 1 << 18;
            long KOREAN_WANSUNG = 1 << 19;
            long CHINESE_TRADITIONAL = 1 << 20;
            long KOREAN_JOHAB = 1 << 21;
            if ("MalgunGothic-Semilight" == info.PostScriptName) {
                codePageRange &= ~((JIS_JAPAN | CHINESE_SIMPLIFIED) | CHINESE_TRADITIONAL);
            }
            if (ordering == "GB1" && (codePageRange & CHINESE_SIMPLIFIED) == CHINESE_SIMPLIFIED) {
                return true;
            } else {
                if (ordering == "CNS1" && (codePageRange & CHINESE_TRADITIONAL) == CHINESE_TRADITIONAL) {
                    return true;
                } else {
                    if (ordering == "Japan1" && (codePageRange & JIS_JAPAN) == JIS_JAPAN) {
                        return true;
                    } else {
                        return ordering == "Korea1"
                            && ((codePageRange & KOREAN_WANSUNG) == KOREAN_WANSUNG
                                || (codePageRange & KOREAN_JOHAB) == KOREAN_JOHAB
                            );
                    }
                }
            }
        }
    }

    internal class FontMatch : IComparable<FontMatch> {
        internal double score = default;

        internal readonly FontInfo info = null;

        internal FontMatch(FontInfo info) {
            this.info = info;
        }

        public virtual int CompareTo(FontMatch match) {
            return JavaCompat.CompareDouble(match.score, this.score);
        }
    }

    FontMatch PrintMatches(JavaPriorityQueue<FontMatch> queue) {
        var bestMatch = queue.Peek();
        JavaCompat.@out.WriteLine("-------");
        while (queue.Count != 0) {
            var match = queue.Poll();
            var info = match.info;
            JavaCompat.@out.WriteLine(
                $"{JavaCompat.StringValueOf(match.score)} | {info.MacStyle} {info.FamilyClass} {info.Panose} {info.CIDSystemInfo} {info.PostScriptName} {info.Format}"
            );
        }
        JavaCompat.@out.WriteLine("-------");
        return bestMatch;
    }
}
