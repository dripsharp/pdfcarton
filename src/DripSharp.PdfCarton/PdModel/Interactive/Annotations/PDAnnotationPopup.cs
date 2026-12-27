// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationPopup.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationPopup : PDAnnotation {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDAnnotationPopup));

    public const string SubType = "Popup";

    public PDAnnotationPopup() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationPopup(COSDictionary field) : base(field) { }

    public virtual bool Open {
        get => COSObject.GetBoolean("Open", false);
        set => COSObject.SetBoolean("Open", value);
    }

    public virtual PDAnnotationMarkup Parent {
        get {
            try {
                var ann = PDAnnotation.CreateAnnotation(
                    COSObject.GetDictionaryObject(COSName.Parent, COSName.P)
                );
                if (ann is not PDAnnotationMarkup) {
                    LOG.LogError(
                        "parent annotation is of type {Name} but should be of type PDAnnotationMarkup",
                        ((object)ann).GetType().Name
                    );
                    return null;
                }
                return (PDAnnotationMarkup)ann;
            } catch (IOException ioe) {
                LOG.LogDebug(ioe, "An exception while trying to get the parent markup - ignoring");
                return null;
            }
        }
        set => COSObject.SetItem(COSName.Parent, value.COSObject);
    }
}
