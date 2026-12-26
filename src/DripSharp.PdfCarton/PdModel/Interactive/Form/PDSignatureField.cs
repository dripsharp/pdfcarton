// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDSignatureField.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDSignatureField : PDTerminalField {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDSignatureField));

    public PDSignatureField(PDAcroForm acroForm) : base(acroForm) {
        COSObject.SetItem(COSName.Ft, COSName.Sig);
        var firstWidget = Widgets[0];
        firstWidget.IsLocked = true;
        firstWidget.IsPrinted = true;
        PartialName = GeneratePartialName();
    }

    internal PDSignatureField(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    string GeneratePartialName() {
        string fieldName = "Signature";
        ISet<string> nameSet = new HashSet<string>();
        JavaCompat.ForEach(AcroForm.FieldTree, (field) => nameSet.Add(field.PartialName));
        int i = 1;
        while (nameSet.Contains($"{fieldName}{i}")) {
            ++i;
        }
        return $"{fieldName}{i}";
    }

    public virtual PDSignature Signature => Value;

    public override void SetValue(string value) {
        throw new NotSupportedException(
            "Signature fields don't support setting the value as String - use setValue(PDSignature value) instead"
        );
    }

    public virtual PDSignature Value {
        get {
            var value = COSObject.GetCOSDictionary(COSName.V);
            return value != null ? new PDSignature(value) : (PDSignature)null;
        }
        set {
            COSObject.SetItem(COSName.V, value);
            ApplyChange();
        }
    }

    public virtual PDSignature DefaultValue {
        get {
            var value = COSObject.GetCOSDictionary(COSName.Dv);
            return value != null ? new PDSignature(value) : (PDSignature)null;
        }
        set => COSObject.SetItem(COSName.Dv, value);
    }

    public override string ValueAsString {
        get {
            var signature = Value;
            return signature != null ? JavaCompat.StringValueOf(signature) : "";
        }
    }

    public virtual PDSeedValue SeedValue {
        get {
            var dict = COSObject.GetCOSDictionary(COSName.Sv);
            return dict != null ? new PDSeedValue(dict) : (PDSeedValue)null;
        }
        set {
            if (value != null) {
                COSObject.SetItem(COSName.Sv, value);
            }
        }
    }

    internal override void ConstructAppearances() {
        var widget = Widgets[0];
        if (widget != null) {
            var rectangle = widget.Rectangle;
            if (rectangle == null
                || (JavaCompat.CompareFloat(rectangle.Height, 0) == 0
                    && JavaCompat.CompareFloat(rectangle.Width, 0) == 0
                )
                || widget.IsNoView
                || widget.IsHidden
            ) {
                return;
            }
            LOG.LogWarning(
                "Appearance generation for signature fields not implemented here. You need to generate/update that manually, see the CreateVisibleSignature*.java files in the examples subproject of the source code download"
            );
        }
    }
}
