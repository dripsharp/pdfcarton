// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadViewTest {
    internal virtual void TestPositionSkip() {
        var values = new byte[] {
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
            (byte)11,
            (byte)12,
            (byte)13,
            (byte)14,
            (byte)15,
            (byte)16,
            (byte)17,
            (byte)18,
            (byte)19,
            (byte)20,
        };
        using (var randomAccessSource = new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(values)))
        using (var randomAccessReadView = new RandomAccessReadView(randomAccessSource, 10, 20)) {
            JavaAssertions.Equal((long)0, randomAccessReadView.Position, null);
            JavaAssertions.Equal(10, ((IRandomAccessRead)randomAccessReadView).Peek(), null);
            ((IRandomAccessRead)randomAccessReadView).Skip(5);
            JavaAssertions.Equal((long)5, randomAccessReadView.Position, null);
            JavaAssertions.Equal(15, ((IRandomAccessRead)randomAccessReadView).Peek(), null);
        }
    }

    internal virtual void TestPositionRead() {
        var values = new byte[] {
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
            (byte)11,
            (byte)12,
            (byte)13,
            (byte)14,
            (byte)15,
            (byte)16,
            (byte)17,
            (byte)18,
            (byte)19,
            (byte)20,
        };
        using (var randomAccessSource = new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(values))) {
            var randomAccessReadView = new RandomAccessReadView(randomAccessSource, 10, 20);
            JavaAssertions.Equal((long)0, randomAccessReadView.Position, null);
            JavaAssertions.Equal(10, randomAccessReadView.Read(), null);
            JavaAssertions.Equal(11, randomAccessReadView.Read(), null);
            JavaAssertions.Equal(12, randomAccessReadView.Read(), null);
            JavaAssertions.Equal((long)3, randomAccessReadView.Position, null);
            JavaAssertions.False(randomAccessReadView.IsClosed, null);
            randomAccessReadView.Dispose();
            JavaAssertions.True(randomAccessReadView.IsClosed, null);
            randomAccessReadView.Dispose();
        }
    }

    internal virtual void TestSeekEOF() {
        var values = new byte[] {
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
            (byte)11,
            (byte)12,
            (byte)13,
            (byte)14,
            (byte)15,
            (byte)16,
            (byte)17,
            (byte)18,
            (byte)19,
            (byte)20,
        };
        RandomAccessReadView randomAccessReadView;
        using (var randomAccessSource = new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(values))) {
            randomAccessReadView = new RandomAccessReadView(randomAccessSource, 10, 20);
            randomAccessReadView.Seek(3);
            JavaAssertions.Equal((long)3, randomAccessReadView.Position, null);
            JavaAssertions.Throws<IOException>(
                () => randomAccessReadView.Seek(-1),
                "seek should have thrown an IOException"
            );
            JavaAssertions.False(randomAccessReadView.IsEOF, null);
            randomAccessReadView.Seek(20);
            JavaAssertions.True(randomAccessReadView.IsEOF, null);
            JavaAssertions.Equal(-1, randomAccessReadView.Read(), null);
            JavaAssertions.Equal(-1, randomAccessReadView.Read(new byte[1], 0, 1), null);
            randomAccessReadView.Dispose();
        }
        JavaAssertions.Throws<IOException>(
            () => { randomAccessReadView.Read(); },
            "checkClosed should have thrown an IOException"
        );
    }

    internal virtual void TestPositionReadBytes() {
        var values = new byte[] {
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
            (byte)11,
            (byte)12,
            (byte)13,
            (byte)14,
            (byte)15,
            (byte)16,
            (byte)17,
            (byte)18,
            (byte)19,
            (byte)20,
        };
        using (var randomAccessSource = new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(values)))
        using (var randomAccessReadView = new RandomAccessReadView(randomAccessSource, 10, 20)) {
            JavaAssertions.Equal((long)0, randomAccessReadView.Position, null);
            var buffer = new byte[4];
            ((IRandomAccessRead)randomAccessReadView).Read(buffer);
            JavaAssertions.Equal(10, (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal(13, (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal((long)4, randomAccessReadView.Position, null);
            randomAccessReadView.Read(buffer, 1, 2);
            JavaAssertions.Equal(10, (int)(sbyte)buffer[0], null);
            JavaAssertions.Equal(14, (int)(sbyte)buffer[1], null);
            JavaAssertions.Equal(15, (int)(sbyte)buffer[2], null);
            JavaAssertions.Equal(13, (int)(sbyte)buffer[3], null);
            JavaAssertions.Equal((long)6, randomAccessReadView.Position, null);
        }
    }

    internal virtual void TestPositionPeek() {
        var values = new byte[] {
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
            (byte)11,
            (byte)12,
            (byte)13,
            (byte)14,
            (byte)15,
            (byte)16,
            (byte)17,
            (byte)18,
            (byte)19,
            (byte)20,
        };
        using (var randomAccessSource = new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(values)))
        using (var randomAccessReadView = new RandomAccessReadView(randomAccessSource, 10, 20)) {
            JavaAssertions.Equal((long)0, randomAccessReadView.Position, null);
            ((IRandomAccessRead)randomAccessReadView).Skip(6);
            JavaAssertions.Equal((long)6, randomAccessReadView.Position, null);
            JavaAssertions.Equal(16, ((IRandomAccessRead)randomAccessReadView).Peek(), null);
            JavaAssertions.Equal((long)6, randomAccessReadView.Position, null);
        }
    }

    internal virtual void TestPositionUnreadBytes() {
        var values = new byte[] {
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
            (byte)11,
            (byte)12,
            (byte)13,
            (byte)14,
            (byte)15,
            (byte)16,
            (byte)17,
            (byte)18,
            (byte)19,
            (byte)20,
        };
        using (var randomAccessSource = new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(values)))
        using (var randomAccessReadView = new RandomAccessReadView(randomAccessSource, 10, 20)) {
            JavaAssertions.Equal((long)0, randomAccessReadView.Position, null);
            randomAccessReadView.Read();
            randomAccessReadView.Read();
            var readBytes = new byte[6];
            JavaAssertions.Equal(
                readBytes.Length,
                ((IRandomAccessRead)randomAccessReadView).Read(readBytes),
                null
            );
            JavaAssertions.Equal((long)8, randomAccessReadView.Position, null);
            randomAccessReadView.Rewind(readBytes.Length);
            JavaAssertions.Equal((long)2, randomAccessReadView.Position, null);
            JavaAssertions.Equal(12, randomAccessReadView.Read(), null);
            JavaAssertions.Equal((long)3, randomAccessReadView.Position, null);
            randomAccessReadView.Read(readBytes, 2, 4);
            JavaAssertions.Equal(12, (int)(sbyte)readBytes[0], null);
            JavaAssertions.Equal(13, (int)(sbyte)readBytes[2], null);
            JavaAssertions.Equal(16, (int)(sbyte)readBytes[5], null);
            JavaAssertions.Equal((long)7, randomAccessReadView.Position, null);
            randomAccessReadView.Rewind(4);
            JavaAssertions.Equal((long)3, randomAccessReadView.Position, null);
        }
    }

    internal virtual void TestCreateView() {
        var values = new byte[] {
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
            (byte)11,
            (byte)12,
            (byte)13,
            (byte)14,
            (byte)15,
            (byte)16,
            (byte)17,
            (byte)18,
            (byte)19,
            (byte)20,
        };
        using (var randomAccessSource = new RandomAccessReadBuffer(JavaCompat.NewMemoryStream(values)))
        using (var randomAccessReadView = new RandomAccessReadView(randomAccessSource, 10, 20)) {
            var ex = JavaAssertions.Throws<IOException>(
                () => randomAccessReadView.CreateView(0, 20),
                null
            );
            JavaAssertions.Equal(
                "org.apache.pdfbox.io.RandomAccessReadView.createView isn't supported.",
                ex.Message,
                null
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_2802746355_3e86a66c343c2423() {
        try {
            TestCreateView();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212513238_da7978eb92f5914b() {
        try {
            TestPositionPeek();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212572689_85fecde9cabfc554() {
        try {
            TestPositionRead();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0136067802_c02fb02f7ae521b2() {
        try {
            TestPositionReadBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3212608506_5597e7de1e8d0378() {
        try {
            TestPositionSkip();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1224508193_430e9802858a9b33() {
        try {
            TestPositionUnreadBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3726669426_0acccf37aac05166() {
        try {
            TestSeekEOF();
        } finally { }
    }
}
