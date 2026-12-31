// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.IO.Compression;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Saving a protected document encrypts what is written, and not the document in memory. RC4
/// with the same key twice gives the plain data back, so a second save would write that.
/// </summary>
public sealed class EncryptedSaveTests {
    const string Marker = "MARKER";
    const string PlainText = "MARKERPLAINSTREAM";
    const string FlateText = "MARKERFLATESTREAM";
    const string MetadataText = "MARKERMETADATA";
    const string StringText = "MARKERSTRING";
    const string TitleText = "MARKERTITLE";

    static readonly COSName Plain = COSName.GetPDFName("Plain");
    static readonly COSName Flate = COSName.GetPDFName("Flate");
    static readonly COSName Empty = COSName.GetPDFName("Empty");
    static readonly COSName Text = COSName.GetPDFName("Text");
    static readonly COSName Nested = COSName.GetPDFName("Nested");

    public static TheoryData<int, bool, bool> Ciphers => new() {
        { 40, false, false },
        { 40, false, true },
        { 128, false, false },
        { 128, false, true },
        { 128, true, false },
        { 128, true, true },
        { 256, true, false },
        { 256, true, true },
    };

    [Theory]
    [MemberData(nameof(Ciphers))]
    public void EverySaveOfAProtectedDocumentIsEncrypted(int bits, bool aes, bool objectStreams) {
        using var document = NewDocument();
        document.Protect(Policy(bits, aes));
        for (var save = 1; save <= 3; save++) {
            AssertProtected(Save(document, objectStreams), bits, aes);
        }
        AssertContent(document);
    }

    [Theory]
    [MemberData(nameof(Ciphers))]
    public void SavesWithAndWithoutObjectStreamsAreEncrypted(int bits, bool aes, bool first) {
        using var document = NewDocument();
        document.Protect(Policy(bits, aes));
        AssertProtected(Save(document, first), bits, aes);
        AssertProtected(Save(document, !first), bits, aes);
        AssertProtected(Save(document, first), bits, aes);
    }

    [Theory]
    [MemberData(nameof(Ciphers))]
    public void EverySaveOfALoadedDocumentIsEncrypted(int bits, bool aes, bool objectStreams) {
        using var source = NewDocument();
        using var document = Loader.LoadPDF(Save(source, objectStreams));
        document.Protect(Policy(bits, aes));
        AssertProtected(Save(document, objectStreams), bits, aes);
        AssertProtected(Save(document, objectStreams), bits, aes);
    }

    [Theory]
    [MemberData(nameof(Ciphers))]
    public void EverySaveOfALoadedEncryptedDocumentIsEncrypted(
        int bits,
        bool aes,
        bool objectStreams
    ) {
        using var document = Loader.LoadPDF(Encrypted(bits, aes, objectStreams), "owner");
        document.Protect(Policy(bits, aes));
        AssertProtected(Save(document, objectStreams), bits, aes);
        AssertProtected(Save(document, objectStreams), bits, aes);
    }

    [Theory]
    [MemberData(nameof(Ciphers))]
    public void EveryIncrementalSaveIsEncrypted(int bits, bool aes, bool objectStreams) {
        using var document = Loader.LoadPDF(Encrypted(bits, aes, objectStreams), "owner");
        ChangeForIncrement(document);
        for (var save = 1; save <= 3; save++) {
            using var output = new MemoryStream();
            document.SaveIncremental(output);
            AssertIncrement(output.ToArray(), pdf => Loader.LoadPDF(pdf, "user"));
        }
    }

    [Theory]
    [MemberData(nameof(Ciphers))]
    public void EverySaveForRecipientsIsEncrypted(int bits, bool aes, bool objectStreams) {
        using var document = NewDocument();
        document.Protect(RecipientPolicy(bits, aes));
        byte[] pdf = [];
        for (var save = 1; save <= 3; save++) {
            pdf = Save(document, objectStreams);
            AssertNotReadable(pdf);
            using var loaded = LoadForRecipient(pdf);
            Assert.Equal(aes, loaded.Encryption.SecurityHandler.IsAES);
            AssertContent(loaded);
        }

        using var changed = LoadForRecipient(pdf);
        ChangeForIncrement(changed);
        for (var save = 1; save <= 2; save++) {
            using var output = new MemoryStream();
            changed.SaveIncremental(output);
            AssertIncrement(output.ToArray(), LoadForRecipient);
        }
    }

