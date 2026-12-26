// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/visible/PDVisibleSigProperties.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature.Visible;

public class PDVisibleSigProperties {
    string signerName = null;

    string signerLocation = null;

    string signatureReason = null;

    bool visualSignEnabled = default;

    int page = default;

    int preferredSize = default;

    Stream visibleSignature = null;

    PDVisibleSignDesigner pdVisibleSignature = null;

    public virtual void BuildSignature() {
        IPDFTemplateBuilder builder = new PDVisibleSigBuilder();
        var creator = new PDFTemplateCreator(builder);
        VisibleSignature = creator.BuildPDF(PdVisibleSignature);
    }

    public virtual string SignerName => this.signerName;

    public virtual PDVisibleSigProperties SetSignerName(string signerName) {
        this.signerName = signerName;
        return this;
    }

    public virtual string SignerLocation => this.signerLocation;

    public virtual PDVisibleSigProperties SetSignerLocation(string signerLocation) {
        this.signerLocation = signerLocation;
        return this;
    }

    public virtual string SignatureReason => this.signatureReason;

    public virtual PDVisibleSigProperties SetSignatureReason(string signatureReason) {
        this.signatureReason = signatureReason;
        return this;
    }

    public virtual int Page => this.page;

    public virtual PDVisibleSigProperties SetPage(int page) {
        this.page = page;
        return this;
    }

    public virtual int PreferredSize => this.preferredSize;

    public virtual PDVisibleSigProperties SetPreferredSize(int preferredSize) {
        this.preferredSize = preferredSize;
        return this;
    }

    public virtual bool IsVisualSignEnabled => this.visualSignEnabled;

    public virtual PDVisibleSigProperties SetVisualSignEnabled(bool visualSignEnabled) {
        this.visualSignEnabled = visualSignEnabled;
        return this;
    }

    public virtual PDVisibleSignDesigner PdVisibleSignature => this.pdVisibleSignature;

    public virtual PDVisibleSigProperties SetPdVisibleSignature(PDVisibleSignDesigner pdVisibleSignature) {
        this.pdVisibleSignature = pdVisibleSignature;
        return this;
    }

    public virtual Stream VisibleSignature {
        get => this.visibleSignature;
        set => this.visibleSignature = value;
    }
}
