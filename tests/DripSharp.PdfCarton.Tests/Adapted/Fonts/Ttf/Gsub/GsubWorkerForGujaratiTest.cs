// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForGujaratiTest {
    const string LOHIT_GUJARATI_TTF = "src/test/resources/ttf/Lohit-Gujarati.ttf";

    ICmapLookup cmapLookup = null;

    IGsubWorker gsubWorkerForGujarati = null;

    internal virtual void Init() {
        using (var ttf = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(Support.TestPath("fontbox", LOHIT_GUJARATI_TTF))
        )) {
            this.cmapLookup = ttf.UnicodeCmapLookup;
            this.gsubWorkerForGujarati =
                new GsubWorkerFactory().GetGsubWorker(this.cmapLookup, ttf.GsubData);
        }
    }

    internal virtual void TestApplyTransforms_akhn() {
        var glyphsAfterGsub = JavaCompat.AsList(330, 331, 304, 251);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0A95\u0ACD\u0AB7\u0A9C\u0ACD\u0A9E\u0AA4\u0ACD\u0AA4\u0AB6\u0ACD\u0AB0")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_rphf() {
        var glyphsAfterGsub = JavaCompat.AsList(98, 335);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(GetGlyphIds("\u0AB0\u0ACD\u0AB8"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_rkrf() {
        var glyphsAfterGsub = JavaCompat.AsList(242, 228, 250);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0AAA\u0ACD\u0AB0\u0A95\u0ACD\u0AB0\u0AB5\u0ACD\u0AB0")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_blwf() {
        var glyphsAfterGsub = JavaCompat.AsList(76, 332);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(GetGlyphIds("\u0A9F\u0ACD\u0AB0"));
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_half() {
        var glyphsAfterGsub = JavaCompat.AsList(205, 195, 206);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0AA4\u0ACD\u0A9A\u0ACD\u0AA5\u0ACD")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_vatu() {
        var glyphsAfterGsub = JavaCompat.AsList(237, 245, 233);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0AA4\u0ACD\u0AB0\u0AAD\u0ACD\u0AB0\u0A9C\u0ACD\u0AB0")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_cjct() {
        var glyphsAfterGsub = JavaCompat.AsList(309, 312, 305);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0AA6\u0ACD\u0AA7\u0AA6\u0ACD\u0AA8\u0AA6\u0ACD\u0AAF")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_pres() {
        var glyphsAfterGsub = JavaCompat.AsList(284, 294, 314, 315);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0A97\u0ACD\u0AA8\u0A9F\u0ACD\u0A9F\u0AAA\u0ACD\u0AA4\u0AB2\u0ACD\u0AB2")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_abvs() {
        var glyphsAfterGsub = JavaCompat.AsList(92, 255, 92, 258, 91, 102, 336);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0AB0\u0AC7\u0A82\u0AB0\u0AC8\u0A82\u0AB0\u0ACD\u0AAF\u0ABE\u0A82")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_blws() {
        var glyphsAfterGsub = JavaCompat.AsList(278, 76, 333, 337, 276);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0AB9\u0AC3\u0A9F\u0ACD\u0AB0\u0AC1\u0AA3\u0AC1\u0AB0\u0AC1")
        );
        JavaAssertions.Equal(glyphsAfterGsub, result, null);
    }

    internal virtual void TestApplyTransforms_psts() {
        var glyphsAfterGsub = JavaCompat.AsList(280, 273, 92, 261);
        var result = this.gsubWorkerForGujarati.ApplyTransforms(
            GetGlyphIds("\u0A9C\u0AC0\u0A88\u0A82\u0AB0\u0AC0\u0A82")
        );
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
    public void __Upstream_1544843194_64cf09de49397b6c() {
        Init();
        try {
            TestApplyTransforms_abvs();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1544851404_970628c2c5698357() {
        Init();
        try {
            TestApplyTransforms_akhn();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1544882613_3e2101edf90d38e4() {
        Init();
        try {
            TestApplyTransforms_blwf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1544882626_1718259dcbf97583() {
        Init();
        try {
            TestApplyTransforms_blws();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1544909876_333ff5132449025d() {
        Init();
        try {
            TestApplyTransforms_cjct();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545050447_3d1a72aded422797() {
        Init();
        try {
            TestApplyTransforms_half();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545304908_b64494f99af68a89() {
        Init();
        try {
            TestApplyTransforms_pres();
        } finally { }
    }

    [Xunit.Fact(Skip = "Upstream @Disabled/@Ignore has no reason.")]
    public void __Upstream_1545306334_50f98026bc6ca84e() {
        Init();
        try {
            TestApplyTransforms_psts();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545358153_837c10fbf00bf1b0() {
        Init();
        try {
            TestApplyTransforms_rkrf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545362648_7191efd2b013d7c1() {
        Init();
        try {
            TestApplyTransforms_rphf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1545467784_8c7009994332b318() {
        Init();
        try {
            TestApplyTransforms_vatu();
        } finally { }
    }
}
