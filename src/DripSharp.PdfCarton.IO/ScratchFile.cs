// Mechanically translated from: org/apache/pdfbox/io/ScratchFile.java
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
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.IO;

public class ScratchFile : IRandomAccessStreamCache {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(ScratchFile));

    const int ENLARGE_PAGE_COUNT = 16;

    const int INIT_UNRESTRICTED_MAINMEM_PAGECOUNT = 100000;

    const int PAGE_SIZE = 4096;

    readonly object ioLock = new object();

    readonly JavaFile scratchFileDirectory = null;

    JavaFile file = null;

    JavaRandomAccessFile raf = null;

    volatile int pageCount = 0;

    readonly JavaBitSet freePages = new JavaBitSet();

    volatile byte[][] inMemoryPages = null;

    readonly int inMemoryMaxPageCount = default;

    readonly int maxPageCount = default;

    readonly bool useScratchFile = default;

    readonly bool maxMainMemoryIsRestricted = default;

    readonly IList<ScratchFileBuffer> buffers = new List<ScratchFileBuffer>();

    volatile bool isClosed = false;

    public ScratchFile(FileInfo scratchFileDirectory)
        : this(MemoryUsageSetting.SetupTempFileOnly().SetTempDir(scratchFileDirectory)) { }

    public ScratchFile(MemoryUsageSetting memUsageSetting) {
        this.maxMainMemoryIsRestricted =
            !memUsageSetting.UsesMainMemory || memUsageSetting.IsMainMemoryRestricted;
        this.useScratchFile = this.maxMainMemoryIsRestricted && memUsageSetting.UsesTempFile;
        this.scratchFileDirectory =
            this.useScratchFile ? (JavaFile)memUsageSetting.TempDir : (JavaFile)null;
        if (this.scratchFileDirectory != null && !JavaCompat.FileIsDirectory(this.scratchFileDirectory)) {
            throw new IOException(
                $"Scratch file directory does not exist: {JavaCompat.StringValueOf(this.scratchFileDirectory)}"
            );
        }
        this.maxPageCount = memUsageSetting.IsStorageRestricted
            ? (int)Math.Min(int.MaxValue, memUsageSetting.MaxStorageBytes / PAGE_SIZE)
            : int.MaxValue;
        this.inMemoryMaxPageCount = memUsageSetting.UsesMainMemory
            ? (memUsageSetting.IsMainMemoryRestricted
                    ? (int)Math.Min(int.MaxValue, memUsageSetting.MaxMainMemoryBytes / PAGE_SIZE)
                    : int.MaxValue
            )
            : 0;
    }

    void InitPages() {
        if (this.inMemoryPages == null) {
            this.inMemoryPages = new byte[
                (this.maxMainMemoryIsRestricted
                        ? this.inMemoryMaxPageCount
                        : INIT_UNRESTRICTED_MAINMEM_PAGECOUNT
                )
            ][];
            this.freePages.set(0, this.inMemoryPages.Length);
        }
    }

    public static ScratchFile GetMainMemoryOnlyInstance() {
        try {
            return new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly());
        } catch (IOException ioe) {
            LOG.LogError(
                ioe,
                "Unexpected exception occurred creating main memory scratch file instance: {Message}",
                ioe.Message
            );
            return null;
        }
    }

    public static ScratchFile GetMainMemoryOnlyInstance(long maxMainMemoryBytes) {
        try {
            return new ScratchFile(MemoryUsageSetting.SetupMainMemoryOnly(maxMainMemoryBytes));
        } catch (IOException ioe) {
            LOG.LogError(
                ioe,
                "Unexpected exception occurred creating main memory scratch file instance: {Message}",
                ioe.Message
            );
            return null;
        }
    }

    internal virtual int GetNewPage() {
        lock (this.freePages) {
            InitPages();
            var idx = this.freePages.nextSetBit(0);
            if (idx < 0) {
                Enlarge();
                idx = this.freePages.nextSetBit(0);
                if (idx < 0) {
                    throw new IOException("Maximum allowed scratch file memory exceeded.");
                }
            }
            this.freePages.clear(idx);
            if (idx >= this.pageCount) {
                this.pageCount = idx + 1;
            }
            return idx;
        }
    }

    void Enlarge() {
        lock (this.ioLock) {
            CheckClosed();
            if (this.pageCount >= this.maxPageCount) {
                return;
            }
            if (this.useScratchFile) {
                if (this.raf == null) {
                    OpenScratchFile();
                }
                var fileLen = this.raf.length();
                var expectedFileLen = ((long)this.pageCount - this.inMemoryMaxPageCount) * PAGE_SIZE;
                if (expectedFileLen != fileLen) {
                    throw new IOException(
                        $"Expected scratch file size of {expectedFileLen} but found {fileLen}"
                    );
                }
                if (this.pageCount + ENLARGE_PAGE_COUNT > this.pageCount) {
                    fileLen += unchecked(ENLARGE_PAGE_COUNT * PAGE_SIZE);
                    this.raf.setLength(fileLen);
                    this.freePages.set(this.pageCount, this.pageCount + ENLARGE_PAGE_COUNT);
                }
            } else {
                if (!this.maxMainMemoryIsRestricted) {
                    var oldSize = this.inMemoryPages.Length;
                    var newSize = (int)Math.Min((long)oldSize * 2, int.MaxValue);
                    if (newSize > oldSize) {
                        var newInMemoryPages = new byte[newSize][];
                        JavaCompat.ArrayCopy(this.inMemoryPages, 0, newInMemoryPages, 0, oldSize);
                        this.inMemoryPages = newInMemoryPages;
                        this.freePages.set(oldSize, newSize);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Opens a new file that only this object can use, and that goes away with its handle: in
    /// Dispose, or when the process ends without it. Java deletes the file only in close().
    /// </summary>
    void OpenScratchFile() {
        JavaPath directory = this.scratchFileDirectory == null
            ? Path.GetTempPath()
            : JavaCompat.FileToPath(this.scratchFileDirectory);
        if (JavaCompat.IsWindows()) {
            this.raf = new JavaRandomAccessFile(
                new FileStream(
                    Path.Combine(directory, $"PDFBox{Guid.NewGuid():N}.tmp"),
                    FileMode.CreateNew,
                    FileAccess.ReadWrite,
                    FileShare.None,
                    PAGE_SIZE,
                    FileOptions.DeleteOnClose
                )
            );
            return;
        }
        // On Unix, .NET itself deletes a DeleteOnClose file, and only when the stream is disposed.
        // A file without a name stays usable until its handle is closed, also by a kill.
        this.file =
            JavaCompat.NewJavaFile(IOUtils.CreateProtectedTempFile(directory, "PDFBox", ".tmp"));
        try {
            this.raf = new JavaRandomAccessFile(
                new FileStream(
                    this.file.FullName,
                    FileMode.Open,
                    FileAccess.ReadWrite,
                    FileShare.None
                )
            );
        } finally {
            if (JavaCompat.FileDelete(this.file)) {
                this.file = null;
            } else {
                // Dispose tries again.
                LOG.LogWarning(
                    "Error deleting scratch file: {File}",
                    JavaCompat.FileGetAbsolutePath(this.file)
                );
            }
        }
    }

    internal virtual int PageSize => PAGE_SIZE;

    internal virtual byte[] ReadPage(int pageIdx) {
        if (pageIdx < 0 || pageIdx >= this.pageCount) {
            CheckClosed();
            throw new IOException($"Page index out of range: {pageIdx}. Max value: {this.pageCount - 1}");
        }
        if (pageIdx < this.inMemoryMaxPageCount) {
            var page = this.inMemoryPages[pageIdx];
            if (page == null) {
                CheckClosed();
                throw new IOException($"Requested page with index {pageIdx} was not written before.");
            }
            return page;
        }
        lock (this.ioLock) {
            if (this.raf == null) {
                CheckClosed();
                throw new IOException($"Missing scratch file to read page with index {pageIdx} from.");
            }
            var page = new byte[PAGE_SIZE];
            this.raf.seek(((long)pageIdx - this.inMemoryMaxPageCount) * PAGE_SIZE);
            this.raf.readFully(page);
            return page;
        }
    }

    internal virtual void WritePage(int pageIdx, byte[] page) {
        if (pageIdx < 0 || pageIdx >= this.pageCount) {
            CheckClosed();
            throw new IOException($"Page index out of range: {pageIdx}. Max value: {this.pageCount - 1}");
        }
        if (page.Length != PAGE_SIZE) {
            throw new IOException($"Wrong page size to write: {page.Length}. Expected: {PAGE_SIZE}");
        }
        if (pageIdx < this.inMemoryMaxPageCount) {
            if (this.maxMainMemoryIsRestricted) {
                this.inMemoryPages[pageIdx] = page;
            } else {
                lock (this.ioLock) {
                    this.inMemoryPages[pageIdx] = page;
                }
            }
            CheckClosed();
        } else {
            lock (this.ioLock) {
                CheckClosed();
                this.raf.seek(((long)pageIdx - this.inMemoryMaxPageCount) * PAGE_SIZE);
                this.raf.write(page);
            }
        }
    }

    internal virtual void CheckClosed() {
        if (this.isClosed) {
            throw new IOException("Scratch file already closed");
        }
    }

    public virtual IRandomAccess CreateBuffer() {
        var newBuffer = new ScratchFileBuffer(this);
        lock (this.buffers) {
            this.buffers.Add(newBuffer);
        }
        return newBuffer;
    }

    internal virtual void RemoveBuffer(ScratchFileBuffer buffer) {
        lock (this.buffers) {
            JavaCompat.CollectionRemove(this.buffers, buffer);
        }
    }

    internal virtual void MarkPagesAsFree(int[] pageIndexes, int off, int count) {
        lock (this.freePages) {
            for (int aIdx = off; aIdx < count; aIdx++) {
                var pageIdx = pageIndexes[aIdx];
                if (pageIdx >= 0 && pageIdx < this.pageCount && !this.freePages.get(pageIdx)) {
                    this.freePages.set(pageIdx);
                    if (pageIdx < this.inMemoryMaxPageCount) {
                        this.inMemoryPages[pageIdx] = null;
                    }
                }
            }
        }
    }

    public virtual void Dispose() {
        IOException ioexc = null;
        lock (this.ioLock) {
            if (this.isClosed) {
                return;
            }
            this.isClosed = true;
            foreach (var buffer in this.buffers) {
                if (buffer != null && !buffer.IsClosed) {
                    buffer.Close(false);
                }
            }
            this.buffers.Clear();
            if (this.raf != null) {
                try {
                    this.raf.Dispose();
                } catch (IOException ioe) {
                    ioexc = ioe;
                }
            }
            if (this.file != null
                && !JavaCompat.FileDelete(this.file)
                && JavaCompat.FileExists(this.file)
                && ioexc == null
            ) {
                ioexc = new IOException(
                    $"Error deleting scratch file: {JavaCompat.FileGetAbsolutePath(this.file)}"
                );
            }
        }
        lock (this.freePages) {
            this.freePages.clear();
            this.pageCount = 0;
        }
        if (ioexc != null) {
            throw ioexc;
        }
    }
}
