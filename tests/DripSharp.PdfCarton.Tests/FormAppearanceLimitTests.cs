// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.ExceptionServices;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Forms whose fields share one long value or list, so that a small file asks for gigabytes of
/// appearances. All of them together have the limits of one stream and one page.
/// </summary>
public sealed class FormAppearanceLimitTests : IDisposable {
    // Each of these takes a few seconds at most. This leaves room for a slow machine.
    const int Seconds = 60;

    const string TextArea = "/Ff 4096/Rect[0 0 20 20]";

    static readonly string LongValue = $"/FT/Tx/V({new string('a', 100_000)})";

    readonly SettingsTests.Messages messages = new();

    public FormAppearanceLimitTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() {
        PdfCartonSettings.LoggerFactory = null;
        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
    }

    // The bytes stop these, whatever the time.
    [Theory]
    [InlineData("text area", 3_000)]
    [InlineData("line of text", 3_000)]
    [InlineData("list box", 300)]
    [InlineData("comb", 1)]
    public void FieldsThatShareALongValueStopAtTheLimitOfBytes(string kind, int count) {
        const int limit = 5_000_000;
        PdfCartonSettings.MaxPageTime = null;
        PdfCartonSettings.MaxDecodedStreamBytes = limit;
        var pdf = kind switch {
            "text area" => Form(count, LongValue, TextArea),
            "line of text" => Form(count, LongValue, "/Rect[0 0 20 20]"),
            "list box" => Form(
                count,
                "/FT/Ch",
                "/Opt 5 0 R/Rect[0 0 20 20]",
                $"[{string.Concat(Enumerable.Repeat("(a)", 50_000))}]"
            ),
            _ => Form(
                count,
                "/FT/Tx/V(a)",
                $"/Ff {1 << 24}/MaxLen {int.MaxValue}/MK<</BC[0]>>/Rect[0 0 20 20]"
            ),
        };
        Assert.InRange(pdf.Length, 1, 1_000_000);
        Within(
            Seconds,
            () => {
                using var document = Loader.LoadPDF(pdf);
                var form = document.DocumentCatalog.AcroForm;

                Assert.True(form.NeedAppearances);
                Assert.Contains("MaxDecodedStreamBytes", Assert.Single(Warnings));
                var fields = Terminal(form);
                Assert.Equal(count, fields.Count);
                Assert.InRange(fields.Sum(field => Appearance(field)?.Length ?? 0), 0, limit);
                // No field has a part of an appearance.
                Assert.All(
                    fields,
                    field => Assert.EndsWith("EMC", (Appearance(field) ?? "EMC").Trim())
                );
                Assert.Null(Appearance(fields[^1]));
            }
        );
    }

