// Mechanically translated from: org/apache/pdfbox/io/MemoryUsageSetting.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.IO;

public sealed class MemoryUsageSetting {
    readonly bool useMainMemory = default;

    readonly bool useTempFile = default;

    readonly long maxMainMemoryBytes = default;

    readonly long maxStorageBytes = default;

    JavaFile tempDir = null;

    public readonly StreamCacheCreateFunction StreamCache;

    MemoryUsageSetting(
        bool useMainMemory,
        bool useTempFile,
        long maxMainMemoryBytes,
        long maxStorageBytes
    ) {
        this.StreamCache = () => new ScratchFile(this);

        var locUseMainMemory = !useTempFile || useMainMemory;
        long locMaxMainMemoryBytes = useMainMemory ? maxMainMemoryBytes : -1;
        long locMaxStorageBytes = maxStorageBytes > 0 ? maxStorageBytes : -1;
        if (locMaxMainMemoryBytes < -1) {
            locMaxMainMemoryBytes = -1;
        }
        if (locUseMainMemory && locMaxMainMemoryBytes == 0) {
            if (useTempFile) {
                locUseMainMemory = false;
            } else {
                locMaxMainMemoryBytes = locMaxStorageBytes;
            }
        }
        if (locUseMainMemory
            && locMaxStorageBytes > -1
            && (locMaxMainMemoryBytes == -1 || locMaxMainMemoryBytes > locMaxStorageBytes)
        ) {
            locMaxStorageBytes = locMaxMainMemoryBytes;
        }
        this.useMainMemory = locUseMainMemory;
        this.useTempFile = useTempFile;
        this.maxMainMemoryBytes = locMaxMainMemoryBytes;
        this.maxStorageBytes = locMaxStorageBytes;
    }

    public static MemoryUsageSetting SetupMainMemoryOnly() {
        return SetupMainMemoryOnly(-1);
    }

    public static MemoryUsageSetting SetupMainMemoryOnly(long maxMainMemoryBytes) {
        return new MemoryUsageSetting(true, false, maxMainMemoryBytes, maxMainMemoryBytes);
    }

    public static MemoryUsageSetting SetupTempFileOnly() {
        return SetupTempFileOnly(-1);
    }

    public static MemoryUsageSetting SetupTempFileOnly(long maxStorageBytes) {
        return new MemoryUsageSetting(false, true, 0, maxStorageBytes);
    }

    public static MemoryUsageSetting SetupMixed(long maxMainMemoryBytes) {
        return SetupMixed(maxMainMemoryBytes, -1);
    }

    public static MemoryUsageSetting SetupMixed(long maxMainMemoryBytes, long maxStorageBytes) {
        return new MemoryUsageSetting(true, true, maxMainMemoryBytes, maxStorageBytes);
    }

    public MemoryUsageSetting SetTempDir(FileInfo tempDir) {
        this.tempDir = tempDir;
        return this;
    }

    public bool UsesMainMemory => this.useMainMemory;

    public bool UsesTempFile => this.useTempFile;

    public bool IsMainMemoryRestricted => this.maxMainMemoryBytes >= 0;

    public bool IsStorageRestricted => this.maxStorageBytes > 0;

    public long MaxMainMemoryBytes => this.maxMainMemoryBytes;

    public long MaxStorageBytes => this.maxStorageBytes;

    public FileInfo TempDir => this.tempDir;

    public override string ToString() {
        return this.useMainMemory
            ? (this.useTempFile
                    ? $"Mixed mode with max. of {this.maxMainMemoryBytes} main memory bytes{(IsStorageRestricted
      ? $" and max. of {this.maxStorageBytes} storage bytes" : " and unrestricted scratch file size")}"
                    : (IsMainMemoryRestricted
                            ? $"Main memory only with max. of {this.maxMainMemoryBytes} bytes"
                            : "Main memory only with no size restriction"
                    )
            )
            : (IsStorageRestricted
                    ? $"Scratch file only with max. of {this.maxStorageBytes} bytes"
                    : "Scratch file only with no size restriction"
            );
    }
}
