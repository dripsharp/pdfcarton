// Mechanically translated from: org/apache/pdfbox/pdfwriter/COSStandardOutputStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.PdfWriter;

public class COSStandardOutputStream : FilterOutputStream {
    public static readonly byte[] Crlf = new byte[] {
        unchecked((byte)'\r'),
        unchecked((byte)'\n'),
    };

    public static readonly byte[] Lf = new byte[] { unchecked((byte)'\n') };

    public static readonly byte[] Eol = new byte[] { unchecked((byte)'\n') };

    long position;

    bool onNewLine;

    public COSStandardOutputStream(Stream @out) : base(@out) {
        this.position = 0;
        this.onNewLine = false;
    }

    public COSStandardOutputStream(Stream @out, long position) : base(@out) {
        this.position = 0;
        this.onNewLine = false;

        this.position = position;
    }

    public virtual long Pos => this.position;

    public virtual bool IsOnNewLine {
        get => this.onNewLine;
        set => this.onNewLine = value;
    }

    public override void Write(byte[] b, int off, int len) {
        IsOnNewLine = false;
        @out.Write(b, off, len);
        this.position += len;
    }

    internal override void Write(int b) {
        IsOnNewLine = false;
        @out.WriteByte((byte)b);
        this.position++;
    }

    public virtual void WriteCRLF() {
        Write(Crlf);
    }

    public virtual void WriteEOL() {
        if (!IsOnNewLine) {
            Write(Eol);
            IsOnNewLine = true;
        }
    }

    public virtual void WriteLF() {
        Write(Lf);
    }
}
