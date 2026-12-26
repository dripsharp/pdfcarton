// Mechanically translated from: org/apache/fontbox/ttf/TTFTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TTFTable {
    string tag = null;

    long checkSum = default;

    long offset = default;

    long length = default;

    protected internal bool initialized = default;

    internal TTFTable() { }

    public virtual long CheckSum {
        get => this.checkSum;
        internal set => this.checkSum = value;
    }

    public virtual long Length {
        get => this.length;
        internal set => this.length = value;
    }

    public virtual long Offset {
        get => this.offset;
        internal set => this.offset = value;
    }

    public virtual string Tag {
        get => this.tag;
        internal set => this.tag = value;
    }

    public virtual bool Initialized => this.initialized;

    internal virtual void Read(TrueTypeFont ttf, TTFDataStream data) { }

    internal virtual void ReadHeaders(
        TrueTypeFont ttf,
        TTFDataStream data,
        FontHeaders outHeaders
    ) { }
}
