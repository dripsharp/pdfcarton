// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using CoreJ2K;
using CoreJ2K.Color.Boxes;
using CoreJ2K.j2k.fileformat.metadata;
using CoreJ2K.j2k.fileformat.reader;
using CoreJ2K.j2k.util;
using CoreJ2K.Util;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.Rendering;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// The channel definitions (cdef) of JPEG 2000 files. Their count was not compared with the
/// length of the box, so that a small box had the data after it read as channels.
/// </summary>
public sealed class JpxChannelDefinitionTests {
    // An image of palette indexes is decoded without the second reader.
    [Theory]
    [InlineData(32767, 0, false)]
    [InlineData(32767, 0, true)]
    [InlineData(65535, 0, false)]
    [InlineData(65535, 0, true)]
    [InlineData(1, 5, false)]
    [InlineData(1, 5, true)]
    [InlineData(4, 23, false)]
    [InlineData(4, 23, true)]
    public void ACountThatDoesNotFitItsBoxIsRefused(int count, int length, bool indexed) =>
        AssertRefused(
            Definitions(count, new byte[length]),
            $"too short for its {count} channel",
            indexed
        );

    [Theory]
    [InlineData(0, false)]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(1, true)]
    public void ABoxWithoutACountIsRefused(int length, bool indexed) =>
        AssertRefused(Box("cdef", new byte[length]), $"invalid length of {8 + length}", indexed);

    static void AssertRefused(byte[] box, string message, bool indexed) {
        // The box is followed by enough data for all of its channels.
        var data = Jp2(box, indexed, new byte[400_000]);

        var first = Assert.ThrowsAny<IOException>(() => ReadHeader(data));
        Assert.Contains(message, first.Message);
        var second = Assert.ThrowsAny<IOException>(() => ReadBox(data));
        Assert.Equal(first.Message, second.Message);

        var error = Assert.ThrowsAny<IOException>(() => ImageCodecs.Decode("JPX", data));
        Assert.Equal(first.Message, error.Message);
        Assert.ThrowsAny<IOException>(() => ImageCodecs.ReadSize("JPX", data));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 3)]
    [InlineData(1, 0)]
    [InlineData(3, 0)]
    [InlineData(3, 5)]
    [InlineData(32768, 0)]
    [InlineData(65535, 0)]
    public void ACountThatFitsItsBoxIsRead(int count, int spare) {
        var channels = new byte[6 * count + spare];
        for (var channel = 0; channel < count; channel++) {
            BinaryPrimitives.WriteUInt16BigEndian(channels.AsSpan(6 * channel), (ushort)channel);
            BinaryPrimitives.WriteUInt16BigEndian(
                channels.AsSpan(6 * channel + 4),
                (ushort)(channel + 1)
            );
        }
        foreach (var indexed in new[] { false, true }) {
            var data = Jp2(Definitions(count, channels), indexed, []);

            Assert.Equal(count, ReadHeader(data).ChannelDefinitions?.Channels.Count ?? 0);
            Assert.Equal(count, ReadBox(data).NDefs);
            Assert.Equal(16, ImageCodecs.Decode("JPX", data).Width);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ManyBoxesThatNameTheSameDataAreNotReadAgainAndAgain(bool indexed) {
        // Each of the boxes made 32767 channels of the 200 kB after it.
        var boxes = Enumerable.Repeat(Definitions(32767, []), 100).SelectMany(box => box);
        var data = Jp2([.. boxes], indexed, new byte[200_000]);

        var allocated = Allocated(() => {
            var error = Assert.ThrowsAny<IOException>(() => ImageCodecs.Decode("JPX", data));
            Assert.Contains("JPEG 2000 box", error.Message);
        });
        Assert.InRange(allocated, 0, 2_000_000);

        // The image is left out and the rest of the page is drawn.
        using var document = Loader.LoadPDF(
            Pdf(
                "/MediaBox[0 0 100 100]/Resources<</XObject<</X 4 0 R>>>>",
                "5 0 R",
                Stream("/Subtype/Image/Width 16/Height 16/Filter/JPXDecode", data),
                Stream("", Bytes("q 100 0 0 100 0 0 cm /X Do Q 1 0 0 rg 0 0 100 100 re f"))
            )
        );
        using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
    }

    // All channels so far were searched for an alpha channel after each box.
    [Fact]
    public void ManyBoxesThatAreValidAreReadInLinearTime() {
        const int count = 200_000;
        var boxes = new byte[16 * count];
        var box = Definitions(1, [0, 0, 0, 0, 0, 1]);
        for (var i = 0; i < count; i++) {
            box.CopyTo(boxes, 16 * i);
        }
        var data = Jp2(boxes, indexed: false, []);

        var read = 0;
        var thread = new Thread(() => read = ReadHeader(data).ChannelDefinitions!.Channels.Count) {
            IsBackground = true,
        };
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(10)), "Still running after 10 seconds.");
        Assert.Equal(count, read);
    }

    static J2KMetadata ReadHeader(byte[] data) {
        var reader =
            new FileFormatReader(new ISRandomAccessIO(new MemoryStream(data, writable: false)));
        reader.readFileFormat();
        return reader.Metadata;
    }

    static ChannelDefinitionBox ReadBox(byte[] data) => new(
        new ISRandomAccessIO(new MemoryStream(data, writable: false)),
        data.AsSpan().IndexOf("cdef"u8) - 4
    );

    static byte[] Definitions(int count, byte[] channels) =>
        Box("cdef", [(byte)(count >> 8), (byte)count, .. channels]);

    /// <summary>A 16x16 image, grey or of indexes in a palette of two colours, with more boxes in and after its header.</summary>
    static byte[] Jp2(byte[] header, bool indexed, byte[] after) {
        var parameters = new ParameterList(J2kImage.GetDefaultEncoderParameterList());
        parameters["file_format"] = "off";
        var codestream = J2kImage.ToBytes(
            new InterleavedImageSource(16, 16, 1, 8, [false], [new int[256]]),
            null,
            parameters
        );
        byte[] palette = [
            .. Box("pclr", [0, 2, 3, 7, 7, 7, 0, 0, 0, 255, 255, 255]),
            .. Box("cmap", [0, 0, 1, 0, 0, 0, 1, 1, 0, 0, 1, 2]),
        ];
        return [
            .. Box("jP  ", [0x0d, 0x0a, 0x87, 0x0a]),
            .. Box("ftyp", Bytes("jp2 \0\0\0\0jp2 ")),
            .. Box(
                "jp2h",
                [
                    .. Box("ihdr", [0, 0, 0, 16, 0, 0, 0, 16, 0, 1, 7, 7, 0, 0]),
                    .. Box("colr", [1, 0, 0, 0, 0, 0, (byte)(indexed ? 16 : 17)]),
                    .. indexed ? palette : [],
                    .. header,
                ]
            ),
            .. Box("free", after),
            .. Box("jp2c", codestream),
        ];
    }

    static byte[] Box(string type, byte[] content) {
        var data = new byte[8 + content.Length];
        BinaryPrimitives.WriteInt32BigEndian(data, data.Length);
        Bytes(type).CopyTo(data, 4);
        content.CopyTo(data, 8);
        return data;
    }
}
