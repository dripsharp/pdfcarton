// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Encodings;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Pfb;

public class PfbParserTest {
    internal virtual void TestPfb() {
        Type1Font font;
        using (var @is = JavaCompat.OpenFileInput(
            Support.TestPath("fontbox", "target/fonts/OpenSans-Regular.pfb")
        )) {
            font = Type1Font.CreateWithPFB(@is);
        }
        JavaAssertions.Equal("1.10", font.Version, null);
        JavaAssertions.Equal("OpenSans-Regular", font.FontName, null);
        JavaAssertions.Equal("Open Sans Regular", font.FullName, null);
        JavaAssertions.Equal("Open Sans", font.FamilyName, null);
        JavaAssertions.Equal(
            "Digitized data copyright (c) 2010-2011, Google Corporation.",
            font.Notice,
            null
        );
        JavaAssertions.False(font.IsFixedPitch, null);
        JavaAssertions.False(font.IsForceBold, null);
        JavaAssertions.Equal((float)0, font.ItalicAngle, null);
        JavaAssertions.Equal("Book", font.Weight, null);
        JavaAssertions.InstanceOf<BuiltInEncoding>(font.Encoding, null);
        JavaAssertions.Equal(4498, font.ASCIISegment.Length, null);
        JavaAssertions.Equal(95911, font.BinarySegment.Length, null);
        JavaAssertions.Equal(938, font.CharStringsDict.Count, null);
        foreach (var s in JavaCompat.MapKeySet(font.CharStringsDict)) {
            JavaAssertions.NotNull(font.GetPath(Support.TestPath("fontbox", s)), null);
            JavaAssertions.True(font.HasGlyph(Support.TestPath("fontbox", s)), null);
        }
    }

    internal virtual void TestPfbPDFBox5713() {
        Type1Font font;
        using (var @is = JavaCompat.OpenFileInput(
            Support.TestPath("fontbox", "target/fonts/DejaVuSerifCondensed.pfb")
        )) {
            font = Type1Font.CreateWithPFB(@is);
        }
        JavaAssertions.Equal("Version 2.33", font.Version, null);
        JavaAssertions.Equal("DejaVuSerifCondensed", font.FontName, null);
        JavaAssertions.Equal("DejaVu Serif Condensed", font.FullName, null);
        JavaAssertions.Equal("DejaVu Serif Condensed", font.FamilyName, null);
        JavaAssertions.Equal(
            "Copyright [c] 2003 by Bitstream, Inc. All Rights Reserved.",
            font.Notice,
            null
        );
        JavaAssertions.False(font.IsFixedPitch, null);
        JavaAssertions.False(font.IsForceBold, null);
        JavaAssertions.Equal((float)0, font.ItalicAngle, null);
        JavaAssertions.Equal("Book", font.Weight, null);
        JavaAssertions.InstanceOf<BuiltInEncoding>(font.Encoding, null);
        JavaAssertions.Equal(5959, font.ASCIISegment.Length, null);
        JavaAssertions.Equal(1056090, font.BinarySegment.Length, null);
        JavaAssertions.Equal(3399, font.CharStringsDict.Count, null);
    }

    internal virtual void TestEmpty() {
        JavaAssertions.Throws<IOException>(() => Type1Font.CreateWithPFB(new byte[0]), null);
    }

    internal virtual void TestNegativeRecordSize() {
        var crashInput = new byte[] {
            (byte)0x80,
            (byte)1,
            (byte)1,
            (byte)0,
            (byte)0,
            (byte)0xFF,
            (byte)0xFF,
            (byte)0xFF,
            (byte)0xFF,
            (byte)0xFF,
            (byte)0xFF,
            (byte)0xFF,
            (byte)39,
            (byte)5,
            (byte)0xF8,
            (byte)0xFF,
            (byte)0xD2,
            (byte)64,
        };
        JavaAssertions.Throws<IOException>(() => new PfbParser(crashInput), null);
    }

    [Xunit.Fact]
    public void __Upstream_0943152091_3f578c7f862f2c60() {
        try {
            TestEmpty();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1243404857_2dda0afbc33b6741() {
        try {
            TestNegativeRecordSize();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725013306_d2be8d82c59e8ac4() {
        try {
            TestPfb();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3808940567_2f1f03db27154302() {
        try {
            TestPfbPDFBox5713();
        } finally { }
    }
}
