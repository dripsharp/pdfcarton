// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.IO.Compression;
using DripSharp.PdfCarton.IO;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// A tiling pattern whose contents fail is left out, and the rest of the page is drawn as if the
/// pattern had never been there.
/// </summary>
public sealed class FailedTilingPatternTests : IDisposable {
    readonly SettingsTests.Messages messages = new();

    public FailedTilingPatternTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() => PdfCartonSettings.LoggerFactory = null;

    const string OverTheLimit = "Stream decodes to more than";

    // Three times what a stream may decode to by default.
    static readonly byte[] TooLong = Spaces(300);

    const string Refused = "/Filter/FlateDecode";

    [Fact]
    public void APatternOverTheDecodeLimitLeavesTheLaterSquare() {
        var pdf = Page("/P scn 0 0 100 100 re f", TooLong, Refused);
        Assert.InRange(pdf.Length, 1, 1_000_000);

        using var page = RenderPage(pdf);

        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        Assert.Equal(SKColors.Red, page.GetPixel(90, 90));
        Assert.Equal(SKColors.White, page.GetPixel(10, 10));
        Assert.Contains(messages.All, message => message.Contains(OverTheLimit));
    }

    // P is the pattern over the limit. Each page must look like the one without it.
    [Theory]
    [InlineData("/P scn 0 0 100 100 re f", "")]
    [InlineData("/P SCN 10 w 5 5 90 90 re S", "")]
    [InlineData("/P scn 0 1 0 RG 10 w 5 5 90 90 re B", "0 1 0 RG 10 w 5 5 90 90 re S")]
    [InlineData("/P SCN 0 1 0 rg 10 w 5 5 90 90 re B", "0 1 0 rg 5 5 90 90 re f")]
    [InlineData("/Tinted cs 0 0 1 /Uncolored scn 0 0 100 100 re f", "")]
    [InlineData(
        "/Tinted cs 0 0 1 /Uncolored scn 0 1 0 RG 10 w 5 5 90 90 re B",
        "0 1 0 RG 10 w 5 5 90 90 re S"
    )]
    // Text moves on by the width of what is left out.
    [InlineData(
        "BT /F 40 Tf 0 50 Td /P scn (AB) Tj 0 1 0 rg (C) Tj ET",
        "BT /F 40 Tf 0 50 Td 3 Tr (AB) Tj 0 Tr 0 1 0 rg (C) Tj ET"
    )]
    [InlineData(
        "BT /F 40 Tf 0 50 Td /P SCN 0 1 0 rg 2 Tr (AB) Tj ET",
        "BT /F 40 Tf 0 50 Td 0 1 0 rg (AB) Tj ET"
    )]
    [InlineData(
        "BT /F 90 Tf 0 10 Td /P scn 4 Tr (AB) Tj ET",
        "BT /F 90 Tf 0 10 Td 7 Tr (AB) Tj ET"
    )]
    [InlineData("/P scn q 90 0 0 90 0 0 cm BI /W 1 /H 1 /BPC 1 /IM true ID \0 EI Q", "")]
    // In a form, a group, a soft mask and another pattern.
    [InlineData("/Form Do", "0 1 0 RG 10 w 5 5 90 90 re S")]
    [InlineData("/Group Do", "/StrokeGroup Do")]
    [InlineData("q /Mask gs 0 0 1 rg 0 0 100 100 re f Q", "0 0 1 RG 10 w 5 5 90 90 re S")]
    [InlineData("/Outer scn 0 0 100 100 re f", "0 1 0 RG 10 w 5 5 90 90 re S")]
    public void OnlyThePaintOverTheDecodeLimitIsLeftOut(string contents, string without) {
        using var page = RenderPage(Page(contents, TooLong, Refused));
        using var expected = RenderPage(Page(without, TooLong, Refused));

        Assert.Equal(expected.Pixels, page.Pixels);
        Assert.Contains(messages.All, message => message.Contains(OverTheLimit));
    }

    // Decoding it for each glyph would take longer than a page may.
    [Fact]
    public void APatternOverTheDecodeLimitIsDecodedOnce() {
        var text = new string('A', 5_000);

        using var page =
            RenderPage(Page($"BT /F 1 Tf 0 50 Td /P scn ({text}) Tj ET", TooLong, Refused));

        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        Assert.Single(messages.All, message => message.Contains(OverTheLimit));
    }

