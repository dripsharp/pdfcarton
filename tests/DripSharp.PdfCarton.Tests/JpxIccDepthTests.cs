// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using CoreJ2K;
using CoreJ2K.j2k.util;
using CoreJ2K.Util;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Rendering;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// JPEG 2000 images with an ICC profile. The profile was applied with tables that have an entry
/// for each value a sample can have, so that a file of 395 bytes that states a depth of 28 bits
/// needed 1.6 GB.
/// </summary>
public sealed class JpxIccDepthTests {
    const int Megabyte = 1 << 20;

    static readonly int[] Gamma = [563];
    static readonly int[] Rising = [0, 2000, 9000, 30000, 65535];
    static readonly int[] Falling = [65535, 30000, 9000, 100, 0];

    // The hashes are from before the tables were limited. The image has fewer pixels than a table
    // for 17 bits or more has entries, so that those are decoded without one.
    [Theory]
    [InlineData(8, 1, "gamma", "0FC842D8C8DFB06F")]
    [InlineData(8, 1, "rising", "93D4543D6DCE203C")]
    [InlineData(8, 1, "falling", "B4C6AE44B07F4FB5")]
    [InlineData(8, 3, "gamma", "167D412FBB27619D")]
    [InlineData(8, 3, "rising", "0F9E319E1DC6414B")]
    [InlineData(8, 3, "falling", "3D4F7834C56785D0")]
    [InlineData(12, 1, "gamma", "4AC2D1DDDD3BE35F")]
    [InlineData(12, 3, "rising", "53AEDF8C2761C353")]
    [InlineData(16, 1, "gamma", "5C25F34B5843A4DA")]
    [InlineData(16, 1, "rising", "A552862B3EE63749")]
    [InlineData(16, 1, "falling", "AD89CCDF4F89AFB7")]
    [InlineData(16, 3, "gamma", "C1FB90BDECC5F029")]
    [InlineData(16, 3, "rising", "8C644AD4B9C312BE")]
    [InlineData(16, 3, "falling", "D5CD2121BD4DE9E0")]
    [InlineData(17, 1, "gamma", "BCD0A2B5383213B0")]
    [InlineData(17, 1, "falling", "D47AD4B81F090B75")]
    [InlineData(17, 3, "gamma", "3A0447AD3702B06F")]
    [InlineData(20, 1, "rising", "946247CC732C834B")]
    [InlineData(20, 3, "rising", "832E93BE20A54F1D")]
    [InlineData(20, 3, "falling", "F916DD8DEC03EA2E")]
    public void ValidImagesDecodeAsBefore(int bits, int components, string curve, string hash) {
        var values = curve switch {
            "gamma" => Gamma,
            "rising" => Rising,
            _ => Falling,
        };
        Assert.Equal(hash, Hash(Jp2(256, components, bits, bits, values)));
    }

    // 512x512 pixels are as many as the values of 18 bits, so that these have tables.
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void AnImageDecodesTheSameWithAndWithoutTables(int components) {
        foreach (var curve in new[] { Gamma, Rising, Falling }) {
            using var small = Decode(Jp2(64, components, 18, 18, curve));
            using var large = Decode(Jp2(512, components, 18, 18, curve, 64));
            for (var component = 0; component < components; component++) {
                var expected = large.GetComponent(component);
                var actual = small.GetComponent(component);
                for (var i = 0; i < actual.Length; i++) {
                    Assert.Equal(expected[i / 64 * 512 + i % 64], actual[i]);
                }
            }
        }
    }

    [Theory]
    [InlineData(1, 24)]
    [InlineData(1, 28)]
    [InlineData(1, 30)]
    [InlineData(1, 31)]
    [InlineData(3, 24)]
    [InlineData(3, 28)]
    public void ADeepImageDecodesInTheMemoryOfItsPixels(int components, int depth) {
        foreach (var curve in new[] { Gamma, Rising }) {
            var data = Jp2(16, components, 8, depth, curve);
            Assert.InRange(data.Length, 0, 2000);
            ImageCodecs.Decode("JPX", Jp2(16, components, 8, 8, curve));

            var watch = Stopwatch.StartNew();
            var allocated = Allocated(() => {
                var image = ImageCodecs.Decode("JPX", data);
                Assert.Equal(16, image.Width);
            });
            Assert.InRange(allocated, 0, 4 * Megabyte);
            Assert.InRange(watch.Elapsed.TotalSeconds, 0, 5);
        }
    }

