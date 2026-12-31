// Mechanically translated from: org/apache/pdfbox/pdmodel/font/Standard14Fonts.java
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
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Afm;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

public static class Standard14Fonts {
    static readonly IDictionary<string, FontName> ALIASES;

    // Fonts are added under a lock, so each is loaded once, but they are read without it.
    static readonly ConcurrentDictionary<FontName, FontMetrics> FONTS;

    static readonly ConcurrentDictionary<FontName, IFontBoxFont> GENERIC_FONTS;

    static Standard14Fonts() {
        ALIASES = JavaCompat.NewJavaDictionary<string, FontName>(38);
        FONTS = new ConcurrentDictionary<FontName, FontMetrics>();
        GENERIC_FONTS = new ConcurrentDictionary<FontName, IFontBoxFont>();
        {
            MapName(FontName.Courier);
            MapName(FontName.CourierBold);
            MapName(FontName.CourierBoldOblique);
            MapName(FontName.CourierOblique);
            MapName(FontName.Helvetica);
            MapName(FontName.HelveticaBold);
            MapName(FontName.HelveticaBoldOblique);
            MapName(FontName.HelveticaOblique);
            MapName(FontName.TimesRoman);
            MapName(FontName.TimesBold);
            MapName(FontName.TimesBoldItalic);
            MapName(FontName.TimesItalic);
            MapName(FontName.Symbol);
            MapName(FontName.ZapfDingbats);
            MapName("CourierCourierNew", FontName.Courier);
            MapName("CourierNew", FontName.Courier);
            MapName("CourierNew,Italic", FontName.CourierOblique);
            MapName("CourierNew,Bold", FontName.CourierBold);
            MapName("CourierNew,BoldItalic", FontName.CourierBoldOblique);
            MapName("Arial", FontName.Helvetica);
            MapName("Arial,Italic", FontName.HelveticaOblique);
            MapName("Arial,Bold", FontName.HelveticaBold);
            MapName("Arial,BoldItalic", FontName.HelveticaBoldOblique);
            MapName("TimesNewRoman", FontName.TimesRoman);
            MapName("TimesNewRoman,Italic", FontName.TimesItalic);
            MapName("TimesNewRoman,Bold", FontName.TimesBold);
            MapName("TimesNewRoman,BoldItalic", FontName.TimesBoldItalic);
            MapName("Symbol,Italic", FontName.Symbol);
            MapName("Symbol,Bold", FontName.Symbol);
            MapName("Symbol,BoldItalic", FontName.Symbol);
            MapName("Times", FontName.TimesRoman);
            MapName("Times,Italic", FontName.TimesItalic);
            MapName("Times,Bold", FontName.TimesBold);
            MapName("Times,BoldItalic", FontName.TimesBoldItalic);
            MapName("ArialMT", FontName.Helvetica);
            MapName("Arial-ItalicMT", FontName.HelveticaOblique);
            MapName("Arial-BoldMT", FontName.HelveticaBold);
            MapName("Arial-BoldItalicMT", FontName.HelveticaBoldOblique);
        }
    }

    static void LoadMetrics(FontName fontName) {
        var resourceName = $"/org/apache/pdfbox/resources/afm/{fontName.GetName()}.afm";
        var resourceAsStream =
            JavaCompat.ClassGetResourceAsStream(typeof(PDType1Font), resourceName);
        if (resourceAsStream == null) {
            throw new IOException($"resource '{resourceName}' not found");
        }
        using (Stream afmStream = new BufferedStream(resourceAsStream)) {
            var parser = new AFMParser(afmStream);
            var metric = parser.Parse(true);
            FONTS[fontName] = metric;
        }
    }

    static void MapName(FontName baseName) {
        ALIASES[baseName.GetName()] = baseName;
    }

    static void MapName(string alias, FontName baseName) {
        ALIASES[alias] = baseName;
    }

