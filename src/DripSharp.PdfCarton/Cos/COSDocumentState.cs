// Mechanically translated from: org/apache/pdfbox/cos/COSDocumentState.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Cos;

public class COSDocumentState {
    bool parsing = true;

    public virtual void SetParsing(bool parsing) {
        this.parsing = parsing;
    }

    public virtual bool IsAcceptingUpdates => !this.parsing;
}