    // The decoder does not support the colour transform of 31 bits, or any image over 31 bits.
    [Theory]
    [InlineData(1, 32)]
    [InlineData(1, 38)]
    [InlineData(3, 31)]
    [InlineData(3, 32)]
    [InlineData(3, 38)]
    public void AnUnsupportedDepthIsRefused(int components, int depth) {
        var data = Jp2(16, components, 8, depth, Gamma);
        ImageCodecs.Decode("JPX", Jp2(16, components, 8, 8, Gamma));

        var allocated = Allocated(() => {
            Assert.ThrowsAny<IOException>(() => ImageCodecs.Decode("JPX", data));
            Assert.ThrowsAny<IOException>(() => FilterFactory.Instance
                .GetFilter(COSName.JpxDecode)
                .Decode(new MemoryStream(data), new MemoryStream(), new COSDictionary(), 0)
            );
        });
        Assert.InRange(allocated, 0, 4 * Megabyte);

        using var document = Loader.LoadPDF(Page(data));
        var image =
            (PDImageXObject)document.GetPage(0).Resources.GetXObject(COSName.GetPDFName("X"));
        Assert.ThrowsAny<IOException>(() => image.Image);
    }

    // A curve without entries fails for the first sample, not when the tables are made.
    [Theory]
    [InlineData(8)]
    [InlineData(28)]
    public void ACurveWithoutEntriesIsRefused(int depth) {
        foreach (var components in new[] { 1, 3 }) {
            var data = Jp2(16, components, 8, depth, []);
            Assert.ThrowsAny<IOException>(() => ImageCodecs.Decode("JPX", data));
        }
    }

    [Theory]
    [InlineData(1, 28)]
    [InlineData(3, 28)]
    [InlineData(3, 31)]
    [InlineData(3, 38)]
    public void ThePageGoesOnAfterADeepImage(int components, int depth) {
        using (RenderPage(Page(Jp2(16, components, 8, 8, Gamma)))) { }
        var pdf = Page(Jp2(16, components, 8, depth, Gamma));

        var allocated = Allocated(() => {
            using var page = RenderPage(pdf);
            Assert.Equal(SKColors.Red, page.GetPixel(75, 50));
        });
        Assert.InRange(allocated, 0, 16 * Megabyte);
    }

    // Without tables each sample takes longer, and there can be many of them in a small file.
    [Fact]
    public void ALargeDeepImageStaysWithinThePageTime() {
        var data = Jp2(2000, 3, 8, 28, Gamma, 0);
        var pdf = Page(data);
        try {
            PdfCartonSettings.MaxPageTime = TimeSpan.FromSeconds(0.5);
            using (PageBudget.Begin()) {
                Assert.Throws<PageLimitException>(() => ImageCodecs.Decode("JPX", data));
            }
            Assert.Throws<PageLimitException>(() => RenderPage(pdf).Dispose());
        } finally {
            PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        }
    }