    // The contents end with half a string. "Do" logs that, and the page goes on after the form.
    [Theory]
    [InlineData("0 0 5 5 re W n q 3 0 0 3 0 0 cm 1 1 m")]
    [InlineData("/OC /Hidden BDC")]
    [InlineData("BT /F 9 Tf 7 Tr (A) Tj")]
    [InlineData("/DamagedGroup Do")]
    public void WhatADamagedPatternChangedIsUndone(string contents) {
        const string clip = "BT /F 90 Tf 0 10 Td 7 Tr (A) Tj ";
        // On yellow, as the last group is drawn over a copy of what is below it.
        const string rest = " 1 1 0 rg 0 0 100 100 re f /Multiply Do";
        foreach (var (before, after) in new[] { ("", rest), (clip, "(B) Tj ET" + rest) }) {
            using var page =
                RenderPage(Page($"{before}/Fill Do {after}", Bytes(contents + " <41")));
            using var expected = RenderPage(Page(before + after, []));

            Assert.Contains(messages.All, message => message.Contains("Missing closing bracket"));
            Assert.Equal(expected.Pixels, page.Pixels);
            Assert.Contains(SKColors.Red, page.Pixels);
        }
    }

    // These patterns do not fail themselves.
    [Theory]
    [InlineData("/DamagedGroup Do")]
    [InlineData("BT /F 9 Tf 7 Tr (A) Tj ET")]
    [InlineData("/OC /Hidden BDC")]
    public void WhatAPatternLeavesOpenEndsWithIt(string contents) {
        const string clip = "BT /F 90 Tf 0 10 Td 7 Tr (A) Tj ";
        const string rest = " 1 1 0 rg 0 0 100 100 re f /Multiply Do";
        foreach (var (before, after) in new[] { ("", rest), (clip, "(B) Tj ET" + rest) }) {
            using var page = RenderPage(Page($"{before}/Fill Do {after}", Bytes(contents)));
            using var expected = RenderPage(Page(before + after, []));

            Assert.Equal(expected.Pixels, page.Pixels);
            Assert.Contains(SKColors.Red, page.Pixels);
        }
    }

    /// <summary>
    /// The contents and then a red square. P and Uncolored are patterns with the given contents,
    /// and Outer, Fill, Form and Group paint with P.
    /// </summary>
    static byte[] Page(string contents, byte[] pattern, string entries = "") {
        const string box = "/BBox[0 0 100 100]/Resources 5 0 R";
        const string form = "/Subtype/Form" + box;
        const string group = form + "/Group<</S/Transparency/CS/DeviceRGB>>";
        const string tiling = "/PatternType 1/TilingType 1/PaintType ";
        const string cell = "/BBox[0 0 10 10]/XStep 10/YStep 10/Resources 5 0 R";
        const string paint = "/Pattern cs /P scn 0 1 0 RG 10 w 5 5 90 90 re B";
        return Pdf(
            "/MediaBox[0 0 100 100]/Resources 5 0 R",
            "4 0 R",
            Stream("", Bytes($"/Pattern cs /Pattern CS {contents} 1 0 0 rg 40 0 60 60 re f")),
            Bytes(
                "<</Font<</F<</Type/Font/Subtype/Type1/BaseFont/Courier>>>>"
                    + "/ColorSpace<</Tinted[/Pattern/DeviceRGB]>>"
                    + "/Pattern<</P 6 0 R/Uncolored 7 0 R/Outer 8 0 R>>"
                    + "/XObject<</Form 9 0 R/Group 10 0 R/Fill 11 0 R/DamagedGroup 12 0 R/Multiply 13 0 R/StrokeGroup 15 0 R>>"
                    + "/ExtGState<</Mask<</SMask<</S/Alpha/G 10 0 R>>>>/Blend<</BM/Multiply>>>>"
                    + "/Properties<</Hidden<</Type/OCMD/VE[/Not 14 0 R]>>>>>>"
            ),
            Stream($"{tiling}1{cell}{entries}", pattern),
            Stream($"{tiling}2{cell}{entries}", pattern),
            Stream($"{tiling}1/XStep 100/YStep 100{box}", Bytes(paint)),
            Stream(form, Bytes(paint)),
            Stream(group, Bytes(paint)),
            Stream(form, Bytes("/Pattern cs /P scn 0 0 100 100 re f")),
            Stream(group, Bytes("0 0 1 rg 0 0 100 100 re f <41")),
            Stream(group, Bytes("/Blend gs 0 1 1 rg 10 80 10 10 re f")),
            Bytes("<</Type/OCG/Name(Layer)>>"),
            Stream(group, Bytes("0 1 0 RG 10 w 5 5 90 90 re S"))
        );
    }

    static byte[] Spaces(int megabytes) {
        // After a flush, a deflate block does not depend on its place, so one is repeated.
        using var block = new MemoryStream();
        using var deflate = new DeflateStream(block, CompressionLevel.SmallestSize);
        deflate.Write(Bytes(new string(' ', 1 << 20)));
        deflate.Flush();
        var once = block.ToArray();
        return [0x78, 0xda, .. Enumerable.Repeat(once, megabytes).SelectMany(part => part), 3, 0];
    }
}
