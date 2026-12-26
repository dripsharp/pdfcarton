// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class TestParser {
    internal virtual void TestParserBasics() {
        _ = Type4Tester.Create("3 4 add 2 sub").Pop(5).IsEmpty;
    }

    internal virtual void TestNested() {
        _ = Type4Tester.Create("true { 2 1 add } { 2 1 sub } ifelse").Pop(3).IsEmpty;
        _ = Type4Tester.Create("{ true }").Pop(true).IsEmpty;
    }

    internal virtual void TestParseFloat() {
        JavaAssertions.Equal((float)0, InstructionSequenceBuilder.ParseReal("0"), null, 1.0E-5F);
        JavaAssertions.Equal((float)1, InstructionSequenceBuilder.ParseReal("1"), null, 1.0E-5F);
        JavaAssertions.Equal((float)1, InstructionSequenceBuilder.ParseReal("+1"), null, 1.0E-5F);
        JavaAssertions.Equal((float)-1, InstructionSequenceBuilder.ParseReal("-1"), null, 1.0E-5F);
        JavaAssertions.Equal(
            3.14157D,
            (double)InstructionSequenceBuilder.ParseReal(Support.TestPath("pdfbox", "3.14157")),
            null,
            1.0E-5F
        );
        JavaAssertions.Equal(
            -1.2D,
            (double)InstructionSequenceBuilder.ParseReal(Support.TestPath("pdfbox", "-1.2")),
            null,
            1.0E-5F
        );
        JavaAssertions.Equal(
            1.0E-5D,
            (double)InstructionSequenceBuilder.ParseReal(Support.TestPath("pdfbox", "1.0E-5")),
            null,
            1.0E-5F
        );
    }

    internal virtual void TestJira804() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "1 {dup dup .72 mul exch 0 exch .38 mul}\n"))
            .Pop(0.38F)
            .Pop(0.0F)
            .Pop(0.72F)
            .Pop(1.0F)
            .IsEmpty;
    }

    [Xunit.Fact]
    public void __Upstream_0160314588_c06002a2505a9ac0() {
        try {
            TestJira804();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3718274089_b4e73499d8e56060() {
        try {
            TestNested();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0429515163_db448234b6ae173f() {
        try {
            TestParseFloat();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3922810038_3b938cf4e8d56ec1() {
        try {
            TestParserBasics();
        } finally { }
    }
}
