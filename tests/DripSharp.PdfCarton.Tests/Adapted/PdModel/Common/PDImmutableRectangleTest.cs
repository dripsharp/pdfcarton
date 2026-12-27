// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDImmutableRectangleTest {
    PDRectangle rect = PDRectangle.A4;

    public PDImmutableRectangleTest() { }

    [Fact]
    public void TestClass() {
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

    [Fact]
    public void TestSetUpperRightY() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.UpperRightY = 0, null);
    }

    [Fact]
    public void TestSetUpperRightX() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.UpperRightX = 0, null);
    }

    [Fact]
    public void TestSetLowerLeftY() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.LowerLeftY = 0, null);
    }

    [Fact]
    public void TestSetLowerLeftX() {
        JavaAssertions.Throws<NotSupportedException>(() => this.rect.LowerLeftX = 0, null);
    }
}
