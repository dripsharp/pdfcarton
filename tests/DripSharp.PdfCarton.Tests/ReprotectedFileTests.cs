// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Cryptography;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Protecting a loaded file that is encrypted already. Nothing of its /Encrypt dictionary may
/// stay: the new keys do not fit entries such as /EncryptMetadata false.
/// </summary>
public sealed class ReprotectedFileTests {
    const string Title = "Encrypted title";
    const string Content = "0 0 10 10 re f";
    const string Metadata = "<?xpacket begin='' id='W5M0MpCehiHzreSzNTczkc9d'?><a/><?xpacket end='w'?>";

    static readonly string[] Protections = {
        "rc4-40",
        "rc4-128",
        "aes-128",
        "aes-256",
        "cert-rc4-40",
        "cert-rc4-128",
        "cert-aes-128",
        "cert-aes-256",
    };

    static readonly COSName Eff = COSName.GetPDFName("EFF");

    static readonly ConcurrentDictionary<string, byte[]> Sources = new();

    public static TheoryData<string, string> Pairs {
        get {
            var data = new TheoryData<string, string>();
            foreach (var source in Protections) {
                foreach (var target in Protections) {
                    data.Add(source, target);
                }
            }
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void OnlyTheNewProtectionIsInTheFile(string source, string target) {
        string[] expected;
        using (var document = NewDocument()) {
            document.Protect(NewPolicy(target, "new"));
            using var loaded = Load(Save(document, false), target, "new user");
            expected = Entries(loaded.Encryption.COSObject);
        }

        foreach (var objectStreams in new[] { false, true }) {
            using var document = Load(Source(source), source, "old owner");
            document.Protect(NewPolicy(target, "new"));
            // The second file has to be as good as the first.
            Save(document, objectStreams);
            var pdf = Save(document, objectStreams);

            foreach (var password in new[] { "new user", "new owner" }) {
                using var loaded = Load(pdf, target, password);
                AssertContent(loaded);
                Assert.Equal(expected, Entries(loaded.Encryption.COSObject));
            }
            if (!IsForCertificate(target)) {
                foreach (var password in new[] { "", "old user", "old owner" }) {
                    Assert.Throws<InvalidPasswordException>(() => Loader.LoadPDF(pdf, password));
                }
            }
            // Nor may the old dictionary be left as an object that nothing refers to.
            Assert.DoesNotContain("/EFF", Encoding.Latin1.GetString(pdf));
            AssertContent(document);
        }
    }

    // Otherwise the test above would not show anything.
    [Fact]
    public void TheSourcesHaveMetadataThatIsNotEncrypted() {
        foreach (var protection in Protections) {
            var pdf = Source(protection);
            Assert.Contains(Metadata, Encoding.Latin1.GetString(pdf));
            using var loaded = Load(pdf, protection, "old user");
            Assert.False(loaded.Encryption.SecurityHandler.IsDecryptMetadata);
            Assert.True(loaded.Encryption.COSObject.ContainsKey(Eff));
            AssertContent(loaded);
        }
    }

    // A handler of the host can pass its work on to one of the library, which cannot be derived
    // from. The document must keep the one that it was given.
    [Fact]
    public void TheDocumentKeepsItsHandler() {
        using var document = Load(Source("aes-256"), "aes-256", "old owner");
        var handler = new PlainMetadataHandler(NewPolicy("aes-128", "new"), "aes-128", "new user");
        document.Encryption.SecurityHandler = handler;
        var pdf = Save(document, false);

        Assert.Same(handler, document.Encryption.SecurityHandler);
        Assert.Contains(Metadata, Encoding.Latin1.GetString(pdf));
        using var loaded = Load(pdf, "aes-128", "new user");
        AssertContent(loaded);
    }

    static void AssertContent(PDDocument document) {
        Assert.Equal(Title, document.DocumentInformation.Title);
        using var content = new StreamReader(document.GetPage(0).GetContents());
        Assert.Equal(Content, content.ReadToEnd());
        using var metadata = new StreamReader(document.DocumentCatalog.Metadata.CreateInputStream());
        Assert.Equal(Metadata, metadata.ReadToEnd());
    }

    // The names of all entries, and those values that are neither secret nor random.
    static string[] Entries(COSDictionary dictionary) => dictionary.Items
        .SelectMany(entry => dictionary.GetDictionaryObject(entry.Key) switch {
                COSDictionary inner => Entries(inner).Select(name => $"{entry.Key.Value}/{name}"),
                COSName value => new[] { $"{entry.Key.Value} {value.Value}" },
                COSInteger value => new[] { $"{entry.Key.Value} {value.LongValue}" },
                _ => new[] { entry.Key.Value },
            }
        )
        .Order(StringComparer.Ordinal)
        .ToArray();

    static bool IsForCertificate(string protection) => protection.StartsWith("cert-");

    static ProtectionPolicy NewPolicy(string protection, string passwords) {
        ProtectionPolicy policy;
        if (IsForCertificate(protection)) {
            using var certificate = Resource("test1.der");
            var forCertificate = new PublicKeyProtectionPolicy();
            forCertificate.AddRecipient(new PublicKeyRecipient {
                Permission = new AccessPermission(),
                X509 = JavaCertificateFactory.GetInstance("X.509").GenerateCertificate(certificate),
            });
            policy = forCertificate;
        } else {
            policy = new StandardProtectionPolicy(
                passwords + " owner",
                passwords + " user",
                new AccessPermission()
            );
        }
        policy.EncryptionKeyLength = int.Parse(protection.Split('-')[^1]);
        policy.IsPreferAES = protection.Contains("aes");
        return policy;
    }

    static PDDocument NewDocument() {
        var document = new PDDocument();
        var page = new PDPage();
        document.AddPage(page);
        page.SetContents(
            new PDStream(document, new MemoryStream(Encoding.ASCII.GetBytes(Content)))
        );
        document.DocumentInformation.Title = Title;
        document.DocumentCatalog.Metadata =
            new PDMetadata(document, new MemoryStream(Encoding.ASCII.GetBytes(Metadata)));
        return document;
    }

    static byte[] Source(string protection) => Sources.GetOrAdd(
        protection,
        _ => {
            using var document = NewDocument();
            document.SetEncryptionDictionary(new PDEncryption {
                SecurityHandler =
                    new PlainMetadataHandler(NewPolicy(protection, "old"), protection, "old user"),
            });
            return Save(document, false);
        }
    );

    static byte[] Save(PDDocument document, bool objectStreams) {
        using var output = new MemoryStream();
        document.Save(
            output,
            objectStreams ? CompressParameters.DefaultCompression : CompressParameters.NoCompression
        );
        return output.ToArray();
    }

    static PDDocument Load(byte[] pdf, string protection, string password) {
        if (!IsForCertificate(protection)) {
            return Loader.LoadPDF(pdf, password);
        }
        using var keyStore = Resource("test1.pfx");
        return Loader.LoadPDF(pdf, "test1", keyStore, null);
    }

    static Stream Resource(string name) => Support.ResourceStream(
        typeof(DripSharp.PdfCarton.Encryption.TestPublicKeyEncryption),
        name
    );

    /// <summary>
    /// Writes /EncryptMetadata false with a key that fits, and metadata that is not encrypted.
    /// The library reads such files but does not write them.
    /// </summary>
    sealed class PlainMetadataHandler(ProtectionPolicy policy, string protection, string password)
        : ISecurityHandler {
        readonly ISecurityHandler inner =
            SecurityHandlerFactory.Instance.NewSecurityHandlerForPolicy(policy);

        public void PrepareDocumentForEncryption(PDDocument document) {
            inner.PrepareDocumentForEncryption(document);
            var encryption = document.Encryption;
            encryption.COSObject.SetBoolean(COSName.EncryptMetaData, false);
            encryption.COSObject.SetItem(Eff, COSName.Identity);
            var id = document.Document.DocumentID;
            ISecurityHandler reader;
            DecryptionMaterial material;
            if (IsForCertificate(protection)) {
                if (encryption.DefaultCryptFilterDictionary is { } filter) {
                    filter.IsEncryptMetaData = false;
                }
                using var keyStore = Resource("test1.pfx");
                var certificates = CryptoHelpers.CreateKeyStore("PKCS12");
                try {
                    CryptoHelpers.LoadKeyStore(certificates, keyStore, "test1".ToCharArray());
                    material = new PublicKeyDecryptionMaterial(certificates, null, "test1");
                    reader = new PublicKeySecurityHandler();
                    reader.PrepareForDecryption(encryption, id, material);
                } finally {
                    CryptoHelpers.DisposeKeyStore(certificates);
                }
            } else {
                if (encryption.Revision < 5) {
                    encryption.UserKey = new StandardSecurityHandler().ComputeUserPassword(
                        Encoding.Latin1.GetBytes(password),
                        encryption.OwnerKey,
                        encryption.Permissions,
                        ((COSString)id.GetObject(0)).GetBytes(),
                        encryption.Revision,
                        encryption.Length / 8,
                        encryptMetadata: false
                    );
                } else {
                    using var aes = Aes.Create();
                    aes.Key = inner.EncryptionKey;
                    var permissions = aes.DecryptEcb(encryption.Perms, PaddingMode.None);
                    permissions[8] = (byte)'F';
                    encryption.Perms = aes.EncryptEcb(permissions, PaddingMode.None);
                }
                material = new StandardDecryptionMaterial(password);
                reader = new StandardSecurityHandler();
                reader.PrepareForDecryption(encryption, id, material);
            }
            inner.EncryptionKey = reader.EncryptionKey;
        }

        public void EncryptStream(COSStream stream, long objNum, int genNum) {
            if (!COSName.Metadata.Equals(stream.GetCOSName(COSName.Type))) {
                inner.EncryptStream(stream, objNum, genNum);
            }
        }

        public void EncryptString(COSString @string, long objNum, int genNum) =>
            inner.EncryptString(@string, objNum, genNum);

        public bool HasProtectionPolicy => inner.HasProtectionPolicy;
        public ProtectionPolicy ProtectionPolicy => inner.ProtectionPolicy;

        public byte[] EncryptionKey {
            get => inner.EncryptionKey;
            set => inner.EncryptionKey = value;
        }

        public bool IsDecryptMetadata => throw new NotSupportedException();
        public int KeyLength {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }
        public AccessPermission CurrentAccessPermission {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }
        public bool IsAES {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public void SetDecryptMetadata(bool decryptMetadata) => throw new NotSupportedException();

        public void SetStringFilterName(COSName name) => throw new NotSupportedException();

        public void SetStreamFilterName(COSName name) => throw new NotSupportedException();

        public void SetCustomSecureRandom(RandomNumberGenerator random) =>
            throw new NotSupportedException();

        public void PrepareForDecryption(
            PDEncryption encryption,
            COSArray documentIDArray,
            DecryptionMaterial decryptionMaterial
        ) => throw new NotSupportedException();

        public void EncryptDataRC4(byte[] finalKey, Stream input, Stream output) =>
            throw new NotSupportedException();

        public void EncryptDataRC4(byte[] finalKey, byte[] input, Stream output) =>
            throw new NotSupportedException();

        public COSBase Decrypt(COSBase obj, long objNum, long genNum) =>
            throw new NotSupportedException();

        public void DecryptStream(COSStream stream, long objNum, long genNum) =>
            throw new NotSupportedException();

        public void SetProtectionPolicy(ProtectionPolicy value) =>
            throw new NotSupportedException();

        public int ComputeVersionNumber() => throw new NotSupportedException();
    }
}
