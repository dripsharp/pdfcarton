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

    public new OpenTypeFont Parse(IRandomAccessRead randomAccessRead) {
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
            case "BASE":
            case "GDEF":
            case "GPOS":
            case GlyphSubstitutionTable.TableTag:
            case OTLTable.TableTag:
                return new OTLTable();
            case CFFTable.TableTag:
                return new CFFTable();
            default:
                return base.ReadTable(tag);
        }
    }

    protected internal override bool AllowCFF() {
        return true;
    }
}
