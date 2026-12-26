// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Encodings;

public class EncodingTest {
    internal virtual void TestStandardEncoding() {
        var standardEncoding = StandardEncoding.Instance;
        JavaAssertions.Equal(".notdef", standardEncoding.GetName(0), null);
        JavaAssertions.Equal("space", standardEncoding.GetName(32), null);
        JavaAssertions.Equal("p", standardEncoding.GetName(112), null);
        JavaAssertions.Equal("guilsinglleft", standardEncoding.GetName(172), null);
        JavaAssertions.Equal(32, standardEncoding.GetCode("space"), null);
        JavaAssertions.Equal(112, standardEncoding.GetCode("p"), null);
        JavaAssertions.Equal(172, standardEncoding.GetCode("guilsinglleft"), null);
    }

    internal virtual void TestMacRomanEncoding() {
        var macRomanEncoding = MacRomanEncoding.Instance;
        JavaAssertions.Equal(".notdef", macRomanEncoding.GetName(0), null);
        JavaAssertions.Equal("space", macRomanEncoding.GetName(32), null);
        JavaAssertions.Equal("p", macRomanEncoding.GetName(112), null);
        JavaAssertions.Equal("germandbls", macRomanEncoding.GetName(167), null);
        JavaAssertions.Equal(32, macRomanEncoding.GetCode("space"), null);
        JavaAssertions.Equal(112, macRomanEncoding.GetCode("p"), null);
        JavaAssertions.Equal(167, macRomanEncoding.GetCode("germandbls"), null);
    }

    [Xunit.Fact]
    public void __Upstream_2185944595_15f4d53b894a627a() {
        try {
            TestMacRomanEncoding();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3899770850_e393255b91d51825() {
        try {
            TestStandardEncoding();
        } finally { }
    }
}
