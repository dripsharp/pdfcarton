// Mechanically translated from: org/apache/pdfbox/pdfparser/PDFParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfParser;

public class PDFParser : COSParser {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFParser));

    public PDFParser(IRandomAccessRead source) : this(source, "") { }

    public PDFParser(IRandomAccessRead source, string decryptionPassword)
        : this(source, decryptionPassword, (Stream)null, (string)null) { }

    public PDFParser(
        IRandomAccessRead source,
        string decryptionPassword,
        Stream keyStore,
        string alias
    )
        : this(source, decryptionPassword, keyStore, alias, (StreamCacheCreateFunction)null) { }

    public PDFParser(
        IRandomAccessRead source,
        string decryptionPassword,
        Stream keyStore,
        string alias,
        StreamCacheCreateFunction streamCacheCreateFunction
    )
        : base(source, decryptionPassword, keyStore, alias, streamCacheCreateFunction) { }

    protected internal virtual void InitialParse() {
        var trailer = RetrieveTrailer();
        var root = trailer.GetCOSDictionary(COSName.Root);
        if (root == null) {
            throw new IOException("Missing root object specification in trailer.");
        }
        if (IsLenient && !root.ContainsKey(COSName.Type)) {
            root.SetItem(COSName.Type, COSName.Catalog);
        }
        CheckPages(root);
        base.Document.SetDecrypted();
        base.InitialParseDone = true;
        var pages = root.GetCOSDictionary(COSName.Pages);
        if (pages != null) {
            new PDPageTree(pages).CheckNumberOfPages();
        }
    }

    public virtual PDDocument Parse() {
        return Parse(true);
    }

    public virtual PDDocument Parse(bool lenient) {
        IsLenient = lenient;
        bool exceptionOccurred = true;
        try {
            if (!ParsePDFHeader() && !ParseFDFHeader()) {
                if (lenient) {
                    LOG.LogWarning("Error: Header doesn't contain versioninfo");
                } else {
                    throw new IOException("Error: Header doesn't contain versioninfo");
                }
            }
            if (!base.InitialParseDone) {
                InitialParse();
            }
            var pdDocument = CreateDocument();
            pdDocument.SetEncryptionDictionary(Encryption);
            exceptionOccurred = false;
            return pdDocument;
        } catch (Exception e) when (e is not IOException && ExceptionFilters.CanHandle(e)) {
            throw new IOException(
                $"Error ({e.GetType().Name}) while parsing the PDF: {e.Message}",
                e
            );
        } finally {
            if (exceptionOccurred && base.Document != null) {
                IOUtils.CloseQuietly(base.Document);
                base.Document = null;
            }
        }
    }

    protected internal virtual PDDocument CreateDocument() {
        return new PDDocument(base.Document, base.Source, AccessPermission);
    }

    public static PDDocument Load(FileInfo file) {
        return Loader.LoadPDF(file);
    }

    public static PDDocument Load(FileInfo file, string password) {
        return Loader.LoadPDF(file, password);
    }
}
