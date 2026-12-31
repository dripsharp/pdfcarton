// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/PublicKeySecurityHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Cryptography;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public sealed class PublicKeySecurityHandler : SecurityHandler<PublicKeyProtectionPolicy> {
    public const string Filter = "Adobe.PubSec";

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PublicKeySecurityHandler));

    const string SUBFILTER4 = "adbe.pkcs7.s4";

    const string SUBFILTER5 = "adbe.pkcs7.s5";

    public PublicKeySecurityHandler() { }

    public PublicKeySecurityHandler(PublicKeyProtectionPolicy publicKeyProtectionPolicy)
        : base(publicKeyProtectionPolicy) { }

    public override void PrepareForDecryption(
        PDEncryption encryption,
        COSArray documentIDArray,
        DecryptionMaterial decryptionMaterial
    ) {
        if (decryptionMaterial is not PublicKeyDecryptionMaterial) {
            throw new IOException(
                "Provided decryption material is not compatible with the document - did you pass a null keyStore?"
            );
        }
        var defaultCryptFilterDictionary = encryption.DefaultCryptFilterDictionary;
        if (defaultCryptFilterDictionary != null && defaultCryptFilterDictionary.Length != 0) {
            KeyLength = CheckKeyLength(defaultCryptFilterDictionary.Length, encryption.Version);
            IsDecryptMetadata = defaultCryptFilterDictionary.IsEncryptMetaData;
        } else {
            var encryptionLength = encryption.Length;
            if (encryptionLength != 0) {
                KeyLength = CheckKeyLength(encryptionLength, encryption.Version);
                IsDecryptMetadata = encryption.IsEncryptMetaData;
            }
        }
        var material = (PublicKeyDecryptionMaterial)decryptionMaterial;
        try {
            RecipientInformation match = null;
            var certificate = material.Certificate;
            X509CertificateHolder materialCert = null;
            if (certificate != null) {
                materialCert = new X509CertificateHolder(CryptoHelpers.GetEncoded(certificate));
            }
            var array = encryption.COSObject.GetCOSArray(COSName.Recipients);
            if (array == null && defaultCryptFilterDictionary != null) {
                array = defaultCryptFilterDictionary.COSObject.GetCOSArray(COSName.Recipients);
            }
            if (array == null) {
                throw new IOException("/Recipients entry is missing in encryption dictionary");
            }
            var recipientFieldsBytes = new byte[array.Count][];
            int recipientFieldsLength = 0;
            var extraInfo = new StringBuilder();
            for (int i = 0; i < array.Count; i++) {
                if (array.GetObject(i) is not COSString recipientFieldString) {
                    throw new IOException($"Element {i} of /Recipients is not a string");
                }
                var recipientBytes = recipientFieldString.GetBytes();
                var data = new CmsEnvelopedData(recipientBytes);
                var recipCertificatesIt = data.RecipientInfos.GetRecipients();
                int j = 0;
                foreach (var ri in recipCertificatesIt) {
                    var rid = ri.Rid;
                    if (match == null && rid.Match(materialCert)) {
                        match = ri;
                        break;
                    }
                    j++;
                    if (certificate != null) {
                        extraInfo.Append('\n');
                        extraInfo.Append(j);
                        extraInfo.Append(": ");
                        if (rid is KeyTransRecipientId) {
                            AppendCertInfo(
                                extraInfo,
                                (KeyTransRecipientId)rid,
                                certificate,
                                materialCert
                            );
                        }
                    }
                }
                recipientFieldsBytes[i] = recipientBytes;
                recipientFieldsLength += recipientBytes.Length;
            }
            if (match == null) {
                throw new IOException(
                    $"The certificate matches none of {array.Count} recipient entries{extraInfo.ToString()}"
                );
            }
            // Only after all entries were read. An error in a later entry would otherwise tell
            // whether this one was decrypted.
            var privateKey = (AsymmetricAlgorithm)material.GetPrivateKey();
            var envelopedData =
                match.GetContent(new KeyTransEnvelopedRecipient(privateKey), 24, out var failure);
            if (envelopedData == null) {
                // The sender of the file could use the cause to decrypt with the private key
                // (Bleichenbacher's attack), so only the log has it.
                LOG.LogDebug("Cannot decrypt the matching recipient entry: {Failure}", failure);
                throw new IOException("The recipient entry of the certificate cannot be decrypted");
            }
            var accessBytes = new byte[4];
            JavaCompat.ArrayCopy(envelopedData, 20, accessBytes, 0, 4);
            var currentAccessPermission = new AccessPermission(accessBytes);
            currentAccessPermission.SetReadOnly();
            CurrentAccessPermission = currentAccessPermission;
            var sha1Input = new byte[(recipientFieldsLength + 20)];
            JavaCompat.ArrayCopy(envelopedData, 0, sha1Input, 0, 20);
            int sha1InputOffset = 20;
            foreach (var recipientFieldsByte in recipientFieldsBytes) {
                JavaCompat.ArrayCopy(
                    recipientFieldsByte,
                    0,
                    sha1Input,
                    sha1InputOffset,
                    recipientFieldsByte.Length
                );
                sha1InputOffset += recipientFieldsByte.Length;
            }
            byte[] mdResult;
            var encryptionVersion = encryption.Version;
            if (encryptionVersion == 4 || encryptionVersion == 5) {
                if (!IsDecryptMetadata) {
                    sha1Input = JavaCompat.CopyOf(sha1Input, sha1Input.Length + 4);
                    JavaCompat.ArrayCopy(
                        new byte[] { (byte)0xFF, (byte)0xFF, (byte)0xFF, (byte)0xFF },
                        0,
                        sha1Input,
                        sha1Input.Length - 4,
                        4
                    );
                }
                if (encryptionVersion == 4) {
                    mdResult = MessageDigests.GetSHA1().Digest(sha1Input);
                } else {
                    mdResult = MessageDigests.GetSHA256().Digest(sha1Input);
                }
                if (defaultCryptFilterDictionary != null) {
                    var cryptFilterMethod = defaultCryptFilterDictionary.CryptFilterMethod;
                    IsAES = COSName.Aesv2.Equals(cryptFilterMethod)
                        || COSName.Aesv3.Equals(cryptFilterMethod);
                }
            } else {
                mdResult = MessageDigests.GetSHA1().Digest(sha1Input);
            }
            EncryptionKey = new byte[(KeyLength / 8)];
            JavaCompat.ArrayCopy(mdResult, 0, EncryptionKey, 0, KeyLength / 8);
        } catch (CryptographicException e) {
            throw new IOException(null, e);
        } catch (Exception e) when (e is not IOException && ExceptionFilters.CanHandle(e)) {
            throw new IOException($"Error ({e.GetType().Name}) while preparing decryption", e);
        }
    }

    // The key is the start of a SHA-256 digest in version 5, and of a SHA-1 digest in others.
    static int CheckKeyLength(int bits, int version) {
        if (bits < 40 || bits > (version == 5 ? 256 : 160) || bits % 8 != 0) {
            throw new IOException($"Unsupported encryption key length of {bits} bits");
        }
        return bits;
    }

    void AppendCertInfo(
        StringBuilder extraInfo,
        KeyTransRecipientId ktRid,
        X509Certificate2 certificate,
        X509CertificateHolder materialCert
    ) {
        var ridSerialNumber = ktRid.SerialNumber;
        if (ridSerialNumber != default) {
            string certSerial = "unknown";
            var certSerialNumber = CryptoHelpers.GetSerialNumber(certificate);
            if (certSerialNumber != default) {
                certSerial = JavaCompat.ToStringRadix(certSerialNumber, 16);
            }
            extraInfo.Append("serial-#: rid ");
            extraInfo.Append(JavaCompat.ToStringRadix(ridSerialNumber, 16));
            extraInfo.Append(" vs. cert ");
            extraInfo.Append(certSerial);
            extraInfo.Append(" issuer: rid '");
            extraInfo.Append(ktRid.Issuer);
            extraInfo.Append("' vs. cert '");
            extraInfo.Append(
                JavaCompat.StringValueOf(
                    materialCert == null ? (object)"null" : (object)materialCert.Issuer
                )
            );
            extraInfo.Append("' ");
        }
    }

    public override void PrepareDocumentForEncryption(PDDocument doc) {
        try {
            var dictionary = doc.Encryption;
            if (dictionary == null) {
                dictionary = new PDEncryption();
            }
            dictionary.Filter = Filter;
            dictionary.Length = KeyLength;
            var version = ComputeVersionNumber();
            dictionary.Version = version;
            dictionary.RemoveV45filters();
            // A loaded file can have these. Readers prefer them to those in the crypt filter.
            dictionary.COSObject.RemoveItem(COSName.Recipients);
            var seed = new byte[20];
            JavaKeyGenerator key;
            try {
                key = JavaKeyGenerator.GetInstance("AES");
            } catch (JavaNoSuchAlgorithmException e) {
                throw new Exception(null, e);
            }
            key.Init(192, new JavaRandom());
            var sk = key.GenerateKey();
            JavaCompat.ArrayCopy(sk.GetEncoded(), 0, seed, 0, 20);
            var recipientsFields = ComputeRecipientsField(seed);
            var shaInputLength = seed.Length;
            foreach (var field in recipientsFields) {
                shaInputLength += field.Length;
            }
            var shaInput = new byte[shaInputLength];
            JavaCompat.ArrayCopy(seed, 0, shaInput, 0, 20);
            int shaInputOffset = 20;
            foreach (var recipientsField in recipientsFields) {
                JavaCompat.ArrayCopy(
                    recipientsField,
                    0,
                    shaInput,
                    shaInputOffset,
                    recipientsField.Length
                );
                shaInputOffset += recipientsField.Length;
            }
            byte[] mdResult;
            switch (version) {
                case 4:
                    dictionary.SubFilter = SUBFILTER5;
                    mdResult = MessageDigests.GetSHA1().Digest(shaInput);
                    PrepareEncryptionDictAES(dictionary, COSName.Aesv2, recipientsFields);
                    break;
                case 5:
                    dictionary.SubFilter = SUBFILTER5;
                    mdResult = MessageDigests.GetSHA256().Digest(shaInput);
                    PrepareEncryptionDictAES(dictionary, COSName.Aesv3, recipientsFields);
                    break;
                default:
                    dictionary.SubFilter = SUBFILTER4;
                    mdResult = MessageDigests.GetSHA1().Digest(shaInput);
                    dictionary.SetRecipients(recipientsFields);
                    break;
            }
            EncryptionKey = new byte[(KeyLength / 8)];
            JavaCompat.ArrayCopy(mdResult, 0, EncryptionKey, 0, KeyLength / 8);
            doc.SetEncryptionDictionary(dictionary);
            doc.Document.EncryptionDictionary = dictionary.COSObject;
        } catch (CryptographicException e) {
            throw new IOException(null, e);
        }
    }

    void PrepareEncryptionDictAES(
        PDEncryption encryptionDictionary,
        COSName aesVName,
        byte[][] recipients
    ) {
        var cryptFilterDictionary = new PDCryptFilterDictionary();
        cryptFilterDictionary.CryptFilterMethod = aesVName;
        cryptFilterDictionary.Length = KeyLength;
        var array = new COSArray();
        foreach (var recipient in recipients) {
            array.Add(new COSString(recipient));
        }
        cryptFilterDictionary.COSObject.SetItem(COSName.Recipients, array);
        array.IsDirect = true;
        encryptionDictionary.DefaultCryptFilterDictionary = cryptFilterDictionary;
        encryptionDictionary.StreamFilterName = COSName.DefaultCryptFilter;
        encryptionDictionary.StringFilterName = COSName.DefaultCryptFilter;
        cryptFilterDictionary.COSObject.IsDirect = true;
        IsAES = true;
    }

    byte[][] ComputeRecipientsField(byte[] seed) {
        var protectionPolicy = ProtectionPolicy;
        var recipientsField = new byte[protectionPolicy.NumberOfRecipients][];
        var it = protectionPolicy.RecipientsIterator;
        int i = 0;
        while (it.HasNext) {
            var recipient = it.Next();
            var certificate = recipient.X509;
            var permission = recipient.Permission.GetPermissionBytesForPublicKey();
            var pkcs7input = new byte[24];
            var one = (byte)permission;
            var two = (byte)(permission >>> 8);
            var three = (byte)(permission >>> 16);
            var four = (byte)(permission >>> 24);
            JavaCompat.ArrayCopy(seed, 0, pkcs7input, 0, 20);
            pkcs7input[20] = four;
            pkcs7input[21] = three;
            pkcs7input[22] = two;
            pkcs7input[23] = one;
            var obj = CreateDERForRecipient(pkcs7input, certificate);
            var baos = new JavaByteArrayOutputStream();
            obj.EncodeTo(baos, Asn1Encoding.DER);
            recipientsField[i] = baos.ToArray();
            i++;
        }
        return recipientsField;
    }

    Asn1Primitive CreateDERForRecipient(byte[] @in, X509Certificate2 cert) {
        // Java PDFBox uses RC2 with a 128-bit key here, whatever the policy says.
        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.GenerateKey();
        aes.GenerateIV();
        byte[] bytes;
        using (var encryptor = aes.CreateEncryptor()) {
            bytes = encryptor.TransformFinalBlock(@in, 0, @in.Length);
        }
        var recipientInfo = ComputeRecipientInfo(cert, aes.Key);
        var set = new DerSet(new RecipientInfo(recipientInfo));
        var algorithmId =
            new AlgorithmIdentifier(PkcsObjectIdentifiers.AES256_CBC, new DerOctetString(aes.IV));
        var encryptedInfo = new EncryptedContentInfo(
            PkcsObjectIdentifiers.Data,
            algorithmId,
            new DerOctetString(bytes)
        );
        var enveloped = new EnvelopedData((object)null, set, encryptedInfo, (Asn1Set)null);
        var contentInfo = new CmsContentInfo(PkcsObjectIdentifiers.EnvelopedData, enveloped);
        return contentInfo.ToAsn1Primitive();
    }

    KeyTransRecipientInfo ComputeRecipientInfo(X509Certificate2 x509certificate, byte[] abyte0) {
        TbsCertificate certificate;
        using (var input = new Asn1InputStream(CryptoHelpers.GetTbsCertificate(x509certificate))) {
            certificate = TbsCertificate.GetInstance(input.ReadObject());
        }
        var algorithmId = certificate.SubjectPublicKeyInfo.Algorithm;
        var serial = new IssuerAndSerialNumber(certificate.Issuer, certificate.SerialNumber);
        JavaCipher cipher;
        try {
            cipher = JavaCipher.GetInstance(algorithmId.Algorithm.Id, SecurityProvider.Provider);
        } catch (Exception e)
            when (e is JavaNoSuchAlgorithmException or JavaNoSuchPaddingException) {
            throw new Exception("Could not find a suitable javax.crypto provider", e);
        }
        cipher.Init(1, CryptoHelpers.GetPublicKey(x509certificate));
        var octets = new DerOctetString(cipher.DoFinal(abyte0));
        var recipientId = new RecipientIdentifier(serial);
        return new KeyTransRecipientInfo(recipientId, algorithmId, octets);
    }
}
