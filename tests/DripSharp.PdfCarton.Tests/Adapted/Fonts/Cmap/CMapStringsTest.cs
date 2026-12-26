// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class CMapStringsTest {
    internal virtual void GetNonCachedMappings() {
        JavaAssertions.Null(CMapStrings.GetMapping(new byte[] { (byte)0, (byte)0, (byte)0 }), null);
        JavaAssertions.Null(
            CMapStrings.GetMapping(new byte[] { (byte)0, (byte)0, (byte)0, (byte)0 }),
            null
        );
    }

    internal virtual void GetMappingOneByte() {
        var minValueOneByte = new byte[] { (byte)0 };
        var minValueMapping = JavaCompat.NewString(minValueOneByte, JavaStandardCharsets.ISO88591);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(minValueOneByte),
            CMapStrings.GetMapping(minValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(minValueOneByte),
            CMapStrings.GetMapping(minValueOneByte),
            null
        );
        JavaAssertions.Equal(minValueMapping, CMapStrings.GetMapping(minValueOneByte), null);
        var maxValueOneByte = new byte[] { (byte)0xFF };
        var maxValueMapping = JavaCompat.NewString(maxValueOneByte, JavaStandardCharsets.ISO88591);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(maxValueOneByte),
            CMapStrings.GetMapping(maxValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(maxValueOneByte),
            CMapStrings.GetMapping(maxValueOneByte),
            null
        );
        JavaAssertions.Equal(maxValueMapping, CMapStrings.GetMapping(maxValueOneByte), null);
        var anyValueOneByte = new byte[] { (byte)98 };
        var anyValueMapping = JavaCompat.NewString(anyValueOneByte, JavaStandardCharsets.ISO88591);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(anyValueOneByte),
            CMapStrings.GetMapping(anyValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(anyValueOneByte),
            CMapStrings.GetMapping(anyValueOneByte),
            null
        );
        JavaAssertions.Equal(anyValueMapping, CMapStrings.GetMapping(anyValueOneByte), null);
    }

    internal virtual void GetMappingTwoByte() {
        var minValueTwoByte = new byte[] { (byte)0, (byte)0 };
        var minValueMapping = JavaCompat.NewString(minValueTwoByte, JavaStandardCharsets.UTF16BE);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(minValueTwoByte),
            CMapStrings.GetMapping(minValueTwoByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(minValueTwoByte),
            CMapStrings.GetMapping(minValueTwoByte),
            null
        );
        JavaAssertions.Equal(minValueMapping, CMapStrings.GetMapping(minValueTwoByte), null);
        var maxValueTwoByte = new byte[] { (byte)0xFF, (byte)0xFF };
        var maxValueMapping = JavaCompat.NewString(maxValueTwoByte, JavaStandardCharsets.UTF16BE);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(maxValueTwoByte),
            CMapStrings.GetMapping(maxValueTwoByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(maxValueTwoByte),
            CMapStrings.GetMapping(maxValueTwoByte),
            null
        );
        JavaAssertions.Equal(maxValueMapping, CMapStrings.GetMapping(maxValueTwoByte), null);
        var anyValueTwoByte1 = new byte[] { (byte)98, (byte)67 };
        var anyValueMapping1 = JavaCompat.NewString(anyValueTwoByte1, JavaStandardCharsets.UTF16BE);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(anyValueTwoByte1),
            CMapStrings.GetMapping(anyValueTwoByte1),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(anyValueTwoByte1),
            CMapStrings.GetMapping(anyValueTwoByte1),
            null
        );
        JavaAssertions.Equal(anyValueMapping1, CMapStrings.GetMapping(anyValueTwoByte1), null);
        var anyValueTwoByte2 = new byte[] { (byte)0xFF, (byte)67 };
        var anyValueMapping2 = JavaCompat.NewString(anyValueTwoByte2, JavaStandardCharsets.UTF16BE);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(anyValueTwoByte2),
            CMapStrings.GetMapping(anyValueTwoByte2),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(anyValueTwoByte2),
            CMapStrings.GetMapping(anyValueTwoByte2),
            null
        );
        JavaAssertions.Equal(anyValueMapping2, CMapStrings.GetMapping(anyValueTwoByte2), null);
        var anyValueTwoByte3 = new byte[] { (byte)56, (byte)0xFF };
        var anyValueMapping3 = JavaCompat.NewString(anyValueTwoByte3, JavaStandardCharsets.UTF16BE);
        JavaAssertions.Equal(
            CMapStrings.GetMapping(anyValueTwoByte3),
            CMapStrings.GetMapping(anyValueTwoByte3),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetMapping(anyValueTwoByte3),
            CMapStrings.GetMapping(anyValueTwoByte3),
            null
        );
        JavaAssertions.Equal(anyValueMapping3, CMapStrings.GetMapping(anyValueTwoByte3), null);
    }

    internal virtual void GetByteValuesOneByte() {
        var minValueOneByte = new byte[] { (byte)0 };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(minValueOneByte),
            CMapStrings.GetByteValue(minValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(minValueOneByte),
            CMapStrings.GetByteValue(minValueOneByte),
            null
        );
        JavaAssertions.NotSame(minValueOneByte, CMapStrings.GetByteValue(minValueOneByte), null);
        var maxValueOneByte = new byte[] { (byte)0xFF };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(maxValueOneByte),
            CMapStrings.GetByteValue(maxValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(maxValueOneByte),
            CMapStrings.GetByteValue(maxValueOneByte),
            null
        );
        JavaAssertions.NotSame(maxValueOneByte, CMapStrings.GetByteValue(maxValueOneByte), null);
        var anyValueOneByte = new byte[] { (byte)98 };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(anyValueOneByte),
            CMapStrings.GetByteValue(anyValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(anyValueOneByte),
            CMapStrings.GetByteValue(anyValueOneByte),
            null
        );
        JavaAssertions.NotSame(anyValueOneByte, CMapStrings.GetByteValue(anyValueOneByte), null);
    }

    internal virtual void GetByteValuesTwoByte() {
        var minValueTwoByte = new byte[] { (byte)0, (byte)0 };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(minValueTwoByte),
            CMapStrings.GetByteValue(minValueTwoByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(minValueTwoByte),
            CMapStrings.GetByteValue(minValueTwoByte),
            null
        );
        JavaAssertions.NotSame(minValueTwoByte, CMapStrings.GetByteValue(minValueTwoByte), null);
        var maxValueTwoByte = new byte[] { (byte)0xFF, (byte)0xFF };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(maxValueTwoByte),
            CMapStrings.GetByteValue(maxValueTwoByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(maxValueTwoByte),
            CMapStrings.GetByteValue(maxValueTwoByte),
            null
        );
        JavaAssertions.NotSame(maxValueTwoByte, CMapStrings.GetByteValue(maxValueTwoByte), null);
        var anyValueTwoByte1 = new byte[] { (byte)98, (byte)67 };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(anyValueTwoByte1),
            CMapStrings.GetByteValue(anyValueTwoByte1),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(anyValueTwoByte1),
            CMapStrings.GetByteValue(anyValueTwoByte1),
            null
        );
        JavaAssertions.NotSame(anyValueTwoByte1, CMapStrings.GetByteValue(anyValueTwoByte1), null);
        var anyValueTwoByte2 = new byte[] { (byte)0xFF, (byte)67 };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(anyValueTwoByte2),
            CMapStrings.GetByteValue(anyValueTwoByte2),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(anyValueTwoByte2),
            CMapStrings.GetByteValue(anyValueTwoByte2),
            null
        );
        JavaAssertions.NotSame(anyValueTwoByte2, CMapStrings.GetByteValue(anyValueTwoByte2), null);
        var anyValueTwoByte3 = new byte[] { (byte)56, (byte)0xFF };
        JavaAssertions.Equal(
            CMapStrings.GetByteValue(anyValueTwoByte3),
            CMapStrings.GetByteValue(anyValueTwoByte3),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetByteValue(anyValueTwoByte3),
            CMapStrings.GetByteValue(anyValueTwoByte3),
            null
        );
        JavaAssertions.NotSame(anyValueTwoByte3, CMapStrings.GetByteValue(anyValueTwoByte3), null);
    }

    internal virtual void GetNonCachedByteValues() {
        JavaAssertions.Null(
            CMapStrings.GetByteValue(new byte[] { (byte)0, (byte)0, (byte)0 }),
            null
        );
        JavaAssertions.Null(
            CMapStrings.GetByteValue(new byte[] { (byte)0, (byte)0, (byte)0, (byte)0 }),
            null
        );
    }

    internal virtual void GetIndexValuesOneByte() {
        var minValueOneByte = new byte[] { (byte)0 };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(minValueOneByte),
            CMapStrings.GetIndexValue(minValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(minValueOneByte),
            CMapStrings.GetIndexValue(minValueOneByte),
            null
        );
        JavaAssertions.Equal(0, CMapStrings.GetIndexValue(minValueOneByte), null);
        var maxValueOneByte = new byte[] { (byte)0xFF };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(maxValueOneByte),
            CMapStrings.GetIndexValue(maxValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(maxValueOneByte),
            CMapStrings.GetIndexValue(maxValueOneByte),
            null
        );
        JavaAssertions.Equal(255, CMapStrings.GetIndexValue(maxValueOneByte), null);
        var anyValueOneByte = new byte[] { (byte)98 };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(anyValueOneByte),
            CMapStrings.GetIndexValue(anyValueOneByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(anyValueOneByte),
            CMapStrings.GetIndexValue(anyValueOneByte),
            null
        );
        JavaAssertions.Equal(98, CMapStrings.GetIndexValue(anyValueOneByte), null);
    }

    internal virtual void GetIndexValuesTwoByte() {
        var minValueTwoByte = new byte[] { (byte)0, (byte)0 };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(minValueTwoByte),
            CMapStrings.GetIndexValue(minValueTwoByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(minValueTwoByte),
            CMapStrings.GetIndexValue(minValueTwoByte),
            null
        );
        JavaAssertions.Equal(0, CMapStrings.GetIndexValue(minValueTwoByte), null);
        var maxValueTwoByte = new byte[] { (byte)0xFF, (byte)0xFF };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(maxValueTwoByte),
            CMapStrings.GetIndexValue(maxValueTwoByte),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(maxValueTwoByte),
            CMapStrings.GetIndexValue(maxValueTwoByte),
            null
        );
        JavaAssertions.Equal(65535, CMapStrings.GetIndexValue(maxValueTwoByte), null);
        var anyValueTwoByte1 = new byte[] { (byte)98, (byte)67 };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(anyValueTwoByte1),
            CMapStrings.GetIndexValue(anyValueTwoByte1),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(anyValueTwoByte1),
            CMapStrings.GetIndexValue(anyValueTwoByte1),
            null
        );
        JavaAssertions.Equal(25155, CMapStrings.GetIndexValue(anyValueTwoByte1), null);
        var anyValueTwoByte2 = new byte[] { (byte)0xFF, (byte)67 };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(anyValueTwoByte2),
            CMapStrings.GetIndexValue(anyValueTwoByte2),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(anyValueTwoByte2),
            CMapStrings.GetIndexValue(anyValueTwoByte2),
            null
        );
        JavaAssertions.Equal(65347, CMapStrings.GetIndexValue(anyValueTwoByte2), null);
        var anyValueTwoByte3 = new byte[] { (byte)56, (byte)0xFF };
        JavaAssertions.Equal(
            CMapStrings.GetIndexValue(anyValueTwoByte3),
            CMapStrings.GetIndexValue(anyValueTwoByte3),
            null
        );
        JavaAssertions.Same(
            CMapStrings.GetIndexValue(anyValueTwoByte3),
            CMapStrings.GetIndexValue(anyValueTwoByte3),
            null
        );
        JavaAssertions.Equal(14591, CMapStrings.GetIndexValue(anyValueTwoByte3), null);
    }

    internal virtual void GetNonCachedIndexValues() {
        JavaAssertions.Null(
            CMapStrings.GetIndexValue(new byte[] { (byte)0, (byte)0, (byte)0 }),
            null
        );
        JavaAssertions.Null(
            CMapStrings.GetIndexValue(new byte[] { (byte)0, (byte)0, (byte)0, (byte)0 }),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_3826349102_8896a0dbb3dc47ed() {
        try {
            GetByteValuesOneByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4235797780_50c41bd56bb25c00() {
        try {
            GetByteValuesTwoByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0178847568_378ab98aa4cdbdb8() {
        try {
            GetIndexValuesOneByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0588296246_543d51260301b345() {
        try {
            GetIndexValuesTwoByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1124288726_6bfa56ac8d084558() {
        try {
            GetMappingOneByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1533737404_b15186f402d1ad99() {
        try {
            GetMappingTwoByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0969945283_8ffee9c85ed14f52() {
        try {
            GetNonCachedByteValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1110945595_a0bf1e07ca141703() {
        try {
            GetNonCachedIndexValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0892074014_41c785078a1aef56() {
        try {
            GetNonCachedMappings();
        } finally { }
    }
}
