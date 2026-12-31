// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Formats.Asn1;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// The key store passed to <see cref="Loader"/> holds the caller's private key. Loading must not
/// leave a copy of it on disk.
/// </summary>
public sealed class KeyStorePrivateKeyTests {
    const string Password = "key store password";
    const string Title = "Encrypted title";
    const string RsaPss = "1.2.840.113549.1.1.10";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ALoadLeavesNoKeyFile(bool dispose) {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows has these key folders.");
        using var recipient = NewCertificate("CN=PdfCarton key file test");
        var pdf = ProtectedFor(recipient);
        var keyStore = recipient.Export(X509ContentType.Pkcs12, Password);
        var started = DateTime.UtcNow;
        var documents = new List<PDDocument>();

        for (var i = 0; i < 5; i++) {
            var document = Loader.LoadPDF(pdf, Password, new MemoryStream(keyStore), null);
            Assert.Equal(Title, document.DocumentInformation.Title);
            documents.Add(document);
            if (dispose) {
                document.Dispose();
            }
        }

        Assert.Empty(KeyFilesOf(recipient, started));
        documents.ForEach(document => document.Dispose());
    }

    [Fact]
    public void AFailedLoadLeavesNoKeyFile() {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows has these key folders.");
        using var recipient = NewCertificate("CN=PdfCarton recipient");
        using var stranger = NewCertificate("CN=PdfCarton stranger");
        var pdf = ProtectedFor(recipient);
        var keyStore = stranger.Export(X509ContentType.Pkcs12, Password);
        var started = DateTime.UtcNow;

        for (var i = 0; i < 5; i++) {
            Assert.Throws<IOException>(() =>
                Loader.LoadPDF(pdf, Password, new MemoryStream(keyStore), null)
            );
        }

        Assert.Empty(KeyFilesOf(stranger, started));
    }

    // Windows cannot import an RSASSA-PSS key without storing it, so here the files must be removed.
    [Fact]
    public void AKeyStoreThatAlsoHoldsAnRsaPssKeyOpensAndLeavesNoKeyFile() {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows has these key folders.");
        using var recipient = NewCertificate("CN=PdfCarton recipient");
        using var pssKey = RSA.Create(2048);
        using var pssCertificate = NewPssCertificate(pssKey);
        var pdf = ProtectedFor(recipient);
        using var recipientKey = recipient.GetRSAPrivateKey()!;
        var keyStore = NewKeyStore(
            (recipient, recipientKey.ExportPkcs8PrivateKey()),
            (pssCertificate, PssPrivateKey(pssKey))
        );
        var started = DateTime.UtcNow;

        // The certificates have no names, so their aliases are their positions.
        var opened = 0;
        foreach (var alias in new[] { "0", "1" }) {
            try {
                using var document =
                    Loader.LoadPDF(pdf, Password, new MemoryStream(keyStore), alias);
                Assert.Equal(Title, document.DocumentInformation.Title);
                opened++;
            } catch (IOException e) {
                Assert.Contains("The certificate matches none of", e.Message);
            }
        }

        Assert.Equal(1, opened);
        Assert.Empty(KeyFilesOf(recipient, started));
        Assert.Empty(KeyFilesOf(pssKey, started));
    }

    // The tests above prove nothing if a stored key cannot be recognized.
    [Fact]
    public void AStoredKeyIsFound() {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows has these key folders.");
        using var certificate = NewCertificate("CN=PdfCarton stored key");
        var keyStore = certificate.Export(X509ContentType.Pkcs12, Password);
        var started = DateTime.UtcNow;

        using (X509CertificateLoader.LoadPkcs12(keyStore, Password, X509KeyStorageFlags.Exportable)) {
            Assert.Single(KeyFilesOf(certificate, started));
        }

        Assert.Empty(KeyFilesOf(certificate, started));
    }

    static X509Certificate2 NewCertificate(string subject) {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest(
            subject,
            key,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1
        );
        var now = DateTimeOffset.UtcNow;
        return request.CreateSelfSigned(now.AddDays(-1), now.AddDays(1));
    }

