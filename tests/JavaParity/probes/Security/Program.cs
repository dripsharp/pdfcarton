using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using DripSharp.PdfCarton;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

static class Program {
    const string FixtureOwnerPassword = "owner";
    const string FixtureUserPassword = "user";
    const string GeneratedOwnerPassword = "owner-0123456789-abcdefghijklmnopqrstuvwxyz";
    const string GeneratedUserPassword = "user-0123456789-abcdefghijklmnopqrstuvwxyz";

    static int Main(string[] args) {
        if (args.Length is < 3 or > 4) {
            Console.Error.WriteLine(
                "usage: <trace.tsv> <exchange-directory> <fixture-root> [--write-only]"
            );
            return 2;
        }

        var trace = Path.GetFullPath(args[0]);
        var exchange = Path.GetFullPath(args[1]);
        var fixtures = Path.GetFullPath(args[2]);
        var writeOnly =
            args.Length == 4 && string.Equals(args[3], "--write-only", StringComparison.Ordinal);
        Directory.CreateDirectory(Path.GetDirectoryName(trace)!);
        Directory.CreateDirectory(exchange);

        var rows = new SortedDictionary<string, string>(StringComparer.Ordinal);
        RunStandardFixtures(rows, fixtures);
        RunStandardRoundTrips(rows, exchange);
        RunPublicKeyFixtures(rows, fixtures);
        RunPublicKeyRoundTrip(rows, exchange, fixtures);
        RunDefaultPolicies(rows, exchange, fixtures);
        RunCmsFailureRows(rows, exchange, fixtures, "dotnet");
        RunSignatureModels(rows);
        RunExternalSigning(rows, exchange, fixtures);
        if (!writeOnly) {
            RunJavaExchange(rows, exchange, fixtures);
        }

        File.WriteAllLines(trace, rows.Select(entry => entry.Key + "\t" + entry.Value));
        return 0;
    }

    static void RunStandardFixtures(IDictionary<string, string> rows, string fixtures) {
        foreach (var bits in new[] { 40, 128, 256 }) {
            var pdf = Path.Combine(
                fixtures,
                "pdfbox",
                "src",
                "test",
                "resources",
                "org",
                "apache",
                "pdfbox",
                "encryption",
                "PasswordSample-" + bits.ToString(CultureInfo.InvariantCulture) + "bit.pdf"
            );
            using var owner = Load(pdf, FixtureOwnerPassword);
            using var user = Load(pdf, FixtureUserPassword);
            Add(
                rows,
                "standard-fixture",
                bits + "-owner",
                Permission(owner.CurrentAccessPermission)
            );
            Add(rows, "standard-fixture", bits + "-user", Permission(user.CurrentAccessPermission));
            Add(
                rows,
                "standard-revision",
                bits.ToString(CultureInfo.InvariantCulture),
                Encryption(owner)
            );
            Add(
                rows,
                "standard-wrong-credentials",
                bits.ToString(CultureInfo.InvariantCulture),
                Failure(() => {
                    using var ignored = Load(pdf, "definitely-wrong");
                })
            );
        }
    }

    static void RunStandardRoundTrips(IDictionary<string, string> rows, string exchange) {
        foreach (var specification in new[] {
            (Bits: 40, Aes: false),
            (Bits: 128, Aes: false),
            (Bits: 128, Aes: true),
            (Bits: 256, Aes: true),
        }) {
            var id = specification.Bits.ToString(CultureInfo.InvariantCulture)
                + (specification.Aes ? "-aes" : "-rc4");
            var path = Path.Combine(exchange, "dotnet-standard-" + id + ".pdf");
            var permission = RestrictedPermission(canPrint: specification.Aes);
            using (var document = new PDDocument()) {
                document.AddPage(new PDPage());
                document.DocumentInformation.Title = "security-roundtrip";
                var policy = new StandardProtectionPolicy(
                    GeneratedOwnerPassword,
                    GeneratedUserPassword,
                    permission
                );
                policy.EncryptionKeyLength = specification.Bits;
                policy.IsPreferAES = specification.Aes;
                document.Protect(policy);
                document.Save(path);
            }

            AddStandardRoundTripRows(rows, path, "dotnet-" + id);
        }
    }

