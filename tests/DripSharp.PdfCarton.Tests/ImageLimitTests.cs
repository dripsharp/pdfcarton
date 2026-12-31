// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Parser;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// MaxImagePixels for images that do not come through a PDF's image filters: the
/// thumbnails in XMP metadata, and the files an application makes images from.
/// </summary>
public sealed class ImageLimitTests : IDisposable {
    // Claimed by files of a few hundred bytes. Four bytes for each pixel are 16 MB.
    const int Claimed = 2_000;
    const int Megabyte = 1 << 20;

    public void Dispose() =>
        PdfCartonSettings.MaxImagePixels = PdfCartonSettings.DefaultMaxImagePixels;

    [Fact]
    public void PreflightReportsAThumbnailOverTheLimit() {
        var pdf = WithThumbnails(Jpeg(Claimed, Claimed));
        ThumbnailErrors(WithThumbnails(Jpeg(8, 8)));
        PdfCartonSettings.MaxImagePixels = Claimed * Claimed - 1;

        IList<ValidationResult.ValidationError> errors = [];
        var allocated = Allocated(() => errors = ThumbnailErrors(pdf));

        Assert.InRange(allocated, 0, 8 * Megabyte);
        var error = Assert.Single(errors, error => error.Details.Contains("MaxImagePixels"));
        Assert.Equal(PreflightConstants.ErrorMetadataFormat, error.ErrorCode);
        Assert.Contains("Image of 2000x2000 pixels is over the limit of 3999999", error.Details);
        // Nothing else is said about it, as for one that cannot be read, and the checks after it run.
        Assert.Equal(
            Codes(ThumbnailErrors(WithThumbnails([0xff, 0xd8, 0xff, 0xd9]))),
            Codes(errors)
        );

        PdfCartonSettings.MaxImagePixels = Claimed * Claimed;
        Assert.Equal(
            2,
            ThumbnailErrors(pdf).Count(error => error.Details.Contains("does not match the actual"))
        );

        static string[] Codes(IEnumerable<ValidationResult.ValidationError> errors) =>
            errors.Select(error => error.ErrorCode).ToArray();
    }

    [Fact]
    public void AllOfPreflightEndsWithAResultForSuchAThumbnail() {
        PdfCartonSettings.MaxImagePixels = 1_000;
        using var input = new RandomAccessReadBuffer(WithThumbnails(Jpeg(Claimed, Claimed)));
        using var document = (PreflightDocument)new PreflightParser(input).Parse();

        var result = document.Validate();

        Assert.False(result.IsValid);
        Assert.Contains(result.ErrorsList, error => error.Details.Contains("MaxImagePixels"));
    }

    [Fact]
    public void PreflightReportsAThumbnailWithTooManyScans() {
        PdfCartonSettings.MaxImagePixels = 64;

        Assert.Contains(
            ThumbnailErrors(WithThumbnails(Jpeg(8, 8, moreScans: 20))),
            error => error.Details.Contains("has 21 scans")
        );
    }

    // No bitmap can have so many pixels, which is not an IOException.
    [Fact]
    public void PreflightReportsAThumbnailThatNoBitmapCanHold() {
        PdfCartonSettings.MaxImagePixels = null;

        Assert.Contains(
            ThumbnailErrors(WithThumbnails(Jpeg(40_000, 40_000))),
            error => error.Details.Contains("Unsupported image size")
        );
    }

    [Theory]
    [InlineData("height")]
    [InlineData("width")]
    public void PreflightReportsAThumbnailWithoutASize(string missing) {
        var pdf = Encoding.Latin1.GetString(WithThumbnails(Jpeg(1, 1)));
        // As long as before, so that the PDF stays as it is otherwise.
        var element = $"<i:{missing}>1</i:{missing}>";
        Assert.Contains(element, pdf);
        pdf = pdf.Replace(element, new string(' ', element.Length));

        Assert.Single(
            ThumbnailErrors(Encoding.Latin1.GetBytes(pdf)),
            error => error.Details.Contains($"xapGImg:{missing} does not match the actual")
        );
    }

