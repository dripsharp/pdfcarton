// Mechanically translated from: org/apache/pdfbox/io/ScratchFileBuffer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.IO;

class ScratchFileBuffer : IRandomAccess {
    readonly int pageSize = default;

    ScratchFile pageHandler = null;

    long size = 0;

    int currentPagePositionInPageIndexes = default;

    long currentPageOffset = default;

    byte[] currentPage = null;

    int positionInPage = default;

    bool currentPageContentChanged = false;

    int[] pageIndexes = new int[16];

    int pageCount = 0;

    internal ScratchFileBuffer(ScratchFile pageHandler) {
        pageHandler.CheckClosed();
        this.pageHandler = pageHandler;
        this.pageSize = this.pageHandler.PageSize;
        AddPage();
    }

    void CheckClosed() {
        if (this.pageHandler == null) {
            throw new IOException("Buffer already closed");
        }
        this.pageHandler.CheckClosed();
    }

    void AddPage() {
        if (this.pageCount + 1 >= this.pageIndexes.Length) {
            var newSize = this.pageIndexes.Length * 2;
            if (newSize < this.pageIndexes.Length) {
                if (this.pageIndexes.Length == int.MaxValue) {
                    throw new IOException("Maximum buffer size reached.");
                }
                newSize = int.MaxValue;
            }
            var newPageIndexes = new int[newSize];
            JavaCompat.ArrayCopy(this.pageIndexes, 0, newPageIndexes, 0, this.pageCount);
            this.pageIndexes = newPageIndexes;
        }
        var newPageIdx = this.pageHandler.GetNewPage();
        this.pageIndexes[this.pageCount] = newPageIdx;
        this.currentPagePositionInPageIndexes = this.pageCount;
        this.currentPageOffset = (long)this.pageCount * this.pageSize;
        this.pageCount++;
        this.currentPage = new byte[this.pageSize];
        this.positionInPage = 0;
    }

    public virtual long Length => this.size;

    bool EnsureAvailableBytesInPage(bool addNewPageIfNeeded) {
        if (this.positionInPage >= this.pageSize) {
            if (this.currentPageContentChanged) {
                this.pageHandler.WritePage(
                    this.pageIndexes[this.currentPagePositionInPageIndexes],
                    this.currentPage
                );
                this.currentPageContentChanged = false;
            }
            if (this.currentPagePositionInPageIndexes + 1 < this.pageCount) {
                this.currentPage = this.pageHandler.ReadPage(
                    this.pageIndexes[++this.currentPagePositionInPageIndexes]
                );
                this.currentPageOffset = (long)this.currentPagePositionInPageIndexes * this.pageSize;
                this.positionInPage = 0;
            } else {
                if (addNewPageIfNeeded) {
                    AddPage();
                } else {
                    return false;
                }
            }
        }
        return true;
    }

    public virtual void Write(int b) {
        CheckClosed();
        EnsureAvailableBytesInPage(true);
        this.currentPage[this.positionInPage++] = (byte)b;
        this.currentPageContentChanged = true;
        if (this.currentPageOffset + this.positionInPage > this.size) {
            this.size = this.currentPageOffset + this.positionInPage;
        }
    }

    public virtual void Write(byte[] b) {
        Write(b, 0, b.Length);
    }

    public virtual void Write(byte[] b, int off, int len) {
        CheckClosed();
        var remain = len;
        var bOff = off;
        while (remain > 0) {
            EnsureAvailableBytesInPage(true);
            var bytesToWrite = Math.Min(remain, this.pageSize - this.positionInPage);
            JavaCompat.ArrayCopy(b, bOff, this.currentPage, this.positionInPage, bytesToWrite);
            this.positionInPage += bytesToWrite;
            this.currentPageContentChanged = true;
            bOff += bytesToWrite;
            remain -= bytesToWrite;
        }
        if (this.currentPageOffset + this.positionInPage > this.size) {
            this.size = this.currentPageOffset + this.positionInPage;
        }
    }

