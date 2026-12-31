// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.Text;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Text;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// A subroutine of a Type 1 font whose number is outside of the array is left out with a warning.
/// No glyph can call it, so the font is still used.
/// </summary>
public sealed class Type1SubroutineIndexTests : IDisposable {
    const string Warning = "outside of the array";

    readonly SettingsTests.Messages messages = new();

    public Type1SubroutineIndexTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() => PdfCartonSettings.LoggerFactory = null;

    public static TheoryData<string> IndexesOutside => [
        "-1",
        "-2147483648",
        "-99999999999999999999",
        "2",
        "2147483647",
        "99999999999999999999",
    ];

    [Theory]
    [MemberData(nameof(IndexesOutside))]
    public void ASubroutineOutsideOfTheArrayIsLeftOut(string index) {
        var (clear, encrypted) = Type1(Subroutines(index));
        Type1Font[] fonts = [
            Type1Font.CreateWithSegments(clear, encrypted),
            Type1Font.CreateWithPFB(Pfb(clear, encrypted)),
            Type1Font.CreateWithPFB(new MemoryStream(Pfb(clear, encrypted))),
        ];

        foreach (var font in fonts) {
            // The one after it is still read.
            Assert.Equal([null, "abcde"u8.ToArray()], font.SubrsArray);
            Assert.False(font.GetPath("A").IsEmpty);
        }
        Assert.Equal(fonts.Length, messages.All.Count(message => message.Contains(Warning)));
    }

    // Another font would show the B that the page has, as only this one knows that it is an A.
    [Theory]
    [MemberData(nameof(IndexesOutside))]
    public void ThePageIsReadWithTheEmbeddedFont(string index) {
        var (clear, encrypted) = Type1(Subroutines(index));
        clear = Replaced(
            clear,
            "/Encoding StandardEncoding def",
            "/Encoding 256 array\ndup 66 /A put\nreadonly def"
        );
        var pdf = Replaced(Type1Page(clear, encrypted), "(A) Tj", "(B) Tj");

        using (var document = Loader.LoadPDF(pdf)) {
            Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
            AssertEmbedded(document);
        }
        RenderPage(pdf).Dispose();
        Assert.Contains(messages.All, message => message.Contains(Warning));
    }

    // The glyph calls subroutine 0, which came with the number -1.
    [Fact]
    public void AGlyphThatNeedsTheSubroutineDoesNotEndThePage() {
        // 0 500 hsbw, 0 callsubr, endchar. It is not encrypted.
        byte[] glyph = [139, 248, 136, 13, 139, 10, 14];
        var (clear, encrypted) = Type1([
            .. Bytes("/lenIV -1 def\n"),
            .. Subroutines("-1"),
            .. Bytes($"2 index /CharStrings 1 dict dup begin\n/A {glyph.Length} RD "),
            .. glyph,
            .. Bytes(" ND\nend\n"),
        ]);
        var pdf = Replaced(
            Type1Page(clear, encrypted),
            "BT /F 50 Tf 10 10 Td (A) Tj ET",
            "BT /F 9 Tf(A)Tj ET 0 0 50 50re f"
        );

        using (var document = Loader.LoadPDF(pdf)) {
            Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
        }
        using var page = RenderPage(pdf);
        Assert.Equal(SKColors.Black, page.GetPixel(20, 80));
    }

    // A file can have very many of them.
    [Fact]
    public void OneWarningIsForAllSubroutinesOfTheArray() {
        const int count = 1000;
        var entries = string.Concat(Enumerable.Repeat("dup -1 5 RD abcde NP\n", count));
        var (clear, encrypted) = Type1(Bytes($"/Subrs {count} array\n{entries}ND\n"));

        var subroutines = Type1Font.CreateWithSegments(clear, encrypted).SubrsArray;

        Assert.Equal(count, subroutines.Count);
        Assert.All(subroutines, Assert.Null);
        Assert.Contains($"{count} subroutines", Assert.Single(messages.All));
    }

    // The numbers of an encoding are keys, so none is outside.
    [Fact]
    public void ANegativeCodeInTheEncodingDoesNoHarm() {
        var (clear, encrypted) = Type1([]);
        clear = Replaced(
            clear,
            "/Encoding StandardEncoding def",
            "/Encoding 1 array\ndup -1 /B put\ndup 65 /A put\nreadonly def"
        );

        using var document = Loader.LoadPDF(Type1Page(clear, encrypted));

        Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
        AssertEmbedded(document);
    }

    static void AssertEmbedded(PDDocument document) {
        var resources = document.GetPage(0).Resources;
        var font = Assert.IsType<PDType1Font>(resources.GetFont(resources.FontNames.Single()));
        Assert.True(font.IsEmbedded);
        Assert.False(font.IsDamaged);
    }

    /// <summary>Two subroutines without encryption. The first has the given number, the second is 1.</summary>
    static byte[] Subroutines(string index) => Bytes(
        $"/lenIV -1 def\n/Subrs 2 array\ndup {index} 5 RD 12345 NP\ndup 1 5 RD abcde NP\nND\n"
            + "/lenIV 4 def\n"
    );

    static byte[] Pfb(byte[] clear, byte[] encrypted) {
        return [.. Segment(1, clear), .. Segment(2, encrypted), 128, 3];

        static byte[] Segment(byte type, byte[] data) {
            var length = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(length, data.Length);
            return [128, type, .. length, .. data];
        }
    }

    static byte[] Replaced(byte[] data, string old, string replacement) {
        var text = Encoding.Latin1.GetString(data);
        Assert.Contains(old, text);
        return Bytes(text.Replace(old, replacement));
    }
}
