// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSStream {
    [Fact]
    public void TestUncompressedStreamEncode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var stream = CreateStream(testString, (COSBase)null);
        ValidateEncoded(stream, testString);
    }

    [Fact]
    public void TestUncompressedStreamDecode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var stream = CreateStream(testString, (COSBase)null);
        ValidateDecoded(stream, testString);
    }

    [Fact]
    public void TestCompressedStream1Encode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var testStringEncoded = EncodeData(testString, COSName.FlateDecode);
        var stream = CreateStream(testString, COSName.FlateDecode);
        ValidateEncoded(stream, testStringEncoded);
    }

    [Fact]
    public void TestCompressedStream1Decode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var testStringEncoded = EncodeData(testString, COSName.FlateDecode);
        var stream = new COSStream();
        using (var output = stream.CreateRawOutputStream()) {
            output.Write(testStringEncoded, 0, testStringEncoded.Length);
        }
        stream.SetItem(COSName.Filter, COSName.FlateDecode);
        ValidateDecoded(stream, testString);
    }

    [Fact]
    public void TestCompressedStream2Encode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var testStringEncoded = EncodeData(testString, COSName.FlateDecode);
        testStringEncoded = EncodeData(testStringEncoded, COSName.Ascii85Decode);
        var filters = new COSArray();
        filters.Add(COSName.Ascii85Decode);
        filters.Add(COSName.FlateDecode);
        var stream = CreateStream(testString, filters);
        ValidateEncoded(stream, testStringEncoded);
    }

    [Fact]
    public void TestCompressedStream2Decode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var testStringEncoded = EncodeData(testString, COSName.FlateDecode);
        testStringEncoded = EncodeData(testStringEncoded, COSName.Ascii85Decode);
        var stream = new COSStream();
        var filters = new COSArray();
        filters.Add(COSName.Ascii85Decode);
        filters.Add(COSName.FlateDecode);
        stream.SetItem(COSName.Filter, filters);
        using (var output = stream.CreateRawOutputStream()) {
            output.Write(testStringEncoded, 0, testStringEncoded.Length);
        }
        ValidateDecoded(stream, testString);
    }

    [Fact]
    public void TestCompressedStreamDoubleClose() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var testStringEncoded = EncodeData(testString, COSName.FlateDecode);
        var stream = new COSStream();
        var output = stream.CreateOutputStream(COSName.FlateDecode);
        output.Write(testString, 0, testString.Length);
        output.Dispose();
        output.Dispose();
        ValidateEncoded(stream, testStringEncoded);
    }

    [Fact]
    public void TestHasStreamData() {
        using (var stream = new COSStream()) {
            JavaAssertions.False(stream.HasData, null);
            JavaAssertions.Throws<IOException>(
                () => { stream.CreateInputStream(); },
                "createInputStream should have thrown an IOException"
            );
            var testString = JavaCompat.StringGetBytes(
                "This is a test string to be used as input for TestCOSStream",
                JavaStandardCharsets.USASCII
            );
            using (var output = stream.CreateOutputStream()) {
                output.Write(testString, 0, testString.Length);
            }
            JavaAssertions.True(stream.HasData, null);
        }
    }

    byte[] EncodeData(byte[] original, COSName filter) {
        var encodingFilter = FilterFactory.Instance.GetFilter(filter);
        var encoded = new JavaByteArrayOutputStream();
        encodingFilter.Encode(
            JavaCompat.NewMemoryStream(original),
            encoded,
            new COSDictionary(),
            0
        );
        return encoded.ToArray();
    }

    COSStream CreateStream(byte[] testString, COSBase filters) {
        var stream = new COSStream();
        using (var output = stream.CreateOutputStream(filters)) {
            output.Write(testString, 0, testString.Length);
        }
        return stream;
    }

    void ValidateEncoded(COSStream stream, byte[] expected) {
        var decoded = IOUtils.ToByteArray(stream.CreateRawInputStream());
        stream.Dispose();
        JavaAssertions.True(
            JavaCompat.ArrayEquals(expected, decoded),
            "Encoded data doesn't match input"
        );
    }

    void ValidateDecoded(COSStream stream, byte[] expected) {
        var encoded = IOUtils.ToByteArray(stream.CreateInputStream());
        stream.Dispose();
        JavaAssertions.True(
            JavaCompat.ArrayEquals(expected, encoded),
            "Decoded data doesn't match input"
        );
    }
}
