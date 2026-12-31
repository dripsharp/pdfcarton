// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// A signature's <c>/ByteRange</c> comes from the file, and hosts build verifiers on it: values
/// that are negative, too large or outside the file must fail and not be changed or cut short.
/// </summary>
public sealed class SignatureByteRangeTests {
    const string Before = "BEFORE----";
    const string After = "----AFTER!";
    static readonly byte[] SmallFile = Encoding.ASCII.GetBytes(Before + "<313233>" + After);

    // The size and content that the security audit used.
    static readonly byte[] AuditFile =
        Enumerable.Range(0, 5000).Select(i => (byte)"<0123456789ABCDEF>"[i % 18]).ToArray();

    // All cases of the audit except [0 100 200 100], which is valid: see the next test.
    public static TheoryData<long[]> HostileRanges => new() {
        Array.Empty<long>(),
        new long[] { 0 },
        new long[] { 0, 10, 20 },
        new long[] { -5, 10, 20, 30 },
        new long[] { 2147483647, 2147483647, 5, 5 },
        new long[] { 0, 2147483647, 2147483647, 2147483647 },
        new long[] { 100, 50, 0, 50 },
        new long[] { 0, 0, 0, 0 },
        new long[] { 0, 100, 50, 100 },
        new long[] { 0, -1, 0, -1 },
        new long[] { 4999, 1, 4999, 1 },
        new long[] { 0, 10, 4000, -3000 },
        new long[] { 10, 0, 10, 0, 10, 0, 10, 5 },
        new long[] { 0, 5000, 0, 5000 },
        new long[] { 9999999999, 1, 2, 3 },
        // Not from the audit: one byte too long, and values that wrap to a valid range.
        new long[] { 0, 100, 200, 4801 },
        new long[] { 4294967296, 100, 200, 100 },
        new long[] { 0, 100, 200, 4294967396 },
    };

    [Theory]
    [MemberData(nameof(HostileRanges))]
    public void AHostileByteRangeGivesAnIOException(long[] range) {
        var signature = NewSignature(range);

        Assert.Throws<IOException>(() => signature.GetSignedContent(AuditFile));
        Assert.Throws<IOException>(() => signature.GetSignedContent(new MemoryStream(AuditFile)));
        Assert.Throws<IOException>(() => signature.GetSignedContent(new ForwardStream(AuditFile)));
        Assert.Throws<IOException>(() => signature.GetContents(AuditFile));
        Assert.Throws<IOException>(() => signature.GetContents(new MemoryStream(AuditFile)));
    }

    [Fact]
    public void AByteRangeThatDoesNotCoverTheWholeFileIsRead() {
        // As for an earlier signature in a file that was signed again.
        var signed = NewSignature(0, 100, 200, 100).GetSignedContent(AuditFile);

        Assert.Equal(AuditFile.Take(100).Concat(AuditFile.Skip(200).Take(100)), signed);
    }

    [Fact]
    public void AMissingByteRangeIsEmptyAndHasNoContent() {
        var signature = new PDSignature();

        Assert.Empty(signature.ByteRange);
        Assert.Throws<IOException>(() => signature.GetSignedContent(SmallFile));
        Assert.Throws<IOException>(() => signature.GetContents(SmallFile));
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(2147483648L)]
    [InlineData(4294967296L)]
    [InlineData(9999999999L)]
    [InlineData(long.MaxValue)]
    public void AValueThatIsNotAnIntOffsetIsNotReturned(long value) {
        for (var i = 0; i < 4; i++) {
            var range = new long[] { 0, 10, 18, 10 };
            range[i] = value;
            Assert.Throws<IOException>(() => NewSignature(range).ByteRange);
        }
    }

    [Fact]
    public void AValueThatIsNotAnIntegerIsNotReturned() {
        var signature = NewSignature(0, 10, 18, 10);
        signature.COSObject.GetCOSArray(COSName.Byterange).Set(1, new COSFloat(10.5f));

        Assert.Throws<IOException>(() => signature.ByteRange);
    }

    [Fact]
    public void TheLargestIntIsReturned() => Assert.Equal(
        new[] { 0, 1, int.MaxValue, 0 },
        NewSignature(0, 1, int.MaxValue, 0).ByteRange
    );

    [Fact]
    public void AValidByteRangeUpToTheEndOfTheFileIsRead() {
        var signature = NewSignature(0, 10, 18, 10);
        var streams = new Func<Stream>[] {
            () => new MemoryStream(SmallFile),
            () => new ForwardStream(SmallFile),
        };

        Assert.Equal(Before + After, Text(signature.GetSignedContent(SmallFile)));
        Assert.Equal("123", Text(signature.GetContents(SmallFile)));
        foreach (var open in streams) {
            Assert.Equal(Before + After, Text(signature.GetSignedContent(open())));
            Assert.Equal("123", Text(signature.GetContents(open())));
        }
    }

