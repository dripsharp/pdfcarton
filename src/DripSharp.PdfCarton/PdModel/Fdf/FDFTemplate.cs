// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFTemplate.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFTemplate : ICOSObjectable {
    readonly COSDictionary template = null;

    public FDFTemplate() {
        this.template = new COSDictionary();
    }

    public FDFTemplate(COSDictionary t) {
        this.template = t;
    }

    public virtual COSDictionary COSObject => this.template;

    public virtual FDFNamedPageReference TemplateReference {
        get {
            var dict = this.template.GetCOSDictionary(COSName.Tref);
            return dict != null ? new FDFNamedPageReference(dict) : (FDFNamedPageReference)null;
        }
        set => this.template.SetItem(COSName.Tref, value);
    }

    public virtual IList<FDFField> Fields {
        get {
            var array = this.template.GetCOSArray(COSName.Fields);
            if (array != null) {
                IList<FDFField> fields = new List<FDFField>(array.Count);
                for (int i = 0; i < array.Count; i++) {
                    fields.Add(new FDFField((COSDictionary)array.GetObject(i)));
                }
                return new COSArrayList<FDFField>(fields, array);
            }
            return null;
        }
        set => this.template.SetItem(COSName.Fields, new COSArray(value));
    }

    public virtual bool ShouldRename {
        get => this.template.GetBoolean(COSName.Rename, false);
        set => this.template.SetBoolean(COSName.Rename, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
