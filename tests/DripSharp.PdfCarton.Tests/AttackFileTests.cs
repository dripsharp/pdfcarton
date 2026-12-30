// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Small PDFs that ask for gigabytes, rendered with the default settings.
/// SettingsTests covers the details of each limit.
/// </summary>
public sealed class AttackFileTests {
    const long Megabyte = 1 << 20;

    [Theory]
    [InlineData("image of 40000x40000 pixels")]
    [InlineData("image with 3 GB of data")]
    [InlineData("inline image with 3 GB of data")]
    [InlineData("inline image of 40000x40000 pixels")]
    [InlineData("contents of 3 GB")]
    [InlineData("contents that name one stream 500 times")]
    [InlineData("contents with 400 million q operators")]
    [InlineData("predictor with rows of 250 MB")]
    public void RenderingStaysWithinMemory(string attack) {
        var pdf = Build(attack);
        Assert.InRange(pdf.Length, 1, 5 * Megabyte);

        SKColor center = default;
        var peak = PeakMemory(() => center = Render(pdf));

        Assert.InRange(peak, 0, 1000 * Megabyte);
        // The image is left out and the rest of the page is drawn.
        if (attack.Contains("image")) {
            Assert.Equal(SKColors.Red, center);
        }
    }

    // Each stream holds all of the later ones, or ends where all the others end. They
    // decrypt to more than 600 MB together, all of which was kept.
    [Theory]
    [InlineData(128, false, "table", 60)]
    [InlineData(128, false, "no table", 60)]
    [InlineData(128, false, "shared end", 60)]
    [InlineData(256, true, "table", 60)]
    // Reading them all is cut off at MaxDecodedStreamBytes.
    [InlineData(128, false, "contents", 250)]
    public void EncryptedStreamsInsideEachOtherStayWithinMemory(
        int bits,
        bool aes,
        string layout,
        int megabytes
    ) {
        var pdf = EncryptedStreamsInsideEachOther(4000, bits, aes, layout);
        Assert.InRange(pdf.Length, 1, Megabyte);

        var pages = 0;
        var peak = PeakMemory(() => {
            using var document = Loader.LoadPDF(pdf);
            Assert.True(document.IsEncrypted);
            foreach (var page in document.Pages) {
                pages++;
            }
            new PDFTextStripper().GetText(document);
        });

        Assert.Equal(layout == "contents" ? 1 : 4000, pages);
        Assert.InRange(peak, 0, megabytes * Megabyte);
    }

