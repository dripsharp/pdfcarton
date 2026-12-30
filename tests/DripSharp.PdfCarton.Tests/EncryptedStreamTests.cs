// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Streams of encrypted files, which are decrypted each time they are read.</summary>
public sealed class EncryptedStreamTests {
    static readonly COSName Data = COSName.GetPDFName("Data");

    [Theory]
    [InlineData(40, false)]
    [InlineData(128, false)]
    [InlineData(128, true)]
    [InlineData(256, true)]
    public void StreamsAreReadAnyNumberOfTimes(int bits, bool aes) {
        foreach (var length in new[] { 0, 1, 15, 16, 17, 4079, 4080, 4096, 4097, 20000 }) {
            var data = Bytes(length);
            using var document = Loader.LoadPDF(Encrypted(data, bits, aes));
            var stream = document.DocumentCatalog.COSObject.GetCOSStream(Data);

            Assert.Equal(length, stream.Length);
            Assert.Equal(data, Read(stream.CreateRawInputStream()));
            Assert.Equal(data, Read(stream.CreateInputStream()));
            using var view = stream.CreateView();
            Assert.Equal(length, view.Length);

            // Two readers do not disturb each other.
            using var one = stream.CreateRawInputStream();
            using var other = stream.CreateRawInputStream();
            foreach (var value in data) {
                Assert.Equal(value, one.ReadByte());
                Assert.Equal(value, other.ReadByte());
            }
            Assert.Equal(-1, one.ReadByte());
        }
    }

    [Theory]
    [InlineData(128, false)]
    [InlineData(128, true)]
    [InlineData(256, true)]
    public void StreamsAreReadAfterTheDocumentGetsAnotherKey(int bits, bool aes) {
        var data = Bytes(5000);
        using var document = Loader.LoadPDF(Encrypted(data, bits, aes));
        var stream = document.DocumentCatalog.COSObject.GetCOSStream(Data);
        document.Protect(Policy(bits, aes));
        using var saved = new MemoryStream();
        document.Save(saved);

        using var again = Loader.LoadPDF(saved.ToArray());
        Assert.Equal(
            data,
            Read(again.DocumentCatalog.COSObject.GetCOSStream(Data).CreateInputStream())
        );
    }

    [Fact]
    public void NewDataReplacesEncryptedData() {
        using var document = Loader.LoadPDF(Encrypted(Bytes(5000), 128, true));
        var stream = document.DocumentCatalog.COSObject.GetCOSStream(Data);
        var data = Bytes(33);
        using (var output = stream.CreateOutputStream()) {
            output.Write(data);
        }

        Assert.Equal(33, stream.Length);
        Assert.Equal(data, Read(stream.CreateInputStream()));
    }

    // The last block is damaged. AES-128 data is then refused when the object is read, and
    // AES-256 data ends before that block.
    [Theory]
    [InlineData(128)]
    [InlineData(256)]
    public void DataWithoutValidPaddingEndsEarly(int bits) {
        var data = Bytes(5000);
        var pdf = Encrypted(data, bits, true);
        // The encrypted data has 16 + 5008 bytes. Only this stream is that long.
        var text = Encoding.Latin1.GetString(pdf);
        var start = text.IndexOf(
                "stream",
                text.IndexOf("/Length 5024", StringComparison.Ordinal),
                StringComparison.Ordinal
            ) + "stream\r\n".Length;
        // Changing a byte changes the same one of the next block: the padding length.
        pdf[start + 5024 - 17] ^= 0x80;

        using var document = Loader.LoadPDF(pdf);
        if (bits == 128) {
            Assert.Null(document.DocumentCatalog.COSObject.GetCOSStream(Data));
            return;
        }
        var stream = document.DocumentCatalog.COSObject.GetCOSStream(Data);
        Assert.Equal(4992, stream.Length);
        // The block with the changed byte is garbled.
        var read = Read(stream.CreateInputStream());
        Assert.Equal(4992, read.Length);
        Assert.Equal(data[..4976], read[..4976]);
    }

    // The data ends with a part of a block, such as a line end counted in /Length, that is
    // read after a full buffer. AES-256 data ends before its last whole block, as above.
    [Theory]
    [InlineData(4096)]
    [InlineData(8192)]
    public void NothingIsRepeatedWhenDataEndsWithAPartOfABlock(int wholeBlocks) {
        const string End = "\r\nendstream";
        var data = Bytes(wholeBlocks + 15);
        // The initialization vector, the whole blocks and a block with the padding.
        var encryptedLength = 16 + wholeBlocks + 16;
        for (var extra = 1; extra < 16; extra++) {
            var pdf = Encrypted(data, 256, true);
            var text = Encoding.Latin1.GetString(pdf);
            var lengthAt = text.IndexOf($"/Length {encryptedLength}", StringComparison.Ordinal);
            var start =
                text.IndexOf("stream", lengthAt, StringComparison.Ordinal) + "stream\r\n".Length;
            Assert.Equal(End, text.Substring(start + encryptedLength, End.Length));

            // Ends the stream inside its last block, and keeps the size of the file.
            var length = 16 + wholeBlocks + extra;
            Encoding.Latin1.GetBytes($"/Length {length}").CopyTo(pdf, lengthAt);
            Encoding.Latin1
                .GetBytes(End.PadRight(End.Length + 16 - extra))
                .CopyTo(pdf, start + length);

            using var document = Loader.LoadPDF(pdf);
            var stream = document.DocumentCatalog.COSObject.GetCOSStream(Data);
            Assert.Equal(wholeBlocks - 16, stream.Length);
            Assert.Equal(data[..(wholeBlocks - 16)], Read(stream.CreateRawInputStream()));
        }
    }

    static byte[] Bytes(int length) => [
        .. Enumerable.Range(0, length).Select(i => (byte)(i * 7 >> 3)),
    ];

    static byte[] Read(Stream stream) {
        using (stream) {
            using var copy = new MemoryStream();
            stream.CopyTo(copy);
            return copy.ToArray();
        }
    }

    static StandardProtectionPolicy Policy(int bits, bool aes) =>
        new("owner", "", new AccessPermission()) { EncryptionKeyLength = bits, IsPreferAES = aes };

    static byte[] Encrypted(byte[] data, int bits, bool aes) {
        using var document = new PDDocument();
        document.AddPage(new PDPage());
        var stream = document.Document.CreateCOSStream();
        using (var output = stream.CreateOutputStream()) {
            output.Write(data);
        }
        document.DocumentCatalog.COSObject.SetItem(Data, stream);
        document.Protect(Policy(bits, aes));
        using var saved = new MemoryStream();
        document.Save(saved);
        return saved.ToArray();
    }
}
