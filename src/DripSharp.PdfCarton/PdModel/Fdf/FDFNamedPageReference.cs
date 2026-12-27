// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFNamedPageReference.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFNamedPageReference : ICOSObjectable {
    readonly COSDictionary @ref = null;

    public FDFNamedPageReference() {
        this.@ref = new COSDictionary();
    }

    public FDFNamedPageReference(COSDictionary r) {
        this.@ref = r;
    }

    public virtual COSDictionary COSObject => this.@ref;

    public virtual string Name {
        get => this.@ref.GetString(COSName.Name);
        set => this.@ref.SetString(COSName.Name, value);
    }

    public virtual PDFileSpecification FileSpecification {
        get => PDFileSpecification.CreateFS(this.@ref.GetDictionaryObject(COSName.F));
        set => this.@ref.SetItem(COSName.F, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
