// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestForbiddenAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateAction(string type) {
        var action = new COSDictionary();
        action.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        action.SetItem(COSName.S, COSName.GetPDFName(Support.TestPath("preflight", type)));
        return action;
    }

    [Fact]
    public void TestLaunch() {
        var action = CreateAction("Launch");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    [Fact]
    public void TestSound() {
        var action = CreateAction("Sound");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    [Fact]
    public void TestMovie() {
        var action = CreateAction("Movie");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    [Fact]
    public void TestImportData() {
        var action = CreateAction("ImportData");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    [Fact]
    public void TestResetForm() {
        var action = CreateAction("ResetForm");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    [Fact]
    public void TestJS() {
        var action = CreateAction("JavaScript");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }
}
