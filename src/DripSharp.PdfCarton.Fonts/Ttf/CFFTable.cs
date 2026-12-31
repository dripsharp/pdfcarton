// Mechanically translated from: org/apache/fontbox/ttf/CFFTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class CFFTable : TTFTable {
    public const string TableTag = "CFF ";

    CFFFont cffFont = null;

    internal CFFTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        var bytes = data.Read((int)Length);
        var parser = new CFFParser();
        this.cffFont = parser.ParseFirst(bytes, new CFFBytesource(ttf));
        base.initialized = true;
    }

    internal override void ReadHeaders(
        TrueTypeFont ttf,
        TTFDataStream data,
        FontHeaders outHeaders
    ) {
        using (var subReader = data.CreateSubView(Length)) {
            IRandomAccessRead reader;
            if (subReader != null) {
                reader = subReader;
            } else {
                JavaCompat.Assert(
                    () => false,
                    () => "It is inefficient to read TTFDataStream into an array"
                );
                var bytes = data.Read((int)Length);
                reader = new RandomAccessReadBuffer(bytes);
            }
            new CFFParser().ParseFirstSubFontROS(reader, outHeaders);
        }
    }

    public virtual CFFFont Font => this.cffFont;

    internal class CFFBytesource : CFFParser.IByteSource {
        internal readonly TrueTypeFont ttf = null;

        internal CFFBytesource(TrueTypeFont ttf) {
            this.ttf = ttf;
        }

        public virtual byte[] GetBytes() {
            return this.ttf.GetTableBytes(JavaCompat.MapGet(this.ttf.TableMap, TableTag));
        }
    }
}
