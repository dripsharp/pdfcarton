// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Private dictionaries of CFF fonts whose last entry goes on after the size that the font declares.
/// PDFBox reads such an entry to its end, so a size that is a little too small does no harm.
/// </summary>
public sealed class CffPrivateDictTests {
    const byte Zero = 139;
    const byte One = 140;
    const byte BlueValues = 6;

    const int Operands = 1 << 20;

    // Without the limit, each dictionary takes about 100 MB while it is read. There are few of them,
    // so that this fails without the fix and does not use up the memory of the other tests.
    const int Dictionaries = 8;

    const long MaxAllocated = 300L << 20;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EntriesThatGoOnAfterTheDeclaredSizeAreCounted(bool fromBytes) {
        var cff = OverlappingFont();

        var allocated = Allocated(() => {
            var error = Assert.Throws<IOException>(() => fromBytes
                ? new CFFParser().Parse(cff, new Source(cff))[0]
                : new CFFParser().ParseFirst(new RandomAccessReadBuffer(cff))
            );
            Assert.Equal("Data of the CFF font overlaps too much", error.Message);
        });

        Assert.InRange(allocated, 0, MaxAllocated);
    }

    [Fact]
    public void APageWithSuchAFontIsDrawnWithASubstitute() {
        var pdf = CidPage(OverlappingFont());

        var allocated = Allocated(() => {
            using var document = Loader.LoadPDF(pdf);
            var font = document.GetPage(0).Resources.GetFont(COSName.GetPDFName("F"));
            Assert.True(font.IsDamaged);
            Assert.False(font.IsEmbedded);
            Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
        });
        Assert.InRange(allocated, 0, MaxAllocated);

        // What follows the text is drawn too.
        using var drawn = Loader.LoadPDF(pdf);
        using var page = new PDFRenderer(drawn).RenderImage(0).ToSKBitmap();
        Assert.Equal(SKColors.Black, page.GetPixel(85, 15));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void ASizeThatIsTooSmallForItsOnlyEntryIsAccepted(int size) {
        // Each font dictionary has its own data, so nothing is read twice.
        byte[] data = [Zero, One, One, BlueValues];
        var cff = CidFont(
            [.. Enumerable.Repeat(data, 50).SelectMany(bytes => bytes)],
            50,
            i => (size, i * data.Length)
        );

        var font =
            Assert.IsType<CFFCIDFont>(new CFFParser().ParseFirst(new RandomAccessReadBuffer(cff)));

        Assert.Equal(50, font.PrivDicts.Count);
        Assert.All(
            font.PrivDicts,
            dict => Assert.Equal(
                [0, 1, 2],
                Assert
                    .IsAssignableFrom<IList<IConvertible>>(dict["BlueValues"])
                    .Select(number => Convert.ToInt32(number))
            )
        );
    }

    [Fact]
    public void ALargeEntryThatIsSharedIsReadOnce() {
        var cff = CidFont(LargeEntry(), Dictionaries, _ => (1, 0));
        CFFFont? font = null;

        var allocated =
            Allocated(() => font = new CFFParser().ParseFirst(new RandomAccessReadBuffer(cff)));

        Assert.InRange(allocated, 0, MaxAllocated);
        var dicts = Assert.IsType<CFFCIDFont>(font).PrivDicts;
        Assert.Equal(Dictionaries, dicts.Count);
        Assert.All(dicts, dict => Assert.Same(dicts[0], dict));
    }

    sealed class Source(byte[] bytes) : CFFParser.IByteSource {
        public byte[] GetBytes() => bytes;
    }

    static byte[] LargeEntry() => [.. Enumerable.Repeat(Zero, Operands), BlueValues];

    /// <summary>Every dictionary declares one byte, a byte after the one before, and has the same end.</summary>
    static byte[] OverlappingFont() => CidFont(LargeEntry(), Dictionaries, i => (1, i));

    /// <summary>
    /// A CID font with one empty glyph, and font dictionaries with private dictionaries of the given size
    /// and place in the data.
    /// </summary>
    static byte[] CidFont(byte[] data, int count, Func<int, (int Size, int Offset)> place) {
        byte[] start = [1, 0, 4, 4, .. Index("X"u8.ToArray())];
        // Numbers always take five bytes, so the length does not depend on them.
        var privates = start.Length + Index(Top(0, 0, 0)).Length + 4;
        var charStrings = privates + data.Length;
        var glyphs = Index([14]);
        var fdSelect = charStrings + glyphs.Length;
        byte[] select = [0, 0];
        var fdArray = fdSelect + select.Length;
        return [
            .. start,
            .. Index(Top(charStrings, fdSelect, fdArray)),
            .. (byte[])[0, 0, 0, 0], // no strings and no global subroutines
            .. data,
            .. glyphs,
            .. select,
            .. Index([
                .. Enumerable
                    .Range(0, count)
                    .Select(i => {
                        var (size, offset) = place(i);
                        return (byte[])[.. Number(size), .. Number(privates + offset), 18];
                    }),
            ]),
        ];

        // ROS with two standard strings, CharStrings, FDSelect and FDArray
        static byte[] Top(int charStrings, int fdSelect, int fdArray) => [
            .. (byte[])[One, One, Zero, 12, 30],
            .. Number(charStrings),
            17,
            .. Number(fdSelect),
            12,
            37,
            .. Number(fdArray),
            12,
            36,
        ];

        static byte[] Number(int value) => [29, .. Int(value)];

        static byte[] Int(int value) => [
            (byte)(value >> 24),
            (byte)(value >> 16),
            (byte)(value >> 8),
            (byte)value,
        ];

        static byte[] Index(params byte[][] items) {
            var offset = 1;
            return [
                (byte)(items.Length >> 8),
                (byte)items.Length,
                4,
                .. Int(offset),
                .. items.SelectMany(item => Int(offset += item.Length)),
                .. items.SelectMany(item => item),
            ];
        }
    }

    static byte[] CidPage(byte[] cff) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Font<</F 4 0 R>>>>",
        "8 0 R",
        Bytes(
            "<</Type/Font/BaseFont/X/Subtype/Type0/Encoding/Identity-H/ToUnicode 7 0 R/DescendantFonts[<</Type/Font"
                + "/Subtype/CIDFontType0/BaseFont/X/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)"
                + "/Supplement 0>>/FontDescriptor 5 0 R>>]>>"
        ),
        Bytes("<</Type/FontDescriptor/FontName/X/Flags 32/FontFile3 6 0 R>>"),
        Stream("/Subtype/CIDFontType0C", cff),
        Stream(
            "",
            Bytes("1 begincodespacerange <0000> <ffff> endcodespacerange 1 beginbfchar <0000> <0041> endbfchar")
        ),
        Stream("", Bytes("BT /F 40 Tf 10 50 Td <0000> Tj ET 80 80 10 10 re f"))
    );
}
