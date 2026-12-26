// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfWriter;

public class COSWriterCompressionPoolTest {
    internal virtual void TestPDFBox6036() {
        for (int i = 1; i <= 222222; i *= 2) {
            using (var document = new PDDocument()) {
                var outline = new PDDocumentOutline();
                document.DocumentCatalog.DocumentOutline = outline;
                for (int j = 0; j < i; j++) {
                    outline.AddLast(new PDOutlineItem());
                }
                JavaAssertions.DoesNotThrow(
                    () => new COSWriterCompressionPool(
                        document,
                        CompressParameters.DefaultCompression
                    ),
                    null
                );
            }
        }
    }

    [Xunit.Fact]
    public void __Upstream_1724633032_663bbf64b3343b68() {
        try {
            TestPDFBox6036();
        } finally { }
    }
}
