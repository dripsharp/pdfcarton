// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadBufferTest {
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
        using (var randomAccessSource = new RandomAccessReadBuffer(bais)) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            ((IRandomAccessRead)randomAccessSource).Skip(5);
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
        var randomAccessSource = new RandomAccessReadBuffer(bais);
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
        var randomAccessSource = new RandomAccessReadBuffer(bais);
        randomAccessSource.Seek(3);
        JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
        JavaAssertions.Throws<IOException>(
            () => randomAccessSource.Seek(-1),
            "seek should have thrown an IOException"
        );
        JavaAssertions.False(randomAccessSource.IsEOF, null);
        randomAccessSource.Seek(20);
        JavaAssertions.True(randomAccessSource.IsEOF, null);
        JavaAssertions.Equal(-1, randomAccessSource.Read(), null);
        JavaAssertions.Equal(-1, randomAccessSource.Read(new byte[1], 0, 1), null);
        randomAccessSource.Dispose();
        JavaAssertions.Throws<IOException>(
            () => { randomAccessSource.Read(); },
            "checkClosed should have thrown an IOException"
        );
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
        using (var randomAccessSource = new RandomAccessReadBuffer(bais)) {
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
        using (var randomAccessSource = new RandomAccessReadBuffer(bais)) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            ((IRandomAccessRead)randomAccessSource).Skip(6);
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
        using (var randomAccessSource = new RandomAccessReadBuffer(bais)) {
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
            ((IRandomAccessRead)randomAccessSource).Rewind(readBytes.Length);
            JavaAssertions.Equal((long)2, randomAccessSource.Position, null);
            JavaAssertions.Equal(2, randomAccessSource.Read(), null);
            JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
            randomAccessSource.Read(readBytes, 2, 4);
            JavaAssertions.Equal((long)7, randomAccessSource.Position, null);
            ((IRandomAccessRead)randomAccessSource).Rewind(4);
            JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
        }
    }

    [Fact]
    public void TestEmptyBuffer() {
        using (var randomAccessSource =
            new RandomAccessReadBuffer(new JavaByteArrayOutputStream().ToArray())
        ) {
            JavaAssertions.Equal(-1, randomAccessSource.Read(), null);
            JavaAssertions.Equal(-1, ((IRandomAccessRead)randomAccessSource).Peek(), null);
            var readBytes = new byte[6];
            JavaAssertions.Equal(-1, ((IRandomAccessRead)randomAccessSource).Read(readBytes), null);
            randomAccessSource.Seek(0);
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Seek(6);
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            JavaAssertions.True(randomAccessSource.IsEOF, null);
            JavaAssertions.Throws<IOException>(
                () => ((IRandomAccessRead)randomAccessSource).Rewind(3),
                "seek should have thrown an IOException"
            );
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
        using (var randomAccessSource = new RandomAccessReadBuffer(bais))
        using (var view = randomAccessSource.CreateView(3, 5)) {
            JavaAssertions.Equal((long)0, view.Position, null);
            JavaAssertions.Equal(3, view.Read(), null);
            JavaAssertions.Equal(4, view.Read(), null);
            JavaAssertions.Equal(5, view.Read(), null);
            JavaAssertions.Equal((long)3, view.Position, null);
        }
    }

    [Fact]
    public void TestPDFBOX5111() {
        using (var @is = JavaCompat.OpenUrlStream(
            JavaCompat.NewUri(
                Support.TestPath(
                    "io",
                    "https://issues.apache.org/jira/secure/attachment/13017227/stringwidth.pdf"
                )
            )
        ))
        using (var randomAccessSource = new RandomAccessReadBuffer(@is)) {
            JavaAssertions.Equal((long)34060, randomAccessSource.Length, null);
        }
    }

    [Fact]
    public void TestPDFBOX5158() {
        JavaPath path = JavaCompat.createTempFile("len4096", Support.TestPath("io", ".pdf"));
        using (Stream os = JavaCompat.NewOutputStream(path)) {
            JavaCompat.OutputStreamWrite(os, new byte[4096]);
        }
        JavaAssertions.Equal((long)4096, JavaCompat.NewJavaFile(path).Length, null);
        using (var @is = JavaCompat.OpenInputStream(path))
        using (IRandomAccessRead rar = new RandomAccessReadBuffer(@is)) {
            JavaAssertions.Equal(0, rar.Read(), null);
        }
        JavaCompat.DeleteIfExists(path);
    }

    [Fact]
    public void TestPDFBOX5161() {
        using (IRandomAccessRead rar =
            new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(new byte[4099]))
        ) {
            var buf = new byte[4096];
            var bytesRead = rar.Read(buf);
            JavaAssertions.Equal(4096, bytesRead, null);
            bytesRead = rar.Read(buf, 0, 3);
            JavaAssertions.Equal(3, bytesRead, null);
        }
    }

    [Fact]
    public void TestPDFBOX5764() {
        int bufferSize = 4096;
        int limit = 2048;
        var buffer = JavaByteBuffer.wrap(new byte[bufferSize]);
        buffer.limit(limit);
        using (IRandomAccessRead rar = new RandomAccessReadBuffer(buffer)) {
            var buf = new byte[bufferSize];
            var bytesRead = rar.Read(buf);
            JavaAssertions.Equal(limit, bytesRead, null);
        }
    }
}
