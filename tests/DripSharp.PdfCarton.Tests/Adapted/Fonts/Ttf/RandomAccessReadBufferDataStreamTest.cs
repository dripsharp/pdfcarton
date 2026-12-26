// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class RandomAccessReadBufferDataStreamTest {
    internal virtual void TestEOF() {
        var byteArray = new byte[10];
        var randomAccessReadBuffer = new RandomAccessReadBuffer(byteArray);
        using (var dataStream = new RandomAccessReadDataStream(randomAccessReadBuffer)) {
            var value = dataStream.Read();
            while (value > -1) {
                value = JavaCompat.UnboxObject<int>(
                    JavaAssertions.DoesNotThrow(() => dataStream.Read(), null)
                );
            }
        }
    }

    internal virtual void TestEOFUnsignedShort() {
        var byteArray = new byte[3];
        var randomAccessReadBuffer = new RandomAccessReadBuffer(byteArray);
        using (var dataStream = new RandomAccessReadDataStream(randomAccessReadBuffer)) {
            dataStream.ReadUnsignedShort();
            JavaAssertions.Throws<EndOfStreamException>(
                () => { dataStream.ReadUnsignedShort(); },
                null
            );
        }
    }

    internal virtual void TestEOFUnsignedInt() {
        var byteArray = new byte[5];
        var randomAccessReadBuffer = new RandomAccessReadBuffer(byteArray);
        using (var dataStream = new RandomAccessReadDataStream(randomAccessReadBuffer)) {
            dataStream.ReadUnsignedInt();
            JavaAssertions.Throws<EndOfStreamException>(
                () => { dataStream.ReadUnsignedInt(); },
                null
            );
        }
    }

    internal virtual void TestEOFUnsignedByte() {
        var byteArray = new byte[2];
        var randomAccessReadBuffer = new RandomAccessReadBuffer(byteArray);
        using (var dataStream = new RandomAccessReadDataStream(randomAccessReadBuffer)) {
            dataStream.ReadUnsignedByte();
            dataStream.ReadUnsignedByte();
            JavaAssertions.Throws<EndOfStreamException>(
                () => { dataStream.ReadUnsignedByte(); },
                null
            );
        }
    }

    internal virtual void TestDoubleClose() {
        IRandomAccessRead randomAccessRead = new RandomAccessReadBufferedFile(
            Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
        );
        var randomAccessReadDataStream = new RandomAccessReadDataStream(randomAccessRead);
        randomAccessReadDataStream.Dispose();
        JavaAssertions.DoesNotThrow(randomAccessReadDataStream.Dispose, null);
    }

    internal virtual void EnsureReadFinishes() {
        JavaPath path =
            JavaCompat.createTempFile("apache-pdfbox", Support.TestPath("fontbox", ".dat"));
        using (Stream outputStream = new BufferedStream(JavaCompat.NewOutputStream(path))) {
            string content = "1234567890";
            JavaCompat.OutputStreamWrite(
                outputStream,
                JavaCompat.StringGetBytes(content, JavaStandardCharsets.UTF8)
            );
            outputStream.Flush();
        }
        var readBuffer = new byte[2];
        IRandomAccessRead randomAccessRead = new RandomAccessReadBufferedFile(JavaCompat.NewJavaFile(path));

        using (var randomAccessReadDataStream = new RandomAccessReadDataStream(randomAccessRead)) {
            int amountRead;
            int totalAmountRead = 0;
            while ((amountRead = randomAccessReadDataStream.Read(readBuffer, 0, 2)) != -1) {
                totalAmountRead += amountRead;
            }
            JavaAssertions.Equal(10, totalAmountRead, null);
        }
        JavaCompat.DeleteIfExists(path);
    }

    internal virtual void TestReadBuffer() {
        JavaPath path =
            JavaCompat.createTempFile("apache-pdfbox", Support.TestPath("fontbox", ".dat"));
        using (Stream outputStream = new BufferedStream(JavaCompat.NewOutputStream(path))) {
            string content = "012345678A012345678B012345678C012345678D";
            JavaCompat.OutputStreamWrite(
                outputStream,
                JavaCompat.StringGetBytes(content, JavaStandardCharsets.UTF8)
            );
            outputStream.Flush();
        }
        IRandomAccessRead randomAccessRead = new RandomAccessReadBufferedFile(JavaCompat.NewJavaFile(path));
        var readBuffer = new byte[40];
        using (var randomAccessReadDataStream = new RandomAccessReadDataStream(randomAccessRead)) {
            int count = 4;
            var bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)4, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "0123",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
            count = 6;
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)10, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "45678A",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
            count = 10;
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)20, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "012345678B",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
            count = 10;
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)30, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "012345678C",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
            count = 10;
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)40, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "012345678D",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
            JavaAssertions.Equal(-1, randomAccessReadDataStream.Read(), null);
            randomAccessReadDataStream.Seek(0);
            randomAccessReadDataStream.Read(readBuffer, 0, 7);
            JavaAssertions.Equal((long)7, randomAccessReadDataStream.CurrentPosition, null);
            count = 16;
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)23, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "78A012345678B012",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, 99);
            JavaAssertions.Equal((long)40, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(17, bytesRead, null);
            JavaAssertions.Equal(
                "345678C012345678D",
                JavaCompat.NewString(readBuffer, 0, 17, Encoding.UTF8),
                null
            );
            JavaAssertions.Equal(-1, randomAccessReadDataStream.Read(), null);
            randomAccessReadDataStream.Seek(0);
            randomAccessReadDataStream.Read(readBuffer, 0, 7);
            JavaAssertions.Equal((long)7, randomAccessReadDataStream.CurrentPosition, null);
            count = 23;
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)30, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "78A012345678B012345678C",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
            randomAccessReadDataStream.Seek(0);
            randomAccessReadDataStream.Read(readBuffer, 0, 10);
            JavaAssertions.Equal((long)10, randomAccessReadDataStream.CurrentPosition, null);
            count = 23;
            bytesRead = randomAccessReadDataStream.Read(readBuffer, 0, count);
            JavaAssertions.Equal((long)33, randomAccessReadDataStream.CurrentPosition, null);
            JavaAssertions.Equal(count, bytesRead, null);
            JavaAssertions.Equal(
                "012345678B012345678C012",
                JavaCompat.NewString(readBuffer, 0, count, Encoding.UTF8),
                null
            );
        }
        JavaCompat.DeleteIfExists(path);
    }

    [Xunit.Fact]
    public void __Upstream_1446185877_199165a55921b3e2() {
        try {
            EnsureReadFinishes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4139147445_f40005b9d69344d3() {
        try {
            TestDoubleClose();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725001994_11c58d0a82f1ba4e() {
        try {
            TestEOF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0576943559_cdcadb0649e61e9e() {
        try {
            TestEOFUnsignedByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2928111440_536128569874f648() {
        try {
            TestEOFUnsignedInt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0720570269_534cbb6baace8b2a() {
        try {
            TestEOFUnsignedShort();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0447144872_061b5a01bc5c4e1c() {
        try {
            TestReadBuffer();
        } finally { }
    }
}