    public void Clear() {
        CheckClosed();
        this.pageHandler.MarkPagesAsFree(this.pageIndexes, 1, this.pageCount - 1);
        this.pageCount = 1;
        if (this.currentPagePositionInPageIndexes > 0) {
            this.currentPage = this.pageHandler.ReadPage(this.pageIndexes[0]);
            this.currentPagePositionInPageIndexes = 0;
            this.currentPageOffset = 0;
        }
        this.positionInPage = 0;
        this.size = 0;
        this.currentPageContentChanged = false;
    }

    public virtual long Position {
        get {
            CheckClosed();
            return this.currentPageOffset + this.positionInPage;
        }
    }

    public virtual void Seek(long seekToPosition) {
        CheckClosed();
        if (seekToPosition > this.size) {
            throw new EndOfStreamException();
        }
        if (seekToPosition < 0) {
            throw new IOException($"Negative seek offset: {seekToPosition}");
        }
        if (seekToPosition >= this.currentPageOffset
            && seekToPosition <= this.currentPageOffset + this.pageSize
        ) {
            this.positionInPage = (int)(seekToPosition - this.currentPageOffset);
        } else {
            if (this.currentPageContentChanged) {
                this.pageHandler.WritePage(
                    this.pageIndexes[this.currentPagePositionInPageIndexes],
                    this.currentPage
                );
                this.currentPageContentChanged = false;
            }
            var newPagePosition = (int)JavaCompat.IntegralDivide(seekToPosition, this.pageSize);
            if (JavaCompat.IntegralRemainder(seekToPosition, this.pageSize) == 0
                && seekToPosition == this.size
            ) {
                newPagePosition--;
            }
            this.currentPage = this.pageHandler.ReadPage(this.pageIndexes[newPagePosition]);
            this.currentPagePositionInPageIndexes = newPagePosition;
            this.currentPageOffset = (long)this.currentPagePositionInPageIndexes * this.pageSize;
            this.positionInPage = (int)(seekToPosition - this.currentPageOffset);
        }
    }

    public virtual bool IsClosed => this.pageHandler == null;

    public virtual bool IsEOF {
        get {
            CheckClosed();
            return this.currentPageOffset + this.positionInPage >= this.size;
        }
    }

    public virtual int Read() {
        CheckClosed();
        if (this.currentPageOffset + this.positionInPage >= this.size) {
            return -1;
        }
        if (!EnsureAvailableBytesInPage(false)) {
            throw new IOException("Unexpectedly no bytes available for read in buffer.");
        }
        return (int)this.currentPage[this.positionInPage++];
    }

    public virtual int Read(byte[] b, int off, int len) {
        CheckClosed();
        if (this.currentPageOffset + this.positionInPage >= this.size) {
            return -1;
        }
        var remain = (int)Math.Min(len, this.size - (this.currentPageOffset + this.positionInPage));
        int totalBytesRead = 0;
        var bOff = off;
        while (remain > 0) {
            if (!EnsureAvailableBytesInPage(false)) {
                throw new IOException("Unexpectedly no bytes available for read in buffer.");
            }
            var readBytes = Math.Min(remain, this.pageSize - this.positionInPage);
            JavaCompat.ArrayCopy(this.currentPage, this.positionInPage, b, bOff, readBytes);
            this.positionInPage += readBytes;
            totalBytesRead += readBytes;
            bOff += readBytes;
            remain -= readBytes;
        }
        return totalBytesRead;
    }

    public virtual void Dispose() {
        Close(true);
    }

    internal virtual void Close(bool removeBuffer) {
        if (this.pageHandler != null) {
            this.pageHandler.MarkPagesAsFree(this.pageIndexes, 0, this.pageCount);
            if (removeBuffer) {
                this.pageHandler.RemoveBuffer(this);
            }
            this.pageHandler = null;
            this.pageIndexes = null;
            this.currentPage = null;
            this.currentPageOffset = 0;
            this.currentPagePositionInPageIndexes = -1;
            this.positionInPage = 0;
            this.size = 0;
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
