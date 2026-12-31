// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>DCTDecode skips one line feed before a JPEG, and reads the JPEG that follows.</summary>
public sealed class JpegLeadingLineFeedTests {
    const byte LineFeed = 0x0A;

    [Fact]
    public void AnRgbJpegAfterALineFeedIsDrawn() {
        var jpeg = Encoded(SKEncodedImageFormat.Jpeg);

        using var page = RenderPage(Page("RGB", [LineFeed, .. jpeg]));

        // The image is blue, and the page below it red.
        var color = page.GetPixel(50, 50);
        Assert.InRange(color.Blue, 250, 255);
        Assert.InRange(color.Red, 0, 5);
    }

    [Theory]
    [InlineData("RGB")]
    [InlineData("Gray")]
    [InlineData("CMYK", "cmyk.jpg")]
    [InlineData("CMYK", "ycck.jpg")]
    public void ALineFeedBeforeAJpegChangesNothing(string colorSpace, string? fixture = null) {
        var jpeg = fixture is not null
            ? File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", fixture))
            : Encoded(SKEncodedImageFormat.Jpeg, gray: colorSpace == "Gray");
        byte[] shifted = [LineFeed, .. jpeg];

        Assert.Equal(Decode(jpeg), Decode(shifted));

        using var expected = RenderPage(Page(colorSpace, jpeg));
        using var page = RenderPage(Page(colorSpace, shifted));
        Assert.NotEqual(SKColors.Red, expected.GetPixel(50, 50));
        Assert.Equal(expected.Pixels, page.Pixels);
    }

    // The signature is still checked, at the byte where decoding starts.
    [Fact]
    public void OtherDataAfterALineFeedIsLeftOut() {
        var jpeg = Encoded(SKEncodedImageFormat.Jpeg);
        var png = Encoded(SKEncodedImageFormat.Png);
        foreach (var data in (byte[][])
            [
                [LineFeed],
                [LineFeed, .. png],
                [LineFeed, LineFeed, .. jpeg],
            ]
        ) {
            var error = Assert.ThrowsAny<IOException>(() => Decode(data));
            Assert.Contains("does not start as a JPEG", error.Message);

            using var page = RenderPage(Page("RGB", data));
            Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        }
    }

    static byte[] Decode(byte[] data) {
        using var decoded = new MemoryStream();
        new DCTFilter().Decode(new MemoryStream(data), decoded, new COSDictionary(), 0);
        return decoded.ToArray();
    }

    static byte[] Encoded(SKEncodedImageFormat format, bool gray = false) {
        using var bitmap = new SKBitmap(
            new SKImageInfo(
                16,
                16,
                gray ? SKColorType.Gray8 : SKColorType.Rgba8888,
                SKAlphaType.Opaque
            )
        );
        bitmap.Erase(SKColors.Blue);
        using var data = bitmap.Encode(format, 100);
        return data.ToArray();
    }

    static byte[] Page(string colorSpace, byte[] data) {
        using var header = SKCodec.Create(new MemoryStream(data[0] == LineFeed ? data[1..] : data));
        var size = header?.Info.Size ?? new SKSizeI(16, 16);
        return Pdf(
            "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("1 0 0 rg 0 0 100 100 re f q 100 0 0 100 0 0 cm /I Do Q")),
            Stream(
                $"/Subtype/Image/Width {size.Width}/Height {size.Height}/BitsPerComponent 8"
                    + $"/ColorSpace/Device{colorSpace}/Filter/DCTDecode",
                data
            )
        );
    }
}
