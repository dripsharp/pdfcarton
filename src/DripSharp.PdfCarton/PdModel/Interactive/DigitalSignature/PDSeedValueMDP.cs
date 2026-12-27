// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/PDSeedValueMDP.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class PDSeedValueMDP {
    readonly COSDictionary dictionary = null;

    public PDSeedValueMDP() {
        this.dictionary = new COSDictionary();
        this.dictionary.IsDirect = true;
    }

    public PDSeedValueMDP(COSDictionary dict) {
        this.dictionary = dict;
        this.dictionary.IsDirect = true;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual int P {
        get => this.dictionary.GetInt(COSName.P);
        set {
            if (value < 0 || value > 3) {
                throw new ArgumentException("Only values between 0 and 3 nare allowed.");
            }
            this.dictionary.SetInt(COSName.P, value);
        }
    }
}