    [Fact]
    public void ThumbnailsOverTheLimitCountForTheMostErrors() {
        PdfCartonSettings.MaxImagePixels = 1_000;
        var jpeg = Jpeg(Claimed, Claimed);

        var errors = ThumbnailErrors(WithThumbnails(jpeg, jpeg, jpeg, jpeg, jpeg), maxErrors: 3);

        Assert.Equal(3, errors.Count);
        Assert.Contains("MaxImagePixels", errors[1].Details);
        Assert.Contains("Over 3 errors", errors[2].Details);
    }

    public static TheoryData<string> Formats => [
        "bmp",
        "gif",
        "png",
        "png with 16 bits",
        "png with transparent colors",
        "tiff",
    ];

    [Theory]
    [MemberData(nameof(Formats))]
    public void AnImageFileOverTheLimitIsNotDecoded(string format) {
        using var document = new PDDocument();
        var small = Image(format, 32, 32);
        var large = Image(format, Claimed, Claimed);
        var extension = format.Split(' ')[0];
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.{extension}");
        Func<byte[], object>[] all = [
            data => PDImageXObject.CreateFromByteArray(document, data, "image"),
            data => {
                File.WriteAllBytes(path, data);
                return PDImageXObject.CreateFromFile(path, document);
            },
            data => {
                File.WriteAllBytes(path, data);
                return PDImageXObject.CreateFromFileByContent(new FileInfo(path), document);
            },
            data => new PDVisibleSignDesigner(new MemoryStream(data)),
        ];
        try {
            foreach (var create in all) {
                PdfCartonSettings.MaxImagePixels = 32 * 32;
                Assert.NotNull(create(small));
                PdfCartonSettings.MaxImagePixels = 32 * 32 - 1;
                Assert.Contains(
                    "Image of 32x32 pixels is over the limit of 1023 pixels",
                    Assert.Throws<LimitExceededException>(() => create(small)).Message
                );
                Assert.InRange(
                    Allocated(() => Assert.Throws<LimitExceededException>(() => create(large))),
                    0,
                    Megabyte
                );
            }
        } finally {
            File.Delete(path);
        }
    }

    [Fact]
    public void ASignatureImageOverTheLimitLeavesTheOldOne() {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.bmp");
        var designer = new PDVisibleSignDesigner(new MemoryStream(Image("bmp", 8, 8)));
        File.WriteAllBytes(path, Image("bmp", 32, 32));
        PdfCartonSettings.MaxImagePixels = 1_000;
        try {
            Assert.Throws<LimitExceededException>(() => designer.SetSignatureImage(path));
        } finally {
            File.Delete(path);
        }

        Assert.Equal((8, 8), (designer.Image.Width, designer.Image.Height));
        Assert.Equal(8, designer.Width);
    }

    // A PDF can hold a JPEG as it is, so none of its pixels are decoded before it is read.
    [Fact]
    public void AJpegIsStillAddedAsItIs() {
        using var document = new PDDocument();
        var jpeg = Jpeg(Claimed, Claimed);
        PdfCartonSettings.MaxImagePixels = 1_000;

        PDImageXObject? image = null;
        var allocated =
            Allocated(() => image = PDImageXObject.CreateFromByteArray(document, jpeg, "image"));

        Assert.InRange(allocated, 0, Megabyte);
        Assert.Equal(Claimed, image!.Width);
        Assert.Throws<LimitExceededException>(() => image.Image);
    }

    [Theory]
    [InlineData(273)]
    [InlineData(65_000)]
    public void ATiffTagHasNoMoreValuesThanTheFile(int tag) {
        var tiff = Tiff(8, 8, 1, new byte[8 * 8 * 3], (tag, 100_000_000));

        var allocated = Allocated(() => {
            var error = Record.Exception(() => DrawingHelpers.DecodeImage(tiff));
            // A tag that is not used does not matter.
            Assert.Equal(tag == 273 ? "Truncated TIFF field." : null, error?.Message);
        });

        Assert.InRange(allocated, 0, Megabyte);
    }

