// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using CoreJ2K.j2k.util;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Printing;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime.Codecs.Jbig2;
using Microsoft.Extensions.Logging;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>The settings are global, and no tests here run at the same time.</summary>
public sealed class SettingsTests : IDisposable {
    readonly Messages messages = new();

    public SettingsTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() {
        PdfCartonSettings.LoggerFactory = null;
        PdfCartonSettings.MaxImagePixels = PdfCartonSettings.DefaultMaxImagePixels;
        PdfCartonSettings.MaxPagePixels = PdfCartonSettings.DefaultMaxPagePixels;
        PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        PdfCartonSettings.MaxPages = PdfCartonSettings.DefaultMaxPages;
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        PdfCartonSettings.MaxPageCharacters = PdfCartonSettings.DefaultMaxPageCharacters;
    }

    [Fact]
    public void AFileWithTooManyPagesIsNotLoaded() {
        var pdf = PagesOfOne(4, claimed: 4);

        Assert.Equal(100_000, PdfCartonSettings.MaxPages);
        PdfCartonSettings.MaxPages = 3;
        var error = Assert.ThrowsAny<IOException>(() => Loader.LoadPDF(pdf));
        Assert.Equal(
            "PDF has more than 3 pages; raise PdfCartonSettings.MaxPages to allow it.",
            error.Message
        );
        PdfCartonSettings.MaxPages = 4;
        Loader.LoadPDF(pdf).Dispose();
        PdfCartonSettings.MaxPages = null;
        Assert.Null(PdfCartonSettings.MaxPages);
        Loader.LoadPDF(pdf).Dispose();
        Assert.Throws<ArgumentOutOfRangeException>(() => PdfCartonSettings.MaxPages = 0);
    }

    // Some damaged files claim hundreds of millions.
    [Fact]
    public void PagesThatDoNotExistAreNotCounted() {
        PdfCartonSettings.MaxPages = 4;

        using var document = Loader.LoadPDF(PagesOfOne(4, claimed: 213_804_087));

        Assert.Equal(4, document.Pages.Count());
        // As in PDFBox, this is what the file claims, even over the limit.
        Assert.Equal(213_804_087, document.NumberOfPages);
        var pages = document.Pages;
        Assert.Throws<InvalidOperationException>(() => pages.Get(4));
        Assert.NotNull(pages.Get(3));
    }

    [Fact]
    public void GoingThroughMorePagesThanTheFileClaimsEndsAtTheLimit() {
        PdfCartonSettings.MaxPages = 3;
        using var document = Loader.LoadPDF(PagesOfOne(4, claimed: 1));

        Assert.ThrowsAny<IOException>(() => document.Pages.Count());
        Assert.ThrowsAny<IOException>(() => new PDFTextStripper().GetText(document));
        PdfCartonSettings.MaxPages = 4;
        Assert.Equal(4, document.Pages.Count());
    }

    [Fact]
    public void ADocumentYouMakeCanHaveAnyNumberOfPages() {
        PdfCartonSettings.MaxPages = 3;
        using var document = Loader.LoadPDF(PagesOfOne(3, claimed: 3));
        document.AddPage(new PDPage());

        Assert.Equal(4, document.Pages.Count());
        document.Save(new MemoryStream());
    }

