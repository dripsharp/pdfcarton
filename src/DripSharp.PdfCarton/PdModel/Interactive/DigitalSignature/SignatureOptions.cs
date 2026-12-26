// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/SignatureOptions.java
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
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class SignatureOptions : IDisposable {
    COSDocument visualSignature = null;

    int preferredSignatureSize = default;

    int pageNo = default;

    IRandomAccessRead pdfSource = null;

    public const int DefaultSignatureSize = 9472;

    public SignatureOptions() {
        this.pageNo = 0;
    }

    public virtual int Page {
        get => this.pageNo;
        set => this.pageNo = value;
    }

    public virtual void SetVisualSignature(FileInfo file) {
        InitFromRandomAccessRead(new RandomAccessReadBufferedFile(file));
    }

    public virtual void SetVisualSignature(Stream @is) {
        InitFromRandomAccessRead(new RandomAccessReadBuffer(@is));
    }

    void InitFromRandomAccessRead(IRandomAccessRead rar) {
        this.pdfSource = rar;
        var parser = new PDFParser(this.pdfSource);
        this.visualSignature = parser.Parse().Document;
    }

    public virtual void SetVisualSignature(PDVisibleSigProperties visSignatureProperties) {
        SetVisualSignature(visSignatureProperties.VisibleSignature);
    }

    public virtual COSDocument VisualSignature => this.visualSignature;

    public virtual int PreferredSignatureSize {
        get => this.preferredSignatureSize;
        set {
            if (value > 0) {
                this.preferredSignatureSize = value;
            }
        }
    }

    public virtual void Dispose() {
        try {
            if (this.visualSignature != null) {
                this.visualSignature.Dispose();
            }
        } finally {
            if (this.pdfSource != null) {
                this.pdfSource.Dispose();
            }
        }
    }
}
