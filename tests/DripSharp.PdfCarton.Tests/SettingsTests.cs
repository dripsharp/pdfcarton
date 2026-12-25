// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using CoreJ2K.j2k.util;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filter;
using DripSharp.PdfCarton.Pdmodel;
using DripSharp.PdfCarton.Pdmodel.Common;
using DripSharp.PdfCarton.Pdmodel.Graphics.Color;
using DripSharp.PdfCarton.Pdmodel.Graphics.Image;
using DripSharp.PdfCarton.Rendering;
using DripSharp.Runtime.Codecs.Jbig2;
using Microsoft.Extensions.Logging;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>The settings are global, and no tests here run at the same time.</summary>
public sealed class SettingsTests : IDisposable
{
    private readonly Messages messages = new();

    public SettingsTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose()
    {
        PdfCartonSettings.LoggerFactory = null;
        PdfCartonSettings.MaxImagePixels = PdfCartonSettings.DefaultMaxImagePixels;
        PdfCartonSettings.MaxPagePixels = PdfCartonSettings.DefaultMaxPagePixels;
        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
    }

    [Fact]
    public void ALoggerCanBeAttachedChangedAndRemovedAtAnyTime()
    {
        var log = DripSharp.Runtime.PdfCartonLogger.For(typeof(PDNameTreeNode<>));
        log.LogWarning("first");
        var second = new Messages();
        PdfCartonSettings.LoggerFactory = second;
        log.LogError("second");
        PdfCartonSettings.LoggerFactory = null;
        log.LogError("nobody");

        Assert.False(log.IsEnabled(LogLevel.Critical));
        Assert.Equal(["Warning DripSharp.PdfCarton.Pdmodel.Common.PDNameTreeNode: first"], messages.All);
        Assert.Equal(["Error DripSharp.PdfCarton.Pdmodel.Common.PDNameTreeNode: second"], second.All);
    }

    [Fact]
    public void TheJpxDecoderLogsInsteadOfWritingToTheConsole()
    {
        FacilityManager.GetMsgLogger().printmsg(MsgLogger_Fields.WARNING, "odd {marker}");

        Assert.Equal(["Warning CoreJ2K.J2kImage: odd {marker}"], messages.All);
    }

    // The file is a few hundred bytes; the image would take 4.8 GB.
    [Fact]
    public void RenderingLeavesOutAnImageOverTheDefaultLimitAndSaysSo()
    {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(20, 20));
        document.AddPage(page);
        page.SetResources(new PDResources());
        var name = page.GetResources().Add(Image(document, 40_000, 40_000));
        var contents = new PDStream(document);
        using (var output = contents.CreateOutputStream())
            output.Write(Encoding.ASCII.GetBytes($"q 20 0 0 20 0 0 cm /{name.GetName()} Do Q 1 0 0 rg 0 0 20 20 re f"));
        page.SetContents(contents);

        using var picture = new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();

