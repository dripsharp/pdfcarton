// Mechanically translated from: org/apache/pdfbox/pdmodel/font/Standard14Fonts.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Afm;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class Standard14Fonts {
    static readonly IDictionary<string, FontName> ALIASES;

    static readonly IDictionary<FontName, FontMetrics> FONTS;

    static readonly IDictionary<FontName, IFontBoxFont> GENERIC_FONTS;

    static Standard14Fonts() {
        ALIASES = JavaCompat.NewJavaDictionary<string, FontName>(38);
        FONTS = new Dictionary<FontName, FontMetrics>();
        GENERIC_FONTS = new Dictionary<FontName, IFontBoxFont>();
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

    Standard14Fonts() { }

    static void LoadMetrics(FontName fontName) {
        var resourceName = $"/org/apache/pdfbox/resources/afm/{fontName.Name}.afm";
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
        ALIASES[baseName.Name] = baseName;
    }

    static void MapName(string alias, FontName baseName) {
        ALIASES[alias] = baseName;
    }

    public static FontMetrics GetAFM(string fontName) {
        var baseName = JavaCompat.MapGet(ALIASES, fontName);
        if (baseName == null) {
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

    public static FontName GetMappedFontName(string fontName) {
        return JavaCompat.MapGet(ALIASES, fontName);
    }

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

    public sealed class FontName {
        [JavaEnumName("TIMES_ROMAN")]
        [JavaEnumOrdinal(0)]
        public static readonly FontName TimesRoman = new FontName("Times-Roman");

        [JavaEnumName("TIMES_BOLD")]
        [JavaEnumOrdinal(1)]
        public static readonly FontName TimesBold = new FontName("Times-Bold");

        [JavaEnumName("TIMES_ITALIC")]
        [JavaEnumOrdinal(2)]
        public static readonly FontName TimesItalic = new FontName("Times-Italic");

        [JavaEnumName("TIMES_BOLD_ITALIC")]
        [JavaEnumOrdinal(3)]
        public static readonly FontName TimesBoldItalic = new FontName("Times-BoldItalic");

        [JavaEnumName("HELVETICA")]
        [JavaEnumOrdinal(4)]
        public static readonly FontName Helvetica = new FontName("Helvetica");

        [JavaEnumName("HELVETICA_BOLD")]
        [JavaEnumOrdinal(5)]
        public static readonly FontName HelveticaBold = new FontName("Helvetica-Bold");

        [JavaEnumName("HELVETICA_OBLIQUE")]
        [JavaEnumOrdinal(6)]
        public static readonly FontName HelveticaOblique = new FontName("Helvetica-Oblique");

        [JavaEnumName("HELVETICA_BOLD_OBLIQUE")]
        [JavaEnumOrdinal(7)]
        public static readonly FontName HelveticaBoldOblique = new FontName("Helvetica-BoldOblique");

        [JavaEnumName("COURIER")]
        [JavaEnumOrdinal(8)]
        public static readonly FontName Courier = new FontName("Courier");

        [JavaEnumName("COURIER_BOLD")]
        [JavaEnumOrdinal(9)]
        public static readonly FontName CourierBold = new FontName("Courier-Bold");

        [JavaEnumName("COURIER_OBLIQUE")]
        [JavaEnumOrdinal(10)]
        public static readonly FontName CourierOblique = new FontName("Courier-Oblique");

        [JavaEnumName("COURIER_BOLD_OBLIQUE")]
        [JavaEnumOrdinal(11)]
        public static readonly FontName CourierBoldOblique = new FontName("Courier-BoldOblique");

        [JavaEnumName("SYMBOL")]
        [JavaEnumOrdinal(12)]
        public static readonly FontName Symbol = new FontName("Symbol");

        [JavaEnumName("ZAPF_DINGBATS")]
        [JavaEnumOrdinal(13)]
        public static readonly FontName ZapfDingbats = new FontName("ZapfDingbats");

        internal readonly string name = null;

        internal FontName(string name) {
            this.name = name;
        }

        public string Name => this.name;

        public override string ToString() {
            return this.name;
        }

        public static FontName[] Values() => JavaCompat.EnumValues<FontName>();

        public static FontName ValueOf(string name) => JavaCompat.EnumValueOf<FontName>(name);
    }
}
