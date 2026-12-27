// Mechanically translated from: org/apache/fontbox/type1/Type1CharStringReader.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts.Cff;

namespace DripSharp.PdfCarton.Fonts.Type1;

public interface IType1CharStringReader {
    public Type1CharString GetType1CharString(string name);
}
