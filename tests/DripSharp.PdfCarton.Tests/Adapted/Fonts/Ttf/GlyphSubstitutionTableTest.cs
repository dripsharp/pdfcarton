// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyphSubstitutionTableTest {
    internal const int DATA_POSITION_FOR_GSUB_TABLE = 120544;

    static readonly ICollection<string> EXPECTED_FEATURE_NAMES = JavaCompat.AsList(
        "abvs",
        "akhn",
        "blwf",
        "blws",
        "half",
        "haln",
        "init",
        "nukt",
        "pres",
        "pstf",
        "rphf",
        "vatu"
    );

    internal virtual void TestGetGsubData() {
        using (var @is = Support.ResourceStream(
            typeof(GSUBTableDebugger),
            Support.TestPath("fontbox", "/ttf/Lohit-Bengali.ttf")
        ))
        using (var rarb = new RandomAccessReadBuffer(@is))
        using (var rarbds = new RandomAccessReadDataStream(rarb)) {
            rarbds.Seek(DATA_POSITION_FOR_GSUB_TABLE);
            var testClass = new GlyphSubstitutionTable();
            testClass.Read((TrueTypeFont)null, rarbds);
            var gsubData = testClass.GsubData;
            JavaAssertions.NotNull(gsubData, null);
            JavaAssertions.NotEqual(GsubDataStatics.NoDataFound, gsubData, null);
            JavaAssertions.Equal(Language.Bengali, gsubData.Language, null);
            JavaAssertions.Equal("bng2", gsubData.ActiveScriptName, null);
            JavaAssertions.Equal(
                new HashSet<string>(EXPECTED_FEATURE_NAMES),
                gsubData.SupportedFeatures,
                null
            );
            string templatePathToFile = "/gsub/lohit_bengali/bng2/%s.txt";
            foreach (var featureName in EXPECTED_FEATURE_NAMES) {
                JavaCompat.@out.WriteLine(
                    Support.TestPath("fontbox", $"******* Testing feature: {featureName}")
                );
                JavaCompat.@out.WriteLine(
                    Support.TestPath("fontbox", $"******* Testing feature: {featureName}")
                );
                var expectedGsubTableRawData = GetExpectedGsubTableRawData(
                    Support.TestPath(
                        "fontbox",
                        JavaCompat.JavaStringFormat(
                            Support.TestPath("fontbox", templatePathToFile),
                            featureName
                        )
                    )
                );
                IScriptFeature scriptFeature = new MapBackedScriptFeature(
                    Support.TestPath("fontbox", featureName),
                    expectedGsubTableRawData
                );
                JavaAssertions.Equal(
                    scriptFeature,
                    gsubData.GetFeature(Support.TestPath("fontbox", featureName)),
                    null
                );
            }
        }
    }

    IDictionary<IList<int>, int> GetExpectedGsubTableRawData(string pathToResource) {
        IDictionary<IList<int>, int> gsubData = JavaCompat.NewJavaDictionary<IList<int>, int>();
        using (var br = Support.NewInputStreamReader(
            Support.ResourceStream(
                typeof(TestTTFParser),
                Support.TestPath("fontbox", pathToResource)
            ),
            JavaStandardCharsets.USASCII
        )) {
            while (true) {
                var line = br.ReadLine();
                if (line == null) {
                    break;
                }
                if (JavaCompat.StringTrim(line).Length == 0) {
                    continue;
                }
                if (line.StartsWith("#", StringComparison.Ordinal)) {
                    continue;
                }
                var lineSplittedByKeyValue = JavaCompat.StringSplit(line, "=", 0);
                if (lineSplittedByKeyValue.Length != 2) {
                    throw new ArgumentException("invalid format");
                }
                IList<int> oldGlyphIds = new List<int>();
                foreach (var value in JavaCompat.StringSplit(lineSplittedByKeyValue[0], ",", 0)) {
                    oldGlyphIds.Add(JavaCompat.ParseInt(Support.TestPath("fontbox", value), 10));
                }
                var newGlyphId =
                    JavaCompat.ParseInt(Support.TestPath("fontbox", lineSplittedByKeyValue[1]), 10);
                gsubData[oldGlyphIds] = newGlyphId;
            }
        }
        return gsubData;
    }

    [Xunit.Fact]
    public void __Upstream_0817725767_85885688e65ce532() {
        try {
            TestGetGsubData();
        } finally { }
    }
}
