// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Font;

public class TestFontEmbedding {
    static readonly JavaFile OUT_DIR;

    static readonly JavaFile IN_DIR;

    internal static void SetUp() {
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void TestCIDFontType2() {
        ValidateCIDFontType2(false);
    }

    internal virtual void TestCIDFontType2Subset() {
        ValidateCIDFontType2(true);
    }

    internal virtual void TestCIDFontType2VerticalSubsetMonospace() {
        string text = "\u300CABC\u300D";
        string expectedExtractedtext = "\u300C\nA\nB\nC\n\u300D";
        var pdf = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "CIDFontType2VM.pdf"));
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            var ipafont = JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/fonts/ipag00303"),
                Support.TestPath("pdfbox", "ipag.ttf")
            );
            var vfont = PDType0Font.LoadVertical(document, ipafont);
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.SetFont(vfont, 20);
                contentStream.NewLineAtOffset(50, 700);
                contentStream.ShowText(Support.TestPath("pdfbox", text));
                contentStream.EndText();
            }
            var encode = vfont.Encode(Support.TestPath("pdfbox", text));
            var cid = (encode[0] << 8) + encode[1];
            JavaAssertions.Equal(7392, cid, null);
            var fontDict = vfont.COSObject;
            JavaAssertions.Equal(
                COSName.IdentityV,
                fontDict.GetDictionaryObject(COSName.Encoding),
                null
            );
            document.Save(pdf);
            var descFontDict = vfont.DescendantFont.COSObject;
            var dw2 = (COSArray)descFontDict.GetDictionaryObject(COSName.Dw2);
            JavaAssertions.Null(dw2, null);
            var w2 = (COSArray)descFontDict.GetDictionaryObject(COSName.W2);
            JavaAssertions.Equal(0, w2.Count, null);
        }
        var extracted = GetUnicodeText(pdf);
        JavaAssertions.Equal(
            expectedExtractedtext,
            JavaCompat.StringTrim(JavaCompat.StringReplaceAll(extracted, "\r", "")),
            null
        );
    }

    internal virtual void TestCIDFontType2VerticalSubsetProportional() {
        string text = "\u300CABC\u300D";
        string expectedExtractedtext = "\u300C\nA\nB\nC\n\u300D";
        var pdf = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "CIDFontType2VP.pdf"));
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            var ipafont = JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/fonts/ipagp00303"),
                Support.TestPath("pdfbox", "ipagp.ttf")
            );
            var vfont = PDType0Font.LoadVertical(document, ipafont);
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.SetFont(vfont, 20);
                contentStream.NewLineAtOffset(50, 700);
                contentStream.ShowText(Support.TestPath("pdfbox", text));
                contentStream.EndText();
            }
            var encode = vfont.Encode(Support.TestPath("pdfbox", text));
            var cid = (encode[0] << 8) + encode[1];
            JavaAssertions.Equal(12607, cid, null);
            var fontDict = vfont.COSObject;
            JavaAssertions.Equal(
                COSName.IdentityV,
                fontDict.GetDictionaryObject(COSName.Encoding),
                null
            );
            document.Save(pdf);
            var descFontDict = vfont.DescendantFont.COSObject;
            var dw2 = (COSArray)descFontDict.GetDictionaryObject(COSName.Dw2);
            JavaAssertions.Null(dw2, null);
            var w2 = (COSArray)descFontDict.GetDictionaryObject(COSName.W2);
            JavaAssertions.Equal(2, w2.Count, null);
            JavaAssertions.Equal(12607, w2.GetInt(0), null);
            var metrics = (COSArray)w2.GetObject(1);
            int i = 0;
            foreach (var n in new int[] { -570, 500, 450, -570, 500, 880 }) {
                JavaAssertions.Equal(n, metrics.GetInt(i++), null);
            }
        }
        var extracted = GetUnicodeText(pdf);
        JavaAssertions.Equal(
            expectedExtractedtext,
            JavaCompat.StringTrim(JavaCompat.StringReplaceAll(extracted, "\r", "")),
            null
        );
    }

    internal virtual void TestBengali() {
        string BANGLA_TEXT_1 =
            "\u0986\u09AE\u09BF \u0995\u09CB\u09A8 \u09AA\u09A5\u09C7 \u0995\u09CD\u09B7\u09C0\u09B0\u09C7\u09B0 \u09B2\u0995\u09CD\u09B7\u09CD\u09AE\u09C0 \u09B7\u09A8\u09CD\u09A1 \u09AA\u09C1\u09A4\u09C1\u09B2 \u09B0\u09C1\u09AA\u09CB \u0997\u0999\u09CD\u0997\u09BE \u098B\u09B7\u09BF";
        string BANGLA_TEXT_2 =
            "\u09A6\u09CD\u09B0\u09C1\u09A4 \u0997\u09BE\u09A2\u09BC \u09B6\u09C7\u09AF\u09BC\u09BE\u09B2 \u0985\u09B2\u09B8 \u0995\u09C1\u0995\u09C1\u09B0 \u099C\u09C1\u09A1\u09BC\u09C7 \u099C\u09BE\u09AE\u09CD\u09AA \u09A7\u09C1\u09B0\u09CD\u09A4  \u09B9\u09A0\u09BE\u09CE \u09AD\u09BE\u0999\u09C7\u09A8\u09BF \u09AE\u09CC\u09B2\u09BF\u0995 \u0990\u09B6\u09BF \u09A6\u09C8";
        string BANGLA_TEXT_3 =
            "\u098B\u09B7\u09BF \u0995\u09B2\u09CD\u09B2\u09CB\u09B2 \u09AC\u09CD\u09AF\u09BE\u09B8 \u09A8\u09BF\u09B0\u09CD\u09AD\u09DF ";
        var expectedExtractedtext = $"{BANGLA_TEXT_1}\n{BANGLA_TEXT_2}\n{BANGLA_TEXT_3}";
        var pdf = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "Bengali.pdf"));
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            PDFont font = PDType0Font.Load(
                document,
                Support.ResourceStream(
                    ((object)this).GetType(),
                    Support.TestPath("pdfbox", "/org/apache/pdfbox/ttf/Lohit-Bengali.ttf")
                )
            );
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.SetFont(font, 18);
                contentStream.NewLineAtOffset(10, 750);
                contentStream.ShowText(Support.TestPath("pdfbox", BANGLA_TEXT_1));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", BANGLA_TEXT_2));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", BANGLA_TEXT_3));
                contentStream.EndText();
            }
            document.Save(pdf);
        }
        if (!TestPDFToImage.DoTestFile(
            pdf,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(pdf)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
        var extracted = GetUnicodeText(pdf);
    }

    internal virtual void TestDevanagari() {
        string DEVANAGARI_TEXT_0 =
            "\u092A\u094D\u0930\u0926\u0947\u0936 \u0917\u094D\u0930\u093E\u092E\u0940\u0923 \u0935\u094D\u092F\u0935\u0938\u093E\u092F\u093F\u0915, \u0932\u0915\u094D\u0937\u094D\u092E\u093F\u092A\u0924\u093F, \u0932\u0915\u094D\u0937\u093F\u0924, \u092E\u0915\u094D\u0916\u093F \u0909\u092A\u0932\u092C\u094D\u0927\u093F, \u092A\u094D\u0930\u0938\u093F\u0926\u094D\u0927\u093F";
        string DEVANAGARI_TEXT_1 =
            "\u0915\u094D\u0937\u0924\u094D\u0930\u093F\u092F \u091C\u094D\u091E\u093E\u0928\u0940 \u0915\u093E \u0936\u0943\u0902\u0917\u093E\u0930";
        string DEVANAGARI_TEXT_2 =
            "\u0916\u0941\u0930\u094D\u0930\u092E \u0916\u0930\u094D\u091A\u0947\u0902 \u091F\u094D\u0930\u0915 \u0909\u0926\u094D\u0917\u092E \u0932\u0915\u094D\u0937\u094D\u092E\u093F\u092A\u0924\u093F \u0917\u094D\u0930\u0939 \u0936\u0943\u0902\u0917\u093E\u0930 \u0939\u0943\u0926\u092F \u0932\u093E\u0921\u093C\u0941 \u0935\u093F\u091F\u094D\u0920\u0932 \u091F\u091F\u094D\u091F\u0942 \u092C\u0941\u0926\u094D\u0927\u0942 \u0922\u0930\u094D\u0930\u093E \u092D\u093C\u0941\u0930\u094D\u0924\u093E \u0915\u092E\u094D\u092A\u094D\u092F\u0941\u091F\u0930";
        string DEVANAGARI_TEXT_3 =
            "\u0932\u0915\u094D\u0937\u094D\u092E\u093F\u092A\u0924\u093F \u0930\u0935\u093F\u0935\u093E\u0930 \u0915\u094B \u0915\u092E\u094D\u092A\u094D\u092F\u0942\u091F\u0930 \u092A\u0930 \u0915\u0935\u093F\u0924\u093E \u0938\u093E\u0901\u0908\u0902 \u0915\u093E \u0928\u093E\u092E \u0932\u0947\u0915\u0930 \u092A\u0922\u093C\u0924\u093E \u0939\u0948";
        var expectedExtractedtext =
            $"{DEVANAGARI_TEXT_0}\n{DEVANAGARI_TEXT_1}\n{DEVANAGARI_TEXT_2}\n{DEVANAGARI_TEXT_3}";
        var pdf = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "Devanagari.pdf"));
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            PDFont font = PDType0Font.Load(
                document,
                Support.ResourceStream(
                    ((object)this).GetType(),
                    Support.TestPath("pdfbox", "/org/apache/pdfbox/ttf/Lohit-Devanagari.ttf")
                )
            );
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.SetFont(font, 18);
                contentStream.NewLineAtOffset(10, 750);
                contentStream.ShowText(Support.TestPath("pdfbox", DEVANAGARI_TEXT_0));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", DEVANAGARI_TEXT_1));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", DEVANAGARI_TEXT_2));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", DEVANAGARI_TEXT_3));
                contentStream.EndText();
            }
            document.Save(pdf);
        }
        if (!TestPDFToImage.DoTestFile(
            pdf,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(pdf)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
        var extracted = GetUnicodeText(pdf);
    }

    internal virtual void TestDevanagari2() {
        var pdf = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "Devanagari2.pdf"));
        using (var doc = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            doc.AddPage(page);
            var codepoints = new int[] {
                2305,
                2306,
                2309,
                2310,
                2311,
                2312,
                2313,
                2315,
                2319,
                2324,
                2325,
                2326,
                2327,
                2328,
                2329,
                2330,
                2331,
                2332,
                2333,
                2335,
                2336,
                2337,
                2339,
                2340,
                2341,
                2342,
                2343,
                2344,
                2346,
                2348,
                2349,
                2350,
                2351,
                2352,
                2354,
                2355,
                2357,
                2358,
                2359,
                2360,
                2361,
                2364,
                2366,
                2367,
                2368,
                2369,
                2370,
                2375,
                2376,
                2379,
                2380,
                2381,
                2396,
                2404,
                2406,
                2407,
                2408,
                2409,
                2410,
                2411,
                2414,
                8204,
            };
            using (var cs = new PDPageContentStream(doc, page)) {
                var @is = Support.ResourceStream(
                    typeof(TestFontEmbedding),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/ttf/NotoSansDevanagari-Regular.ttf"
                    )
                );
                var font = PDType0Font.Load(doc, @is);
                var encoded = font.Encode("A\u200C");
                var val1 = ((sbyte)encoded[0] << 8) + encoded[1];
                var val2 = ((sbyte)encoded[2] << 8) + encoded[3];
                JavaAssertions.Equal(960, val1, null);
                JavaAssertions.Equal(132, val2, null);
                var s = JavaCompat.NewString(codepoints, 0, codepoints.Length);
                cs.BeginText();
                cs.NewLineAtOffset(20, 800);
                cs.SetFont(font, 18);
                cs.ShowText(Support.TestPath("pdfbox", s));
                cs.EndText();
            }
            doc.Save(pdf);
        }
        if (!TestPDFToImage.DoTestFile(
            pdf,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(pdf)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
    }

    internal virtual void TestGujarati() {
        string GUJARATI_TEXT_0 =
            "\u0AA6\u0AB0\u0AC7\u0A95 \u0AB5\u0ACD\u0AAF\u0A95\u0ACD\u0AA4\u0ABF\u0AA8\u0AC7 \u0AB6\u0ABF\u0A95\u0ACD\u0AB7\u0AA3\u0AA8\u0ACB \u0A85\u0AA7\u0ABF\u0A95\u0ABE\u0AB0 \u0A9B\u0AC7";
        string GUJARATI_TEXT_1 =
            "\u0AB6\u0ABF\u0A95\u0ACD\u0AB7\u0ABF\u0AA4 \u0AAE\u0ABE\u0AA3\u0AB8 \u0AB5\u0ABF\u0AB5\u0ABF\u0AA7 \u0AAA\u0ACD\u0AB0\u0A95\u0ABE\u0AB0\u0AA8\u0ABE \u0A95\u0ABE\u0AB0\u0ACD\u0AAF \u0AAA\u0AB0\u0ABF\u0AB2\u0A95\u0ACD\u0AB7\u0ABF\u0AA4 \u0A95\u0AB0\u0AC0 \u0AB6\u0A95\u0AC7";
        string GUJARATI_TEXT_2 =
            "\u0A9F\u0ACD\u0AB0\u0A95 \u0A97\u0AC3\u0AB9 \u0AAA\u0ACD\u0AB0\u0AB8\u0ABF\u0AA6\u0ACD\u0AA7\u0ABF \u0AB6\u0ACD\u0AB0\u0AAE\u0ABF\u0A95 \u0A85\u0A97\u0ACD\u0AA8\u0ABF \u0AA0\u0A95\u0ACD\u0A95\u0AB0 \u0A89\u0AA4\u0ACD\u0AAA\u0AB2 \u0A95\u0AB0\u0ACD\u0AAF\u0AC7";
        string GUJARATI_TEXT_3 =
            "\u0A9C\u0ACD\u0A9E\u0ABE\u0AA8\u0AC0 \u0AAC\u0AC1\u0AA6\u0ACD\u0AA7\u0ABF\u0AAE\u0ABE\u0AA8 \u0A95\u0ACD\u0AB0\u0AAE \u0A97\u0ACD\u0AB0\u0ABE\u0AAE \u0A95\u0AC1\u0AB0\u0ACD\u0AB8\u0AC0 \u0A9F\u0ACD\u0AB0\u0AC1";
        var expectedExtractedtext =
            $"{GUJARATI_TEXT_0}\n{GUJARATI_TEXT_1}\n{GUJARATI_TEXT_2}\n{GUJARATI_TEXT_3}";
        var pdf = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "Gujarati.pdf"));
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            PDFont font = PDType0Font.Load(
                document,
                Support.ResourceStream(
                    ((object)this).GetType(),
                    Support.TestPath("pdfbox", "/org/apache/pdfbox/ttf/Lohit-Gujarati.ttf")
                )
            );
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.SetFont(font, 25);
                contentStream.NewLineAtOffset(10, 750);
                contentStream.ShowText(Support.TestPath("pdfbox", GUJARATI_TEXT_0));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", GUJARATI_TEXT_1));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", GUJARATI_TEXT_2));
                contentStream.NewLineAtOffset(0, -30);
                contentStream.ShowText(Support.TestPath("pdfbox", GUJARATI_TEXT_3));
                contentStream.EndText();
            }
            document.Save(pdf);
        }
        if (!TestPDFToImage.DoTestFile(
            pdf,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(pdf)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
        var extracted = GetUnicodeText(pdf);
    }

    internal virtual void TestMaxEntries() {
        JavaFile file;
        string text;
        text = "\u3042\u3044\u3046\u3048\u304A\u304B\u304D\u304F\u3051\u3053\u3055\u3057\u3059\u305B\u305D\u305F\u3061\u3064\u3066\u3068\u306A\u306B\u306C\u306D\u306E\u306F\u3072\u3075\u3078\u307B\u307E\u307F\u3080\u3081\u3082\u3084\u3086\u3088\u3089\u308A\u308B\u308C\u308D\u308F\u3092\u3093\u30A2\u30A4\u30A6\u30A8\u30AA\u30AB\u30AD\u30AF\u30B1\u30B3\u30B5\u30B7\u30B9\u30BB\u30BD\u30BF\u30C1\u30C4\u30C6\u30C8\u30CA\u30CB\u30CC\u30CD\u30CE\u30CF\u30D2\u30D5\u30D8\u30DB\u30DE\u30DF\u30E0\u30E1\u30E2\u30E4\u30E6\u30E8\u30E9\u30EA\u30EB\u30EC\u30ED\u30EF\u30F2\u30F3\uFF11\uFF12\uFF13\uFF14\uFF15\uFF16\uFF17\uFF18";
        ISet<char> set = new HashSet<char>();
        for (int i = 0; i < text.Length; ++i) {
            set.Add(text[i]);
        }
        JavaAssertions.Equal(ToUnicodeWriter.MAX_ENTRIES_PER_OPERATOR, set.Count, null);
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A0);
            document.AddPage(page);
            var ipafont = JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/fonts/ipag00303"),
                Support.TestPath("pdfbox", "ipag.ttf")
            );
            var font = PDType0Font.Load(document, ipafont);
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.SetFont(font, 20);
                contentStream.NewLineAtOffset(50, 3000);
                contentStream.ShowText(Support.TestPath("pdfbox", text));
                contentStream.EndText();
            }
            file =
                JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "PDFBOX-4302-test.pdf"));
            document.Save(file);
        }
        var extracted = GetUnicodeText(file);
        JavaAssertions.Equal(text, JavaCompat.StringTrim(extracted), null);
    }

    internal virtual void TestToUnicodePrefersUsedCodePoint() {
        int lowCp = -1;
        int highCp = -1;
        using (var ttf = new TTFParser().Parse(new RandomAccessReadBuffer(GetNotoCjk()))) {
            var cmap = ttf.UnicodeCmapLookup;
            var numGlyphs = ttf.MaximumProfile.NumGlyphs;
            bool cjkPair = false;
            for (int gid = 1; gid <= numGlyphs && !cjkPair; gid++) {
                var codes = cmap.GetCharCodes(gid);
                if (codes == null || codes.Count < 2) {
                    continue;
                }
                int lo = -1;
                int hi = -1;
                foreach (var cp in codes) {
                    if (cp <= 65535 && !Support.IsWhitespace(cp) && !Support.IsISOControl(cp)) {
                        if (lo == -1) {
                            lo = cp;
                        } else {
                            hi = cp;
                            break;
                        }
                    }
                }
                if (hi != -1 && (lowCp == -1 || lo >= 11904)) {
                    lowCp = lo;
                    highCp = hi;
                    cjkPair = lo >= 11904;
                }
            }
        }
        JavaAssertions.NotEqual(
            -1,
            highCp,
            "test font has no glyph shared between two printable code points"
        );
        JavaAssertions.Equal(
            new string(Support.ToChars(highCp)),
            JavaCompat.StringTrim(RenderAndExtract(1, highCp)),
            null
        );
        JavaAssertions.Equal(
            new string(Support.ToChars(lowCp)),
            JavaCompat.StringTrim(RenderAndExtract(2, lowCp)),
            null
        );
    }

    internal virtual void TestToUnicodeCjkAndRadicalLookAlike() {
        int ideograph = 39135;
        int radical = 11997;
        using (var ttf = new TTFParser().Parse(new RandomAccessReadBuffer(GetNotoCjk()))) {
            var cmap = ttf.UnicodeCmapLookup;
            var gid = cmap.GetGlyphId(ideograph);
            JavaAssertions.True(
                gid > 0 && gid == cmap.GetGlyphId(radical),
                "test font must map both code points to the same glyph"
            );
            JavaAssertions.Equal(radical, cmap.GetCharCodes(gid)[0], null);
        }
        JavaAssertions.Equal(
            new string(Support.ToChars(ideograph)),
            JavaCompat.StringTrim(RenderAndExtract(3, ideograph)),
            null
        );
        JavaAssertions.Equal(
            new string(Support.ToChars(radical)),
            JavaCompat.StringTrim(RenderAndExtract(4, radical)),
            null
        );
    }

    static Stream GetNotoCjk() {
        return JavaCompat.OpenFileInput(
            Support.TestPath("pdfbox", "target/fonts/NotoSansCJKkr-VF.ttf")
        );
    }

    string RenderAndExtract(int num, int codePoint) {
        var file = JavaCompat.NewJavaFile(
            OUT_DIR,
            Support.TestPath("pdfbox", $"ToUnicode-{num}-U+{JavaCompat.ToHexString(codePoint)}.pdf")
        );
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            var font = PDType0Font.Load(document, GetNotoCjk());
            using (var stream = new PDPageContentStream(document, page)) {
                stream.BeginText();
                stream.SetFont(font, 20);
                stream.NewLineAtOffset(50, 700);
                stream.ShowText(Support.TestPath("pdfbox", new string(Support.ToChars(codePoint))));
                stream.EndText();
            }
            document.Save(file);
        }
        return GetUnicodeText(file);
    }

    void ValidateCIDFontType2(bool useSubset) {
        string text;
        JavaFile file;
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            var input = Support.ResourceStream(
                typeof(PDFont),
                Support.TestPath(
                    "pdfbox",
                    "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                )
            );
            var font = PDType0Font.Load(document, input, useSubset);
            using (var stream = new PDPageContentStream(document, page)) {
                stream.BeginText();
                stream.SetFont(font, 12);
                text = "Unicode \u0440\u0443\u0441\u0441\u043A\u0438\u0439 \u044F\u0437\u044B\u043A Ti\u1EBFng Vi\u1EC7t";
                stream.NewLineAtOffset(50, 600);
                stream.ShowText(Support.TestPath("pdfbox", text));
                stream.EndText();
            }
            file = JavaCompat.NewJavaFile(
                OUT_DIR,
                Support.TestPath("pdfbox", $"CIDFontType2{(useSubset ? "-useSubset" : "")}.pdf")
            );
            document.Save(file);
        }
        var extracted = GetUnicodeText(file);
        JavaAssertions.Equal(text, JavaCompat.StringTrim(extracted), null);
    }

    string GetUnicodeText(JavaFile file) {
        using (var document = Loader.LoadPDF(file)) {
            var stripper = new PDFTextStripper();
            return stripper.GetText(document);
        }
    }

    internal virtual void TestReuseEmbeddedSubsettedFont() {
        string text1 = "The quick brown fox";
        string text2 = "xof nworb kciuq ehT";
        var baos = new JavaByteArrayOutputStream();
        using (var document = new PDDocument()) {
            var page = new PDPage();
            document.AddPage(page);
            var input = Support.ResourceStream(
                typeof(PDFont),
                Support.TestPath(
                    "pdfbox",
                    "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                )
            );
            var font = PDType0Font.Load(document, input);
            using (var stream = new PDPageContentStream(document, page)) {
                stream.BeginText();
                stream.SetFont(font, 20);
                stream.NewLineAtOffset(50, 600);
                stream.ShowText(Support.TestPath("pdfbox", text1));
                stream.EndText();
            }
            document.Save(baos);
        }

        using (var document = Loader.LoadPDF(baos.ToArray())) {
            var page = document.GetPage(0);
            var font = page.Resources.GetFont(COSName.GetPDFName("F1"));
            using (var stream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                true
            )) {
                stream.BeginText();
                stream.SetFont(font, 20);
                stream.NewLineAtOffset(250, 600);
                stream.ShowText(Support.TestPath("pdfbox", text2));
                stream.EndText();
            }
            JavaCompat.ResetMemoryStream(baos);
            document.Save(baos);
        }

        using (var document = Loader.LoadPDF(baos.ToArray())) {
            var stripper = new PDFTextStripper();
            var extractedText = stripper.GetText(document);
            JavaAssertions.Equal($"{text1} {text2}", JavaCompat.StringTrim(extractedText), null);
        }
    }

    internal class TrueTypeEmbedderTester : TrueTypeEmbedder {
        internal TrueTypeEmbedderTester(
            PDDocument document,
            COSDictionary dict,
            TrueTypeFont ttf,
            bool embedSubset,
            TestFontEmbedding __outer
        )
            : base(document, dict, ttf, embedSubset) {
            this.outer = __outer;
        }

        protected internal override void BuildSubset(
            Stream ttfSubset,
            string tag,
            IDictionary<int, int> gidToCid
        ) { }

        static readonly bool __UpstreamBeforeAll;

        static bool __RunUpstreamBeforeAll() {
            SetUp();
            return true;
        }

        static TrueTypeEmbedderTester() {
            __UpstreamBeforeAll = __RunUpstreamBeforeAll();
        }

        readonly TestFontEmbedding outer;
    }

    internal virtual void TestIsEmbeddingPermittedMultipleVersions() {
        using (var doc = new PDDocument()) {
            var cosDictionary = new COSDictionary();
            var input = Support.ResourceStream(
                typeof(PDFont),
                Support.TestPath(
                    "pdfbox",
                    "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                )
            );
            var ttf = new TTFParser().ParseEmbedded(input);
            var tester = new TrueTypeEmbedderTester(doc, cosDictionary, ttf, true, this);
            var mockTtf = JavaMockito.Mock<TrueTypeFont>();
            var mockOS2 = JavaMockito.Mock<OS2WindowsMetricsTable>();
            JavaMockito.Given(mockTtf.OS2Windows).WillReturn(mockOS2);
            bool embeddingIsPermitted;
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(0);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.True(embeddingIsPermitted, null);
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(2);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.False(embeddingIsPermitted, null);
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(4);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.True(embeddingIsPermitted, null);
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(6);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.True(embeddingIsPermitted, null);
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(8);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.True(embeddingIsPermitted, null);
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(10);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.True(embeddingIsPermitted, null);
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(12);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.True(embeddingIsPermitted, null);
            JavaMockito.Given(mockTtf.OS2Windows.FsType).WillReturn(14);
            embeddingIsPermitted = tester.IsEmbeddingPermitted(mockTtf);
            JavaAssertions.True(embeddingIsPermitted, null);
        }
    }

    internal virtual void TestSurrogatePairCharacter() {
        string message = "\uD867\uDE3D\uD867\uDE3D";
        var pdf = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", "PDFBOX-5812.pdf"));
        JavaByteArrayOutputStream baos;
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var ipafont = JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/fonts/ipag00303"),
                Support.TestPath("pdfbox", "ipag.ttf")
            );
            PDFont font = PDType0Font.Load(doc, ipafont);
            using (var contents = new PDPageContentStream(doc, page)) {
                contents.BeginText();
                contents.SetFont(font, 64);
                contents.NewLineAtOffset(100, 700);
                contents.ShowText(Support.TestPath("pdfbox", message));
                contents.EndText();
            }
            baos = new JavaByteArrayOutputStream();
            doc.Save(baos);
            doc.Save(pdf);
        }

        using (var doc = Loader.LoadPDF(baos.ToArray())) {
            var stripper = new PDFTextStripper();
            var text = JavaCompat.StringTrim(stripper.GetText(doc));
            JavaAssertions.Equal(message, text, null);
        }
        if (!TestPDFToImage.DoTestFile(
            pdf,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(pdf)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
    }

    internal virtual void TestSurrogatePairCharacterExceptionIsBmpCodePoint() {
        string message = "\u3042";
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            PDFont font = PDType0Font.Load(
                doc,
                Support.ResourceStream(
                    ((object)this).GetType(),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                    )
                )
            );
            using (var contents = new PDPageContentStream(doc, page)) {
                contents.BeginText();
                contents.SetFont(font, 64);
                contents.NewLineAtOffset(100, 700);
                Exception ex = JavaAssertions.Throws<InvalidOperationException>(
                    () => contents.ShowText(Support.TestPath("pdfbox", message)),
                    null
                );
                JavaAssertions.Equal(
                    "could not find the glyphId for the character: \u3042, codePoint: 12354 (0x3042)",
                    ex.Message,
                    null
                );
                contents.EndText();
            }
        }
    }

    internal virtual void TestSurrogatePairCharacterExceptionIsValidCodePoint() {
        string message = "\uD867\uDE3D";
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            PDFont font = PDType0Font.Load(
                doc,
                Support.ResourceStream(
                    ((object)this).GetType(),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                    )
                )
            );
            using (var contents = new PDPageContentStream(doc, page)) {
                contents.BeginText();
                contents.SetFont(font, 64);
                contents.NewLineAtOffset(100, 700);
                var ex = JavaAssertions.Throws<InvalidOperationException>(
                    () => contents.ShowText(Support.TestPath("pdfbox", message)),
                    null
                );
                JavaAssertions.Equal(
                    "could not find the glyphId for the character: \uD867\uDE3D, codePoint: 171581 (0x29E3D)",
                    ex.Message,
                    null
                );
                contents.EndText();
            }
        }
    }

    internal virtual void TestEmbeddedFontWithZeroWidthChars() {
        string text = "AAA\u200CBBB";
        var baos = new JavaByteArrayOutputStream();
        using (var document = new PDDocument()) {
            var page = new PDPage();
            document.AddPage(page);
            var input = Support.ResourceStream(
                typeof(PDFont),
                Support.TestPath(
                    "pdfbox",
                    "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                )
            );
            var font = PDType0Font.Load(document, input);
            using (var stream = new PDPageContentStream(document, page)) {
                stream.BeginText();
                stream.SetFont(font, 20);
                stream.NewLineAtOffset(50, 600);
                stream.ShowText(Support.TestPath("pdfbox", text));
                stream.EndText();
            }
            document.Save(baos);
        }

        using (var document = Loader.LoadPDF(baos.ToArray())) {
            var stripper = new PDFTextStripper();
            var extractedText = JavaCompat.StringTrim(stripper.GetText(document));
            JavaAssertions.Equal(text, extractedText, null);
            JavaAssertions.Equal(7, extractedText.Length, null);
            JavaAssertions.Equal('\u200C', extractedText[3], null);
            var page = document.GetPage(0);
            var resources = page.Resources;
            var fontNames = resources.FontNames;
            var fontName = JavaCompat.Iterator(fontNames).Next();
            var font = (PDType0Font)resources.GetFont(fontName);
            var encoded = font.Encode((int)'\u200C');
            var code = (encoded[0] << 8) | encoded[1];
            JavaAssertions.Equal((float)0, font.GetWidth(code), null);
            JavaAssertions.Equal((float)0, font.GetWidthFromFont(code), null);
            JavaAssertions.True(font.GetPath(code).Bounds.IsEmpty, null);
            JavaAssertions.False(font.IsDamaged, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1532229104_0dd5eb93453ec45f() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestBengali();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0720509885_6bd734d69b36b58e() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCIDFontType2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2548882495_14f8b2f96e45ad51() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCIDFontType2Subset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0925378862_f07d1c778a55fcb6() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCIDFontType2VerticalSubsetMonospace();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4092567866_b44ec43e5e462d75() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCIDFontType2VerticalSubsetProportional();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4016339170_80a66211233c0d54() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestDevanagari();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4247430032_098837e102a1201d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestDevanagari2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4239234032_b56d5bad87cd21f7() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestEmbeddedFontWithZeroWidthChars();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1574174651_2a9630d6fb16af11() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGujarati();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1498832360_3d1d750d682418a3() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestIsEmbeddingPermittedMultipleVersions();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1015836862_ddf0fdc8901b8040() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestMaxEntries();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4291873876_62ad8efed964bf9e() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestReuseEmbeddedSubsettedFont();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2317728937_2f187268d3077870() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSurrogatePairCharacter();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1022144814_6aff46a338444f7a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSurrogatePairCharacterExceptionIsBmpCodePoint();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2839433367_47844f72da4cdd08() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSurrogatePairCharacterExceptionIsValidCodePoint();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0075874530_89899f68ad06b4e6() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestToUnicodeCjkAndRadicalLookAlike();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1132192851_01ac89a410e73405() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestToUnicodePrefersUsedCodePoint();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static TestFontEmbedding() {
        OUT_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));
        IN_DIR = Support.TestFile(
            Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/ttf")
        );
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