    static void RunPublicKeyFixtures(IDictionary<string, string> rows, string fixtures) {
        var root = EncryptionFixtureRoot(fixtures);
        foreach (var specification in new[] {
            (
                Pdf: "AESkeylength128.pdf",
                Store: "PDFBOX-4421-keystore.pfx",
                Password: "w!z%C*F-JaNdRgUk",
                Alias: "testnutzer",
                Bits: 128
            ),
            (
                Pdf: "AESkeylength256.pdf",
                Store: "PDFBOX-4421-keystore.pfx",
                Password: "w!z%C*F-JaNdRgUk",
                Alias: "testnutzer",
                Bits: 256
            ),
            (
                Pdf: "AES128ExposedMeta.pdf",
                Store: "PDFBOX-5249.p12",
                Password: "",
                Alias: "test",
                Bits: 128
            ),
            (
                Pdf: "AES256ExposedMeta.pdf",
                Store: "PDFBOX-5249.p12",
                Password: "",
                Alias: "test",
                Bits: 256
            ),
        }) {
            using var store = File.OpenRead(Path.Combine(root, specification.Store));
            using var document = Loader.LoadPDF(
                new FileInfo(Path.Combine(root, specification.Pdf)),
                specification.Password,
                store,
                specification.Alias
            );
            Add(
                rows,
                "public-key-fixture",
                specification.Pdf,
                Encryption(document)
                    + ";pages="
                    + document.NumberOfPages.ToString(CultureInfo.InvariantCulture)
            );
        }
    }

    static void RunPublicKeyRoundTrip(
        IDictionary<string, string> rows,
        string exchange,
        string fixtures
    ) {
        var root = EncryptionFixtureRoot(fixtures);
        var certificate =
            X509CertificateLoader.LoadCertificateFromFile(Path.Combine(root, "test1.der"));
        var otherStore = Path.Combine(root, "test2.pfx");
        foreach (var bits in new[] { 40, 128, 256 }) {
            var path = Path.Combine(
                exchange,
                "dotnet-public-" + bits.ToString(CultureInfo.InvariantCulture) + ".pdf"
            );
            using (var document = new PDDocument()) {
                document.AddPage(new PDPage());
                document.DocumentInformation.Title = "public-roundtrip";
                var recipient = new PublicKeyRecipient();
                recipient.X509 = certificate;
                recipient.Permission = RestrictedPermission(canPrint: bits != 40);
                var policy = new PublicKeyProtectionPolicy();
                policy.AddRecipient(recipient);
                policy.EncryptionKeyLength = bits;
                document.Protect(policy);
                document.Save(path);
            }

            AddPublicKeyRoundTripRows(
                rows,
                path,
                "dotnet-" + bits.ToString(CultureInfo.InvariantCulture),
                root,
                otherStore
            );
        }
    }

    // What a policy writes when only its passwords or recipients are set.
    static void RunDefaultPolicies(
        IDictionary<string, string> rows,
        string exchange,
        string fixtures
    ) {
        var root = EncryptionFixtureRoot(fixtures);
        var path = Path.Combine(exchange, "dotnet-default-password.pdf");
        SaveProtected(
            path,
            new StandardProtectionPolicy(
                GeneratedOwnerPassword,
                GeneratedUserPassword,
                new AccessPermission()
            )
        );
        using (var document = Load(path, GeneratedUserPassword)) {
            Add(rows, "default-policy", "password", Encryption(document));
        }

        var recipient = new PublicKeyRecipient();
        recipient.X509 =
            X509CertificateLoader.LoadCertificateFromFile(Path.Combine(root, "test1.der"));
        recipient.Permission = new AccessPermission();
        var policy = new PublicKeyProtectionPolicy();
        policy.AddRecipient(recipient);
        path = Path.Combine(exchange, "dotnet-default-certificate.pdf");
        SaveProtected(path, policy);
        using (var store = File.OpenRead(Path.Combine(root, "test1.pfx")))
        using (var document = Loader.LoadPDF(new FileInfo(path), "test1", store, null)) {
            Add(rows, "default-policy", "certificate", Encryption(document));
            var encryption = document.Encryption;
            var recipients = (
                encryption.DefaultCryptFilterDictionary?.COSObject ?? encryption.COSObject
            ).GetCOSArray(COSName.Recipients);
            var envelope = new EnvelopedCms();
            envelope.Decode(((COSString)recipients.GetObject(0)).GetBytes());
            Add(
                rows,
                "default-policy",
                "certificate-envelope",
                envelope.ContentEncryptionAlgorithm.Oid.Value!
            );
        }
    }

