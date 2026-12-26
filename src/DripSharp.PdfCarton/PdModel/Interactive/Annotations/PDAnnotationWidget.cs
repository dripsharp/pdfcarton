// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationWidget.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Form;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationWidget : PDAnnotation {
    public const string SubType = "Widget";

    public PDAnnotationWidget() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationWidget(COSDictionary field) : base(field) {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public virtual string HighlightingMode {
        get => COSObject.GetNameAsString(COSName.H, "I");
        set {
            if (value == null
                || "N" == value
                || "I" == value
                || "O" == value
                || "P" == value
                || "T" == value
            ) {
                COSObject.SetName(COSName.H, value);
            } else {
                throw new ArgumentException(
                    "Valid values for highlighting mode are 'N', 'N', 'O', 'P' or 'T'"
                );
            }
        }
    }

    public virtual PDAppearanceCharacteristicsDictionary AppearanceCharacteristics {
        get {
            var mk = COSObject.GetCOSDictionary(COSName.Mk);
            return mk != null
                ? new PDAppearanceCharacteristicsDictionary(mk)
                : (PDAppearanceCharacteristicsDictionary)null;
        }
        set => COSObject.SetItem(COSName.Mk, value);
    }

    public virtual PDAction Action {
        get {
            var action = COSObject.GetCOSDictionary(COSName.A);
            return action != null ? PDActionFactory.CreateAction(action) : (PDAction)null;
        }
        set => COSObject.SetItem(COSName.A, value);
    }

    public virtual PDAnnotationAdditionalActions Actions {
        get {
            var actions = COSObject.GetCOSDictionary(COSName.Aa);
            return actions != null
                ? new PDAnnotationAdditionalActions(actions)
                : (PDAnnotationAdditionalActions)null;
        }
        set => COSObject.SetItem(COSName.Aa, value);
    }

    public virtual PDBorderStyleDictionary BorderStyle {
        get {
            var bs = COSObject.GetCOSDictionary(COSName.Bs);
            return bs != null ? new PDBorderStyleDictionary(bs) : (PDBorderStyleDictionary)null;
        }
        set => COSObject.SetItem(COSName.Bs, value);
    }

    public virtual void SetParent(PDTerminalField field) {
        if (object.Equals(COSObject, field.COSObject)) {
            throw new ArgumentException(
                "setParent() is not to be called for a field that shares a dictionary with its only widget"
            );
        }
        COSObject.SetItem(COSName.Parent, field);
    }
}
