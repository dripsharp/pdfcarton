// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using CoreJ2K;
using CoreJ2K.j2k.util;
using CoreJ2K.Util;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using DripSharp.PdfCarton.Util;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Running out of memory reaches the caller, and is not taken for an error in the file.
/// Nothing here uses much memory: .NET refuses an array of more than 0x7FFFFFC7 elements
/// with an OutOfMemoryException, before it allocates anything.
/// </summary>
public sealed class OutOfMemoryTests : IDisposable {
    // More than an array can have, but an int can still count them.
    const int TooMany = 2_147_483_640;

    readonly IMsgLogger jpxMessages = FacilityManager.GetMsgLogger();

    public OutOfMemoryTests() => PdfCartonSettings.MaxImagePixels = null;

    public void Dispose() {
        PdfCartonSettings.MaxImagePixels = PdfCartonSettings.DefaultMaxImagePixels;
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
        FacilityManager.DefaultMsgLogger = jpxMessages;
    }

    [Fact]
    public void TheJbig2FilterDoesNotHideIt() =>
        Assert.Throws<OutOfMemoryException>(() => DecodeJbig2(HugeJbig2()));

    // The two others are not about the image either: the nesting of the file, and the page's time.
    [Theory]
    [InlineData(nameof(OutOfMemoryException))]
    [InlineData(nameof(InsufficientExecutionStackException))]
    [InlineData(nameof(PageLimitException))]
    public void TheJpxFilterDoesNotHideIt(string type) {
        Exception error = type switch {
            nameof(OutOfMemoryException) => new OutOfMemoryException(),
            nameof(PageLimitException) => new PageLimitException("time"),
            _ => new InsufficientExecutionStackException(),
        };
        FacilityManager.DefaultMsgLogger = new FailingMessages(error);

        var thrown = Assert.ThrowsAny<Exception>(() => FilterFactory.Instance
            .GetFilter(COSName.JpxDecode)
            .Decode(new MemoryStream(Jpx()), new MemoryStream(), new COSDictionary(), 0)
        );

        Assert.Same(error, thrown);
    }

    [Theory]
    [InlineData("JBIG2Decode")]
    [InlineData("JPXDecode")]
    public void RenderingEndsWithIt(string filter) {
        var pdf = ImagePage(filter, filter == "JPXDecode" ? Jpx() : HugeJbig2());
        FacilityManager.DefaultMsgLogger = new FailingMessages(new OutOfMemoryException());

        Assert.Throws<OutOfMemoryException>(() => RenderPage(pdf));
    }

    [Theory]
    [InlineData("JBIG2Decode")]
    [InlineData("JPXDecode")]
    public void AnImageOverALimitIsStillLeftOut(string filter) {
        PdfCartonSettings.MaxImagePixels = 16 * 16 - 1;
        var pdf = ImagePage(filter, filter == "JPXDecode" ? Jpx() : HugeJbig2());

        using var page = RenderPage(pdf);

        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
    }

    [Theory]
    [InlineData("JBIG2Decode")]
    [InlineData("JPXDecode")]
    public void ADamagedImageIsStillLeftOut(string filter) {
        using var page = RenderPage(ImagePage(filter, [1, 2, 3]));

        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
    }

    [Fact]
    public void APageOutOfTimeInAnImageIsNotAnErrorOfTheImage() {
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using var budget = PageBudget.Begin();
        Thread.Sleep(50);

        Assert.Throws<PageLimitException>(() => DecodeJbig2(Jbig2Start()));
    }

    [Fact]
    public void AJpxInputThatCannotGrowDoesNotHideIt() {
        using var input =
            new ISRandomAccessIO(new MemoryStream(new byte[9]), 1, TooMany, int.MaxValue);

        Assert.Throws<OutOfMemoryException>(() => input.readFully(new byte[9], 0, 9));
    }

