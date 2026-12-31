// Mechanically translated from: org/apache/pdfbox/pdfparser/EndstreamFilterStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdfParser;

class EndstreamFilterStream {
    bool hasCR = false;

    bool hasLF = false;

    int pos = 0;

    bool mustFilter = true;

    long length = 0;

    public virtual void Filter(byte[] b, int off, int len) {
        if (this.pos == 0 && len > 10) {
            this.mustFilter = false;
            for (int i = 0; i < 10; ++i) {
                if ((sbyte)b[i] < 9 || ((sbyte)b[i] > 10 && (sbyte)b[i] < 32 && b[i] != 13)) {
                    this.mustFilter = true;
                    break;
                }
            }
        }
        if (this.mustFilter) {
            if (this.hasCR) {
                if (!this.hasLF && len == 1 && b[off] == (int)'\n') {
                    // Left out only if nothing follows.
                    this.hasLF = true;
                    return;
                }
                this.hasCR = false;
                this.length++;
            }
            if (this.hasLF) {
                this.length++;
                this.hasLF = false;
            }
            if (len > 0) {
                if (b[off + len - 1] == (int)'\r') {
                    this.hasCR = true;
                    --len;
                } else {
                    if (b[off + len - 1] == (int)'\n') {
                        this.hasLF = true;
                        --len;
                        if (len > 0 && b[off + len - 1] == (int)'\r') {
                            this.hasCR = true;
                            --len;
                        }
                    }
                }
            }
        }
        this.length += len;
        this.pos += len;
    }

    // Whether the first bytes have decided if a line end at the end is left out.
    internal bool IsDecided => this.pos > 0;

    // The same as filtering count bytes, whatever they are, with more to come. Only once decided.
    internal void Skip(long count) {
        if (this.mustFilter) {
            if (this.hasCR) {
                this.length++;
            }
            if (this.hasLF) {
                this.length++;
            }
            this.hasCR = false;
            this.hasLF = false;
        }
        this.length += count;
    }

    public virtual long CalculateLength() {
        if (this.hasCR && !this.hasLF) {
            this.length++;
            ++this.pos;
        }
        this.hasCR = false;
        this.hasLF = false;
        return this.length;
    }
}
