// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.IO.Compression;
using System.Text;
using DripSharp.PdfCarton.Rendering;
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

    [Fact]
    public void AHugePageIsRefusedBeforeItIsAllocated() {
        var pdf = Pdf("/MediaBox[0 0 20000 20000]", "4 0 R", Stream("", []));

        var peak = PeakMemory(() => Assert.ThrowsAny<IOException>(() => Render(pdf)));

        Assert.InRange(peak, 0, 500 * Megabyte);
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
