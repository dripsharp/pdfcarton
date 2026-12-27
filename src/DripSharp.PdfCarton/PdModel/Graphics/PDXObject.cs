// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/PDXObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics;

public class PDXObject : ICOSObjectable {
    readonly PDStream stream = null;

    public static PDXObject CreateXObject(COSBase @base, PDResources resources) {
        if (@base == null) {
            return null;
        }
        if (@base is not COSStream) {
            throw new IOException(
                $"Unexpected object type: {JavaCompat.ClassName(((object)@base).GetType(),
        "DripSharp.PdfCarton", "org.apache.pdfbox")}"
            );
        }
        var stream = (COSStream)@base;
        var subtype = stream.GetNameAsString(COSName.Subtype);
        if (COSName.Image.Value == subtype) {
            return new PDImageXObject(new PDStream(stream), resources);
        } else {
            if (COSName.Form.Value == subtype) {
                IResourceCache cache = resources != null ? resources.ResourceCache : (IResourceCache)null;
                var group = stream.GetCOSDictionary(COSName.Group);
                if (group != null && COSName.Transparency.Equals(group.GetCOSName(COSName.S))) {
                    return new PDTransparencyGroup(stream, cache);
                }
                return new PDFormXObject(stream, cache);
            } else {
                if (COSName.Ps.Value == subtype) {
                    return new PDPostScriptXObject(stream);
                } else {
                    throw new IOException($"Invalid XObject Subtype: {subtype}");
                }
            }
        }
    }

    protected internal PDXObject(COSStream stream, COSName subtype) {
        this.stream = new PDStream(stream);
        stream.SetName(COSName.Type, COSName.Xobject.Value);
        stream.SetName(COSName.Subtype, subtype.Value);
    }

    protected internal PDXObject(PDStream stream, COSName subtype) {
        this.stream = stream;
        stream.COSObject.SetName(COSName.Type, COSName.Xobject.Value);
        stream.COSObject.SetName(COSName.Subtype, subtype.Value);
    }

    protected internal PDXObject(PDDocument document, COSName subtype) {
        this.stream = new PDStream(document);
        this.stream.COSObject.SetName(COSName.Type, COSName.Xobject.Value);
        this.stream.COSObject.SetName(COSName.Subtype, subtype.Value);
    }

    public COSStream COSObject => this.stream.COSObject;

    public PDStream Stream => this.stream;

    COSBase ICOSObjectable.COSObject => COSObject;
}
