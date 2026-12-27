// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyfCompositeDescriptTest {
    [Fact(DisplayName = "getComponents() method returns read-only list of all glyph components")]
    public void GetComponentsView() {
        var otfParser = new OTFParser();
        string fontPath = "src/test/resources/ttf/LiberationSans-Regular.ttf";
        OpenTypeFont font;
        using (IRandomAccessRead fontFile =
            new RandomAccessReadBufferedFile(Support.TestPath("fontbox", fontPath))
        ) {
            font = otfParser.Parse(fontFile);
        }
        var glyphTable = font.Glyph;
        var aacuteGlyph = glyphTable.GetGlyph(131);
        var glyphDescription = aacuteGlyph.Description;
        JavaAssertions.True(glyphDescription.IsComposite, null);
        var compositeGlyphDescription = (GlyfCompositeDescript)glyphDescription;
        var componentsView = compositeGlyphDescription.Components;
        JavaAssertions.Equal(2, componentsView.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.ListRemove(componentsView, 0),
            null
        );
    }
}
