// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestHideAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateHideAction() {
        var hideAction = new COSDictionary();
        hideAction.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        hideAction.SetItem(COSName.S, COSName.GetPDFName("Hide"));
        hideAction.SetBoolean(COSName.H, false);
        hideAction.SetString(COSName.T, "avalue");
        return hideAction;
    }

    [Fact]
    public void Validates() {
        var action = CreateHideAction();
        Valid(action, true);
    }

    [Fact]
    public void TestHideAction_InvalideH() {
        var action = CreateHideAction();
        action.SetBoolean(COSName.H, true);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionHideHInvalid)
        );
    }

    [Fact]
    public void TestHideAction_InvalideT() {
        var action = CreateHideAction();
        action.SetBoolean(COSName.T, true);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionInvalidType)
        );
    }

    [Fact]
    public void TestHideAction_MissingT() {
        var action = CreateHideAction();
        action.RemoveItem(COSName.T);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }
}
