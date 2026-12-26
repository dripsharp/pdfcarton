// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestThreadAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateSubmitAction() {
        var action = new COSDictionary();
        action.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        action.SetItem(COSName.S, COSName.GetPDFName("Thread"));
        action.SetInt(COSName.D, 1);
        return action;
    }

    internal virtual void Test() {
        var action = CreateSubmitAction();
        Valid(action, true);
    }

    internal virtual void TestMissingD() {
        var action = CreateSubmitAction();
        action.RemoveItem(COSName.D);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    internal virtual void TestInvalidD() {
        var action = CreateSubmitAction();
        action.SetBoolean(COSName.D, false);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionInvalidType)
        );
    }

    [Xunit.Fact]
    public void __Upstream_2151040146_2552b6493113b56f() {
        try {
            Test();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3485615071_d5be491943a1c826() {
        try {
            TestInvalidD();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1655022160_70e3e7047379f645() {
        try {
            TestMissingD();
        } finally { }
    }
}
