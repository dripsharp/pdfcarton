// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDCheckBox.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDCheckBox : PDButton {
    public PDCheckBox(PDAcroForm acroForm) : base(acroForm) { }

    internal PDCheckBox(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public bool IsChecked => JavaCompat.StringCompareTo(Value, OnValue) == 0;

    public void Check() {
        SetValue(OnValue);
    }

    public void UnCheck() {
        SetValue(COSName.Off.Value);
    }

    public string OnValue {
        get {
            var widget = Widgets[0];
            var apDictionary = widget.Appearance;
            if (apDictionary != null) {
                var normalAppearance = apDictionary.NormalAppearance;
                if (normalAppearance != null) {
                    var entries = JavaCompat.MapKeySet(normalAppearance.GetSubDictionary());
                    foreach (var entry in entries) {
                        if (COSName.Off.CompareTo(entry) != 0) {
                            return entry.Value;
                        }
                    }
                }
            }
            return "";
        }
    }
}