    static byte[] EncryptedStreamsInsideEachOther(int count, int bits, bool aes, string layout) {
        var (encrypt, id) = Encryption(bits, aes);
        var pdf = new StringBuilder("%PDF-1.7\n");
        var offsets = new List<int>();
        void Add(string body) {
            offsets.Add(pdf.Length);
            pdf.Append($"{offsets.Count} 0 obj\n{body}\nendobj\n");
        }

        const int first = 6;
        var all = string.Concat(Enumerable.Range(first, count).Select(number => $"{number} 0 R "));
        Add("<</Type/Catalog/Pages 2 0 R>>");
        Add(
            layout == "contents"
                ? "<</Type/Pages/Count 1/Kids[4 0 R]>>"
                : $"<</Type/Pages/Count {count}/Kids[{all}]>>"
        );
        Add(encrypt);
        Add($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]/Contents[{all}]>>");
        // Without a table, only a trailer with this is used, and so its /Encrypt.
        Add("<</Producer(x)/Creator(y)/Title(t)/CreationDate(D:20200101000000Z)>>");

        const string tail = "\nendstream\nendobj\n";
        string Header(int index, int length) =>
            $"{first + index} 0 obj\n<</Type/Page/Parent 2 0 R/Length {length:D10}>>stream\n";
        var end = pdf.Length + Enumerable.Range(0, count).Sum(index => Header(index, 0).Length) + 1;
        for (int i = 0; i < count; i++) {
            offsets.Add(pdf.Length);
            var start = pdf.Length + Header(i, 0).Length;
            var tails = layout == "shared end" ? 0 : count - 1 - i;
            pdf.Append(Header(i, end + tails * tail.Length - start));
        }
        pdf.Append('x');
        for (int i = 0; i < (layout == "shared end" ? 1 : count); i++) {
            pdf.Append(tail);
        }

        var table = pdf.Length;
        if (layout == "no table") {
            table = 0;
        } else {
            pdf.Append($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");
            offsets.ForEach(offset => pdf.Append($"{offset:D10} 00000 n \n"));
        }
        pdf.Append($"trailer\n<</Size {offsets.Count + 1}/Root 1 0 R/Info 5 0 R/Encrypt 3 0 R/ID[{id}{id}]>>\n");
        pdf.Append($"startxref\n{table}\n%%EOF");
        return Bytes(pdf.ToString());
    }

    /// <summary>An encryption dictionary without a user password, and the ID it is for.</summary>
    static (string Dictionary, string Id) Encryption(int bits, bool aes) {
        using var document = new PDDocument();
        document.AddPage(new PDPage());
        // The same RC4 key each time. Streams that decrypt to other bytes can hold operators.
        var fixedId = new COSArray();
        fixedId.Add(new COSString(new byte[16]));
        fixedId.Add(new COSString(new byte[16]));
        document.Document.DocumentID = fixedId;
        document.Protect(new StandardProtectionPolicy("owner", "", new AccessPermission()) {
            EncryptionKeyLength = bits,
            IsPreferAES = aes,
        });
        using var saved = new MemoryStream();
        document.Save(saved);
        using var encrypted = Loader.LoadPDF(saved.ToArray());
        var dictionary = encrypted.Encryption.COSObject;
        string Hex(string key) =>
            dictionary.GetDictionaryObject(COSName.GetPDFName(key)) is COSString value
                ? $"/{key}<{Convert.ToHexString(value.GetBytes())}>"
                : "";
        string Number(string key) => $"/{key} {dictionary.GetInt(COSName.GetPDFName(key))}";
        var id = (COSString)encrypted.Document.DocumentID.GetObject(0);
        return (
            "<</Filter/Standard"
                + string.Concat(new[] { "V", "R", "P", "Length" }.Select(Number))
                + string.Concat(new[] { "O", "U", "OE", "UE", "Perms" }.Select(Hex))
                + (aes
                        ? $"/StmF/StdCF/StrF/StdCF/CF<</StdCF<</AuthEvent/DocOpen/CFM/AESV3/Length 32>>>>"
                        : ""
                )
                + ">>",
            $"<{Convert.ToHexString(id.GetBytes())}>"
        );
    }

    [Fact]
    public void AHugePageIsRefusedBeforeItIsAllocated() {
        var pdf = Pdf("/MediaBox[0 0 20000 20000]", "4 0 R", Stream("", []));

        var peak = PeakMemory(() => Assert.ThrowsAny<IOException>(() => Render(pdf)));

        Assert.InRange(peak, 0, 500 * Megabyte);
    }

    // The decoder keeps specifications for each tile and component that the header names,
    // which took 1.1 GB for the first of these.
    [Theory]
    [InlineData(255, 257, 0, 1024, "component count 1024")]
    [InlineData(255, 257, 0, 16384, "component count 16384")]
    [InlineData(255, 257, 0, 17, "component count 17")]
    [InlineData(255, 257, 0, 16, "65535 tiles")]
    [InlineData(255, 257, 0, 1, "65535 tiles")]
    [InlineData(4097, 1, 0, 1, "4097 tiles")]
    [InlineData(40000, 40000, 0, 1, "40000x40000 pixels")]
    // The number of tiles does not fit in 32 bits: it was read as 0.
    [InlineData(65536, 65536, 65535, 1, "4294967296 tiles")]
    // The tiles start outside the image. Their number is negative, and was read as 65535.
    [InlineData(1, 193, 0, 16, "tiles start at 22253378,0", 22253378)]
    [InlineData(193, 1, 0, 16, "tiles start at 0,22253378", 0, 22253378)]
    [InlineData(1, 1, 0, 1, "tiles start at 1,0", 1)]
    [InlineData(1, 1, 0, 1, "tiles start at 3,3", 3, 3)]
    public void Jpeg2000HeadersAreRefusedBeforeTheirTilesAreAllocated(
        int width,
        int height,
        int offset,
        int components,
        string message,
        int tileX = 0,
        int tileY = 0
    ) {
        var data = Jpeg2000Header(width, height, offset, components, tileX, tileY);
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("q 100 0 0 100 0 0 cm /I Do Q 1 0 0 rg 0 0 100 100 re f")),
            Stream("/Subtype/Image/Width 255/Height 257/Filter/JPXDecode", data)
        );

