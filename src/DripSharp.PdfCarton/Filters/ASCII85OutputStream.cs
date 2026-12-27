// Mechanically translated from: org/apache/pdfbox/filter/ASCII85OutputStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Filters;

sealed class ASCII85OutputStream : FilterOutputStream {
    int lineBreak = default;

    int count = default;

    byte[] indata = null;

    byte[] outdata = null;

    int maxline = default;

    bool flushed = default;

    char terminator = default;

    const char OFFSET = '!';

    const char NEWLINE = '\n';

    const char Z = 'z';

    internal ASCII85OutputStream(Stream @out) : base(@out) {
        this.lineBreak = unchecked(36 * 2);
        this.maxline = unchecked(36 * 2);
        this.count = 0;
        this.indata = new byte[4];
        this.outdata = new byte[5];
        this.flushed = true;
        this.terminator = '~';
    }

    public char Terminator {
        get => this.terminator;
        set {
            if ((int)value < 118 || (int)value > 126 || (int)value == (int)Z) {
                throw new ArgumentException("Terminator must be 118-126 excluding z");
            }
            this.terminator = value;
        }
    }

    public int LineLength {
        get => this.maxline;
        set {
            if (this.lineBreak > value) {
                this.lineBreak = value;
            }
            this.maxline = value;
        }
    }

    void TransformASCII85() {
        var word = ((
                    ((((sbyte)this.indata[0] << 8) | this.indata[1]) << 16) | (this.indata[2] << 8)
                ) | this.indata[3]
            ) & 4294967295L;
        if (word == 0) {
            this.outdata[0] = unchecked(unchecked((byte)Z));
            this.outdata[1] = (byte)0;
            return;
        }
        long x;
        x = word / unchecked(unchecked(unchecked(85L * 85L) * 85L) * 85L);
        this.outdata[0] = (byte)(x + OFFSET);
        word -= x * 85L * 85L * 85L * 85L;
        x = word / unchecked(unchecked(85L * 85L) * 85L);
        this.outdata[1] = (byte)(x + OFFSET);
        word -= x * 85L * 85L * 85L;
        x = word / unchecked(85L * 85L);
        this.outdata[2] = (byte)(x + OFFSET);
        word -= x * 85L * 85L;
        x = word / 85L;
        this.outdata[3] = (byte)(x + OFFSET);
        this.outdata[4] = (byte)((word % 85L) + OFFSET);
    }

    internal override void Write(int b) {
        this.flushed = false;
        this.indata[this.count++] = (byte)b;
        if (this.count < 4) {
            return;
        }
        TransformASCII85();
        for (int i = 0; i < 5; i++) {
            if (this.outdata[i] == 0) {
                break;
            }
            @out.WriteByte((byte)(int)this.outdata[i]);
            if (--this.lineBreak == 0) {
                @out.WriteByte((byte)(int)NEWLINE);
                this.lineBreak = this.maxline;
            }
        }
        this.count = 0;
    }

    public override void Flush() {
        if (this.flushed) {
            return;
        }
        if (this.count > 0) {
            for (int i = this.count; i < 4; i++) {
                this.indata[i] = (byte)0;
            }
            TransformASCII85();
            if (this.outdata[0] == (int)Z) {
                for (int i = 0; i < 5; i++) {
                    this.outdata[i] = unchecked(unchecked((byte)OFFSET));
                }
            }
            for (int i = 0; i < this.count + 1; i++) {
                @out.WriteByte((byte)(int)this.outdata[i]);
                if (--this.lineBreak == 0) {
                    @out.WriteByte((byte)(int)NEWLINE);
                    this.lineBreak = this.maxline;
                }
            }
        }
        if (--this.lineBreak == 0) {
            @out.WriteByte((byte)(int)NEWLINE);
        }
        @out.WriteByte((byte)(int)this.terminator);
        @out.WriteByte((byte)(int)'>');
        @out.WriteByte((byte)(int)NEWLINE);
        this.count = 0;
        this.lineBreak = this.maxline;
        this.flushed = true;
        base.Flush();
    }

    public override void Dispose() {
        try {
            Flush();
            base.Dispose();
        } finally {
            this.indata = this.outdata = null;
        }
    }
}
