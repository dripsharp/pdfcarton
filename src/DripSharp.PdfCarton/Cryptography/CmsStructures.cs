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

internal sealed class X509CertificateHolder
{
    private readonly X509Certificate2 certificate;

    public X509CertificateHolder(byte[] encoded)
    {
        ArgumentNullException.ThrowIfNull(encoded);
        certificate = new X509Certificate2(
            MemoryMarshal.AsBytes(encoded.AsSpan()).ToArray());
    }
    public string Issuer => certificate.Issuer;
    internal X509Certificate2 Certificate => certificate;
}

internal sealed class AlgorithmIdentifier : Asn1Primitive
{
    public AlgorithmIdentifier(
        Asn1ObjectIdentifier algorithm,
        Asn1Primitive parameters)
    {
        Algorithm = algorithm ?? throw new ArgumentNullException(nameof(algorithm));
        Parameters = parameters;
    }

    internal AlgorithmIdentifier(
        Asn1ObjectIdentifier algorithm,
        Asn1Primitive? parameters,
        bool _)
    {
        Algorithm = algorithm;
        Parameters = parameters;
    }

    public Asn1ObjectIdentifier Algorithm { get; }
    public Asn1Primitive? Parameters { get; }

    internal void Write(AsnWriter writer)
    {
        writer.PushSequence();
        writer.WriteObjectIdentifier(Algorithm.Id);
        if (Parameters is null)
        {
            writer.WriteNull();
        }
        else
        {
            writer.WriteEncodedValue(Parameters.Encode());
        }
        writer.PopSequence();
    }
}

internal sealed class SubjectPublicKeyInfo
{
    internal SubjectPublicKeyInfo(AlgorithmIdentifier algorithm)
    {
        Algorithm = algorithm;
    }

    public AlgorithmIdentifier Algorithm { get; }
}

internal sealed class TbsCertificate
{
    private TbsCertificate(
        string issuer,
        BigInteger serialNumber,
        AlgorithmIdentifier subjectPublicKeyAlgorithm)
    {
        Issuer = issuer;
        SerialNumber = serialNumber;
        SubjectPublicKeyInfo =
            new SubjectPublicKeyInfo(subjectPublicKeyAlgorithm);
    }

    public string Issuer { get; }
    public BigInteger SerialNumber { get; }
    public SubjectPublicKeyInfo SubjectPublicKeyInfo { get; }

    public static TbsCertificate GetInstance(object value)
    {
        if (value is not Asn1Primitive primitive)
            throw new CryptographicException(
                "TBSCertificate input must be an ASN.1 primitive.");
        var reader = new AsnReader(primitive.Encode(), AsnEncodingRules.DER);
        var tbs = reader.ReadSequence();
        if (tbs.HasData &&
            tbs.PeekTag().HasSameClassAndValue(
                new Asn1Tag(TagClass.ContextSpecific, 0, isConstructed: true)))
        {
            tbs.ReadEncodedValue();
        }
        var serialNumber = tbs.ReadInteger();
        tbs.ReadEncodedValue();
        var issuerBytes = tbs.ReadEncodedValue().ToArray();
        tbs.ReadEncodedValue();
        tbs.ReadEncodedValue();
        var subjectPublicKeyInfo = tbs.ReadSequence();
        var algorithm = ReadAlgorithmIdentifier(subjectPublicKeyInfo);
        var issuer = new X500DistinguishedName(issuerBytes).Name;
        return new TbsCertificate(issuer, serialNumber, algorithm);
    }

    private static AlgorithmIdentifier ReadAlgorithmIdentifier(
        AsnReader subjectPublicKeyInfo)
    {
        var identifier = subjectPublicKeyInfo.ReadSequence();
        var oid = new Asn1ObjectIdentifier(identifier.ReadObjectIdentifier());
        Asn1Primitive? parameters = identifier.HasData
            ? new Asn1Primitive(identifier.ReadEncodedValue().ToArray())
            : null;
        return new AlgorithmIdentifier(oid, parameters, true);
    }
}

internal sealed class IssuerAndSerialNumber : Asn1Primitive
{
    public IssuerAndSerialNumber(string issuer, BigInteger serialNumber)
    {
        JavaCompat.ThrowIfNullOrWhiteSpace(issuer, nameof(issuer));
        Issuer = issuer;
        SerialNumber = serialNumber;
    }

    public string Issuer { get; }
    public BigInteger SerialNumber { get; }

    internal void Write(AsnWriter writer)
    {
        writer.PushSequence();
        writer.WriteEncodedValue(new X500DistinguishedName(Issuer).RawData);
        writer.WriteInteger(SerialNumber);
        writer.PopSequence();
    }
}

internal sealed class RecipientIdentifier : Asn1Primitive
{
    public RecipientIdentifier(IssuerAndSerialNumber issuerAndSerial)
    {
        IssuerAndSerial = issuerAndSerial ??
            throw new ArgumentNullException(nameof(issuerAndSerial));
    }