        var allocated = Allocated(() => {
            foreach (var read in (Action[])
                [() => ImageCodecs.Decode("JPX", data), () => ImageCodecs.ReadSize("JPX", data)]
            ) {
                Assert.Contains(message, Assert.ThrowsAny<IOException>(read).Message);
            }
            using var document = Loader.LoadPDF(pdf);
            var image = document.GetPage(0).Resources.GetXObject(COSName.GetPDFName("I"));
            Assert.ThrowsAny<IOException>(() => image.COSObject.CreateInputStream());
        });

        Assert.InRange(allocated, 0, 4 * Megabyte);
        // The image is left out and the rest of the page is drawn.
        Assert.Equal(SKColors.Red, Render(pdf));
    }

    // Many tiles are fine in a file that has them, and some may be missing from any file.
    [Fact]
    public void Jpeg2000ImagesWithManyTilesAreRead() {
        var data = Jpeg2000(65, 64, tileSize: 1);
        Assert.Equal(65, ImageCodecs.Decode("JPX", data).Width);

        data = Jpeg2000(64, 64, tileSize: 1);
        Assert.Equal(64, ImageCodecs.Decode("JPX", data[..(data.Length / 2)]).Width);
    }

    static byte[] Jpeg2000(int width, int height, int tileSize) {
        var parameters = new CoreJ2K.j2k.util.ParameterList(
            CoreJ2K.J2kImage.GetDefaultEncoderParameterList()
        ) {
            ["tiles"] = $"{tileSize} {tileSize}",
            ["file_format"] = "off",
        };
        var source = new CoreJ2K.Util.InterleavedImageSource(
            width,
            height,
            1,
            8,
            [false],
            [new int[width * height]]
        );
        return CoreJ2K.J2kImage.ToBytes(source, null, parameters);
    }

    /// <summary>A codestream that ends after its header, for an image in tiles of one pixel.</summary>
    static byte[] Jpeg2000Header(
        int width,
        int height,
        int offset,
        int components,
        int tileX,
        int tileY
    ) {
        using var data = new MemoryStream();
        Write16(0xff4f); // SOC
        Write16(0xff51); // SIZ
        Write16(38 + 3 * components);
        Write16(0);
        foreach (var number in (int[])[width, height, offset, offset, 1, 1, tileX, tileY]) {
            Write16(number >> 16);
            Write16(number);
        }
        Write16(components);
        for (var i = 0; i < components; i++) {
            data.Write([7, 1, 1]);
        }
        foreach (var number in (int[])[0xff90, 10, 0, 0, 0, 1]) { // SOT
            Write16(number);
        }
        return data.ToArray();

        void Write16(int value) {
            Span<byte> bytes = stackalloc byte[2];
            BinaryPrimitives.WriteUInt16BigEndian(bytes, (ushort)value);
            data.Write(bytes);
        }
    }

    static long Allocated(Action action) {
        var start = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - start;
    }

    static byte[] Build(string attack) {
        const string page = "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>";
        const string red = " 1 0 0 rg 0 0 100 100 re f";
        const string flate = "/Filter/FlateDecode";
        const string image = "/Subtype/Image/ColorSpace/DeviceRGB/BitsPerComponent 8";
        var draw = Stream("", Bytes("q 100 0 0 100 0 0 cm /I Do Q" + red));
        return attack switch {
            "image of 40000x40000 pixels" => Pdf(
                page,
                "4 0 R",
                draw,
                Stream(image + "/Width 40000/Height 40000", new byte[10])
            ),
            "image with 3 GB of data" => Pdf(
                page,
                "4 0 R",
                draw,
                Stream(image + flate + "/Width 10/Height 10", Deflated("\0", 3000))
            ),
            "inline image with 3 GB of data" => Pdf(
                page,
                "4 0 R",
                Stream(
                    "",
                    [
                        .. Bytes("BI /W 10 /H 10 /BPC 8 /CS /RGB /F /Fl ID "),
                        .. Deflated("\0", 3000),
                        .. Bytes("\nEI\n" + red),
                    ]
                )
            ),
            "inline image of 40000x40000 pixels" => Pdf(
                page,
                "4 0 R",
                Stream("", Bytes("BI /W 40000 /H 40000 /BPC 8 /CS /RGB ID abc\nEI\n" + red))
            ),
            "contents of 3 GB" => Pdf(page, "4 0 R", Stream(flate, Deflated(" ", 3000))),
            "contents that name one stream 500 times" => Pdf(
                page,
                "[" + string.Concat(Enumerable.Repeat("4 0 R ", 500)) + "]",
                Stream(flate, Deflated(" ", 90))
            ),
            "contents with 400 million q operators" => Pdf(
                page,
                "4 0 R",
                Stream(flate, Deflated("q ", 800))
            ),
            "predictor with rows of 250 MB" => Pdf(
                page,
                "[4 0 R]",
                Stream(flate + "/DecodeParms<</Predictor 12/Columns 250000000>>", Deflated(" ", 1))
            ),
            _ => throw new ArgumentOutOfRangeException(nameof(attack)),
        };
    }

    static SKColor Render(byte[] pdf) {
        using var document = Loader.LoadPDF(pdf);
        using var page = new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();
        return page.GetPixel(50, 50);
    }

    /// <summary>How far the managed heap, which also holds bitmaps, grew at most.</summary>
    static long PeakMemory(Action action) {
        var start = GC.GetTotalMemory(forceFullCollection: true);
        var peak = start;
        using var done = new ManualResetEventSlim();
        var watcher = new Thread(() => {
            do peak = Math.Max(peak, GC.GetTotalMemory(forceFullCollection: false));
            while (!done.Wait(2));
        });
        watcher.Start();
        try {
            action();
        } finally {
            done.Set();
            watcher.Join();
        }
        return peak - start;
    }

    /// <summary>
    /// The text over and over, for so many megabytes. One megabyte is compressed
    /// and repeated: after a flush, a deflate block does not depend on its place.
    /// </summary>
    static byte[] Deflated(string text, int megabytes) {
        using var block = new MemoryStream();
        using var deflate = new DeflateStream(block, CompressionLevel.SmallestSize);
        deflate.Write(Bytes(string.Concat(Enumerable.Repeat(text, (int)Megabyte / text.Length))));
        deflate.Flush();
        var once = block.ToArray();
        using var data = new MemoryStream();
        data.Write([0x78, 0xda]);
        for (var i = 0; i < megabytes; i++) {
            data.Write(once);
        }
        data.Write([0x03, 0x00]); // an empty last block
        return data.ToArray();
    }

    internal static byte[] Bytes(string text) => Encoding.Latin1.GetBytes(text);

    internal static byte[] Stream(string entries, byte[] data) => [
        .. Bytes($"<<{entries}/Length {data.Length}>>\nstream\n"),
        .. data,
        .. Bytes("\nendstream"),
    ];

    /// <summary>A PDF with one page. The given objects are numbered from 4.</summary>
    internal static byte[] Pdf(string page, string contents, params byte[][] objects) {
        using var pdf = new MemoryStream();
        var offsets = new List<long>();
        pdf.Write(Bytes("%PDF-1.7\n"));
        foreach (var body in (byte[][])
            [
                Bytes("<</Type/Catalog/Pages 2 0 R>>"),
                Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
                Bytes($"<</Type/Page/Parent 2 0 R{page}/Contents {contents}>>"),
                .. objects,
            ]
        ) {
            offsets.Add(pdf.Position);
            pdf.Write([.. Bytes($"{offsets.Count} 0 obj\n"), .. body, .. Bytes("\nendobj\n")]);
        }
        var table = pdf.Position;
        pdf.Write(
            Bytes(
                $"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n"
                    + string.Concat(offsets.Select(offset => $"{offset:D10} 00000 n \n"))
                    + $"trailer\n<</Size {offsets.Count + 1}/Root 1 0 R>>\nstartxref\n{table}\n%%EOF"
            )
        );
        return pdf.ToArray();
    }
}
