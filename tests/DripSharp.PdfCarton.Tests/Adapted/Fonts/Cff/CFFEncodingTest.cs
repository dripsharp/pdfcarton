// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CFFEncodingTest {
    internal virtual void TestCFFExpertEncoding() {
        var cffExpertEncoding = CFFExpertEncoding.Instance;
        JavaAssertions.Equal(".notdef", cffExpertEncoding.GetName(0), null);
        JavaAssertions.Equal("space", cffExpertEncoding.GetName(32), null);
        JavaAssertions.Equal("Psmall", cffExpertEncoding.GetName(112), null);
        JavaAssertions.Equal("Ucircumflexsmall", cffExpertEncoding.GetName(251), null);
        JavaAssertions.Equal(32, cffExpertEncoding.GetCode("space"), null);
        JavaAssertions.Equal(112, cffExpertEncoding.GetCode("Psmall"), null);
        JavaAssertions.Equal(251, cffExpertEncoding.GetCode("Ucircumflexsmall"), null);
    }

    internal virtual void TestCFFStandardEncoding() {
        var cffStandardEncoding = CFFStandardEncoding.Instance;
        JavaAssertions.Equal(".notdef", cffStandardEncoding.GetName(0), null);
        JavaAssertions.Equal("space", cffStandardEncoding.GetName(32), null);
        JavaAssertions.Equal("p", cffStandardEncoding.GetName(112), null);
        JavaAssertions.Equal("germandbls", cffStandardEncoding.GetName(251), null);
        JavaAssertions.Equal(32, cffStandardEncoding.GetCode("space"), null);
        JavaAssertions.Equal(112, cffStandardEncoding.GetCode("p"), null);
        JavaAssertions.Equal(251, cffStandardEncoding.GetCode("germandbls"), null);
    }

    [Xunit.Fact]
    public void __Upstream_2514060910_292f735dcc7377cc() {
        try {
            TestCFFExpertEncoding();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3851977665_c0f51653ea287de9() {
        try {
            TestCFFStandardEncoding();
        } finally { }
    }
}
