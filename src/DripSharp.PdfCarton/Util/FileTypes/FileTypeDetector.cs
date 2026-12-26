// Mechanically translated from: org/apache/pdfbox/util/filetypedetector/FileTypeDetector.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util.FileTypes;

public sealed class FileTypeDetector {
    // Nullable, because the trie tells nodes without a value by null.
    static readonly ByteTrie<FileType?> root = null;

    static FileTypeDetector() {
        root = new ByteTrie<FileType?>();
        root.SetDefaultValue(FileType.Unknown);
        var iiBytes = JavaCompat.StringGetBytes("II", JavaStandardCharsets.ISO88591);
        var mmBytes = JavaCompat.StringGetBytes("MM", JavaStandardCharsets.ISO88591);
        root.AddPath(FileType.Jpeg, new byte[] { (byte)0xFF, (byte)0xD8 });
        root.AddPath(FileType.Tiff, iiBytes, new byte[] { (byte)42, (byte)0 });
        root.AddPath(FileType.Tiff, mmBytes, new byte[] { (byte)0, (byte)42 });
        root.AddPath(
            FileType.Psd,
            JavaCompat.StringGetBytes("8BPS", JavaStandardCharsets.ISO88591)
        );
        root.AddPath(
            FileType.Png,
            new byte[] {
                (byte)0x89,
                (byte)80,
                (byte)78,
                (byte)71,
                (byte)13,
                (byte)10,
                (byte)26,
                (byte)10,
                (byte)0,
                (byte)0,
                (byte)0,
                (byte)13,
                (byte)73,
                (byte)72,
                (byte)68,
                (byte)82,
            }
        );
        root.AddPath(FileType.Bmp, JavaCompat.StringGetBytes("BM", JavaStandardCharsets.ISO88591));
        root.AddPath(
            FileType.Gif,
            JavaCompat.StringGetBytes("GIF87a", JavaStandardCharsets.ISO88591)
        );
        root.AddPath(
            FileType.Gif,
            JavaCompat.StringGetBytes("GIF89a", JavaStandardCharsets.ISO88591)
        );
        root.AddPath(FileType.Ico, new byte[] { (byte)0, (byte)0, (byte)1, (byte)0 });
        root.AddPath(FileType.Pcx, new byte[] { (byte)10, (byte)0, (byte)1 });
        root.AddPath(FileType.Pcx, new byte[] { (byte)10, (byte)2, (byte)1 });
        root.AddPath(FileType.Pcx, new byte[] { (byte)10, (byte)3, (byte)1 });
        root.AddPath(FileType.Pcx, new byte[] { (byte)10, (byte)5, (byte)1 });
        root.AddPath(
            FileType.Riff,
            JavaCompat.StringGetBytes("RIFF", JavaStandardCharsets.ISO88591)
        );
        root.AddPath(
            FileType.Crw,
            iiBytes,
            new byte[] { (byte)26, (byte)0, (byte)0, (byte)0 },
            JavaCompat.StringGetBytes("HEAPCCDR", JavaStandardCharsets.ISO88591)
        );
        root.AddPath(
            FileType.Cr2,
            iiBytes,
            new byte[] {
                (byte)42,
                (byte)0,
                (byte)16,
                (byte)0,
                (byte)0,
                (byte)0,
                (byte)67,
                (byte)82,
            }
        );
        root.AddPath(
            FileType.Nef,
            mmBytes,
            new byte[] { (byte)0, (byte)42, (byte)0, (byte)0, (byte)0, (byte)0x80, (byte)0 }
        );
        root.AddPath(
            FileType.Orf,
            JavaCompat.StringGetBytes("IIRO", JavaStandardCharsets.ISO88591),
            new byte[] { (byte)8, (byte)0 }
        );
        root.AddPath(
            FileType.Orf,
            JavaCompat.StringGetBytes("IIRS", JavaStandardCharsets.ISO88591),
            new byte[] { (byte)8, (byte)0 }
        );
        root.AddPath(
            FileType.Raf,
            JavaCompat.StringGetBytes("FUJIFILMCCD-RAW", JavaStandardCharsets.ISO88591)
        );
        root.AddPath(FileType.Rw2, iiBytes, new byte[] { (byte)85, (byte)0 });
    }

    FileTypeDetector() { }

    public static FileType DetectFileType(BufferedStream inputStream) {
        if (!JavaCompat.InputStreamMarkSupported(inputStream)) {
            throw new IOException("Stream must support mark/reset");
        }
        var maxByteCount = root.MaxDepth;
        JavaCompat.InputStreamMark(inputStream, maxByteCount);
        var bytes = new byte[maxByteCount];
        var bytesRead = JavaCompat.InputStreamRead(inputStream, bytes);
        if (bytesRead == -1) {
            throw new IOException("Stream ended before file's magic number could be determined.");
        }
        JavaCompat.InputStreamReset(inputStream);
        return root.Find(bytes).Value;
    }

    public static FileType DetectFileType(byte[] fileBytes) {
        return root.Find(fileBytes).Value;
    }
}
