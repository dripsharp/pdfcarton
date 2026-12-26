// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadMemoryMappedFileTest {
    [Fact]
    public void TestPositionSkip() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
    public void TestPathConstructor() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
    public void TestPositionRead() {
        IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
        IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
    public void TestPositionUnreadBytes() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
    public void TestUnmapping() {
        JavaPath tempFile = JavaCompat.createTempFile("PDFBOX", "txt");
        using (TextWriter bufferedWriter = Support.NewBufferedWriter(tempFile, new object())) {
            bufferedWriter.Write("Apache PDFBox test");
        }

        using (IRandomAccessRead randomAccessSource =
            new RandomAccessReadMemoryMappedFile(JavaCompat.NewJavaFile(tempFile))
        ) {
            JavaAssertions.Equal(65, randomAccessSource.Read(), null);
        }
        JavaCompat.DeleteIfExists(tempFile);
    }

    [Fact]
    public void TestView() {
        using (IRandomAccessRead randomAccessSource = new RandomAccessReadMemoryMappedFile(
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
}