    [Fact]
    public void DrawingATransparencyGroupDoesNotHideIt() {
        using var document = Loader.LoadPDF(
            Pdf(
                "/MediaBox[0 0 9 9]/Resources<</XObject<</G 5 0 R>>>>",
                "4 0 R",
                Stream("", Bytes("/G Do")),
                Stream(
                    "/Subtype/Form/BBox[0 0 9 9]/Group<</S/Transparency>>",
                    Bytes("1 0 0 rg 0 0 9 9 re f")
                )
            )
        );
        using var graphics = new NoMemoryGraphics(new Bitmap(new SKImageInfo(9, 9)));

        Assert.Throws<OutOfMemoryException>(() =>
            new PDFRenderer(document).RenderPageToGraphics(0, graphics)
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TextExtractionDoesNotHideIt(bool spaceWidth) {
        using var document = Loader.LoadPDF(
            Pdf(
                "/MediaBox[0 0 99 99]/Resources<</Font<</F<</Type/Font/Subtype/Type1/BaseFont/Courier>>>>>>",
                "4 0 R",
                Stream("", Bytes("BT /F 10 Tf 10 10 Td (a) Tj ET"))
            )
        );
        PDFont font = spaceWidth ? new NoMemoryForSpaceWidth() : new NoMemoryForWidths();

        Assert.Throws<OutOfMemoryException>(() => new FontStripper(font).GetText(document));
    }

    [Fact]
    public void ANumberTreeDoesNotHideIt() {
        var numbers = new COSArray();
        numbers.Add(COSInteger.Get(1));
        numbers.Add(new COSDictionary());
        var tree = new COSDictionary();
        tree.SetItem(COSName.Nums, numbers);

        Assert.Throws<OutOfMemoryException>(() =>
            new PDNumberTreeNode(tree, typeof(NoMemoryValue)).GetValue(1)
        );
    }

    static byte[] ImagePage(string filter, byte[] data) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
        "4 0 R",
        Stream("", Bytes("1 0 0 rg 0 0 100 100 re f q 100 0 0 100 0 0 cm /I Do Q")),
        Stream(
            $"/Subtype/Image/Width 1/Height 1/ColorSpace/DeviceGray/BitsPerComponent 1/Filter/{filter}",
            data
        )
    );

    static byte[] HugeJbig2() {
        var page = new byte[19];
        BinaryPrimitives.WriteInt32BigEndian(page, 1);
        BinaryPrimitives.WriteInt32BigEndian(page.AsSpan(4), TooMany);
        return Jbig2Segment(0, 48, [], page);
    }

    // An image of 16x16 with a box that the decoder writes a message about.
    static byte[] Jpx() {
        var jpx =
            J2kImage.ToBytes(new InterleavedImageSource(16, 16, 1, 8, [false], [new int[16 * 16]]));
        var header = jpx.AsSpan().IndexOf("jp2h"u8);
        byte[] box = [0, 0, 0, 9, .. "bpcc"u8, 7];
        var length = jpx.AsSpan(header - 4);
        BinaryPrimitives.WriteInt32BigEndian(
            length,
            BinaryPrimitives.ReadInt32BigEndian(length) + box.Length
        );
        return [.. jpx[..(header + 4)], .. box, .. jpx[(header + 4)..]];
    }

    /// <summary>Fails at the first message of the JPEG 2000 decoder, which is in the middle of its work.</summary>
    sealed class FailingMessages(Exception error) : IMsgLogger {
        Exception? next = error;

        public void printmsg(int sev, string msg) {
            if (next is { } thrown) {
                next = null;
                throw thrown;
            }
        }

        public void println(string str, int flind, int ind) { }

        public void flush() { }
    }

    sealed class NoMemoryGraphics(Bitmap bitmap) : Graphics2D(bitmap) {
        public override bool DrawImage(Bitmap image, SKMatrix imageTransform, object? observer) =>
            throw new OutOfMemoryException();
    }

    sealed class NoMemoryForWidths() : PDType1Font(Standard14Fonts.FontName.Courier) {
        public override float GetWidth(int code) => throw new OutOfMemoryException();

        public override float GetStringWidth(string text) => throw new OutOfMemoryException();
    }

    sealed class NoMemoryForSpaceWidth() : PDType1Font(Standard14Fonts.FontName.Courier) {
        public override float SpaceWidth => throw new OutOfMemoryException();
    }

    sealed class FontStripper(PDFont replacement) : PDFTextStripper {
        protected internal override void ShowGlyph(
            Matrix textRenderingMatrix,
            PDFont font,
            int code,
            Vector displacement
        ) => base.ShowGlyph(textRenderingMatrix, replacement, code, displacement);
    }

    sealed class NoMemoryValue : ICOSObjectable {
        public NoMemoryValue(COSDictionary _) => throw new OutOfMemoryException();

        public COSBase COSObject => null!;
    }
}
