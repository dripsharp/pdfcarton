// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/SigningSupport.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.PdfWriter;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class SigningSupport : IDisposable, IExternalSigningSupport {
    COSWriter cosWriter = null;

    public SigningSupport(COSWriter cosWriter) {
        this.cosWriter = cosWriter;
    }

    public virtual Stream GetContent() {
        return this.cosWriter.GetDataToSign();
    }

    public virtual void SetSignature(byte[] signature) {
        this.cosWriter.WriteExternalSignature(signature);
    }

    public virtual void Dispose() {
        this.cosWriter = null;
    }
}
