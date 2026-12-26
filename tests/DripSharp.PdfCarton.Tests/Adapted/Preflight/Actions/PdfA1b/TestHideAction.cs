// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;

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

    internal virtual void testHideAction() {
        var action = CreateHideAction();
        Valid(action, true);
    }

    internal virtual void TestHideAction_InvalideH() {
        var action = CreateHideAction();
        action.SetBoolean(COSName.H, true);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionHideHInvalid)
        );
    }

    internal virtual void TestHideAction_InvalideT() {
        var action = CreateHideAction();
        action.SetBoolean(COSName.T, true);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionInvalidType)
        );
    }

    internal virtual void TestHideAction_MissingT() {
        var action = CreateHideAction();
        action.RemoveItem(COSName.T);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    [Xunit.Fact]
    public void __Upstream_1253564490_6d1df790eeb6fb58() {
        try {
            testHideAction();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1472856805_022e027890348730() {
        try {
            TestHideAction_InvalideH();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1472856817_b81490810ab7db57() {
        try {
            TestHideAction_InvalideT();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1957696547_45b8e265fb30c24a() {
        try {
            TestHideAction_MissingT();
        } finally { }
    }
}