    [Theory]
    [MemberData(nameof(Ciphers))]
    public void SecurityCanBeRemovedAfterASave(int bits, bool aes, bool objectStreams) {
        using var document = NewDocument();
        document.Protect(Policy(bits, aes));
        AssertProtected(Save(document, objectStreams), bits, aes);
        document.IsAllSecurityToBeRemoved = true;

        using var loaded = Loader.LoadPDF(Save(document, objectStreams));
        Assert.False(loaded.IsEncrypted);
        AssertContent(loaded);
    }

    // In place, the second object would get the string that was encrypted for the first one.
    [Theory]
    [MemberData(nameof(Ciphers))]
    public void AStringInTwoObjectsIsEncryptedForEach(int bits, bool aes, bool objectStreams) {
        using var document = NewDocument();
        var shared = new COSString("MARKERSHARED");
        // Streams are never in object streams, so their strings are encrypted one by one.
        var catalog = document.DocumentCatalog.COSObject;
        catalog.GetCOSStream(Plain).SetItem(Text, shared);
        catalog.GetCOSStream(Flate).SetItem(Text, shared);
        document.Protect(Policy(bits, aes));
        var pdf = Save(document, objectStreams);

        AssertProtected(pdf, bits, aes);
        using var loaded = Loader.LoadPDF(pdf, "user");
        catalog = loaded.DocumentCatalog.COSObject;
        Assert.Equal("MARKERSHARED", catalog.GetCOSStream(Plain).GetString(Text));
        Assert.Equal("MARKERSHARED", catalog.GetCOSStream(Flate).GetString(Text));
    }

