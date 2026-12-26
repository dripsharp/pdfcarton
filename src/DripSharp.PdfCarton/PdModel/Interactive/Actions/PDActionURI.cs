// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionURI.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionURI : PDAction {
    public const string SubTypeValue = "URI";

    public PDActionURI() {
        SubType = SubTypeValue;
    }

    public PDActionURI(COSDictionary a) : base(a) { }

    public virtual string URI {
        get {
            var @base = base.action.GetDictionaryObject(COSName.Uri);
            if (@base is COSString) {
                var bytes = ((COSString)@base).GetBytes();
                if (bytes.Length >= 2) {
                    if (bytes[0] == 254 && bytes[1] == 255) {
                        return base.action.GetString(COSName.Uri);
                    }
                    if (bytes[0] == 255 && bytes[1] == 254) {
                        return base.action.GetString(COSName.Uri);
                    }
                }
                return JavaCompat.NewString(bytes, JavaStandardCharsets.UTF8);
            }
            return null;
        }
        set => base.action.SetString(COSName.Uri, value);
    }

    public virtual bool ShouldTrackMousePosition {
        get => this.action.GetBoolean("IsMap", false);
        set => this.action.SetBoolean("IsMap", value);
    }
}
