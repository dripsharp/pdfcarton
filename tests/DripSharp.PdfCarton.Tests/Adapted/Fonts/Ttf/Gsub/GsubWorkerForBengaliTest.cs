// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForBengaliTest {
    const string LOHIT_BENGALI_TTF = "src/test/resources/ttf/Lohit-Bengali.ttf";

    ICmapLookup cmapLookup = null;

    IGsubWorker gsubWorkerForBengali = null;

    internal virtual void Init() {
        using (var ttf = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(Support.TestPath("fontbox", LOHIT_BENGALI_TTF))
        )) {
            this.cmapLookup = ttf.UnicodeCmapLookup;
            this.gsubWorkerForBengali =
                new GsubWorkerFactory().GetGsubWorker(this.cmapLookup, ttf.GsubData);
        }
    }

    internal virtual void TestApplyTransforms_simple_hosshoi_kar() {
        var glyphsAfterGsub = JavaCompat.AsList(56, 102, 91);
        var result = this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u0986\u09AE\u09BF"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_ja_phala() {
        var glyphsAfterGsub = JavaCompat.AsList(89, 156, 101, 97);
        var result = this.gsubWorkerForBengali.ApplyTransforms(
            GetGlyphIds("\u09AC\u09CD\u09AF\u09BE\u09B8")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_e_kar() {
        var glyphsAfterGsub = JavaCompat.AsList(438, 89, 94, 101);
        var result =
            this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u09AC\u09C7\u09B2\u09BE"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_o_kar() {
        var glyphsAfterGsub = JavaCompat.AsList(108, 89, 101, 97);
        var result = this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u09AC\u09CB\u09B8"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_o_kar_repeated_1_not_working_yet() {
        var glyphsAfterGsub = JavaCompat.AsList(108, 96, 101, 108, 94, 101);
        var result =
            this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u09B7\u09CB\u09B2\u09CB"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_o_kar_repeated_2_not_working_yet() {
        var glyphsAfterGsub = JavaCompat.AsList(108, 73, 101, 108, 77, 101);
        var result =
            this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u099B\u09CB\u099F\u09CB"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_ou_kar() {
        var glyphsAfterGsub = JavaCompat.AsList(108, 91, 114, 94);
        var result = this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u09AE\u09CC\u09B2"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_oi_kar() {
        var glyphsAfterGsub = JavaCompat.AsList(439, 89, 93);
        var result = this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u09AC\u09C8\u09B0"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_kha_e_murddhana_swa_e_khiwa() {
        var glyphsAfterGsub = JavaCompat.AsList(167, 103, 438, 93, 93);
        var result = this.gsubWorkerForBengali.ApplyTransforms(
            GetGlyphIds("\u0995\u09CD\u09B7\u09C0\u09B0\u09C7\u09B0")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_ra_phala() {
        var glyphsAfterGsub = JavaCompat.AsList(274, 82);
        var result = this.gsubWorkerForBengali.ApplyTransforms(
            GetGlyphIds("\u09A6\u09CD\u09B0\u09C1\u09A4")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_ref() {
        var glyphsAfterGsub = JavaCompat.AsList(85, 104, 440, 82);
        var result = this.gsubWorkerForBengali.ApplyTransforms(
            GetGlyphIds("\u09A7\u09C1\u09B0\u09CD\u09A4")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_ra_e_hosshu() {
        var glyphsAfterGsub = JavaCompat.AsList(352, 108, 87, 101);
        var result =
            this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u09B0\u09C1\u09AA\u09CB"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_la_e_la_e() {
        var glyphsAfterGsub = JavaCompat.AsList(67, 108, 369, 101, 94);
        var result = this.gsubWorkerForBengali.ApplyTransforms(
            GetGlyphIds("\u0995\u09B2\u09CD\u09B2\u09CB\u09B2")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_khanda_ta() {
        var glyphsAfterGsub = JavaCompat.AsList(98, 78, 101, 113);
        var result =
            this.gsubWorkerForBengali.ApplyTransforms(GetGlyphIds("\u09B9\u09A0\u09BE\u09CE"));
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

    [Xunit.Fact]
    public void __Upstream_0649092454_d256a0754f016b63() {
        Init();
        try {
            TestApplyTransforms_e_kar();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2739756722_9bc1a4d91f6d5d38() {
        Init();
        try {
            TestApplyTransforms_ja_phala();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3386201920_b64d24400a94924e() {
        Init();
        try {
            TestApplyTransforms_kha_e_murddhana_swa_e_khiwa();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2549438921_cf0af7951ce94674() {
        Init();
        try {
            TestApplyTransforms_khanda_ta();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3685222947_a217bce05f7959c9() {
        Init();
        try {
            TestApplyTransforms_la_e_la_e();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0658327664_2cc46deab84fbfdf() {
        Init();
        try {
            TestApplyTransforms_o_kar();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3237175315_7bbb73e0d3330b8a() {
        Init();
        try {
            TestApplyTransforms_oi_kar();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3248257567_763348686d7f0c05() {
        Init();
        try {
            TestApplyTransforms_ou_kar();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0153451906_061392c7fef8e0ea() {
        Init();
        try {
            TestApplyTransforms_ra_e_hosshu();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3797337514_7deef6786dbeacfb() {
        Init();
        try {
            TestApplyTransforms_ra_phala();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1435323383_eb809bff362214be() {
        Init();
        try {
            TestApplyTransforms_ref();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1300262375_a1571056b53f2888() {
        Init();
        try {
            TestApplyTransforms_simple_hosshoi_kar();
        } finally { }
    }
}
