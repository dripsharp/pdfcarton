// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class COSDocumentTest {
    [Fact]
    public void TestPDFBox6132() {
        var document = new COSDocument();
        IDictionary<COSObjectKey, long> xrefTable = JavaCompat.NewJavaDictionary<COSObjectKey, long>();
        xrefTable[null] = 10L;
        document.AddXRefTable(xrefTable);
        JavaAssertions.Equal(Array.Empty<object>(), document.GetObjectsByType(COSName.T), null);
        JavaAssertions.Null(document.GetLinearizedDictionary(), null);
    }
}