    static void SaveProtected(string path, ProtectionPolicy policy) {
        using var document = new PDDocument();
        document.AddPage(new PDPage());
        document.Protect(policy);
        document.Save(path);
    }

    static void RunSignatureModels(IDictionary<string, string> rows) {
        var signature = new PDSignature();
        signature.SetFilter(PDSignature.FilterAdobePpklite);
        signature.SetSubFilter(PDSignature.SubfilterAdbePkcs7Detached);
        signature.Name = "Signer";
        signature.Reason = "Reason";
        signature.Location = "Location";
        signature.ContactInfo = "Contact";
        signature.SignDate = new DateTimeOffset(2024, 2, 3, 4, 5, 6, TimeSpan.Zero);
        signature.ByteRange = new[] { 0, 10, 20, 30 };
        signature.Contents = new byte[] { 1, 2, 3, 4 };
        Add(
            rows,
            "signature-dictionary",
            "roundtrip",
            string.Join(
                "|",
                signature.Filter,
                signature.SubFilter,
                signature.Name,
                signature.Reason,
                signature.Location,
                signature.ContactInfo,
                (signature.SignDate ?? throw new InvalidDataException("Signature date is missing.")
                ).ToUnixTimeMilliseconds(),
                string.Join(",", signature.ByteRange),
                signature.Contents.Length
            )
        );

        signature.ByteRange = new[] { 1, 2, 3 };
        Add(rows, "byte-range", "invalid-length", string.Join(",", signature.ByteRange));

        var timestamp = new PDSeedValueTimeStamp();
        timestamp.URL = "https://tsa.invalid";
        timestamp.IsTimestampRequired = true;
        var seed = new PDSeedValue();
        seed.TimeStamp = timestamp;
        seed.DigestMethod = new List<string> { "SHA256", "SHA512" };
        seed.IsDigestMethodRequired = true;
        Add(
            rows,
            "timestamp-model",
            "roundtrip",
            seed.TimeStamp.URL
                + "|"
                + B(seed.TimeStamp.IsTimestampRequired)
                + "|"
                + B(seed.IsDigestMethodRequired)
                + "|"
                + string.Join(",", seed.DigestMethod)
        );
        Add(
            rows,
            "seed-value",
            "unsupported-digest",
            Failure(() => seed.DigestMethod = new List<string> { "UNSUPPORTED" })
        );
    }

    static void RunExternalSigning(
        IDictionary<string, string> rows,
        string exchange,
        string fixtures
    ) {
        var exampleRoot = Path.Combine(
            fixtures,
            "examples",
            "src",
            "test",
            "resources",
            "org",
            "apache",
            "pdfbox",
            "examples",
            "signature"
        );
        var input = Path.Combine(exampleRoot, "sign_me.pdf");
        var output = Path.Combine(exchange, "dotnet-signed.pdf");
        var certificate =
            LoadSigningCertificate(Path.Combine(exampleRoot, "keystore.p12"), "123456");

        using (var document = Loader.LoadPDF(new FileInfo(input)))
        using (var destination =
            new FileStream(output, FileMode.Create, FileAccess.Write, FileShare.None)
        ) {
            var signature = new PDSignature();
            signature.SetFilter(PDSignature.FilterAdobePpklite);
            signature.SetSubFilter(PDSignature.SubfilterAdbePkcs7Detached);
            signature.Name = "PdfCarton differential signer";
            signature.Reason = "Security differential";
            signature.SignDate = new DateTimeOffset(2024, 2, 3, 4, 5, 6, TimeSpan.Zero);
            document.AddSignature(signature);
            var signing = document.SaveIncrementalForExternalSigning(destination);
            using var content = signing.GetContent();
            var signedContent = ReadAll(content);
            var cms = new SignedCms(new ContentInfo(signedContent), detached: true);
            var signer = new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, certificate) {
                DigestAlgorithm = new Oid("2.16.840.1.101.3.4.2.1"),
            };
            cms.ComputeSignature(signer, silent: true);
            signing.SetSignature(Signed(cms.Encode()));
        }