    // The box is so high that the value is laid out at all nine sizes.
    [Fact]
    public void FieldsWithAnAutomaticSizeStopAtTheLimitOfTime() {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.5);
        var pdf = Form(3_000, LongValue + "/DA(/Helv 0 Tf)", "/Ff 4096/Rect[0 0 20 14000000]");
        Within(
            Seconds,
            () => {
                using var document = Loader.LoadPDF(pdf);
                var form = document.DocumentCatalog.AcroForm;
                Assert.True(form.NeedAppearances);
                Assert.Contains("the limit of 0.5 seconds", Assert.Single(Warnings));
                var error = Assert.ThrowsAny<IOException>(form.RefreshAppearances);
                Assert.Contains("MaxPageTime", error.Message);
            }
        );
    }

    // Every widget looks up each of the fonts again, because they cannot be loaded.
    [Theory]
    [InlineData("open")]
    [InlineData("refresh")]
    [InlineData("page")]
    public void WidgetsThatShareManyDamagedFontsStopAtTheLimitOfTime(string during) {
        const int count = 3_000;
        var fonts = string.Concat(Enumerable.Range(0, count).Select(i => $"/F{i} 7 0 R"));
        var pdf = OneField(
            "/Helv 9 Tf",
            "",
            string.Concat(Enumerable.Repeat("5 0 R ", count)),
            $"/Resources<</Font<<{fonts}>>>>",
            "<</Type/Font/Subtype/CIDFontType0>>"
        );
        Assert.InRange(pdf.Length, 1, 100_000);
        AssertStopsAtTheLimitOfTime(pdf, during, count * count);
    }

    // The default appearance of one field selects many fonts, and each has to be loaded.
    [Fact]
    public void ADefaultAppearanceWithManyFontsStopsAtTheLimitOfTime() {
        const int count = 20_000;
        const string font = "<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>";
        var pdf = OneField(
            string.Concat(Enumerable.Range(0, count).Select(i => $"/F{i} 9 Tf ")),
            string.Concat(Enumerable.Range(0, count).Select(i => $"/F{i} {7 + i} 0 R")),
            "5 0 R",
            "",
            [.. Enumerable.Repeat(font, count)]
        );
        AssertStopsAtTheLimitOfTime(pdf, "open", count);
    }

    static byte[] OneField(
        string defaultAppearance,
        string fonts,
        string widgets,
        string appearance,
        params string[] objects
    ) => HostileFileTests.Numbered([
        Bytes(
            $"<</Type/Catalog/Pages 2 0 R/AcroForm<</NeedAppearances true/Fields[4 0 R]/DA({defaultAppearance})"
                + $"/DR<</Font<</Helv<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>{fonts}>>>>>>>>"
        ),
        Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
        Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>"),
        Bytes($"<</T(a)/FT/Tx/V(new)/Kids[{widgets}]>>"),
        Bytes("<</Type/Annot/Subtype/Widget/Rect[0 0 20 20]/AP<</N 6 0 R>>>>"),
        Bytes($"<</Type/XObject/Subtype/Form/BBox[0 0 20 20]{appearance}/Length 5>>stream\n(old)\nendstream"),
        .. objects.Select(Bytes),
    ]);

    static void AssertNothingChanged(PDAcroForm form) {
        Assert.True(form.NeedAppearances);
        var field = Assert.Single(Terminal(form));
        Assert.Equal("new", field.ValueAsString);
        var stream = field.Widgets[0].GetNormalAppearanceStream();
        using var reader = new StreamReader(stream.COSObject.CreateInputStream());
        Assert.Equal("(old)", reader.ReadToEnd());
    }

    // It counts how often a font is looked up, because the time depends on the machine.
    void AssertStopsAtTheLimitOfTime(byte[] pdf, string during, int lookups) {
        using (var warmUp = Loader.LoadPDF(Form(1, "/FT/Tx/V(x)", TextArea))) {
            Assert.False(warmUp.DocumentCatalog.AcroForm.NeedAppearances);
        }
        using var document = Loader.LoadPDF(pdf);
        var cache = new CountingCache();
        document.ResourceCache = cache;
        var catalog = document.DocumentCatalog;
        PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.05);
        const string message = "form's fields took longer than the limit of 0.05 seconds";
        switch (during) {
            case "open":
                var form = catalog.AcroForm;
                Assert.Contains(message, Assert.Single(Warnings));
                AssertNothingChanged(form);
                Assert.Throws<LimitExceededException>(form.Flatten);
                AssertNothingChanged(form);
                break;
            case "refresh":
                form = catalog.GetAcroForm((IPDDocumentFixup)null!);
                var error = Assert.Throws<LimitExceededException>(form.RefreshAppearances);
                Assert.Contains(message, error.Message);
                AssertNothingChanged(form);
                break;
            default:
                // The page ends, and the next one tries again.
                for (var page = 0; page < 2; page++) {
                    using var budget = PageBudget.Begin();
                    Assert.Throws<PageLimitException>(() => catalog.AcroForm);
                }
                Assert.Empty(Warnings);
                AssertNothingChanged(catalog.GetAcroForm((IPDDocumentFixup)null!));
                break;
        }
        Assert.InRange(cache.Lookups, 0, lookups / 2);
    }

    sealed class CountingCache : DefaultResourceCache {
        internal int Lookups { get; private set; }

        public override PDFont GetFont(COSObject indirect) {
            Lookups++;
            return base.GetFont(indirect);
        }
    }

    // Trying the appearances again would only repeat the error, so the next call returns the form.
    [Fact]
    public void AnUnexpectedErrorDoesNotKeepTheFormFromBeingRead() {
        using var document = Loader.LoadPDF(
            OneField(
                "/T 9 Tf",
                "/T<</Type/Font/Subtype/Type3/FontBBox[0 0 1 1]/FontMatrix[1 0 0 1 0 0]/FirstChar 0/LastChar 0"
                    + "/Widths[1]/CharProcs<<>>/Encoding<</Differences[0/a]>>>>",
                $"5 0 R]/Ff {1 << 24}/MaxLen 3/X[",
                ""
            )
        );
        var catalog = document.DocumentCatalog;
        Assert.Throws<NullReferenceException>(() => catalog.AcroForm);
        AssertNothingChanged(catalog.AcroForm);
    }

    [Fact]
    public void OrdinaryFormsGetAllTheirAppearances() {
        var words = string.Concat(Enumerable.Repeat("Some words of an ordinary answer. ", 8));
        using var document = Loader.LoadPDF(
            Form(5_000, "/FT/Tx/DA(/Helv 0 Tf)", $"/V({words})/Ff 4096/Rect[0 0 200 80]")
        );
        var form = document.DocumentCatalog.AcroForm;

        Assert.False(form.NeedAppearances);
        Assert.All(Terminal(form), field => Assert.Contains("answer.", Appearance(field)));
        form.Flatten();
        Assert.Empty(form.Fields);
        Assert.Empty(Warnings);
    }

    // PDFBox would remove the fields without an appearance, and nothing would show their values.
    [Fact]
    public void AFormWithoutAllItsAppearancesIsNotFlattened() {
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000_000;
        using var document = Loader.LoadPDF(Form(20, LongValue, TextArea));
        var form = document.DocumentCatalog.AcroForm;
        var made = Terminal(form).Count(field => Appearance(field) != null);
        Assert.InRange(made, 1, 19);

        foreach (var flatten in new[] {
            form.Flatten,
            () => form.Flatten([.. form.FieldTree], refreshAppearances: true),
        }) {
            var error = Assert.ThrowsAny<IOException>(flatten);
            Assert.Contains("MaxDecodedStreamBytes", error.Message);
            Assert.Equal(20, Terminal(form).Count);
            Assert.Equal(20, document.GetPage(0).Annotations.Count);
        }

        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        form.RefreshAppearances();
        Assert.All(Terminal(form), field => Assert.NotNull(Appearance(field)));
        form.Flatten();
        Assert.Empty(form.Fields);
    }

    [Fact]
    public void AFieldOverTheLimitKeepsItsAppearance() {
        using var document =
            Loader.LoadPDF(Form(1, "/FT/Tx/V(before)", TextArea + "/MK<</BG[1]>>"));
        var field = (PDTextField)Assert.Single(Terminal(document.DocumentCatalog.AcroForm));
        var before = Appearance(field);
        Assert.Contains("b", before);

        PdfCartonSettings.MaxDecodedStreamBytes = 100_000;
        var error = Assert.ThrowsAny<IOException>(() => field.SetValue(new string('a', 100_000)));
        Assert.Contains("MaxDecodedStreamBytes", error.Message);
        Assert.Equal(before, Appearance(field));

        field.SetValue("after");
        Assert.NotEqual(before, Appearance(field));
    }

    [Fact]
    public void ValuesThatAreSetOneByOneHaveALimitEach() {
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000_000;
        using var document = Loader.LoadPDF(Form(5, "/FT/Tx", TextArea));
        foreach (var field in Terminal(document.DocumentCatalog.AcroForm)) {
            // Each takes 730 KB.
            field.SetValue(new string('a', 100_000));
            Assert.InRange(Appearance(field)!.Length, 500_000, 1_000_000);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ImportedValuesShareOneLimit(bool nested) {
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000_000;
        using var document = Loader.LoadPDF(Form(20, "/FT/Tx", TextArea));
        var form = document.DocumentCatalog.AcroForm;
        var value = new COSString(new string('a', 100_000));
        List<FDFField> imported = [
            .. Enumerable
                .Range(0, 20)
                .Select(i => {
                    var field = new FDFField { PartialFieldName = nested ? $"f{i}" : $"p.f{i}" };
                    field.SetValue(value);
                    return field;
                }),
        ];
        using var fdf = new FDFDocument();
        fdf.Catalog.FDF.Fields =
            nested ? [new FDFField { PartialFieldName = "p", Kids = imported }] : imported;

        var error = Assert.ThrowsAny<IOException>(() => form.ImportFDF(fdf));
        Assert.Contains("MaxDecodedStreamBytes", error.Message);
        var fields = Terminal(form);
        Assert.Contains("(a", Appearance(fields[0]));
        Assert.DoesNotContain("(a", Appearance(fields[^1]));
    }

    [Fact]
    public void AMergedFileStillAsksForTheAppearancesThatWereLeftOut() {
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000_000;
        var merger = new PDFMergerUtility();
        merger.AddSource(new RandomAccessReadBuffer(Form(2, "/FT/Tx/V(x)", TextArea)));
        merger.AddSource(new RandomAccessReadBuffer(Form(20, LongValue, TextArea)));
        using var saved = new MemoryStream();
        merger.DestinationStream = saved;
        merger.MergeDocuments(null!);
        Assert.Contains("MaxDecodedStreamBytes", Assert.Single(Warnings));

        using var merged = Loader.LoadPDF(saved.ToArray());
        var form = merged.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null!);
        Assert.True(form.NeedAppearances);
        var fields = Terminal(form);
        Assert.Equal(22, fields.Count);
        Assert.All(fields.Skip(2), field => Assert.Equal(100_000, field.ValueAsString.Length));
        Assert.Null(Appearance(fields[^1]));
    }

    [Fact]
    public void ThePageThatOpensTheFormEndsIfItsTimeIsUp() {
        using var document = Loader.LoadPDF(Form(1, "/FT/Tx/V(x)", TextArea));
        var catalog = document.DocumentCatalog;
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using (PageBudget.Begin()) {
            Thread.Sleep(50);
            Assert.Throws<PageLimitException>(() => catalog.AcroForm);
        }

        // It was the time of the page, not of the form.
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        Assert.False(catalog.AcroForm.NeedAppearances);
        Assert.NotNull(Appearance(Assert.Single(Terminal(catalog.AcroForm))));
        Assert.Empty(Warnings);
    }

    // Drawing a glyph or reading an image begins a page, or joins the one there is.
    [Fact]
    public void TheTimeOfTheFormCanEndInsideAnotherScope() {
        using var document =
            Loader.LoadPDF(Form(1, "/FT/Tx/V(x)", TextArea + "/AA<</F<</S/JavaScript/JS(x)>>>>"));
        var form = document.DocumentCatalog.AcroForm;
        form.ScriptingHandler = new SlowHandler();
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        var error = Assert.Throws<LimitExceededException>(form.RefreshAppearances);
        Assert.Contains("form's fields took longer", error.Message);
    }

    sealed class SlowHandler : IScriptingHandler {
        public string Format(PDActionJavaScript javaScriptAction, string value) {
            using var budget = PageBudget.Begin();
            Thread.Sleep(50);
            PageBudget.Check();
            return value;
        }

        public string Keyboard(PDActionJavaScript javaScriptAction, string value) => value;

        public bool Validate(PDActionJavaScript javaScriptAction, string value) => true;

        public string Calculate(PDActionJavaScript javaScriptAction, string value) => value;
    }

    // Without those about the fonts of the system, for example.
    IEnumerable<string> Warnings =>
        messages.All.Where(message => message.Contains("PdModel.Fixup"));

    static List<PDTerminalField> Terminal(PDAcroForm form) => [
        .. form.FieldTree.OfType<PDTerminalField>(),
    ];

    static string? Appearance(PDTerminalField field) {
        var stream = Assert.Single(field.Widgets).GetNormalAppearanceStream();
        if (stream == null) {
            return null;
        }
        using var reader = new StreamReader(stream.COSObject.CreateInputStream(), Encoding.Latin1);
        return reader.ReadToEnd();
    }

    /// <summary>A page with so many fields that have the entries, below one with those they inherit.</summary>
    static byte[] Form(int count, string inherited, string entries, string shared = "null") {
        var kids = string.Join(" ", Enumerable.Range(6, count).Select(number => $"{number} 0 R"));
        return HostileFileTests.Numbered([
            Bytes(
                "<</Type/Catalog/Pages 2 0 R/AcroForm<</NeedAppearances true/Fields[4 0 R]/DA(/Helv 9 Tf)"
                    + "/DR<</Font<</Helv<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>>>>>>>>>"
            ),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
            Bytes($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]/Annots[{kids}]>>"),
            Bytes($"<</T(p){inherited}/Kids[{kids}]>>"),
            Bytes(shared),
            .. Enumerable
                .Range(0, count)
                .Select(i =>
                    Bytes($"<</Type/Annot/Subtype/Widget/P 3 0 R/Parent 4 0 R/T(f{i}){entries}>>")
                ),
        ]);
    }

    static byte[] Bytes(string text) => Encoding.Latin1.GetBytes(text);

    /// <summary>Fails if the action takes longer. It may never end, so its thread is left behind.</summary>
    static void Within(int seconds, Action action) {
        ExceptionDispatchInfo? error = null;
        var thread = new Thread(() => {
            try {
                action();
            } catch (Exception exception) {
                error = ExceptionDispatchInfo.Capture(exception);
            }
        }) {
            IsBackground = true,
        };
        thread.Start();
        Assert.True(
            thread.Join(TimeSpan.FromSeconds(seconds)),
            $"Still running after {seconds} seconds."
        );
        error?.Throw();
    }
}
