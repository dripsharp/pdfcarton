// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForLatinTest {
    internal virtual void TestApplyLigaturesCalibri() {
        var file = Support.TestFile(Support.TestPath("fontbox", "c:/windows/fonts/calibri.ttf"));
        JavaAssertions.AssumeTrue(JavaCompat.FileExists(file), "calibri ligature test skipped");
        ICmapLookup cmapLookup;
        IGsubWorker gsubWorkerForLatin;
        using (var ttf = new TTFParser().Parse(new RandomAccessReadBufferedFile(file))) {
            cmapLookup = ttf.UnicodeCmapLookup;
            gsubWorkerForLatin = new GsubWorkerFactory().GetGsubWorker(cmapLookup, ttf.GsubData);
        }
        JavaAssertions.Equal(
            JavaCompat.AsList(286, 299, 286, 272, 415, 448, 286),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("effective", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(258, 427, 410, 437, 282, 286),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("attitude", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(258, 312, 367, 349, 258, 410, 286),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("affiliate", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(302, 367, 373),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("film", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(327, 381, 258, 410),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("float", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(393, 367, 258, 414, 381, 396, 373),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("platform", cmapLookup)),
            null
        );
    }

    internal virtual void TestApplyLigaturesFoglihtenNo07() {
        ICmapLookup cmapLookup;
        IGsubWorker gsubWorkerForLatin;
        using (TrueTypeFont ttf = new OTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "src/test/resources/otf/FoglihtenNo07.otf")
            )
        )) {
            cmapLookup = ttf.UnicodeCmapLookup;
            gsubWorkerForLatin = new GsubWorkerFactory().GetGsubWorker(cmapLookup, ttf.GsubData);
        }
        JavaAssertions.Equal(
            JavaCompat.AsList(66, 1590, 645, 70),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("affine", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(538, 633, 85, 86, 69, 70),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("attitude", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(66, 1590, 525, 74, 683),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("affiliate", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(542, 1, 1591, 498),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("The film", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(542, 1, 45, 703, 85),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("The Last", cmapLookup)),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.AsList(81, 77, 538, 71, 80, 83, 78),
            gsubWorkerForLatin.ApplyTransforms(GetGlyphIds("platform", cmapLookup)),
            null
        );
    }

    IList<int> GetGlyphIds(string word, ICmapLookup cmapLookup) {
        IList<int> originalGlyphIds = new List<int>();
        foreach (var unicodeChar in word.ToCharArray()) {
            var glyphId = cmapLookup.GetGlyphId((int)unicodeChar);
            JavaAssertions.True(glyphId > 0, null);
            originalGlyphIds.Add(glyphId);
        }
        return originalGlyphIds;
    }

    [Xunit.Fact]
    public void __Upstream_3193805074_548fe841cdf062f3() {
        try {
            TestApplyLigaturesCalibri();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0962623436_ebe5899e8edb1712() {
        try {
            TestApplyLigaturesFoglihtenNo07();
        } finally { }
    }
}
