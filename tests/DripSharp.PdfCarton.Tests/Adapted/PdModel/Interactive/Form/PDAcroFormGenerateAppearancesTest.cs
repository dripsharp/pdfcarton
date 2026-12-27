// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDAcroFormGenerateAppearancesTest {
    [Theory]
    [InlineData("https://issues.apache.org/jira/secure/attachment/13016941/REDHAT-1301016-0.pdf")]
    [InlineData("https://issues.apache.org/jira/secure/attachment/12908175/AML1.PDF")]
    [InlineData("https://issues.apache.org/jira/secure/attachment/13016992/PDFBOX-3891-5.pdf")]
    public void TestGetAcroForm(string sourceUrl) {
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            JavaAssertions.DoesNotThrow(
                () => catalog.AcroForm,
                "Getting the AcroForm shall not throw an exception"
            );
        }
    }
}
