// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class TestOperators {
    [Fact]
    public void TestAdd() {
        _ = Type4Tester.Create("5 6 add").Pop(11).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "5 0.23 add")).Pop(5.23F).IsEmpty;
        int bigValue = unchecked(int.MaxValue - 2);
        var context = Type4Tester
            .Create(Support.TestPath("pdfbox", $"{bigValue} {bigValue} add"))
            .ToExecutionContext();
        JavaAssertions.True(context.Stack.Peek().IsReal, "Expected a real");
        var floatResult = context.PopReal();
        JavaAssertions.Equal(
            (float)unchecked(unchecked(2 * (long)int.MaxValue) - 4),
            floatResult,
            null,
            (float)1
        );
        JavaAssertions.True(context.Stack.IsEmpty, null);
    }

    [Fact]
    public void TestAbs() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "-3 abs 2.1 abs -2.1 abs -7.5 abs"))
            .Pop(7.5F)
            .Pop(2.1F)
            .Pop(2.1F)
            .Pop(3)
            .IsEmpty;
    }

    [Fact]
    public void TestAnd() {
        _ = Type4Tester.Create("true true and true false and").Pop(false).Pop(true).IsEmpty;
        _ = Type4Tester.Create("99 1 and 52 7 and").Pop(4).Pop(1).IsEmpty;
    }

    [Fact]
    public void TestAtan() {
        _ = Type4Tester.Create("0 1 atan").Pop(0.0F).IsEmpty;
        _ = Type4Tester.Create("1 0 atan").Pop(90.0F).IsEmpty;
        _ = Type4Tester.Create("-100 0 atan").Pop(270.0F).IsEmpty;
        _ = Type4Tester.Create("4 4 atan").Pop(45.0F).IsEmpty;
    }

    [Fact]
    public void TestCeiling() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "3.2 ceiling -4.8 ceiling 99 ceiling"))
            .Pop(99)
            .Pop(-4.0F)
            .Pop(4.0F)
            .IsEmpty;
    }

    [Fact]
    public void TestCos() {
        _ = Type4Tester.Create("0 cos").PopReal(1.0F).IsEmpty;
        _ = Type4Tester.Create("90 cos").PopReal(0.0F).IsEmpty;
    }

    [Fact]
    public void TestCvi() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-47.8 cvi")).Pop(-47).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "520.9 cvi")).Pop(520).IsEmpty;
    }

    [Fact]
    public void TestCvr() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-47.8 cvr")).PopReal(-47.8F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "520.9 cvr")).PopReal(520.9F).IsEmpty;
        _ = Type4Tester.Create("77 cvr").PopReal(77.0F).IsEmpty;
        var context = Type4Tester.Create("77 77 cvr").ToExecutionContext();
        JavaAssertions.True(context.Stack.Pop().IsReal, "Expected a real as the result of 'cvr'");
        JavaAssertions.True(
            context.Stack.Pop().IsInteger,
            "Expected an int from an integer literal"
        );
    }

    [Fact]
    public void TestDiv() {
        _ = Type4Tester.Create("3 2 div").PopReal(1.5F).IsEmpty;
        _ = Type4Tester.Create("4 2 div").PopReal(2.0F).IsEmpty;
    }

    [Fact]
    public void TestExp() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "9 0.5 exp")).PopReal(3.0F).IsEmpty;
        _ = Type4Tester.Create("-9 -1 exp").PopReal(-0.111111F, 1.0E-6D).IsEmpty;
    }

    [Fact]
    public void TestFloor() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "3.2 floor -4.8 floor 99 floor"))
            .Pop(99)
            .Pop(-5.0F)
            .Pop(3.0F)
            .IsEmpty;
    }

    [Fact]
    public void TestIDiv() {
        _ = Type4Tester.Create("3 2 idiv").Pop(1).IsEmpty;
        _ = Type4Tester.Create("4 2 idiv").Pop(2).IsEmpty;
        _ = Type4Tester.Create("-5 2 idiv").Pop(-2).IsEmpty;
        JavaAssertions.Throws<InvalidCastException>(
            () => Type4Tester.Create(Support.TestPath("pdfbox", "4.4 2 idiv")),
            "Expected typecheck"
        );
    }

    [Fact]
    public void TestLn() {
        _ = Type4Tester.Create("10 ln").PopReal(2.30259F, 1.0E-5F).IsEmpty;
        _ = Type4Tester.Create("100 ln").PopReal(4.60517F, 1.0E-5F).IsEmpty;
    }

    [Fact]
    public void TestLog() {
        _ = Type4Tester.Create("10 log").PopReal(1.0F).IsEmpty;
        _ = Type4Tester.Create("100 log").PopReal(2.0F).IsEmpty;
    }

    [Fact]
    public void TestMod() {
        _ = Type4Tester.Create("5 3 mod").Pop(2).IsEmpty;
        _ = Type4Tester.Create("5 2 mod").Pop(1).IsEmpty;
        _ = Type4Tester.Create("-5 3 mod").Pop(-2).IsEmpty;
        JavaAssertions.Throws<InvalidCastException>(
            () => Type4Tester.Create(Support.TestPath("pdfbox", "4.4 2 mod")),
            "Expected typecheck"
        );
    }

    [Fact]
    public void TestMul() {
        _ = Type4Tester.Create("1 2 mul").Pop(2).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "1.5 2 mul")).PopReal(3.0F).IsEmpty;
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "1.5 2.1 mul"))
            .PopReal(3.15F, 0.001D)
            .IsEmpty;
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", $"{unchecked(int.MaxValue - 3)} 2 mul"))
            .PopReal(unchecked(2L * unchecked(int.MaxValue - 3)), 0.001D)
            .IsEmpty;
    }

    [Fact]
    public void TestNeg() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "4.5 neg")).PopReal(-4.5F).IsEmpty;
        _ = Type4Tester.Create("-3 neg").Pop(3).IsEmpty;
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", $"{unchecked(int.MinValue + 1)} neg"))
            .Pop(int.MaxValue)
            .IsEmpty;
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", $"{int.MinValue} neg"))
            .PopReal(-(float)int.MinValue)
            .IsEmpty;
    }

    [Fact]
    public void TestRound() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "3.2 round")).PopReal(3.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "6.5 round")).PopReal(7.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-4.8 round")).PopReal(-5.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-6.5 round")).PopReal(-6.0F).IsEmpty;
        _ = Type4Tester.Create("99 round").Pop(99).IsEmpty;
    }

    [Fact]
    public void TestSin() {
        _ = Type4Tester.Create("0 sin").PopReal(0.0F).IsEmpty;
        _ = Type4Tester.Create("90 sin").PopReal(1.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-90.0 sin")).PopReal(-1.0F).IsEmpty;
    }

    [Fact]
    public void TestSqrt() {
        _ = Type4Tester.Create("0 sqrt").PopReal(0.0F).IsEmpty;
        _ = Type4Tester.Create("1 sqrt").PopReal(1.0F).IsEmpty;
        _ = Type4Tester.Create("4 sqrt").PopReal(2.0F).IsEmpty;
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "4.4 sqrt"))
            .PopReal(2.097617F, 1.0E-6D)
            .IsEmpty;
        JavaAssertions.Throws<ArgumentException>(
            () => Type4Tester.Create(Support.TestPath("pdfbox", "-4.1 sqrt")),
            "Expected rangecheck"
        );
    }

    [Fact]
    public void TestSub() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "5 2 sub -7.5 1 sub"))
            .Pop(-8.5F)
            .Pop(3)
            .IsEmpty;
    }

    [Fact]
    public void TestTruncate() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "3.2 truncate")).PopReal(3.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-4.8 truncate")).PopReal(-4.0F).IsEmpty;
        _ = Type4Tester.Create("99 truncate").Pop(99).IsEmpty;
    }

    [Fact]
    public void TestBitshift() {
        _ = Type4Tester.Create("7 3 bitshift 142 -3 bitshift").Pop(17).Pop(56).IsEmpty;
    }

    [Fact]
    public void TestEq() {
        _ = Type4Tester
            .Create(
                Support.TestPath(
                    "pdfbox",
                    "7 7 eq 7 6 eq 7 -7 eq true true eq false true eq 7.7 7.7 eq"
                )
            )
            .Pop(true)
            .Pop(false)
            .Pop(true)
            .Pop(false)
            .Pop(false)
            .Pop(true)
            .IsEmpty;
    }

    [Fact]
    public void TestGe() {
        _ = Type4Tester
            .Create("5 7 ge 7 5 ge 7 7 ge -1 2 ge")
            .Pop(false)
            .Pop(true)
            .Pop(true)
            .Pop(false)
            .IsEmpty;
    }

    [Fact]
    public void TestGt() {
        _ = Type4Tester
            .Create("5 7 gt 7 5 gt 7 7 gt -1 2 gt")
            .Pop(false)
            .Pop(false)
            .Pop(true)
            .Pop(false)
            .IsEmpty;
    }

    [Fact]
    public void TestLe() {
        _ = Type4Tester
            .Create("5 7 le 7 5 le 7 7 le -1 2 le")
            .Pop(true)
            .Pop(true)
            .Pop(false)
            .Pop(true)
            .IsEmpty;
    }

    [Fact]
    public void TestLt() {
        _ = Type4Tester
            .Create("5 7 lt 7 5 lt 7 7 lt -1 2 lt")
            .Pop(true)
            .Pop(false)
            .Pop(false)
            .Pop(true)
            .IsEmpty;
    }

    [Fact]
    public void TestNe() {
        _ = Type4Tester
            .Create(
                Support.TestPath(
                    "pdfbox",
                    "7 7 ne 7 6 ne 7 -7 ne true true ne false true ne 7.7 7.7 ne"
                )
            )
            .Pop(false)
            .Pop(true)
            .Pop(false)
            .Pop(true)
            .Pop(true)
            .Pop(false)
            .IsEmpty;
    }

    [Fact]
    public void TestNot() {
        _ = Type4Tester.Create("true not false not").Pop(true).Pop(false).IsEmpty;
        _ = Type4Tester.Create("52 not -37 not").Pop(37).Pop(-52).IsEmpty;
    }

    [Fact]
    public void TestOr() {
        _ = Type4Tester
            .Create("true true or true false or false false or")
            .Pop(false)
            .Pop(true)
            .Pop(true)
            .IsEmpty;
        _ = Type4Tester.Create("17 5 or 1 1 or").Pop(1).Pop(21).IsEmpty;
    }

    [Fact]
    public void TestXor() {
        _ = Type4Tester
            .Create("true true xor true false xor false false xor")
            .Pop(false)
            .Pop(true)
            .Pop(false)
            .IsEmpty;
        Type4Tester.Create("7 3 xor 12 3 or").Pop(15).Pop(4);
    }

    [Fact]
    public void TestIf() {
        _ = Type4Tester.Create("true { 2 1 add } if").Pop(3).IsEmpty;
        _ = Type4Tester.Create("false { 2 1 add } if").IsEmpty;
        JavaAssertions.Throws<InvalidCastException>(
            () => Type4Tester.Create("0 { 2 1 add } if"),
            "Need typecheck error for the '0'"
        );
    }

    [Fact]
    public void TestIfElse() {
        _ = Type4Tester.Create("true { 2 1 add } { 2 1 sub } ifelse").Pop(3).IsEmpty;
        _ = Type4Tester.Create("false { 2 1 add } { 2 1 sub } ifelse").Pop(1).IsEmpty;
    }

    [Fact]
    public void TestCopy() {
        _ = Type4Tester
            .Create("true 1 2 3 3 copy")
            .Pop(3)
            .Pop(2)
            .Pop(1)
            .Pop(3)
            .Pop(2)
            .Pop(1)
            .Pop(true)
            .IsEmpty;
    }

    [Fact]
    public void TestDup() {
        _ = Type4Tester.Create("true 1 2 dup").Pop(2).Pop(2).Pop(1).Pop(true).IsEmpty;
        _ = Type4Tester.Create("true dup").Pop(true).Pop(true).IsEmpty;
    }

    [Fact]
    public void TestExch() {
        _ = Type4Tester.Create("true 1 exch").Pop(true).Pop(1).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "1 2.5 exch")).Pop(1).Pop(2.5F).IsEmpty;
    }

    [Fact]
    public void TestIndex() {
        _ = Type4Tester.Create("1 2 3 4 0 index").Pop(4).Pop(4).Pop(3).Pop(2).Pop(1).IsEmpty;
        _ = Type4Tester.Create("1 2 3 4 3 index").Pop(1).Pop(4).Pop(3).Pop(2).Pop(1).IsEmpty;
    }

    [Fact]
    public void TestPop() {
        _ = Type4Tester.Create("1 pop 7 2 pop").Pop(7).IsEmpty;
        _ = Type4Tester.Create("1 2 3 pop pop").Pop(1).IsEmpty;
    }

    [Fact]
    public void TestRoll() {
        _ = Type4Tester.Create("1 2 3 4 5 5 -2 roll").Pop(2).Pop(1).Pop(5).Pop(4).Pop(3).IsEmpty;
        _ = Type4Tester.Create("1 2 3 4 5 5 2 roll").Pop(3).Pop(2).Pop(1).Pop(5).Pop(4).IsEmpty;
        _ = Type4Tester.Create("1 2 3 3 0 roll").Pop(3).Pop(2).Pop(1).IsEmpty;
    }
}