    static byte[] Page(byte[] image) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</XObject<</X 4 0 R>>>>",
        "5 0 R",
        Stream("/Subtype/Image/Width 16/Height 16/Filter/JPXDecode", image),
        Stream("", Bytes("q 100 0 0 100 0 0 cm /X Do Q 1 0 0 rg 50 0 50 100 re f"))
    );

    static InterleavedImage Decode(byte[] data) => J2kImage.FromStream(new MemoryStream(data));

    static string Hash(byte[] data) {
        using var image = Decode(data);
        var samples =
            Enumerable.Range(0, image.NumberOfComponents).SelectMany(image.GetComponent).ToArray();
        return Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes<int>(samples)))[..16];
    }

    /// <summary>
    /// A square image encoded with one depth that states another. All values of the depth are in
    /// the image if it has enough pixels. If a part is given, only that corner is not black.
    /// </summary>
    static byte[] Jp2(
        int size,
        int components,
        int bits,
        int depth,
        int[] curve,
        int? part = null
    ) {
        var parameters = new ParameterList(J2kImage.GetDefaultEncoderParameterList()) {
            ["file_format"] = "off",
            ["lossless"] = "on",
        };
        var samples = new int[components][];
        for (var component = 0; component < components; component++) {
            samples[component] = new int[size * size];
            var width = part ?? size;
            for (var i = 0; i < width * width; i++) {
                var value = width * width >= 1 << bits
                    ? (long)i * (2 * component + 1) + component * 13
                    : (uint)((i + component * 77) * 2654435761);
                samples[component][i / width * size + i % width] = (int)(value % (1L << bits));
            }
        }
        var codestream = J2kImage.ToBytes(
            new InterleavedImageSource(size, size, components, bits, new bool[components], samples),
            null,
            parameters
        );
        var header = codestream.AsSpan().IndexOf([(byte)0xff, (byte)0x51]);
        for (var component = 0; component < components; component++) {
            codestream[header + 40 + 3 * component] = (byte)(depth - 1);
        }
        return [
            .. Box("jP  ", [0x0d, 0x0a, 0x87, 0x0a]),
            .. Box("ftyp", Bytes("jp2 \0\0\0\0jp2 ")),
            .. Box(
                "jp2h",
                [
                    .. Box(
                        "ihdr",
                        [
                            .. BigEndian32(size, size),
                            0,
                            (byte)components,
                            (byte)(depth - 1),
                            7,
                            0,
                            0,
                        ]
                    ),
                    .. Box("colr", [2, 0, 0, .. Profile(components, curve)]),
                ]
            ),
            .. Box("jp2c", codestream),
        ];
    }

    /// <summary>A profile with one curve for every component, and the primaries of sRGB.</summary>
    static byte[] Profile(int components, int[] curve) {
        byte[] curveTag = [
            .. Bytes("curv\0\0\0\0"),
            .. BigEndian32(curve.Length),
            .. curve.SelectMany(value => (byte[])[(byte)(value >> 8), (byte)value]),
            .. new byte[curve.Length % 2 * 2],
        ];
        (string Name, byte[] Data)[] tags = components == 1
            ? [("kTRC", curveTag)]
            : [
                ("rTRC", curveTag),
                ("gTRC", curveTag),
                ("bTRC", curveTag),
                ("rXYZ", Xyz(0.4361, 0.2225, 0.0139)),
                ("gXYZ", Xyz(0.3851, 0.7169, 0.0971)),
                ("bXYZ", Xyz(0.1431, 0.0606, 0.7141)),
            ];
        var table = new List<byte>(BigEndian32(tags.Length));
        var data = new List<byte>();
        var start = 132 + 12 * tags.Length;
        foreach (var (name, tag) in tags) {
            table.AddRange([.. Bytes(name), .. BigEndian32(start + data.Count, tag.Length)]);
            data.AddRange(tag);
        }
        var header = new byte[128];
        BinaryPrimitives.WriteInt32BigEndian(header, start + data.Count);
        header[8] = 2;
        Bytes($"mntr{(components == 1 ? "GRAY" : "RGB ")}XYZ ").CopyTo(header, 12);
        Bytes("acsp").CopyTo(header, 36);
        return [.. header, .. table, .. data];
    }

    static byte[] Xyz(params double[] values) => [
        .. Bytes("XYZ \0\0\0\0"),
        .. BigEndian32([.. values.Select(value => (int)(value * 65536))]),
    ];

    static byte[] Box(string type, byte[] content) => [
        .. BigEndian32(8 + content.Length),
        .. Bytes(type),
        .. content,
    ];
}
