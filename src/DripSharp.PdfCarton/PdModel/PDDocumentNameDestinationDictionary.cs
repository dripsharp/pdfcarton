// Mechanically translated from: org/apache/pdfbox/pdmodel/PDDocumentNameDestinationDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.PdModel;

public class PDDocumentNameDestinationDictionary : ICOSObjectable {
    readonly COSDictionary nameDictionary = null;

    public PDDocumentNameDestinationDictionary(COSDictionary dict) {
        this.nameDictionary = dict;
    }

    public virtual COSDictionary COSObject => this.nameDictionary;

    public virtual PDDestination GetDestination(string name) {
        var item = this.nameDictionary.GetDictionaryObject(name);
        if (item is COSArray) {
            return PDDestination.Create(item);
        } else {
            if (item is COSDictionary) {
                var dict = (COSDictionary)item;
                if (dict.ContainsKey(COSName.D)) {
                    return PDDestination.Create(dict.GetDictionaryObject(COSName.D));
                }
            }
        }
        return null;
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
