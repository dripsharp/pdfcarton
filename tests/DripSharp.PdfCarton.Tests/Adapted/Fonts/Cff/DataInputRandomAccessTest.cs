// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class DataInputRandomAccessTest {
    internal virtual void TestReadBytes() {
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

    internal virtual void TestReadByte() {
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

    internal virtual void TestReadUnsignedByte() {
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

    internal virtual void TestBasics() {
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

    internal virtual void TestPeek() {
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

    internal virtual void TestReadShort() {
        var data = new byte[] { (byte)0, (byte)15, (byte)0xAA, (byte)0, (byte)0xFE, (byte)0xFF };
        IDataInput dataInput = new DataInputRandomAccessRead(new RandomAccessReadBuffer(data));
        JavaAssertions.Equal((short)15, dataInput.ReadShort(), null);
        JavaAssertions.Equal(unchecked((short)43520), dataInput.ReadShort(), null);
        JavaAssertions.Equal(unchecked((short)65279), dataInput.ReadShort(), null);
        JavaAssertions.Throws<IOException>(() => { dataInput.ReadShort(); }, null);
    }

    internal virtual void TestReadUnsignedShort() {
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

    internal virtual void TestReadInt() {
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

    [Xunit.Fact]
    public void __Upstream_3371019575_ad07d5bae5704b2c() {
        try {
            TestBasics();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000575245_598a2a35af2811bc() {
        try {
            TestPeek();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1993763440_57e37a04605bad91() {
        try {
            TestReadByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1677124611_9e1377f0b301e92e() {
        try {
            TestReadBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2835267975_d1cd83cb0724141f() {
        try {
            TestReadInt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1692313620_a838d4992bcd1157() {
        try {
            TestReadShort();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0912382725_a007d087eba2526b() {
        try {
            TestReadUnsignedByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2529249823_b66f5212aa1bd588() {
        try {
            TestReadUnsignedShort();
        } finally { }
    }
}
