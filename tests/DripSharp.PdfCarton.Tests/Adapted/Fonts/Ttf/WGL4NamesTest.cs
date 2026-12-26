// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class WGL4NamesTest {
    [Fact]
    public void TestAllNames() {
        var allNames = WGL4Names.AllNames;
        JavaAssertions.NotNull(allNames, null);
        JavaAssertions.Equal(WGL4Names.NumberOfMacGlyphs, allNames.Length, null);
    }

    [Fact]
    public void TestGetGlyphName() {
        JavaAssertions.Equal(".notdef", WGL4Names.GetGlyphName(0), null);
        JavaAssertions.Equal("equal", WGL4Names.GetGlyphName(32), null);
        JavaAssertions.Equal("h", WGL4Names.GetGlyphName(75), null);
        JavaAssertions.Equal("Aacute", WGL4Names.GetGlyphName(201), null);
        JavaAssertions.Equal("Ocircumflex", WGL4Names.GetGlyphName(209), null);
        JavaAssertions.Equal("ccaron", WGL4Names.GetGlyphName(256), null);
        JavaAssertions.Null(
            WGL4Names.GetGlyphName(unchecked(WGL4Names.NumberOfMacGlyphs + 1)),
            null
        );
        JavaAssertions.Null(WGL4Names.GetGlyphName(-1), null);
    }

    [Fact]
    public void TestGlyphIndices() {
        JavaAssertions.Equal(
            0,
            WGL4Names.GetGlyphIndex(Support.TestPath("fontbox", ".notdef")),
            null
        );
        JavaAssertions.Equal(32, WGL4Names.GetGlyphIndex("equal"), null);
        JavaAssertions.Equal(75, WGL4Names.GetGlyphIndex("h"), null);
        JavaAssertions.Equal(201, WGL4Names.GetGlyphIndex("Aacute"), null);
        JavaAssertions.Equal(209, WGL4Names.GetGlyphIndex("Ocircumflex"), null);
        JavaAssertions.Equal(256, WGL4Names.GetGlyphIndex("ccaron"), null);
        JavaAssertions.Null(WGL4Names.GetGlyphIndex("INVALID"), null);
    }
}
