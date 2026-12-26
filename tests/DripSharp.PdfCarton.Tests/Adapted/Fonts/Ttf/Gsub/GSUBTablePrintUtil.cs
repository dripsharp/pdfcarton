// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GSUBTablePrintUtil {
    public virtual void PrintCharacterToGlyph(IGsubData gsubData, ICmapLookup cmap) {
        Support.ErrorStream.WriteLine(
            Support.TestPath(
                "fontbox",
                "Format:\n<Serial no.>.) <Space separated characters to be replaced> : RawUnicode: [<Space separated unicode representation of each character to be replaced in hexadecimal>] : <The compound character> : <The GlyphId with which these characters are replaced>"
            )
        );
        IDictionary<int, IList<int>> rawGSubTableData = JavaCompat.NewJavaDictionary<int, IList<int>>();
        foreach (var featureName in gsubData.SupportedFeatures) {
            var scriptFeature = gsubData.GetFeature(Support.TestPath("fontbox", featureName));
            foreach (var glyphsToBeReplaced in scriptFeature.AllGlyphIdsForSubstitution) {
                rawGSubTableData[scriptFeature.GetReplacementForGlyphs(glyphsToBeReplaced).Value] =
                    glyphsToBeReplaced;
            }
        }
        foreach (var featureName in gsubData.SupportedFeatures) {
            JavaCompat.@out.WriteLine(
                Support.TestPath(
                    "fontbox",
                    $"******************      {featureName}      ******************"
                )
            );
            var scriptFeature = gsubData.GetFeature(Support.TestPath("fontbox", featureName));
            int index = 0;
            foreach (var glyphsToBeReplaced in scriptFeature.AllGlyphIdsForSubstitution) {
                var unicodeText = GetUnicodeString(rawGSubTableData, cmap, glyphsToBeReplaced);
                JavaCompat.@out.WriteLine(
                    Support.TestPath(
                        "fontbox",
                        $"{++index}.) {GetExplainedUnicodeText(Support.TestPath("fontbox",
          unicodeText))} : {JavaCompat.StringValueOf(scriptFeature.GetReplacementForGlyphs(glyphsToBeReplaced))}"
                    )
                );
            }
        }
    }

    string GetUnicodeChar(
        IDictionary<int, IList<int>> rawGSubTableData,
        ICmapLookup cmap,
        int? glyphId
    ) {
        var keyChars = cmap.GetCharCodes(glyphId.Value);
        if (keyChars == null) {
            var constituentGlyphs = JavaCompat.MapGet(rawGSubTableData, glyphId);
            if (constituentGlyphs == null || constituentGlyphs.Count == 0) {
                var message =
                    $"lookup for the glyphId: {JavaCompat.StringValueOf(glyphId)} failed, as no corresponding Unicode char found mapped to it";
                throw new InvalidOperationException(Support.TestPath("fontbox", message));
            } else {
                return GetUnicodeString(rawGSubTableData, cmap, constituentGlyphs);
            }
        } else {
            var sb = new StringBuilder();
            foreach (var unicodeChar in keyChars) {
                sb.Append((char)unicodeChar);
            }
            return sb.ToString();
        }
    }

    string GetUnicodeString(
        IDictionary<int, IList<int>> rawGSubTableData,
        ICmapLookup cmap,
        IList<int> glyphIDs
    ) {
        var sb = new StringBuilder();
        foreach (var glyphId in glyphIDs) {
            sb.Append(
                Support.TestPath("fontbox", GetUnicodeChar(rawGSubTableData, cmap, (int?)glyphId))
            );
        }
        return sb.ToString();
    }

    string GetExplainedUnicodeText(string unicodeText) {
        var sb = new StringBuilder();
        foreach (var unicode in unicodeText.ToCharArray()) {
            sb.Append(unicode).Append(" ");
        }
        sb.Append(Support.TestPath("fontbox", ":"));
        sb.Append(Support.TestPath("fontbox", " RawUnicode: ["));
        foreach (var unicode in unicodeText.ToCharArray()) {
            sb.Append(Support.TestPath("fontbox", "\\u0"))
                .Append(Support.TestPath("fontbox", JavaCompat.ToHexString((int)unicode).ToUpper()))
                .Append(" ");
        }
        sb.Append(Support.TestPath("fontbox", "] : "));
        sb.Append(Support.TestPath("fontbox", unicodeText));
        return sb.ToString();
    }
}
