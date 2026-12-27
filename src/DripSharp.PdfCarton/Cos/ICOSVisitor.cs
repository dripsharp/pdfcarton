// Mechanically translated from: org/apache/pdfbox/cos/ICOSVisitor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Cos;

public interface ICOSVisitor {
    public void VisitFromArray(COSArray obj);

    public void VisitFromBoolean(COSBoolean obj);

    public void VisitFromDictionary(COSDictionary obj);

    public void VisitFromDocument(COSDocument obj);

    public void VisitFromFloat(COSFloat obj);

    public void VisitFromInt(COSInteger obj);

    public void VisitFromName(COSName obj);

    public void VisitFromNull(COSNull obj);

    public void VisitFromStream(COSStream obj);

    public void VisitFromString(COSString obj);

    public void VisitFromObject(COSObject obj);
}
