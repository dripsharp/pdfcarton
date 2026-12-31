// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Concurrent;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Files whose /Encrypt dictionary or /ID has values that decryption cannot use. Whatever loads
/// them, the host sees an <see cref="IOException"/>.
/// </summary>
public sealed class EncryptionDictionaryTests {
    const string WrongPassword = "the password is incorrect";
    const string BadLength = "Unsupported encryption key length";

    // Enough for any of these files, and far less than the key of 256 MB that one asks for.
    const long MaximumAllocation = 16 * 1024 * 1024;

    static readonly ConcurrentDictionary<string, byte[]> Files = new();

    /// <summary>The protection, an entry, its value or null for none, and a part of the message.</summary>
    public static TheoryData<string, string, string?, string> MalformedValues {
        get {
            var data = new TheoryData<string, string, string?, string>();
            foreach (var protection in new[] { "rc4-128", "aes-128" }) {
                foreach (var bits in new[] { "-2147483648", "-8", "0", "1", "7", "8", "39", "41", "127" }) {
                    data.Add(protection, "Length", bits, BadLength);
                }
                // The password check fails only because the key is a wrong one.
                data.Add(protection, "Length", "40", WrongPassword);
            }
            // AES-128 has 128 bits when /Length has more.
            foreach (var bits in new[] { "129", "136", "256", "257", "5000", "65576", "2147483647" }) {
                data.Add("rc4-128", "Length", bits, BadLength);
            }
            foreach (var protection in new[] { "rc4-40", "rc4-128", "aes-128", "aes-256" }) {
                foreach (var entry in new[] { "O", "U" }) {
                    data.Add(protection, entry, null, $"/Encrypt/{entry} entry is missing");
                    data.Add(protection, entry, "null", $"/Encrypt/{entry} entry is missing");
                    foreach (var value in new[] { "/A", "5", "[<00>]", "<</A 1>>", "true" }) {
                        data.Add(
                            protection,
                            entry,
                            value,
                            $"/Encrypt/{entry} entry is not a string"
                        );
                    }
                    data.Add(
                        protection,
                        entry,
                        "<>",
                        protection == "aes-256" ? "has 0 bytes instead of 48" : WrongPassword
                    );
                }
                foreach (var value in new[] { "[/A /B]", "[1 2]", "[null null]", "[99 0 R 99 0 R]" }) {
                    data.Add(protection, "ID", value, "The first element of /ID is not a string");
                }
                foreach (var value in new[] { "-1", "0", "1", "7", "/A" }) {
                    data.Add(protection, "R", value, "Unknown Encryption Revision");
                }
            }
            foreach (var entry in new[] { "UE", "Perms" }) {
                data.Add("aes-256", entry, null, $"/Encrypt/{entry} entry is missing");
                data.Add("aes-256", entry, "/A", $"/Encrypt/{entry} entry is not a string");
                data.Add("aes-256", entry, "<>", $"/Encrypt/{entry} entry has 0 bytes");
                data.Add("aes-256", entry, "<000102>", $"/Encrypt/{entry} entry has 3 bytes");
            }
            data.Add("aes-256", "OE", "/A", "/Encrypt/OE entry is not a string");
            // Older revisions do not have these entries.
            data.Add("rc4-128", "R", "6", "has 32 bytes instead of 48");
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(MalformedValues))]
    public void AMalformedValueIsAnIOException(
        string protection,
        string entry,
        string? value,
        string message
    ) {
        var pdf = Pdf(protection, (entry, value));
        AssertRejected(message, () => Loader.LoadPDF(pdf));
        AssertRejected(message, () => Parse(pdf, lenient: false));

        // The parser takes the trailer from a search if the cross-reference table is missing.
        var rebuilt = Replace(pdf, "startxref", "startxxxx");
        AssertRejected(message, () => Loader.LoadPDF(rebuilt));

        var fdf = Replace(pdf, "%PDF-1.7", "%FDF-1.2");
        AssertRejected(message, () => Loader.LoadFDF(new MemoryStream(fdf)));

        // Preflight reports it as a syntax error of the file.
        var error = Assert.Throws<SyntaxValidationException>(() =>
            new PreflightParser(new RandomAccessReadBuffer(pdf)).Parse()
        );
        Assert.Contains(error.Result.ErrorsList, found => found.Details.Contains(message));
    }

