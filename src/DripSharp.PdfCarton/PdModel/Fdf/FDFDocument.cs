// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFDocument.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFDocument : IDisposable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(FDFDocument));

    readonly COSDocument document = null;

    readonly IRandomAccessRead fdfSource = null;

    public FDFDocument() {
        this.fdfSource = null;
        this.document = new COSDocument();
        this.document.DocumentState.SetParsing(false);
        this.document.Version = 1.2F;
        this.document.Trailer = new COSDictionary();
        var catalog = new FDFCatalog();
        Catalog = catalog;
    }

    public FDFDocument(COSDocument doc) : this(doc, (IRandomAccessRead)null) { }

    public FDFDocument(COSDocument doc, IRandomAccessRead source) {
        this.document = doc;
        this.document.DocumentState.SetParsing(false);
        this.fdfSource = source;
    }

    public FDFDocument(XmlDocument doc) : this() {
        var xfdf = doc.DocumentElement;
        if (xfdf.Name != "xfdf") {
            throw new IOException(
                $"Error while importing xfdf document, root should be 'xfdf' and not '{xfdf.Name}'"
            );
        }
        var cat = new FDFCatalog(xfdf);
        Catalog = cat;
    }

    public virtual void WriteXML(TextWriter output) {
        output.Write("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
        output.Write("<xfdf xmlns=\"http://ns.adobe.com/xfdf/\" xml:space=\"preserve\">\n");
        Catalog.WriteXML(output);
        output.Write("</xfdf>\n");
    }

    public virtual COSDocument Document => this.document;

    public virtual FDFCatalog Catalog {
        get {
            FDFCatalog retval = null;
            var trailer = this.document.Trailer;
            var root = trailer.GetCOSDictionary(COSName.Root);
            if (root == null) {
                retval = new FDFCatalog();
                Catalog = retval;
            } else {
                retval = new FDFCatalog(root);
            }
            return retval;
        }
        set {
            var trailer = this.document.Trailer;
            trailer.SetItem(COSName.Root, value);
        }
    }

    public virtual void Save(FileInfo fileName) {
        using (var fos = JavaCompat.OpenFileOutput(fileName)) {
            Save(fos);
        }
    }

    public virtual void Save(string fileName) {
        Save(JavaCompat.NewJavaFile(fileName));
    }

    public virtual void Save(Stream output) {
        var writer = new COSWriter(output);
        writer.Write(this);
    }

    public virtual void SaveXFDF(FileInfo fileName) {
        using (TextWriter writer =
            new StreamWriter(JavaCompat.OpenFileOutput(fileName), JavaStandardCharsets.UTF8)
        ) {
            SaveXFDF(writer);
        }
    }

    public virtual void SaveXFDF(string fileName) {
        SaveXFDF(JavaCompat.NewJavaFile(fileName));
    }

    public virtual void SaveXFDF(TextWriter output) {
        try {
            WriteXML(output);
        } finally {
            if (output != null) {
                output.Dispose();
            }
        }
    }

    public virtual void Dispose() {
        if (!this.document.IsClosed) {
            IOException firstException = null;
            firstException =
                IOUtils.CloseAndLogException(this.document, LOG, "COSDocument", firstException);
            if (this.fdfSource != null) {
                firstException = IOUtils.CloseAndLogException(
                    this.fdfSource,
                    LOG,
                    "RandomAccessRead pdfSource",
                    firstException
                );
            }
            if (firstException != null) {
                throw firstException;
            }
        }
    }
}