    public static FontMetrics GetAFM(string fontName) {
        if (GetMappedFontName(fontName) is not { } baseName) {
            return null;
        }
        if (JavaCompat.MapGet(FONTS, baseName) == null) {
            lock (FONTS) {
                if (JavaCompat.MapGet(FONTS, baseName) == null) {
                    try {
                        LoadMetrics(baseName);
                    } catch (IOException e) {
                        throw new ArgumentException(null, e);
                    }
                }
            }
        }
        return JavaCompat.MapGet(FONTS, baseName);
    }

    public static bool ContainsName(string fontName) {
        return JavaCompat.MapContainsKey(ALIASES, fontName);
    }

    public static ISet<string> Names => JavaCompat.UnmodifiableSet(JavaCompat.MapKeySet(ALIASES));

    /// <summary>The standard font that a name stands for; null if it is not one of them.</summary>
    public static FontName? GetMappedFontName(string fontName) =>
        JavaCompat.MapGetNullable(ALIASES, fontName);

    /// <summary>The PostScript name of the font, such as "Times-Roman".</summary>
    public static string GetName(this FontName font) => font switch {
        FontName.TimesRoman => "Times-Roman",
        FontName.TimesBold => "Times-Bold",
        FontName.TimesItalic => "Times-Italic",
        FontName.TimesBoldItalic => "Times-BoldItalic",
        FontName.HelveticaBold => "Helvetica-Bold",
        FontName.HelveticaOblique => "Helvetica-Oblique",
        FontName.HelveticaBoldOblique => "Helvetica-BoldOblique",
        FontName.CourierBold => "Courier-Bold",
        FontName.CourierOblique => "Courier-Oblique",
        FontName.CourierBoldOblique => "Courier-BoldOblique",
        _ => font.ToString(),
    };

    static IFontBoxFont GetMappedFont(FontName baseName) {
        if (!JavaCompat.MapContainsKey(GENERIC_FONTS, baseName)) {
            lock (GENERIC_FONTS) {
                if (!JavaCompat.MapContainsKey(GENERIC_FONTS, baseName)) {
                    var type1Font = new PDType1Font(baseName);
                    GENERIC_FONTS[baseName] = type1Font.FontBoxFont;
                }
            }
        }
        return JavaCompat.MapGet(GENERIC_FONTS, baseName);
    }

    public static Path2D GetGlyphPath(FontName baseName, string glyphName) {
        if (glyphName != ".notdef") {
            var mappedFont = GetMappedFont(baseName);
            if (mappedFont != null) {
                if (mappedFont.HasGlyph(glyphName)) {
                    return mappedFont.GetPath(glyphName);
                }
                var unicodes = GetGlyphList(baseName).ToUnicode(glyphName);
                if (unicodes != null && unicodes.Length == 1) {
                    var uniName =
                        UniUtil.GetUniNameOfCodePoint(JavaCompat.CodePointAt(unicodes, 0));
                    if (mappedFont.HasGlyph(uniName)) {
                        return mappedFont.GetPath(uniName);
                    }
                }
                if ("SymbolMT" == mappedFont.Name) {
                    var code =
                        JavaCompat.MapGetNullable(SymbolEncoding.Instance.NameToCodeMap, glyphName);
                    if (code != null) {
                        var uniName = UniUtil.GetUniNameOfCodePoint(code.Value + 61440);
                        if (mappedFont.HasGlyph(uniName)) {
                            return mappedFont.GetPath(uniName);
                        }
                    }
                }
            }
        }
        return PathHelpers.CreatePath();
    }

    static GlyphList GetGlyphList(FontName baseName) {
        return FontName.ZapfDingbats == baseName
            ? GlyphList.ZapfDingbats
            : GlyphList.AdobeGlyphList;
    }

    public enum FontName {
        TimesRoman,
        TimesBold,
        TimesItalic,
        TimesBoldItalic,
        Helvetica,
        HelveticaBold,
        HelveticaOblique,
        HelveticaBoldOblique,
        Courier,
        CourierBold,
        CourierOblique,
        CourierBoldOblique,
        Symbol,
        ZapfDingbats,
    }
}
