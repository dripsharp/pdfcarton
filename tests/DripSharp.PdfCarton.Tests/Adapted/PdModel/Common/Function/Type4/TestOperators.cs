// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class TestOperators {
    internal virtual void TestAdd() {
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

    internal virtual void TestAbs() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "-3 abs 2.1 abs -2.1 abs -7.5 abs"))
            .Pop(7.5F)
            .Pop(2.1F)
            .Pop(2.1F)
            .Pop(3)
            .IsEmpty;
    }

    internal virtual void TestAnd() {
        _ = Type4Tester.Create("true true and true false and").Pop(false).Pop(true).IsEmpty;
        _ = Type4Tester.Create("99 1 and 52 7 and").Pop(4).Pop(1).IsEmpty;
    }

    internal virtual void TestAtan() {
        _ = Type4Tester.Create("0 1 atan").Pop(0.0F).IsEmpty;
        _ = Type4Tester.Create("1 0 atan").Pop(90.0F).IsEmpty;
        _ = Type4Tester.Create("-100 0 atan").Pop(270.0F).IsEmpty;
        _ = Type4Tester.Create("4 4 atan").Pop(45.0F).IsEmpty;
    }

    internal virtual void TestCeiling() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "3.2 ceiling -4.8 ceiling 99 ceiling"))
            .Pop(99)
            .Pop(-4.0F)
            .Pop(4.0F)
            .IsEmpty;
    }

    internal virtual void TestCos() {
        _ = Type4Tester.Create("0 cos").PopReal(1.0F).IsEmpty;
        _ = Type4Tester.Create("90 cos").PopReal(0.0F).IsEmpty;
    }

    internal virtual void TestCvi() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-47.8 cvi")).Pop(-47).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "520.9 cvi")).Pop(520).IsEmpty;
    }

    internal virtual void TestCvr() {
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

    internal virtual void TestDiv() {
        _ = Type4Tester.Create("3 2 div").PopReal(1.5F).IsEmpty;
        _ = Type4Tester.Create("4 2 div").PopReal(2.0F).IsEmpty;
    }

    internal virtual void TestExp() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "9 0.5 exp")).PopReal(3.0F).IsEmpty;
        _ = Type4Tester.Create("-9 -1 exp").PopReal(-0.111111F, 1.0E-6D).IsEmpty;
    }

    internal virtual void TestFloor() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "3.2 floor -4.8 floor 99 floor"))
            .Pop(99)
            .Pop(-5.0F)
            .Pop(3.0F)
            .IsEmpty;
    }

    internal virtual void TestIDiv() {
        _ = Type4Tester.Create("3 2 idiv").Pop(1).IsEmpty;
        _ = Type4Tester.Create("4 2 idiv").Pop(2).IsEmpty;
        _ = Type4Tester.Create("-5 2 idiv").Pop(-2).IsEmpty;
        JavaAssertions.Throws<InvalidCastException>(
            () => Type4Tester.Create(Support.TestPath("pdfbox", "4.4 2 idiv")),
            "Expected typecheck"
        );
    }

    internal virtual void TestLn() {
        _ = Type4Tester.Create("10 ln").PopReal(2.30259F, 1.0E-5F).IsEmpty;
        _ = Type4Tester.Create("100 ln").PopReal(4.60517F, 1.0E-5F).IsEmpty;
    }

    internal virtual void TestLog() {
        _ = Type4Tester.Create("10 log").PopReal(1.0F).IsEmpty;
        _ = Type4Tester.Create("100 log").PopReal(2.0F).IsEmpty;
    }

    internal virtual void TestMod() {
        _ = Type4Tester.Create("5 3 mod").Pop(2).IsEmpty;
        _ = Type4Tester.Create("5 2 mod").Pop(1).IsEmpty;
        _ = Type4Tester.Create("-5 3 mod").Pop(-2).IsEmpty;
        JavaAssertions.Throws<InvalidCastException>(
            () => Type4Tester.Create(Support.TestPath("pdfbox", "4.4 2 mod")),
            "Expected typecheck"
        );
    }

    internal virtual void TestMul() {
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

    internal virtual void TestNeg() {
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

    internal virtual void TestRound() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "3.2 round")).PopReal(3.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "6.5 round")).PopReal(7.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-4.8 round")).PopReal(-5.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-6.5 round")).PopReal(-6.0F).IsEmpty;
        _ = Type4Tester.Create("99 round").Pop(99).IsEmpty;
    }

    internal virtual void TestSin() {
        _ = Type4Tester.Create("0 sin").PopReal(0.0F).IsEmpty;
        _ = Type4Tester.Create("90 sin").PopReal(1.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-90.0 sin")).PopReal(-1.0F).IsEmpty;
    }

    internal virtual void TestSqrt() {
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

    internal virtual void TestSub() {
        _ = Type4Tester
            .Create(Support.TestPath("pdfbox", "5 2 sub -7.5 1 sub"))
            .Pop(-8.5F)
            .Pop(3)
            .IsEmpty;
    }

    internal virtual void TestTruncate() {
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "3.2 truncate")).PopReal(3.0F).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "-4.8 truncate")).PopReal(-4.0F).IsEmpty;
        _ = Type4Tester.Create("99 truncate").Pop(99).IsEmpty;
    }

    internal virtual void TestBitshift() {
        _ = Type4Tester.Create("7 3 bitshift 142 -3 bitshift").Pop(17).Pop(56).IsEmpty;
    }

    internal virtual void TestEq() {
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

    internal virtual void TestGe() {
        _ = Type4Tester
            .Create("5 7 ge 7 5 ge 7 7 ge -1 2 ge")
            .Pop(false)
            .Pop(true)
            .Pop(true)
            .Pop(false)
            .IsEmpty;
    }

    internal virtual void TestGt() {
        _ = Type4Tester
            .Create("5 7 gt 7 5 gt 7 7 gt -1 2 gt")
            .Pop(false)
            .Pop(false)
            .Pop(true)
            .Pop(false)
            .IsEmpty;
    }

    internal virtual void TestLe() {
        _ = Type4Tester
            .Create("5 7 le 7 5 le 7 7 le -1 2 le")
            .Pop(true)
            .Pop(true)
            .Pop(false)
            .Pop(true)
            .IsEmpty;
    }

    internal virtual void TestLt() {
        _ = Type4Tester
            .Create("5 7 lt 7 5 lt 7 7 lt -1 2 lt")
            .Pop(true)
            .Pop(false)
            .Pop(false)
            .Pop(true)
            .IsEmpty;
    }

    internal virtual void TestNe() {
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

    internal virtual void TestNot() {
        _ = Type4Tester.Create("true not false not").Pop(true).Pop(false).IsEmpty;
        _ = Type4Tester.Create("52 not -37 not").Pop(37).Pop(-52).IsEmpty;
    }

    internal virtual void TestOr() {
        _ = Type4Tester
            .Create("true true or true false or false false or")
            .Pop(false)
            .Pop(true)
            .Pop(true)
            .IsEmpty;
        _ = Type4Tester.Create("17 5 or 1 1 or").Pop(1).Pop(21).IsEmpty;
    }

    internal virtual void TestXor() {
        _ = Type4Tester
            .Create("true true xor true false xor false false xor")
            .Pop(false)
            .Pop(true)
            .Pop(false)
            .IsEmpty;
        Type4Tester.Create("7 3 xor 12 3 or").Pop(15).Pop(4);
    }

    internal virtual void TestIf() {
        _ = Type4Tester.Create("true { 2 1 add } if").Pop(3).IsEmpty;
        _ = Type4Tester.Create("false { 2 1 add } if").IsEmpty;
        JavaAssertions.Throws<InvalidCastException>(
            () => Type4Tester.Create("0 { 2 1 add } if"),
            "Need typecheck error for the '0'"
        );
    }

    internal virtual void TestIfElse() {
        _ = Type4Tester.Create("true { 2 1 add } { 2 1 sub } ifelse").Pop(3).IsEmpty;
        _ = Type4Tester.Create("false { 2 1 add } { 2 1 sub } ifelse").Pop(1).IsEmpty;
    }

    internal virtual void TestCopy() {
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

    internal virtual void TestDup() {
        _ = Type4Tester.Create("true 1 2 dup").Pop(2).Pop(2).Pop(1).Pop(true).IsEmpty;
        _ = Type4Tester.Create("true dup").Pop(true).Pop(true).IsEmpty;
    }

    internal virtual void TestExch() {
        _ = Type4Tester.Create("true 1 exch").Pop(true).Pop(1).IsEmpty;
        _ = Type4Tester.Create(Support.TestPath("pdfbox", "1 2.5 exch")).Pop(1).Pop(2.5F).IsEmpty;
    }

    internal virtual void TestIndex() {
        _ = Type4Tester.Create("1 2 3 4 0 index").Pop(4).Pop(4).Pop(3).Pop(2).Pop(1).IsEmpty;
        _ = Type4Tester.Create("1 2 3 4 3 index").Pop(1).Pop(4).Pop(3).Pop(2).Pop(1).IsEmpty;
    }

    internal virtual void TestPop() {
        _ = Type4Tester.Create("1 pop 7 2 pop").Pop(7).IsEmpty;
        _ = Type4Tester.Create("1 2 3 pop pop").Pop(1).IsEmpty;
    }

    internal virtual void TestRoll() {
        _ = Type4Tester.Create("1 2 3 4 5 5 -2 roll").Pop(2).Pop(1).Pop(5).Pop(4).Pop(3).IsEmpty;
        _ = Type4Tester.Create("1 2 3 4 5 5 2 roll").Pop(3).Pop(2).Pop(1).Pop(5).Pop(4).IsEmpty;
        _ = Type4Tester.Create("1 2 3 3 0 roll").Pop(3).Pop(2).Pop(1).IsEmpty;
    }

    [Xunit.Fact]
    public void __Upstream_0724998784_6fbf258b187d684e() {
        try {
            TestAbs();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0724998831_b96e027d255c2a6b() {
        try {
            TestAdd();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0724999141_3811fac75aaea3ad() {
        try {
            TestAnd();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000142674_2c1bdbf6992e8ea4() {
        try {
            TestAtan();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3987539527_be57743d0aea665f() {
        try {
            TestBitshift();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2415271883_312bb066aa29141c() {
        try {
            TestCeiling();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000197927_d94093dfeb71f3b9() {
        try {
            TestCopy();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725001109_665fc16cd0549e3b() {
        try {
            TestCos();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725001316_cdaa9e22e4f8b6e9() {
        try {
            TestCvi();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725001325_d45b280d24d76cfd() {
        try {
            TestCvr();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725001887_fed2c4bda93eedd9() {
        try {
            TestDiv();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725002253_c4b488d2690960cc() {
        try {
            TestDup();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313182_883762f5f34cf5eb() {
        try {
            TestEq();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000265738_45fbd4dc4aaef205() {
        try {
            TestExch();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725003307_6de42a3ad1f40f97() {
        try {
            TestExp();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0944044698_e90bbd2be94b917f() {
        try {
            TestFloor();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313232_55a51382ccbf67c9() {
        try {
            TestGe();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313247_a447a2d9fa40c1d7() {
        try {
            TestGt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000335130_0817ba386136da8e() {
        try {
            TestIDiv();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313295_129f8f9776dcbf57() {
        try {
            TestIf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3574674216_40e22c374ed5a8ac() {
        try {
            TestIfElse();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0946863968_5d3bbe57d1fece43() {
        try {
            TestIndex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313387_e7644b9414f1d380() {
        try {
            TestLe();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313396_1cc71339082575fe() {
        try {
            TestLn();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725009746_ce09767d253a3651() {
        try {
            TestLog();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313402_5c34b2f40b779706() {
        try {
            TestLt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725010704_35e7d3dce7e69e0b() {
        try {
            TestMod();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725010898_1b8ba7af6b971904() {
        try {
            TestMul();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313449_a31e955da03b3ae8() {
        try {
            TestNe();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725011358_2016a278f721961b() {
        try {
            TestNeg();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725011681_e49b5792c33bface() {
        try {
            TestNot();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313493_0009e0104d3e7c45() {
        try {
            TestOr();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725013599_f8e33360be054218() {
        try {
            TestPop();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000644655_0e195b3520cda754() {
        try {
            TestRoll();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0955222044_ec06e4a5ab018eba() {
        try {
            TestRound();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725016294_c10dd1c22f24a39b() {
        try {
            TestSin();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000676562_8f8863423a3a13d9() {
        try {
            TestSqrt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725016654_827093078e471761() {
        try {
            TestSub();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0419841048_fbe279c3ea55ee52() {
        try {
            TestTruncate();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725021289_d0a4ae7a005d2ad5() {
        try {
            TestXor();
        } finally { }
    }
}
