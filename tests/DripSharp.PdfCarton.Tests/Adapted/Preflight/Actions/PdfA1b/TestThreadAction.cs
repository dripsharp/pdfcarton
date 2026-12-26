// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestThreadAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateSubmitAction() {
        var action = new COSDictionary();
        action.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        action.SetItem(COSName.S, COSName.GetPDFName("Thread"));
        action.SetInt(COSName.D, 1);
        return action;
    }

    [Fact]
    public void Test() {
        var action = CreateSubmitAction();
        Valid(action, true);
    }

    [Fact]
    public void TestMissingD() {
        var action = CreateSubmitAction();
        action.RemoveItem(COSName.D);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    [Fact]
    public void TestInvalidD() {
        var action = CreateSubmitAction();
        action.SetBoolean(COSName.D, false);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionInvalidType)
        );
    }
}
