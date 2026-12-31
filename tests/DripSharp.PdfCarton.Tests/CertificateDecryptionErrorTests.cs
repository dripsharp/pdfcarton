// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Formats.Asn1;
using System.Numerics;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Extensions.Logging;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Who sends a file for a certificate must not learn from the error how far its decryption got.
/// Knowing whether the RSA padding was right is enough to decrypt with the private key
/// (Bleichenbacher's attack).
/// </summary>
public sealed class CertificateDecryptionErrorTests : IDisposable {
    const string Password = "key store password";
    const string Aes128Cbc = "2.16.840.1.101.3.4.1.2";
    const string Aes192Cbc = "2.16.840.1.101.3.4.1.22";
    const string Aes256Cbc = "2.16.840.1.101.3.4.1.42";
    const string Rc2Cbc = "1.2.840.113549.3.2";

    readonly RSA key = RSA.Create(2048);
    readonly X509Certificate2 certificate;
    readonly byte[] keyStore;

    public CertificateDecryptionErrorTests() {
        var now = DateTimeOffset.UtcNow;
        certificate = new CertificateRequest(
            "CN=PdfCarton decryption errors",
            key,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1
        ).CreateSelfSigned(now.AddDays(-1), now.AddDays(1));
        keyStore = certificate.Export(X509ContentType.Pkcs12, Password);
    }

    public void Dispose() {
        certificate.Dispose();
        key.Dispose();
    }

    [Theory]
    [InlineData(Aes128Cbc, 16)]
    [InlineData(Aes192Cbc, 24)]
    [InlineData(Aes256Cbc, 32)]
    [InlineData(Rc2Cbc, 16)]
    public void EveryFailureOfTheMatchingRecipientGivesTheSameError(string cipher, int keySize) {
        // The envelopes are right but for what each failure changes.
        using (Load(Envelope(cipher, keySize))) { }

        var errors = Failures(cipher, keySize)
            .ToDictionary(failure => failure.Name, failure => LoadError(failure.Envelope));

        var expected = (
            typeof(IOException),
            "The recipient entry of the certificate cannot be decrypted",
            (Exception?)null
        );
        Assert.All(
            errors,
            error => Assert.Equal(
                expected,
                (error.Value.GetType(), error.Value.Message, error.Value.InnerException)
            )
        );
    }

    // An entry that cannot be read must not show whether the one before it was decrypted.
    [Fact]
    public void AnUnreadableLaterEntryGivesTheSameErrorWhetherTheFirstIsDecryptedOrNot() {
        var unreadable = new byte[] { 0x30, 0x01, 0x00 };
        var decrypted = LoadError(Envelope(Aes256Cbc, 32), unreadable);

        foreach (var failure in Failures(Aes256Cbc, 32)) {
            var error = LoadError(failure.Envelope, unreadable);
            Assert.Equal(
                (decrypted.GetType(), decrypted.Message, decrypted.InnerException?.Message),
                (error.GetType(), error.Message, error.InnerException?.Message)
            );
        }
    }

    [Fact]
    public void TheDebugLogNamesTheCause() {
        var log = new DebugLog();
        PdfCartonSettings.LoggerFactory = log;
        try {
            foreach (var failure in Failures(Aes256Cbc, 32)) {
                log.Messages.Clear();
                LoadError(failure.Envelope);
                Assert.Contains(log.Messages, message => message.EndsWith(failure.Logged));
            }
        } finally {
            PdfCartonSettings.LoggerFactory = null;
        }
    }

    IEnumerable<(string Name, byte[] Envelope, string Logged)> Failures(
        string cipher,
        int keySize
    ) {
        const string rsa = "RSA cannot decrypt the content key";
        const string size = "the content key has a wrong size";
        const string content = "the content cannot be decrypted with the content key";
        const string length = "the content has a wrong length";

        // 1 encrypts to 1, and a block that is 1 has no PKCS #1 padding.
        var one = new byte[key.KeySize / 8];
        one[^1] = 1;
        yield return ("padding", Envelope(cipher, keySize, encryptedKey: one), rsa);
        yield return ("short RSA block", Envelope(cipher, keySize, encryptedKey: [1, 2, 3]), rsa);
        yield return ("no key", Envelope(cipher, keySize, sentKeySize: 0), size);
        yield return ("short key", Envelope(cipher, keySize, sentKeySize: 3), size);
        yield return ("long key", Envelope(cipher, keySize, sentKeySize: 200), size);
        yield return ("no plaintext", Envelope(cipher, keySize, plaintextLength: 0), length);
        yield return ("short plaintext", Envelope(cipher, keySize, plaintextLength: 23), length);
        yield return ("long plaintext", Envelope(cipher, keySize, plaintextLength: 25), length);
        yield return ("cut content", Envelope(cipher, keySize, cutContent: 1), content);
        // Windows refuses a short RC2 IV before a recipient is looked for.
        if (cipher != Rc2Cbc) {
            yield return ("short IV", Envelope(cipher, keySize, ivLength: 3), content);
        }
    }

