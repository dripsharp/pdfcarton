// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Runtime.InteropServices;
using DripSharp.PdfCarton.Cos;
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
public sealed class FastPathTests
{
    [Theory]
    [InlineData(100, 0.5f)]
    [InlineData(3000, 0.5f)] // enough points to split chunks
    [InlineData(3000, 3f)]
    [InlineData(300, float.PositiveInfinity)]
    [InlineData(300, float.NaN)]
    public void GlyphPositionsFindWhatALinearSearchFinds(int count, float tolerance)
    {
        var random = new Random(count);
        var positions = new GlyphPositions();
        var all = new List<(float X, float Y)>();
        for (var index = 0; index < count; index++)
        {
            // Few different values, so that points share x, y or both.
            var x = random.Next(40) == 0 ? float.NaN : random.Next(-80, 80) / 4f;
            var y = random.Next(40) == 0 ? float.NaN : random.Next(-400, 400) / 4f;
            var expected = all.Any(point =>
                point.X >= x - tolerance && point.X < x + tolerance &&
                point.Y >= y - tolerance && point.Y < y + tolerance);

            Assert.Equal(expected, positions.HasNear(x, y, tolerance));
            positions.Add(x, y);
            all.Add((x, y));
        }
    }

    [Fact]
    public void TextThatSkipsTheBidiAlgorithmIsLeftToRight()
    {
        var skipped = 0;
        for (var code = 0; code <= char.MaxValue; code++)
        {
            var character = ((char)code).ToString();
            if (!PDFTextStripper.IsLeftToRightOnly(character)) continue;
            skipped++;
            foreach (var text in new[] { character, "a" + character + "b", "1" + character + "2" })
            {
                var bidi = new Compat.JavaBidi(text, Compat.JavaBidi.DirectionDefaultLeftToRight);
                Assert.False(bidi.IsMixed(), $"U+{code:X4}");
                Assert.Equal(Compat.JavaBidi.DirectionLeftToRight, bidi.GetBaseLevel());
            }
        }
        Assert.True(skipped > 50_000);
        Assert.False(PDFTextStripper.IsLeftToRightOnly("abc \u05D0"));
    }

    [Fact]
    public void ShortNumbersParseToTheClosestFloat()
    {
        var random = new Random(1);
        for (var index = 0; index < 200_000; index++)
        {
            var text = random.Next(0, (int)Math.Pow(10, random.Next(1, 10))).ToString(CultureInfo.InvariantCulture);
            if (random.Next(4) != 0) text = text.Insert(random.Next(text.Length + 1), ".");
            text = random.Next(5) switch { 0 => "-" + text, 1 => "+" + text, _ => text };

            var expected = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
            Assert.Equal(expected, new COSFloat(text).FloatValue());
        }
    }

    [Fact]
    public void MatrixProductsMatchTheDefinition()
    {
        var random = new Random(1);
        for (var index = 0; index < 1000; index++)
        {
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

        static Matrix Product(Matrix left, Matrix right)
        {
            var product = new Matrix();
            for (var row = 0; row < 3; row++)
                for (var column = 0; column < 3; column++)
                {
                    float sum = left.GetValue(row, 0) * right.GetValue(0, column);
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
    public void MasksBlendAsSkiaBlendsThem(int rgb)
    {
        // Every coverage (a row each) over every value of each channel.
        var color = 0xff000000 | (uint)rgb;
        var bounds = new SKRectI(0, 0, 256, 256);
        var mask = new byte[256 * 256];
        using var expected = new SKBitmap(new SKImageInfo(256, 256, SKColorType.Bgra8888, SKAlphaType.Opaque));
        for (var y = 0; y < 256; y++)
            for (var x = 0; x < 256; x++)
            {
                mask[y * 256 + x] = (byte)y;
                expected.SetPixel(x, y, new SKColor((byte)x, (byte)(x * 7 + 13), (byte)(255 - x)));
            }
        var actual = expected.GetPixelSpan().ToArray();

        Compat.PdfCartonAntialiasedFill.Blend(actual, 1024, mask, bounds, color);
        using (var canvas = new SKCanvas(expected))
        using (var paint = new SKPaint { Color = new SKColor(color), IsAntialias = true })
            Compat.PdfCartonAntialiasedFill.Draw(canvas, mask, bounds, paint);

        // Skia rounds differently on ARM, by one at most.
        var tolerance = RuntimeInformation.ProcessArchitecture == Architecture.X64 ? 0 : 1;
        var drawn = expected.GetPixelSpan();
        for (var index = 0; index < actual.Length; index++)
            Assert.InRange(actual[index] - drawn[index], -tolerance, tolerance);
    }

    [Fact]
    public void RepeatedColorsConvertAsTheyDoAlone()
    {
        // 700 colours for 512 places to remember one, so some push others out.
        var random = new Random(1);
        var colors = Enumerable.Range(0, 700).Select(_ => Color()).ToArray();
        var pixels = Enumerable.Range(0, 64 * 64).Select(_ => colors[random.Next(colors.Length)]).ToArray();

        var together = Convert(pixels, 64, 64);

        var alone = pixels.Distinct().ToDictionary(color => color, color => Convert([color], 1, 1)[0]);
        Assert.Equal(pixels.Select(color => alone[color]), together);

        (int, int, int, int) Color() => (random.Next(256), random.Next(256), random.Next(256), random.Next(256));

        static (int, int, int, int)[] Convert((int R, int G, int B, int A)[] pixels, int width, int height)
        {
            var source = Compat.PdfCartonFontCompat.CreateBitmap(width, height, Compat.PdfCartonFontCompat.TYPE_INT_ARGB);
            var input = Compat.PdfCartonFontCompat.GetRaster(source);
            input.SetPixels(0, 0, width, height, pixels.SelectMany(p => new[] { p.R, p.G, p.B, p.A }).ToArray());
            var target = Compat.PdfCartonFontCompat.CreateBitmap(width, height, Compat.PdfCartonFontCompat.TYPE_INT_ARGB);
            var gray = new Compat.JavaColorSpace(Compat.JavaColorSpace.CS_GRAY);
            new Compat.JavaColorConvertOp(gray).Filter(source, target);
            var output = Compat.PdfCartonFontCompat.GetRaster(target).GetPixels(0, 0, width, height, null);
            return Enumerable.Range(0, width * height)
                .Select(i => (output[i * 4], output[i * 4 + 1], output[i * 4 + 2], output[i * 4 + 3])).ToArray();
        }
    }
}
