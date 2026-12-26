// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CharStringCommandTest {
    internal virtual void TestKey() {
        JavaAssertions.Equal(
            CharStringCommand.Key.ValueOfKey(1),
            CharStringCommand.Key.Hstem,
            null
        );
        JavaAssertions.Equal(
            CharStringCommand.Key.ValueOfKey(12),
            CharStringCommand.Key.Escape,
            null
        );
        JavaAssertions.Equal(
            CharStringCommand.Key.ValueOfKey(12, 0),
            CharStringCommand.Key.Dotsection,
            null
        );
        JavaAssertions.Equal(
            CharStringCommand.Key.ValueOfKey(12, 3),
            CharStringCommand.Key.And,
            null
        );
        JavaAssertions.Equal(
            CharStringCommand.Key.ValueOfKey(13),
            CharStringCommand.Key.Hsbw,
            null
        );
    }

    internal virtual void TestCharStringCommand() {
        var charStringCommand1 = CharStringCommand.GetInstance(1);
        JavaAssertions.Equal(Type1KeyWord.Hstem, charStringCommand1.Type1KeyWord, null);
        JavaAssertions.Equal(Type2KeyWord.Hstem, charStringCommand1.Type2KeyWord, null);
        JavaAssertions.Equal("HSTEM|", charStringCommand1.ToString(), null);
        var charStringCommand12_0 = CharStringCommand.GetInstance(12, 0);
        JavaAssertions.Equal(Type1KeyWord.Dotsection, charStringCommand12_0.Type1KeyWord, null);
        JavaAssertions.Null(charStringCommand12_0.Type2KeyWord, null);
        JavaAssertions.Equal("DOTSECTION|", charStringCommand12_0.ToString(), null);
        var values12_3 = new int[] { 12, 3 };
        var charStringCommand12_3 = CharStringCommand.GetInstance(values12_3);
        JavaAssertions.Null(charStringCommand12_3.Type1KeyWord, null);
        JavaAssertions.Equal(Type2KeyWord.And, charStringCommand12_3.Type2KeyWord, null);
        JavaAssertions.Equal("AND|", charStringCommand12_3.ToString(), null);
    }

    internal virtual void TestUnknownCharStringCommand() {
        var charStringCommandUnknown = CharStringCommand.GetInstance(99);
        JavaAssertions.Equal("unknown command|", charStringCommandUnknown.ToString(), null);
    }

    [Xunit.Fact]
    public void __Upstream_3694902226_c978f53db34a75af() {
        try {
            TestCharStringCommand();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725008493_c5dff1c37c4f0119() {
        try {
            TestKey();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1982205388_6b55f81aa3fd295d() {
        try {
            TestUnknownCharStringCommand();
        } finally { }
    }
}
