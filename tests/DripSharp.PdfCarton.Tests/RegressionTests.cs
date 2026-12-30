// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Process;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime.Codecs.Jbig2;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Bugs found on PDFs from the wild and from other projects' test files. The
/// PDFs themselves are not in the repository: see tests/JavaParity/corpus.clj,
/// which covers far more of the JBIG2 decoder than the tests here do.
/// </summary>
public sealed class RegressionTests {
    // Bytes from 0x80 up were compared as Java's signed bytes, so nothing ever matched.
    [Theory]
    [InlineData(new byte[] { 0x80, 0x01, 0, 0 }, true)]
    [InlineData(new byte[] { 0x80, 0x02, 0, 0 }, true)]
    [InlineData(new byte[] { 0x80, 0x03, 0, 0 }, false)]
    [InlineData(new byte[] { 0x25, 0x21, 0, 0 }, false)]
    public void PfbFontsAreRecognised(byte[] header, bool expected) =>
        Assert.Equal(expected, PDFontFactory.IsPfbFile(header));

    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0, 0xFF, 0xD9 }, true)]
    [InlineData(new byte[] { 0xFF, 0xD8, 0, 0xFF, 0xD8 }, false)]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, false)]
    [InlineData(new byte[] { 0xFF, 0xD8 }, false)]
    public void JpegThumbnailsAreRecognised(byte[] image, bool expected) =>
        Assert.Equal(expected, MetadataValidationProcess.HasJpegMagicNumber(image));

    // .NET cannot catch a stack overflow: it ends the process, and this test run.
    [Fact]
    public void EndlesslyNestedType3GlyphsDoNotEndTheProcess() {
        using var document = Loader.LoadPDF(
            Pdf(
                "<</Type/Catalog/Pages 2 0 R>>",
                "<</Type/Pages/Kids[3 0 R]/Count 1>>",
                "<</Type/Page/Parent 2 0 R/MediaBox[0 0 50 50]/Contents 4 0 R/Resources<</Font<</F 5 0 R>>>>>>",
                Stream("BT /F 10 Tf (a) Tj ET"),
                Type3(charProc: 6, font: 7),
                Stream("1000 0 d0 BT /F 10 Tf (a) Tj ET"),
                Type3(charProc: 6, font: 5)
            )
        );

        Assert.Throws<InsufficientExecutionStackException>(() =>
            new PDFRenderer(document).RenderImageWithDPI(0, 72)
        );
    }

    static string Type3(int charProc, int font) =>
        "<</Type/Font/Subtype/Type3/FontBBox[0 0 1000 1000]/FontMatrix[.001 0 0 .001 0 0]"
            + "/FirstChar 97/LastChar 97/Widths[1000]/Encoding<</Differences[97/a]>>"
            + $"/CharProcs<</a {charProc} 0 R>>/Resources<</Font<</F {font} 0 R>>>>>>";

    [Fact]
    public void DeeplyNestedPageTreesDoNotEndTheProcess() {
        var page = new COSDictionary();
        page.SetItem(COSName.Type, COSName.Page);
        var node = page;
        for (var level = 0; level < 100_000; level++) {
            var kids = new COSArray();
            kids.Add(node);
            var parent = new COSDictionary();
            parent.SetItem(COSName.Type, COSName.Pages);
            parent.SetItem(COSName.Kids, kids);
            parent.SetInt(COSName.Count, 1);
            node = parent;
        }

        // A stack of 16 MB, as on GitHub's Linux runners, can hold all the levels.
        Exception? thrown = null;
        var thread = new Thread(
            () => thrown = Record.Exception(() => new PDPageTree(node).Get(0)),
            maxStackSize: 1024 * 1024
        );
        thread.Start();
        thread.Join();

        Assert.IsType<InsufficientExecutionStackException>(thrown);
    }

    [Fact]
    public void ObjectsThatEachNeedTheNextOneDoNotEndTheProcess() {
        var first = new COSObject(new COSObjectKey(1, 0), new NextObjectParser());

        Exception? thrown = null;
        var thread = new Thread(
            () => thrown = Record.Exception(() => first.GetObject()),
            maxStackSize: 1024 * 1024
        );
        thread.Start();
        thread.Join();

        Assert.IsType<InsufficientExecutionStackException>(thrown);
    }

    sealed class NextObjectParser : ICOSParser {
        public COSBase DereferenceCOSObject(COSObject obj) =>
            new COSObject(new COSObjectKey(obj.ObjectNumber + 1, 0), this).GetObject();

        public RandomAccessReadView CreateRandomAccessReadView(
            long startPosition,
            long streamLength
        ) => throw new NotSupportedException();
    }

    [Fact]
    public void FilterNamesCanBeIndirectObjects() {
        var filters = new COSArray();
        filters.Add(new COSObject(COSName.AsciiHexDecode));
        filters.Add(COSName.FlateDecode);
        using var stream = new COSStream();
        stream.SetItem(COSName.Filter, filters);

        Assert.Equal([COSName.AsciiHexDecode, COSName.FlateDecode], new PDStream(stream).Filters);
    }

    [Theory]
    [InlineData(0L, "1904-01-01")]
    [InlineData(3_000_000_000L, "1999-01-24")]
    [InlineData(long.MaxValue / 1000, "9999-12-31")]
    [InlineData(-1_000_000_000_000L, "0001-01-01")]
    public void FontDatesOutsideTheRangeOfDotNetAreClamped(long seconds, string expected) {
        var bytes = BitConverter.GetBytes(seconds);
        Array.Reverse(bytes);
        using var data = new RandomAccessReadDataStream(new MemoryStream(bytes));

        Assert.Equal(expected, data.ReadInternationalDate()!.Value.ToString("yyyy-MM-dd"));
    }

    // .NET has no NFKC in globalization-invariant mode, so there is a table.
    [Fact]
    public void TheCompatibilityTableAgreesWithDotNet() {
        var table = CompatibilityCharacters.ReadTable();
        foreach (var (first, last) in new[] {
            (0xA0, 0xFF),
            (0x2B0, 0x2FF),
            (0x370, 0x3FF),
            (0xFB00, 0xFDCF),
            (0xFDF0, 0xFDFF),
            (0xFE70, 0xFEFE),
        }) {
            for (var code = first; code <= last; code++) {
                var character = ((char)code).ToString();
                Assert.Equal(
                    character.Normalize(NormalizationForm.FormKC),
                    table.GetValueOrDefault((char)code, character)
                );
            }
        }
    }

    // The test sequence for the arithmetic coder in T.88, H.2.
    [Fact]
    public void Jbig2ArithmeticDecoderReadsTheSequenceInTheStandard() {
        var encoded =
            Convert.FromHexString("84C73BFCE1A1430402200000410DBB86F4317FFF88FF37471ADB6ADFFFAC");
        var decoder = new ArithmeticDecoder(new Jbig2Reader(encoded, 0, encoded.Length));
        var contexts = new byte[1];
        var decoded = new byte[32];
        for (var bit = 0; bit < 256; bit++) {
            decoded[bit / 8] = (byte)(decoded[bit / 8] << 1 | decoder.DecodeBit(contexts, 0));
        }

        Assert.Equal(
            "00020051000000C0035287" + "2AAAAAAAAA82C02000FCD79EF6BF7FED904F46A3BF",
            Convert.ToHexString(decoded)
        );
    }

    // The three components used to share a buffer, so the picture came out gray.
    [Fact]
    public void JpxComponentsWithoutAColorTransformStaySeparate() {
        const int size = 64;
        int[] levels = [40, 120, 200];
        var parameters =
            new CoreJ2K.j2k.util.ParameterList(CoreJ2K.J2kImage.GetDefaultEncoderParameterList());
        parameters["Mct"] = "off";
        parameters["file_format"] = "off";
        var data = CoreJ2K.J2kImage.ToBytes(
            new CoreJ2K.Util.InterleavedImageSource(
                size,
                size,
                3,
                8,
                new bool[3],
                [.. levels.Select(level => Enumerable.Repeat(level - 128, size * size).ToArray())]
            ),
            null,
            parameters
        );
        var cod = Find(data, 0xff, 0x52);
        Assert.Equal((0, 0), (data[cod + 8], data[cod + 13])); // no color transform, 9/7 wavelet

        var samples = Decode(data, COSName.JpxDecode);

        for (var index = 0; index < samples.Length; index++) {
            Assert.InRange(samples[index], levels[index % 3] - 3, levels[index % 3] + 3);
        }
    }

    // A 16x16 component with a sample for every other pixel of a 32x32 image.
    [Fact]
    public void SubsampledJpxComponentsFillTheImage() {
        var parameters =
            new CoreJ2K.j2k.util.ParameterList(CoreJ2K.J2kImage.GetDefaultEncoderParameterList());
        parameters["lossless"] = "on";
        parameters["file_format"] = "off";
        var component = Enumerable.Range(0, 256).Select(index => index - 128).ToArray();
        var data = CoreJ2K.J2kImage.ToBytes(
            new CoreJ2K.Util.InterleavedImageSource(16, 16, 1, 8, new bool[1], [component]),
            null,
            parameters
        );
        var size = Find(data, 0xff, 0x51);
        foreach (var at in new[] { 6, 10, 22, 26 }) { // image and tile size
            data[size + at + 3] = 32;
        }
        data[size + 41] = data[size + 42] = 2; // horizontal and vertical subsampling

        var samples = Decode(data, COSName.JpxDecode);

        Assert.Equal(32 * 32, samples.Length);
        for (var y = 0; y < 32; y++)
        for (var x = 0; x < 32; x++) {
            Assert.Equal(y / 2 * 16 + x / 2, samples[y * 32 + x]);
        }
    }

    // Scanners cut pages into strips. Antialiased edges left a light line
    // wherever two strips met inside a row of pixels.
    [Fact]
    public void AdjoiningImageStripsLeaveNoSeam() {
        const int strips = 40;
        var content = new StringBuilder();
        for (var strip = 0; strip < strips; strip++) {
            content.Append(FormattableString.Invariant($"q 100 0 0 2.51 0 {strip * 2.5} cm /I Do Q\n"));
        }
        using var document = Loader.LoadPDF(
            Pdf(
                "<</Type/Catalog/Pages 2 0 R>>",
                "<</Type/Pages/Kids[3 0 R]/Count 1>>",
                "<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]/Contents 4 0 R/Resources<</XObject<</I 5 0 R>>>>>>",
                Stream(content.ToString()),
                Stream(
                    "\0\0\0\0",
                    "/Type/XObject/Subtype/Image/Width 2/Height 2/BitsPerComponent 8/ColorSpace/DeviceGray"
                )
            )
        );

        using var page = new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();

        Assert.All(page.Pixels, pixel => Assert.Equal(SKColors.Black, pixel));
    }

    // Java 2D leaves out an image that holds no pixel's center.
    [Fact]
    public void ImagesThinnerThanAPixelStayVisible() {
        using var document = Loader.LoadPDF(
            Pdf(
                "<</Type/Catalog/Pages 2 0 R>>",
                "<</Type/Pages/Kids[3 0 R]/Count 1>>",
                "<</Type/Page/Parent 2 0 R/MediaBox[0 0 20 20]/Contents 4 0 R/Resources<</XObject<</I 5 0 R>>>>>>",
                Stream("q 20 0 0 .4 0 10.05 cm /I Do Q"),
                Stream(
                    "\0",
                    "/Type/XObject/Subtype/Image/Width 1/Height 1/BitsPerComponent 8/ColorSpace/DeviceGray"
                )
            )
        );

        using var page = new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();

        Assert.Contains(Enumerable.Range(0, 20), y => page.GetPixel(10, y).Red < 200);
    }

    static int Find(byte[] data, byte first, byte second) {
        for (var index = 0; index < data.Length - 1; index++) {
            if (data[index] == first && data[index + 1] == second) {
                return index;
            }
        }
        throw new InvalidOperationException("Marker not found.");
    }

    static byte[] Decode(byte[] data, COSName filter) {
        using var decoded = new MemoryStream();
        using var parameters = new COSStream();
        FilterFactory.Instance
            .GetFilter(filter)
            .Decode(new MemoryStream(data), decoded, parameters, 0);
        return decoded.ToArray();
    }

    /// <summary>
    /// Every level names the next one twice, so a save that follows each reference
    /// has twice the work for every level. PDFBox does: a file of 2.5 KB among
    /// qpdf's tests takes it 12 seconds, and this one would take years.
    /// </summary>
    [Fact]
    public async Task SharedKidsDoNotMakeSavingExponential() {
        const int levels = 60;
        var objects = new List<string> {
            "<</Type/Catalog/Pages 2 0 R/Tree 3 0 R>>",
            "<</Type/Pages/Kids[]/Count 0>>",
        };
        for (var level = 1; level <= levels; level++) {
            objects.Add($"<</Level {level}/Kids[{level + 3} 0 R {level + 3} 0 R]>>");
        }
        objects.Add("<</Level 0>>");
        using var document = Loader.LoadPDF(Pdf([.. objects]));
        using var saved = new MemoryStream();

        var cancellation = TestContext.Current.CancellationToken;
        await Task
            .Run(() => document.Save(saved), cancellation)
            .WaitAsync(TimeSpan.FromSeconds(30), cancellation);

        using var again = Loader.LoadPDF(saved.ToArray());
        var node = again.DocumentCatalog.COSObject.GetCOSDictionary(COSName.GetPDFName("Tree"));
        for (var level = 1; level <= levels; level++) {
            Assert.Equal(level, node.GetInt(COSName.GetPDFName("Level")));
            var kids = node.GetCOSArray(COSName.Kids);
            Assert.Equal(2, kids.Count);
            Assert.Same(kids.GetObject(0), kids.GetObject(1));
            node = (COSDictionary)kids.GetObject(0);
        }
        Assert.Equal(0, node.GetInt(COSName.GetPDFName("Level")));
    }

    static string Stream(string content, string entries = "") =>
        $"<<{entries}/Length {content.Length}>>\nstream\n{content}\nendstream";

    /// <summary>A PDF with the given objects, numbered from 1. The first is the catalog.</summary>
    static byte[] Pdf(params string[] objects) {
        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int>();
        foreach (var body in objects) {
            offsets.Add(pdf.Length);
            pdf.Append($"{offsets.Count} 0 obj\n{body}\nendobj\n");
        }
        var table = pdf.Length;
        pdf.Append($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets) {
            pdf.Append($"{offset:D10} 00000 n \n");
        }
        pdf.Append($"trailer\n<</Size {offsets.Count + 1}/Root 1 0 R>>\nstartxref\n{table}\n%%EOF");
        return Encoding.Latin1.GetBytes(pdf.ToString());
    }
}
