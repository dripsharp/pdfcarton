// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Rendering;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;
using FontName = DripSharp.PdfCarton.PdModel.Font.Standard14Fonts.FontName;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// The standard fonts are shared by all threads, and each is loaded when it is first used.
/// Every round has a new copy of the product, in which none of them is loaded yet.
/// </summary>
public sealed class Standard14FontsTests {
    // A round takes a second or two at most. This leaves room for a slow machine.
    const int Seconds = 60;

    static readonly int Threads = Math.Clamp(Environment.ProcessorCount, 4, 16);

    static readonly FontName[] Names = Enum.GetValues<FontName>();

    [Fact]
    public void ManyThreadsCanRenderFromAColdStart() {
        var expected = Render(0);
        // Without this, pages with no text would be equal too.
        Assert.Contains(expected, value => value != expected[0]);
        for (var round = 0; round < 5; round++) {
            RunCold(typeof(Standard14FontsTests), nameof(RenderOnAllThreads), expected);
        }
    }

    // A thread that asked for a loaded font could get null while another thread added one.
    [Theory]
    [InlineData(nameof(ReadMetricsWhileOthersLoad), 40)]
    [InlineData(nameof(ReadGlyphsWhileOthersLoad), 40)]
    public void LoadedFontsStayAvailableWhileOthersLoad(string test, int rounds) {
        for (var round = 0; round < rounds; round++) {
            RunCold(typeof(Standard14FontsTests), test);
        }
    }

    static void RenderOnAllThreads(byte[] expected) =>
        RunTogether(thread => Assert.True(expected.AsSpan().SequenceEqual(Render(thread))));

    static void ReadMetricsWhileOthersLoad() =>
        ReadWhileOthersLoad(font => Standard14Fonts.GetAFM(font.GetName()) != null);

    // With the fonts of the computer, reading takes too long to meet the moment one is added.
    static void ReadGlyphsWhileOthersLoad() {
        FontMappers.Set(new SquareFontMapper());
        ReadWhileOthersLoad(font => !Standard14Fonts.GetGlyphPath(font, "one").IsEmpty);
    }

    /// <summary>One thread loads the fonts. The others keep asking for the first one.</summary>
    static void ReadWhileOthersLoad(Func<FontName, bool> isAvailable) {
        Assert.True(isAvailable(Names[0]));
        var done = false;
        RunTogether(thread => {
            if (thread > 0) {
                while (!Volatile.Read(ref done)) {
                    Assert.True(isAvailable(Names[0]), "The font was gone.");
                }
                return;
            }
            try {
                Assert.All(Names, font => Assert.True(isAvailable(font)));
            } finally {
                Volatile.Write(ref done, true);
            }
        });
    }

    /// <summary>A line of text in each font. The page is the same whichever font is drawn first.</summary>
    static byte[] Render(int first) {
        var fonts = Names.Select((font, i) =>
            $"/F{i}<</Type/Font/Subtype/Type1/BaseFont/{font.GetName()}>>"
        );
        var lines = Names
            .Select((_, i) => (i + first) % Names.Length)
            .Select(i => $"BT/F{i} 12 Tf 10 {10 + 20 * i} Td(Standard 14)Tj ET\n");
        var pdf = Pdf(
            $"/MediaBox[0 0 150 300]/Resources<</Font<<{string.Concat(fonts)}>>>>",
            "4 0 R",
            Stream("", Bytes(string.Concat(lines)))
        );
        using var document = Loader.LoadPDF(pdf);
        using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
        return page.Bytes;
    }

    /// <summary>Runs a method of a test class in a new copy of the product and of the tests.</summary>
    internal static void RunCold(Type type, string method, params object[] arguments) {
        var context = new ColdContext();
        try {
            var tests = context.LoadFromAssemblyName(type.Assembly.GetName());
            Assert.NotSame(type.Assembly, tests);
            tests
                .GetType(type.FullName!, true)!
                .GetMethod(method, BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, BindingFlags.DoNotWrapExceptions, null, arguments, null);
        } finally {
            context.Unload();
        }
    }

    /// <summary>
    /// Starts the action on all threads at once, and throws the first error of any of them.
    /// A thread that never ends is left behind.
    /// </summary>
    internal static void RunTogether(Action<int> action) {
        ExceptionDispatchInfo? error = null;
        var start = new Barrier(Threads);
        var threads = Enumerable
            .Range(0, Threads)
            .Select(number => new Thread(() => {
                try {
                    start.SignalAndWait();
                    action(number);
                } catch (Exception exception) {
                    Interlocked.CompareExchange(
                        ref error,
                        ExceptionDispatchInfo.Capture(exception),
                        null
                    );
                }
            }) {
                IsBackground = true,
            })
            .ToArray();
        foreach (var thread in threads) {
            thread.Start();
        }
        var clock = Stopwatch.StartNew();
        foreach (var thread in threads) {
            var left = TimeSpan.FromSeconds(Seconds) - clock.Elapsed;
            Assert.True(
                thread.Join(left > TimeSpan.Zero ? left : TimeSpan.Zero),
                $"Still running after {Seconds} seconds."
            );
        }
        error?.Throw();
    }

    /// <summary>Has one font, in which every glyph is the same square.</summary>
    sealed class SquareFontMapper : IFontMapper, IFontBoxFont {
        static readonly Path2D Square = CreateSquare();

        static Path2D CreateSquare() {
            var path = PathHelpers.CreatePath();
            path.MoveTo(0, 0);
            path.LineTo(0, 500);
            path.LineTo(500, 500);
            path.LineTo(500, 0);
            path.ClosePath();
            return path;
        }

        public string Name => "Square";

        public BoundingBox FontBBox => new(0, 0, 500, 500);

        public IList<IConvertible> FontMatrix => [0.001f, 0, 0, 0.001f, 0, 0];

        public Path2D GetPath(string name) => Square;

        public float GetWidth(string name) => 500;

        public bool HasGlyph(string name) => true;

        public FontMapping<IFontBoxFont> GetFontBoxFont(
            string baseFont,
            PDFontDescriptor descriptor
        ) => new(this, false);

        public FontMapping<TrueTypeFont> GetTrueTypeFont(
            string baseFont,
            PDFontDescriptor descriptor
        ) => throw new NotSupportedException();

        public CIDFontMapping GetCIDFont(
            string baseFont,
            PDFontDescriptor descriptor,
            PDCIDSystemInfo systemInfo
        ) => throw new NotSupportedException();
    }

    sealed class ColdContext() : AssemblyLoadContext("cold", isCollectible: true) {
        protected override Assembly? Load(AssemblyName name) {
            var path = Path.Combine(AppContext.BaseDirectory, $"{name.Name}.dll");
            return name.Name!.StartsWith("DripSharp.", StringComparison.Ordinal)
                ? LoadFromAssemblyPath(path)
                : null;
        }
    }
}
