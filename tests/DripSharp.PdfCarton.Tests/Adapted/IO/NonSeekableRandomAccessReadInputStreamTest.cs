// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.IO;

public class NonSeekableRandomAccessReadInputStreamTest {
    [Fact]
    public void TestPositionSkip() {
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

    [Fact]
    public void TestPositionRead() {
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

    [Fact]
    public void TestSeekEOF() {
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

    [Fact]
    public void TestPositionReadBytes() {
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

    [Fact]
    public void TestPositionPeek() {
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

    [Fact]
    public void TestPositionUnreadBytes() {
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

    [Fact]
    public void TestView() {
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

    [Fact]
    public void TestBufferSwitch() {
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

    [Fact]
    public void TestRewindException() {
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

    [Fact]
    public void TestRewindAcrossBuffers() {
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

    [Fact]
    public void TestRewindAcrossBuffers2() {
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

    [Fact]
    public void TestAccessClosed() {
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

    [Fact]
    public void TestClosedStreamMethods() {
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

    [Fact]
    public void TestReadBytesParameterValidation() {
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

    [Fact]
    public void TestReadFully() {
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

    [Fact]
    public void TestReadFullyEOF() {
        var inputValues = new byte[] { (byte)0, (byte)1, (byte)2 };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            JavaAssertions.Throws<EndOfStreamException>(
                () => rar.ReadFully(new byte[10], 0, 10),
                "readFully() should throw EOFException when stream ends before length bytes"
            );
        }
    }

    [Fact]
    public void TestSkipPastEOF() {
        var inputValues = new byte[] { (byte)0, (byte)1, (byte)2, (byte)3, (byte)4 };
        var bais = JavaCompat.NewMemoryStream(inputValues);
        using (var rar = new NonSeekableRandomAccessReadInputStream(bais)) {
            rar.Skip(100);
            JavaAssertions.Equal((long)5, rar.Position, null);
            JavaAssertions.True(rar.IsEOF, null);
        }
    }

    [Fact]
    public void TestAvailable() {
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

    [Fact]
    public void TestLengthAfterFullConsumption() {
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

    [Fact]
    public void TestPDFBOX5158() {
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

    [Fact]
    public void TestPDFBOX5161() {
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
}
