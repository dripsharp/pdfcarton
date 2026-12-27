// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFAnnotationText.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFAnnotationText : FDFAnnotation {
    public const string Subtype = "Text";

    public FDFAnnotationText() : base() {
        base.Annot.SetName(COSName.Subtype, Subtype);
    }

    public FDFAnnotationText(COSDictionary a) : base(a) { }

    public FDFAnnotationText(XmlElement element) : base(element) {
        base.Annot.SetName(COSName.Subtype, Subtype);
        var icon = element.GetAttribute("icon");
        if (icon != null && icon.Length != 0) {
            Icon = icon;
        }
        var state = element.GetAttribute("state");
        if (state != null && state.Length != 0) {
            var statemodel = element.GetAttribute("statemodel");
            if (statemodel != null && statemodel.Length != 0) {
                State = state;
                StateModel = statemodel;
            }
        }
    }

    public virtual string Icon {
        get => base.Annot.GetNameAsString(COSName.Name, PDAnnotationText.NameNote);
        set => base.Annot.SetName(COSName.Name, value);
    }

    public virtual string State {
        get => base.Annot.GetString(COSName.State);
        set => base.Annot.SetString(COSName.State, value);
    }

    public virtual string StateModel {
        get => base.Annot.GetString(COSName.StateModel);
        set => base.Annot.SetString(COSName.StateModel, value);
    }
}
