// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.IO;

public class NonSeekableRandomAccessReadInputStreamTest {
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
        using (var randomAccessSource = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Skip(5);
            JavaAssertions.Equal(5, randomAccessSource.Read(), null);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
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
        var randomAccessSource = new NonSeekableRandomAccessReadInputStream(bais);
        JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
        JavaAssertions.Equal(0, randomAccessSource.Read(), null);
        JavaAssertions.Equal(1, randomAccessSource.Read(), null);
        JavaAssertions.Equal(2, randomAccessSource.Read(), null);
        JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
        JavaAssertions.False(randomAccessSource.IsClosed, null);
        randomAccessSource.Dispose();
        JavaAssertions.True(randomAccessSource.IsClosed, null);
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
        using (var randomAccessSource = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Throws<IOException>(
                () => randomAccessSource.Seek(3),
                "seek should have thrown an IOException"
            );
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
        using (var randomAccessSource = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            var buffer = new byte[4];
            ((IRandomAccessRead)randomAccessSource).Read(buffer);
            JavaAssertions.Equal(0, (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal(3, (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal((long)4, randomAccessSource.Position, null);
            randomAccessSource.Read(buffer, 1, 2);
            JavaAssertions.Equal(0, (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal(4, (int)(sbyte)buffer[1], null);
            JavaAssertions.Equal(5, (int)(sbyte)buffer[2], null);
            JavaAssertions.Equal(3, (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
        }
    }

    internal virtual void TestPositionPeek() {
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
        using (var randomAccessSource = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Skip(6);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
            JavaAssertions.Equal(6, ((IRandomAccessRead)randomAccessSource).Peek(), null);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
        }
    }

    internal virtual void TestPositionUnreadBytes() {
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
        using (var randomAccessSource = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Read();
            randomAccessSource.Read();
            var readBytes = new byte[6];
            JavaAssertions.Equal(
                readBytes.Length,
                ((IRandomAccessRead)randomAccessSource).Read(readBytes),
                null
            );
            JavaAssertions.Equal((long)8, randomAccessSource.Position, null);
            randomAccessSource.Rewind(readBytes.Length);
            JavaAssertions.Equal((long)2, randomAccessSource.Position, null);
            JavaAssertions.Equal(2, randomAccessSource.Read(), null);
            JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
            randomAccessSource.Read(readBytes, 2, 4);
            JavaAssertions.Equal((long)7, randomAccessSource.Position, null);
            randomAccessSource.Rewind(4);
            JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
            JavaAssertions.Equal(3, randomAccessSource.Read(), null);
            JavaAssertions.Equal(4, randomAccessSource.Read(), null);
            JavaAssertions.Equal(5, randomAccessSource.Read(), null);
            JavaAssertions.Equal(6, randomAccessSource.Read(), null);
            JavaAssertions.Equal(7, randomAccessSource.Read(), null);
            JavaAssertions.Equal(8, randomAccessSource.Read(), null);
            JavaAssertions.Equal(9, randomAccessSource.Read(), null);
            JavaAssertions.Equal(10, randomAccessSource.Read(), null);
            JavaAssertions.Equal(-1, randomAccessSource.Read(), null);
            JavaAssertions.True(randomAccessSource.IsEOF, null);
            randomAccessSource.Rewind(4);
            JavaAssertions.False(randomAccessSource.IsEOF, null);
            JavaAssertions.Equal(7, randomAccessSource.Read(), null);
            JavaAssertions.Equal(8, randomAccessSource.Read(), null);
            JavaAssertions.Equal(9, randomAccessSource.Read(), null);
            JavaAssertions.Equal(10, randomAccessSource.Read(), null);
            JavaAssertions.Equal(-1, randomAccessSource.Read(), null);
        }
    }

    internal virtual void TestView() {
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
        using (var randomAccessSource = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Throws<IOException>(
                () => randomAccessSource.CreateView(3, 5),
                "createView should have thrown an IOException"
            );
        }
    }

    internal virtual void TestBufferSwitch() {
        var original = CreateRandomData();
        var byteArrayInputStream = JavaCompat.NewMemoryStream(original);
        using (IRandomAccessRead rar = new NonSeekableRandomAccessReadInputStream(byteArrayInputStream)) {
            rar.Skip(4098);
            JavaAssertions.Equal((long)4098, rar.Position, null);
            rar.Rewind(4);
            JavaAssertions.Equal((long)4094, rar.Position, null);
            JavaAssertions.Equal((int)original[4094], rar.Read(), null);
        }
    }

    internal virtual void TestRewindException() {
        var byteArrayInputStream = JavaCompat.NewMemoryStream(CreateRandomData());
        using (IRandomAccessRead rar = new NonSeekableRandomAccessReadInputStream(byteArrayInputStream)) {
            rar.Skip(10000);
            JavaAssertions.Equal((long)10000, rar.Position, null);
            rar.Rewind(4096);
            JavaAssertions.Equal((long)5904, rar.Position, null);
            JavaAssertions.Throws<IOException>(
                () => rar.Rewind(4096),
                "createView should have thrown an IOException"
            );
        }
    }

    internal virtual void TestRewindAcrossBuffers() {
        var ba = new byte[unchecked(4096 + 5)];
        int rewSize = 7;
        byte testVal = (byte)123;
        ba[ba.Length - rewSize] = testVal;
        var bais = JavaCompat.NewMemoryStream(ba);

        using (IRandomAccessRead rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            var len = rar.Read(new byte[(ba.Length - rewSize)]);
            JavaAssertions.Equal(ba.Length - rewSize, len, null);
            len = rar.Read(new byte[rewSize]);
            JavaAssertions.Equal(rewSize, len, null);
            var by = rar.Read();
            JavaAssertions.Equal(-1, by, null);
            JavaAssertions.True(rar.IsEOF, null);
            rar.Rewind(len);
            by = rar.Read();
            JavaAssertions.Equal((int)(sbyte)testVal, by, null);
        }
    }

    internal virtual void TestRewindAcrossBuffers2() {
        var ba = new byte[unchecked(4096 * 2)];
        ba[4095] = (byte)1;
        ba[4096] = (byte)2;
        ba[4097] = (byte)3;
        ba[unchecked(unchecked(4096 * 2) - 1)] = (byte)4;
        var bais = JavaCompat.NewMemoryStream(ba);

        using (IRandomAccessRead rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Equal((long)unchecked(4096 * 2), rar.Length, null);
            var len = rar.Read(new byte[unchecked(4096 + 1)]);
            JavaAssertions.Equal((long)unchecked(4096 * 2), rar.Length, null);
            JavaAssertions.Equal(unchecked(4096 + 1), len, null);
            rar.Rewind(2);
            JavaAssertions.Equal(1, rar.Read(), null);
            JavaAssertions.Equal(2, rar.Read(), null);
            JavaAssertions.Equal(3, rar.Read(), null);
            JavaAssertions.Equal((long)unchecked(4096 * 2), rar.Length, null);
            var buf = new byte[4096];
            len = rar.Read(buf);
            JavaAssertions.Equal(unchecked(4096 - 2), len, null);
            JavaAssertions.Equal(4, (int)(sbyte)buf[len - 1], null);
            JavaAssertions.Equal(-1, rar.Read(), null);
            JavaAssertions.Equal(-1, rar.Read(new byte[1]), null);
        }
    }

    internal virtual void TestAccessClosed() {
        var ba = new byte[1];
        ba[0] = (byte)1;
        var bais = JavaCompat.NewMemoryStream(ba);
        IRandomAccessRead rar = new NonSeekableRandomAccessReadInputStream(bais);
        JavaAssertions.Equal(1, rar.Read(), null);
        JavaAssertions.Equal(-1, rar.Read(), null);
        rar.Dispose();
        JavaAssertions.Throws<IOException>(
            () => { rar.Read(); },
            "read() should have thrown an IOException"
        );
    }

    internal virtual void TestClosedStreamMethods() {
        var bais = JavaCompat.NewMemoryStream(new byte[] { (byte)1, (byte)2, (byte)3 });
        var rar = new NonSeekableRandomAccessReadInputStream(bais);
        rar.Dispose();
        JavaAssertions.Throws<IOException>(
            () => { rar.Read(); },
            "read() on closed stream should throw IOException"
        );
        JavaAssertions.Throws<IOException>(
            () => rar.Read(new byte[1], 0, 1),
            "read(byte[], int, int) on closed stream should throw IOException"
        );
        JavaAssertions.Throws<IOException>(
            () => rar.ReadFully(new byte[1], 0, 1),
            "readFully() on closed stream should throw IOException"
        );
        JavaAssertions.Throws<IOException>(
            () => { _ = rar.Position; },
            "getPosition() on closed stream should throw IOException"
        );
        JavaAssertions.Throws<IOException>(
            () => { rar.Available(); },
            "available() on closed stream should throw IOException"
        );
        JavaAssertions.Throws<IOException>(
            () => { _ = rar.Length; },
            "length() on closed stream should throw IOException"
        );
        JavaAssertions.Throws<IOException>(
            () => { _ = rar.IsEOF; },
            "isEOF() on closed stream should throw IOException"
        );
    }

    internal virtual void TestReadBytesParameterValidation() {
        var inputValues = new byte[] { (byte)0, (byte)1, (byte)2, (byte)3, (byte)4 };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Throws<NullReferenceException>(
                () => rar.Read((byte[])null, 0, 1),
                "null buffer should throw NullPointerException"
            );
            var buf = new byte[4];
            JavaAssertions.Throws<ArgumentOutOfRangeException>(
                () => rar.Read(buf, -1, 2),
                "negative offset should throw IndexOutOfBoundsException"
            );
            JavaAssertions.Throws<ArgumentOutOfRangeException>(
                () => rar.Read(buf, 0, -1),
                "negative length should throw IndexOutOfBoundsException"
            );
            JavaAssertions.Throws<ArgumentOutOfRangeException>(
                () => rar.Read(buf, 2, 4),
                Support.TestPath(
                    "io",
                    "offset + length > buf.length should throw IndexOutOfBoundsException"
                )
            );
            JavaAssertions.Equal(0, rar.Read(buf, 0, 0), null);
            JavaAssertions.Equal((long)0, rar.Position, null);
        }
    }

    internal virtual void TestReadFully() {
        var inputValues = new byte[10];
        for (int i = 0; i < inputValues.Length; i++) {
            inputValues[i] = (byte)i;
        }
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            var buf = new byte[10];
            rar.ReadFully(buf, 0, 10);
            for (int i = 0; i < 10; i++) {
                JavaAssertions.Equal(i, (int)(sbyte)buf[i], null);
            }
            JavaAssertions.Equal((long)10, rar.Position, null);
        }
    }

    internal virtual void TestReadFullyEOF() {
        var inputValues = new byte[] { (byte)0, (byte)1, (byte)2 };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Throws<EndOfStreamException>(
                () => rar.ReadFully(new byte[10], 0, 10),
                "readFully() should throw EOFException when stream ends before length bytes"
            );
        }
    }

    internal virtual void TestSkipPastEOF() {
        var inputValues = new byte[] { (byte)0, (byte)1, (byte)2, (byte)3, (byte)4 };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            rar.Skip(100);
            JavaAssertions.Equal((long)5, rar.Position, null);
            JavaAssertions.True(rar.IsEOF, null);
        }
    }

    internal virtual void TestAvailable() {
        var inputValues = new byte[10];
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Equal(10, rar.Available(), null);
            rar.Read();
            JavaAssertions.Equal(9, rar.Available(), null);
            while (rar.Read() != -1) { }
            JavaAssertions.Equal(0, rar.Available(), null);
        }
    }

    internal virtual void TestLengthAfterFullConsumption() {
        var inputValues = new byte[100];
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            while (rar.Read() != -1) { }
            JavaAssertions.True(rar.IsEOF, null);
            JavaAssertions.Equal((long)100, rar.Length, null);
        }
    }

    byte[] CreateRandomData() {
        var seed = new Tests.JavaRandom().NextLong();
        var random = new Tests.JavaRandom(seed);
        var numBytes = 10000 + random.NextInt(20000);
        var original = new byte[numBytes];
        int upto = 0;
        while (upto < numBytes) {
            var left = numBytes - upto;
            if (random.NextBoolean() || left < 2) {
                var end = upto + Math.Min(left, 10 + random.NextInt(100));
                while (upto < end) {
                    original[upto++] = (byte)random.NextInt();
                }
            } else {
                var end = upto + Math.Min(left, 2 + random.NextInt(10));
                var value = (byte)random.NextInt(4);
                while (upto < end) {
                    original[upto++] = value;
                }
            }
        }
        return original;
    }

    internal virtual void TestPDFBOX5158() {
        JavaPath path = JavaCompat.createTempFile("len4096", Support.TestPath("io", ".pdf"));
        using (Stream os = JavaCompat.NewOutputStream(path)) {
            JavaCompat.OutputStreamWrite(os, new byte[4096]);
        }
        JavaAssertions.Equal((long)4096, JavaCompat.NewJavaFile(path).Length, null);
        using (IRandomAccessRead rar =
            new NonSeekableRandomAccessReadInputStream(JavaCompat.OpenInputStream(path))
        ) {
            JavaAssertions.Equal(0, rar.Read(), null);
        }
        JavaCompat.DeleteIfExists(path);
    }

    internal virtual void TestPDFBOX5161() {
        using (IRandomAccessRead rar = new NonSeekableRandomAccessReadInputStream(
            JavaCompat.NewMemoryStream(new byte[4099])
        )) {
            var buf = new byte[4096];
            var bytesRead = rar.Read(buf);
            JavaAssertions.Equal(4096, bytesRead, null);
            bytesRead = rar.Read(buf, 0, 3);
            JavaAssertions.Equal(3, bytesRead, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_0430650786_7f62de105f63c456() {
        try {
            TestAccessClosed();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2083285591_d4030f3c49b85fb6() {
        try {
            TestAvailable();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1128355142_40cd8444f60c0f2a() {
        try {
            TestBufferSwitch();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0294807572_944eaf05012ae50a() {
        try {
            TestClosedStreamMethods();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0533907016_ec8b555ab7f81928() {
        try {
            TestLengthAfterFullConsumption();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778918762_a00754678b706cce() {
        try {
            TestPDFBOX5158();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778918786_3b236224784d734c() {
        try {
            TestPDFBOX5161();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212513238_e5ff871f6141af0a() {
        try {
            TestPositionPeek();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212572689_6991321ec0aa933b() {
        try {
            TestPositionRead();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0136067802_3d650f6cd4f6b221() {
        try {
            TestPositionReadBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212608506_5b3f45526260fffe() {
        try {
            TestPositionSkip();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1224508193_b9f65b2be6b924ec() {
        try {
            TestPositionUnreadBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4160618495_8ffe96de1539de9f() {
        try {
            TestReadBytesParameterValidation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1680692066_a985d8880e8c937e() {
        try {
            TestReadFully();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3063637562_0b549dc1bf968bd8() {
        try {
            TestReadFullyEOF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2423878599_e9e4c2474c249f18() {
        try {
            TestRewindAcrossBuffers();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2125792587_38d0cc648be7f159() {
        try {
            TestRewindAcrossBuffers2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3547210466_e1b8bd6239a8b5ad() {
        try {
            TestRewindException();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3726669426_1a8a10a075f14fdc() {
        try {
            TestSeekEOF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3434602777_9319339cefd7c62a() {
        try {
            TestSkipPastEOF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000757847_a7a1bf26290fadbd() {
        try {
            TestView();
        } finally { }
    }
}
