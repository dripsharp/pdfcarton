// Mechanically translated from: org/apache/pdfbox/pdfparser/FDFParser.java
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
using DripSharp.PdfCarton.PdModel.Fdf;

namespace DripSharp.PdfCarton.PdfParser;

public class FDFParser : COSParser {
    public FDFParser(IRandomAccessRead source) : base(source) { }

    void InitialParse() {
        var trailer = RetrieveTrailer();
        var root = trailer.GetCOSDictionary(COSName.Root);
        if (root == null) {
            throw new IOException("Missing root object specification in trailer.");
        }
        base.InitialParseDone = true;
    }

    public virtual FDFDocument Parse() {
        bool exceptionOccurred = true;
        try {
            if (!ParseFDFHeader()) {
                throw new IOException("Error: Header doesn't contain versioninfo");
            }
            InitialParse();
            var fdfDocument = new FDFDocument(base.Document, base.Source);
            exceptionOccurred = false;
            return fdfDocument;
        } catch (Exception e) when (e is not IOException && ExceptionFilters.CanHandle(e)) {
            throw new IOException(
                $"Error ({e.GetType().Name}) while parsing the FDF: {e.Message}",
                e
            );
        } finally {
            if (exceptionOccurred && base.Document != null) {
                IOUtils.CloseQuietly(base.Document);
                base.Document = null;
            }
        }
    }
}
