// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/taggedpdf/PDArtifactMarkedContent.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.TaggedPdf;

public class PDArtifactMarkedContent : PDMarkedContent {
    public PDArtifactMarkedContent(COSDictionary properties)
        : base(COSName.Artifact, properties) { }

    public virtual string Type => Properties.GetNameAsString(COSName.Type);

    public virtual PDRectangle BBox {
        get {
            var a = Properties.GetCOSArray(COSName.Bbox);
            return a != null ? new PDRectangle(a) : (PDRectangle)null;
        }
    }

    public virtual bool IsTopAttached => IsAttached("Top");

    public virtual bool IsBottomAttached => IsAttached("Bottom");

    public virtual bool IsLeftAttached => IsAttached("Left");

    public virtual bool IsRightAttached => IsAttached("Right");

    public virtual string Subtype => Properties.GetNameAsString(COSName.Subtype);

    bool IsAttached(string edge) {
        var a = Properties.GetCOSArray(COSName.Attached);
        if (a != null) {
            for (int i = 0; i < a.Count; i++) {
                if (edge == a.GetName(i)) {
                    return true;
                }
            }
        }
        return false;
    }
}
