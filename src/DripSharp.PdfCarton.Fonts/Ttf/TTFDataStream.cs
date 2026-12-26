// Mechanically translated from: org/apache/fontbox/ttf/TTFDataStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf;

abstract class TTFDataStream : IDisposable {
    static readonly TimeZoneInfo TIMEZONE_UTC = JavaCompat.GetTimeZone("UTC");

    internal TTFDataStream() { }

    public virtual float Read32Fixed() {
        float retval = ReadSignedShort();
        retval += ReadUnsignedShort() / 65536.0F;
        return retval;
    }

    public virtual string ReadString(int length) {
        return ReadString(length, JavaStandardCharsets.ISO88591);
    }

    public virtual string ReadString(int length, Encoding charset) {
        return JavaCompat.NewString(Read(length), charset);
    }

    public abstract int Read();

    public abstract long ReadLong();

    public virtual int ReadSignedByte() {
        var signedByte = Read();
        return signedByte <= 127 ? signedByte : signedByte - 256;
    }

    public virtual int ReadUnsignedByte() {
        var unsignedByte = Read();
        if (unsignedByte == -1) {
            throw new EndOfStreamException("premature EOF");
        }
        return unsignedByte;
    }

    public virtual long ReadUnsignedInt() {
        long byte1 = Read();
        long byte2 = Read();
        long byte3 = Read();
        long byte4 = Read();
        if (byte4 < 0) {
            throw new EndOfStreamException(
                $"EOF at {CurrentPosition}, b1: {byte1}, b2: {byte2}, b3: {byte3}, b4: {byte4}"
            );
        }
        return (byte1 << 24) + (byte2 << 16) + (byte3 << 8) + byte4;
    }

    public virtual int ReadUnsignedShort() {
        var b1 = Read();
        var b2 = Read();
        if ((b1 | b2) < 0) {
            throw new EndOfStreamException($"EOF at {CurrentPosition}, b1: {b1}, b2: {b2}");
        }
        return (b1 << 8) + b2;
    }

    public virtual int[] ReadUnsignedByteArray(int length) {
        var array = new int[length];
        for (int i = 0; i < length; i++) {
            array[i] = Read();
        }
        return array;
    }

    public virtual int[] ReadUnsignedShortArray(int length) {
        var array = new int[length];
        for (int i = 0; i < length; i++) {
            array[i] = ReadUnsignedShort();
        }
        return array;
    }

    public virtual short ReadSignedShort() {
        return (short)ReadUnsignedShort();
    }

    public virtual DateTimeOffset? ReadInternationalDate() {
        var secondsSince1904 = ReadLong();
        DateTimeOffset? cal = JavaCompat.CalendarInstance(JavaCompat.Clone(TIMEZONE_UTC));
        cal = JavaCompat.CalendarSet(cal, 1904, 0, 1, 0, 0, 0);
        cal = JavaCompat.CalendarSet(cal, 14, 0);
        var millisFor1904 = JavaCompat.CalendarGetTimeInMillis(cal);
        millisFor1904 += secondsSince1904 * 1000;
        // Broken fonts have dates outside what .NET can represent. Java accepts any.
        cal = DateTimeOffset.FromUnixTimeMilliseconds(
            Math.Min(
                Math.Max(millisFor1904, DateTimeOffset.MinValue.ToUnixTimeMilliseconds()),
                DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()
            )
        );
        return cal;
    }

    public virtual string ReadTag() {
        return JavaCompat.NewString(Read(4), JavaStandardCharsets.USASCII);
    }

    public abstract void Seek(long pos);

    public virtual byte[] Read(int numberOfBytes) {
        var data = new byte[numberOfBytes];
        int amountRead = 0;
        int totalAmountRead = 0;
        while (totalAmountRead < numberOfBytes
            && (amountRead = Read(data, totalAmountRead, numberOfBytes - totalAmountRead)) != -1
        ) {
            totalAmountRead += amountRead;
        }
        if (totalAmountRead == numberOfBytes) {
            return data;
        } else {
            throw new IOException("Unexpected end of TTF stream reached");
        }
    }

    public abstract int Read(byte[] b, int off, int len);

    public virtual IRandomAccessRead CreateSubView(long length) {
        return null;
    }

    public abstract long CurrentPosition { get; }

    public abstract Stream GetOriginalData();

    public abstract long OriginalDataSize { get; }

    public abstract void Dispose();
}