    [Fact]
    public void AStripOfATiffDecodesToNoMoreThanItsRows() {
        // Clears the table, then 0, and then always the code that comes next: each adds one byte more.
        List<int> codes = [256, 0];
        for (var code = 258; code < 4_094; code++) {
            codes.Add(code);
        }
        codes.AddRange(Enumerable.Repeat(4_093, 5_000));
        var strip = new MemoryStream();
        int bits = 0, count = 0, width = 9, next = 258;
        for (var i = 0; i < codes.Count; i++) {
            bits = bits << width | codes[i];
            count += width;
            while (count >= 8) {
                count -= 8;
                strip.WriteByte((byte)(bits >> count));
                bits &= (1 << count) - 1;
            }
            if (i > 1 && next < 4_096 && ++next == (1 << width) - 1 && width < 12) {
                width++;
            }
        }
        strip.WriteByte((byte)(bits << (8 - count)));
        var tiff = Tiff(8, 8, 5, strip.ToArray());

        Bitmap? bitmap = null;
        var allocated = Allocated(() => bitmap = DrawingHelpers.DecodeImage(tiff));

        Assert.Equal(8, bitmap!.Width);
        Assert.InRange(allocated, 0, 2 * Megabyte);
    }

    [Fact]
    public void ThePixelsOfAPngInflateToNoMoreThanItsSize() {
        var png = Png(8, 8, 16, 2, new byte[32 * Megabyte]);

        var allocated =
            Allocated(() => Assert.Throws<IOException>(() => DrawingHelpers.DecodeImage(png)));

        Assert.InRange(allocated, 0, Megabyte);
    }

    static long Allocated(Action action) {
        var start = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - start;
    }

    /// <summary>What preflight says about the metadata alone.</summary>
    static IList<ValidationResult.ValidationError> ThumbnailErrors(
        byte[] pdf,
        int maxErrors = 100
    ) {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        foreach (var name in configuration.ProcessNames.ToArray()) {
            if (name != PreflightConfiguration.MetaDataProcess) {
                configuration.RemoveProcess(name);
            }
        }
        configuration.MaxErrors = maxErrors;
        using var input = new RandomAccessReadBuffer(pdf);
        using var document =
            (PreflightDocument)new PreflightParser(input).Parse(Format.PdfA1b, configuration);
        return document.Validate().ErrorsList;
    }

    static byte[] WithThumbnails(params byte[][] jpegs) {
        var items = string.Concat(
            jpegs.Select(jpeg =>
                "<rdf:li rdf:parseType=\"Resource\"><i:height>1</i:height><i:width>1</i:width>"
                    + $"<i:format>JPEG</i:format><i:image>{Convert.ToBase64String(jpeg)}</i:image></rdf:li>"
            )
        );
        var xmp = "<?xpacket begin=\"\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?>"
            + "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">"
            + "<rdf:Description rdf:about=\"\" xmlns:xmp=\"http://ns.adobe.com/xap/1.0/\""
            + " xmlns:i=\"http://ns.adobe.com/xap/1.0/g/img/\">"
            + $"<xmp:Thumbnails><rdf:Alt>{items}</rdf:Alt></xmp:Thumbnails>"
            + "</rdf:Description></rdf:RDF></x:xmpmeta><?xpacket end=\"w\"?>";
        using var document = new PDDocument();
        document.AddPage(new PDPage());
        var metadata = new DripSharp.PdfCarton.PdModel.Common.PDMetadata(document);
        metadata.ImportXMPMetadata(Encoding.UTF8.GetBytes(xmp));
        document.DocumentCatalog.Metadata = metadata;
        using var saved = new MemoryStream();
        document.Save(saved, PdfWriter.Compress.CompressParameters.NoCompression);
        return saved.ToArray();
    }

