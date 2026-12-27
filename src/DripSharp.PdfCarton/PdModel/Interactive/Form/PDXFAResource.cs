// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDXFAResource.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDXFAResource : ICOSObjectable {
    readonly COSBase xfa = null;

    public PDXFAResource(COSBase xfaBase) {
        this.xfa = xfaBase;
    }

    public COSBase COSObject => this.xfa;

    public byte[] GetBytes() {
        if (COSObject is COSArray) {
            return GetBytesFromPacket((COSArray)COSObject);
        } else {
            if (this.xfa.COSObject is COSStream) {
                return GetBytesFromStream((COSStream)COSObject);
            }
        }
        return new byte[0];
    }

    static byte[] GetBytesFromPacket(COSArray cosArray) {
        using (var baos = new JavaByteArrayOutputStream()) {
            var limit = new CombinedDecodeLimit();
            for (int i = 1; i < cosArray.Count; i += 2) {
                var cosObj = cosArray.GetObject(i);
                if (cosObj is COSStream) {
                    var packet = (COSStream)cosObj.COSObject;
                    var bytes = GetBytesFromStream(packet);
                    limit.Add(packet, bytes.Length);
                    baos.Write(bytes, 0, bytes.Length);
                }
            }
            return baos.ToArray();
        }
    }

    static byte[] GetBytesFromStream(COSStream stream) {
        using (Stream @is = stream.CreateInputStream()) {
            return IOUtils.ToByteArray(@is);
        }
    }

    public XmlDocument Document => XMLUtil.Parse(JavaCompat.NewMemoryStream(GetBytes()), true);
}
