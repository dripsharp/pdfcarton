// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Fonts.Cmap;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Blend;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using DripSharp.PdfCarton.Util;
using SkiaSharp;
using Xunit;
using Compat = DripSharp.Runtime;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Code that takes a short cut, compared with the long way round: every short
/// cut must give exactly the same result.
/// </summary>
public sealed class FastPathTests {
    [Theory]
    [InlineData(100, 0.5f)]
    [InlineData(3000, 0.5f)] // enough points to split chunks
    [InlineData(3000, 3f)]
    [InlineData(300, float.PositiveInfinity)]
    [InlineData(300, float.NaN)]
    public void GlyphPositionsFindWhatALinearSearchFinds(int count, float tolerance) {
        var random = new Random(count);
        var positions = new GlyphPositions();
        var all = new List<(float X, float Y)>();
        for (var index = 0; index < count; index++) {
            // Few different values, so that points share x, y or both.
            var x = random.Next(40) == 0 ? float.NaN : random.Next(-80, 80) / 4f;
            var y = random.Next(40) == 0 ? float.NaN : random.Next(-400, 400) / 4f;
            var expected = all.Any(point => point.X >= x - tolerance
                && point.X < x + tolerance
                && point.Y >= y - tolerance
                && point.Y < y + tolerance
            );

            Assert.Equal(expected, positions.HasNear(x, y, tolerance));
            positions.Add(x, y);
            all.Add((x, y));
        }
    }

    [Fact]
    public void TextThatSkipsTheBidiAlgorithmIsLeftToRight() {
        var skipped = 0;
        for (var code = 0; code <= char.MaxValue; code++) {
            var character = ((char)code).ToString();
            if (!PDFTextStripper.IsLeftToRightOnly(character)) {
                continue;
            }
            skipped++;
            foreach (var text in new[] { character, "a" + character + "b", "1" + character + "2" }) {
                var bidi = new Compat.JavaBidi(text, Compat.JavaBidi.DirectionDefaultLeftToRight);
                Assert.False(bidi.IsMixed(), $"U+{code:X4}");
                Assert.Equal(Compat.JavaBidi.DirectionLeftToRight, bidi.GetBaseLevel());
            }
        }
        Assert.True(skipped > 50_000);
        Assert.False(PDFTextStripper.IsLeftToRightOnly("abc \u05D0"));
    }

    [Fact]
    public void ShortNumbersParseToTheClosestFloat() {
        var random = new Random(1);
        for (var index = 0; index < 200_000; index++) {
            var text = random
                .Next(0, (int)Math.Pow(10, random.Next(1, 10)))
                .ToString(CultureInfo.InvariantCulture);
            if (random.Next(4) != 0) {
                text = text.Insert(random.Next(text.Length + 1), ".");
            }
            text = random.Next(5) switch {
                0 => "-" + text,
                1 => "+" + text,
                _ => text,
            };

            var expected = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
            Assert.Equal(expected, new COSFloat(text).FloatValue);
        }
    }

    [Fact]
    public void MatrixProductsMatchTheDefinition() {
        var random = new Random(1);
        for (var index = 0; index < 1000; index++) {
            Matrix a = Any(), b = Any(), c = Any();
            var expected = Product(Product(a, b), c);

            Assert.Equal(expected, a.Multiply(b).Multiply(c));
            Assert.Equal(expected, Matrix.Multiply(a, b, c));
            a.SetProduct(a, b);
            c.SetProduct(a, c);
            Assert.Equal(expected, c);
        }

        Matrix Any() => new(Value(), Value(), Value(), Value(), Value(), Value());
        float Value() => (float)(random.NextDouble() * 200 - 100);

        static Matrix Product(Matrix left, Matrix right) {
            var product = new Matrix();
            for (var row = 0; row < 3; row++)
            for (var column = 0; column < 3; column++) {
                var sum = left.GetValue(row, 0) * right.GetValue(0, column);
                sum += left.GetValue(row, 1) * right.GetValue(1, column);
                sum += left.GetValue(row, 2) * right.GetValue(2, column);
                product.SetValue(row, column, sum);
            }
            return product;
        }
    }

    [Theory]
    [InlineData(0x000000)]
    [InlineData(0xffffff)]
    [InlineData(0x1b60d4)]
    [InlineData(0x80017f)]
    public void MasksBlendAsSkiaBlendsThem(int rgb) {
        // Every coverage (a row each) over every value of each channel.
        var color = 0xff000000 | (uint)rgb;
        var bounds = new SKRectI(0, 0, 256, 256);
        var mask = new byte[256 * 256];
        using var expected =
            new SKBitmap(new SKImageInfo(256, 256, SKColorType.Bgra8888, SKAlphaType.Opaque));
        for (var y = 0; y < 256; y++)
        for (var x = 0; x < 256; x++) {
            mask[y * 256 + x] = (byte)y;
            expected.SetPixel(x, y, new SKColor((byte)x, (byte)(x * 7 + 13), (byte)(255 - x)));
        }
        var actual = expected.GetPixelSpan().ToArray();

        AntialiasedFill.Blend(actual, 1024, mask, bounds, color);
        using (var canvas = new SKCanvas(expected))
        using (var paint = new SKPaint { Color = new SKColor(color), IsAntialias = true })
            AntialiasedFill.Draw(canvas, mask, bounds, paint);

        // Skia rounds differently on ARM, by one at most.
        var tolerance = RuntimeInformation.ProcessArchitecture == Architecture.X64 ? 0 : 1;
        var drawn = expected.GetPixelSpan();
        for (var index = 0; index < actual.Length; index++) {
            Assert.InRange(actual[index] - drawn[index], -tolerance, tolerance);
        }
    }

    [Theory]
    [InlineData(SKPathFillType.Winding)]
    [InlineData(SKPathFillType.EvenOdd)]
    public void WideMasksAreTheirNarrowStripsSideBySide(SKPathFillType fillType) {
        const int width = 400, height = 30, strip = 40;
        var random = new Random((int)fillType);
        float Any(int size) => (float)(random.NextDouble() * (size + 20) - 10);
        for (var round = 0; round < 200; round++) {
            using var path = new SKPath { FillType = fillType };
#pragma warning disable CS0618 // The path stays mutable while it is built.
            path.AddRect(new SKRect(Any(width), Any(height), Any(width), Any(height)));
            path.AddRect(new SKRect(5.3f, 4.2f, 390.1f, 27.7f));
            path.AddRect(new SKRect(7.9f, 6.4f, 388.6f, 25.5f), SKPathDirection.CounterClockwise);
            path.MoveTo(Any(width), Any(height));
            path.LineTo(Any(width), Any(height));
            path.QuadTo(Any(width), Any(height), Any(width), Any(height));
#pragma warning restore CS0618
            var pixels = new byte[width * height * 4];
            random.NextBytes(pixels);
            var expected = pixels.ToArray();

            var all = new SKRectI(0, 0, width, height);
            var wide = AntialiasedFill.Mask(path, all)!;
            AntialiasedFill.Blend(pixels, width * 4, wide, all, 0xff80017f);
            for (var left = 0; left < width; left += strip) {
                var bounds = new SKRectI(left, 0, left + strip, height);
                var narrow = AntialiasedFill.Mask(path, bounds) ?? new byte[strip * height];
                for (var y = 0; y < height; y++) {
                    Assert.Equal(
                        narrow.AsSpan(y * strip, strip).ToArray(),
                        wide.AsSpan(y * width + left, strip).ToArray()
                    );
                }
                AntialiasedFill.Blend(expected, width * 4, narrow, bounds, 0xff80017f);
            }
            Assert.Equal(expected, pixels);
        }
    }

    [Fact]
    public void BinaryImagesTurnGraysBlackBelowTheMiddle() {
        var random = new Random(1);
        for (var width = 1; width <= 20; width++)
        for (var left = 0; left < 9; left++) {
            const int height = 14;
            var rowBytes = left + width + 3;
            var grays = new byte[rowBytes * height];
            random.NextBytes(grays);
            var expected = grays.ToArray();
            for (var y = 1; y < height - 1; y++)
            for (var x = left; x < left + width; x++) {
                expected[y * rowBytes + x] = (byte)(grays[y * rowBytes + x] < 128 ? 0 : 255);
            }

            Graphics2D.Quantize(grays, rowBytes, new SKRectI(left, 1, left + width, height - 1));
            Assert.Equal(expected, grays);
        }
    }

    [Fact]
    public void ImagesDrawnIntoBinaryImagesMapColorByColor() {
        var random = new Random(1);
        var source = DrawingHelpers.CreateBitmap(64, 64, DrawingHelpers.TYPE_INT_RGB);
        for (var y = 0; y < 64; y++)
        for (var x = 0; x < 64; x++) {
            DrawingHelpers.SetRgb(source, x, y, random.Next(1 << 24));
        }
        var target = DrawingHelpers.CreateBitmap(70, 70, DrawingHelpers.TYPE_BYTE_BINARY);
        using (var graphics = new Graphics2D(target)) {
            graphics.DrawImage(source, 3, 5, null);
        }

        for (var y = 0; y < 70; y++)
        for (var x = 0; x < 70; x++) {
            var white = false;
            if (x is >= 3 and < 67 && y is >= 5 and < 69) {
                var color = new SKColor((uint)DrawingHelpers.GetRgb(source, x - 3, y - 5));
                white = (color.Red >> 3) + (color.Green >> 3) + (color.Blue >> 3) > 46;
            }
            Assert.Equal(
                white ? -1 : unchecked((int)0xff000000),
                DrawingHelpers.GetRgb(target, x, y)
            );
        }
    }