    /// <summary>A file that lists the same page over and over.</summary>
    static byte[] PagesOfOne(int count, int claimed) {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(9, 9));
        document.AddPage(page);
        var pages = document.Pages.COSObject;
        for (var i = 1; i < count; i++) {
            pages.GetCOSArray(COSName.Kids).Add(page.COSObject);
        }
        pages.SetInt(COSName.Count, claimed);
        using var saved = new MemoryStream();
        document.Save(saved);
        return saved.ToArray();
    }

    // HostileFileTests covers what these two do.
    [Fact]
    public void ThePageTimeAndCharactersHaveDefaultsAndCanBeUnlimited() {
        Assert.Equal(TimeSpan.FromMinutes(2), PdfCartonSettings.MaxPageTime);
        Assert.Equal(1_000_000, PdfCartonSettings.MaxPageCharacters);
        PdfCartonSettings.MaxPageTime = TimeSpan.MaxValue;
        PdfCartonSettings.MaxPageTime = null;
        PdfCartonSettings.MaxPageCharacters = null;
        Assert.Null(PdfCartonSettings.MaxPageTime);
        Assert.Null(PdfCartonSettings.MaxPageCharacters);
        Assert.Throws<ArgumentOutOfRangeException>(() => PdfCartonSettings.MaxPageTime = TimeSpan.Zero);
        Assert.Throws<ArgumentOutOfRangeException>(() => PdfCartonSettings.MaxPageCharacters = 0);
    }

    // Each group is drawn on a bitmap of its own, all in memory at the same time.
    [Theory]
    [InlineData(3, true)]
    [InlineData(4, false)]
    public void GroupsInsideEachOtherAreLimitedTogether(int depth, bool drawn) {
        PdfCartonSettings.MaxPagePixels = 10_000;
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(90, 90));
        document.AddPage(page);
        COSStream? inner = null;
        for (var i = 0; i < depth; i++) {
            var group = Compressed(
                Encoding.ASCII.GetBytes(inner == null ? "1 0 0 rg 0 0 90 90 re f" : "/X Do")
            );
            group.SetItem(COSName.Type, COSName.Xobject);
            group.SetItem(COSName.Subtype, COSName.Form);
            group.SetItem(COSName.Bbox, new PDRectangle(90, 90));
            var transparency = new COSDictionary();
            transparency.SetItem(COSName.S, COSName.Transparency);
            group.SetItem(COSName.Group, transparency);
            group.SetItem(COSName.Resources, XObject(inner));
            inner = group;
        }
        page.COSObject.SetItem(COSName.Resources, XObject(inner));
        page.COSObject.SetItem(COSName.Contents, Compressed(Encoding.ASCII.GetBytes("/X Do")));

        // Twice, because what a group took is given back.
        for (var i = 0; i < 2; i++) {
            Assert.Equal(drawn ? SKColors.Red : SKColors.White, Render(document).GetPixel(45, 45));
        }

        Assert.Equal(
            drawn ? 0 : 2,
            messages.All.Count(message => message.Contains("Transparency groups inside each other"))
        );

        static COSDictionary XObject(COSStream? stream) {
            var names = new COSDictionary();
            names.SetItem(COSName.GetPDFName("X"), stream);
            var resources = new COSDictionary();
            resources.SetItem(COSName.Xobject, names);
            return resources;
        }
    }

    // Every scan goes over the whole image, however few bytes it has.
    [Theory]
    [InlineData(20, true)]
    [InlineData(21, false)]
    public void TheScansOfAJpegAreLimited(int scans, bool allowed) {
        var jpeg = File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "ycck-progressive.jpg")
        );
        var size = 0;
        List<byte[]> before = [];
        byte[]? scan = null;
        for (var at = 2; scan == null; ) {
            var end = at + 2 + (jpeg[at + 2] << 8 | jpeg[at + 3]);
            if (jpeg[at + 1] == 0xc2) {
                size = (jpeg[at + 5] << 8 | jpeg[at + 6]) * (jpeg[at + 7] << 8 | jpeg[at + 8]);
            }
            if (jpeg[at + 1] == 0xda) {
                scan = jpeg[at..end];
            } else {
                before.Add(jpeg[at..end]);
            }
            at = end;
        }
        var data = new MemoryStream([
            0xff,
            0xd8,
            .. before.SelectMany(part => part),
            .. Enumerable.Repeat(scan, scans).SelectMany(part => part),
            0xff,
            0xd9,
        ]);
        using var parameters = new COSStream();
        parameters.SetItem(COSName.Filter, COSName.DctDecode);
        PdfCartonSettings.MaxImagePixels = size;

        var error = Record.Exception(() => FilterFactory.Instance
            .GetFilter(COSName.DctDecode)
            .Decode(data, new MemoryStream(), parameters, 0)
        );

        Assert.Equal(
            !allowed,
            (error?.InnerException ?? error)?.Message.Contains($"has {scans} scans") ?? false
        );
        if (!allowed) {
            Assert.IsAssignableFrom<IOException>(error);
        }
    }

    [Fact]
    public void ALoggerCanBeAttachedChangedAndRemovedAtAnyTime() {
        var log = DripSharp.Runtime.PdfCartonLogger.For(typeof(PDNameTreeNode<>));
        log.LogWarning("first");
        var second = new Messages();
        PdfCartonSettings.LoggerFactory = second;
        log.LogError("second");
        PdfCartonSettings.LoggerFactory = null;
        log.LogError("nobody");

        Assert.False(log.IsEnabled(LogLevel.Critical));
        Assert.Equal(
            ["Warning DripSharp.PdfCarton.PdModel.Common.PDNameTreeNode: first"],
            messages.All
        );
        Assert.Equal(
            ["Error DripSharp.PdfCarton.PdModel.Common.PDNameTreeNode: second"],
            second.All
        );
    }

    [Fact]
    public void TheJpxDecoderLogsInsteadOfWritingToTheConsole() {
        FacilityManager.GetMsgLogger().printmsg(MsgLogger_Fields.WARNING, "odd {marker}");

        Assert.Equal(["Warning CoreJ2K.J2kImage: odd {marker}"], messages.All);
    }

    // The file is a few hundred bytes; the image would take 4.8 GB.
    [Fact]
    public void RenderingLeavesOutAnImageOverTheDefaultLimitAndSaysSo() {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(20, 20));
        document.AddPage(page);
        page.Resources = new PDResources();
        var name = page.Resources.Add(Image(document, 40_000, 40_000));
        var contents = new PDStream(document);
        using (var output = contents.CreateOutputStream())
            output.Write(
                Encoding.ASCII.GetBytes($"q 20 0 0 20 0 0 cm /{name.Value} Do Q 1 0 0 rg 0 0 20 20 re f")
            );
        page.SetContents(contents);

        using var picture = new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();

        Assert.Equal(SKColors.Red, picture.GetPixel(10, 10));
        var message = Assert.Single(messages.All);
        Assert.StartsWith(
            "Warning DripSharp.PdfCarton.ContentStream.PDFStreamEngine: Image of 40000x40000 pixels",
            message
        );
        Assert.Contains("PdfCartonSettings.MaxImagePixels", message);
    }

    [Fact]
    public void TheLimitCanBeChangedAndRemoved() {
        using var document = new PDDocument();

        Assert.Equal(PdfCartonSettings.DefaultMaxImagePixels, PdfCartonSettings.MaxImagePixels);
        PdfCartonSettings.MaxImagePixels = 100;
        Assert.Equal(10, Image(document, 10, 10).Image.Width);
        PdfCartonSettings.MaxImagePixels = 99;
        Assert.ThrowsAny<IOException>(() => Image(document, 10, 10).Image);
        Assert.ThrowsAny<IOException>(() => Image(document, 10, 10).RawRaster);
        PdfCartonSettings.MaxImagePixels = null;
        Assert.Null(PdfCartonSettings.MaxImagePixels);
        Assert.Equal(10, Image(document, 10, 10).Image.Width);
        Assert.Throws<ArgumentOutOfRangeException>(() => PdfCartonSettings.MaxImagePixels = 0);
    }

    // A mask is stretched to its image's size, and the other way around.
    [Fact]
    public void AnImageAndItsMaskCountTogether() {
        using var document = new PDDocument();
        var image = Image(document, 100, 1);
        image.COSObject.SetItem(COSName.Smask, Image(document, 1, 100));

        PdfCartonSettings.MaxImagePixels = 9_999;
        Assert.ThrowsAny<IOException>(() => image.Image);
        PdfCartonSettings.MaxImagePixels = 10_000;
        Assert.Equal((100, 100), (image.Image.Width, image.Image.Height));
    }

    // What counts is the size in the compressed data: the PDF can state another.
    [Theory]
    [InlineData("DCTDecode")]
    [InlineData("DCTDecode with four components")]
    [InlineData("JPXDecode")]
    [InlineData("CCITTFaxDecode")]
    public void DecodersCheckTheSizeInTheirOwnData(string name) {
        PdfCartonSettings.MaxImagePixels = 1_023;
        using var parameters = new COSStream();
        var fax = new COSDictionary();
        fax.SetInt(COSName.Columns, 32);
        fax.SetInt(COSName.Rows, 32);
        parameters.SetItem(COSName.DecodeParms, fax);
        parameters.SetItem(COSName.Filter, COSName.GetPDFName(name.Split(' ')[0]));
        byte[] data = name switch {
            "DCTDecode" => Jpeg(),
            "JPXDecode" => Jpx(),
            "CCITTFaxDecode" => [0],
            _ => [
                0xff,
                0xd8,
                0xff,
                0xc0,
                0,
                20,
                8,
                0,
                32,
                0,
                32,
                4,
                1,
                17,
                0,
                2,
                17,
                0,
                3,
                17,
                0,
                4,
                17,
                0,
            ],
        };
        var filter = FilterFactory.Instance.GetFilter(COSName.GetPDFName(name.Split(' ')[0]));

        var error = Assert.ThrowsAny<IOException>(() =>
            filter.Decode(new MemoryStream(data), new MemoryStream(), parameters, 0)
        );

        Assert.StartsWith(
            "Image of 32x32 pixels is over the limit of 1023 pixels",
            (error.InnerException ?? error).Message
        );
    }

    [Fact]
    public void Jbig2BitmapsCheckTheirSize() {
        PdfCartonSettings.MaxImagePixels = 1_023;

        Assert.ThrowsAny<IOException>(() => new Jbig2Bitmap(new Jbig2Memory(), 32, 32));
        Assert.ThrowsAny<IOException>(() =>
            new Jbig2Bitmap(new Jbig2Memory(), 32, 1).Grow(new Jbig2Memory(), 32, false)
        );
    }

    [Theory]
    [InlineData(1_023L, 16 << 20)]
    [InlineData(PdfCartonSettings.DefaultMaxImagePixels, 90_000_000)]
    [InlineData(1_000_000_000L, 500_000_000)]
    public void Jbig2MemoryDependsOnTheLargestImage(long pixels, long bytes) {
        PdfCartonSettings.MaxImagePixels = pixels;
        var memory = new Jbig2Memory();

        memory.Take(bytes);
        Assert.ThrowsAny<IOException>(() => memory.Take(1));
        memory.EndSegment();
        memory.Take(bytes);
        memory.Keep(bytes);
        memory.EndSegment();
        Assert.ThrowsAny<IOException>(() => memory.Take(1));
    }

    [Theory]
    [InlineData(1_023L, 1 << 27)]
    [InlineData(PdfCartonSettings.DefaultMaxImagePixels, 720_000_000)]
    public void Jbig2WorkDependsOnTheLargestImage(long pixels, long work) {
        PdfCartonSettings.MaxImagePixels = pixels;
        var memory = new Jbig2Memory();

        memory.Work(work - 1);
        // Unlike memory, it is not given back.
        memory.EndSegment();
        memory.Work(1);
        Assert.ThrowsAny<IOException>(() => memory.Work(1));

        PdfCartonSettings.MaxImagePixels = null;
        new Jbig2Memory().Work(long.MaxValue);
    }

    [Fact]
    public void Jbig2MemoryIsNotLimitedWithoutALargestImage() {
        PdfCartonSettings.MaxImagePixels = null;

        new Jbig2Memory().Take(long.MaxValue);
    }

    [Fact]
    public void RenderingAPageOverTheLimitIsRefused() {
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

    // A page that is refused leaves nothing on the paper, and the others still print.
    [Fact]
    public void PrintingAPageOverTheLimitIsRefused() {
        using var document = new PDDocument();
        foreach (var size in new[] { 100, 50 }) {
            var page = new PDPage(new PDRectangle(size, size));
            page.COSObject.SetItem(
                COSName.Contents,
                Compressed(Encoding.ASCII.GetBytes("1 0 0 rg 0 0 100 100 re f"))
            );
            document.AddPage(page);
        }

        PdfCartonSettings.MaxPagePixels = 9_999;
        var error = Assert.ThrowsAny<IOException>(() => Print(document, 0, 72));
        Assert.StartsWith("Page of 100x100 pixels is over the limit of 9999 pixels", error.Message);
        Assert.Equal(SKColors.Red, Print(document, 1, 72));
        // Without a bitmap of its own there is nothing to limit.
        Assert.Equal(SKColors.Red, Print(document, 0, PDFPrintable.RasterizeOff));
        PdfCartonSettings.MaxPagePixels = 10_000;
        Assert.Equal(SKColors.Red, Print(document, 0, 72));
        PdfCartonSettings.MaxPagePixels = null;
        Assert.Equal(SKColors.Red, Print(document, 0, 144));
    }

    static SKColor Print(PDDocument document, int page, float dpi) {
        var pages = new PDFPageable(document, Orientation.Auto, false, dpi);
        var paper = DrawingHelpers.CreateBitmap(100, 100, DrawingHelpers.TYPE_INT_ARGB);
        using var graphics = DrawingHelpers.CreateGraphics(paper);
        var transform = graphics.Transform;
        try {
            var result = pages.GetPrintable(page).Print(graphics, pages.GetPageFormat(page), page);
            Assert.Equal(PrintConstants.PAGE_EXISTS, result);
        } catch (IOException) {
            Assert.Equal(SKColors.Empty, paper.GetPixel(25, 25));
            throw;
        } finally {
            Assert.Equal(transform, graphics.Transform);
        }
        return paper.GetPixel(25, 25);
    }

    [Theory]
    [InlineData("FlateDecode")]
    [InlineData("RunLengthDecode")]
    [InlineData("LZWDecode")]
    public void AStreamThatExpandsPastTheLimitIsNotDecoded(string filter) {
        using var stream = Compressed(new byte[100_000], filter);

        PdfCartonSettings.MaxDecodedStreamBytes = 100_000;
        Assert.Equal(100_000, stream.CreateView().Length);
        PdfCartonSettings.MaxDecodedStreamBytes = 99_999;
        var error = Assert.ThrowsAny<IOException>(() => stream.CreateInputStream());
        Assert.Contains("PdfCartonSettings.MaxDecodedStreamBytes", error.Message);
        Assert.ThrowsAny<IOException>(() => stream.CreateView());
        Assert.ThrowsAny<IOException>(() => new PDStream(stream).ToByteArray());
        PdfCartonSettings.MaxDecodedStreamBytes = null;
        Assert.Equal(100_000, stream.CreateView().Length);
    }

    [Fact]
    public void DataThatHardlyCompressesIsNotLimited() {
        var data = new byte[100_000];
        new Random(1).NextBytes(data);
        using var stream = Compressed(data);

        PdfCartonSettings.MaxDecodedStreamBytes = 1;

        Assert.Equal(100_000, stream.CreateView().Length);
    }

    // A blank image compresses about 1000 times, and its size is limited already.
    [Fact]
    public void AnImageMayDecodeToWhatItsSizeNeeds() {
        using var document = new PDDocument();
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000;

        Assert.Equal(300, CompressedImage(document, 300, 300, 90_000).Image.Width);
        Assert.ThrowsAny<IOException>(() => CompressedImage(document, 10, 10, 90_000).Image);
        PdfCartonSettings.MaxImagePixels = 89_999;
        Assert.ThrowsAny<IOException>(() =>
            CompressedImage(document, 300, 300, 90_000).CreateInputStream()
        );
    }

    [Fact]
    public void InlineImagesAreLimitedToo() {
        var parameters = new COSDictionary();
        parameters.SetInt(COSName.W, 1);
        parameters.SetInt(COSName.H, 1);
        parameters.SetInt(COSName.Bpc, 8);
        parameters.SetItem(COSName.F, COSName.FlateDecode);
        using var stream = Compressed(new byte[100_000]);
        using var raw = new MemoryStream();
        stream.CreateRawInputStream().CopyTo(raw);
        var data = raw.ToArray();

        Assert.Equal(100_000, new PDInlineImage(parameters, data, null!).Data.Length);
        PdfCartonSettings.MaxDecodedStreamBytes = 1_000;
        Assert.ThrowsAny<IOException>(() => new PDInlineImage(parameters, data, null!));
    }

    // The predictor allocates two rows, here of 250 MB, before it reads anything.
    [Fact]
    public void PredictorRowsAreLimited() {
        using var stream = Compressed(new byte[10]);
        var predictor = new COSDictionary();
        predictor.SetInt(COSName.Predictor, 12);
        predictor.SetInt(COSName.Columns, 250_000_000);
        stream.SetItem(COSName.DecodeParms, predictor);
        var before = GC.GetAllocatedBytesForCurrentThread();

        Assert.ThrowsAny<IOException>(() => stream.CreateView());

        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 10_000_000);

        // Without a limit, the bits of a row must still fit in an int.
        PdfCartonSettings.MaxDecodedStreamBytes = null;
        predictor.SetInt(COSName.Columns, 300_000_000);
        var error = Assert.ThrowsAny<IOException>(() => stream.CreateView());
        Assert.Equal("Predictor row is too long: 300000000 bytes", error.Message);
    }

    // The page turns red, and then blue past the limit.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PageContentsEndAtTheLimit(bool several) {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(20, 20));
        document.AddPage(page);
        var red = "1 0 0 rg 0 0 20 20 re f" + new string(' ', 60_000);
        var blue = "0 0 1 rg 0 0 20 20 re f" + new string(' ', 60_000);
        if (several) {
            var array = new COSArray();
            var spaces = Compressed(Encoding.ASCII.GetBytes(new string(' ', 30_000)));
            array.Add(Compressed(Encoding.ASCII.GetBytes(red)));
            array.Add(spaces);
            array.Add(spaces);
            array.Add(Compressed(Encoding.ASCII.GetBytes(blue)));
            page.COSObject.SetItem(COSName.Contents, array);
        } else {
            page.COSObject.SetItem(
                COSName.Contents,
                Compressed(Encoding.ASCII.GetBytes(red + new string(' ', 60_000) + blue))
            );
        }

        Assert.Equal(SKColors.Blue, Render(document).GetPixel(10, 10));
        Assert.Empty(messages.All);
        PdfCartonSettings.MaxDecodedStreamBytes = 100_000;
        Assert.Equal(SKColors.Red, Render(document).GetPixel(10, 10));
        Assert.StartsWith(
            "Warning DripSharp.PdfCarton.PdModel.PDPage: Page contents cut off",
            Assert.Single(messages.All)
        );
    }

    [Fact]
    public void EndlessSavedGraphicsStatesAreIgnored() {
        using var document = new PDDocument();
        var page = new PDPage(new PDRectangle(20, 20));
        document.AddPage(page);
        page.COSObject.SetItem(
            COSName.Contents,
            Compressed(
                Encoding.ASCII.GetBytes(
                    string.Concat(Enumerable.Repeat("q ", 100_010)) + "1 0 0 rg 0 0 20 20 re f"
                )
            )
        );

        Assert.Equal(SKColors.Red, Render(document).GetPixel(10, 10));
        Assert.Contains("nested too deeply", Assert.Single(messages.All));
    }

    static SKBitmap Render(PDDocument document) =>
        new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();

    static COSStream Compressed(byte[] data, string filter = "FlateDecode") {
        var stream = new COSStream();
        using (var output = stream.CreateOutputStream(COSName.GetPDFName(filter)))
            output.Write(data);
        return stream;
    }

    static PDImageXObject CompressedImage(PDDocument document, int width, int height, int bytes) {
        using var stream = Compressed(new byte[bytes]);
        return new PDImageXObject(
            document,
            stream.CreateRawInputStream(),
            COSName.FlateDecode,
            width,
            height,
            8,
            PDDeviceGray.Instance
        );
    }

    // With data for 100 pixels, whatever the size.
    static PDImageXObject Image(PDDocument document, int width, int height) {
        var image = new PDImageXObject(
            document,
            new MemoryStream(new byte[100]),
            null!,
            width,
            height,
            8,
            PDDeviceGray.Instance
        );
        image.COSObject.RemoveItem(COSName.Filter);
        return image;
    }

    static byte[] Jpeg() {
        using var bitmap = new SKBitmap(32, 32);
        using var data = bitmap.Encode(SKEncodedImageFormat.Jpeg, 90);
        return data.ToArray();
    }

    static byte[] Jpx() => CoreJ2K.J2kImage.ToBytes(
        new CoreJ2K.Util.InterleavedImageSource(32, 32, 1, 8, new bool[1], [new int[32 * 32]])
    );

    internal sealed class Messages : ILoggerFactory {
        internal List<string> All { get; } = [];

        public ILogger CreateLogger(string categoryName) => new Logger(categoryName, All);

        public void AddProvider(ILoggerProvider provider) => throw new NotSupportedException();

        public void Dispose() { }
    }

    sealed class Logger(string category, List<string> all) : ILogger {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter
        ) {
            if (IsEnabled(logLevel)) {
                all.Add($"{logLevel} {category}: {formatter(state, exception)}");
            }
        }
    }
}
