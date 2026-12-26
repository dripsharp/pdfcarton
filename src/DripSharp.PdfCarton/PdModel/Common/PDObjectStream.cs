// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDObjectStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDObjectStream : PDStream {
    public PDObjectStream(COSStream str) : base(str) { }

    public static PDObjectStream CreateStream(PDDocument document) {
        var cosStream = document.Document.CreateCOSStream();
        var strm = new PDObjectStream(cosStream);
        strm.COSObject.SetItem(COSName.Type, COSName.ObjStm);
        return strm;
    }

    public virtual string Type => COSObject.GetNameAsString(COSName.Type);

    public virtual int NumberOfObjects {
        get => COSObject.GetInt(COSName.N, 0);
        set => COSObject.SetInt(COSName.N, value);
    }

    public virtual int FirstByteOffset {
        get => COSObject.GetInt(COSName.First, 0);
        set => COSObject.SetInt(COSName.First, value);
    }

    public virtual PDObjectStream Extends {
        get {
            var stream = COSObject.GetCOSStream(COSName.Extends);
            return stream != null ? new PDObjectStream(stream) : (PDObjectStream)null;
        }
        set => COSObject.SetItem(COSName.Extends, value);
    }
}
