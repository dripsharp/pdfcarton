// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDComboBox.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDComboBox : PDChoice {
    const int FLAG_EDIT = 1 << 18;

    public PDComboBox(PDAcroForm acroForm) : base(acroForm) {
        IsCombo = true;
    }

    internal PDComboBox(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public bool IsEdit {
        get => COSObject.GetFlag(COSName.Ff, FLAG_EDIT);
        set => COSObject.SetFlag(COSName.Ff, FLAG_EDIT, value);
    }

    internal override void ConstructAppearances() {
        AppearanceGeneratorHelper apHelper;
        apHelper = new AppearanceGeneratorHelper(this);
        var values = Value;
        if (values.Count > 0) {
            if (HasSeparateExportAndDisplayValues) {
                var displayValues = OptionsDisplayValues;
                var index = JavaCompat.ListIndexOf(Options, values[0]);
                if (index != -1 && index < displayValues.Count) {
                    apHelper.SetAppearanceValue(displayValues[index]);
                    return;
                }
            }
            apHelper.SetAppearanceValue(values[0]);
        } else {
            apHelper.SetAppearanceValue("");
        }
    }
}
