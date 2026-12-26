// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForDevanagariTest {
    const string LOHIT_DEVANAGARI_TTF = "src/test/resources/ttf/Lohit-Devanagari.ttf";

    ICmapLookup cmapLookup = null;

    IGsubWorker gsubWorkerForDevanagari = null;

    internal virtual void Init() {
        using (var ttf = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(Support.TestPath("fontbox", LOHIT_DEVANAGARI_TTF))
        )) {
            this.cmapLookup = ttf.UnicodeCmapLookup;
            this.gsubWorkerForDevanagari =
                new GsubWorkerFactory().GetGsubWorker(this.cmapLookup, ttf.GsubData);
        }
    }

    internal virtual void TestApplyTransforms_locl() {
        var glyphsAfterGsub = JavaCompat.AsList(642);
        var result =
            this.gsubWorkerForDevanagari.ApplyTransforms(GetGlyphIds("\u092A\u094D\u0924"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_nukt() {
        var glyphsAfterGsub = JavaCompat.AsList(400, 396, 393);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u092F\u093C\u091C\u093C\u0915\u093C")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_akhn() {
        var glyphsAfterGsub = JavaCompat.AsList(520, 521);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0915\u094D\u0937\u091C\u094D\u091E")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_rphf() {
        var glyphsAfterGsub = JavaCompat.AsList(513);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(GetGlyphIds("\u0930\u094D"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_rkrf() {
        var glyphsAfterGsub = JavaCompat.AsList(588, 597, 595, 602);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0915\u094D\u0930\u092C\u094D\u0930\u092A\u094D\u0930\u0939\u094D\u0930")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_blwf() {
        var glyphsAfterGsub = JavaCompat.AsList(602, 336, 516);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0939\u094D\u0930\u091F\u094D\u0930")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_half() {
        var glyphsAfterGsub = JavaCompat.AsList(558, 557, 546, 537);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0939\u094D\u0938\u094D\u092D\u094D\u0924\u094D")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_vatu() {
        var glyphsAfterGsub = JavaCompat.AsList(517, 593, 601, 665);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0936\u094D\u0930\u0924\u094D\u0930\u0938\u094D\u0930\u0918\u094D\u0930")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_cjct() {
        var glyphsAfterGsub = JavaCompat.AsList(638, 688, 636, 640, 639);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds(
                "\u0926\u094D\u092E\u0926\u094D\u0927\u094D\u0930\u094D\u092F\u092C\u094D\u0926\u0926\u094D\u0935\u0926\u094D\u092F"
            )
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_pres() {
        var glyphsAfterGsub = JavaCompat.AsList(603, 605, 617, 652);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0936\u0943\u0915\u094D\u0924\u091C\u094D\u091C\u0939\u094D\u0923")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_abvs() {
        var glyphsAfterGsub = JavaCompat.AsList(353, 512, 353, 675, 353, 673);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0930\u094D\u0930\u0948\u0902\u0930\u094C\u0902\u0930\u094D\u0930\u094B")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_blws() {
        var glyphsAfterGsub = JavaCompat.AsList(660, 663, 336, 584, 336, 583);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0926\u0943\u0939\u0943\u091F\u094D\u0930\u0942\u091F\u094D\u0930\u0941")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_psts() {
        var glyphsAfterGsub = JavaCompat.AsList(326, 704, 326, 582, 661, 662);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(
            GetGlyphIds("\u0915\u093F\u0902\u0930\u094D\u0915\u0940\u0902\u0930\u0941\u0930\u0942")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_haln() {
        var glyphsAfterGsub = JavaCompat.AsList(539);
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(GetGlyphIds("\u0926\u094D"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_calt() {
        var glyphsAfterGsub = JavaCompat.AsList<int>();
        var result = this.gsubWorkerForDevanagari.ApplyTransforms(GetGlyphIds(""));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    IList<int> GetGlyphIds(string word) {
        IList<int> originalGlyphIds = new List<int>();
        foreach (var unicodeChar in word.ToCharArray()) {
            var glyphId = this.cmapLookup.GetGlyphId((int)unicodeChar);
            JavaAssertions.True(glyphId > 0, null);
            originalGlyphIds.Add(glyphId);
        }
        return originalGlyphIds;
    }

    [Xunit.Fact(Skip = "Upstream @Disabled/@Ignore has no reason.")]
    public void __Upstream_1544843194_ec25d622854edb48() {
        Init();
        try {
            TestApplyTransforms_abvs();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1544851404_7e73d486cdc6f8a8() {
        Init();
        try {
            TestApplyTransforms_akhn();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1544882613_1becb41180891b64() {
        Init();
        try {
            TestApplyTransforms_blwf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1544882626_83ada7058615ebcb() {
        Init();
        try {
            TestApplyTransforms_blws();
        } finally { }
    }

    [Xunit.Fact(Skip = "Upstream @Disabled/@Ignore has no reason.")]
    public void __Upstream_1544909876_b5013940d030d0f5() {
        Init();
        try {
            TestApplyTransforms_cjct();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545050447_fee75e70508a25b8() {
        Init();
        try {
            TestApplyTransforms_half();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545050455_9b7f0f246d5b3946() {
        Init();
        try {
            TestApplyTransforms_haln();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545182792_d4305306f531ac5d() {
        Init();
        try {
            TestApplyTransforms_locl();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545248396_93b5bb2b1a5fe141() {
        Init();
        try {
            TestApplyTransforms_nukt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545304908_ebdabf6fdce107b5() {
        Init();
        try {
            TestApplyTransforms_pres();
        } finally { }
    }

    [Xunit.Fact(Skip = "Upstream @Disabled/@Ignore has no reason.")]
    public void __Upstream_1545306334_80e916630aa2b45a() {
        Init();
        try {
            TestApplyTransforms_psts();
        } finally { }
    }

    [Xunit.Fact(Skip = "Upstream @Disabled/@Ignore has no reason.")]
    public void __Upstream_1545358153_95f6289b20e8bbc8() {
        Init();
        try {
            TestApplyTransforms_rkrf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545362648_b5fb160c7c4c1095() {
        Init();
        try {
            TestApplyTransforms_rphf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545467784_1820af65dfc86761() {
        Init();
        try {
            TestApplyTransforms_vatu();
        } finally { }
    }
}
