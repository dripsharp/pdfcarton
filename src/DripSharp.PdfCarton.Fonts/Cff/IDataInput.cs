// Mechanically translated from: org/apache/fontbox/cff/DataInput.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Cff;

public interface IDataInput {
    public bool HasRemaining { get; }

    public int Position { get; set; }

    public byte ReadByte();

    public int ReadUnsignedByte();

    public int PeekUnsignedByte(int offset);

    public short ReadShort();

    public int ReadUnsignedShort();

    public int ReadInt();

    public byte[] ReadBytes(int length);

    public int Length { get; }

    public int ReadOffset(int offSize);
}
