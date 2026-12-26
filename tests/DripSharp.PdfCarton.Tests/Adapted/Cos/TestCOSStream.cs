// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSStream {
    internal virtual void TestUncompressedStreamEncode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var stream = CreateStream(testString, (COSBase)null);
        ValidateEncoded(stream, testString);
    }

    internal virtual void TestUncompressedStreamDecode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var stream = CreateStream(testString, (COSBase)null);
        ValidateDecoded(stream, testString);
    }

    internal virtual void TestCompressedStream1Encode() {
        var testString = JavaCompat.StringGetBytes(
            "This is a test string to be used as input for TestCOSStream",
            JavaStandardCharsets.USASCII
        );
        var testStringEncoded = EncodeData(testString, COSName.FlateDecode);
        var stream = CreateStream(testString, COSName.FlateDecode);
        ValidateEncoded(stream, testStringEncoded);
    }

    internal virtual void TestCompressedStream1Decode() {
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

    internal virtual void TestCompressedStream2Encode() {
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

    internal virtual void TestCompressedStream2Decode() {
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

    internal virtual void TestCompressedStreamDoubleClose() {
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

    internal virtual void TestHasStreamData() {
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

    [Xunit.Fact]
    public void __Upstream_0498018060_2ccd3e62346c7ea7() {
        try {
            TestCompressedStream1Decode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0534958900_5b2f204acf282353() {
        try {
            TestCompressedStream1Encode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1385521741_4f970dfc7235e8a1() {
        try {
            TestCompressedStream2Decode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1422462581_8fc9063e3e3270b8() {
        try {
            TestCompressedStream2Encode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0662149012_7f7e03ccb818d40d() {
        try {
            TestCompressedStreamDoubleClose();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3540963858_30ccedcb7446139a() {
        try {
            TestHasStreamData();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2320984122_a1e511bd3e47aeb6() {
        try {
            TestUncompressedStreamDecode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2357924962_6baf56f097182399() {
        try {
            TestUncompressedStreamEncode();
        } finally { }
    }
}