    [Theory]
    [InlineData("OE", null, "/Encrypt/OE entry is missing")]
    [InlineData("OE", "<00>", "/Encrypt/OE entry has 1 bytes instead of 32")]
    [InlineData("Perms", "<>", "/Encrypt/Perms entry has 0 bytes instead of 16")]
    public void TheOwnerNeedsOtherEntries(string entry, string? value, string message) {
        var pdf = Pdf("aes-256", (entry, value));
        AssertRejected(message, () => Loader.LoadPDF(pdf, "owner"));
    }

    // The parser decrypts such a string when it reads it, and there is no key yet.
    [Theory]
    [InlineData("O", "6 0 R")]
    [InlineData("U", "6 0 R")]
    [InlineData("ID", "[6 0 R 6 0 R]")]
    public void AStringInAnotherObjectIsAnIOException(string entry, string value) {
        foreach (var protection in new[] { "rc4-128", "aes-256" }) {
            var pdf = Pdf(protection, (entry, value));
            AssertRejected("while preparing decryption", () => Loader.LoadPDF(pdf));
        }
    }

    // Values that are odd, but do not matter. Java PDFBox opens these files too.
    [Theory]
    [InlineData("rc4-40", "Length", "2147483647")] // version 1 always has 40 bits
    [InlineData("rc4-40", "Length", "-8")]
    [InlineData("rc4-40", "OE", "/A")]
    [InlineData("rc4-128", "Perms", "/A")]
    [InlineData("aes-128", "Length", "2147483647")]
    [InlineData("aes-128", "Length", null)]
    [InlineData("aes-256", "Length", "2147483647")] // revision 6 always has 256 bits
    [InlineData("aes-256", "Length", "-8")]
    [InlineData("aes-256", "Length", "0")]
    [InlineData("aes-256", "Length", null)]
    [InlineData("aes-256", "OE", null)] // only the owner needs it
    [InlineData("aes-256", "OE", "<00>")]
    [InlineData("rc4-128", "ID", "[]")]
    public void AValueThatIsNotUsedDoesNotMatter(string protection, string entry, string? value) {
        // Without an identifier the password check of older revisions fails.
        if (entry == "ID") {
            AssertRejected(WrongPassword, () => Loader.LoadPDF(Pdf(protection, (entry, value))));
            return;
        }
        using var document = Loader.LoadPDF(Pdf(protection, (entry, value)));
        Assert.Equal(1, document.NumberOfPages);
    }

    // Some writers leave out the padding of /U, or fill up strings to more than their length.
    [Theory]
    [InlineData("rc4-128", "U", 16)]
    [InlineData("aes-128", "U", 16)]
    [InlineData("rc4-128", "O", 40)]
    [InlineData("aes-256", "U", 127)]
    [InlineData("aes-256", "O", 127)]
    [InlineData("aes-256", "UE", 48)]
    [InlineData("aes-256", "Perms", 32)]
    public void AStringOfAnotherLengthCanBeRead(string protection, string entry, int length) {
        using var original = Loader.LoadPDF(Protected(protection));
        var text = (COSString)original.Encryption.COSObject.GetDictionaryObject(entry);
        var bytes = text.GetBytes();
        Array.Resize(ref bytes, length);
        var value = $"<{Convert.ToHexString(bytes)}>";
        using var document = Loader.LoadPDF(Pdf(protection, (entry, value)));
        Assert.Equal(
            original.Encryption.SecurityHandler.EncryptionKey,
            document.Encryption.SecurityHandler.EncryptionKey
        );
    }

