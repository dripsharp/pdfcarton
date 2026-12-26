// Mechanically translated from: org/apache/pdfbox/Loader.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton;

public class Loader {
    Loader() { }

    public static FDFDocument LoadFDF(string filename) {
        return LoadFDF(JavaCompat.NewJavaFile(filename));
    }

    public static FDFDocument LoadFDF(FileInfo file) {
        IRandomAccessRead raFile = null;
        try {
            raFile = new RandomAccessReadBufferedFile(file);
            var parser = new FDFParser(raFile);
            return parser.Parse();
        } catch (IOException) {
            IOUtils.CloseQuietly(raFile);
            throw;
        }
    }

    public static FDFDocument LoadFDF(Stream input) {
        using (IRandomAccessRead readBuffer = new RandomAccessReadBuffer(input)) {
            var parser = new FDFParser(readBuffer);
            return parser.Parse();
        }
    }

    public static FDFDocument LoadXFDF(string filename) {
        return LoadXFDF(JavaCompat.NewJavaFile(filename));
    }

    public static FDFDocument LoadXFDF(FileInfo file) {
        using (Stream @is = new BufferedStream(JavaCompat.OpenFileInput(file))) {
            return LoadXFDF(@is);
        }
    }

    public static FDFDocument LoadXFDF(Stream input) {
        return new FDFDocument(XMLUtil.Parse(input));
    }

    public static PDDocument LoadPDF(byte[] input) {
        return LoadPDF(input, "");
    }

    public static PDDocument LoadPDF(byte[] input, string password) {
        return LoadPDF(input, password, (Stream)null, (string)null);
    }

    public static PDDocument LoadPDF(byte[] input, string password, Stream keyStore, string alias) {
        return LoadPDF(input, password, keyStore, alias, IOUtils.CreateMemoryOnlyStreamCache());
    }

    public static PDDocument LoadPDF(
        byte[] input,
        string password,
        Stream keyStore,
        string alias,
        StreamCacheCreateFunction streamCacheCreateFunction
    ) {
        IRandomAccessRead source = null;
        try {
            source = new RandomAccessReadBuffer(input);
            var parser =
                new PDFParser(source, password, keyStore, alias, streamCacheCreateFunction);
            return parser.Parse();
        } catch (IOException) {
            IOUtils.CloseQuietly(source);
            throw;
        }
    }

    public static PDDocument LoadPDF(FileInfo file) {
        return LoadPDF(file, "", IOUtils.CreateMemoryOnlyStreamCache());
    }

    public static PDDocument LoadPDF(
        FileInfo file,
        StreamCacheCreateFunction streamCacheCreateFunction
    ) {
        return LoadPDF(file, "", (Stream)null, (string)null, streamCacheCreateFunction);
    }

    public static PDDocument LoadPDF(FileInfo file, string password) {
        return LoadPDF(
            file,
            password,
            (Stream)null,
            (string)null,
            IOUtils.CreateMemoryOnlyStreamCache()
        );
    }

    public static PDDocument LoadPDF(
        FileInfo file,
        string password,
        StreamCacheCreateFunction streamCacheCreateFunction
    ) {
        return LoadPDF(file, password, (Stream)null, (string)null, streamCacheCreateFunction);
    }

    public static PDDocument LoadPDF(
        FileInfo file,
        string password,
        Stream keyStore,
        string alias
    ) {
        return LoadPDF(file, password, keyStore, alias, IOUtils.CreateMemoryOnlyStreamCache());
    }

    public static PDDocument LoadPDF(
        FileInfo file,
        string password,
        Stream keyStore,
        string alias,
        StreamCacheCreateFunction streamCacheCreateFunction
    ) {
        IRandomAccessRead raFile = null;
        try {
            raFile = new RandomAccessReadBufferedFile(file);
            return LoadPDF(raFile, password, keyStore, alias, streamCacheCreateFunction);
        } catch (IOException) {
            IOUtils.CloseQuietly(raFile);
            throw;
        }
    }

    public static PDDocument LoadPDF(IRandomAccessRead randomAccessRead) {
        return LoadPDF(
            randomAccessRead,
            "",
            (Stream)null,
            (string)null,
            IOUtils.CreateMemoryOnlyStreamCache()
        );
    }

    public static PDDocument LoadPDF(
        IRandomAccessRead randomAccessRead,
        StreamCacheCreateFunction streamCacheCreateFunction
    ) {
        return LoadPDF(randomAccessRead, "", (Stream)null, (string)null, streamCacheCreateFunction);
    }

    public static PDDocument LoadPDF(IRandomAccessRead randomAccessRead, string password) {
        return LoadPDF(
            randomAccessRead,
            password,
            (Stream)null,
            (string)null,
            IOUtils.CreateMemoryOnlyStreamCache()
        );
    }

    public static PDDocument LoadPDF(
        IRandomAccessRead randomAccessRead,
        string password,
        Stream keyStore,
        string alias
    ) {
        return LoadPDF(
            randomAccessRead,
            password,
            keyStore,
            alias,
            IOUtils.CreateMemoryOnlyStreamCache()
        );
    }

    public static PDDocument LoadPDF(
        IRandomAccessRead randomAccessRead,
        string password,
        StreamCacheCreateFunction streamCacheCreateFunction
    ) {
        return LoadPDF(
            randomAccessRead,
            password,
            (Stream)null,
            (string)null,
            streamCacheCreateFunction
        );
    }

    public static PDDocument LoadPDF(
        IRandomAccessRead randomAccessRead,
        string password,
        Stream keyStore,
        string alias,
        StreamCacheCreateFunction streamCacheCreateFunction
    ) {
        var parser =
            new PDFParser(randomAccessRead, password, keyStore, alias, streamCacheCreateFunction);
        return parser.Parse();
    }
}
