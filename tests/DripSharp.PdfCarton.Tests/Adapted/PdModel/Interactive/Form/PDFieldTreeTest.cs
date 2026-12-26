// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDFieldTreeTest {
    [Fact]
    public void Test5044() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/13016994/PDFBOX-4131-0.pdf";
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = doc.DocumentCatalog;
            var acroForm = catalog.AcroForm;
            int count = 0;
            foreach (var field in acroForm.FieldTree) {
                ++count;
            }
            JavaAssertions.Equal(4, count, null);
        }
    }
}
