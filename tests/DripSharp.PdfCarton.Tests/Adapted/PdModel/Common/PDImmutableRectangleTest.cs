// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDImmutableRectangleTest {
    PDRectangle rect = PDRectangle.A4;

    public PDImmutableRectangleTest() { }

    internal virtual void TestClass() {
        JavaAssertions.True(this.rect is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.A0 is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.A1 is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.A2 is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.A3 is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.A4 is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.A5 is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.A6 is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.Legal is PDImmutableRectangle, null);
        JavaAssertions.True(PDRectangle.Letter is PDImmutableRectangle, null);
    }

    internal virtual void TestSetUpperRightY() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.UpperRightY = 0, null);
    }

    internal virtual void TestSetUpperRightX() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.UpperRightX = 0, null);
    }

    internal virtual void TestSetLowerLeftY() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.LowerLeftY = 0, null);
    }

    internal virtual void TestSetLowerLeftX() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.LowerLeftX = 0, null);
    }

    [Xunit.Fact]
    public void __Upstream_0941260806_447f2e36f5f4a78b() {
        try {
            TestClass();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1437166912_793f4e9195418711() {
        try {
            TestSetLowerLeftX();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1437166913_c79be7e11a955f41() {
        try {
            TestSetLowerLeftY();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2356062318_3bc14bd967140e9a() {
        try {
            TestSetUpperRightX();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2356062319_64a3276bfc72e802() {
        try {
            TestSetUpperRightY();
        } finally { }
    }
}
