// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationInk.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationInk : PDAnnotationMarkup {
    public const string SubType = "Ink";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationInk() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationInk(COSDictionary dict) : base(dict) { }

    public virtual float[][] InkList {
        get {
            var array = COSObject.GetCOSArray(COSName.Inklist);
            if (array != null) {
                var inkList = new float[array.Count][];
                for (int i = 0; i < array.Count; ++i) {
                    var base2 = array.GetObject(i);
                    if (base2 is COSArray) {
                        inkList[i] = ((COSArray)base2).ToFloatArray();
                    } else {
                        inkList[i] = new float[0];
                    }
                }
                return inkList;
            }
            return JavaCompat.NewJaggedArray<float>(0, 0);
        }
        set {
            if (value == null) {
                COSObject.RemoveItem(COSName.Inklist);
                return;
            }
            var array = new COSArray();
            foreach (var path in value) {
                var innerArray = new COSArray();
                innerArray.SetFloatArray(path);
                array.Add(innerArray);
            }
            COSObject.SetItem(COSName.Inklist, array);
        }
    }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDInkAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
