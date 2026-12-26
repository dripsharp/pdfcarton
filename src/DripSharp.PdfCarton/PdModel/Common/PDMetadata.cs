// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDMetadata.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDMetadata : PDStream {
    public PDMetadata(PDDocument document) : base(document) {
        COSObject.SetName(COSName.Type, "Metadata");
        COSObject.SetName(COSName.Subtype, "XML");
    }

    public PDMetadata(PDDocument doc, Stream str) : base(doc, str) {
        COSObject.SetName(COSName.Type, "Metadata");
        COSObject.SetName(COSName.Subtype, "XML");
    }

    public PDMetadata(COSStream str) : base(str) { }

    public virtual Stream ExportXMPMetadata() {
        return CreateInputStream();
    }

    public virtual void ImportXMPMetadata(byte[] xmp) {
        using (var os = CreateOutputStream()) {
            os.Write(xmp, 0, xmp.Length);
        }
    }
}
