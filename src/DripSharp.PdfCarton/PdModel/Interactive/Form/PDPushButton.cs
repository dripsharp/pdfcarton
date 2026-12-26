// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/PDPushButton.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDPushButton : PDButton {
    public PDPushButton(PDAcroForm acroForm) : base(acroForm) {
        COSObject.SetFlag(COSName.Ff, PDButton.FLAG_PUSHBUTTON, true);
    }

    internal PDPushButton(PDAcroForm acroForm, COSDictionary field, PDNonTerminalField parent)
        : base(acroForm, field, parent) { }

    public override IList<string> ExportValues {
        get => Array.Empty<string>();
        set {
            if (value != null && value.Count > 0) {
                throw new ArgumentException(
                    "A PDPushButton shall not use the Opt entry in the field dictionary"
                );
            }
        }
    }

    public override string Value => "";

    public override string DefaultValue => "";

    public override string ValueAsString => Value;

    public override ISet<string> GetOnValues() {
        return JavaCompat.EmptySet<string>();
    }

    internal override void ConstructAppearances() { }
}