    /// <summary>A JPEG of 8x8 pixels whose header claims another size.</summary>
    static byte[] Jpeg(int width, int height, int moreScans = 0) {
        using var bitmap = new SKBitmap(8, 8);
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Jpeg, 50);
        var jpeg = encoded.ToArray();
        for (var at = 2; ; at += 2 + BinaryPrimitives.ReadUInt16BigEndian(jpeg.AsSpan(at + 2))) {
            if (jpeg[at + 1] == 0xc0) {
                BinaryPrimitives.WriteUInt16BigEndian(jpeg.AsSpan(at + 5), (ushort)height);
                BinaryPrimitives.WriteUInt16BigEndian(jpeg.AsSpan(at + 7), (ushort)width);
            }
            if (jpeg[at + 1] == 0xda) {
                var scan = jpeg[at..^2];
                return [
                    .. jpeg[..^2],
                    .. Enumerable.Repeat(scan, moreScans).SelectMany(part => part),
                    0xff,
                    0xd9,
                ];
            }
        }
    }

    /// <summary>An image whose pixels are there only if it is small.</summary>
    static byte[] Image(string format, int width, int height) {
        var pixels = width <= 32 ? width * height : 0;
        switch (format) {
            case "bmp": {
                var bmp = new byte[54 + pixels * 4];
                "BM"u8.CopyTo(bmp);
                BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(2), bmp.Length);
                BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(10), 54);
                BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(14), 40);
                BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(18), width);
                BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(22), height);
                bmp[26] = 1;
                bmp[28] = 32;
                return bmp;
            }
            case "gif": {
                byte[] size = [(byte)width, (byte)(width >> 8), (byte)height, (byte)(height >> 8)];
                // Codes of three bits: one that clears the table, then two pixels, and so on.
                var data = new byte[(pixels / 2 * 9 + 3 + 7) / 8];
                for (var i = 0; i <= pixels / 2 * 3; i++) {
                    var code = i == pixels / 2 * 3
                        ? 5
                        : i % 3 == 0
                            ? 4
                            : 0;
                    for (var bit = 0; bit < 3; bit++) {
                        data[(i * 3 + bit) / 8] |= (byte)((code >> bit & 1) << (i * 3 + bit) % 8);
                    }
                }
                return [
                    .. "GIF89a"u8,
                    .. size,
                    0x80,
                    0,
                    0,
                    0,
                    0,
                    0,
                    255,
                    255,
                    255,
                    0x2c,
                    0,
                    0,
                    0,
                    0,
                    .. size,
                    0,
                    2,
                    .. data.Chunk(255).SelectMany(part => part.Prepend((byte)part.Length)),
                    0,
                    0x3b,
                ];
            }
            case "png":
                return Png(width, height, 8, 0, new byte[pixels == 0 ? 0 : pixels + height]);
            case "png with 16 bits":
                return Png(width, height, 16, 6, new byte[pixels == 0 ? 0 : pixels * 8 + height]);
            case "png with transparent colors":
                return Png(width, height, 8, 3, new byte[pixels == 0 ? 0 : pixels + height]);
            default:
                return Tiff(width, height, 1, new byte[pixels * 3]);
        }
    }

    static byte[] Png(int width, int height, byte depth, byte colorType, byte[] rows) {
        var png = new MemoryStream();
        png.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = depth;
        header[9] = colorType;
        Chunk("IHDR", header);
        if (colorType == 3) {
            Chunk("PLTE", [1, 2, 3]);
            Chunk("tRNS", [100]);
        }
        var data = new MemoryStream();
        using (var zlib = new ZLibStream(data, CompressionLevel.Fastest, leaveOpen: true))
            zlib.Write(rows);
        Chunk("IDAT", data.ToArray());
        Chunk("IEND", []);
        return png.ToArray();

        void Chunk(string type, byte[] content) {
            var number = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(number, content.Length);
            png.Write(number);
            byte[] body = [.. Encoding.ASCII.GetBytes(type), .. content];
            png.Write(body);
            BinaryPrimitives.WriteInt32BigEndian(number, PNGConverter.Crc(body, 0, body.Length));
            png.Write(number);
        }
    }

    /// <summary>An RGB image in one strip. The other tag comes last, with numbers that are not there.</summary>
    static byte[] Tiff(
        int width,
        int height,
        int compression,
        byte[] strip,
        (int Tag, int Count)? other = null
    ) {
        List<(int Tag, int Type, int Count, int Value)> tags = [
            (256, 4, 1, width),
            (257, 4, 1, height),
            (258, 3, 3, 8),
            (259, 3, 1, compression),
            (262, 3, 1, 2),
            (273, 4, 1, 14),
            (277, 3, 1, 3),
            (278, 4, 1, height),
            (279, 4, 1, strip.Length),
        ];
        if (other is { } last) {
            tags.Add((last.Tag, 4, last.Count, 8));
        }
        var tiff = new MemoryStream();
        var writer = new BinaryWriter(tiff);
        writer.Write("II*\0"u8);
        writer.Write(14 + strip.Length);
        // The bits of each sample.
        for (var i = 0; i < 3; i++) {
            writer.Write((short)8);
        }
        writer.Write(strip);
        writer.Write((short)tags.Count);
        foreach (var (tag, type, count, value) in tags) {
            writer.Write((ushort)tag);
            writer.Write((short)type);
            writer.Write(count);
            writer.Write(value);
        }
        writer.Write(0);
        return tiff.ToArray();
    }
}
