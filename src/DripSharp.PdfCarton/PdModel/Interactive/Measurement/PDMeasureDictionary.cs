// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/measurement/PDMeasureDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Measurement;

public class PDMeasureDictionary : ICOSObjectable {
    public const string TypeValue = "Measure";

    readonly COSDictionary measureDictionary = null;

    protected internal PDMeasureDictionary() {
        this.measureDictionary = new COSDictionary();
        COSObject.SetName(COSName.Type, TypeValue);
    }

    public PDMeasureDictionary(COSDictionary dictionary) {
        this.measureDictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.measureDictionary;

    public virtual string Type => TypeValue;

    public virtual string Subtype {
        get =>
            COSObject.GetNameAsString(COSName.Subtype, PDRectlinearMeasureDictionary.SubtypeValue);
        protected internal set => COSObject.SetName(COSName.Subtype, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