    // Encrypted data starts with any two bytes, so also with these, now and then.
    [Fact]
    public void DataThatDoesNotInflateIsNotReadable() {
        // Not a header, a header before an invalid block, and one that asks for a dictionary.
        foreach (var header in new byte[][] { [0, 0], [0x78, 0x9C], [0x78, 0x20] }) {
            byte[] data = [.. header, .. Enumerable.Repeat((byte)0xFF, 32)];
            Assert.Equal("", Inflate(data, 0));
        }

        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, leaveOpen: true)) {
            zlib.Write(Encoding.Latin1.GetBytes(FlateText));
        }
        compressed.Write(Encoding.Latin1.GetBytes("\r\nendstream"));
        Assert.Equal(FlateText, Inflate(compressed.ToArray(), 0));
    }

    static PDDocument NewDocument() {
        var document = new PDDocument();
        document.AddPage(new PDPage());
        var catalog = document.DocumentCatalog.COSObject;
        var plain = NewStream(document, PlainText, null);
        // In the dictionary of a stream, and below it.
        plain.SetString(Text, StringText);
        var nested = new COSDictionary { IsDirect = true };
        nested.SetString(Text, StringText);
        plain.SetItem(Nested, nested);
        catalog.SetItem(Plain, plain);
        catalog.SetItem(Flate, NewStream(document, FlateText, COSName.FlateDecode));
        catalog.SetItem(Empty, NewStream(document, "", null));
        var metadata = NewStream(document, MetadataText, null);
        metadata.SetItem(COSName.Type, COSName.Metadata);
        catalog.SetItem(COSName.Metadata, metadata);
        catalog.SetString(Text, StringText);
        document.DocumentInformation.Title = TitleText;
        return document;
    }

    static COSStream NewStream(PDDocument document, string text, COSName? filter) {
        var stream = document.Document.CreateCOSStream();
        using var output = stream.CreateOutputStream(filter);
        output.Write(Encoding.Latin1.GetBytes(text));
        return stream;
    }

    static StandardProtectionPolicy Policy(int bits, bool aes) => new(
        "owner",
        "user",
        new AccessPermission()
    ) {
        EncryptionKeyLength = bits,
        IsPreferAES = aes,
    };

    static PublicKeyProtectionPolicy RecipientPolicy(int bits, bool aes) {
        using var certificate = Resource("test1.der");
        var policy = new PublicKeyProtectionPolicy {
            EncryptionKeyLength = bits,
            IsPreferAES = aes,
        };
        policy.AddRecipient(new PublicKeyRecipient {
            Permission = new AccessPermission(),
            X509 = JavaCertificateFactory.GetInstance("X.509").GenerateCertificate(certificate),
        });
        return policy;
    }

    static PDDocument LoadForRecipient(byte[] pdf) {
        using var keyStore = Resource("test1.pfx");
        return Loader.LoadPDF(pdf, "test1", keyStore, null);
    }

    static Stream Resource(string name) => Support.ResourceStream(
        typeof(DripSharp.PdfCarton.Encryption.TestPublicKeyEncryption),
        name
    );

    static byte[] Encrypted(int bits, bool aes, bool objectStreams) {
        using var document = NewDocument();
        document.Protect(Policy(bits, aes));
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

    static void ChangeForIncrement(PDDocument document) {
        var catalog = document.DocumentCatalog.COSObject;
        using (var output = catalog.GetCOSStream(Plain).CreateOutputStream()) {
            output.Write(Encoding.Latin1.GetBytes("MARKERCHANGED"));
        }
        catalog.SetString(Text, "MARKERCHANGEDSTRING");
    }

    static void AssertIncrement(byte[] pdf, Func<byte[], PDDocument> load) {
        AssertNotReadable(pdf);
        using var loaded = load(pdf);
        var catalog = loaded.DocumentCatalog.COSObject;
        Assert.Equal("MARKERCHANGED", Read(catalog, Plain));
        Assert.Equal("MARKERCHANGEDSTRING", catalog.GetString(Text));
        Assert.Equal(StringText, catalog.GetCOSStream(Plain).GetString(Text));
        Assert.Equal(FlateText, Read(catalog, Flate));
    }

    static void AssertProtected(byte[] pdf, int bits, bool aes) {
        AssertNotReadable(pdf);
        Assert.Throws<InvalidPasswordException>(() => Loader.LoadPDF(pdf));
        foreach (var password in new[] { "user", "owner" }) {
            using var loaded = Loader.LoadPDF(pdf, password);
            Assert.True(loaded.IsEncrypted);
            Assert.Equal(bits, loaded.Encryption.Length);
            Assert.Equal(aes, loaded.Encryption.SecurityHandler.IsAES);
            AssertContent(loaded);
        }
    }

    static void AssertContent(PDDocument document) {
        var catalog = document.DocumentCatalog.COSObject;
        Assert.Equal(PlainText, Read(catalog, Plain));
        Assert.Equal(FlateText, Read(catalog, Flate));
        Assert.Equal("", Read(catalog, Empty));
        Assert.Equal(MetadataText, Read(catalog, COSName.Metadata));
        Assert.Equal(StringText, catalog.GetString(Text));
        var plain = catalog.GetCOSStream(Plain);
        Assert.Equal(PlainText.Length, plain.Length);
        Assert.Equal(StringText, plain.GetCOSDictionary(Nested).GetString(Text));
        Assert.Equal(TitleText, document.DocumentInformation.Title);
    }

    static string Read(COSDictionary dictionary, COSName key) {
        using var stream = dictionary.GetCOSStream(key).CreateInputStream();
        using var reader = new StreamReader(stream, Encoding.Latin1);
        return reader.ReadToEnd();
    }

    // Looks at the bytes of the file, as someone without the password would.
    static void AssertNotReadable(byte[] pdf) {
        var file = Encoding.Latin1.GetString(pdf);
        Assert.Contains("/Encrypt", file);
        Assert.DoesNotContain(Marker, file);
        Assert.DoesNotContain(Convert.ToHexString(Encoding.Latin1.GetBytes(Marker)), file);
        var streams = 0;
        const string Start = "stream\r\n";
        for (
            var at = file.IndexOf(Start, StringComparison.Ordinal);
            at >= 0;
            at = file.IndexOf(Start, at + 1, StringComparison.Ordinal)
        ) {
            streams++;
            Assert.DoesNotContain(Marker, Inflate(pdf, at + Start.Length));
        }
        Assert.True(streams >= 4);
    }

    // What the data at an offset inflates to, or nothing if it is not compressed data.
    static string Inflate(byte[] pdf, int start) {
        using var input = new MemoryStream(pdf, start, pdf.Length - start);
        using var inflated = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        try {
            inflated.CopyTo(output);
        } catch (Exception exception) when (exception is InvalidDataException or IOException) {
            // The IOException is a ZLibException, which is not public. Data that asks for a
            // preset dictionary gives it.
        }
        return Encoding.Latin1.GetString(output.ToArray());
    }
}
