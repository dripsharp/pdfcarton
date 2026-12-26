// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessInputStreamTest {
    internal virtual void TestPositionSkip() {
        var inputValues = new byte[] {
            (byte)0,
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            (byte)5,
            (byte)6,
            (byte)7,
            (byte)8,
            (byte)9,
            (byte)10,
        };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var randomAccessInputStream = new RandomAccessInputStream(new RandomAccessReadBuffer(bais))
        ) {
            JavaAssertions.Equal(11, randomAccessInputStream.Available(), null);
            randomAccessInputStream.Skip(5);
            JavaAssertions.Equal(5, randomAccessInputStream.Read(), null);
            JavaAssertions.Equal(5, randomAccessInputStream.Available(), null);
            JavaAssertions.Equal((long)0, randomAccessInputStream.Skip(-10), null);
        }
    }

    internal virtual void TestPositionRead() {
        var inputValues = new byte[] {
            (byte)0,
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            (byte)5,
            (byte)6,
            (byte)7,
            (byte)8,
            (byte)9,
            (byte)10,
        };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var randomAccessInputStream = new RandomAccessInputStream(new RandomAccessReadBuffer(bais))
        ) {
            JavaAssertions.Equal(11, randomAccessInputStream.Available(), null);
            JavaAssertions.Equal(0, randomAccessInputStream.Read(), null);
            JavaAssertions.Equal(1, randomAccessInputStream.Read(), null);
            JavaAssertions.Equal(2, randomAccessInputStream.Read(), null);
            JavaAssertions.Equal(8, randomAccessInputStream.Available(), null);
        }
    }

    internal virtual void TestSeekEOF() {
        var inputValues = new byte[] {
            (byte)0,
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            (byte)5,
            (byte)6,
            (byte)7,
            (byte)8,
            (byte)9,
            (byte)10,
        };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var randomAccessInputStream = new RandomAccessInputStream(new RandomAccessReadBuffer(bais))
        ) {
            JavaAssertions.Equal(
                (long)12,
                randomAccessInputStream.Skip(inputValues.Length + 1),
                null
            );
            JavaAssertions.Equal(0, randomAccessInputStream.Available(), null);
            JavaAssertions.Equal(-1, randomAccessInputStream.Read(), null);
            JavaAssertions.Equal(-1, randomAccessInputStream.ReadBytes(new byte[1], 0, 1), null);
        }
    }

    internal virtual void TestPositionReadBytes() {
        var inputValues = new byte[] {
            (byte)0,
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            (byte)5,
            (byte)6,
            (byte)7,
            (byte)8,
            (byte)9,
            (byte)10,
        };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var randomAccessInputStream = new RandomAccessInputStream(new RandomAccessReadBuffer(bais))
        ) {
            JavaAssertions.Equal(11, randomAccessInputStream.Available(), null);
            var buffer = new byte[4];
            JavaCompat.InputStreamRead(randomAccessInputStream, buffer);
            JavaAssertions.Equal(0, (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal(3, (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal(7, randomAccessInputStream.Available(), null);
            randomAccessInputStream.ReadBytes(buffer, 1, 2);
            JavaAssertions.Equal(0, (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal(4, (int)(sbyte)buffer[1], null);
            JavaAssertions.Equal(5, (int)(sbyte)buffer[2], null);
            JavaAssertions.Equal(3, (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal(5, randomAccessInputStream.Available(), null);
        }
    }

    internal virtual void TestEmptyBuffer() {
        using (var randomAccessInputStream = new RandomAccessInputStream(
            new RandomAccessReadBuffer(new JavaByteArrayOutputStream().ToArray())
        )) {
            JavaAssertions.Equal(-1, randomAccessInputStream.Read(), null);
            JavaAssertions.Equal(
                -1,
                JavaCompat.InputStreamRead(randomAccessInputStream, new byte[6]),
                null
            );
            JavaAssertions.Equal(0, randomAccessInputStream.Available(), null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_2184989691_3bca7954d48bf27c() {
        try {
            TestEmptyBuffer();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212572689_3f41c3b988087afd() {
        try {
            TestPositionRead();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0136067802_43d3462c7661f2ca() {
        try {
            TestPositionReadBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212608506_1dec748414831e55() {
        try {
            TestPositionSkip();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3726669426_83bdc945d1189352() {
        try {
            TestSeekEOF();
        } finally { }
    }
}
