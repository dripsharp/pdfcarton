// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDPanoseClassification.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Font;

public class PDPanoseClassification {
    public const int Length = 10;

    readonly byte[] bytes = null;

    public PDPanoseClassification(byte[] bytes) {
        this.bytes = bytes;
    }

    public virtual int FamilyKind => (sbyte)this.bytes[0];

    public virtual int SerifStyle => (sbyte)this.bytes[1];

    public virtual int Weight => (sbyte)this.bytes[2];

    public virtual int Proportion => (sbyte)this.bytes[3];

    public virtual int Contrast => (sbyte)this.bytes[4];

    public virtual int StrokeVariation => (sbyte)this.bytes[5];

    public virtual int ArmStyle => (sbyte)this.bytes[6];

    public virtual int Letterform => (sbyte)this.bytes[7];

    public virtual int Midline => (sbyte)this.bytes[8];

    public virtual int XHeight => (sbyte)this.bytes[9];

    public virtual byte[] GetBytes() {
        return this.bytes;
    }

    public override string ToString() {
        return $"{{ FamilyKind = {FamilyKind}, SerifStyle = {SerifStyle}, Weight = {Weight}, Proportion = {Proportion}, Contrast = {Contrast}, StrokeVariation = {StrokeVariation}, ArmStyle = {ArmStyle}, Letterform = {Letterform}, Midline = {Midline}, XHeight = {XHeight}}}";
    }
}
