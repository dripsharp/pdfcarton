// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForDfltTest {
    const string JOSEFIN_SANS_TTF = "src/test/resources/ttf/JosefinSans-Italic.ttf";

    static ICmapLookup cmapLookup = null;

    static IGsubWorker gsubWorkerForDflt = null;

    internal static void Init() {
        using (var ttf = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(Support.TestPath("fontbox", JOSEFIN_SANS_TTF))
        )) {
            cmapLookup = ttf.UnicodeCmapLookup;
            gsubWorkerForDflt = new GsubWorkerFactory().GetGsubWorker(cmapLookup, ttf.GsubData);
        }
    }

    [Fact]
    public void TestCorrectWorkerType() {
        JavaAssertions.InstanceOf<GsubWorkerForDflt>(gsubWorkerForDflt, null);
    }

    internal static IEnumerable<object[]> ProvideTransformTestCases() {
        return JavaCompat.StreamOf(
            new object[] { "code", JavaCompat.AsList(229, 293, 235, 237), "no ligature sequences" },
            new object[] { "fi", JavaCompat.ListOf(407), "fi -> ligature" },
            new object[] {
                "office",
                JavaCompat.AsList(293, 257, 407, 229, 237),
                "ffi -> f + fi-ligature",
            },
            new object[] { "ffl", JavaCompat.AsList(257, 408), "ffl -> f + fl-ligature" }
        );
    }

    [Theory]
    [MemberData(nameof(TestApplyTransformsData))]
    public void TestApplyTransforms(string input, IList<int> expectedGlyphs, string _) {
        var result =
            gsubWorkerForDflt.ApplyTransforms(GetGlyphIds(Support.TestPath("fontbox", input)));
        JavaAssertions.Equal(expectedGlyphs, result, null);
    }

    [Fact]
    public void TestApplyTransforms_immutableResult() {
        var result = gsubWorkerForDflt.ApplyTransforms(GetGlyphIds("abc"));
        JavaAssertions.Throws<NotSupportedException>(() => JavaCompat.Add(result, 999), null);
        JavaAssertions.Throws<NotSupportedException>(() => JavaCompat.ListRemove(result, 0), null);
    }

    static IList<int> GetGlyphIds(string word) {
        IList<int> originalGlyphIds = new List<int>();
        foreach (var unicodeChar in word.ToCharArray()) {
            var glyphId = cmapLookup.GetGlyphId((int)unicodeChar);
            JavaAssertions.True(glyphId > 0, null);
            originalGlyphIds.Add(glyphId);
        }
        return originalGlyphIds;
    }

    public static IEnumerable<object[]> TestApplyTransformsData() {
        foreach (var value in ProvideTransformTestCases()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IList<int>>(row[1]),
                Support.TheoryArgument<string>(row[2]),
            };
        }
    }

    static GsubWorkerForDfltTest() {
        Init();
    }
}
