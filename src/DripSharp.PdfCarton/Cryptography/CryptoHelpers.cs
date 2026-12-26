// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cryptography;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

internal static class CryptoHelpers
{

    public static X509Certificate2Collection CreateKeyStore(string type)
    {
        JavaCompat.ThrowIfNullOrWhiteSpace(type, nameof(type));
        if (!string.Equals(type, "PKCS12", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(type, "PKCS#12", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(type, "PFX", StringComparison.OrdinalIgnoreCase))
            throw new CryptographicException($"Unsupported KeyStore type: {type}");
        return new X509Certificate2Collection();
    }

    public static void LoadKeyStore(
        X509Certificate2Collection certificates,
        Stream input,
        char[]? password)
    {
        ArgumentNullException.ThrowIfNull(certificates);
        ArgumentNullException.ThrowIfNull(input);
        using var contents = new MemoryStream();
        input.CopyTo(contents);
        certificates.Clear();
        var encoded = contents.ToArray();
        var textPassword = password is null ? null : new string(password);
        try
        {
            certificates.Import(
                encoded,
                textPassword,
                X509KeyStorageFlags.Exportable);
        }
        finally
        {
            Array.Clear(encoded, 0, encoded.Length);
        }
    }

    public static int KeyStoreSize(X509Certificate2Collection certificates) =>
        certificates?.Count ??
        throw new ArgumentNullException(nameof(certificates));

    public static JavaIterator<string> KeyStoreAliases(
        X509Certificate2Collection certificates)
    {
        ArgumentNullException.ThrowIfNull(certificates);
        return JavaCompat.Iterator(
            Enumerable.Range(0, certificates.Count)
                .Select(index => KeyStoreAlias(index, certificates[index])));
    }

    public static bool KeyStoreContainsAlias(
        X509Certificate2Collection certificates,
        string? alias) =>
        FindKeyStoreCertificate(certificates, alias) is not null;

    public static X509Certificate2? KeyStoreGetCertificate(
        X509Certificate2Collection certificates,
        string? alias) =>
        FindKeyStoreCertificate(certificates, alias);

    public static object? KeyStoreGetKey(
        X509Certificate2Collection certificates,
        string? alias,
        char[]? _)
    {
        var certificate = FindKeyStoreCertificate(certificates, alias);
        if (certificate is null)
            return null;
        try
        {
            return (object?)certificate.GetRSAPrivateKey() ??
                (object?)certificate.GetECDsaPrivateKey() ??
                GetDsaKey(certificate, "GetDSAPrivateKey");
        }
        catch (CryptographicException error)
        {
            throw new JavaUnrecoverableKeyException(error.Message, error);
        }
    }

    public static byte[] GetEncoded(X509Certificate2 certificate)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        return JavaCompat.CopyBytes(certificate.RawData);
    }

    public static byte[] GetTbsCertificate(X509Certificate2 certificate)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        var certificateReader = new AsnReader(
            certificate.RawData, AsnEncodingRules.DER);
        var sequence = certificateReader.ReadSequence();
        var tbsCertificate = sequence.ReadEncodedValue().ToArray();
        return JavaCompat.CopyBytes(tbsCertificate);
    }

    public static AsymmetricAlgorithm GetPublicKey(X509Certificate2 certificate)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        return (AsymmetricAlgorithm?)certificate.GetRSAPublicKey() ??
            (AsymmetricAlgorithm?)certificate.GetECDsaPublicKey() ??
            GetDsaKey(certificate, "GetDSAPublicKey") ??
            throw new CryptographicException(
                $"Unsupported certificate public-key algorithm `{certificate.GetKeyAlgorithm()}`.");
    }

    public static BigInteger GetSerialNumber(X509Certificate2 certificate)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        var littleEndian = certificate.GetSerialNumber();
        Array.Resize(ref littleEndian, littleEndian.Length + 1);
        return new BigInteger(littleEndian);
    }

    private static AsymmetricAlgorithm? GetDsaKey(
        X509Certificate2 certificate,
        string methodName)
    {
        var extensions = Type.GetType(
            "System.Security.Cryptography.X509Certificates.DSACertificateExtensions, " +
            "System.Security.Cryptography.X509Certificates",
            throwOnError: false);
        var method = extensions?.GetMethod(
            methodName,
            global::System.Reflection.BindingFlags.Public |
            global::System.Reflection.BindingFlags.Static,
            binder: null,
            types: new[] { typeof(X509Certificate2) },
            modifiers: null);
        return method?.Invoke(null, new object[] { certificate }) as AsymmetricAlgorithm;
    }

    private static X509Certificate2? FindKeyStoreCertificate(
        X509Certificate2Collection certificates,
        string? alias)
    {
        ArgumentNullException.ThrowIfNull(certificates);
        for (var index = 0; index < certificates.Count; index++)
        {
            if (string.Equals(
                    KeyStoreAlias(index, certificates[index]),
                    alias,
                    StringComparison.Ordinal))
                return certificates[index];
        }
        return null;
    }

    private static string KeyStoreAlias(
        int index,
        X509Certificate2 certificate) =>
        string.IsNullOrWhiteSpace(certificate.FriendlyName)
            ? index.ToString(System.Globalization.CultureInfo.InvariantCulture)
            : certificate.FriendlyName;
}
