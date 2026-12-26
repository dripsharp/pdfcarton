// Mechanically translated from: org/apache/fontbox/ttf/KerningTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class KerningTable : TTFTable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(KerningTable));

    public const string TableTag = "kern";

    KerningSubtable[] subtables = null;

    internal KerningTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        var version = data.ReadUnsignedShort();
        if (version != 0) {
            version = (version << 16) | data.ReadUnsignedShort();
        }
        int numSubtables = 0;
        if (version == 0) {
            numSubtables = data.ReadUnsignedShort();
        } else {
            if (version == 1) {
                numSubtables = (int)data.ReadUnsignedInt();
            } else {
                LOG.LogDebug(
                    "Skipped kerning table due to an unsupported kerning table version: {Version}",
                    version
                );
            }
        }
        if (numSubtables > 0) {
            this.subtables = new KerningSubtable[numSubtables];
            for (int i = 0; i < numSubtables; ++i) {
                var subtable = new KerningSubtable();
                subtable.Read(data, version);
                this.subtables[i] = subtable;
            }
        }
        base.initialized = true;
    }

    public virtual KerningSubtable HorizontalKerningSubtable => GetHorizontalKerningSubtable(false);

    public virtual KerningSubtable GetHorizontalKerningSubtable(bool cross) {
        if (this.subtables != null) {
            foreach (var s in this.subtables) {
                if (s.IsHorizontalKerning(cross)) {
                    return s;
                }
            }
        }
        return null;
    }
}