    static X509Certificate2 NewPssCertificate(RSA key) {
        var publicKey =
            new PublicKey(new Oid(RsaPss), null, new AsnEncodedData(key.ExportRSAPublicKey()));
        var name = new X500DistinguishedName("CN=PdfCarton RSASSA-PSS");
        var now = DateTimeOffset.UtcNow;
        return new CertificateRequest(name, publicKey, HashAlgorithmName.SHA256).Create(
            name,
            X509SignatureGenerator.CreateForRSA(key, RSASignaturePadding.Pkcs1),
            now.AddDays(-1),
            now.AddDays(1),
            new byte[] { 7 }
        );
    }

    static byte[] PssPrivateKey(RSA key) {
        var writer = new AsnWriter(AsnEncodingRules.DER);
        using (writer.PushSequence()) {
            writer.WriteInteger(0);
            using (writer.PushSequence()) {
                writer.WriteObjectIdentifier(RsaPss);
            }
            writer.WriteOctetString(key.ExportRSAPrivateKey());
        }
        return writer.Encode();
    }

    static byte[] NewKeyStore(params (X509Certificate2 Certificate, byte[] Key)[] entries) {
        var encryption = new PbeParameters(
            PbeEncryptionAlgorithm.TripleDes3KeyPkcs12,
            HashAlgorithmName.SHA1,
            2000
        );
        var keys = new Pkcs12SafeContents();
        var certificates = new Pkcs12SafeContents();
        for (var i = 0; i < entries.Length; i++) {
            var id = new Pkcs9LocalKeyId(new[] { (byte)(i + 1) });
            var key = Pkcs8PrivateKeyInfo.Decode(entries[i].Key, out _);
            keys.AddSafeBag(new Pkcs12ShroudedKeyBag(key.Encrypt(Password, encryption)) {
                Attributes = { id },
            });
            certificates.AddCertificate(entries[i].Certificate).Attributes.Add(id);
        }
        var builder = new Pkcs12Builder();
        builder.AddSafeContentsUnencrypted(keys);
        builder.AddSafeContentsUnencrypted(certificates);
        builder.SealWithMac(Password, HashAlgorithmName.SHA1, 2000);
        return builder.Encode();
    }

    static byte[] ProtectedFor(X509Certificate2 recipient) {
        var policy = new PublicKeyProtectionPolicy();
        policy.AddRecipient(new PublicKeyRecipient {
            Permission = new AccessPermission(),
            X509 = X509CertificateLoader.LoadCertificate(recipient.RawData),
        });
        using var document = new PDDocument();
        document.AddPage(new PDPage());
        document.DocumentInformation.Title = Title;
        document.Protect(policy);
        using var output = new MemoryStream();
        document.Save(output);
        return output.ToArray();
    }

    /// <summary>
    /// Key files hold the modulus in clear. Looking for it leaves out the files that other tests
    /// and programs write at the same time.
    /// </summary>
    static List<string> KeyFilesOf(X509Certificate2 certificate, DateTime since) {
        using var key = certificate.GetRSAPublicKey()!;
        return KeyFilesOf(key, since);
    }

    static List<string> KeyFilesOf(RSA key, DateTime since) {
        var modulus = key.ExportParameters(false).Modulus!;
        var reversed = Enumerable.Reverse(modulus).ToArray();
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Microsoft",
            "Crypto"
        );
        var found = new List<string>();
        if (!Directory.Exists(folder)) {
            return found;
        }
        foreach (var path in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)) {
            try {
                if (File.GetLastWriteTimeUtc(path) < since.AddMinutes(-1)) {
                    continue;
                }
                var content = File.ReadAllBytes(path).AsSpan();
                if (content.IndexOf(modulus) >= 0 || content.IndexOf(reversed) >= 0) {
                    found.Add(path);
                }
            } catch (Exception e) when (e is IOException or UnauthorizedAccessException) {
                // Another process removed the file or has it open.
            }
        }
        return found;
    }
}
