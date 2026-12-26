// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDListBox.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public sealed class PDListBox : PDChoice {
    public PDListBox(PDAcroForm acroForm) : base(acroForm) { }

    internal PDListBox(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public int TopIndex => COSObject.GetInt(COSName.Ti, 0);

    public void SetTopIndex(int? topIndex) {
        if (topIndex != null) {
            COSObject.SetInt(COSName.Ti, topIndex.Value);
        } else {
            COSObject.RemoveItem(COSName.Ti);
        }
    }

    internal override void ConstructAppearances() {
        AppearanceGeneratorHelper apHelper;
        apHelper = new AppearanceGeneratorHelper(this);
        apHelper.SetAppearanceValue("");
    }
}
