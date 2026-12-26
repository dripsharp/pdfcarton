// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadWriteBufferTest {
    const int NUM_ITERATIONS = 3;

    internal virtual void TestClose() {
        IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer();
        randomAccessReadWrite.Write(new byte[] { (byte)1, (byte)2, (byte)3, (byte)4 });
        JavaAssertions.False(randomAccessReadWrite.IsClosed, null);
        randomAccessReadWrite.Dispose();
        JavaAssertions.True(randomAccessReadWrite.IsClosed, null);
    }

    internal virtual void TestClear() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer(4)) {
            randomAccessReadWrite.Write(new byte[] {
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
            });
            JavaAssertions.Equal((long)10, randomAccessReadWrite.Length, null);
            JavaAssertions.Equal((long)10, randomAccessReadWrite.Position, null);
            randomAccessReadWrite.Clear();
            JavaAssertions.False(randomAccessReadWrite.IsClosed, null);
            JavaAssertions.Equal((long)0, randomAccessReadWrite.Length, null);
            JavaAssertions.Equal((long)0, randomAccessReadWrite.Position, null);
        }
    }

    internal virtual void TestLengthWriteByte() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer()) {
            JavaAssertions.Equal((long)0, randomAccessReadWrite.Length, null);
            randomAccessReadWrite.Write(1);
            randomAccessReadWrite.Write(2);
            randomAccessReadWrite.Write(3);
            JavaAssertions.Equal((long)3, randomAccessReadWrite.Length, null);
        }
    }

    internal virtual void TestLengthWriteBytes() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer()) {
            JavaAssertions.Equal((long)0, randomAccessReadWrite.Length, null);
            randomAccessReadWrite.Write(new byte[] {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4,
                (byte)5,
                (byte)6,
                (byte)7,
            });
            JavaAssertions.Equal((long)7, randomAccessReadWrite.Length, null);
            randomAccessReadWrite.Write(new byte[] { (byte)8, (byte)9, (byte)10, (byte)11 });
            JavaAssertions.Equal((long)11, randomAccessReadWrite.Length, null);
        }
    }

    internal virtual void TestPaging() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer(5)) {
            JavaAssertions.Equal((long)0, randomAccessReadWrite.Length, null);
            randomAccessReadWrite.Write(new byte[] {
                (byte)1,
                (byte)2,
                (byte)3,
                (byte)4,
                (byte)5,
                (byte)6,
                (byte)7,
            });
            JavaAssertions.Equal((long)7, randomAccessReadWrite.Length, null);
            randomAccessReadWrite.Write(new byte[] { (byte)8, (byte)9, (byte)10, (byte)11 });
            JavaAssertions.Equal((long)11, randomAccessReadWrite.Length, null);
        }
    }

    internal virtual void TestRandomAccessRead() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer()) {
            randomAccessReadWrite.Write(new byte[] {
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
                (byte)11,
            });
            JavaAssertions.Equal((long)11, randomAccessReadWrite.Length, null);
            randomAccessReadWrite.Seek(0);
            JavaAssertions.Equal((long)11, randomAccessReadWrite.Length, null);
            var bytesRead = new byte[11];
            JavaAssertions.Equal(
                11,
                ((IRandomAccessRead)randomAccessReadWrite).Read(bytesRead),
                null
            );
            JavaAssertions.Equal(1, (int)(sbyte)bytesRead[0], null);
            JavaAssertions.Equal(7, (int)(sbyte)bytesRead[6], null);
            JavaAssertions.Equal(8, (int)(sbyte)bytesRead[7], null);
            JavaAssertions.Equal(11, (int)(sbyte)bytesRead[10], null);
        }
    }

    internal virtual void TestEOFBugInSeek() {
        using (IRandomAccess randomAccessRwedWrite = new RandomAccessReadWriteBuffer()) {
            var bytes = new byte[RandomAccessReadBuffer.DefaultChunkSize4kb];
            for (int i = 0; i < NUM_ITERATIONS; i++) {
                var p0 = randomAccessRwedWrite.Position;
                randomAccessRwedWrite.Write(bytes);
                var p1 = randomAccessRwedWrite.Position;
                JavaAssertions.Equal(
                    (long)RandomAccessReadBuffer.DefaultChunkSize4kb,
                    p1 - p0,
                    null
                );
                randomAccessRwedWrite.Write(bytes);
                var p2 = randomAccessRwedWrite.Position;
                JavaAssertions.Equal(
                    (long)RandomAccessReadBuffer.DefaultChunkSize4kb,
                    p2 - p1,
                    null
                );
                randomAccessRwedWrite.Seek(0);
                randomAccessRwedWrite.Seek(i * 2 * RandomAccessReadBuffer.DefaultChunkSize4kb);
            }
        }
    }

    internal virtual void TestBufferLength() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer()) {
            var bytes = new byte[RandomAccessReadBuffer.DefaultChunkSize4kb];
            randomAccessReadWrite.Write(bytes);
            JavaAssertions.Equal(
                (long)RandomAccessReadBuffer.DefaultChunkSize4kb,
                randomAccessReadWrite.Length,
                null
            );
        }
    }

    internal virtual void TestBufferSeek() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer()) {
            var bytes = new byte[RandomAccessReadBuffer.DefaultChunkSize4kb];
            randomAccessReadWrite.Write(bytes);
            JavaAssertions.Throws<IOException>(() => randomAccessReadWrite.Seek(-1), null);
        }
    }

    internal virtual void TestBufferEOF() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer()) {
            var bytes = new byte[RandomAccessReadBuffer.DefaultChunkSize4kb];
            randomAccessReadWrite.Write(bytes);
            randomAccessReadWrite.Seek(0);
            JavaAssertions.False(randomAccessReadWrite.IsEOF, null);
            randomAccessReadWrite.Seek(RandomAccessReadBuffer.DefaultChunkSize4kb);
            JavaAssertions.True(randomAccessReadWrite.IsEOF, null);
        }
    }

    internal virtual void TestAlreadyClose() {
        using (IRandomAccess randomAccessReadWrite = new RandomAccessReadWriteBuffer()) {
            var bytes = new byte[RandomAccessReadBuffer.DefaultChunkSize4kb];
            randomAccessReadWrite.Write(bytes);
            randomAccessReadWrite.Dispose();
            JavaAssertions.Throws<IOException>(() => randomAccessReadWrite.Seek(0), null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_2559771186_da842f384b1a4d7a() {
        try {
            TestAlreadyClose();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2878664746_d480391b2c873558() {
        try {
            TestBufferEOF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0911464696_ed55b5e9aa5e0ba9() {
        try {
            TestBufferLength();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3339700490_4cac0c9f45ce9c37() {
        try {
            TestBufferSeek();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0941264091_f95b617b31b20a0e() {
        try {
            TestClear();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0941274246_8d404e4487336801() {
        try {
            TestClose();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0069909735_5b6dfd1ffea2c74d() {
        try {
            TestEOFBugInSeek();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3902958159_c2d8d0741964c8ac() {
        try {
            TestLengthWriteByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0732618756_6c6270a4d8f0cb06() {
        try {
            TestLengthWriteBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3771470526_a15fe758e51f2f07() {
        try {
            TestPaging();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3884728047_1e54b5ba13f58c72() {
        try {
            TestRandomAccessRead();
        } finally { }
    }
}
