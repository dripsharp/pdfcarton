// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestNamedAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateNamedAction() {
        var namedAction = new COSDictionary();
        namedAction.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        namedAction.SetItem(COSName.S, COSName.GetPDFName("Named"));
        return namedAction;
    }

    [Fact]
    public void TestFirstPage() {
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

    [Fact]
    public void TestLastPage() {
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

    [Fact]
    public void TestNextPage() {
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

    [Fact]
    public void TestPrevPage() {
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

    [Fact]
    public void TestMissingN() {
        var namedAction = CreateNamedAction();
        Valid(
            namedAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    [Fact]
    public void TestForbiddenN() {
        var namedAction = CreateNamedAction();
        namedAction.SetItem(COSName.N, COSName.GetPDFName("unknown"));
        Valid(
            namedAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionForbiddenActionsNamed)
        );
    }
}
