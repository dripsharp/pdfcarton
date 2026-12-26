// Mechanically translated from: org/apache/pdfbox/preflight/xobject/XObjPostscriptValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Graphics;

namespace DripSharp.PdfCarton.Preflight.XObject;

public class XObjPostscriptValidator : AbstractXObjValidator {
    public XObjPostscriptValidator(PreflightContext context, PDPostScriptXObject xobj)
        : base(context, xobj.COSObject) { }

    protected internal override void CheckMandatoryFields() { }
}
