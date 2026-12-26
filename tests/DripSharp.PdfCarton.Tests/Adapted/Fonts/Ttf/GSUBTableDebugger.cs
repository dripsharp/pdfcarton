// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Gsub;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GSUBTableDebugger {
    const string LOHIT_BENGALI_FONT_FILE = "/ttf/Lohit-Bengali.ttf";

    internal virtual void PrintLohitBengaliTTF() {
        using (var is1 = Support.ResourceStream(
            typeof(GSUBTableDebugger),
            Support.TestPath("fontbox", LOHIT_BENGALI_FONT_FILE)
        ))
        using (var is2 = Support.ResourceStream(
            typeof(GSUBTableDebugger),
            Support.TestPath("fontbox", LOHIT_BENGALI_FONT_FILE)
        )) {
            var randomAccessReadBuffer = new RandomAccessReadBuffer(is1);
            var randomAccessReadBufferDataStream = new RandomAccessReadDataStream(randomAccessReadBuffer);
            randomAccessReadBufferDataStream.Seek(GlyphSubstitutionTableTest.DATA_POSITION_FOR_GSUB_TABLE);
            var glyphSubstitutionTable = new GlyphSubstitutionTable();
            glyphSubstitutionTable.Read((TrueTypeFont)null, randomAccessReadBufferDataStream);
            var trueTypeFont = new TTFParser().Parse(new RandomAccessReadBuffer(is2));
            var gsubData = glyphSubstitutionTable.GsubData;
            new GSUBTablePrintUtil().PrintCharacterToGlyph(
                gsubData,
                trueTypeFont.UnicodeCmapLookup
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_0496664711_d1a4dc644f408775() {
        try {
            PrintLohitBengaliTTF();
        } finally { }
    }
}