    IOException LoadError(params byte[][] envelopes) =>
        Assert.IsType<IOException>(Record.Exception(() => Load(envelopes).Dispose()));

    PdModel.PDDocument Load(params byte[][] envelopes) =>
        Loader.LoadPDF(Pdf(envelopes), Password, new MemoryStream(keyStore), null);

    static byte[] Pdf(byte[][] envelopes) {
        var recipients = string.Concat(envelopes.Select(e => $"<{Convert.ToHexString(e)}>"));
        string[] objects = [
            "<</Type/Catalog/Pages 2 0 R>>",
            "<</Type/Pages/Kids[3 0 R]/Count 1>>",
            "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>",
            "<</Filter/Adobe.PubSec/SubFilter/adbe.pkcs7.s4/V 2/Length 128"
                + $"/Recipients[{recipients}]>>",
        ];
        var pdf = new StringBuilder("%PDF-1.7\n");
        var xref = new StringBuilder("xref\n0 5\n0000000000 65535 f \n");
        for (var i = 0; i < objects.Length; i++) {
            xref.Append($"{pdf.Length:D10} 00000 n \n");
            pdf.Append($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }
        var start = pdf.Length;
        pdf.Append(xref);
        pdf.Append($"trailer\n<</Size 5/Root 1 0 R/Encrypt 4 0 R>>\nstartxref\n{start}\n%%EOF\n");
        return Encoding.ASCII.GetBytes(pdf.ToString());
    }

    /// <summary>A CMS EnvelopedData (RFC 5652) for the certificate.</summary>
    byte[] Envelope(
        string cipher,
        int keySize,
        byte[]? encryptedKey = null,
        int? sentKeySize = null,
        int plaintextLength = 24,
        int cutContent = 0,
        int? ivLength = null
    ) {
        using SymmetricAlgorithm algorithm = cipher == Rc2Cbc ? RC2.Create() : Aes.Create();
        algorithm.Key = RandomNumberGenerator.GetBytes(keySize);
        var content = algorithm.EncryptCbc(new byte[plaintextLength], algorithm.IV);
        encryptedKey ??= key.Encrypt(
            sentKeySize is { } size ? new byte[size] : algorithm.Key,
            RSAEncryptionPadding.Pkcs1
        );
        var iv = algorithm.IV.AsSpan(0, ivLength ?? algorithm.IV.Length);

        var writer = new AsnWriter(AsnEncodingRules.DER);
        using (writer.PushSequence()) {
            writer.WriteObjectIdentifier("1.2.840.113549.1.7.3");
            using (writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0)))
            using (writer.PushSequence()) {
                writer.WriteInteger(0);
                using (writer.PushSetOf())
                using (writer.PushSequence()) {
                    writer.WriteInteger(0);
                    using (writer.PushSequence()) {
                        writer.WriteEncodedValue(certificate.IssuerName.RawData);
                        writer.WriteInteger(
                            new BigInteger(certificate.SerialNumberBytes.Span, true, true)
                        );
                    }
                    using (writer.PushSequence()) {
                        writer.WriteObjectIdentifier("1.2.840.113549.1.1.1");
                        writer.WriteNull();
                    }
                    writer.WriteOctetString(encryptedKey);
                }
                using (writer.PushSequence()) {
                    writer.WriteObjectIdentifier("1.2.840.113549.1.7.1");
                    using (writer.PushSequence()) {
                        writer.WriteObjectIdentifier(cipher);
                        if (cipher == Rc2Cbc) {
                            using (writer.PushSequence()) {
                                writer.WriteInteger(58); // 128 bits, RFC 2268
                                writer.WriteOctetString(iv);
                            }
                        } else {
                            writer.WriteOctetString(iv);
                        }
                    }
                    writer.WriteOctetString(
                        content.AsSpan(0, content.Length - cutContent),
                        new Asn1Tag(TagClass.ContextSpecific, 0)
                    );
                }
            }
        }
        return writer.Encode();
    }

    sealed class DebugLog : ILoggerFactory, ILogger {
        internal List<string> Messages { get; } = [];

        public ILogger CreateLogger(string categoryName) => this;

        public void AddProvider(ILoggerProvider provider) => throw new NotSupportedException();

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel == LogLevel.Debug;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter
        ) {
            if (IsEnabled(logLevel)) {
                Messages.Add(formatter(state, exception));
            }
        }

        public void Dispose() { }
    }
}
