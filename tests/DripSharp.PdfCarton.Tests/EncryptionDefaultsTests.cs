// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Security.Cryptography.Pkcs;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// What a protection policy writes when nothing is chosen: AES-256, unlike Java PDFBox, which
/// writes RC4 with a 40-bit key. Files with the old defaults must still open.
/// </summary>
public sealed class EncryptionDefaultsTests {
    const string Title = "Encrypted title";
    const string Aes256Cbc = "2.16.840.1.101.3.4.1.42";
    const string Rc2Cbc = "1.2.840.113549.3.2";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void APasswordPolicyWritesAes256(bool objectStreams) {
        var pdf = Protected(NewPasswordPolicy(), objectStreams);

        Assert.Throws<InvalidPasswordException>(() => Loader.LoadPDF(pdf));
        foreach (var password in new[] { "user", "owner" }) {
            using var loaded = Loader.LoadPDF(pdf, password);
            var encryption = loaded.Encryption;
            Assert.Equal((5, 6, 256), (encryption.Version, encryption.Revision, encryption.Length));
            Assert.Equal(COSName.StdCf, encryption.StreamFilterName);
            Assert.Equal(COSName.StdCf, encryption.StringFilterName);
            Assert.Equal(COSName.Aesv3, encryption.StdCryptFilterDictionary.CryptFilterMethod);
            Assert.Equal(Title, loaded.DocumentInformation.Title);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ACertificatePolicyWritesAes256(bool objectStreams) {
        var pdf = Protected(NewCertificatePolicy(), objectStreams);

        using var loaded = LoadForRecipient(pdf);
        var encryption = loaded.Encryption;
        Assert.Equal((5, 256), (encryption.Version, encryption.Length));
        Assert.Equal(COSName.DefaultCryptFilter, encryption.StreamFilterName);
        Assert.Equal(COSName.DefaultCryptFilter, encryption.StringFilterName);
        var filter = encryption.DefaultCryptFilterDictionary;
        Assert.Equal(COSName.Aesv3, filter.CryptFilterMethod);
        Assert.Equal(Aes256Cbc, EnvelopeCipher(filter.COSObject));
        Assert.Equal(Title, loaded.DocumentInformation.Title);
    }

    // The handler gets its policy after it was made, so not from its constructor.
    [Fact]
    public void AHandlerThatGetsItsPolicyLaterWritesAes256() {
        using var document = NewDocument();
        ISecurityHandler handler = new StandardSecurityHandler();
        Assert.Equal(40, handler.KeyLength); // what a file without /Length has
        handler.SetProtectionPolicy(NewPasswordPolicy());
        document.SetEncryptionDictionary(new PDEncryption { SecurityHandler = handler });

        using var loaded = Loader.LoadPDF(Save(document, false), "user");
        Assert.Equal((5, 256), (loaded.Encryption.Version, loaded.Encryption.Length));
        Assert.Equal(Title, loaded.DocumentInformation.Title);
    }

    [Theory]
    [InlineData(40, null, 1, false)]
    [InlineData(40, true, 1, false)]
    [InlineData(128, null, 2, false)]
    [InlineData(128, false, 2, false)]
    [InlineData(128, true, 4, true)]
    [InlineData(256, null, 5, true)]
    public void ChosenSettingsAreKept(int bits, bool? preferAes, int version, bool aes) {
        foreach (var policy in new ProtectionPolicy[] { NewPasswordPolicy(), NewCertificatePolicy() }) {
            policy.EncryptionKeyLength = bits;
            if (preferAes is { } value) {
                policy.IsPreferAES = value;
            }
            var pdf = Protected(policy, false);

            var forPassword = policy is StandardProtectionPolicy;
            using var loaded = forPassword ? Loader.LoadPDF(pdf, "user") : LoadForRecipient(pdf);
            var encryption = loaded.Encryption;
            Assert.Equal((version, bits), (encryption.Version, encryption.Length));
            Assert.Equal(aes, encryption.SecurityHandler.IsAES);
            Assert.Equal(Title, loaded.DocumentInformation.Title);
            if (!forPassword) {
                var recipients = encryption.DefaultCryptFilterDictionary?.COSObject;
                Assert.Equal(Aes256Cbc, EnvelopeCipher(recipients ?? encryption.COSObject));
            }
        }
    }

    // PdfCarton wrote these files at commit 97b30502, before the defaults changed.
    [Fact]
    public void FilesWithTheOldDefaultsOpen() {
        foreach (var password in new[] { "user", "owner" }) {
            using var loaded = Loader.LoadPDF(Fixture("old-default-password.pdf"), password);
            var encryption = loaded.Encryption;
            Assert.Equal((1, 3, 40), (encryption.Version, encryption.Revision, encryption.Length));
            Assert.False(encryption.SecurityHandler.IsAES);
            Assert.Equal(Title, loaded.DocumentInformation.Title);
        }

        using var forRecipient = LoadForRecipient(Fixture("old-default-certificate.pdf"));
        Assert.Equal((1, 40), (forRecipient.Encryption.Version, forRecipient.Encryption.Length));
        Assert.Equal(Rc2Cbc, EnvelopeCipher(forRecipient.Encryption.COSObject));
        Assert.Equal(Title, forRecipient.DocumentInformation.Title);
    }

    // Protect keeps the /Encrypt dictionary of a loaded file, with entries that the new
    // protection does not write. "test1" and "test2" are recipients; the files have "test1".
    [Theory]
    [InlineData("old-default-certificate.pdf", "test1")]
    [InlineData("old-default-certificate.pdf", "test2")]
    [InlineData("old-default-certificate.pdf", null)]
    [InlineData("old-default-password.pdf", "test1")]
    [InlineData("old-default-password.pdf", null)]
    public void AFileWithTheOldDefaultsCanBeProtectedAgain(string fixture, string? recipient) {
        const string content = "0 0 10 10 re f";
        byte[] pdf;
        using (var document = fixture == "old-default-password.pdf"
            ? Loader.LoadPDF(Fixture(fixture), "owner")
            : LoadForRecipient(Fixture(fixture))
        ) {
            var contents =
                new PDStream(document, new MemoryStream(Encoding.ASCII.GetBytes(content)));
            document.GetPage(0).SetContents(contents);
            document.Protect(
                recipient == null ? NewPasswordPolicy() : NewCertificatePolicy(recipient)
            );
            pdf = Save(document, false);
        }

        using var loaded =
            recipient == null ? Loader.LoadPDF(pdf, "user") : LoadForRecipient(pdf, recipient);
        Assert.Equal((5, 256), (loaded.Encryption.Version, loaded.Encryption.Length));
        Assert.True(loaded.Encryption.SecurityHandler.IsAES);
        Assert.Equal(Title, loaded.DocumentInformation.Title);
        using var reader = new StreamReader(loaded.GetPage(0).GetContents());
        Assert.Equal(content, reader.ReadToEnd());
    }

    static StandardProtectionPolicy NewPasswordPolicy() =>
        new("owner", "user", new AccessPermission());

    static PublicKeyProtectionPolicy NewCertificatePolicy(string recipient = "test1") {
        using var certificate = Resource(recipient + ".der");
        var policy = new PublicKeyProtectionPolicy();
        policy.AddRecipient(new PublicKeyRecipient {
            Permission = new AccessPermission(),
            X509 = JavaCertificateFactory.GetInstance("X.509").GenerateCertificate(certificate),
        });
        return policy;
    }

    static PDDocument NewDocument() {
        var document = new PDDocument();
        document.AddPage(new PDPage());
        document.DocumentInformation.Title = Title;
        return document;
    }

    static byte[] Protected(ProtectionPolicy policy, bool objectStreams) {
        using var document = NewDocument();
        document.Protect(policy);
        return Save(document, objectStreams);
    }

    static byte[] Save(PDDocument document, bool objectStreams) {
        using var output = new MemoryStream();
        document.Save(
            output,
            objectStreams ? CompressParameters.DefaultCompression : CompressParameters.NoCompression
        );
        return output.ToArray();
    }

    static PDDocument LoadForRecipient(byte[] pdf, string recipient = "test1") {
        using var keyStore = Resource(recipient + ".pfx");
        return Loader.LoadPDF(pdf, recipient, keyStore, null);
    }

    // The cipher that protects the seed of the file's key, for each recipient.
    static string? EnvelopeCipher(COSDictionary dictionary) {
        var envelope = new EnvelopedCms();
        envelope.Decode(
            ((COSString)dictionary.GetCOSArray(COSName.Recipients).GetObject(0)).GetBytes()
        );
        return envelope.ContentEncryptionAlgorithm.Oid.Value;
    }

    static Stream Resource(string name) => Support.ResourceStream(
        typeof(DripSharp.PdfCarton.Encryption.TestPublicKeyEncryption),
        name
    );

    static byte[] Fixture(string name) =>
        File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));
}
