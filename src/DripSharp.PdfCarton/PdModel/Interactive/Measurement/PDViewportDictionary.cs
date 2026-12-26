// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/measurement/PDViewportDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Measurement;

public class PDViewportDictionary : ICOSObjectable {
    public const string TypeValue = "Viewport";

    readonly COSDictionary viewportDictionary = null;

    public PDViewportDictionary() {
        this.viewportDictionary = new COSDictionary();
    }

    public PDViewportDictionary(COSDictionary dictionary) {
        this.viewportDictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.viewportDictionary;

    public virtual string Type => TypeValue;

    public virtual PDRectangle BBox {
        get {
            var bbox = COSObject.GetCOSArray(COSName.Bbox);
            return bbox != null ? new PDRectangle(bbox) : (PDRectangle)null;
        }
        set => COSObject.SetItem(COSName.Bbox, value);
    }

    public virtual string Name {
        get => COSObject.GetNameAsString(COSName.Name);
        set => COSObject.SetName(COSName.Name, value);
    }

    public virtual PDMeasureDictionary Measure {
        get {
            var @base = COSObject.GetCOSDictionary(COSName.Measure);
            return @base != null ? new PDMeasureDictionary(@base) : (PDMeasureDictionary)null;
        }
        set => COSObject.SetItem(COSName.Measure, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
