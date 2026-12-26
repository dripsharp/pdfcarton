// Mechanically translated from: org/apache/pdfbox/io/RandomAccessReadBufferedFile.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadBufferedFile : RandomAccessRead {
    const int PAGE_SIZE_SHIFT = 12;

    static readonly int PAGE_SIZE = 1 << unchecked(PAGE_SIZE_SHIFT);

    static readonly long PAGE_OFFSET_MASK = -1L << unchecked(PAGE_SIZE_SHIFT);

    const int MAX_CACHED_PAGES = 1000;

    readonly ConcurrentDictionary<long, RandomAccessReadBufferedFile> rafCopies =
        new ConcurrentDictionary<long, RandomAccessReadBufferedFile>();

    JavaByteBuffer lastRemovedCachePage = null;

    readonly IDictionary<long, JavaByteBuffer> pageCache;

    long curPageOffset = -1;

    JavaByteBuffer curPage = null;

    int offsetWithinPage = 0;

    readonly JavaFileChannel fileChannel = null;

    readonly JavaPath path = null;

    readonly long fileLength = default;

    long fileOffset = 0;

    bool isClosed = default;

    public RandomAccessReadBufferedFile(string filename)
        : this(JavaCompat.NewJavaFile(filename)) { }

    public RandomAccessReadBufferedFile(FileInfo file) : this(JavaCompat.FileToPath(file)) { }

    internal RandomAccessReadBufferedFile(JavaPath path) {
        this.pageCache = new Anonymous_51_53(MAX_CACHED_PAGES, 0.75F, true, this);

        this.path = path;
        this.fileChannel = JavaFileChannel.open(path, JavaStandardOpenOption.READ);
        this.fileLength = this.fileChannel.size();
        Seek(0);
    }

    public virtual long Position {
        get {
            CheckClosed();
            return this.fileOffset;
        }
    }

    public virtual void Seek(long position) {
        CheckClosed();
        if (position < 0) {
            throw new IOException($"Invalid position {position}");
        }
        var newPageOffset = position & PAGE_OFFSET_MASK;
        if (newPageOffset != this.curPageOffset) {
            var newPage = JavaCompat.MapGet(this.pageCache, newPageOffset);
            if (newPage == null) {
                this.fileChannel.position(newPageOffset);
                newPage = ReadPage();
                this.pageCache[newPageOffset] = newPage;
            }
            this.curPageOffset = newPageOffset;
            this.curPage = newPage;
        }
        this.fileOffset = Math.Min(position, this.fileLength);
        this.offsetWithinPage = (int)(this.fileOffset - this.curPageOffset);
    }

    JavaByteBuffer ReadPage() {
        JavaByteBuffer page;
        if (this.lastRemovedCachePage != null) {
            page = this.lastRemovedCachePage;
            this.lastRemovedCachePage = null;
        } else {
            page = JavaByteBuffer.allocate(PAGE_SIZE);
        }
        int readBytes = 0;
        while (readBytes < PAGE_SIZE) {
            var curBytesRead = this.fileChannel.read(page);
            if (curBytesRead < 0) {
                break;
            }
            readBytes += curBytesRead;
        }
        return page;
    }

    public virtual int Read() {
        CheckClosed();
        if (this.fileOffset >= this.fileLength) {
            return -1;
        }
        if (this.offsetWithinPage == PAGE_SIZE) {
            Seek(this.fileOffset);
        }
        this.fileOffset++;
        return (int)this.curPage.get(this.offsetWithinPage++);
    }

    public virtual int Read(byte[] b, int off, int len) {
        CheckClosed();
        if (this.fileOffset >= this.fileLength) {
            return -1;
        }
        if (this.offsetWithinPage == PAGE_SIZE) {
            Seek(this.fileOffset);
        }
        var commonLen = Math.Min(PAGE_SIZE - this.offsetWithinPage, len);
        if (this.fileLength - this.fileOffset < PAGE_SIZE) {
            commonLen = Math.Min(commonLen, (int)(this.fileLength - this.fileOffset));
        }
        this.curPage.position(this.offsetWithinPage);
        this.curPage.get(b, off, commonLen);
        this.offsetWithinPage += commonLen;
        this.fileOffset += commonLen;
        return commonLen;
    }

    public virtual long Length => this.fileLength;

    public virtual void Dispose() {
        if (!IsClosed) {
            JavaCompat.ForEach(this.rafCopies.Values, IOUtils.CloseQuietly);
            this.rafCopies.Clear();
            this.fileChannel.close();
            this.pageCache.Clear();
            this.isClosed = true;
        }
    }

    public virtual bool IsClosed => this.isClosed;

    void CheckClosed() {
        if (this.isClosed) {
            throw new IOException(
                $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.IO", "org.apache.pdfbox.io")} already closed"
            );
        }
    }

    public virtual bool IsEOF => ((RandomAccessRead)this).Peek() == -1;

    public virtual RandomAccessReadView CreateView(long startPosition, long streamLength) {
        CheckClosed();
        var currentThreadID = JavaThread.CurrentThread().getId();
        var randomAccessReadBufferedFile = JavaCompat.MapGet(this.rafCopies, currentThreadID);
        if (randomAccessReadBufferedFile == null || randomAccessReadBufferedFile.IsClosed) {
            randomAccessReadBufferedFile = new RandomAccessReadBufferedFile(this.path);
            this.rafCopies[currentThreadID] = randomAccessReadBufferedFile;
        }
        return new RandomAccessReadView(randomAccessReadBufferedFile, startPosition, streamLength);
    }

    public virtual int Available() {
        return (int)Math.Min(Length - Position, int.MaxValue);
    }

    public virtual int Peek() {
        var result = Read();
        if (result != -1) {
            ((RandomAccessRead)this).Rewind(1);
        }
        return result;
    }

    public virtual int Read(byte[] b) {
        return Read(b, 0, b.Length);
    }

    public virtual void ReadFully(byte[] b) {
        ((RandomAccessRead)this).ReadFully(b, 0, b.Length);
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

    sealed class Anonymous_51_53 : JavaLinkedHashMap<long, JavaByteBuffer> {
        readonly RandomAccessReadBufferedFile outer;

        public Anonymous_51_53(
            int baseArgument0,
            float baseArgument1,
            bool baseArgument2,
            RandomAccessReadBufferedFile __outer
        )
            : base(baseArgument0, baseArgument1, baseArgument2) {
            this.outer = __outer;
        }

        internal const long serialVersionUID = -6302488539257741101L;

        protected internal override bool RemoveEldestEntry(JavaMapEntry<long, JavaByteBuffer> eldest) {
            var doRemove = Count > MAX_CACHED_PAGES;
            if (doRemove) {
                this.outer.lastRemovedCachePage = eldest.Value;
                this.outer.lastRemovedCachePage.clear();
            }
            return doRemove;
        }
    }
}