    [Theory]
    [InlineData("cert-128", "Length", "-8", BadLength)]
    [InlineData("cert-128", "Length", "7", BadLength)]
    [InlineData("cert-128", "Length", "129", BadLength)]
    [InlineData("cert-128", "Length", "168", BadLength)]
    [InlineData("cert-128", "Length", "65576", BadLength)]
    [InlineData("cert-128", "Length", "2147483647", BadLength)]
    [InlineData("cert-256", "CF/DefaultCryptFilter/Length", "-8", BadLength)]
    [InlineData("cert-256", "CF/DefaultCryptFilter/Length", "264", BadLength)]
    [InlineData("cert-256", "CF/DefaultCryptFilter/Length", "2147483647", BadLength)]
    [InlineData("cert-256", "V", "4", BadLength)] // SHA-1 does not give 256 bits
    [InlineData("cert-128", "Recipients", null, "/Recipients entry is missing")]
    [InlineData("cert-128", "Recipients", "5", "/Recipients entry is missing")]
    [InlineData("cert-128", "Recipients", "[/A]", "Element 0 of /Recipients is not a string")]
    [InlineData("cert-128", "Recipients", "[null]", "Element 0 of /Recipients is not a string")]
    [InlineData("cert-128", "Recipients", "[]", "matches none of 0 recipient entries")]
    [InlineData("cert-128", "Recipients", "[<00>]", null)]
    public void AMalformedValueForACertificateIsAnIOException(
        string protection,
        string entry,
        string? value,
        string? message
    ) {
        var pdf = Pdf(protection, (entry, value));
        AssertRejected(message, () => LoadForRecipient(pdf));
    }

    // A valid envelope of a kind that the library does not read.
    [Fact]
    public void ARecipientWithoutAnIssuerIsAnIOException() {
        using var certificate = X509CertificateLoader.LoadCertificate(Bytes("test1.der"));
        var envelope = new EnvelopedCms(new ContentInfo(new byte[24]));
        envelope.Encrypt(new CmsRecipient(SubjectIdentifierType.SubjectKeyIdentifier, certificate));
        var value = $"[<{Convert.ToHexString(envelope.Encode())}>]";

        var pdf = Pdf("cert-128", ("Recipients", value));
        AssertRejected("while preparing decryption", () => LoadForRecipient(pdf));
    }

    [Theory]
    [InlineData("rc4-40")]
    [InlineData("rc4-128")]
    [InlineData("aes-128")]
    [InlineData("aes-256")]
    public void TheFilesOpenWithoutAChange(string protection) {
        foreach (var password in new[] { "", "owner" }) {
            using var document = Loader.LoadPDF(Pdf(protection), password);
            Assert.True(document.IsEncrypted);
            Assert.Equal(1, document.NumberOfPages);
        }
    }

    [Theory]
    [InlineData("cert-128")]
    [InlineData("cert-256")]
    public void TheFilesForACertificateOpenWithoutAChange(string protection) {
        using var document = LoadForRecipient(Pdf(protection));
        Assert.True(document.IsEncrypted);
        Assert.Equal(1, document.NumberOfPages);
    }