        ValidateSignedPdf(rows, output, "dotnet");
    }

    static void ValidateSignedPdf(IDictionary<string, string> rows, string path, string id) {
        var bytes = File.ReadAllBytes(path);
        using var signedDocument = Loader.LoadPDF(Signed(bytes));
        var signatures = signedDocument.GetSignatureDictionaries();
        var acroForm = signedDocument.DocumentCatalog.GetAcroForm(null);
        var fields =
            acroForm?.Fields ?? Array.Empty<DripSharp.PdfCarton.PdModel.Interactive.Form.PDField>();
        var rawFields = acroForm?.COSObject.GetCOSArray(COSName.Fields);
        Add(
            rows,
            "external-signing",
            id + "-signature-discovery",
            "helpers="
                + signatures.Count.ToString(CultureInfo.InvariantCulture)
                + ";fields="
                + fields.Count.ToString(CultureInfo.InvariantCulture)
                + ";raw="
                + (rawFields?.Count ?? 0).ToString(CultureInfo.InvariantCulture)
        );
        PDSignature current;
        if (signatures.Count > 0) {
            current = signatures[signatures.Count - 1];
        } else {
            var field = rawFields?.GetObject(0) as COSDictionary;
            var value = field?.GetCOSDictionary(COSName.V);
            current = value is null
                ? throw new InvalidOperationException(
                    "The incremental signature dictionary is missing: helpers="
                        + signatures.Count.ToString(CultureInfo.InvariantCulture)
                        + ", fields="
                        + fields.Count.ToString(CultureInfo.InvariantCulture)
                        + ", raw="
                        + (rawFields?.Count ?? 0).ToString(CultureInfo.InvariantCulture)
                        + ", first="
                        + (rawFields?.GetObject(0)?.GetType().Name ?? "null")
                        + ", value="
                        + (field?.GetDictionaryObject(COSName.V)?.GetType().Name ?? "null")
                )
                : new PDSignature(value);
        }
        var signedBytes = Unsigned(current.GetSignedContent(Signed(bytes)));
        var cmsBytes = DerObject(Unsigned(current.GetContents(Signed(bytes))));
        var validation = new SignedCms(new ContentInfo(signedBytes), detached: true);
        validation.Decode(cmsBytes);
        validation.CheckSignature(verifySignatureOnly: true);
        Add(
            rows,
            "external-signing",
            id + "-byte-range",
            B(ValidByteRange(current.ByteRange, bytes.Length))
                + ";signatures="
                + signatures.Count.ToString(CultureInfo.InvariantCulture)
        );
        Add(
            rows,
            "signature-validation",
            id,
            validation.SignerInfos.Count == 1 ? "valid" : "unexpected-signers"
        );

        var corrupt = (byte[])cmsBytes.Clone();
        corrupt[^1] ^= 1;
        Add(
            rows,
            "corrupt-signature",
            id,
            Failure(() => {
                var invalid = new SignedCms(new ContentInfo(signedBytes), detached: true);
                invalid.Decode(corrupt);
                invalid.CheckSignature(verifySignatureOnly: true);
            })
        );
    }

    static void RunJavaExchange(
        IDictionary<string, string> rows,
        string exchange,
        string fixtures
    ) {
        foreach (var specification in new[] {
            (Bits: 40, Aes: false),
            (Bits: 128, Aes: false),
            (Bits: 128, Aes: true),
            (Bits: 256, Aes: true),
        }) {
            var id = specification.Bits.ToString(CultureInfo.InvariantCulture)
                + (specification.Aes ? "-aes" : "-rc4");
            AddStandardRoundTripRows(
                rows,
                Path.Combine(exchange, "java-standard-" + id + ".pdf"),
                "java-" + id
            );
        }

        var root = EncryptionFixtureRoot(fixtures);
        foreach (var bits in new[] { 40, 128, 256 }) {
            AddPublicKeyRoundTripRows(
                rows,
                Path.Combine(
                    exchange,
                    "java-public-" + bits.ToString(CultureInfo.InvariantCulture) + ".pdf"
                ),
                "java-" + bits.ToString(CultureInfo.InvariantCulture),
                root,
                Path.Combine(root, "test2.pfx")
            );
        }

        RunCmsFailureRows(rows, exchange, fixtures, "java");
        ValidateSignedPdf(rows, Path.Combine(exchange, "java-signed.pdf"), "java");
    }

    static void AddStandardRoundTripRows(IDictionary<string, string> rows, string path, string id) {
        using var owner = Load(path, GeneratedOwnerPassword);
        using var user = Load(path, GeneratedUserPassword);
        Add(rows, "standard-roundtrip", id + "-owner", Permission(owner.CurrentAccessPermission));
        Add(rows, "standard-roundtrip", id + "-user", Permission(user.CurrentAccessPermission));
        Add(rows, "standard-roundtrip", id + "-dictionary", Encryption(user));
        Add(
            rows,
            "standard-roundtrip",
            id + "-content",
            user.DocumentInformation.Title == "security-roundtrip" ? "preserved" : "changed"
        );
        Add(
            rows,
            "standard-wrong-credentials",
            "generated-" + id,
            Failure(() => {
                using var ignored = Load(path, "definitely-wrong");
            })
        );
    }

    static void AddPublicKeyRoundTripRows(
        IDictionary<string, string> rows,
        string path,
        string id,
        string fixtureRoot,
        string otherStore
    ) {
        using (var store = File.OpenRead(Path.Combine(fixtureRoot, "test1.pfx")))
        using (var document = Loader.LoadPDF(new FileInfo(path), "test1", store, null)) {
            Add(
                rows,
                "public-key-roundtrip",
                id,
                Encryption(document)
                    + ";"
                    + Permission(document.CurrentAccessPermission)
                    + ";content="
                    + B(document.DocumentInformation.Title == "public-roundtrip")
            );
        }

        Add(
            rows,
            "certificate-selection-failure",
            id,
            Failure(() => {
                using var store = File.OpenRead(otherStore);
                using var ignored = Loader.LoadPDF(new FileInfo(path), "test2", store, null);
            })
        );
    }

    static void RunCmsFailureRows(
        IDictionary<string, string> rows,
        string exchange,
        string fixtures,
        string producer
    ) {
        var source = Path.Combine(exchange, producer + "-public-40.pdf");
        var corrupt = Path.Combine(exchange, producer + "-public-corrupt.pdf");
        var unsupported = Path.Combine(exchange, producer + "-public-unsupported.pdf");
        MutateRecipient(source, corrupt, RecipientMutation.CorruptDer);
        MutateRecipient(source, unsupported, RecipientMutation.UnsupportedAlgorithm);
        var storePath = Path.Combine(EncryptionFixtureRoot(fixtures), "test1.pfx");
        Add(
            rows,
            "corrupt-cms",
            producer,
            Failure(() => {
                using var store = File.OpenRead(storePath);
                using var ignored = Loader.LoadPDF(new FileInfo(corrupt), "test1", store, null);
            })
        );
        Add(
            rows,
            "unsupported-algorithm",
            producer,
            Failure(() => {
                using var store = File.OpenRead(storePath);
                using var ignored = Loader.LoadPDF(new FileInfo(unsupported), "test1", store, null);
            })
        );
    }

    enum RecipientMutation {
        CorruptDer,
        UnsupportedAlgorithm,
    }

    static void MutateRecipient(string source, string destination, RecipientMutation mutation) {
        var bytes = File.ReadAllBytes(source);
        var start = IndexOf(bytes, "/Recipients [<"u8.ToArray(), 0);
        if (start < 0) {
            throw new InvalidOperationException("Public-key recipient array is missing.");
        }
        start += "/Recipients [<"u8.Length;
        if (mutation == RecipientMutation.CorruptDer) {
            if (bytes[start] != (byte)'3' || bytes[start + 1] != (byte)'0') {
                throw new InvalidOperationException("CMS recipient is not a DER sequence.");
            }
            bytes[start + 1] = (byte)'1';
        } else {
            // Java writes RC2 and PdfCarton AES-256. Each becomes an identifier without a meaning.
            var replaced = Replace(bytes, start, "06082A864886F70D0302", "06082A864886F70D0303")
                || Replace(bytes, start, "060960864801650304012A", "060960864801650304017A");
            if (!replaced) {
                throw new InvalidOperationException("CMS cipher identifier is missing.");
            }
        }
        File.WriteAllBytes(destination, bytes);
    }

    static bool Replace(byte[] bytes, int start, string original, string replacement) {
        var index = IndexOf(bytes, Encoding.ASCII.GetBytes(original), start);
        if (index < 0) {
            return false;
        }
        Encoding.ASCII.GetBytes(replacement).CopyTo(bytes, index);
        return true;
    }

    static int IndexOf(byte[] bytes, byte[] pattern, int start) {
        for (var index = start; index <= bytes.Length - pattern.Length; index++) {
            if (bytes.AsSpan(index, pattern.Length).SequenceEqual(pattern)) {
                return index;
            }
        }
        return -1;
    }

    static PDDocument Load(string path, string password) =>
        Loader.LoadPDF(new FileInfo(path), password);

    static AccessPermission RestrictedPermission(bool canPrint) {
        var permission = new AccessPermission();
        permission.CanAssembleDocument = false;
        permission.CanExtractContent = false;
        permission.CanExtractForAccessibility = true;
        permission.CanFillInForm = false;
        permission.CanModify = false;
        permission.CanModifyAnnotations = false;
        permission.CanPrint = canPrint;
        permission.CanPrintFaithful = false;
        permission.SetReadOnly();
        return permission;
    }

    static string Permission(AccessPermission permission) => string.Join(
        ",",
        B(permission.IsOwnerPermission),
        B(permission.IsReadOnly),
        B(permission.CanAssembleDocument),
        B(permission.CanExtractContent),
        B(permission.CanExtractForAccessibility),
        B(permission.CanFillInForm),
        B(permission.CanModify),
        B(permission.CanModifyAnnotations),
        B(permission.CanPrint),
        B(permission.CanPrintFaithful)
    );

    static string Encryption(PDDocument document) {
        var encryption = document.Encryption;
        var handler = encryption.SecurityHandler;
        return string.Join(
            ",",
            encryption.Filter,
            encryption.SubFilter ?? "-",
            encryption.Version,
            encryption.Revision,
            encryption.Length,
            handler.KeyLength,
            B(handler.IsAES),
            B(handler.IsDecryptMetadata)
        );
    }

    static string B(bool value) => value ? "true" : "false";

    static string Failure(Action action) {
        try {
            action();
            return "none";
        } catch (InvalidPasswordException) {
            return "invalid-password";
        } catch (ArgumentException) {
            return "invalid-argument";
        } catch (CryptographicException) {
            return "cryptographic";
        } catch (IOException) {
            return "io";
        } catch (InvalidOperationException) {
            return "invalid-state";
        }
    }

    static bool ValidByteRange(int[] range, int length) => range.Length == 4
        && range[0] == 0
        && range[1] > 0
        && range[2] > range[1]
        && range[3] >= 0
        && (long)range[2] + range[3] == length;

    static byte[] ReadAll(Stream input) {
        using var output = new MemoryStream();
        input.CopyTo(output);
        return output.ToArray();
    }

    static X509Certificate2 LoadSigningCertificate(string path, string password) {
        try {
            return X509CertificateLoader.LoadPkcs12FromFile(
                path,
                password,
                X509KeyStorageFlags.EphemeralKeySet | X509KeyStorageFlags.Exportable
            );
        } catch (PlatformNotSupportedException) {
            return X509CertificateLoader.LoadPkcs12FromFile(
                path,
                password,
                X509KeyStorageFlags.Exportable
            );
        }
    }

    static byte[] DerObject(byte[] padded) {
        try {
            AsnDecoder.ReadEncodedValue(
                padded,
                AsnEncodingRules.BER,
                out _,
                out _,
                out var bytesConsumed
            );
            return padded.AsSpan(0, bytesConsumed).ToArray();
        } catch (AsnContentException error) {
            throw new CryptographicException("CMS value is not valid ASN.1.", error);
        }
    }

    static byte[] Signed(byte[] value) => MemoryMarshal.Cast<byte, byte>(value.AsSpan()).ToArray();

    static byte[] Unsigned(byte[] value) =>
        MemoryMarshal.Cast<byte, byte>(value.AsSpan()).ToArray();

    static string EncryptionFixtureRoot(string fixtures) => Path.Combine(
        fixtures,
        "pdfbox",
        "src",
        "test",
        "resources",
        "org",
        "apache",
        "pdfbox",
        "encryption"
    );

    static void Add(IDictionary<string, string> rows, string family, string id, object value) {
        var key = family + "\t" + id;
        if (!rows.TryAdd(key, Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty)) {
            throw new InvalidOperationException("Duplicate trace key: " + key);
        }
    }
}
