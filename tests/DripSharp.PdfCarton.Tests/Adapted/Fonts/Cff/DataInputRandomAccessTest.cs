// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class DataInputRandomAccessTest {
    [Fact]
    public void TestReadBytes() {
        var data = new byte[] {
            (byte)0,
            (byte)0xFF,
            (byte)2,
            (byte)0xFD,
            (byte)4,
            (byte)0xFB,
            (byte)6,
            (byte)0xF9,
            (byte)8,
            (byte)0xF7,
        };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Throws<IOException>(() => dataInput.ReadBytes(20), null);
        JavaAssertions.Equal(new byte[] { (byte)0 }, dataInput.ReadBytes(1), null);
        JavaAssertions.Equal(
            new byte[] { (byte)0xFF, (byte)2, (byte)0xFD },
            dataInput.ReadBytes(3),
            null
        );
        dataInput.Position = 6;
        JavaAssertions.Equal(
            new byte[] { (byte)6, (byte)0xF9, (byte)8 },
            dataInput.ReadBytes(3),
            null
        );
        JavaAssertions.Throws<IOException>(() => dataInput.ReadBytes(-1), null);
        JavaAssertions.Throws<IOException>(() => dataInput.ReadBytes(5), null);
    }

    [Fact]
    public void TestReadByte() {
        var data = new byte[] {
            (byte)0,
            (byte)0xFF,
            (byte)2,
            (byte)0xFD,
            (byte)4,
            (byte)0xFB,
            (byte)6,
            (byte)0xF9,
            (byte)8,
            (byte)0xF7,
        };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal(0, (int)(sbyte)dataInput.ReadByte(), null);
        JavaAssertions.Equal(-1, (int)(sbyte)dataInput.ReadByte(), null);
        dataInput.Position = 6;
        JavaAssertions.Equal(6, (int)(sbyte)dataInput.ReadByte(), null);
        JavaAssertions.Equal(-7, (int)(sbyte)dataInput.ReadByte(), null);
        dataInput.Position = dataInput.Length - 1;
        JavaAssertions.Equal(-9, (int)(sbyte)dataInput.ReadByte(), null);
        JavaAssertions.Throws<IOException>(() => { dataInput.ReadByte(); }, null);
    }

    [Fact]
    public void TestReadUnsignedByte() {
        var data = new byte[] {
            (byte)0,
            (byte)0xFF,
            (byte)2,
            (byte)0xFD,
            (byte)4,
            (byte)0xFB,
            (byte)6,
            (byte)0xF9,
            (byte)8,
            (byte)0xF7,
        };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal(0, dataInput.ReadUnsignedByte(), null);
        JavaAssertions.Equal(255, dataInput.ReadUnsignedByte(), null);
        dataInput.Position = 6;
        JavaAssertions.Equal(6, dataInput.ReadUnsignedByte(), null);
        JavaAssertions.Equal(249, dataInput.ReadUnsignedByte(), null);
        dataInput.Position = dataInput.Length - 1;
        JavaAssertions.Equal(247, dataInput.ReadUnsignedByte(), null);
        JavaAssertions.Throws<IOException>(() => { dataInput.ReadUnsignedByte(); }, null);
    }

    [Fact]
    public void TestBasics() {
        var data = new byte[] {
            (byte)0,
            (byte)0xFF,
            (byte)2,
            (byte)0xFD,
            (byte)4,
            (byte)0xFB,
            (byte)6,
            (byte)0xF9,
            (byte)8,
            (byte)0xF7,
        };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal(10, dataInput.Length, null);
        JavaAssertions.True(dataInput.HasRemaining, null);
        JavaAssertions.Throws<IOException>(() => dataInput.Position = -1, null);
        var length = dataInput.Length;
        JavaAssertions.Throws<IOException>(() => dataInput.Position = length, null);
    }

    [Fact]
    public void TestPeek() {
        var data = new byte[] {
            (byte)0,
            (byte)0xFF,
            (byte)2,
            (byte)0xFD,
            (byte)4,
            (byte)0xFB,
            (byte)6,
            (byte)0xF9,
            (byte)8,
            (byte)0xF7,
        };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal(0, dataInput.PeekUnsignedByte(0), null);
        JavaAssertions.Equal(251, dataInput.PeekUnsignedByte(5), null);
        JavaAssertions.Throws<IOException>(() => dataInput.PeekUnsignedByte(-1), null);
        var length = dataInput.Length;
        JavaAssertions.Throws<IOException>(() => dataInput.PeekUnsignedByte(length), null);
    }

    [Fact]
    public void TestReadShort() {
        var data = new byte[] { (byte)0, (byte)15, (byte)0xAA, (byte)0, (byte)0xFE, (byte)0xFF };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal((short)15, dataInput.ReadShort(), null);
        JavaAssertions.Equal(unchecked((short)43520), dataInput.ReadShort(), null);
        JavaAssertions.Equal(unchecked((short)65279), dataInput.ReadShort(), null);
        JavaAssertions.Throws<IOException>(() => { dataInput.ReadShort(); }, null);
    }

    [Fact]
    public void TestReadUnsignedShort() {
        var data = new byte[] { (byte)0, (byte)15, (byte)0xAA, (byte)0, (byte)0xFE, (byte)0xFF };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal(15, dataInput.ReadUnsignedShort(), null);
        JavaAssertions.Equal(43520, dataInput.ReadUnsignedShort(), null);
        JavaAssertions.Equal(65279, dataInput.ReadUnsignedShort(), null);
        JavaAssertions.Throws<IOException>(() => { dataInput.ReadUnsignedShort(); }, null);
        var data2 = new byte[] { (byte)0 };
        IDataInput dataInput2 = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data2));
        JavaAssertions.Throws<IOException>(() => { dataInput2.ReadUnsignedShort(); }, null);
    }

    [Fact]
    public void TestReadInt() {
        var data = new byte[] {
            (byte)0,
            (byte)15,
            (byte)0xAA,
            (byte)0,
            (byte)0xFE,
            (byte)0xFF,
            (byte)48,
            (byte)80,
        };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal(1026560, dataInput.ReadInt(), null);
        JavaAssertions.Equal(-16830384, dataInput.ReadInt(), null);
        JavaAssertions.Throws<IOException>(() => { dataInput.ReadInt(); }, null);
        var data2 = new byte[] { (byte)0, (byte)15, (byte)0xAA };
        IDataInput dataInput2 = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data2));
        JavaAssertions.Throws<IOException>(() => { dataInput2.ReadInt(); }, null);
    }
}
