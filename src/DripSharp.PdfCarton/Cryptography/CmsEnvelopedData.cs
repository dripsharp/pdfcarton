// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cryptography;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

class RecipientId {
    internal RecipientId(string issuer, BigInteger serialNumber) {
        Issuer = issuer;
        SerialNumber = serialNumber;
    }

    public string Issuer { get; }
    public BigInteger SerialNumber { get; }

    public virtual bool Match(object value) => value is X509CertificateHolder holder
        && CryptoHelpers.GetSerialNumber(holder.Certificate) == SerialNumber
        && string.Equals(
            new X500DistinguishedName(holder.Certificate.IssuerName.RawData).Name,
            Issuer,
            StringComparison.OrdinalIgnoreCase
        );
}

sealed class KeyTransRecipientId : RecipientId {
    internal KeyTransRecipientId(string issuer, BigInteger serialNumber)
        : base(issuer, serialNumber) { }
}

sealed class KeyTransEnvelopedRecipient {
    public KeyTransEnvelopedRecipient(AsymmetricAlgorithm privateKey) {
        PrivateKey = privateKey ?? throw new ArgumentNullException(nameof(privateKey));
    }

    internal AsymmetricAlgorithm PrivateKey { get; }
}

sealed class RecipientInformation {
    readonly KeyTransRecipientId recipientId;
    readonly byte[] encryptedKey;
    readonly byte[] encryptedContent;
    readonly byte[] iv;
    readonly string contentAlgorithm;

    internal RecipientInformation(
        KeyTransRecipientId recipientId,
        byte[] encryptedKey,
        byte[] encryptedContent,
        byte[] iv,
        string contentAlgorithm
    ) {
        this.recipientId = recipientId;
        this.encryptedKey = encryptedKey;
        this.encryptedContent = encryptedContent;
        this.iv = iv;
        this.contentAlgorithm = contentAlgorithm;
    }

    public RecipientId Rid => recipientId;

    /// <summary>
    /// Decrypts content that must have the given length. Every failure that depends on the
    /// encrypted data gives null, and <paramref name="failure"/> is for the log only: who can tell
    /// a padding failure from others can use the private key (Bleichenbacher's attack). As RFC 3218
    /// advises, a content key that cannot be used is replaced by a random one, so that the same
    /// steps follow.
    /// </summary>
    public byte[]? GetContent(
        KeyTransEnvelopedRecipient recipient,
        int length,
        out string? failure
    ) {
        if (recipient.PrivateKey is not RSA rsa) {
            throw new CryptographicException("CMS key-transport decryption requires an RSA private key.");
        }
        using SymmetricAlgorithm algorithm = contentAlgorithm switch {
            "1.2.840.113549.3.2" => RC2.Create(),
            "2.16.840.1.101.3.4.1.2" or "2.16.840.1.101.3.4.1.22" or "2.16.840.1.101.3.4.1.42" =>
                Aes.Create(),
            _ => throw new CryptographicException(
                $"CMS content cipher `{contentAlgorithm}` is unsupported."
            ),
        };
        failure = null;
        var contentKey = new byte[
            contentAlgorithm switch {
                "2.16.840.1.101.3.4.1.22" => 24,
                "2.16.840.1.101.3.4.1.42" => 32,
                _ => 16,
            }
        ];
        using (var random = RandomNumberGenerator.Create()) {
            random.GetBytes(contentKey);
        }
        try {
            var decryptedKey = rsa.Decrypt(encryptedKey, RSAEncryptionPadding.Pkcs1);
            if (algorithm.ValidKeySize(decryptedKey.Length * 8)) {
                contentKey = decryptedKey;
            } else {
                failure = "the content key has a wrong size";
            }
        } catch (CryptographicException) {
            failure = "RSA cannot decrypt the content key";
        }
        byte[]? content = null;
        try {
            algorithm.Key = contentKey;
            algorithm.IV = iv;
            algorithm.Mode = CipherMode.CBC;
            algorithm.Padding = PaddingMode.PKCS7;
            using var decryptor = algorithm.CreateDecryptor();
            content = decryptor.TransformFinalBlock(encryptedContent, 0, encryptedContent.Length);
        } catch (CryptographicException) {
            failure ??= "the content cannot be decrypted with the content key";
        }
        if (content?.Length != length) {
            failure ??= "the content has a wrong length";
        }
        return failure is null ? content : null;
    }
}

sealed class RecipientInformationStore {
    readonly IReadOnlyCollection<RecipientInformation> recipients;

    internal RecipientInformationStore(IReadOnlyCollection<RecipientInformation> recipients) {
        this.recipients = recipients;
    }

    public ICollection<RecipientInformation> GetRecipients() => recipients.ToList();
}

sealed class CmsEnvelopedData {
    readonly RecipientInformationStore recipientInfos;

