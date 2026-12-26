// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class CompoundCharacterTokenizerTest {
    internal virtual void TestTokenize_happyPath_2() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(
                JavaCompat.AsList(new string[] { "_84_93_", "_104_82_", "_104_87_" })
            )
        );
        string text = "_84_112_93_104_82_61_96_102_93_104_87_110_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(
            JavaCompat.AsList("_84_112_93", "_104_82_", "_61_96_102_93", "_104_87_", "_110_"),
            tokens,
            null
        );
    }

    internal virtual void TestTokenize_happyPath_3() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList(new string[] { "_67_112_96_", "_74_112_76_" }))
        );
        string text = "_67_112_96_103_93_108_93_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(JavaCompat.AsList("_67_112_96_", "_103_93_108_93_"), tokens, null);
    }

    internal virtual void TestTokenize_happyPath_4() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList(new string[] { "_67_112_96_", "_74_112_76_" }))
        );
        string text = "_94_67_112_96_112_91_103_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(JavaCompat.AsList("_94", "_67_112_96_", "_112_91_103_"), tokens, null);
    }

    internal virtual void TestTokenize_happyPath_5() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList(new string[] { "_67_112_", "_76_112_" }))
        );
        string text = "_94_167_112_91_103_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(JavaCompat.AsList("_94_167_112_91_103_"), tokens, null);
    }

    internal virtual void TestTokenize_happyPath_6() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList("_100_", "_101_", "_102_", "_103_", "_104_"))
        );
        string text = "_100_101_102_103_104_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(
            JavaCompat.AsList("_100_", "_101_", "_102_", "_103_", "_104_"),
            tokens,
            null
        );
    }

    internal virtual void TestTokenize_happyPath_7() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList("_100_101_", "_102_", "_103_104_"))
        );
        string text = "_100_101_102_103_104_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(JavaCompat.AsList("_100_101_", "_102_", "_103_104_"), tokens, null);
    }

    internal virtual void TestTokenize_happyPath_8() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList("_100_101_102_", "_101_102_", "_103_104_"))
        );
        string text = "_100_101_102_103_104_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(JavaCompat.AsList("_100_101_102_", "_103_104_"), tokens, null);
    }

    internal virtual void TestTokenize_happyPath_9() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList("_101_102_", "_101_102_"))
        );
        string text = "_100_101_102_103_104_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(JavaCompat.AsList("_100", "_101_102_", "_103_104_"), tokens, null);
    }

    internal virtual void TestTokenize_happyPath_10() {
        var tokenizer = new CompoundCharacterTokenizer(
            new HashSet<string>(JavaCompat.AsList("_201_", "_202_"))
        );
        string text = "_100_101_102_103_104_";
        var tokens = tokenizer.Tokenize(Support.TestPath("fontbox", text));
        JavaAssertions.Equal(JavaCompat.ListOf("_100_101_102_103_104_"), tokens, null);
    }

    [Xunit.Fact]
    public void __Upstream_1717786891_2f1e91976ecd201e() {
        try {
            TestTokenize_happyPath_10();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717126_27ac9f8985ca6bb1() {
        try {
            TestTokenize_happyPath_2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717127_56ae22523a47305d() {
        try {
            TestTokenize_happyPath_3();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717128_7d73c939f9033ea9() {
        try {
            TestTokenize_happyPath_4();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717129_e89bc6a04e7cecda() {
        try {
            TestTokenize_happyPath_5();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717130_bfc9734298d1ae8a() {
        try {
            TestTokenize_happyPath_6();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717131_fae1dfe96df1d1a5() {
        try {
            TestTokenize_happyPath_7();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717132_1bb50cdaac12626c() {
        try {
            TestTokenize_happyPath_8();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2410717133_900bf68791ce2320() {
        try {
            TestTokenize_happyPath_9();
        } finally { }
    }
}