    [Fact]
    public void RepeatedColorsConvertAsTheyDoAlone() {
        // 700 colours for 512 places to remember one, so some push others out.
        var random = new Random(1);
        var colors = Enumerable.Range(0, 700).Select(_ => Color()).ToArray();
        var pixels =
            Enumerable.Range(0, 64 * 64).Select(_ => colors[random.Next(colors.Length)]).ToArray();

        var together = Convert(pixels, 64, 64);

        var alone =
            pixels.Distinct().ToDictionary(color => color, color => Convert([color], 1, 1)[0]);
        Assert.Equal(pixels.Select(color => alone[color]), together);

        (int, int, int, int) Color() =>
            (random.Next(256), random.Next(256), random.Next(256), random.Next(256));

        static (int, int, int, int)[] Convert(
            (int R, int G, int B, int A)[] pixels,
            int width,
            int height
        ) {
            var source = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_ARGB);
            var input = DrawingHelpers.GetRaster(source);
            input.SetPixels(
                0,
                0,
                width,
                height,
                pixels.SelectMany(p => new[] { p.R, p.G, p.B, p.A }).ToArray()
            );
            var target = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_ARGB);
            var gray = new ColorSpace(ColorSpace.CS_GRAY);
            new ColorConvertOp(gray).Filter(source, target);
            var output = DrawingHelpers.GetRaster(target).GetPixels(0, 0, width, height, null);
            return Enumerable
                .Range(0, width * height)
                .Select(i => (output[i * 4], output[i * 4 + 1], output[i * 4 + 2], output[i * 4 + 3]))
                .ToArray();
        }
    }

    [Fact]
    public void ShortNumbersReadAsTheirTextDoes() {
        var random = new Random(1);
        var recent = Array.Empty<COSFloat>();
        COSFloat[]? none = null;
        var texts = new[] {
            "-0.0",
            "-.0",
            "+.5",
            "1.50",
            ".",
            "-",
            "+",
            "1.",
            "-1.",
            "00.10",
            "1.2.3",
            "--1",
            "1-2",
            "",
            "9999999",
            "99999999",
            ".9999999",
            "-9999999",
        }.Concat(
            Enumerable
                .Range(0, 100_000)
                .Select(_ => string.Concat(
                    Enumerable
                        .Range(0, random.Next(1, 10))
                        .Select(_ => "00123456789..+-"[random.Next(15)])
                ))
        );
        foreach (var text in texts) {
            var expected = Read(() => COSNumber.Get(text));
            Assert.Equal(expected, Read(() => COSNumber.Get(new StringBuilder(text), ref recent)));
            Assert.Equal(expected, Read(() => COSNumber.Get(new StringBuilder(text), ref none!)));
        }

        static string Read(Func<COSNumber> read) {
            COSNumber number;
            try {
                number = read();
            } catch (Exception exception) { return exception.GetType().Name; }
            using var written = new MemoryStream();
            if (number is COSFloat real) {
                real.WritePDF(written);
            } else {
                ((COSInteger)number).WritePDF(written);
            }
            return $"{number.GetType().Name} {BitConverter.SingleToInt32Bits(number.FloatValue)} {Encoding.ASCII.GetString(written.ToArray())}";
        }
    }

    [Theory]
    [InlineData("0 ", 0L, 1)]
    [InlineData("  12/", 12L, 4)]
    [InlineData("007", 7L, 3)]
    [InlineData("123456789 ", 123456789L, 9)]
    [InlineData("2147483647]", (long)int.MaxValue, 10)]
    [InlineData("999999999999999999 ", 999999999999999999, 18)]
    [InlineData("9223372036854775807 ", long.MaxValue, 19)]
    [InlineData("9223372036854775808 ", null, 0)]
    [InlineData("x", null, 0)]
    [InlineData("-1", null, 0)]
    [InlineData("", null, 0)]
    public void WholeNumbersEndWhereTheirDigitsDo(string text, long? expected, int end) {
        using var source = new RandomAccessReadBuffer(Encoding.ASCII.GetBytes(text));
        var parser = new COSParser(source);
        if (expected is { } value) {
            Assert.Equal(value, parser.ReadLong());
            Assert.Equal(end, source.Position);
            source.Seek(0);
        } else {
            Assert.Throws<IOException>(() => parser.ReadLong());
            Assert.Equal(end, source.Position);
        }
        if (expected <= int.MaxValue) {
            Assert.Equal(expected, parser.ReadInt());
        } else {
            Assert.Throws<IOException>(() => parser.ReadInt());
        }
        Assert.Equal(expected <= int.MaxValue ? end : 0, source.Position);
    }

    [Fact]
    public void NamesReadFromBytesAreTheOnesReadFromText() {
        // Far more names than there are places to remember one.
        for (var round = 0; round < 2; round++)
        for (var index = 0; index < 5000; index++) {
            var text = new string((char)('A' + index % 26), index % 90) + index;
            var name = COSName.GetPDFName(Encoding.UTF8.GetBytes(text).AsSpan());
            Assert.Equal(text, name.Value);
            Assert.Same(COSName.GetPDFName(text), name);
        }
        Assert.Same(
            COSName.GetPDFName("é"),
            COSName.GetPDFName(Encoding.UTF8.GetBytes("é").AsSpan())
        );
        Assert.Same(COSName.Type, COSName.GetPDFName("Type"u8));
        Assert.Equal("", COSName.GetPDFName(ReadOnlySpan<byte>.Empty).Value);
    }

    [Fact]
    public void ThreadsGetTheSameNamesWhileOthersAreCollected() {
        const int count = 20_000;
        var all = new COSName[8][];
        Parallel.For(
            0,
            all.Length,
            thread => {
                all[thread] = new COSName[count];
                for (var index = 0; index < count; index++) {
                    all[thread][index] = COSName.GetPDFName($"Shared{index}");
                    COSName.GetPDFName($"Dropped{thread}x{index}");
                    if (index % 5000 == thread * 600) {
                        GC.Collect();
                    }
                }
            }
        );
        for (var index = 0; index < count; index++) {
            Assert.Equal($"Shared{index}", all[0][index].Value);
            Assert.All(all, names => Assert.Same(all[0][index], names[index]));
        }
    }

    [Fact]
    public void TextSplitsOnSpaceAsWithTheRegularExpression() {
        var random = new Random(1);
        for (var index = 0; index < 50_000; index++) {
            var text = string.Concat(
                Enumerable
                    .Range(0, random.Next(9))
                    .Select(_ => "abc  \t\n\v\f\r\u001c\u0085\u00a0é"[random.Next(14)])
            );
            // String.split drops empty parts at the end, unless nothing was split.
            var expected = StringUtil.PatternSpace.IsMatch(text)
                ? StringUtil.PatternSpace
                    .Split(text)
                    .Reverse()
                    .SkipWhile(part => part.Length == 0)
                    .Reverse()
                : [text];

            Assert.Equal(expected, StringUtil.SplitOnSpace(text));
        }
    }

    [Fact]
    public void OperatorsAreFoundByTheirText() {
        var names = typeof(OperatorName)
            .GetFields()
            .Where(field => field.FieldType == typeof(string))
            .Select(field => (string)field.GetValue(null)!)
            .ToArray();
        Assert.True(names.Length > 70);
        foreach (var name in names) {
            var found = Operator.FindKnown(new StringBuilder(name));
            if (name is "BI" or "ID") {
                Assert.Null(found);
                Assert.NotSame(Operator.GetOperator(name), Operator.GetOperator(name));
            } else {
                Assert.Equal(name, found?.Name);
                Assert.Same(Operator.GetOperator(name), found);
            }
        }
        foreach (var other in new[] { "", "zz", "zzz", "zzzz", "\u0142", "Q\0", "\0Q" }) {
            Assert.Equal(other, Operator.GetOperator(other).Name);
            Assert.Null(Operator.FindKnown(new StringBuilder(other)));
        }
    }

    [Fact]
    public void InflatersOfOneThreadDoNotShareBuffersInUse() {
        var random = new Random(1);
        for (var round = 0; round < 20; round++) {
            // Text-like data, so that matches reach far back into the window.
            var data = Enumerable
                .Range(0, 5)
                .Select(_ => Enumerable
                    .Range(0, random.Next(200_000))
                    .Select(i => (byte)(random.Next(8) + i / 5000))
                    .ToArray()
                )
                .ToArray();
            var engines = data
                .Select(bytes => {
                    using var compressed = new MemoryStream();
                    using (var zlib =
                        new ZLibStream(compressed, CompressionLevel.Optimal, leaveOpen: true)
                    )
                        zlib.Write(bytes);
                    var engine = new Compat.JavaInflateEngine(nowrap: false);
                    engine.SetInput(compressed.ToArray());
                    return engine;
                })
                .ToArray();
            var results = data.Select(_ => new MemoryStream()).ToArray();
            var output = new byte[5000];
            while (engines.Any(engine => !engine.Finished)) {
                for (var index = 0; index < engines.Length; index++) {
                    if (engines[index].Finished) {
                        continue;
                    }
                    results[index].Write(output, 0, engines[index].Inflate(output));
                    if (engines[index].Finished) {
                        engines[index].Release();
                    }
                }
            }

            for (var index = 0; index < data.Length; index++) {
                Assert.Equal(data[index], results[index].ToArray());
            }
        }
    }

    [Fact]
    public void CharacterMapsAnswerAsPlainDictionariesDo() {
        for (var seed = 0; seed < 30; seed++) {
            var random = new Random(seed);
            var askEarly = seed % 3 == 0;
            var (map, strings, codes) =
                (
                    new CMap(),
                    new Dictionary<(int, int), string>(),
                    new Dictionary<string, byte[]>()
                );
            Fill(map, strings, codes, 3000);
            Check(map, strings, codes);

            var (user, userStrings, userCodes) =
                (
                    new CMap(),
                    new Dictionary<(int, int), string>(),
                    new Dictionary<string, byte[]>()
                );
            Fill(user, userStrings, userCodes, seed % 2 * 500);
            user.UseCmap(map);
            foreach (var pair in strings) {
                userStrings[pair.Key] = pair.Value;
            }
            foreach (var ((length, code), text) in userStrings) {
                Assert.Equal(text, user.ToUnicode(code, length));
            }
            foreach (var text in strings.Values.Concat(userCodes.Keys)) {
                Assert.NotNull(user.GetCodesFromUnicode(text));
            }

            void Fill(
                CMap target,
                Dictionary<(int, int), string> expected,
                Dictionary<string, byte[]> reverse,
                int count
            ) {
                var (length, code) = (2, 0);
                for (var index = 0; index < count; index++) {
                    // Mostly runs, some codes twice, and strings that several codes share.
                    if (random.Next(20) == 0) {
                        (length, code) = (random.Next(1, 4), random.Next(65536));
                    } else {
                        code++;
                    }
                    code &= (1 << 8 * length) - 1;
                    var bytes = Enumerable
                        .Range(1, length)
                        .Select(n => (byte)(code >> 8 * (length - n)))
                        .ToArray();
                    var text = ((char)('a' + random.Next(2000))).ToString();
                    target.AddCharMapping(bytes, text);
                    expected[(length, code)] = text;
                    reverse[text] = bytes;
                    if (askEarly && index == count / 2) {
                        Assert.NotNull(target.GetCodesFromUnicode(text));
                    }
                }
            }
        }

        static void Check(
            CMap map,
            Dictionary<(int Length, int Code), string> strings,
            Dictionary<string, byte[]> codes
        ) {
            Assert.True(map.HasUnicodeMappings);
            for (var length = 1; length <= 3; length++)
            for (var code = 0; code < 66_000; code += length == 1 ? 1 : 7) {
                Assert.Equal(
                    strings.GetValueOrDefault((length, code)),
                    map.ToUnicode(code, length)
                );
            }
            foreach (var ((length, code), text) in strings) {
                Assert.Equal(text, map.ToUnicode(code, length));
            }
            foreach (var (text, bytes) in codes) {
                Assert.Equal(bytes, map.GetCodesFromUnicode(text));
            }
            Assert.Null(map.GetCodesFromUnicode("none"));
            Assert.Null(map.ToUnicode(-1, 2));
        }
    }

    [Fact]
    public void PositionsOfARunKeepTheirOwnMatrices() {
        var matrix = new Matrix(2, 0, 0, 3, 10, 20);
        var run = TextPosition.Run.For(null, 0, 600, 800, matrix, 5, 1, null, 12, 12);
        var first = new TextPosition(run, matrix, 15, 20, 5, "a", 97);
        matrix.Translate(5, 0);
        Assert.Same(run, TextPosition.Run.For(run, 0, 600, 800, matrix, 5, 1, null, 12, 12));
        Assert.NotSame(run, TextPosition.Run.For(run, 0, 600, 800, matrix, 6, 1, null, 12, 12));
        var second = new TextPosition(run, matrix, 25, 20, 5, "b", 98);

        Assert.Equal((10f, 20f), (first.X, second.X));
        Assert.Equal(new Matrix(2, 0, 0, 3, 10, 20), first.TextMatrix);
        Assert.Equal([97], first.CharacterCodes);
        // A caller may change the matrix, and then the position has moved.
        first.TextMatrix.Translate(100, 0);
        Assert.Equal(210f, first.TextMatrix.TranslateX);
        Assert.Equal(20f, second.TextMatrix.TranslateX);
    }

    sealed class MatrixKeeper : PDFTextStripper {
        public List<Matrix> Matrices { get; } = [];

        protected internal override void ShowGlyph(
            Matrix textRenderingMatrix,
            PdModel.Font.PDFont font,
            int code,
            Vector displacement
        ) {
            Matrices.Add(textRenderingMatrix);
            base.ShowGlyph(textRenderingMatrix, font, code, displacement);
        }
    }

    [Fact]
    public void AnOverriddenShowGlyphMayKeepItsMatrices() {
        using var document = Draw(
            "BT /F 10 Tf 10 10 Td (abcd) Tj ET",
            "/Font<</F<</Type/Font/Subtype/Type1/BaseFont/Courier>>>>"
        );
        var stripper = new MatrixKeeper();

        Assert.Equal("abcd", stripper.GetText(document).Trim());
        Assert.Equal([10f, 16f, 22f, 28f], stripper.Matrices.Select(matrix => matrix.TranslateX));
    }

    [Fact]
    public void ImagesDrawnAgainLookAsTheyDoAlone() {
        // The same size twice, another size and another image, all much smaller than the originals.
        string[] places = [
            "20 0 0 20 5 5 cm /A Do",
            "20 0 0 20 35 5 cm /A Do",
            "30 0 0 10 65 5 cm /A Do",
            "20 0 0 20 5 35 cm /B Do",
            "20 0 0 20 35 35 cm /A Do",
        ];
        var together = Render(string.Concat(places.Select(place => $"q {place} Q ")));

        // They do not overlap, and the page around them is white.
        var separate = places.Select(Render).Aggregate((a, b) => a.Zip(b, Math.Min).ToArray());
        Assert.Equal(separate, together);
        Assert.True(together.Distinct().Count() > 100);

        static int[] Render(string content) {
            using var document = Draw(content, "/XObject<</A 5 0 R/B 6 0 R>>");
            var image = new PDFRenderer(document).RenderImageWithDPI(0, 72);
            return DrawingHelpers.GetRaster(image).GetPixels(0, 0, 100, 100, null);
        }
    }

    /// <summary>A page of 100 by 100 units. Objects 5 and 6 are images of 200 by 200 pixels.</summary>
    static PDDocument Draw(string content, string resources) {
        var pdf = new StringBuilder("%PDF-1.4\n");
        var number = 0;
        Add("<</Type/Catalog/Pages 2 0 R>>");
        Add("<</Type/Pages/Kids[3 0 R]/Count 1>>");
        Add($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]/Contents 4 0 R/Resources<<{resources}>>>>");
        Add($"<</Length {content.Length}>>\nstream\n{content}\nendstream");
        foreach (var step in new[] { 3, 5 }) {
            var samples = string.Concat(
                Enumerable
                    .Range(0, 200 * 200)
                    .Select(i => ((i % 200 * step + i / 200) % 256).ToString("x2"))
            );
            Add($"<</Type/XObject/Subtype/Image/Width 200/Height 200/BitsPerComponent 8/ColorSpace/DeviceGray/Filter/ASCIIHexDecode/Length {samples.Length}>>\nstream\n{samples}\nendstream");
        }
        pdf.Append("trailer\n<</Size 7/Root 1 0 R>>\n%%EOF");
        return Loader.LoadPDF(Encoding.Latin1.GetBytes(pdf.ToString()));

        void Add(string body) => pdf.Append($"{++number} 0 obj\n{body}\nendobj\n");
    }

    [Fact]
    public void GammaCorrectedBytesAreThoseOfThePower() {
        // A prime step through the bits of every float from 0 to beyond 1.
        for (var bits = 0; bits < 0x3f900000; bits += 4999) {
            Check(BitConverter.Int32BitsToSingle(bits));
        }
        // Both sides of the places where the byte changes.
        for (var index = 1; index < 256; index++) {
            var encoded = (index - 0.5) / 255;
            var linear = (float)(
                encoded <= 0.04045 ? encoded / 12.92 : Math.Pow((encoded + 0.055) / 1.055, 2.4)
            );
            for (var offset = -200; offset <= 200; offset++) {
                Check(
                    BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(linear) + offset)
                );
            }
        }
        foreach (var special in new[] { -1f, -0f, 1f, 2f, float.NegativeInfinity, float.PositiveInfinity }) {
            Check(special);
        }

        static void Check(float value) => Assert.Equal(
            DrawingHelpers.ComponentByte(IccProfileData.SrgbGamma(value)),
            IccProfileData.SrgbGammaByte(value)
        );
    }

    [Theory]
    [InlineData(ColorSpace.CS_GRAY)]
    [InlineData(ColorSpace.CS_sRGB)]
    public void ByteSamplesConvertAsPackedPixelsDo(int through) {
        // Packed pixels do not take the short cut for byte samples.
        var random = new Random(1);
        var colors = Enumerable.Range(0, 700).Select(_ => random.Next(1 << 24)).ToArray();
        var pixels = Enumerable
            .Range(0, 64 * 64)
            .Select(_ => colors[random.Next(colors.Length)])
            .SelectMany(c => new[] { c >> 16, c >> 8 & 255, c & 255 })
            .ToArray();

        Assert.Equal(Convert(DrawingHelpers.TYPE_INT_RGB), Convert(DrawingHelpers.TYPE_3BYTE_BGR));

        int[] Convert(int type) {
            var source = DrawingHelpers.CreateBitmap(64, 64, type);
            DrawingHelpers.GetRaster(source).SetPixels(0, 0, 64, 64, pixels);
            // What was there must be covered, also where it was transparent.
            var target = DrawingHelpers.CreateBitmap(64, 64, DrawingHelpers.TYPE_INT_ARGB);
            DrawingHelpers
                .GetRaster(target)
                .SetPixels(0, 0, 32, 64, Enumerable.Repeat(77, 32 * 64 * 4).ToArray());
            new ColorConvertOp(new ColorSpace(through)).Filter(source, target);
            var result = DrawingHelpers.GetRaster(target).GetPixels(0, 0, 64, 64, null);
            Assert.All(
                Enumerable.Range(0, 64 * 64),
                index => Assert.Equal(255, result[index * 4 + 3])
            );
            return result;
        }
    }

    [Fact]
    public void PackedPixelsReadAndWriteAsTheirSamplesDo() {
        var random = new Random(1);
        var model = DrawingHelpers.GetColorModel(
            DrawingHelpers.CreateBitmap(1, 1, DrawingHelpers.TYPE_INT_ARGB)
        );
        var (together, apart) =
            (
                model.CreateCompatibleWritableRaster(9, 7),
                model.CreateCompatibleWritableRaster(9, 7)
            );
        // Values with too many bits must not reach their neighbours.
        var pixels = Enumerable.Range(0, 5 * 4 * 4).Select(_ => random.Next(-50, 600)).ToArray();
        together.SetPixels(3, 2, 5, 4, pixels);
        for (var band = 0; band < 4; band++) {
            apart.SetSamples(
                3,
                2,
                5,
                4,
                band,
                pixels.Where((_, index) => index % 4 == band).ToArray()
            );
        }

        var all = together.GetPixels(0, 0, 9, 7, null);
        Assert.Equal(all, apart.GetPixels(0, 0, 9, 7, null));
        for (var band = 0; band < 4; band++) {
            Assert.Equal(
                all.Where((_, index) => index % 4 == band),
                apart.GetSamples(0, 0, 9, 7, band, null)
            );
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SoftMasksScaleTheAlphaOfEveryPixel(bool inverted) {
        var mask = DrawingHelpers.CreateBitmap(16, 16, DrawingHelpers.TYPE_BYTE_GRAY);
        DrawingHelpers.GetRaster(mask).SetPixels(0, 0, 16, 16, Enumerable.Range(0, 256).ToArray());
        var dictionary = new COSDictionary();
        dictionary.SetInt(COSName.FunctionType, 2);
        dictionary.SetItem(COSName.Domain, Numbers(0, 1));
        dictionary.SetItem(COSName.C0, Numbers(1));
        dictionary.SetItem(COSName.C1, Numbers(0));
        dictionary.SetInt(COSName.N, 1);
        var softMask = new SoftMask(
            new RgbColor(new SKColor(10, 20, 30, 200)),
            mask,
            new SKRect(5, 3, 21, 19),
            null,
            inverted ? PDFunction.Create(dictionary) : null
        );
        var context = softMask.CreateContext(
            null,
            new SKRectI(0, 0, 30, 30),
            new SKRect(0, 0, 30, 30),
            SKMatrix.Identity,
            null
        );

        // Tiles of different sizes, some of them partly or wholly outside the mask.
        foreach (var (left, top, width, height) in new[] {
            (0, 0, 30, 30),
            (7, 5, 3, 3),
            (18, 10, 12, 2),
            (0, 0, 4, 2),
            (25, 25, 2, 2),
        }) {
            var pixels =
                context.GetRaster(left, top, width, height).GetPixels(0, 0, width, height, null);
            for (var index = 0; index < width * height; index++) {
                var (x, y) = (left + index % width - 5, top + index / width - 3);
                var gray = (y * 16 + x) / 255f;
                var factor = x is < 0 or >= 16 || y is < 0 or >= 16
                    ? 0
                    : inverted
                        ? 1 - gray
                        : gray;
                Assert.Equal([10, 20, 30], pixels.AsSpan(index * 4, 3).ToArray());
                Assert.Equal((int)Math.Floor(200 * factor + 0.5f), pixels[index * 4 + 3]);
            }
        }

        static COSArray Numbers(params int[] values) {
            var array = new COSArray();
            foreach (var value in values) {
                array.Add(COSInteger.Get(value));
            }
            return array;
        }
    }

    [Fact]
    public void LinesGoFromEndToEndInSingleSteps() {
        var random = new Random(1);
        float[] from = [0, 1], to = [1, 0];
        for (var index = 0; index < 2000; index++) {
            var (x0, y0, x1, y1) =
                (
                    random.Next(-9, 9),
                    random.Next(-9, 9),
                    random.Next(-90, 90),
                    random.Next(-90, 90)
                );
            var line = new Line(x0, y0, x1, y1, from, to);
            var points = Points(line);

            Assert.Equal(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) + 1, points.Count);
            Assert.Equal(((x0, y0), (x1, y1)), (points[0], points[^1]));
            foreach (var (a, b) in points.Zip(points.Skip(1))) {
                Assert.Equal(1, Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y)));
            }
            Assert.Equal(from, line.CalcColor(x0, y0));
        }
        Assert.Equal(5001, Points(new Line(0, 0, 5000, -7, from, to)).Count);
        // Whoever asks for a colour may change it.
        new Line(1, 1, 1, 1, from, to).CalcColor(1, 1)[0] = 5;
        Assert.Equal(0, from[0]);

        static List<(int X, int Y)> Points(Line line) {
            var points = new List<(int X, int Y)>();
            foreach (var point in line.Points) {
                points.Add(point);
            }
            return points;
        }
    }

    [Theory]
    [InlineData(0, 0, 40, 0, 0, 30, 3)]
    [InlineData(0, 0, 40, 0, 40, 0, 2)]
    [InlineData(0, 0, 0, 0, 40, 20, 2)]
    [InlineData(0, 0, 40, 20, 0, 0, 2)]
    [InlineData(5, 5, 5, 5, 5, 5, 1)]
    public void TrianglesContainTheirCornersAndNothingOutside(
        int x0,
        int y0,
        int x1,
        int y1,
        int x2,
        int y2,
        int degree
    ) {
        var triangle = new ShadedTriangle(
            [new(x0, y0), new(x1, y1), new(x2, y2)],
            [
                [1, 0, 0],
                [0, 1, 0],
                [0, 0, 1],
            ]
        );

        Assert.Equal(degree, triangle.Deg);
        Assert.True(
            triangle.Contains(x0, y0) && triangle.Contains(x1, y1) && triangle.Contains(x2, y2)
        );
        Assert.False(
            triangle.Contains(-1, 3) || triangle.Contains(41, 3) || triangle.Contains(35, 25)
        );
        if (degree != 3) {
            return;
        }
        Assert.Equal([1, 0, 0], triangle.CalcColor(x0, y0));
        Assert.Equal([0, 1, 0], triangle.CalcColor(x1, y1));
        Assert.Equal([0.25f, 0.25f, 0.5f], triangle.CalcColor(10, 15));
        Assert.True(triangle.Contains(19, 15));
        Assert.False(triangle.Contains(21, 15));
    }

    [Theory]
    [InlineData(0, 256)]
    [InlineData(1, 256)]
    [InlineData(5000, 1)] // one long run, so every code is the one being added
    [InlineData(60_000, 3)]
    [InlineData(60_000, 256)] // enough different codes to fill the table several times
    public void LzwWritesAndReadsAsWithATableOfArrays(int length, int values) {
        var random = new Random(length + values);
        var data = new byte[length];
        for (var index = 0; index < length; index++) {
            data[index] = (byte)random.Next(values);
        }
        var filter = FilterFactory.Instance.GetFilter(COSName.LzwDecode);
        var encoded = new MemoryStream();
        filter.Encode(new MemoryStream(data), encoded, new COSDictionary(), 0);
        var decoded = new MemoryStream();
        filter.Decode(new MemoryStream(encoded.ToArray()), decoded, new COSDictionary(), 0);

        Assert.Equal(SlowlyEncoded(data), encoded.ToArray());
        Assert.Equal(data, decoded.ToArray());

        static byte[] SlowlyEncoded(byte[] data) {
            var bits = new List<int>();
            void Write(int code, int width) {
                for (var bit = width - 1; bit >= 0; bit--) {
                    bits.Add((code >> bit) & 1);
                }
            }
            int Width(int count) => count + 1 >= 2048
                ? 12
                : count + 1 >= 1024
                    ? 11
                    : count + 1 >= 512
                        ? 10
                        : 9;
            var table = new Dictionary<string, int>();
            var next = 258;
            var pattern = "";
            int Code(string text) => text.Length == 1 ? text[0] : table[text];
            Write(256, 9);
            foreach (var value in data) {
                var longer = pattern + (char)value;
                if (longer.Length == 1 || table.ContainsKey(longer)) {
                    pattern = longer;
                    continue;
                }
                var width = Width(next - 1);
                Write(Code(pattern), width);
                table.Add(longer, next++);
                if (next == 4096) {
                    Write(256, width);
                    table.Clear();
                    next = 258;
                }
                pattern = ((char)value).ToString();
            }
            if (pattern != "") {
                Write(Code(pattern), Width(next - 1));
            }
            Write(257, Width(next));
            Write(0, 7);
            return bits
                .Chunk(8)
                .Select(chunk => (byte)
                        chunk
                            .Select((bit, index) => bit << (7 - index))
                            .Aggregate(0, (all, bit) => all | bit)
                )
                .ToArray();
        }
    }

    // The hashes of Python 3.14 with PYTHONHASHSEED=0, a key of zeros.
    [Theory]
    [InlineData("a", 4644417185603328019)]
    [InlineData("abcdefg", 7904145750247929094)]
    [InlineData("abcdefgh", 4574395652268504554)]
    [InlineData("abcdefghijk\u00ff", 5425902632016137965)]
    public void SeededHashesAreSipHash13(string text, ulong hash) =>
        Assert.Equal(hash, Runtime.SeededHash.Compute(Encoding.Latin1.GetBytes(text), 0, 0));

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(61)]
    [InlineData(128)]
    [InlineData(5201)] // runs longer than the longest code
    public void FaxRowsEncodeAsBitByBit(int columns) {
        var random = new Random(columns);
        const int rows = 12;
        var stride = (columns + 7) / 8;
        foreach (var fillOrder in new[] { TIFFExtension.FillLeftToRight, TIFFExtension.FillRightToLeft })
        foreach (var kind in new[] { "white", "black", "dithered", "random", "alike" }) {
            var data = new byte[stride * rows];
            for (var index = 0; index < data.Length; index++) {
                var above = index < stride ? (byte)(random.Next(2) * 255) : data[index - stride];
                data[index] = kind switch {
                    "white" => 0,
                    "black" => 255,
                    "dithered" => (byte)(index / stride % 2 == 0 ? 0x55 : 0xaa),
                    "random" => (byte)random.Next(256),
                    _ => random.Next(4) == 0 ? (byte)(above ^ (1 << random.Next(8))) : above,
                };
            }
            var expected = SlowlyEncoded(data, columns, rows, fillOrder);

            var inOneGo = new MemoryStream();
            new CCITTFaxEncoderStream(inOneGo, columns, rows, fillOrder).Write(
                data,
                0,
                data.Length
            );
            Assert.Equal(expected, inOneGo.ToArray());
            var byteByByte = new MemoryStream();
            var encoder = new CCITTFaxEncoderStream(byteByByte, columns, rows, fillOrder);
            foreach (var value in data) {
                encoder.WriteByte(value);
            }
            Assert.Equal(expected, byteByByte.ToArray());
        }

        static byte[] SlowlyEncoded(byte[] data, int columns, int rows, int fillOrder) {
            var bits = new List<int>();
            var above = new bool[columns];
            for (var row = 0; row < rows; row++) {
                var line = Enumerable
                    .Range(0, columns)
                    .Select(x => (data[row * ((columns + 7) / 8) + x / 8] & (128 >> (x % 8))) != 0)
                    .ToArray();
                // The first pixel after a0 that differs from the one before it, and has this colour.
                int Next(bool[] pixels, int a0, bool black) {
                    for (var x = a0 + 1; x < columns; x++) {
                        if (pixels[x] == black && (x > 0 && pixels[x - 1]) != black) {
                            return x;
                        }
                    }
                    return columns;
                }
                var black = false;
                for (var a0 = -1; a0 < columns; ) {
                    var a1 = Next(line, a0, !black);
                    var b1 = Next(above, a0, !black);
                    var b2 = Next(above, b1, black);
                    if (a1 > b2) {
                        Write(1, 4);
                        a0 = b2;
                    } else if (Math.Abs(a1 - b1) > 3) {
                        var a2 = Next(line, a1, black);
                        Write(1, 3);
                        Run(a1 - Math.Max(a0, 0), black);
                        Run(a2 - a1, !black);
                        a0 = a2;
                    } else {
                        var (code, length) = (a1 - b1) switch {
                            0 => (1, 1),
                            1 => (3, 3),
                            2 => (3, 6),
                            3 => (3, 7),
                            -1 => (2, 3),
                            -2 => (2, 6),
                            _ => (2, 7),
                        };
                        Write(code, length);
                        a0 = a1;
                        black = !black;
                    }
                }
                above = line;
            }
            Write(1, 12);
            Write(1, 12);
            return bits
                .Chunk(8)
                .Select(chunk => (byte)
                        chunk
                            .Select((bit, index) => bit
                                << (fillOrder == TIFFExtension.FillLeftToRight ? 7 - index : index)
                            )
                            .Aggregate(0, (all, bit) => all | bit)
                )
                .ToArray();

            void Run(int length, bool black) {
                for (; length >= 2560; length -= 2560) {
                    Code(2560, black);
                }
                if (length >= 64) {
                    Code(length / 64 * 64, black);
                }
                Code(length % 64, black);
            }
            void Code(int length, bool black) {
                var lengths = black
                    ? CCITTFaxDecoderStream.BLACK_RUN_LENGTHS
                    : CCITTFaxDecoderStream.WhiteRunLengths;
                var codes = black ? CCITTFaxDecoderStream.BLACK_CODES : CCITTFaxDecoderStream.WhiteCodes;
                var width = Array.FindIndex(lengths, all => all.Contains((short)length));
                Write(
                    codes[width][Array.IndexOf(lengths[width], (short)length)],
                    width + (black ? 2 : 4)
                );
            }
            void Write(int code, int width) {
                for (var bit = width - 1; bit >= 0; bit--) {
                    bits.Add((code >> bit) & 1);
                }
            }
        }
    }

    [Fact]
    public void OneBitImagesPackAsPixelByPixel() {
        var random = new Random(1);
        for (var width = 1; width <= 40; width++) {
            const int height = 5;
            var binary =
                DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_BYTE_BINARY);
            // Its colours end in 0 and 1, as black and white do.
            var model = DrawingHelpers.IndexColorModel(1, 2, [200, 3], [9, 70], [12, 131]);
            var raster = model.CreateCompatibleWritableRaster(width, height);
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++) {
                DrawingHelpers.SetRgb(
                    binary,
                    x,
                    y,
                    random.Next(2) == 0 ? -1 : unchecked((int)0xff000000)
                );
                raster.SetPixel(x, y, new[] { random.Next(2) });
            }
            foreach (var image in new[] { binary, DrawingHelpers.CreateImage(model, raster, false, null) }) {
                using var document = new PDDocument();
                using var decoded = new MemoryStream();
                using (var input = CCITTFactory.CreateFromImage(document, image).CreateInputStream()) {
                    input.CopyTo(decoded);
                }
                var bytes = decoded.ToArray();
                Assert.Equal((width + 7) / 8 * height, bytes.Length);
                for (var y = 0; y < height; y++)
                for (var x = 0; x < width; x++) {
                    var bit = bytes[(width + 7) / 8 * y + x / 8] >> (7 - x % 8) & 1;
                    Assert.Equal(DrawingHelpers.GetRgb(image, x, y) & 1, bit);
                }
            }
        }
    }

    [Fact]
    public void DictionariesKeepTheirEntriesInOrder() {
        var random = new Random(3);
        var names =
            Enumerable.Range(0, 60).Select(number => COSName.GetPDFName($"Key{number}")).ToArray();
        for (var round = 0; round < 200; round++) {
            var map = new COSNameMap();
            var expected = new List<(COSName Name, COSBase Value)>();
            var used = random.Next(1, names.Length);
            for (var step = 0; step < 300; step++) {
                var name = names[random.Next(used)];
                var at = expected.FindIndex(entry => entry.Name == name);
                if (random.Next(100) == 0) {
                    map.Clear();
                    expected.Clear();
                } else if (random.Next(3) == 0) {
                    Assert.Equal(at >= 0, map.Remove(name));
                    if (at >= 0) {
                        expected.RemoveAt(at);
                    }
                } else {
                    var value = COSInteger.Get(step);
                    map.Set(name, value);
                    if (at >= 0) {
                        expected[at] = (name, value);
                    } else {
                        expected.Add((name, value));
                    }
                }
                Assert.Equal(expected.Count, map.Count);
                foreach (var other in names) {
                    var found = expected.FindIndex(entry => entry.Name == other);
                    Assert.Same(found < 0 ? null : expected[found].Value, map.Get(other));
                }
                Assert.Equal(expected, map.Select(entry => (entry.Key, entry.Value)));
            }
        }
    }

    [Fact]
    public void DictionariesCanChangeWhileTheyAreRead() {
        var dictionary = new COSDictionary();
        for (var number = 0; number < 40; number++) {
            dictionary.SetInt($"Key{number}", number);
        }

        var seen = new List<string>();
        foreach (var entry in dictionary.Entries) {
            seen.Add(entry.Key.Value);
            var number = int.Parse(entry.Key.Value[3..], CultureInfo.InvariantCulture);
            if (number % 2 == 0 && number < 40) {
                // Entries move together when there is room to gain.
                dictionary.RemoveItem(COSName.GetPDFName($"Key{number + 1}"));
                dictionary.SetInt($"Key{number + 100}", 0);
            }
        }

        Assert.Equal(
            Enumerable
                .Range(0, 20)
                .Select(number => $"Key{number * 2}")
                .Concat(Enumerable.Range(0, 20).Select(number => $"Key{number * 2 + 100}")),
            seen
        );
    }

    [Theory]
    [InlineData("%%EOF", "%a%%EOF")]
    [InlineData("xref", "xxrefre")]
    [InlineData("/ObjStm", "//ObjStmO")]
    public void MarkersAreFoundAsByteByByte(string marker, string letters) {
        var random = new Random(marker.Length);
        for (var round = 0; round < 300; round++) {
            // Pieces end within some of the markers.
            var text = new StringBuilder(new string(' ', random.Next(4) == 0 ? 8180 : 0));
            for (var part = random.Next(12); part >= 0; part--) {
                text.Append(
                    random.Next(3) == 0 ? marker : letters[random.Next(letters.Length)].ToString()
                );
            }
            text.Append(marker, 0, random.Next(marker.Length));
            var data = Encoding.Latin1.GetBytes(text.ToString());
            using var source = new RandomAccessReadBuffer(data);
            using var reference = new RandomAccessReadBuffer(data);
            var parser = new BruteForceParser(source, null);
            long found;
            do {
                found = ReadUntil(reference, marker);
                Assert.Equal(found, parser.FindString(marker.ToCharArray()));
                Assert.Equal(reference.Position, source.Position);
            } while (found >= 0 && !reference.IsEOF);
        }

        static long ReadUntil(RandomAccessReadBuffer source, string marker) {
            var position = -1L;
            var matched = 0;
            var value = source.Read();
            while (value != -1) {
                if (value == marker[matched]) {
                    if (matched++ == 0) {
                        position = source.Position - 1;
                    }
                    if (matched == marker.Length) {
                        return position;
                    }
                } else if (matched > 0) {
                    matched = 0;
                    position = -1;
                    continue;
                }
                value = source.Read();
            }
            return position;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("T")]
    [InlineData("S")]
    [InlineData("TSTTSSTST")]
    public void TheNearestCrossReferenceSectionIsFoundEachTime(string sections) {
        var text = new StringBuilder("%PDF-1.7\n");
        var tables = new List<long>();
        var streams = new List<long>();
        foreach (var section in sections) {
            text.Append(' ', 7 + 6 * text.Length % 31).Append('\n');
            (section == 'T' ? tables : streams).Add(text.Length);
            text.Append(section == 'T' ? "xref\n0 0\n" : "7 0 obj\n<</Type/XRef>>\n");
        }
        using var source = new RandomAccessReadBuffer(Encoding.Latin1.GetBytes(text.ToString()));
        var parser = new BruteForceParser(source, null);

        // Tables come before streams, and lower offsets before higher ones, that are as near.
        for (var offset = 1; offset < text.Length + 20; offset++) {
            var expected = tables
                .Concat(streams)
                .OrderBy(found => Math.Abs(found - offset))
                .FirstOrDefault(-1);
            Assert.Equal(expected, parser.BfSearchForXRef(offset));
        }
    }

    [Fact]
    public void ObjectsOfDamagedFilesAreFoundAsByteByByte() {
        var parts = new[] {
            "1 0 obj",
            "23 0 obj",
            " 7 1 obj",
            "4  0 obj",
            "5 0  obj",
            "x obj",
            "obj",
            "6 x obj",
            "\nendobj",
            "endobj",
            "endo",
            "end",
            "e",
            "\n",
            " ",
            "<</A 1>>",
            "stream",
            "99",
        };
        var random = new Random(5);
        var withObjects = 0;
        for (var round = 0; round < 3000; round++) {
            var text = new StringBuilder("%PDF-1");
            text.Append(new string(' ', random.Next(20) == 0 ? 8170 : 0));
            for (var part = random.Next(14); part >= 0; part--) {
                text.Append(parts[random.Next(parts.Length)]);
            }
            var data = Encoding.Latin1.GetBytes(text.ToString());
            using var source = new RandomAccessReadBuffer(data);
            var expected = Search(text.ToString());
            withObjects += expected.Count > 0 ? 1 : 0;

            var actual = new BruteForceParser(source, null).BFCOSObjectOffsets;

            Assert.Equal(
                expected
                    .OrderBy(entry => entry.Value)
                    .Select(entry => (entry.Key.Number, entry.Key.Generation, entry.Value)),
                actual
                    .OrderBy(entry => entry.Value)
                    .Select(entry => (entry.Key.Number, entry.Key.Generation, entry.Value))
            );
        }
        Assert.True(withObjects > 500);

        static Dictionary<(long Number, int Generation), long> Search(string text) {
            var offsets = new Dictionary<(long, int), long>();
            (long Number, int Generation, long Offset)? last = null;
            var ended = false;
            for (var at = 6; at < text.Length; ) {
                var letter = text[at++];
                if (letter is ' ' or '\n' && Follows(at, "obj")) {
                    var start = at - 2;
                    if (!char.IsAsciiDigit(text[start]) || text[start - 1] is not (' ' or '\n')) {
                        continue;
                    }
                    var generation = text[start--] - '0';
                    while (start > 6 && text[start] is ' ' or '\n' && start > 6) {
                        start--;
                    }
                    var end = start;
                    while (start > 6 && char.IsAsciiDigit(text[start])) {
                        start--;
                    }
                    if (start < end) {
                        if (last is { } previous) {
                            offsets[(previous.Number, previous.Generation)] = previous.Offset;
                        }
                        var digits =
                            new string(text[(start + 1)..].TakeWhile(char.IsAsciiDigit).ToArray());
                        last = (
                            long.Parse(digits, CultureInfo.InvariantCulture),
                            generation,
                            start + 1
                        );
                        ended = false;
                    }
                } else if (letter == 'e' && Follows(at, "ndo")) {
                    ended |= at + 3 == text.Length || Follows(at + 3, "bj");
                }
            }
            if (ended && last is { } final) {
                offsets[(final.Number, final.Generation)] = final.Offset;
            }
            return offsets;

            bool Follows(int at, string expected) =>
                string.CompareOrdinal(text, at, expected, 0, expected.Length) == 0;
        }
    }

    [Fact]
    public void FaxRowsDecodeToTheRowsThatWereEncoded() {
        var random = new Random(9);
        for (var width = 1; width <= 200; width++) {
            const int height = 6;
            var rows = new byte[(width + 7) / 8 * height];
            for (var position = 0; position < width * height; ) {
                var end = Math.Min(width * height, position + random.Next(40));
                var black = random.Next(2) == 1;
                for (; position < end; position++) {
                    if (black) {
                        var x = position % width;
                        rows[position / width * ((width + 7) / 8) + x / 8] |= (byte)(128 >> (x & 7));
                    }
                }
            }
            var parameters = new COSDictionary();
            parameters.SetInt(COSName.Columns, width);
            parameters.SetInt(COSName.Rows, height);
            parameters.SetInt(COSName.K, -1);
            parameters.SetBoolean(COSName.BlackIs1, true);
            var image = new COSDictionary();
            image.SetItem(COSName.Filter, COSName.CcittfaxDecode);
            image.SetItem(COSName.DecodeParms, parameters);
            var filter = new CCITTFaxFilter();
            using var encoded = new MemoryStream();
            filter.Encode(new MemoryStream(rows), encoded, parameters);
            encoded.Position = 0;
            using var decoded = new MemoryStream();

            filter.Decode(encoded, decoded, image, 0);

            Assert.Equal(rows, decoded.ToArray());
        }
    }

    [Fact]
    public void OneBitRowsAddEachBitToTheBitOnItsLeft() {
        var row = new byte[64];
        new Random(4).NextBytes(row);
        var expected = new byte[row.Length];
        var left = 0;
        for (var x = 0; x < row.Length * 8; x++) {
            left ^= row[x / 8] >> (7 - (x & 7)) & 1;
            expected[x / 8] |= (byte)(left << (7 - (x & 7)));
        }
        var parameters = new COSDictionary();
        parameters.SetInt(COSName.Predictor, 2);
        parameters.SetInt(COSName.BitsPerComponent, 1);
        parameters.SetInt(COSName.Columns, row.Length * 8);
        using var decoded = new MemoryStream();
        using (var output = Predictor.WrapPredictor(decoded, parameters)) {
            output.Write(row, 0, row.Length);
        }

        Assert.Equal(expected, decoded.ToArray());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StencilsPaintPixelByPixel(bool inverted) {
        var random = new Random(2);
        using var document = new PDDocument();
        for (var width = 1; width <= 40; width++) {
            const int height = 5;
            var stride = (width + 7) / 8;
            var data = new byte[stride * height];
            for (var index = 0; index < data.Length; index++) {
                data[index] = (byte)(random.Next(3) switch {
                        0 => 0,
                        1 => 255,
                        _ => random.Next(256),
                    }
                );
            }
            var image = Samples(document, data, width, height, 1, PDDeviceGray.Instance);
            image.IsStencil = true;
            if (inverted) {
                image.Decode = Numbers(1, 0);
            }

            var stencil = image.GetStencilImage((RgbColor)SKColors.Red);

            for (var y = 0; y < height; y++) {
                for (var x = 0; x < width; x++) {
                    var bit = data[y * stride + x / 8] >> (7 - (x & 7)) & 1;
                    Assert.Equal(
                        bit == (inverted ? 1 : 0) ? 0xFFFF0000 : 0,
                        (uint)DrawingHelpers.GetRgb(stencil, x, y)
                    );
                }
            }
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    public void SamplesFollowTheDecodeArrayAtEveryBitDepth(int bits) {
        const int width = 53;
        const int height = 7;
        var random = new Random(bits);
        var stride = (width * 3 * bits + 7) / 8;
        var data = new byte[stride * height];
        random.NextBytes(data);
        using var document = new PDDocument();
        foreach (var decode in new[] { new[] { 1f, 0, 1, 0, 1, 0 }, [0, 1, .25f, .75f, .9f, .1f] }) {
            var image = Samples(document, data, width, height, bits, PDDeviceRGB.Instance);
            image.Decode = Numbers(decode);

            var pixels = image.Image;

            for (var y = 0; y < height; y++) {
                for (var x = 0; x < width; x++) {
                    var expected = 0xFFu;
                    for (var band = 0; band < 3; band++) {
                        var value = 0;
                        for (var bit = 0; bit < bits; bit++) {
                            var at = (x * 3 + band) * bits + bit;
                            value = value << 1 | data[y * stride + at / 8] >> (7 - (at & 7)) & 1;
                        }
                        var low = decode[band * 2];
                        var high = decode[band * 2 + 1];
                        var sample = low + value * ((high - low) / (float)((1 << bits) - 1));
                        expected = expected << 8
                            | (byte)
                                Compat.JavaCompat.MathRoundFloat(
                                    (sample - Math.Min(low, high)) / Math.Abs(high - low) * 255f
                                );
                    }
                    Assert.Equal(expected, (uint)DrawingHelpers.GetRgb(pixels, x, y));
                }
            }
        }
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(true, 1)] // the alpha band is a soft mask
    public void AJpxImageIsDecodedOnceForItsFirstDraw(bool alpha, int maskInData) {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(40, 24));
        document.AddPage(page);
        using (var content = new PDPageContentStream(document, page)) {
            content.DrawImage(Jpx(), 0, 0, 40, 24);
        }
        var renderer = new PDFRenderer(document);

        var decodes = ImageReader.DecodesOnCurrentThread;
        _ = renderer.RenderImage(0);
        Assert.Equal(decodes + 1, ImageReader.DecodesOnCurrentThread);

        // Two decodes, as something else takes the samples of the first.
        var twice = Jpx();
        _ = twice.Width;
        twice.CreateInputStream().Dispose();
        var once = Jpx();
        decodes = ImageReader.DecodesOnCurrentThread;
        Assert.Equal(Pixels(twice.Image), Pixels(once.Image));
        Assert.Equal(decodes + 2, ImageReader.DecodesOnCurrentThread);
        // A part of the image, or a smaller image, is decoded as before.
        var part = new SKRectI(3, 2, 20, 11);
        Assert.Equal(Pixels(twice.GetImage(part, 2)), Pixels(Jpx().GetImage(part, 2)));

        PDImageXObject Jpx() {
            var stream = new PDStream(document);
            using (var output = stream.COSObject.CreateRawOutputStream()) {
                output.Write(DecodeFilterBitmapLifetimeTests.Jpx(40, 24, alpha: alpha));
            }
            stream.COSObject.SetItem(COSName.Filter, COSName.JpxDecode);
            stream.COSObject.SetInt(COSName.SmaskInData, maskInData);
            return new PDImageXObject(stream, null);
        }
        static byte[] Pixels(Bitmap bitmap) => bitmap.PixelSpan.ToArray();
    }

    [Theory]
    [InlineData(0x000000)]
    [InlineData(0xffffff)]
    [InlineData(0x757575)]
    [InlineData(0x0000ff)] // a luma between two grays
    [InlineData(0x001080)] // a luma that is a gray
    public void GrayImagesBlendMasksAsSkiaBlendsThem(int rgb) {
        // Every coverage (a row each) over every gray, and shapes in a row.
        var bounds = new SKRectI(0, 0, 256, 256);
        var color = new SKColor(0xff000000 | (uint)rgb);
        var mask = new byte[256 * 256];
        var pixels = new byte[256 * 256];
        for (var index = 0; index < mask.Length; index++) {
            mask[index] = (byte)(index >> 8);
            pixels[index] = (byte)index;
        }
        var luma = 77 * color.Red + 150 * color.Green + 29 * color.Blue;
        if ((luma & 255) == 0) {
            var blended = (byte[])pixels.Clone();
            AntialiasedFill.BlendGray(blended, 256, mask, bounds, luma >> 8);
            Assert.Equal(
                Drawn((canvas, paint) => AntialiasedFill.Draw(canvas, mask, bounds, paint)),
                blended
            );
        }

#pragma warning disable CS0618 // The path stays mutable while it is built.
        using var path = new SKPath();
        path.AddOval(new SKRect(3.3f, 2.1f, 200.7f, 251.9f));
        path.AddOval(new SKRect(203.2f, 9.1f, 209.9f, 30.4f));
#pragma warning restore CS0618
        var image = DrawingHelpers.CreateBitmap(256, 256, DrawingHelpers.TYPE_BYTE_GRAY);
        var graphics = DrawingHelpers.CreateGraphics(image);
        graphics.SetRenderingHint(
            RenderingHints.KEY_ANTIALIASING,
            RenderingHints.VALUE_ANTIALIAS_ON
        );
        graphics.Paint = (RgbColor)color;
        var shape = AntialiasedFill.Mask(path, bounds)!;
        var expected = Drawn((canvas, paint) => AntialiasedFill.Draw(canvas, shape, bounds, paint));
        for (var time = 0; time < 20; time++) {
            pixels.CopyTo(image.PixelSpan);
            graphics.Fill(path);
            Assert.Equal(expected, image.PixelSpan.ToArray());
        }
        graphics.Dispose();

        byte[] Drawn(Action<SKCanvas, SKPaint> draw) {
            using var bitmap =
                new SKBitmap(new SKImageInfo(256, 256, SKColorType.Gray8, SKAlphaType.Opaque));
            Marshal.Copy(pixels, 0, bitmap.GetPixels(), pixels.Length);
            using (var canvas = new SKCanvas(bitmap))
            using (var paint = new SKPaint {
                Color = color,
                IsAntialias = true,
                ColorFilter = DrawingHelpers.JavaGrayLumaFilter,
            })
                draw(canvas, paint);
            return bitmap.GetPixelSpan().ToArray();
        }
    }

    [Fact]
    public void ASoftMaskIsRenderedAgainOnlyWhenItWouldChange() {
        // Glyphs and rectangles, first under one mask and then under another
        // mask, clip, matrix and line width, which the masks' forms inherit.
        var draws = new List<string> { "/M gs 0 0 1 rg BT /F 12 Tf 5 80 Td (m) Tj" };
        draws.AddRange("any glyphs".Select(character => $"({character}) Tj"));
        draws.AddRange([
            "ET q /M gs 5 40 20 9 re f Q",
            "30 40 20 9 re f",
            "/N gs 55 40 20 9 re f",
            "q 0 0 50 100 re W n 5 25 90 9 re f",
            "5 35 90 2 re f Q",
            "q 1 0 0 1 9 0 cm /M gs 0 10 90 9 re f Q",
            "4 w 5 2 90 5 re f",
        ]);

        var (pixels, masks) = Render(string.Join(' ', draws));
        // A dash pattern set again changes nothing, but is another one.
        var (expected, allMasks) = Render(string.Join(" [] 0 d ", draws));

        Assert.Equal(expected, pixels);
        Assert.Equal(draws.Count, allMasks);
        Assert.Equal(5, masks);

        static (byte[] Pixels, int Masks) Render(string content) {
            using var document = new PDDocument();
            var page = new PDPage(new PDRectangle(100, 100));
            document.AddPage(page);
            page.Resources = new PDResources();
            page.Resources.Put(
                COSName.GetPDFName("F"),
                new PDType1Font(Standard14Fonts.FontName.Helvetica)
            );
            foreach (var (name, path) in new[] { ("M", "9 9 80 80 re"), ("N", "9 0 m 60 99 l") }) {
                var form = Stream($".5 g 0 0 100 100 re f 1 G {path} S");
                form.SetItem(COSName.Subtype, COSName.Form);
                form.SetItem(COSName.Bbox, new PDRectangle(100, 100));
                var group = new COSDictionary();
                group.SetItem(COSName.S, COSName.Transparency);
                group.SetItem(COSName.Cs, COSName.Devicegray);
                form.SetItem(COSName.Group, group);
                var mask = new COSDictionary();
                mask.SetItem(COSName.S, COSName.Luminosity);
                mask.SetItem(COSName.G, form);
                var state = new COSDictionary();
                state.SetItem(COSName.Smask, mask);
                page.Resources.Put(COSName.GetPDFName(name), new PDExtendedGraphicsState(state));
            }
            page.SetContents(new PDStream(Stream(content)));
            var renderer = new MaskCounter(document);
            var image = renderer.RenderImage(0, 2);
            return (image.PixelSpan.ToArray(), renderer.Masks);
        }

        static COSStream Stream(string content) {
            var stream = new COSStream();
            using var output = stream.CreateOutputStream();
            output.Write(Encoding.ASCII.GetBytes(content));
            return stream;
        }
    }

    sealed class MaskCounter(PDDocument document) : PDFRenderer(document) {
        internal int Masks { get; private set; }

        protected internal override PageDrawer CreatePageDrawer(PageDrawerParameters parameters) =>
            new Drawer(this, parameters);

        sealed class Drawer(MaskCounter counter, PageDrawerParameters parameters)
            : PageDrawer(parameters) {
            protected internal override void ProcessSoftMask(PDTransparencyGroup group) {
                counter.Masks++;
                base.ProcessSoftMask(group);
            }
        }
    }

    // A clip of several paths is intersected only when it changes, not for each
    // object, nor when the graphics state it was set in is restored.
    [Fact]
    public void AClipIsTransferredOnceForTheObjectsDrawnInIt() {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(100, 100));
        document.AddPage(page);
        var stream = new COSStream();
        using (var output = stream.CreateOutputStream()) {
            output.Write(
                Encoding.ASCII.GetBytes(
                    "10 10 60 60 re W n 50 0 m 99 50 l 50 99 l 0 50 l h W n "
                        + string.Concat(Enumerable.Repeat("q 0 0 99 99 re f 5 5 50 50 re f Q ", 20))
                )
            );
        }
        page.SetContents(new PDStream(stream));
        var renderer = new ClipCounter(document);

        renderer.RenderImage(0, 1);

        Assert.Equal(1, renderer.Clips);
    }

    sealed class ClipCounter(PDDocument document) : PDFRenderer(document) {
        internal int Clips { get; private set; }

        protected internal override PageDrawer CreatePageDrawer(PageDrawerParameters parameters) =>
            new Drawer(this, parameters);

        sealed class Drawer(ClipCounter counter, PageDrawerParameters parameters)
            : PageDrawer(parameters) {
            protected internal override void TransferClip(Graphics2D graphics) {
                counter.Clips++;
                base.TransferClip(graphics);
            }
        }
    }

    [Theory]
    [InlineData("[/Lab <</WhitePoint [.95 1 1.09] /Range [-100 100 -90 110]>>]")]
    [InlineData("[/CalRGB <</WhitePoint [1 1 1] /Gamma [2.2 1.8 2.4] "
        + "/Matrix [.45 .24 .03 .32 .67 .14 .18 .08 .92]>>]")]
    [InlineData("[/CalRGB <</WhitePoint [.9 1 1] /Gamma [2.2 1.8 2.4]>>]")]
    [InlineData("[/CalGray <</WhitePoint [1 1 1] /Gamma 1.7>>]")]
    [InlineData("[/Separation /Spot /DeviceRGB]", "dup 1 exch sub exch dup .6 mul exch dup mul")]
    [InlineData(
        "[/Separation /Spot [/Lab <</WhitePoint [.95 1 1.09]>>]]",
        "dup 90 mul exch dup 60 mul exch 30 mul"
    )]
    [InlineData("[/DeviceN [/A /B] /DeviceRGB]", "2 copy add 2 div")]
    [InlineData("[/DeviceN [/A /B /C /D /E /F /G /H] /DeviceRGB]", "add add add add add 6 div")]
    [InlineData(
        "[/DeviceN [/A /B /C /D /E /F /G /H /I] /DeviceRGB]",
        "add add add add add add 7 div"
    )]
    public void ImagesConvertEachColorAsItsColorSpaceDoes(string colorSpace, string? tint = null) {
        const int width = 60;
        const int height = 20;
        var bands = Create().NumberOfComponents;
        var raster = DrawingHelpers.CreateInterleavedRaster(
            DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
            width,
            height,
            bands,
            new PixelPoint(0, 0)
        );
        var data = ((DataBufferByte)raster.DataBuffer).Data;
        var random = new Random(8);
        random.NextBytes(data);
        // Half of the pixels repeat few colours.
        for (var index = 0; index < data.Length / 2; index++) {
            data[index] = (byte)(random.Next(2) * 200 + index % bands);
        }

        var image = Create().ToRGBImage(raster);

        var decode = Create().GetDefaultDecode(8);
        for (var y = 0; y < height; y++) {
            for (var x = 0; x < width; x++) {
                var components = new float[bands];
                for (var band = 0; band < bands; band++) {
                    var sample = data[(y * width + x) * bands + band] / 255f;
                    components[band] =
                        decode[band * 2] + sample * (decode[band * 2 + 1] - decode[band * 2]);
                }
                // A new colour space, as PDSeparation remembers rounded colours.
                var rgb = Create().ToRGB(components);
                var expected = 0xFFu;
                foreach (var value in rgb) {
                    expected = expected << 8 | (byte)(int)(value * 255);
                }
                Assert.Equal(expected, (uint)DrawingHelpers.GetRgb(image, x, y));
            }
        }

        PDColorSpace Create() {
            var array =
                (COSArray)new PDFStreamParser(Encoding.ASCII.GetBytes(colorSpace)).ParseNextToken();
            if (tint is not null) {
                var function = new COSStream();
                using (var output = function.CreateOutputStream()) {
                    output.Write(Encoding.ASCII.GetBytes("{" + tint + "}"));
                }
                function.SetItem(COSName.FunctionType, COSInteger.Get(4));
                var inputs = array.Get(1) is COSArray names ? names.Count : 1;
                function.SetItem(COSName.Domain, Ranges(inputs, 1));
                function.SetItem(COSName.Range, Ranges(3, array.Get(2) is COSArray ? 100 : 1));
                array.Add(function);
            }
            return PDColorSpace.Create(array);
        }

        static COSArray Ranges(int count, float top) =>
            Numbers([.. Enumerable.Range(0, count * 2).Select(index => index % 2 * top)]);
    }

    // Masks find the edges that bound the spans for many subscanlines at once;
    // here each subscanline is worked out on its own.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MasksCoverWhatEachSubscanlineDoes(bool evenOdd) {
        var random = new Random(11);
        for (var round = 0; round < 400; round++) {
            int width = random.Next(1, 100), height = random.Next(1, 40);
            // Whole coordinates make edges that touch and coincide.
            var whole = round % 2 == 0;
            float Next(int size) =>
                whole ? random.Next(-3, size + 4) : (float)(random.NextDouble() * (size + 6) - 3);
            var types = new List<byte>();
            var points = new List<SKPoint>();
            var lines = new List<(SKPoint From, SKPoint To)>();
            for (var contour = random.Next(1, 5); contour > 0; contour--) {
                var first = points.Count;
                for (var count = random.Next(2, 12); count > 0; count--) {
                    types.Add(points.Count == first ? Path2D.MoveSegment : Path2D.LineSegment);
                    points.Add(new SKPoint(Next(width), Next(height)));
                }
                types.Add(Path2D.CloseSegment);
                for (var index = first; index < points.Count; index++) {
                    var next = index + 1 < points.Count ? index + 1 : first;
                    lines.Add((points[index], points[next]));
                }
            }
            var expected = new byte[width * height];
            for (var y = 0; y < height; y++) {
                var cover = new int[width];
                for (var sub = 0; sub < 8; sub++) {
                    AddSubscanline(lines, y + (2 * sub + 1) / 16.0, cover);
                }
                for (var x = 0; x < width; x++) {
                    expected[y * width + x] = (byte)((cover[x] * 255 + 512) / 2048);
                }
            }

            var mask = AntialiasedFill.Mask(
                [.. types],
                types.Count,
                [.. points],
                evenOdd,
                new SKRectI(0, 0, width, height)
            );

            Assert.Equal(expected, mask?.Take(expected.Length) ?? new byte[expected.Length]);
            if (mask is not null) {
                AntialiasedFill.Return(mask);
            }
        }

        void AddSubscanline(List<(SKPoint From, SKPoint To)> lines, double y, int[] cover) {
            var crossings = new List<(int X, int Winding)>();
            foreach (var (from, to) in lines) {
                var (upper, lower) = from.Y < to.Y ? (from, to) : (to, from);
                if (upper.Y <= y && y < lower.Y) {
                    var slope = ((double)lower.X - upper.X) / ((double)lower.Y - upper.Y);
                    var x = Math.Ceiling((upper.X + (y - upper.Y) * slope) * 256 - 0.5);
                    crossings.Add(((int)x, from.Y < to.Y ? 1 : -1));
                }
            }
            crossings.Sort();
            var winding = 0;
            for (var index = 0; index + 1 < crossings.Count; index++) {
                winding += crossings[index].Winding;
                if (evenOdd ? winding % 2 == 0 : winding == 0) {
                    continue;
                }
                int start = crossings[index].X, end = crossings[index + 1].X;
                for (var x = 0; x < cover.Length; x++) {
                    cover[x] +=
                        Math.Max(0, Math.Min(end, (x + 1) * 256) - Math.Max(start, x * 256));
                }
            }
        }
    }

    // The new image is not filled before the page is cleared, so clearing must
    // reach all of it.
    [Theory]
    [InlineData(0, false)]
    [InlineData(90, false)]
    [InlineData(0, true)]
    [InlineData(270, true)]
    public void ABlankPageIsAllBackground(int rotation, bool blendMode) {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(31.7f, 47.3f)) { Rotation = rotation };
        if (blendMode) {
            var state = new PDExtendedGraphicsState { BlendMode = BlendMode.Multiply };
            page.Resources = new PDResources();
            page.Resources.Add(state);
        }
        document.AddPage(page);
        foreach (var type in Enum.GetValues<ImageType>()) {
            using var image = new PDFRenderer(document).RenderImage(0, 1.3f, type).ToSKBitmap();

            var expected = type == ImageType.Argb ? SKColor.Empty : SKColors.White;
            Assert.All(image.Pixels, pixel => Assert.Equal(expected, pixel));
            if (image.BytesPerPixel == 4) {
                Assert.All(image.Bytes, value => Assert.Equal(expected.Alpha, value));
            }
        }
    }

    [Theory]
    [InlineData(ImageType.Rgb)]
    [InlineData(ImageType.Argb)]
    [InlineData(ImageType.Gray)]
    [InlineData(ImageType.Binary)]
    public void PixelBytesAreTheRenderedPagesPixels(ImageType type) {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(33, 21));
        document.AddPage(page);
        using (var content = new PDPageContentStream(document, page)) {
            content.SetNonStrokingColor(0.2f, 0.7f, 0.4f);
            content.MoveTo(3, 2);
            content.LineTo(30.5f, 9);
            content.LineTo(11, 19.5f);
            content.Fill();
        }

        var image = new PDFRenderer(document).RenderImage(0, 1, type);

        AssertPixelBytes(image);
        Assert.True(image.PixelBytes == image.PixelBytes);
        // The view is live: it shows what is drawn later.
        var before = image.PixelBytes.ToArray();
        using (var graphics = new Graphics2D(image)) {
            graphics.SetColor(SKColors.Black);
            graphics.Fill(new SKRect(0, 0, 5, 5));
        }
        Assert.False(image.PixelBytes.SequenceEqual(before));
        AssertPixelBytes(image);
    }

    // An image over a raster renders its pixels when they are first read.
    [Fact]
    public void PixelBytesOfAnImageOverARasterAreRendered() {
        var raster = DrawingHelpers.CreateInterleavedRaster(
            DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
            5,
            3,
            3,
            new PixelPoint(0, 0)
        );
        new Random(6).NextBytes(((DataBufferByte)raster.DataBuffer).Data);
        var model = new ColorModel(DrawingHelpers.TYPE_3BYTE_BGR);
        Bitmap Create() => DrawingHelpers.CreateImage(model, raster, false, null);

        var bytes = Create().PixelBytes.ToArray();

        using var copy = Create().ToSKBitmap();
        Assert.Equal(copy.Bytes, bytes);
        Assert.Contains(bytes, value => value is not 0 and not 255);
        AssertPixelBytes(Create());
    }

    static void AssertPixelBytes(Bitmap image) {
        using var copy = image.ToSKBitmap();
        Assert.Equal(copy.Info, image.Info);
        Assert.Equal(copy.RowBytes, image.RowBytes);
        Assert.Equal(image.RowBytes * image.Height, image.PixelBytes.Length);
        Assert.Equal(copy.Bytes, image.PixelBytes.ToArray());
    }

    static COSArray Numbers(params float[] values) {
        var array = new COSArray();
        array.SetFloatArray(values);
        return array;
    }

    static PDImageXObject Samples(
        PDDocument document,
        byte[] data,
        int width,
        int height,
        int bits,
        PDColorSpace colorSpace
    ) => new(document, new MemoryStream(data), null, width, height, bits, colorSpace);

    [Theory]
    [InlineData("1 2 3 4 5 3 1 roll", new[] { 1f, 2, 5, 3, 4 })]
    [InlineData("1 2 3 4 5 3 -1 roll", new[] { 1f, 2, 4, 5, 3 })]
    [InlineData("1 2 3 4 5 5 2 roll", new[] { 4f, 5, 1, 2, 3 })]
    [InlineData("1 2 3 4 5 2 3 roll", new[] { 1f, 2, 3, 4, 5 })] // as Java: more places than values
    [InlineData("1 2 3 2 copy", new[] { 1f, 2, 3, 2, 3 })]
    [InlineData("1 2 3 2 index", new[] { 1f, 2, 3, 1 })]
    [InlineData("1 2 exch dup", new[] { 2f, 1, 1 })]
    [InlineData("2147483647 1 add", new[] { 2147483648f })]
    [InlineData("7 2 idiv 7.9 cvi", new[] { 3f, 7 })]
    public void CalculatorFunctionsMoveTheirValues(string code, float[] expected) {
        var stream = new COSStream();
        stream.SetItem(COSName.FunctionType, COSInteger.Get(4));
        stream.SetItem(COSName.Domain, new COSArray());
        var range = new COSArray();
        foreach (var _ in expected) {
            range.Add(new COSFloat(-3e9f));
            range.Add(new COSFloat(3e9f));
        }
        stream.SetItem(COSName.Range, range);
        using (var output = stream.CreateOutputStream()) {
            output.Write(Encoding.ASCII.GetBytes("{" + code + "}"));
        }
        var function = PDFunction.Create(stream);

        Assert.Equal(expected, function.Eval([]));
        // The stack is used again.
        Assert.Equal(expected, function.Eval([]));
    }
}
