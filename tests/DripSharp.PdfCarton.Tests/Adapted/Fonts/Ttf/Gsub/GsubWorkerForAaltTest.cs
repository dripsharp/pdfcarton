// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GsubWorkerForAaltTest {
    internal virtual void TestFoglihtenNo07() {
        ICmapLookup cmapLookup;
        IGsubWorker gsubWorkerForAlt;
        using (TrueTypeFont ttf = new OTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "src/test/resources/otf/FoglihtenNo07.otf")
            )
        )) {
            cmapLookup = ttf.UnicodeCmapLookup;
            gsubWorkerForAlt = new GsubWorkerForAalt(ttf.GsubData);
        }
        JavaAssertions.Equal(
            JavaCompat.AsList(1139, 1562, 1477),
            gsubWorkerForAlt.ApplyTransforms(GetGlyphIds("Abc", cmapLookup)),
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
    public void __Upstream_4107968550_cd26e3f76985e407() {
        try {
            TestFoglihtenNo07();
        } finally { }
    }
}
