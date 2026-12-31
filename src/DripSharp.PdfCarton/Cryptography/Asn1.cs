// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Security.Cryptography;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cryptography;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

static class Asn1Encoding {
    public const string DER = "DER";
}

class Asn1Primitive {
    readonly byte[]? encoded;

    protected Asn1Primitive() { }

    internal Asn1Primitive(byte[] encoded) {
        ArgumentNullException.ThrowIfNull(encoded);
        this.encoded = (byte[])encoded.Clone();
    }

    internal virtual byte[] Encode() => encoded is null
        ? throw new CryptographicException($"{GetType().Name} does not have a standalone DER encoding.")
        : (byte[])encoded.Clone();

    public void EncodeTo(Stream destination, string encoding) {
        ArgumentNullException.ThrowIfNull(destination);
        if (!string.Equals(encoding, Asn1Encoding.DER, StringComparison.Ordinal)) {
            throw new CryptographicException($"Unsupported ASN.1 encoding `{encoding}`.");
        }
        var bytes = Encode();
        destination.Write(bytes, 0, bytes.Length);
    }
}

sealed class Asn1InputStream : IDisposable {
    readonly byte[] encoded;

    public Asn1InputStream(byte[] encoded) {
        ArgumentNullException.ThrowIfNull(encoded);
        this.encoded = JavaCompat.CopyBytes(encoded);
    }

    public Asn1Primitive ReadObject() => new(encoded);

    public void Dispose() { }
}

sealed class Asn1ObjectIdentifier : Asn1Primitive {
    public Asn1ObjectIdentifier(string id) {
        JavaCompat.ThrowIfNullOrWhiteSpace(id, nameof(id));
        Id = id;
    }

    public string Id { get; }
}

sealed class DerOctetString : Asn1Primitive {
    public DerOctetString(byte[] contents) {
        ArgumentNullException.ThrowIfNull(contents);
        Contents = JavaCompat.CopyBytes(contents);
    }

    internal byte[] Contents { get; }

    internal override byte[] Encode() {
        var writer = new AsnWriter(AsnEncodingRules.DER);
        writer.WriteOctetString(Contents);
        return writer.Encode();
    }
}

class Asn1Set : Asn1Primitive {
    internal Asn1Set(IReadOnlyList<Asn1Primitive> values) {
        Values = values;
    }

    internal IReadOnlyList<Asn1Primitive> Values { get; }
}

sealed class DerSet : Asn1Set {
    public DerSet(Asn1Primitive value) : base(new[] { value }) { }
}

static class PkcsObjectIdentifiers {
    public static readonly Asn1ObjectIdentifier RC2_CBC = new("1.2.840.113549.3.2");
    public static readonly Asn1ObjectIdentifier AES256_CBC = new("2.16.840.1.101.3.4.1.42");
    public static readonly Asn1ObjectIdentifier Data = new("1.2.840.113549.1.7.1");
    public static readonly Asn1ObjectIdentifier EnvelopedData = new("1.2.840.113549.1.7.3");
}
