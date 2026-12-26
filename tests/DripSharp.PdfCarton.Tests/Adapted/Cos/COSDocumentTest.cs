// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class COSDocumentTest {
    internal virtual void TestPDFBox6132() {
        var document = new COSDocument();
        IDictionary<COSObjectKey, long> xrefTable = JavaCompat.NewJavaDictionary<COSObjectKey, long>();
        xrefTable[null] = 10L;
        document.AddXRefTable(xrefTable);
        JavaAssertions.Equal(Array.Empty<object>(), document.GetObjectsByType(COSName.T), null);
        JavaAssertions.Null(document.GetLinearizedDictionary(), null);
    }

    [Xunit.Fact]
    public void __Upstream_1724633989_28668cdca7cc80f9() {
        try {
            TestPDFBox6132();
        } finally { }
    }
}
