// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics;

public class PDLineDashPatternTest {
    internal virtual void TestGetCOSObject() {
        var ar = new COSArray();
        ar.Add(COSInteger.One);
        ar.Add(COSInteger.Two);
        var dash = new PDLineDashPattern(ar, 3);
        var dashBase = (COSArray)dash.COSObject;
        var dashArray = (COSArray)dashBase.GetObject(0);
        JavaAssertions.Equal(2, dashBase.Count, null);
        JavaAssertions.Equal(2, dashArray.Count, null);
        JavaAssertions.Equal(COSFloat.One, dashArray.Get(0), null);
        JavaAssertions.Equal(new COSFloat(2), dashArray.Get(1), null);
        JavaAssertions.Equal(COSInteger.Three, dashBase.Get(1), null);
        JavaCompat.@out.WriteLine(dash);
    }

    [Xunit.Fact]
    public void __Upstream_3571534498_b133dca356eec558() {
        try {
            TestGetCOSObject();
        } finally { }
    }
}
