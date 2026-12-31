// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Formats.Asn1;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cryptography;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

static class CryptoHelpers {
    // X509KeyStorageFlags.EphemeralKeySet, which .NET Standard 2.0 does not declare.
    const X509KeyStorageFlags EphemeralKeySet = (X509KeyStorageFlags)32;

    public static X509Certificate2Collection CreateKeyStore(string type) {
        JavaCompat.ThrowIfNullOrWhiteSpace(type, nameof(type));
        if (!string.Equals(type, "PKCS12", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(type, "PKCS#12", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(type, "PFX", StringComparison.OrdinalIgnoreCase)
        ) {
            throw new CryptographicException($"Unsupported KeyStore type: {type}");
        }
        return new X509Certificate2Collection();
    }

    public static void LoadKeyStore(
        X509Certificate2Collection certificates,
        Stream input,
        char[]? password
    ) {
        ArgumentNullException.ThrowIfNull(certificates);
        ArgumentNullException.ThrowIfNull(input);
        using var contents = new MemoryStream();
        input.CopyTo(contents);
        certificates.Clear();
        var encoded = contents.ToArray();
        var textPassword = password is null ? null : new string(password);
        try {
            // Without EphemeralKeySet Windows writes each private key to the user profile.
            try {
                certificates.Import(
                    encoded,
                    textPassword,
                    X509KeyStorageFlags.Exportable | EphemeralKeySet
                );
            } catch (Exception e)
                when (e
                        is PlatformNotSupportedException
                            or ArgumentException
                            or CryptographicException
                ) {
                // macOS and .NET Framework before 4.7.2 refuse the flag, and Windows cannot import
                // some keys with it, such as RSASSA-PSS keys. The keys can then be on disk until
                // DisposeKeyStore.
                certificates.Import(encoded, textPassword, X509KeyStorageFlags.Exportable);
            }
        } finally {
            Array.Clear(encoded, 0, encoded.Length);
        }
    }

    public static void DisposeKeyStore(X509Certificate2Collection certificates) {
        ArgumentNullException.ThrowIfNull(certificates);
        foreach (var certificate in certificates) {
            certificate.Dispose();
        }
        certificates.Clear();
    }

    public static int KeyStoreSize(X509Certificate2Collection certificates) =>
        certificates?.Count ?? throw new ArgumentNullException(nameof(certificates));

    public static IJavaIterator<string> KeyStoreAliases(X509Certificate2Collection certificates) {
        ArgumentNullException.ThrowIfNull(certificates);
        return JavaCompat.Iterator(
            Enumerable
                .Range(0, certificates.Count)
                .Select(index => KeyStoreAlias(index, certificates[index]))
        );
    }

    public static bool KeyStoreContainsAlias(
        X509Certificate2Collection certificates,
        string? alias
    ) => FindKeyStoreCertificate(certificates, alias) is not null;

    public static X509Certificate2? KeyStoreGetCertificate(
        X509Certificate2Collection certificates,
        string? alias
    ) => FindKeyStoreCertificate(certificates, alias);

    public static object? KeyStoreGetKey(
        X509Certificate2Collection certificates,
        string? alias,
        char[]? _
    ) {
        var certificate = FindKeyStoreCertificate(certificates, alias);
        if (certificate is null) {
            return null;
        }
        try {
            return (object?)certificate.GetRSAPrivateKey()
                ?? (object?)certificate.GetECDsaPrivateKey()
                ?? GetDsaKey(certificate, "GetDSAPrivateKey");
        } catch (CryptographicException error) {
            throw new JavaUnrecoverableKeyException(error.Message, error);
        }
    }

    public static byte[] GetEncoded(X509Certificate2 certificate) {
        ArgumentNullException.ThrowIfNull(certificate);
        return JavaCompat.CopyBytes(certificate.RawData);
    }

    public static byte[] GetTbsCertificate(X509Certificate2 certificate) {
        ArgumentNullException.ThrowIfNull(certificate);
        var certificateReader = new AsnReader(certificate.RawData, AsnEncodingRules.DER);
        var sequence = certificateReader.ReadSequence();
        var tbsCertificate = sequence.ReadEncodedValue().ToArray();
        return JavaCompat.CopyBytes(tbsCertificate);
    }

    public static AsymmetricAlgorithm GetPublicKey(X509Certificate2 certificate) {
        ArgumentNullException.ThrowIfNull(certificate);
        return (AsymmetricAlgorithm?)certificate.GetRSAPublicKey()
            ?? (AsymmetricAlgorithm?)certificate.GetECDsaPublicKey()
            ?? GetDsaKey(certificate, "GetDSAPublicKey")
            ?? throw new CryptographicException(
                $"Unsupported certificate public-key algorithm `{certificate.GetKeyAlgorithm()}`."
            );
    }

    public static BigInteger GetSerialNumber(X509Certificate2 certificate) {
        ArgumentNullException.ThrowIfNull(certificate);
        var littleEndian = certificate.GetSerialNumber();
        Array.Resize(ref littleEndian, littleEndian.Length + 1);
        return new BigInteger(littleEndian);
    }

    static AsymmetricAlgorithm? GetDsaKey(X509Certificate2 certificate, string methodName) {
        var extensions = Type.GetType(
            "System.Security.Cryptography.X509Certificates.DSACertificateExtensions, "
                + "System.Security.Cryptography.X509Certificates",
            throwOnError: false
        );
        var method = extensions?.GetMethod(
            methodName,
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: new[] { typeof(X509Certificate2) },
            modifiers: null
        );
        return method?.Invoke(null, new object[] { certificate }) as AsymmetricAlgorithm;
    }

    static X509Certificate2? FindKeyStoreCertificate(
        X509Certificate2Collection certificates,
        string? alias
    ) {
        ArgumentNullException.ThrowIfNull(certificates);
        for (var index = 0; index < certificates.Count; index++) {
            if (string.Equals(KeyStoreAlias(index, certificates[index]), alias, StringComparison.Ordinal)) {
                return certificates[index];
            }
        }
        return null;
    }

    static string KeyStoreAlias(int index, X509Certificate2 certificate) =>
        string.IsNullOrWhiteSpace(certificate.FriendlyName)
            ? index.ToString(System.Globalization.CultureInfo.InvariantCulture)
            : certificate.FriendlyName;
}
