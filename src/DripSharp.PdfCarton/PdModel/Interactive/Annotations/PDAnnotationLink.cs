// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationLink.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationLink : PDAnnotation {
    public const string HighlightModeNone = "N";

    public const string HighlightModeInvert = "I";

    public const string HighlightModeOutline = "O";

    public const string HighlightModePush = "P";

    public const string SubType = "Link";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationLink() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationLink(COSDictionary field) : base(field) { }

    public virtual PDAction Action {
        get {
            var action = COSObject.GetCOSDictionary(COSName.A);
            return action != null ? PDActionFactory.CreateAction(action) : (PDAction)null;
        }
        set => COSObject.SetItem(COSName.A, value);
    }

    public virtual PDBorderStyleDictionary BorderStyle {
        get {
            var bs = COSObject.GetCOSDictionary(COSName.Bs);
            return bs != null ? new PDBorderStyleDictionary(bs) : (PDBorderStyleDictionary)null;
        }
        set => COSObject.SetItem(COSName.Bs, value);
    }

    public virtual PDDestination Destination {
        get => PDDestination.Create(COSObject.GetDictionaryObject(COSName.Dest));
        set => COSObject.SetItem(COSName.Dest, value);
    }

    public virtual string HighlightMode {
        get => COSObject.GetNameAsString(COSName.H, HighlightModeInvert);
        set => COSObject.SetName(COSName.H, value);
    }

    public virtual PDActionURI PreviousURI {
        get {
            var previousURI = COSObject.GetCOSDictionary(COSName.Pa);
            return previousURI != null ? new PDActionURI(previousURI) : (PDActionURI)null;
        }
        set => COSObject.SetItem(COSName.Pa, value);
    }

    public virtual float[] QuadPoints {
        get {
            var array = COSObject.GetCOSArray(COSName.Quadpoints);
            return array != null ? array.ToFloatArray() : (float[])null;
        }
        set {
            var newQuadPoints = new COSArray();
            newQuadPoints.SetFloatArray(value);
            COSObject.SetItem(COSName.Quadpoints, newQuadPoints);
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
            var appearanceHandler = new PDLinkAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
