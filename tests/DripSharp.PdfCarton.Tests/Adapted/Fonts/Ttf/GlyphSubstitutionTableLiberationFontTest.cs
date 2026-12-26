// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyphSubstitutionTableLiberationFontTest {
    OpenTypeFont font = null;

    internal virtual void SetUp() {
        var otfParser = new OTFParser();
        string fontPath = "src/test/resources/ttf/LiberationSans-Regular.ttf";
        using (IRandomAccessRead fontFile =
            new RandomAccessReadBufferedFile(Support.TestPath("fontbox", fontPath))
        ) {
            this.font = otfParser.Parse(fontFile);
        }
    }

    internal virtual void TearDown() {
        this.font.Dispose();
    }

    internal virtual void GetGsubDataDefault() {
        var gsubData = this.font.GsubData;
        JavaAssertions.Equal("latn", gsubData.ActiveScriptName, null);
    }

    internal virtual void GetGsubDataForUnsupportedScriptTag() {
        var gsub = this.font.Gsub;
        var gsubData = gsub.GetGsubData("<some_non_existent_script_tag>");
        JavaAssertions.Null(gsubData, null);
    }

    internal virtual void TestGetGsubDataForCyrillic() {
        var gsub = this.font.Gsub;
        string cyrillicScriptTag = "cyrl";
        var expectedFeatures = JavaCompat.AsList("subs", "sups");
        var cyrillicGsubData = gsub.GetGsubData(Support.TestPath("fontbox", cyrillicScriptTag));
        JavaAssertions.NotNull(cyrillicGsubData, null);
        JavaAssertions.Equal(cyrillicScriptTag, cyrillicGsubData.ActiveScriptName, null);
        JavaAssertions.Equal(
            new HashSet<string>(expectedFeatures),
            cyrillicGsubData.SupportedFeatures,
            null
        );
    }

    internal virtual void GetSupportedScriptTags() {
        var gsub = this.font.Gsub;
        var expectedSet = JavaCompat.AsList("DFLT", "bopo", "copt", "cyrl", "grek", "hebr", "latn");
        var supportedScriptTags = gsub.SupportedScriptTags;
        JavaAssertions.Equal(new HashSet<string>(expectedSet), supportedScriptTags, null);
    }

    internal virtual void CheckGsubDataLoadingForAllSupportedScripts(string scriptTag) {
        var gsub = this.font.Gsub;
        var gsubData = gsub.GetGsubData(Support.TestPath("fontbox", scriptTag));
        JavaAssertions.NotNull(gsubData, null);
        JavaAssertions.NotSame(GsubDataStatics.NoDataFound, gsubData, null);
        JavaAssertions.Equal(Language.Unspecified, gsubData.Language, null);
        JavaAssertions.Equal(scriptTag, gsubData.ActiveScriptName, null);
    }

    [Xunit.Theory(DisplayName = "GSUB data is loaded for all scripts supported by the font")]
    [Xunit.InlineData("DFLT")]
    [Xunit.InlineData("bopo")]
    [Xunit.InlineData("copt")]
    [Xunit.InlineData("cyrl")]
    [Xunit.InlineData("grek")]
    [Xunit.InlineData("hebr")]
    [Xunit.InlineData("latn")]
    public void __Upstream_3262928867_4de03b1268950364(string scriptTag) {
        SetUp();
        try {
            CheckGsubDataLoadingForAllSupportedScripts(scriptTag);
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact(DisplayName = "getGsubData() with no args yields latn")]
    public void __Upstream_1566736072_3b6da8dabca59896() {
        SetUp();
        try {
            GetGsubDataDefault();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact(DisplayName = "getGsubData() for an unsupported script yields null")]
    public void __Upstream_4003505418_c3d6fc7d48362ae7() {
        SetUp();
        try {
            GetGsubDataForUnsupportedScriptTag();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact(DisplayName = "All the script tags are loaded from GSUB as is")]
    public void __Upstream_0568207260_017d79994e35c026() {
        SetUp();
        try {
            GetSupportedScriptTags();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact(DisplayName = "getGsubData() for 'cyrl' tag yields GSUB features of Cyrillic script")]
    public void __Upstream_0802860393_7883940a733cfe64() {
        SetUp();
        try {
            TestGetGsubDataForCyrillic();
        } finally {
            TearDown();
        }
    }
}
