// Mechanically translated from: org/apache/pdfbox/contentstream/PDContentStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;

namespace DripSharp.PdfCarton.ContentStream;

public interface IPDContentStream {
    public Stream GetContents();

    public IRandomAccessRead GetContentsForRandomAccess();

    public IRandomAccessRead GetContentsForStreamParsing();

    public PDResources Resources { get; }

    public PDRectangle BBox { get; }

    public Matrix Matrix { get; }
}
