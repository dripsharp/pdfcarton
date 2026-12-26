// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDRadioButton.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDRadioButton : PDButton {
    const int FLAG_NO_TOGGLE_TO_OFF = 1 << 14;

    public PDRadioButton(PDAcroForm acroForm) : base(acroForm) {
        COSObject.SetFlag(COSName.Ff, PDButton.FLAG_RADIO, true);
    }

    internal PDRadioButton(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public bool IsRadiosInUnison {
        get => COSObject.GetFlag(COSName.Ff, PDButton.FLAG_RADIOS_IN_UNISON);
        set => COSObject.SetFlag(COSName.Ff, PDButton.FLAG_RADIOS_IN_UNISON, value);
    }

    public int SelectedIndex {
        get {
            int idx = 0;
            foreach (var widget in Widgets) {
                if (!COSName.Off.Equals(widget.AppearanceState)) {
                    return idx;
                }
                idx++;
            }
            return -1;
        }
    }

    public IList<string> GetSelectedExportValues() {
        var exportValues = ExportValues;
        IList<string> selectedExportValues = new List<string>();
        if (exportValues.Count == 0) {
            selectedExportValues.Add(Value);
            return selectedExportValues;
        } else {
            var fieldValue = Value;
            int idx = 0;
            foreach (var onValue in GetOnValues()) {
                if (JavaCompat.StringCompareTo(onValue, fieldValue) == 0) {
                    selectedExportValues.Add(exportValues[idx]);
                }
                ++idx;
            }
            return selectedExportValues;
        }
    }
}
