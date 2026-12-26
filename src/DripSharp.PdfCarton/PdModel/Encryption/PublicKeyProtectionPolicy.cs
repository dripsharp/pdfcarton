// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/PublicKeyProtectionPolicy.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public sealed class PublicKeyProtectionPolicy : ProtectionPolicy {
    readonly IList<PublicKeyRecipient> recipients;

    X509Certificate2 decryptionCertificate = null;

    public PublicKeyProtectionPolicy() {
        this.recipients = new List<PublicKeyRecipient>();
    }

    public void AddRecipient(PublicKeyRecipient recipient) {
        this.recipients.Add(recipient);
    }

    public bool RemoveRecipient(PublicKeyRecipient recipient) {
        return JavaCompat.CollectionRemove(this.recipients, recipient);
    }

    public IEnumerable<PublicKeyRecipient> Recipients => this.recipients;

    internal IJavaIterator<PublicKeyRecipient> RecipientsIterator => JavaCompat.Iterator(this.recipients);

    public X509Certificate2 DecryptionCertificate {
        get => this.decryptionCertificate;
        set => this.decryptionCertificate = value;
    }

    public int NumberOfRecipients => this.recipients.Count;
}
