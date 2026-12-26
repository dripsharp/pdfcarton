// Mechanically translated from: org/apache/fontbox/cmap/CIDRange.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Cmap;

class CIDRange {
    readonly int from = default;

    int to = default;

    readonly int unicode = default;

    readonly int codeLength = default;

    internal CIDRange(int from, int to, int unicode, int codeLength) {
        this.from = from;
        this.to = to;
        this.unicode = unicode;
        this.codeLength = codeLength;
    }

    public virtual int CodeLength => this.codeLength;

    public virtual int Map(byte[] bytes) {
        if (bytes.Length == this.codeLength) {
            var ch = CMap.ToInt(bytes);
            if (this.from <= ch && ch <= this.to) {
                return this.unicode + (ch - this.from);
            }
        }
        return -1;
    }

    public virtual int Map(int code, int length) {
        if (length == this.codeLength && this.from <= code && code <= this.to) {
            return this.unicode + (code - this.from);
        }
        return -1;
    }

    public virtual int Unmap(int code) {
        if (this.unicode <= code && code <= this.unicode + (this.to - this.from)) {
            return this.from + (code - this.unicode);
        }
        return -1;
    }

    public virtual bool Extend(int newFrom, int newTo, int newCid, int length) {
        if (this.codeLength == length
            && newFrom == this.to + 1
            && newCid == this.unicode + this.to - this.from + 1
        ) {
            this.to = newTo;
            return true;
        }
        return false;
    }
}
