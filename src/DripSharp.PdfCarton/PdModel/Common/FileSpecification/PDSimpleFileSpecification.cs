// Mechanically translated from: org/apache/pdfbox/pdmodel/common/filespecification/PDSimpleFileSpecification.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common.FileSpecification;

public class PDSimpleFileSpecification : PDFileSpecification {
    COSString file = null;

    public PDSimpleFileSpecification() {
        this.file = new COSString("");
    }

    public PDSimpleFileSpecification(COSString fileName) {
        this.file = fileName;
    }

    public override string File {
        get => this.file.String;
        set => this.file = new COSString(value);
    }

    public override COSBase COSObject => this.file;
}
