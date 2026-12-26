// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.IO;

public class SequenceRandomAccessReadTest {
    internal virtual void TestCreateAndRead() {
        string input1 = "This is a test string number 1";
        var randomAccessReadBuffer1 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input1, Encoding.UTF8));
        string input2 = "This is a test string number 2";
        var randomAccessReadBuffer2 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input2, Encoding.UTF8));
        var inputList =
            JavaCompat.AsList<IRandomAccessRead>(randomAccessReadBuffer1, randomAccessReadBuffer2);
        using (var sequenceRandomAccessRead = new SequenceRandomAccessRead(inputList)) {
            JavaAssertions.Throws<NotSupportedException>(
                () => sequenceRandomAccessRead.CreateView(0, 10),
                null
            );
            var overallLength = input1.Length + input2.Length;
            JavaAssertions.Equal((long)overallLength, sequenceRandomAccessRead.Length, null);
            var bytesRead = new byte[overallLength];
            JavaAssertions.Equal(
                overallLength,
                ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead),
                null
            );
            JavaAssertions.Equal(
                $"{input1}{input2}",
                JavaCompat.NewString(bytesRead, Encoding.UTF8),
                null
            );
        }
        JavaAssertions.Throws<ArgumentException>(
            () => new SequenceRandomAccessRead((IList<IRandomAccessRead>)null),
            null
        );
        IList<IRandomAccessRead> emptyList = Array.Empty<IRandomAccessRead>();
        JavaAssertions.Throws<ArgumentException>(
            () => new SequenceRandomAccessRead(emptyList),
            null
        );
        JavaAssertions.Throws<ArgumentException>(
            () => new SequenceRandomAccessRead(inputList),
            null
        );
    }

    internal virtual void TestSeekPeekAndRewind() {
        string input1 = "01234567890123456789";
        var randomAccessReadBuffer1 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input1, Encoding.UTF8));
        string input2 = "abcdefghijklmnopqrst";
        var randomAccessReadBuffer2 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input2, Encoding.UTF8));
        var inputList =
            JavaCompat.AsList<IRandomAccessRead>(randomAccessReadBuffer1, randomAccessReadBuffer2);
        using (var sequenceRandomAccessRead = new SequenceRandomAccessRead(inputList)) {
            sequenceRandomAccessRead.Seek(4);
            JavaAssertions.Equal((long)4, sequenceRandomAccessRead.Position, null);
            JavaAssertions.Equal((int)'4', sequenceRandomAccessRead.Read(), null);
            JavaAssertions.Equal((long)5, sequenceRandomAccessRead.Position, null);
            ((IRandomAccessRead)sequenceRandomAccessRead).Rewind(1);
            JavaAssertions.Equal((long)4, sequenceRandomAccessRead.Position, null);
            JavaAssertions.Equal((int)'4', sequenceRandomAccessRead.Read(), null);
            JavaAssertions.Equal(
                (int)'5',
                ((IRandomAccessRead)sequenceRandomAccessRead).Peek(),
                null
            );
            JavaAssertions.Equal((long)5, sequenceRandomAccessRead.Position, null);
            JavaAssertions.Equal((int)'5', sequenceRandomAccessRead.Read(), null);
            JavaAssertions.Equal((long)6, sequenceRandomAccessRead.Position, null);
            sequenceRandomAccessRead.Seek(24);
            JavaAssertions.Equal((long)24, sequenceRandomAccessRead.Position, null);
            JavaAssertions.Equal((int)'e', sequenceRandomAccessRead.Read(), null);
            ((IRandomAccessRead)sequenceRandomAccessRead).Rewind(1);
            JavaAssertions.Equal((int)'e', sequenceRandomAccessRead.Read(), null);
            JavaAssertions.Equal(
                (int)'f',
                ((IRandomAccessRead)sequenceRandomAccessRead).Peek(),
                null
            );
            JavaAssertions.Equal((int)'f', sequenceRandomAccessRead.Read(), null);
            JavaAssertions.Throws<IOException>(() => sequenceRandomAccessRead.Seek(-1), null);
        }
    }

    internal virtual void TestBorderCases() {
        string input1 = "01234567890123456789";
        var randomAccessReadBuffer1 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input1, Encoding.UTF8));
        string input2 = "abcdefghijklmnopqrst";
        var randomAccessReadBuffer2 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input2, Encoding.UTF8));
        var inputList =
            JavaCompat.AsList<IRandomAccessRead>(randomAccessReadBuffer1, randomAccessReadBuffer2);
        using (var sequenceRandomAccessRead = new SequenceRandomAccessRead(inputList)) {
            sequenceRandomAccessRead.Seek(19);
            JavaAssertions.Equal((int)'9', sequenceRandomAccessRead.Read(), null);
            ((IRandomAccessRead)sequenceRandomAccessRead).Rewind(1);
            JavaAssertions.Equal((int)'9', sequenceRandomAccessRead.Read(), null);
            JavaAssertions.Equal(
                (int)'a',
                ((IRandomAccessRead)sequenceRandomAccessRead).Peek(),
                null
            );
            JavaAssertions.Equal((int)'a', sequenceRandomAccessRead.Read(), null);
            sequenceRandomAccessRead.Seek(17);
            var bytesRead = new byte[6];
            JavaAssertions.Equal(
                6,
                ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead),
                null
            );
            JavaAssertions.Equal("789abc", JavaCompat.NewString(bytesRead, Encoding.UTF8), null);
            JavaAssertions.Equal((long)23, sequenceRandomAccessRead.Position, null);
            ((IRandomAccessRead)sequenceRandomAccessRead).Rewind(6);
            JavaAssertions.Equal((long)17, sequenceRandomAccessRead.Position, null);
            bytesRead = new byte[6];
            JavaAssertions.Equal(
                6,
                ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead),
                null
            );
            JavaAssertions.Equal("789abc", JavaCompat.NewString(bytesRead, Encoding.UTF8), null);
            sequenceRandomAccessRead.Seek(0);
            bytesRead = new byte[6];
            JavaAssertions.Equal(
                6,
                ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead),
                null
            );
            JavaAssertions.Equal("012345", JavaCompat.NewString(bytesRead, Encoding.UTF8), null);
        }
    }

    internal virtual void TestEOF() {
        string input1 = "01234567890123456789";
        var randomAccessReadBuffer1 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input1, Encoding.UTF8));
        string input2 = "abcdefghijklmnopqrst";
        var randomAccessReadBuffer2 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input2, Encoding.UTF8));
        var inputList =
            JavaCompat.AsList<IRandomAccessRead>(randomAccessReadBuffer1, randomAccessReadBuffer2);
        var sequenceRandomAccessRead = new SequenceRandomAccessRead(inputList);
        var overallLength = input1.Length + input2.Length;
        sequenceRandomAccessRead.Seek(overallLength - 1);
        JavaAssertions.False(sequenceRandomAccessRead.IsEOF, null);
        JavaAssertions.Equal((int)'t', ((IRandomAccessRead)sequenceRandomAccessRead).Peek(), null);
        JavaAssertions.False(sequenceRandomAccessRead.IsEOF, null);
        JavaAssertions.Equal((int)'t', sequenceRandomAccessRead.Read(), null);
        JavaAssertions.True(sequenceRandomAccessRead.IsEOF, null);
        JavaAssertions.Equal(-1, sequenceRandomAccessRead.Read(), null);
        JavaAssertions.Equal(-1, sequenceRandomAccessRead.Read(new byte[1], 0, 1), null);
        ((IRandomAccessRead)sequenceRandomAccessRead).Rewind(5);
        JavaAssertions.False(sequenceRandomAccessRead.IsEOF, null);
        var bytesRead = new byte[5];
        JavaAssertions.Equal(5, ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead), null);
        JavaAssertions.Equal("pqrst", JavaCompat.NewString(bytesRead, Encoding.UTF8), null);
        JavaAssertions.True(sequenceRandomAccessRead.IsEOF, null);
        sequenceRandomAccessRead.Seek(overallLength + 10);
        JavaAssertions.True(sequenceRandomAccessRead.IsEOF, null);
        JavaAssertions.Equal((long)overallLength, sequenceRandomAccessRead.Position, null);
        JavaAssertions.False(sequenceRandomAccessRead.IsClosed, null);
        sequenceRandomAccessRead.Dispose();
        JavaAssertions.True(sequenceRandomAccessRead.IsClosed, null);
        sequenceRandomAccessRead.Dispose();
        JavaAssertions.Throws<IOException>(
            () => { sequenceRandomAccessRead.Read(); },
            "checkClosed should have thrown an IOException"
        );
    }

    internal virtual void TestEmptyStream() {
        string input1 = "01234567890123456789";
        var randomAccessReadBuffer1 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input1, Encoding.UTF8));
        string input2 = "abcdefghijklmnopqrst";
        var randomAccessReadBuffer2 =
            new RandomAccessReadBuffer(JavaCompat.StringGetBytes(input2, Encoding.UTF8));
        var emptyBuffer = new RandomAccessReadBuffer(JavaCompat.StringGetBytes("", Encoding.UTF8));
        var inputList = JavaCompat.AsList<IRandomAccessRead>(
            randomAccessReadBuffer1,
            emptyBuffer,
            randomAccessReadBuffer2
        );
        using (var sequenceRandomAccessRead = new SequenceRandomAccessRead(inputList)) {
            JavaAssertions.Equal(
                sequenceRandomAccessRead.Length,
                (long)(input1.Length + input2.Length),
                null
            );
            var bytesRead = new byte[10];
            sequenceRandomAccessRead.Seek(15);
            JavaAssertions.Equal(
                10,
                ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead),
                null
            );
            JavaAssertions.Equal(
                "56789abcde",
                JavaCompat.NewString(bytesRead, Encoding.UTF8),
                null
            );
            ((IRandomAccessRead)sequenceRandomAccessRead).Rewind(15);
            bytesRead = new byte[5];
            JavaAssertions.Equal(
                5,
                ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead),
                null
            );
            JavaAssertions.Equal("01234", JavaCompat.NewString(bytesRead, Encoding.UTF8), null);
            bytesRead = new byte[5];
            sequenceRandomAccessRead.Seek(38);
            JavaAssertions.Equal(
                2,
                ((IRandomAccessRead)sequenceRandomAccessRead).Read(bytesRead),
                null
            );
            JavaAssertions.Equal("st", JavaCompat.NewString(bytesRead, 0, 2, Encoding.UTF8), null);
            sequenceRandomAccessRead.Seek(40);
            JavaAssertions.True(sequenceRandomAccessRead.IsEOF, null);
        }
    }

    internal virtual void TestPDFBox5981() {
        var r1 = new RandomAccessReadBuffer(new byte[2448]);
        var r2 = new RandomAccessReadBuffer(new byte[2412]);
        var r3 = new RandomAccessReadBuffer(new byte[2417]);
        var r4 = new RandomAccessReadBuffer(new byte[2433]);
        var r5 = new RandomAccessReadBuffer(new byte[2432]);
        var r6 = new RandomAccessReadBuffer(new byte[2416]);
        var r7 = new RandomAccessReadBuffer(new byte[2417]);
        var r8 = new RandomAccessReadBuffer(new byte[2266]);
        IList<IRandomAccessRead> list = new List<IRandomAccessRead>();
        list.Add(r1);
        list.Add(r2);
        list.Add(r3);
        list.Add(r4);
        list.Add(r5);
        list.Add(r6);
        list.Add(r7);
        list.Add(r8);
        using (var srar = new SequenceRandomAccessRead(list))
        using (var rais = new RandomAccessInputStream(srar)) {
            var rc = rais.ReadBytes(new byte[0], 0, 0);
            JavaAssertions.Equal(0, rc, null);
            var result = IOUtils.ToByteArray(rais);
            JavaAssertions.Equal(19241, result.Length, null);
            JavaAssertions.Equal(srar.Length, (long)result.Length, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1213410917_9d7703f2632a7514() {
        try {
            TestBorderCases();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0779702239_ceb9ff07b59b9a98() {
        try {
            TestCreateAndRead();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2389655274_d5c528f64993e42a() {
        try {
            TestEOF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1674100507_3683de722d46a458() {
        try {
            TestEmptyStream();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1783382061_4d8087f66491d537() {
        try {
            TestSeekPeekAndRewind();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724612040_12b239978312ff80() {
        try {
            TestPDFBox5981();
        } finally { }
    }
}
