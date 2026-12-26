// Mechanically translated from: org/apache/pdfbox/util/filetypedetector/FileType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util.FileTypes;

public sealed class FileType {
    [JavaEnumName("UNKNOWN")]
    [JavaEnumOrdinal(0)]
    public static readonly FileType Unknown = new FileType();

    [JavaEnumName("JPEG")]
    [JavaEnumOrdinal(1)]
    public static readonly FileType Jpeg = new FileType();

    [JavaEnumName("TIFF")]
    [JavaEnumOrdinal(2)]
    public static readonly FileType Tiff = new FileType();

    [JavaEnumName("PSD")]
    [JavaEnumOrdinal(3)]
    public static readonly FileType Psd = new FileType();

    [JavaEnumName("PNG")]
    [JavaEnumOrdinal(4)]
    public static readonly FileType Png = new FileType();

    [JavaEnumName("BMP")]
    [JavaEnumOrdinal(5)]
    public static readonly FileType Bmp = new FileType();

    [JavaEnumName("GIF")]
    [JavaEnumOrdinal(6)]
    public static readonly FileType Gif = new FileType();

    [JavaEnumName("ICO")]
    [JavaEnumOrdinal(7)]
    public static readonly FileType Ico = new FileType();

    [JavaEnumName("PCX")]
    [JavaEnumOrdinal(8)]
    public static readonly FileType Pcx = new FileType();

    [JavaEnumName("RIFF")]
    [JavaEnumOrdinal(9)]
    public static readonly FileType Riff = new FileType();

    [JavaEnumName("ARW")]
    [JavaEnumOrdinal(10)]
    public static readonly FileType Arw = new FileType();

    [JavaEnumName("CRW")]
    [JavaEnumOrdinal(11)]
    public static readonly FileType Crw = new FileType();

    [JavaEnumName("CR2")]
    [JavaEnumOrdinal(12)]
    public static readonly FileType Cr2 = new FileType();

    [JavaEnumName("NEF")]
    [JavaEnumOrdinal(13)]
    public static readonly FileType Nef = new FileType();

    [JavaEnumName("ORF")]
    [JavaEnumOrdinal(14)]
    public static readonly FileType Orf = new FileType();

    [JavaEnumName("RAF")]
    [JavaEnumOrdinal(15)]
    public static readonly FileType Raf = new FileType();

    [JavaEnumName("RW2")]
    [JavaEnumOrdinal(16)]
    public static readonly FileType Rw2 = new FileType();

    FileType() { }

    public static FileType[] Values() => JavaCompat.EnumValues<FileType>();

    public static FileType ValueOf(string name) => JavaCompat.EnumValueOf<FileType>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
