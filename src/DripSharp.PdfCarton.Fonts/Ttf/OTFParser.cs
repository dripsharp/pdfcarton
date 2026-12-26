// Mechanically translated from: org/apache/fontbox/ttf/OTFParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public sealed class OTFParser : TTFParser {
    public OTFParser() : base() { }

    public OTFParser(bool isEmbedded) : base(isEmbedded) { }

    public new OpenTypeFont Parse(RandomAccessRead randomAccessRead) {
        return (OpenTypeFont)base.Parse(randomAccessRead);
    }

    internal override TrueTypeFont Parse(TTFDataStream raf) {
        return (OpenTypeFont)base.Parse(raf);
    }

    internal override TrueTypeFont NewFont(TTFDataStream raf) {
        return new OpenTypeFont(raf);
    }

    protected internal override TTFTable ReadTable(string tag) {
        switch (tag) {
            case var __case_71_18_0 when object.Equals(__case_71_18_0, "BASE"):
            case var __case_72_18_0 when object.Equals(__case_72_18_0, "GDEF"):
            case var __case_73_18_0 when object.Equals(__case_73_18_0, "GPOS"):
            case var __case_74_18_0
                when object.Equals(__case_74_18_0, GlyphSubstitutionTable.TableTag):
            case var __case_75_18_0 when object.Equals(__case_75_18_0, OTLTable.TableTag):
                return new OTLTable();
            case var __case_77_18_0 when object.Equals(__case_77_18_0, CFFTable.TableTag):
                return new CFFTable();
            default:
                return base.ReadTable(tag);
        }
    }

    protected internal override bool AllowCFF() {
        return true;
    }
}