    public IssuerAndSerialNumber IssuerAndSerial { get; }
}

internal sealed class KeyTransRecipientInfo : Asn1Primitive
{
    public KeyTransRecipientInfo(
        RecipientIdentifier recipientIdentifier,
        AlgorithmIdentifier keyEncryptionAlgorithm,
        DerOctetString encryptedKey)
    {
        RecipientIdentifier = recipientIdentifier ??
            throw new ArgumentNullException(nameof(recipientIdentifier));
        KeyEncryptionAlgorithm = keyEncryptionAlgorithm ??
            throw new ArgumentNullException(nameof(keyEncryptionAlgorithm));
        EncryptedKey = encryptedKey ??
            throw new ArgumentNullException(nameof(encryptedKey));
    }

    public RecipientIdentifier RecipientIdentifier { get; }
    public AlgorithmIdentifier KeyEncryptionAlgorithm { get; }
    public DerOctetString EncryptedKey { get; }

    internal void Write(AsnWriter writer)
    {
        writer.PushSequence();
        writer.WriteInteger(0);
        RecipientIdentifier.IssuerAndSerial.Write(writer);
        KeyEncryptionAlgorithm.Write(writer);
        writer.WriteOctetString(EncryptedKey.Contents);
        writer.PopSequence();
    }
}

internal sealed class RecipientInfo : Asn1Primitive
{
    public RecipientInfo(KeyTransRecipientInfo info)
    {
        Info = info ?? throw new ArgumentNullException(nameof(info));
    }

    public KeyTransRecipientInfo Info { get; }
}

internal sealed class EncryptedContentInfo : Asn1Primitive
{
    public EncryptedContentInfo(
        Asn1ObjectIdentifier contentType,
        AlgorithmIdentifier contentEncryptionAlgorithm,
        DerOctetString encryptedContent)
    {
        ContentType = contentType ??
            throw new ArgumentNullException(nameof(contentType));
        ContentEncryptionAlgorithm = contentEncryptionAlgorithm ??
            throw new ArgumentNullException(nameof(contentEncryptionAlgorithm));
        EncryptedContent = encryptedContent ??
            throw new ArgumentNullException(nameof(encryptedContent));
    }

    public Asn1ObjectIdentifier ContentType { get; }
    public AlgorithmIdentifier ContentEncryptionAlgorithm { get; }
    public DerOctetString EncryptedContent { get; }

    internal void Write(AsnWriter writer)
    {
        writer.PushSequence();
        writer.WriteObjectIdentifier(ContentType.Id);
        ContentEncryptionAlgorithm.Write(writer);
        writer.WriteOctetString(
            EncryptedContent.Contents,
            new Asn1Tag(TagClass.ContextSpecific, 0));
        writer.PopSequence();
    }
}

internal sealed class EnvelopedData : Asn1Primitive
{
    public EnvelopedData(
        object? _,
        Asn1Set recipientInfos,
        EncryptedContentInfo encryptedContentInfo,
        Asn1Set? __)
    {
        RecipientInfos = recipientInfos ??
            throw new ArgumentNullException(nameof(recipientInfos));
        EncryptedContentInfo = encryptedContentInfo ??
            throw new ArgumentNullException(nameof(encryptedContentInfo));
    }

    public Asn1Set RecipientInfos { get; }
    public EncryptedContentInfo EncryptedContentInfo { get; }

    internal void Write(AsnWriter writer)
    {
        writer.PushSequence();
        writer.WriteInteger(0);
        writer.PushSetOf();
        foreach (var recipient in RecipientInfos.Values)
        {
            if (recipient is not RecipientInfo recipientInfo)
                throw new CryptographicException(
                    "CMS recipient set contains a non-recipient value.");
            recipientInfo.Info.Write(writer);
        }
        writer.PopSetOf();
        EncryptedContentInfo.Write(writer);
        writer.PopSequence();
    }
}

internal sealed class CmsContentInfo : Asn1Primitive
{
    public CmsContentInfo(
        Asn1ObjectIdentifier contentType,
        Asn1Primitive content)
    {
        ContentType = contentType ??
            throw new ArgumentNullException(nameof(contentType));
        Content = content ??
            throw new ArgumentNullException(nameof(content));
    }

    public Asn1ObjectIdentifier ContentType { get; }
    public Asn1Primitive Content { get; }

    public Asn1Primitive ToAsn1Primitive()
    {
        if (Content is not EnvelopedData enveloped)
            throw new CryptographicException(
                "CMS ContentInfo currently requires EnvelopedData content.");
        var writer = new AsnWriter(AsnEncodingRules.DER);
        writer.PushSequence();
        writer.WriteObjectIdentifier(ContentType.Id);
        var contentTag =
            new Asn1Tag(TagClass.ContextSpecific, 0, isConstructed: true);
        writer.PushSequence(contentTag);
        enveloped.Write(writer);
        writer.PopSequence(contentTag);
        writer.PopSequence();
        return new Asn1Primitive(writer.Encode());
    }
}