    [Fact]
    public void TheOffsetsCountFromThePositionOfTheStream() {
        var stream =
            new MemoryStream(Encoding.ASCII.GetBytes("skipped").Concat(SmallFile).ToArray());
        stream.Position = 7;
        Assert.Equal(Before + After, Text(NewSignature(0, 10, 18, 10).GetSignedContent(stream)));

        stream = new MemoryStream(SmallFile) { Position = 1 };
        Assert.Throws<IOException>(() => NewSignature(0, 10, 18, 10).GetSignedContent(stream));
    }

    [Fact]
    public void TheFilterStreamReadsRangesInOrder() {
        using var several = new COSFilterInputStream(SmallFile, new[] { 0, 2, 2, 0, 4, 2, 28, 0 });
        Assert.Equal("BERE", Text(several.ToByteArray()));

        using var bytes = new COSFilterInputStream(SmallFile, new[] { 0, 1, 1, 0, 27, 1 });
        Assert.Equal(
            new[] { 'B', '!', -1 },
            new[] { bytes.ReadByte(), bytes.ReadByte(), bytes.ReadByte() }
        );
    }

    [Theory]
    [InlineData(0, 5, 3, 5)]
    [InlineData(-1, 5, 6, 5)]
    [InlineData(5, -1, 6, 5)]
    [InlineData(0, 5, 6)]
    public void TheFilterStreamRejectsInvalidRanges(params int[] range) =>
        Assert.Throws<IOException>(() => new COSFilterInputStream(SmallFile, range));

    [Theory]
    [InlineData(0, 29)]
    [InlineData(28, 1)]
    [InlineData(27, int.MaxValue)]
    public void TheFilterStreamFailsWhereTheDataEnds(int start, int length) {
        var range = new[] { start, length };

        Assert.Throws<IOException>(() => new COSFilterInputStream(SmallFile, range).ToByteArray());
        using var bytes = new COSFilterInputStream(SmallFile, range);
        Assert.Throws<IOException>(() => {
            while (bytes.ReadByte() >= 0) { }
        });
    }

    [Fact]
    public void HasSecurityHandlerIsTrueWhenAHandlerIsSet() {
        var encryption = new PDEncryption();
        Assert.False(encryption.HasSecurityHandler);
        Assert.Throws<IOException>(() => encryption.SecurityHandler);

        encryption.SecurityHandler = new StandardSecurityHandler();
        Assert.True(encryption.HasSecurityHandler);
        encryption.SecurityHandler = null;
        Assert.False(encryption.HasSecurityHandler);
    }

    [Theory]
    [InlineData("Standard", true)]
    [InlineData("Unknown", false)]
    public void HasSecurityHandlerFollowsTheFilterOfTheFile(string filter, bool expected) {
        var dictionary = new COSDictionary();
        dictionary.SetName(COSName.Filter, filter);

        Assert.Equal(expected, new PDEncryption(dictionary).HasSecurityHandler);
    }

    [Fact]
    public void ASignedDocumentGivesTheContentThatWasSigned() {
        using var unsigned = new MemoryStream();
        using (var document = new PDDocument()) {
            document.AddPage(new PDPage());
            document.Save(unsigned);
        }
        var signer = new RecordingSigner();
        using var signed = new MemoryStream();
        using (var document = Loader.LoadPDF(unsigned.ToArray())) {
            document.AddSignature(new PDSignature(), signer);
            document.SaveIncremental(signed);
        }

        var pdf = signed.ToArray();
        using var loaded = Loader.LoadPDF(pdf);
        var signature = loaded.LastSignatureDictionary;
        Assert.Equal(signer.Signed, signature.GetSignedContent(pdf));
        Assert.Equal(new byte[] { 1, 2, 3 }, signature.GetContents(pdf).Take(3));
        var range = signature.ByteRange;
        Assert.Equal(pdf.Length, range[2] + range[3]);
        Assert.Throws<IOException>(() =>
            signature.GetSignedContent(pdf.Take(pdf.Length - 1).ToArray())
        );
    }

    static string Text(byte[] bytes) => Encoding.ASCII.GetString(bytes);

    static PDSignature NewSignature(params long[] range) {
        var array = new COSArray();
        foreach (var value in range) {
            array.Add(COSInteger.Get(value));
        }
        var dictionary = new COSDictionary();
        dictionary.SetItem(COSName.Byterange, array);
        return new PDSignature(dictionary);
    }

    sealed class RecordingSigner : ISignatureInterface {
        public byte[] Signed { get; private set; } = [];

        public byte[] Sign(Stream content) {
            using var copy = new MemoryStream();
            content.CopyTo(copy);
            Signed = copy.ToArray();
            return [1, 2, 3];
        }
    }

    // A stream without a known length, such as one from the network.
    sealed class ForwardStream(byte[] data) : MemoryStream(data) {
        public override bool CanSeek => false;
        public override long Length => throw new NotSupportedException();
        public override long Position {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }
    }
}