        Assert.Equal(SKColors.Red, picture.GetPixel(10, 10));
        var message = Assert.Single(messages.All);
        Assert.StartsWith("Warning DripSharp.PdfCarton.Contentstream.PDFStreamEngine: Image of 40000x40000 pixels", message);
        Assert.Contains("PdfCartonSettings.MaxImagePixels", message);
    }

    [Fact]
    public void TheLimitCanBeChangedAndRemoved()
    {
        using var document = new PDDocument();

        Assert.Equal(PdfCartonSettings.DefaultMaxImagePixels, PdfCartonSettings.MaxImagePixels);
        PdfCartonSettings.MaxImagePixels = 100;
        Assert.Equal(10, Image(document, 10, 10).GetImage().Width);
        PdfCartonSettings.MaxImagePixels = 99;
        Assert.ThrowsAny<IOException>(() => Image(document, 10, 10).GetImage());
        Assert.ThrowsAny<IOException>(() => Image(document, 10, 10).GetRawRaster());
        PdfCartonSettings.MaxImagePixels = null;
        Assert.Null(PdfCartonSettings.MaxImagePixels);
        Assert.Equal(10, Image(document, 10, 10).GetImage().Width);
        Assert.Throws<ArgumentOutOfRangeException>(() => PdfCartonSettings.MaxImagePixels = 0);
    }

    // A mask is stretched to its image's size, and the other way around.
    [Fact]
    public void AnImageAndItsMaskCountTogether()
    {
        using var document = new PDDocument();
        var image = Image(document, 100, 1);
        image.GetCOSObject().SetItem(COSName.Smask, Image(document, 1, 100));

        PdfCartonSettings.MaxImagePixels = 9_999;
        Assert.ThrowsAny<IOException>(() => image.GetImage());
        PdfCartonSettings.MaxImagePixels = 10_000;
        Assert.Equal((100, 100), (image.GetImage().Width, image.GetImage().Height));
    }

    // What counts is the size in the compressed data: the PDF can state another.
    [Theory]
    [InlineData("DCTDecode")]
    [InlineData("DCTDecode with four components")]
    [InlineData("JPXDecode")]
    [InlineData("CCITTFaxDecode")]
    public void DecodersCheckTheSizeInTheirOwnData(string name)
    {
        PdfCartonSettings.MaxImagePixels = 1_023;
        using var parameters = new COSStream();
        var fax = new COSDictionary();
        fax.SetInt(COSName.Columns, 32);
        fax.SetInt(COSName.Rows, 32);
        parameters.SetItem(COSName.DecodeParms, fax);
        parameters.SetItem(COSName.Filter, COSName.GetPDFName(name.Split(' ')[0]));
        byte[] data = name switch
        {
            "DCTDecode" => Jpeg(),
            "JPXDecode" => Jpx(),
            "CCITTFaxDecode" => [0],
            _ => [0xff, 0xd8, 0xff, 0xc0, 0, 20, 8, 0, 32, 0, 32, 4, 1, 17, 0, 2, 17, 0, 3, 17, 0, 4, 17, 0]
        };
        var filter = FilterFactory.Instance.GetFilter(COSName.GetPDFName(name.Split(' ')[0]));

        var error = Assert.ThrowsAny<IOException>(
            () => filter.Decode(new MemoryStream(data), new MemoryStream(), parameters, 0));

        Assert.StartsWith("Image of 32x32 pixels is over the limit of 1023 pixels", (error.InnerException ?? error).Message);
    }

    [Fact]
    public void Jbig2BitmapsCheckTheirSize()
    {
        PdfCartonSettings.MaxImagePixels = 1_023;

        Assert.ThrowsAny<IOException>(() => new Jbig2Bitmap(32, 32));
        Assert.ThrowsAny<IOException>(() => new Jbig2Bitmap(32, 1).Resize(32, false));
    }

    [Fact]
    public void RenderingAPageOverTheLimitIsRefused()
    {
        using var document = new PDDocument();
        document.AddPage(new PDPage(new PDRectangle(100, 50)));
        var renderer = new PDFRenderer(document);

        PdfCartonSettings.MaxPagePixels = 5_000;
        Assert.Equal(100, renderer.RenderImage(0).Width);
        var error = Assert.ThrowsAny<IOException>(() => renderer.RenderImage(0, 2));
        Assert.StartsWith("Page of 200x100 pixels is over the limit of 5000 pixels", error.Message);
        PdfCartonSettings.MaxPagePixels = null;
        Assert.Equal(200, renderer.RenderImage(0, 2).Width);
        Assert.Throws<ArgumentOutOfRangeException>(() => PdfCartonSettings.MaxPagePixels = -1);
    }

    [Theory]
    [InlineData("FlateDecode")]
    [InlineData("RunLengthDecode")]
    [InlineData("LZWDecode")]
    public void AStreamThatExpandsPastTheLimitIsNotDecoded(string filter)
    {
        using var stream = Compressed(new byte[100_000], filter);

        PdfCartonSettings.MaxDecodedStreamBytes = 100_000;
        Assert.Equal(100_000, stream.CreateView().Length());
        PdfCartonSettings.MaxDecodedStreamBytes = 99_999;
        var error = Assert.ThrowsAny<IOException>(() => stream.CreateInputStream());
        Assert.Contains("PdfCartonSettings.MaxDecodedStreamBytes", error.Message);
        Assert.ThrowsAny<IOException>(() => stream.CreateView());
        Assert.ThrowsAny<IOException>(() => new PDStream(stream).ToByteArray());
        PdfCartonSettings.MaxDecodedStreamBytes = null;
        Assert.Equal(100_000, stream.CreateView().Length());
    }

    [Fact]
    public void DataThatHardlyCompressesIsNotLimited()
    {
        var data = new byte[100_000];
        new Random(1).NextBytes(data);
        using var stream = Compressed(data);

        PdfCartonSettings.MaxDecodedStreamBytes = 1;

        Assert.Equal(100_000, stream.CreateView().Length());
    }

    // A blank image compresses about 1000 times, and its size is limited already.
    [Fact]
    public void AnImageMayDecodeToWhatItsSizeNeeds()
    {
        using var document = new PDDocument();
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000;

        Assert.Equal(300, CompressedImage(document, 300, 300, 90_000).GetImage().Width);
        Assert.ThrowsAny<IOException>(() => CompressedImage(document, 10, 10, 90_000).GetImage());
        PdfCartonSettings.MaxImagePixels = 89_999;
        Assert.ThrowsAny<IOException>(() => CompressedImage(document, 300, 300, 90_000).CreateInputStream());
    }

    [Fact]
    public void InlineImagesAreLimitedToo()
    {
        var parameters = new COSDictionary();
        parameters.SetInt(COSName.W, 1);
        parameters.SetInt(COSName.H, 1);
        parameters.SetInt(COSName.Bpc, 8);
        parameters.SetItem(COSName.F, COSName.FlateDecode);
        using var stream = Compressed(new byte[100_000]);
        using var raw = new MemoryStream();
        stream.CreateRawInputStream().CopyTo(raw);
        var data = (sbyte[])(Array)raw.ToArray();

        Assert.Equal(100_000, new PDInlineImage(parameters, data, null!).GetData().Length);
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000;
        Assert.ThrowsAny<IOException>(() => new PDInlineImage(parameters, data, null!));
    }

    // The predictor allocates two rows, here of 250 MB, before it reads anything.
    [Fact]
    public void PredictorRowsAreLimited()
    {
        using var stream = Compressed(new byte[10]);
        var predictor = new COSDictionary();
        predictor.SetInt(COSName.Predictor, 12);
        predictor.SetInt(COSName.Columns, 250_000_000);
        stream.SetItem(COSName.DecodeParms, predictor);
        var before = GC.GetAllocatedBytesForCurrentThread();

        Assert.ThrowsAny<IOException>(() => stream.CreateView());

        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 10_000_000);
    }

    // The page turns red, and then blue past the limit.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PageContentsEndAtTheLimit(bool several)
    {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(20, 20));
        document.AddPage(page);
        var red = "1 0 0 rg 0 0 20 20 re f" + new string(' ', 60_000);
        var blue = "0 0 1 rg 0 0 20 20 re f" + new string(' ', 60_000);
        if (several)
        {
            var array = new COSArray();
            var spaces = Compressed(Encoding.ASCII.GetBytes(new string(' ', 30_000)));
            array.Add(Compressed(Encoding.ASCII.GetBytes(red)));
            array.Add(spaces);
            array.Add(spaces);
            array.Add(Compressed(Encoding.ASCII.GetBytes(blue)));
            page.GetCOSObject().SetItem(COSName.Contents, array);
        }
        else
        {
            page.GetCOSObject().SetItem(COSName.Contents,
                Compressed(Encoding.ASCII.GetBytes(red + new string(' ', 60_000) + blue)));
        }

        Assert.Equal(SKColors.Blue, Render(document).GetPixel(10, 10));
        Assert.Empty(messages.All);
        PdfCartonSettings.MaxDecodedStreamBytes = 100_000;
        Assert.Equal(SKColors.Red, Render(document).GetPixel(10, 10));
        Assert.StartsWith("Warning DripSharp.PdfCarton.Pdmodel.PDPage: Page contents cut off", Assert.Single(messages.All));
    }

    [Fact]
    public void EndlessSavedGraphicsStatesAreIgnored()
    {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(20, 20));
        document.AddPage(page);
        page.GetCOSObject().SetItem(COSName.Contents, Compressed(Encoding.ASCII.GetBytes(
            string.Concat(Enumerable.Repeat("q ", 100_010)) + "1 0 0 rg 0 0 20 20 re f")));

        Assert.Equal(SKColors.Red, Render(document).GetPixel(10, 10));
        Assert.Contains("nested too deeply", Assert.Single(messages.All));
    }

    private static SKBitmap Render(PDDocument document) =>
        new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();

    private static COSStream Compressed(byte[] data, string filter = "FlateDecode")
    {
        var stream = new COSStream();
        using (var output = stream.CreateOutputStream(COSName.GetPDFName(filter)))
            output.Write(data);
        return stream;
    }

    private static PDImageXObject CompressedImage(PDDocument document, int width, int height, int bytes)
    {
        using var stream = Compressed(new byte[bytes]);
        return new PDImageXObject(document, stream.CreateRawInputStream(), COSName.FlateDecode, width, height, 8,
            PDDeviceGray.Instance);
    }

    // With data for 100 pixels, whatever the size.
    private static PDImageXObject Image(PDDocument document, int width, int height)
    {
        var image = new PDImageXObject(document, new MemoryStream(new byte[100]), null!, width, height, 8,
            PDDeviceGray.Instance);
        image.GetCOSObject().RemoveItem(COSName.Filter);
        return image;
    }

    private static byte[] Jpeg()
    {
        using var bitmap = new SKBitmap(32, 32);
        using var data = bitmap.Encode(SKEncodedImageFormat.Jpeg, 90);
        return data.ToArray();
    }

    private static byte[] Jpx() =>
        CoreJ2K.J2kImage.ToBytes(new CoreJ2K.Util.InterleavedImageSource(
            32, 32, 1, 8, new bool[1], [new int[32 * 32]]));

    private sealed class Messages : ILoggerFactory
    {
        internal List<string> All { get; } = [];

        public ILogger CreateLogger(string categoryName) => new Logger(categoryName, All);

        public void AddProvider(ILoggerProvider provider) => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }

    private sealed class Logger(string category, List<string> all) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
                all.Add($"{logLevel} {category}: {formatter(state, exception)}");
        }
    }
}