    public CmsEnvelopedData(byte[] encoded) {
        ArgumentNullException.ThrowIfNull(encoded);
        var unsigned = JavaCompat.CopyBytes(encoded);
        var cms = new EnvelopedCms();
        cms.Decode(unsigned);
        if (cms.RecipientInfos.Count == 0) {
            throw new CryptographicException("CMS EnvelopedData contains no recipients.");
        }
        recipientInfos = new RecipientInformationStore(Parse(unsigned));
    }

    public RecipientInformationStore RecipientInfos => recipientInfos;

    static IReadOnlyCollection<RecipientInformation> Parse(byte[] encoded) {
        var root = new AsnReader(encoded, AsnEncodingRules.BER);
        var contentInfo = root.ReadSequence();
        var contentType = contentInfo.ReadObjectIdentifier();
        if (!string.Equals(contentType, PkcsObjectIdentifiers.EnvelopedData.Id, StringComparison.Ordinal)) {
            throw new CryptographicException($"CMS content type `{contentType}` is not EnvelopedData.");
        }
        var explicitContent =
            contentInfo.ReadSequence(new Asn1Tag(TagClass.ContextSpecific, 0, isConstructed: true));
        var enveloped = explicitContent.ReadSequence();
        enveloped.ReadInteger();
        if (enveloped.HasData
            && enveloped
                .PeekTag()
                .HasSameClassAndValue(new Asn1Tag(TagClass.ContextSpecific, 0, isConstructed: true))
        ) {
            enveloped.ReadEncodedValue();
        }

        var recipientSet = enveloped.ReadSetOf(skipSortOrderValidation: true);
        var recipients = new List<ParsedRecipient>();
        while (recipientSet.HasData) {
            recipients.Add(ParseRecipient(recipientSet.ReadEncodedValue()));
        }

        var encryptedInfo = enveloped.ReadSequence();
        var encryptedContentType = encryptedInfo.ReadObjectIdentifier();
        if (!string.Equals(encryptedContentType, PkcsObjectIdentifiers.Data.Id, StringComparison.Ordinal)) {
            throw new CryptographicException(
                $"CMS encrypted content type `{encryptedContentType}` is unsupported."
            );
        }
        var contentAlgorithm = encryptedInfo.ReadSequence();
        var algorithm = contentAlgorithm.ReadObjectIdentifier();
        var supported = string.Equals(
                algorithm,
                PkcsObjectIdentifiers.RC2_CBC.Id,
                StringComparison.Ordinal
            )
            || string.Equals(algorithm, "2.16.840.1.101.3.4.1.2", StringComparison.Ordinal)
            || string.Equals(algorithm, "2.16.840.1.101.3.4.1.22", StringComparison.Ordinal)
            || string.Equals(algorithm, "2.16.840.1.101.3.4.1.42", StringComparison.Ordinal);
        if (!supported) {
            throw new CryptographicException($"CMS content cipher `{algorithm}` is unsupported.");
        }
        byte[] iv;
        if (string.Equals(algorithm, PkcsObjectIdentifiers.RC2_CBC.Id, StringComparison.Ordinal)) {
            var parameters = contentAlgorithm.ReadSequence();
            if (parameters.HasData && parameters.PeekTag().HasSameClassAndValue(Asn1Tag.Integer)) {
                parameters.ReadInteger();
            }
            iv = parameters.ReadOctetString();
        } else {
            iv = contentAlgorithm.ReadOctetString();
        }
        var encryptedContent =
            encryptedInfo.ReadOctetString(new Asn1Tag(TagClass.ContextSpecific, 0));

        return recipients
            .Select(recipient => new RecipientInformation(
                new KeyTransRecipientId(recipient.Issuer, recipient.SerialNumber),
                recipient.EncryptedKey,
                encryptedContent,
                iv,
                algorithm
            ))
            .ToArray();
    }

    static ParsedRecipient ParseRecipient(ReadOnlyMemory<byte> encoded) {
        var reader = new AsnReader(encoded, AsnEncodingRules.BER);
        var keyTransport = reader.ReadSequence();
        keyTransport.ReadInteger();
        var issuerAndSerial = keyTransport.ReadSequence();
        var issuerBytes = issuerAndSerial.ReadEncodedValue().ToArray();
        var issuer = new X500DistinguishedName(issuerBytes).Name;
        var serial = issuerAndSerial.ReadInteger();
        var keyAlgorithm = keyTransport.ReadSequence();
        var keyAlgorithmOid = keyAlgorithm.ReadObjectIdentifier();
        if (!string.Equals(keyAlgorithmOid, "1.2.840.113549.1.1.1", StringComparison.Ordinal)) {
            throw new CryptographicException(
                $"CMS key-transport algorithm `{keyAlgorithmOid}` is unsupported."
            );
        }
        if (keyAlgorithm.HasData) {
            keyAlgorithm.ReadEncodedValue();
        }
        var encryptedKey = keyTransport.ReadOctetString();
        return new ParsedRecipient(issuer, serial, encryptedKey);
    }

    sealed record ParsedRecipient(string Issuer, BigInteger SerialNumber, byte[] EncryptedKey);
}
