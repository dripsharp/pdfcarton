// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDTypedDictionaryWrapper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDTypedDictionaryWrapper : PDDictionaryWrapper {
    public PDTypedDictionaryWrapper(string type) : base() {
        COSObject.SetName(COSName.Type, type);
    }

    public PDTypedDictionaryWrapper(COSDictionary dictionary) : base(dictionary) { }

    public virtual string Type => COSObject.GetNameAsString(COSName.Type);
}
