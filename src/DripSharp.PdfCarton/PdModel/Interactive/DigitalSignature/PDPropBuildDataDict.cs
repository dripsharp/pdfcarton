// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/PDPropBuildDataDict.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class PDPropBuildDataDict : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public PDPropBuildDataDict() {
        this.dictionary = new COSDictionary();
        this.dictionary.IsDirect = true;
    }

    public PDPropBuildDataDict(COSDictionary dict) {
        this.dictionary = dict;
        this.dictionary.IsDirect = true;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual string Name {
        get => this.dictionary.GetNameAsString(COSName.Name);
        set => this.dictionary.SetName(COSName.Name, value);
    }

    public virtual string Date {
        get => this.dictionary.GetString(COSName.Date);
        set => this.dictionary.SetString(COSName.Date, value);
    }

    public virtual string Version {
        get => this.dictionary.GetString("REx");
        set => this.dictionary.SetString("REx", value);
    }

    public virtual long Revision {
        get => this.dictionary.GetLong(COSName.R);
        set => this.dictionary.SetLong(COSName.R, value);
    }

    public virtual long MinimumRevision {
        get => this.dictionary.GetLong(COSName.V);
        set => this.dictionary.SetLong(COSName.V, value);
    }

    public virtual bool PreRelease {
        get => this.dictionary.GetBoolean(COSName.PreRelease, false);
        set => this.dictionary.SetBoolean(COSName.PreRelease, value);
    }

    public virtual string OS {
        get {
            var osArray = this.dictionary.GetCOSArray(COSName.Os);
            return osArray != null ? osArray.GetName(0) : this.dictionary.GetString(COSName.Os);
        }
        set {
            if (value == null) {
                this.dictionary.RemoveItem(COSName.Os);
            } else {
                var osArray = this.dictionary.GetCOSArray(COSName.Os);
                if (osArray == null) {
                    osArray = new COSArray();
                    osArray.IsDirect = true;
                    this.dictionary.SetItem(COSName.Os, osArray);
                }
                osArray.Add(0, COSName.GetPDFName(value));
            }
        }
    }

    public virtual bool NonEFontNoWarn {
        get => this.dictionary.GetBoolean(COSName.NonEfontNoWarn, true);
        set => this.dictionary.SetBoolean(COSName.NonEfontNoWarn, value);
    }

    public virtual bool TrustedMode {
        get => this.dictionary.GetBoolean(COSName.TrustedMode, false);
        set => this.dictionary.SetBoolean(COSName.TrustedMode, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
