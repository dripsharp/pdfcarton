// Mechanically translated from: org/apache/fontbox/ttf/VerticalOriginTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Concurrent;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class VerticalOriginTable : TTFTable {
    public const string TableTag = "VORG";

    float version = default;

    int defaultVertOriginY = default;

    IDictionary<int, int> origins = null;

    internal VerticalOriginTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.version = data.Read32Fixed();
        this.defaultVertOriginY = data.ReadSignedShort();
        var numVertOriginYMetrics = data.ReadUnsignedShort();
        this.origins = new ConcurrentDictionary<int, int>();
        for (int i = 0; i < numVertOriginYMetrics; ++i) {
            var g = data.ReadUnsignedShort();
            int y = data.ReadSignedShort();
            this.origins[g] = y;
        }
        base.initialized = true;
    }

    public virtual float Version => this.version;

    public virtual int GetOriginY(int gid) {
        return JavaCompat.UnboxObject<int>(
            JavaCompat.MapGetOrDefault(this.origins, gid, this.defaultVertOriginY)
        );
    }
}
