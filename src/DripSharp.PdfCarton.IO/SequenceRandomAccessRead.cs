// Mechanically translated from: org/apache/pdfbox/io/SequenceRandomAccessRead.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.IO;

public class SequenceRandomAccessRead : IRandomAccessRead {
    readonly IList<IRandomAccessRead> readerList = null;

    readonly long[] startPositions = null;

    readonly long[] endPositions = null;

    readonly int numberOfReader = default;

    int currentIndex = 0;

    long currentPosition = 0;

    long totalLength = 0;

    bool isClosed = false;

    IRandomAccessRead currentRandomAccessRead = null;

    public SequenceRandomAccessRead(IList<IRandomAccessRead> randomAccessReadList) {
        if (randomAccessReadList == null) {
            throw new ArgumentException("Missing input parameter");
        }
        if (randomAccessReadList.Count == 0) {
            throw new ArgumentException("Empty list");
        }
        this.readerList = JavaCompat.ToListValues(
            JavaCompat.StreamFilter(
                JavaCompat.Stream(randomAccessReadList),
                (r) => {
                    try {
                        return r.Length > 0;
                    } catch (IOException e) {
                        throw new ArgumentException("Problematic list", e);
                    }
                }
            )
        );
        this.currentRandomAccessRead = this.readerList[this.currentIndex];
        this.numberOfReader = this.readerList.Count;
        this.startPositions = new long[this.numberOfReader];
        this.endPositions = new long[this.numberOfReader];
        for (int i = 0; i < this.numberOfReader; i++) {
            try {
                this.startPositions[i] = this.totalLength;
                this.totalLength += this.readerList[i].Length;
                this.endPositions[i] = this.totalLength - 1;
            } catch (IOException e) {
                throw new ArgumentException("Problematic list", e);
            }
        }
    }

    public virtual void Dispose() {
        foreach (var randomAccessRead in this.readerList) {
            randomAccessRead.Dispose();
        }
        this.readerList.Clear();
        this.currentRandomAccessRead = null;
        this.isClosed = true;
    }

    IRandomAccessRead CurrentReader {
        get {
            if (this.currentRandomAccessRead.IsEOF && this.currentIndex < this.numberOfReader - 1) {
                this.currentIndex++;
                this.currentRandomAccessRead = this.readerList[this.currentIndex];
                this.currentRandomAccessRead.Seek(0);
            }
            return this.currentRandomAccessRead;
        }
    }

    public virtual int Read() {
        CheckClosed();
        var randomAccessRead = CurrentReader;
        var value = randomAccessRead.Read();
        if (value > -1) {
            this.currentPosition++;
        }
        return value;
    }

    public virtual int Read(byte[] b, int offset, int length) {
        CheckClosed();
        if (length == 0) {
            return 0;
        }
        var maxAvailBytes = Math.Min(((IRandomAccessRead)this).Available(), length);
        if (maxAvailBytes == 0) {
            return -1;
        }
        var randomAccessRead = CurrentReader;
        var bytesRead = randomAccessRead.Read(b, offset, maxAvailBytes);
        while (bytesRead > -1 && bytesRead < maxAvailBytes) {
            randomAccessRead = CurrentReader;
            bytesRead += randomAccessRead.Read(b, offset + bytesRead, maxAvailBytes - bytesRead);
        }
        this.currentPosition += bytesRead;
        return bytesRead;
    }

    public virtual long Position {
        get {
            CheckClosed();
            return this.currentPosition;
        }
    }

    public virtual void Seek(long position) {
        CheckClosed();
        if (position < 0) {
            throw new IOException($"Invalid position {position}");
        }
        if (position >= this.totalLength) {
            this.currentIndex = this.numberOfReader - 1;
            this.currentPosition = this.totalLength;
        } else {
            int increment = position < this.currentPosition ? -1 : 1;
            for (int i = this.currentIndex; i < this.numberOfReader && i >= 0; i += increment) {
                if (position >= this.startPositions[i] && position <= this.endPositions[i]) {
                    this.currentIndex = i;
                    break;
                }
            }
            this.currentPosition = position;
        }
        this.currentRandomAccessRead = this.readerList[this.currentIndex];
        this.currentRandomAccessRead.Seek(this.currentPosition - this.startPositions[this.currentIndex]);
    }

    public virtual long Length {
        get {
            CheckClosed();
            return this.totalLength;
        }
    }

    public virtual bool IsClosed => this.isClosed;

    void CheckClosed() {
        if (this.isClosed) {
            throw new IOException("RandomAccessBuffer already closed");
        }
    }

    public virtual bool IsEOF {
        get {
            CheckClosed();
            return this.currentPosition >= this.totalLength;
        }
    }

    public virtual RandomAccessReadView CreateView(long startPosition, long streamLength) {
        throw new NotSupportedException(
            $"{JavaCompat.ClassName(((object)this).GetType(),
      "DripSharp.PdfCarton.IO", "org.apache.pdfbox.io")}.createView isn't supported."
        );
    }

    public virtual int Available() {
        return (int)Math.Min(Length - Position, int.MaxValue);
    }

    public virtual int Peek() {
        var result = Read();
        if (result != -1) {
            ((IRandomAccessRead)this).Rewind(1);
        }
        return result;
    }

    public virtual int Read(byte[] b) {
        return Read(b, 0, b.Length);
    }

    public virtual void ReadFully(byte[] b) {
        ((IRandomAccessRead)this).ReadFully(b, 0, b.Length);
    }

    public virtual void ReadFully(byte[] b, int offset, int length) {
        if (Length - Position < length) {
            throw new EndOfStreamException("Premature end of buffer reached");
        }
        int bytesReadTotal = 0;
        while (bytesReadTotal < length) {
            var bytesReadNow = Read(b, offset + bytesReadTotal, length - bytesReadTotal);
            if (bytesReadNow <= 0) {
                throw new EndOfStreamException("EOF, should have been detected earlier");
            }
            bytesReadTotal += bytesReadNow;
        }
    }

    public virtual void Rewind(int bytes) {
        Seek(Position - bytes);
    }

    public virtual void Skip(int length) {
        Seek(Position + length);
    }
}
