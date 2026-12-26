// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/PublicKeyDecryptionMaterial.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using DripSharp.PdfCarton.Cryptography;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public class PublicKeyDecryptionMaterial : DecryptionMaterial {
    readonly string password = null;

    readonly X509Certificate2Collection keyStore = null;

    readonly string alias = null;

    public PublicKeyDecryptionMaterial(X509Certificate2Collection keystore, string a, string pwd) {
        this.keyStore = keystore;
        this.alias = a;
        this.password = pwd;
    }

    public virtual X509Certificate2 Certificate {
        get {
            if (CryptoHelpers.KeyStoreSize(this.keyStore) == 1) {
                var aliases = CryptoHelpers.KeyStoreAliases(this.keyStore);
                var keyStoreAlias = aliases.Next();
                return CryptoHelpers.KeyStoreGetCertificate(this.keyStore, keyStoreAlias);
            } else {
                if (CryptoHelpers.KeyStoreContainsAlias(this.keyStore, this.alias)) {
                    return CryptoHelpers.KeyStoreGetCertificate(this.keyStore, this.alias);
                }
                throw new CryptographicException("the keystore does not contain the given alias");
            }
        }
    }

    public virtual string Password => this.password;

    public virtual object GetPrivateKey() {
        try {
            if (CryptoHelpers.KeyStoreSize(this.keyStore) == 1) {
                var aliases = CryptoHelpers.KeyStoreAliases(this.keyStore);
                var keyStoreAlias = aliases.Next();
                return CryptoHelpers.KeyStoreGetKey(
                    this.keyStore,
                    keyStoreAlias,
                    this.password.ToCharArray()
                );
            } else {
                if (CryptoHelpers.KeyStoreContainsAlias(this.keyStore, this.alias)) {
                    return CryptoHelpers.KeyStoreGetKey(
                        this.keyStore,
                        this.alias,
                        this.password.ToCharArray()
                    );
                }
                throw new CryptographicException("the keystore does not contain the given alias");
            }
        } catch (JavaUnrecoverableKeyException ex) {
            throw new CryptographicException("the private key is not recoverable", ex);
        } catch (JavaNoSuchAlgorithmException ex) {
            throw new CryptographicException(
                "the algorithm necessary to recover the key is not available",
                ex
            );
        }
    }
}
