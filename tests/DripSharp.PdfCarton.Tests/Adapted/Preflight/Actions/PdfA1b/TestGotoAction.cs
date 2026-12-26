// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestGotoAction : AbstractTestAction {
    internal virtual void TestGoto_OK() {
        var gotoAction = new PDActionGoTo();
        gotoAction.Destination = new Anonymous_38_35();
        Valid(gotoAction, true);
    }

    sealed class Anonymous_38_35 : PDDestination {
        public Anonymous_38_35() { }

        public override COSName COSObject => COSName.GetPDFName("ADest");
    }

    internal virtual void TestGoto_KO_invalidContent() {
        var gotoAction = new PDActionGoTo();
        gotoAction.Destination = new Anonymous_54_35();
        Valid(
            gotoAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorSyntaxDictInvalid)
        );
    }

    sealed class Anonymous_54_35 : PDDestination {
        public Anonymous_54_35() { }

        public override COSDictionary COSObject => new COSDictionary();
    }

    internal virtual void TestGoto_KO_missingD() {
        var gotoAction = new PDActionGoTo();
        Valid(
            gotoAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    [Xunit.Fact]
    public void __Upstream_3865789971_a1ac4a9aeaca6d3b() {
        try {
            TestGoto_KO_invalidContent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1459825647_322921a798af3d53() {
        try {
            TestGoto_KO_missingD();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1966848326_21b833d372276278() {
        try {
            TestGoto_OK();
        } finally { }
    }
}
