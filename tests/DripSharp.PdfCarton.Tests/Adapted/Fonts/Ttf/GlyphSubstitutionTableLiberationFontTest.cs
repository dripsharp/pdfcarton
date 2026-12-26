// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyphSubstitutionTableLiberationFontTest : System.IDisposable {
    OpenTypeFont font = null;

    public GlyphSubstitutionTableLiberationFontTest() {
        SetUp();
    }

    public void Dispose() {
        TearDown();
    }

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

    [Fact(DisplayName = "getGsubData() with no args yields latn")]
    public void GetGsubDataDefault() {
        var gsubData = this.font.GsubData;
        JavaAssertions.Equal("latn", gsubData.ActiveScriptName, null);
    }

    [Fact(DisplayName = "getGsubData() for an unsupported script yields null")]
    public void GetGsubDataForUnsupportedScriptTag() {
        var gsub = this.font.Gsub;
        var gsubData = gsub.GetGsubData("<some_non_existent_script_tag>");
        JavaAssertions.Null(gsubData, null);
    }

    [Fact(DisplayName = "getGsubData() for 'cyrl' tag yields GSUB features of Cyrillic script")]
    public void TestGetGsubDataForCyrillic() {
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

    [Fact(DisplayName = "All the script tags are loaded from GSUB as is")]
    public void GetSupportedScriptTags() {
        var gsub = this.font.Gsub;
        var expectedSet = JavaCompat.AsList("DFLT", "bopo", "copt", "cyrl", "grek", "hebr", "latn");
        var supportedScriptTags = gsub.SupportedScriptTags;
        JavaAssertions.Equal(new HashSet<string>(expectedSet), supportedScriptTags, null);
    }

    [Theory(DisplayName = "GSUB data is loaded for all scripts supported by the font")]
    [InlineData("DFLT")]
    [InlineData("bopo")]
    [InlineData("copt")]
    [InlineData("cyrl")]
    [InlineData("grek")]
    [InlineData("hebr")]
    [InlineData("latn")]
    public void CheckGsubDataLoadingForAllSupportedScripts(string scriptTag) {
        var gsub = this.font.Gsub;
        var gsubData = gsub.GetGsubData(Support.TestPath("fontbox", scriptTag));
        JavaAssertions.NotNull(gsubData, null);
        JavaAssertions.NotSame(GsubDataStatics.NoDataFound, gsubData, null);
        JavaAssertions.Equal(Language.Unspecified, gsubData.Language, null);
        JavaAssertions.Equal(scriptTag, gsubData.ActiveScriptName, null);
    }
}
