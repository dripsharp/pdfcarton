// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.Tests;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestGotoAction : AbstractTestAction {
    [Fact]
    public void TestGoto_OK() {
        var gotoAction = new PDActionGoTo();
        gotoAction.Destination = new Anonymous_38_35();
        Valid(gotoAction, true);
    }

    sealed class Anonymous_38_35 : PDDestination {
        public Anonymous_38_35() { }

        public override COSName COSObject => COSName.GetPDFName("ADest");
    }

    [Fact]
    public void TestGoto_KO_invalidContent() {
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

    [Fact]
    public void TestGoto_KO_missingD() {
        var gotoAction = new PDActionGoTo();
        Valid(
            gotoAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }
}
