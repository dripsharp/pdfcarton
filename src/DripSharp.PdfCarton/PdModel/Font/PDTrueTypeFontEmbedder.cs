// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDTrueTypeFontEmbedder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

sealed class PDTrueTypeFontEmbedder : TrueTypeEmbedder {
    readonly Encoding fontEncoding = null;

    internal PDTrueTypeFontEmbedder(
        PDDocument document,
        COSDictionary dict,
        TrueTypeFont ttf,
        Encoding encoding
    )
        : base(document, dict, ttf, false) {
        dict.SetItem(COSName.Subtype, COSName.TrueType);
        var glyphList = GlyphList.AdobeGlyphList;
        this.fontEncoding = encoding;
        dict.SetItem(COSName.Encoding, encoding.COSObject);
        base.fontDescriptor.IsSymbolic = false;
        base.fontDescriptor.IsNonSymbolic = true;
        dict.SetItem(COSName.FontDesc, base.fontDescriptor);
        SetWidths(dict, glyphList);
    }

    void SetWidths(COSDictionary font, GlyphList glyphList) {
        var scaling = 1000.0F / base.Ttf.Header.UnitsPerEm;
        var hmtx = base.Ttf.HorizontalMetrics;
        var codeToName = FontEncoding.CodeToNameMap;
        var codes = JavaCompat.MapKeySet(codeToName);
        var firstChar = JavaCompat.UnboxObject<int>(JavaCompat.CollectionMin(codes));
        var lastChar = JavaCompat.UnboxObject<int>(JavaCompat.CollectionMax(codes));
        IList<int> widths = new List<int>(lastChar - firstChar + 1);
        for (int i = 0; i < lastChar - firstChar + 1; i++) {
            widths.Add(0);
        }
        foreach (var entry in JavaCompat.MapEntrySet(codeToName)) {
            var code = JavaCompat.UnboxObject<int>(entry.Key);
            var name = entry.Value;
            if (code >= firstChar && code <= lastChar) {
                var uni = glyphList.ToUnicode(name);
                int gid = 0;
                if (uni != null) {
                    var charCode = JavaCompat.CodePointAt(uni, 0);
                    gid = base.CmapLookup.GetGlyphId(charCode);
                }
                widths[entry.Key - firstChar] =
                    JavaCompat.MathRoundFloat(hmtx.GetAdvanceWidth(gid) * scaling);
            }
        }
        font.SetInt(COSName.FirstChar, firstChar);
        font.SetInt(COSName.LastChar, lastChar);
        font.SetItem(COSName.Widths, COSArray.OfCOSIntegers(widths));
    }

    public Encoding FontEncoding => this.fontEncoding;

    protected internal override void BuildSubset(
        Stream ttfSubset,
        string tag,
        IDictionary<int, int> gidToCid
    ) {
        throw new NotSupportedException();
    }
}