    static void AssertRejected(string? message, Func<IDisposable> load) {
        var before = GC.GetAllocatedBytesForCurrentThread();
        var error = Assert.ThrowsAny<IOException>(() => load().Dispose());
        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, MaximumAllocation);
        if (message != null) {
            Assert.Contains(message, error.Message);
        }
        Assert.Equal(message == WrongPassword, error is InvalidPasswordException);
    }

    static PDDocument Parse(byte[] pdf, bool lenient) =>
        new PDFParser(new RandomAccessReadBuffer(pdf)).Parse(lenient);

    static PDDocument LoadForRecipient(byte[] pdf) =>
        Loader.LoadPDF(pdf, "test1", new MemoryStream(Bytes("test1.pfx")), null);

    static byte[] Replace(byte[] pdf, string text, string replacement) => Encoding.Latin1.GetBytes(
        Encoding.Latin1.GetString(pdf).Replace(text, replacement, StringComparison.Ordinal)
    );

    /// <summary>A file with one page, protected as asked but for the given entries.</summary>
    static byte[] Pdf(string protection, params (string Entry, string? Value)[] changes) {
        using var original = protection.StartsWith("cert", StringComparison.Ordinal)
            ? LoadForRecipient(Protected(protection))
            : Loader.LoadPDF(Protected(protection));
        var values = changes.ToDictionary(change => change.Entry, change => change.Value);
        var id = values.Remove("ID", out var newId) ? newId : Text(original.Document.DocumentID);
        var bodies = new[] {
            "<</Type /Catalog /Pages 2 0 R /FDF <<>>>>",
            "<</Type /Pages /Count 1 /Kids [3 0 R]>>",
            "<</Type /Page /Parent 2 0 R /MediaBox [0 0 10 10]>>",
            Text(original.Encryption.COSObject, "", values),
            // A search takes only a trailer that has an information dictionary.
            "<</Producer () /Creator () /CreationDate ()>>",
            "(a string)",
        };
        var pdf = new StringBuilder("%PDF-1.7\n");
        var table = new StringBuilder($"xref\n0 {bodies.Length + 1}\n0000000000 65535 f \n");
        for (var i = 0; i < bodies.Length; i++) {
            table.Append($"{pdf.Length:D10} 00000 n \n");
            pdf.Append($"{i + 1} 0 obj\n{bodies[i]}\nendobj\n");
        }
        var start = pdf.Length;
        pdf.Append(table);
        pdf.Append($"trailer\n<</Size {bodies.Length + 1} /Root 1 0 R /Info 5 0 R /Encrypt 4 0 R /ID {id}>>\n");
        pdf.Append($"startxref\n{start}\n%%EOF\n");
        return Encoding.Latin1.GetBytes(pdf.ToString());
    }

    static string Text(COSDictionary dictionary, string path, Dictionary<string, string?> changes) {
        var entries = dictionary
            .KeySet()
            .ToDictionary(
                key => key.Value,
                key => dictionary.GetDictionaryObject(key) is COSDictionary inner
                    ? Text(inner, $"{path}{key.Value}/", changes)
                    : Text(dictionary.GetDictionaryObject(key))
            );
        foreach (var (entry, value) in changes) {
            var name = entry[(entry.LastIndexOf('/') + 1)..];
            if (entry != path + name) {
                continue;
            }
            entries.Remove(name);
            if (value != null) {
                entries[name] = value;
            }
        }
        return $"<<{string.Join(" ", entries.Select(entry => $"/{entry.Key} {entry.Value}"))}>>";
    }

    static string Text(COSBase value) => value switch {
        COSName name => $"/{name.Value}",
        COSString text => $"<{Convert.ToHexString(text.GetBytes())}>",
        COSInteger number => $"{number.LongValue}",
        COSBoolean flag => flag.Value ? "true" : "false",
        COSArray array => $"[{string.Join(" ", array.Select(Text))}]",
        _ => throw new NotSupportedException(value.GetType().Name),
    };

    static byte[] Protected(string protection) => Files.GetOrAdd(protection, NewFile);

    static byte[] NewFile(string protection) {
        var parts = protection.Split('-');
        ProtectionPolicy policy;
        if (parts[0] == "cert") {
            using var certificate = new MemoryStream(Bytes("test1.der"));
            var forCertificate = new PublicKeyProtectionPolicy();
            forCertificate.AddRecipient(new PublicKeyRecipient {
                Permission = new AccessPermission(),
                X509 = JavaCertificateFactory.GetInstance("X.509").GenerateCertificate(certificate),
            });
            policy = forCertificate;
        } else {
            policy = new StandardProtectionPolicy("owner", "", new AccessPermission());
        }
        policy.EncryptionKeyLength = int.Parse(parts[1]);
        policy.IsPreferAES = parts[0] == "aes";

        using var document = new PDDocument();
        document.AddPage(new PDPage());
        document.Protect(policy);
        using var saved = new MemoryStream();
        document.Save(saved, CompressParameters.NoCompression);
        return saved.ToArray();
    }

    static byte[] Bytes(string resource) {
        using var stream = Support.ResourceStream(
            typeof(DripSharp.PdfCarton.Encryption.TestPublicKeyEncryption),
            resource
        );
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }
}
