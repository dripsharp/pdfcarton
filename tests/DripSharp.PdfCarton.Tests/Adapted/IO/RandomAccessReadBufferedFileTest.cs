// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadBufferedFileTest {
    [Fact]
    public void TestPositionSkip() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Skip(5);
            JavaAssertions.Equal((int)'5', randomAccessSource.Read(), null);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
        }
    }

    [Fact]
    public void TestPositionRead() {
        IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        );
        JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
        JavaAssertions.Equal((int)'0', randomAccessSource.Read(), null);
        JavaAssertions.Equal((int)'1', randomAccessSource.Read(), null);
        JavaAssertions.Equal((int)'2', randomAccessSource.Read(), null);
        JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
        JavaAssertions.False(randomAccessSource.IsClosed, null);
        randomAccessSource.Dispose();
        JavaAssertions.True(randomAccessSource.IsClosed, null);
    }

    [Fact]
    public void TestSeekEOF() {
        IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        );
        randomAccessSource.Seek(3);
        JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
        JavaAssertions.Throws<IOException>(
            () => randomAccessSource.Seek(-1),
            "seek should have thrown an IOException"
        );
        JavaAssertions.False(randomAccessSource.IsEOF, null);
        randomAccessSource.Seek(randomAccessSource.Length);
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
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            var buffer = new byte[4];
            randomAccessSource.Read(buffer);
            JavaAssertions.Equal((int)'0', (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal((int)'3', (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal((long)4, randomAccessSource.Position, null);
            randomAccessSource.Read(buffer, 1, 2);
            JavaAssertions.Equal((int)'0', (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal((int)'4', (int)(sbyte)buffer[1], null);
            JavaAssertions.Equal((int)'5', (int)(sbyte)buffer[2], null);
            JavaAssertions.Equal((int)'3', (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
        }
    }

    [Fact]
    public void TestPositionPeek() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Skip(6);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
            JavaAssertions.Equal((int)'6', randomAccessSource.Peek(), null);
            JavaAssertions.Equal((long)6, randomAccessSource.Position, null);
        }
    }

    [Fact]
    public void TestPathConstructor() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.PathOfUri(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            JavaAssertions.Equal((long)130, randomAccessSource.Length, null);
        }
    }

    [Fact]
    public void TestPositionUnreadBytes() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Read();
            randomAccessSource.Read();
            var readBytes = new byte[6];
            JavaAssertions.Equal(readBytes.Length, randomAccessSource.Read(readBytes), null);
            JavaAssertions.Equal((long)8, randomAccessSource.Position, null);
            randomAccessSource.Rewind(readBytes.Length);
            JavaAssertions.Equal((long)2, randomAccessSource.Position, null);
            JavaAssertions.Equal((int)'2', randomAccessSource.Read(), null);
            JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
            randomAccessSource.Read(readBytes, 2, 4);
            JavaAssertions.Equal((long)7, randomAccessSource.Position, null);
            randomAccessSource.Rewind(4);
            JavaAssertions.Equal((long)3, randomAccessSource.Position, null);
        }
    }

    [Fact]
    public void TestEmptyBuffer() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadEmptyFile.txt")
                )
            )
        )) {
            JavaAssertions.Equal(-1, randomAccessSource.Read(), null);
            JavaAssertions.Equal(-1, randomAccessSource.Peek(), null);
            var readBytes = new byte[6];
            JavaAssertions.Equal(-1, randomAccessSource.Read(readBytes), null);
            randomAccessSource.Seek(0);
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            randomAccessSource.Seek(6);
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            JavaAssertions.True(randomAccessSource.IsEOF, null);
            JavaAssertions.Throws<IOException>(
                () => randomAccessSource.Rewind(3),
                "seek should have thrown an IOException"
            );
        }
    }

    [Fact]
    public void TestView() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        ))
        using (var view = randomAccessSource.CreateView(3, 10)) {
            JavaAssertions.Equal((long)0, view.Position, null);
            JavaAssertions.Equal((int)'3', view.Read(), null);
            JavaAssertions.Equal((int)'4', view.Read(), null);
            JavaAssertions.Equal((int)'5', view.Read(), null);
            JavaAssertions.Equal((long)3, view.Position, null);
        }
    }

    [Fact]
    public void TestReadFully1() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            var b = new byte[10];
            randomAccessSource.Seek(1);
            randomAccessSource.ReadFully(b);
            var s = JavaCompat.NewString(b, JavaStandardCharsets.USASCII);
            JavaAssertions.Equal("1234567890", s, null);
        }
    }

    [Fact]
    public void TestReadFully2() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            var b = new byte[10];
            randomAccessSource.ReadFully(b, 2, 8);
            var s = JavaCompat.NewString(b, 2, 8, JavaStandardCharsets.USASCII);
            JavaAssertions.Equal("01234567", s, null);
            JavaAssertions.Equal(0, (int)(sbyte)b[0], null);
            JavaAssertions.Equal(0, (int)(sbyte)b[1], null);
        }
    }

    [Fact]
    public void TestReadFully3() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            var b = new byte[10];
            randomAccessSource.Seek(randomAccessSource.Length - b.Length);
            randomAccessSource.ReadFully(b);
            var s = JavaCompat.NewString(b, JavaStandardCharsets.USASCII);
            JavaAssertions.Equal("0123456789", s, null);
        }
    }

    [Fact]
    public void TestReadFullyEOF() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            var b = new byte[10];
            randomAccessSource.Seek(randomAccessSource.Length - b.Length + 1);
            JavaAssertions.Throws<EndOfStreamException>(
                () => randomAccessSource.ReadFully(b),
                null
            );
        }
    }

    [Fact]
    public void TestReadFullyExact() {
        JavaPath path = JavaCompat.PathOfUri(
            Support.ResourceUri(
                ((object)this).GetType(),
                Support.TestPath("io", "RandomAccessReadFile1.txt")
            )
        );
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(path)) {
            var length = (int)randomAccessSource.Length;
            var b = new byte[length];
            randomAccessSource.ReadFully(b);
            var allBytes = JavaCompat.ReadAllBytes(path);
            JavaAssertions.Equal(allBytes, b, null);
        }
    }

    [Fact]
    public void TestReadFullyAcrossBuffers() {
        int bufferLen;
        var file = Support.TestFile(
            Support.TestPath(
                "io",
                "src/test/java/org/apache/pdfbox/io/NonSeekableRandomAccessReadInputStreamTest.java"
            )
        );
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(file)) {
            var length = (int)randomAccessSource.Length;
            var b = new byte[length];
            bufferLen = randomAccessSource.Read(b);
            JavaAssertions.True(bufferLen * 2 < length, null);
        }
        byte[] expectedBytes;
        using (var @is = JavaCompat.OpenFileInput(file)) {
            var skipped = JavaCompat.InputStreamSkip(@is, bufferLen / 2);
            JavaAssertions.Equal(skipped, (long)(bufferLen / 2), null);
            expectedBytes = new byte[(bufferLen * 2)];
            var actualRead =
                JavaCompat.InputStreamRead(@is, expectedBytes, 1, expectedBytes.Length - 1);
            JavaAssertions.Equal(expectedBytes.Length - 1, actualRead, null);
        }

        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(file)) {
            randomAccessSource.Seek(bufferLen / 2);
            var b = new byte[(bufferLen * 2)];
            randomAccessSource.ReadFully(b, 1, b.Length - 1);
            JavaAssertions.Equal(expectedBytes, b, null);
        }
    }

    [Fact]
    public void TestReadFullyNothing() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadBufferedFile(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("io", "RandomAccessReadFile1.txt")
                )
            )
        )) {
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
            var b = new byte[0];
            randomAccessSource.ReadFully(b);
            JavaAssertions.Equal((long)0, randomAccessSource.Position, null);
        }
    }
}
