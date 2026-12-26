// Mechanically translated from: org/apache/pdfbox/filter/ASCII85InputStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

sealed class ASCII85InputStream : FilterInputStream {
    int index = default;

    int n = default;

    bool eof = default;

    byte[] ascii = null;

    byte[] b = null;

    const char TERMINATOR = '~';

    const char OFFSET = '!';

    const char NEWLINE = '\n';

    const char RETURN = '\r';

    const char SPACE = ' ';

    const char PADDING_U = 'u';

    const char Z = 'z';

    internal ASCII85InputStream(Stream @is) : base(@is) {
        this.index = 0;
        this.n = 0;
        this.eof = false;
        this.ascii = new byte[5];
        this.b = new byte[4];
    }

    internal override int Read() {
        if (this.index >= this.n) {
            if (this.eof) {
                return -1;
            }
            this.index = 0;
            int k;
            byte z;
            do {
                int zz = (sbyte)(byte)JavaCompat.InputStreamRead(@in);
                if (zz == -1) {
                    this.eof = true;
                    return -1;
                }
                z = (byte)zz;
            } while (z == (int)NEWLINE || z == (int)RETURN || z == (int)SPACE);
            if (z == (int)TERMINATOR) {
                this.eof = true;
                this.ascii = this.b = null;
                this.n = 0;
                return -1;
            } else {
                if (z == (int)Z) {
                    this.b[0] = this.b[1] = this.b[2] = this.b[3] = (byte)0;
                    this.n = 4;
                } else {
                    this.ascii[0] = z;
                    for (k = 1; k < 5; ++k) {
                        do {
                            int zz = (sbyte)(byte)JavaCompat.InputStreamRead(@in);
                            if (zz == -1) {
                                this.eof = true;
                                return -1;
                            }
                            z = (byte)zz;
                        } while (z == (int)NEWLINE || z == (int)RETURN || z == (int)SPACE);
                        this.ascii[k] = z;
                        if (z == (int)TERMINATOR) {
                            this.ascii[k] = unchecked(unchecked((byte)PADDING_U));
                            break;
                        }
                    }
                    this.n = k - 1;
                    if (this.n == 0) {
                        this.eof = true;
                        this.ascii = null;
                        this.b = null;
                        return -1;
                    }
                    if (k < 5) {
                        for (++k; k < 5; ++k) {
                            this.ascii[k] = unchecked(unchecked((byte)PADDING_U));
                        }
                        this.eof = true;
                    }
                    long t = 0;
                    for (k = 0; k < 5; ++k) {
                        z = (byte)((sbyte)this.ascii[k] - OFFSET);
                        if ((sbyte)z < 0 || (sbyte)z > 93) {
                            this.n = 0;
                            this.eof = true;
                            this.ascii = null;
                            this.b = null;
                            throw new IOException("Invalid data in Ascii85 stream");
                        }
                        t = t * 85L + (sbyte)z;
                    }
                    for (k = 3; k >= 0; --k) {
                        this.b[k] = (byte)(t & 255L);
                        t >>>= 8;
                    }
                }
            }
        }
        return (int)this.b[this.index++];
    }

    internal override int ReadBytes(byte[] data, int offset, int len) {
        if (this.eof && this.index >= this.n) {
            return -1;
        }
        for (int i = 0; i < len; i++) {
            if (this.index < this.n) {
                data[i + offset] = this.b[this.index++];
            } else {
                var t = Read();
                if (t == -1) {
                    return i;
                }
                data[i + offset] = (byte)t;
            }
        }
        return len;
    }

    public override void Dispose() {
        this.ascii = null;
        this.eof = true;
        this.b = null;
        base.Dispose();
    }

    internal override bool MarkSupported() {
        return false;
    }

    internal override long Skip(long nValue) {
        return 0;
    }

    internal override int Available() {
        return 0;
    }

    internal override void Mark(int readlimit) { }

    internal override void Reset() {
        throw new IOException("Reset is not supported");
    }
}
