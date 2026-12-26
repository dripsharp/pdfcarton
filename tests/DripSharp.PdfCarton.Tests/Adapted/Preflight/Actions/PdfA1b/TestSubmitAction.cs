// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestSubmitAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateSubmitAction() {
        var action = new COSDictionary();
        action.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        action.SetItem(COSName.S, COSName.GetPDFName("SubmitForm"));
        action.SetItem(COSName.F, new Anonymous_38_35());
        return action;
    }

    sealed class Anonymous_38_35 : PDFileSpecification {
        public Anonymous_38_35() { }

        public override COSName COSObject => COSName.GetPDFName("value");

        public override string File {
            get => null;
            set { }
        }
    }

    internal virtual void Test() {
        var action = CreateSubmitAction();
        Valid(action, true);
    }

    internal virtual void TestMissngF() {
        var action = CreateSubmitAction();
        action.RemoveItem(COSName.F);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    [Xunit.Fact]
    public void __Upstream_2151040146_2799e2fca0138c5e() {
        try {
            Test();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2824339007_01d7fdc7d780c300() {
        try {
            TestMissngF();
        } finally { }
    }
}
