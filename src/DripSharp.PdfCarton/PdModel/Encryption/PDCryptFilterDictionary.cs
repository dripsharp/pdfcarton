// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/PDCryptFilterDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public class PDCryptFilterDictionary : ICOSObjectable {
    protected internal COSDictionary CryptFilterDictionary = null;

    public PDCryptFilterDictionary() {
        this.CryptFilterDictionary = new COSDictionary();
    }

    public PDCryptFilterDictionary(COSDictionary d) {
        this.CryptFilterDictionary = d;
    }

    public virtual COSDictionary COSObject => this.CryptFilterDictionary;

    public virtual int Length {
        get => this.CryptFilterDictionary.GetInt(COSName.Length, 40);
        set => this.CryptFilterDictionary.SetInt(COSName.Length, value);
    }

    public virtual COSName CryptFilterMethod {
        get => this.CryptFilterDictionary.GetCOSName(COSName.Cfm);
        set => this.CryptFilterDictionary.SetItem(COSName.Cfm, value);
    }

    public virtual bool IsEncryptMetaData {
        get {
            var value = COSObject.GetDictionaryObject(COSName.EncryptMetaData);
            if (value is COSBoolean) {
                return ((COSBoolean)value).Value;
            }
            return true;
        }
        set => COSObject.SetBoolean(COSName.EncryptMetaData, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
