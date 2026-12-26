// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDDictionaryWrapper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDDictionaryWrapper : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public PDDictionaryWrapper() {
        this.dictionary = new COSDictionary();
    }

    public PDDictionaryWrapper(COSDictionary dictionary) {
        this.dictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public override bool Equals(object obj) {
        if (this == obj) {
            return true;
        }
        if (obj is PDDictionaryWrapper) {
            return object.Equals(this.dictionary, ((PDDictionaryWrapper)obj).dictionary);
        }
        return false;
    }

    public override int GetHashCode() {
        return this.dictionary.GetHashCode();
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
