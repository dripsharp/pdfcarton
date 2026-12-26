// Mechanically translated from: org/apache/fontbox/pfb/PfbParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Pfb;

public class PfbParser {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PfbParser));

    const int PFB_HEADER_LENGTH = 18;

    const int START_MARKER = 128;

    const int ASCII_MARKER = 1;

    const int BINARY_MARKER = 2;

    const int EOF_MARKER = 3;

    const int BUFFER_SIZE = 65535;

    byte[] pfbdata = null;

    readonly int[] lengths = new int[3];

    public PfbParser(string filename)
        : this(JavaCompat.ReadAllBytes(JavaCompat.PathOf(filename))) { }

    public PfbParser(Stream @in) {
        var pfb = ReadFully(@in);
        ParsePfb(pfb);
    }

    public PfbParser(byte[] bytes) {
        ParsePfb(bytes);
    }

    void ParsePfb(byte[] pfb) {
        if (pfb.Length < PFB_HEADER_LENGTH) {
            throw new IOException("PFB header missing");
        }
        IList<int> typeList = new List<int>(3);
        IList<byte[]> barrList = new List<byte[]>(3);
        var @in = JavaCompat.NewMemoryStream(pfb);
        long total = 0;
        do {
            var r = JavaCompat.InputStreamRead(@in);
            if (r == -1 && total > 0) {
                break;
            }
            if (r != START_MARKER) {
                throw new IOException("Start marker missing");
            }
            var recordType = JavaCompat.InputStreamRead(@in);
            if (recordType == EOF_MARKER) {
                break;
            }
            if (recordType != ASCII_MARKER && recordType != BINARY_MARKER) {
                throw new IOException($"Incorrect record type: {recordType}");
            }
            var size = JavaCompat.InputStreamRead(@in);
            size += JavaCompat.InputStreamRead(@in) << 8;
            size += JavaCompat.InputStreamRead(@in) << 16;
            size += JavaCompat.InputStreamRead(@in) << 24;
            if (LOG.IsEnabled(LogLevel.Debug)) {
                LOG.LogDebug("record type: {RecordType}, segment size: {Size}", recordType, size);
            }
            if (size < 0) {
                throw new IOException($"record size {size} is negative");
            }
            if (size > pfb.Length) {
                throw new IOException($"record size {size} would be larger than the input");
            }
            var ar = new byte[size];
            var got = JavaCompat.InputStreamRead(@in, ar);
            if (got != size) {
                throw new EndOfStreamException("EOF while reading PFB font");
            }
            total += size;
            typeList.Add(recordType);
            barrList.Add(ar);
        } while (true);
        if (total > pfb.Length) {
            throw new IOException($"total record size {total} would be larger than the input");
        }
        this.pfbdata = new byte[(int)total];
        byte[] cleartomarkSegment = null;
        int dstPos = 0;
        for (int i = 0; i < typeList.Count; ++i) {
            if (typeList[i] != ASCII_MARKER) {
                continue;
            }
            var ar = barrList[i];
            if (i == typeList.Count - 1
                && ar.Length < 600
                && JavaCompat.NewString(ar, JavaStandardCharsets.USASCII).Contains("cleartomark")
            ) {
                cleartomarkSegment = ar;
                continue;
            }
            JavaCompat.ArrayCopy(ar, 0, this.pfbdata, dstPos, ar.Length);
            dstPos += ar.Length;
        }
        this.lengths[0] = dstPos;
        for (int i = 0; i < typeList.Count; ++i) {
            if (typeList[i] != BINARY_MARKER) {
                continue;
            }
            var ar = barrList[i];
            JavaCompat.ArrayCopy(ar, 0, this.pfbdata, dstPos, ar.Length);
            dstPos += ar.Length;
        }
        this.lengths[1] = dstPos - this.lengths[0];
        if (cleartomarkSegment != null) {
            JavaCompat.ArrayCopy(
                cleartomarkSegment,
                0,
                this.pfbdata,
                dstPos,
                cleartomarkSegment.Length
            );
            this.lengths[2] = cleartomarkSegment.Length;
        }
    }

    byte[] ReadFully(Stream @in) {
        var @out = new JavaByteArrayOutputStream();
        var tmpbuf = new byte[BUFFER_SIZE];
        int amountRead;
        while ((amountRead = JavaCompat.InputStreamRead(@in, tmpbuf)) != -1) {
            @out.Write(tmpbuf, 0, amountRead);
        }
        return @out.ToArray();
    }

    public virtual int[] Lengths => this.lengths;

    public virtual byte[] Pfbdata => this.pfbdata;

    public virtual Stream GetInputStream() {
        return JavaCompat.NewMemoryStream(this.pfbdata);
    }

    public virtual int Count => this.pfbdata.Length;

    public virtual byte[] Segment1 => JavaCompat.CopyOfRange(this.pfbdata, 0, this.lengths[0]);

    public virtual byte[] Segment2 =>
        JavaCompat.CopyOfRange(this.pfbdata, this.lengths[0], this.lengths[0] + this.lengths[1]);
}
