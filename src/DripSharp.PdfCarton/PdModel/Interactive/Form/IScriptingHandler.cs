// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/form/ScriptingHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Interactive.Actions;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public interface IScriptingHandler {
    public string Keyboard(PDActionJavaScript javaScriptAction, string value);

    public string Format(PDActionJavaScript javaScriptAction, string value);

    public bool Validate(PDActionJavaScript javaScriptAction, string value);

    public string Calculate(PDActionJavaScript javaScriptAction, string value);
}
