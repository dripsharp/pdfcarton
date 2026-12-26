// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/ProtectionPolicy.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public abstract class ProtectionPolicy {
    const short DEFAULT_KEY_LENGTH = (short)40;

    short encryptionKeyLength = DEFAULT_KEY_LENGTH;

    bool preferAES = false;

    public virtual int EncryptionKeyLength {
        get => this.encryptionKeyLength;
        set {
            if (value != 40 && value != 128 && value != 256) {
                throw new ArgumentException($"Invalid key length '{value}' value must be 40, 128 or 256!");
            }
            this.encryptionKeyLength = (short)value;
        }
    }

    public virtual bool IsPreferAES {
        get => this.preferAES;
        set => this.preferAES = value;
    }

    public ProtectionPolicy() { }
}
