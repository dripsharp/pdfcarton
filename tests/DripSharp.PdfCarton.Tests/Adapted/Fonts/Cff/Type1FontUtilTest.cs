// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class Type1FontUtilTest {
    internal const long DEFAULTSEED = 12345;

    internal const long LOOPS = 1000;

    internal virtual void TestHexEncoding() {
        long seed = DEFAULTSEED;
        TryHexEncoding(seed);
        for (int i = 0; i < LOOPS; ++i) {
            TryHexEncoding(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }
    }

    void TryHexEncoding(long seed) {
        var bytes = CreateRandomByteArray(128, seed);
        var encodedBytes = Type1FontUtil.HexEncode(bytes);
        var decodedBytes = Type1FontUtil.HexDecode(Support.TestPath("fontbox", encodedBytes));
        JavaAssertions.Equal(bytes, decodedBytes, Support.TestPath("fontbox", $"Seed: {seed}"));
    }

    internal virtual void TestEexecEncryption() {
        long seed = DEFAULTSEED;
        TryEexecEncryption(seed);
        for (int i = 0; i < LOOPS; ++i) {
            TryEexecEncryption(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }
    }

    void TryEexecEncryption(long seed) {
        var bytes = CreateRandomByteArray(128, seed);
        var encryptedBytes = Type1FontUtil.EexecEncrypt(bytes);
        var decryptedBytes = Type1FontUtil.EexecDecrypt(encryptedBytes);
        JavaAssertions.Equal(bytes, decryptedBytes, Support.TestPath("fontbox", $"Seed: {seed}"));
    }

    internal virtual void TestCharstringEncryption() {
        long seed = DEFAULTSEED;
        TryCharstringEncryption(seed);
        for (int i = 0; i < LOOPS; ++i) {
            TryCharstringEncryption(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }
    }

    void TryCharstringEncryption(long seed) {
        var bytes = CreateRandomByteArray(128, seed);
        var encryptedBytes = Type1FontUtil.CharstringEncrypt(bytes, 4);
        var decryptedBytes = Type1FontUtil.CharstringDecrypt(encryptedBytes, 4);
        JavaAssertions.Equal(bytes, decryptedBytes, Support.TestPath("fontbox", $"Seed: {seed}"));
    }

    static byte[] CreateRandomByteArray(int arrayLength, long seed) {
        var bytes = new byte[arrayLength];
        var ramdom = new JavaRandom(seed);
        for (int i = 0; i < arrayLength; i++) {
            bytes[i] = (byte)ramdom.NextInt(256);
        }
        return bytes;
    }

    [Xunit.Fact]
    public void __Upstream_1956433276_6d46af53181277be() {
        try {
            TestCharstringEncryption();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2372488103_cee4c784bbf28df4() {
        try {
            TestEexecEncryption();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0545328540_60fdeb501038b359() {
        try {
            TestHexEncoding();
        } finally { }
    }
}
