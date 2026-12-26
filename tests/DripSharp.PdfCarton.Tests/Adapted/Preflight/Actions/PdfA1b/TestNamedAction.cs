// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestNamedAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateNamedAction() {
        var namedAction = new COSDictionary();
        namedAction.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        namedAction.SetItem(COSName.S, COSName.GetPDFName("Named"));
        return namedAction;
    }

    internal virtual void TestFirstPage() {
        var namedAction = CreateNamedAction();
        namedAction.SetItem(
            COSName.N,
            COSName.GetPDFName(
                Support.TestPath(
                    "preflight",
                    PreflightConstants.ActionDictionaryValueAtypeNamedFirst
                )
            )
        );
        Valid(namedAction, true);
    }

    internal virtual void TestLastPage() {
        var namedAction = CreateNamedAction();
        namedAction.SetItem(
            COSName.N,
            COSName.GetPDFName(
                Support.TestPath(
                    "preflight",
                    PreflightConstants.ActionDictionaryValueAtypeNamedLast
                )
            )
        );
        Valid(namedAction, true);
    }

    internal virtual void TestNextPage() {
        var namedAction = CreateNamedAction();
        namedAction.SetItem(
            COSName.N,
            COSName.GetPDFName(
                Support.TestPath(
                    "preflight",
                    PreflightConstants.ActionDictionaryValueAtypeNamedNext
                )
            )
        );
        Valid(namedAction, true);
    }

    internal virtual void TestPrevPage() {
        var namedAction = CreateNamedAction();
        namedAction.SetItem(
            COSName.N,
            COSName.GetPDFName(
                Support.TestPath(
                    "preflight",
                    PreflightConstants.ActionDictionaryValueAtypeNamedPrev
                )
            )
        );
        Valid(namedAction, true);
    }

    internal virtual void TestMissingN() {
        var namedAction = CreateNamedAction();
        Valid(
            namedAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    internal virtual void TestForbiddenN() {
        var namedAction = CreateNamedAction();
        namedAction.SetItem(COSName.N, COSName.GetPDFName("unknown"));
        Valid(
            namedAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionForbiddenActionsNamed)
        );
    }

    [Xunit.Fact]
    public void __Upstream_2950082797_ee791cf609f2c149() {
        try {
            TestFirstPage();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0799405479_1159dbe27409bb3b() {
        try {
            TestForbiddenN();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1402283255_ba8c199db5be8c42() {
        try {
            TestLastPage();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1655022170_1092f4ae962aee7e() {
        try {
            TestMissingN();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4286097108_b81128b2f9b1453a() {
        try {
            TestNextPage();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1587289620_4e6446d654ec33b5() {
        try {
            TestPrevPage();
        } finally { }
    }
}
