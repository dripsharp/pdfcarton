// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/PublicKeyRecipient.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Security.Cryptography.X509Certificates;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public class PublicKeyRecipient {
    X509Certificate2 x509 = null;

    AccessPermission permission = null;

    public virtual X509Certificate2 X509 {
        get => this.x509;
        set => this.x509 = value;
    }

    public virtual AccessPermission Permission {
        get => this.permission;
        set => this.permission = value;
    }
}
