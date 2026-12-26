// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestGotoRemoteAction : AbstractTestAction {
    internal virtual void TestGoto_OK() {
        var gotoAction = new PDActionRemoteGoTo();
        gotoAction.D = COSName.GetPDFName("ADest");
        gotoAction.File = new Anonymous_39_28();
        Valid(gotoAction, true);
    }

    sealed class Anonymous_39_28 : PDFileSpecification {
        public Anonymous_39_28() { }

        public override COSName COSObject => COSName.GetPDFName("ADest");

        public override string File {
            get => "pouey";
            set { }
        }
    }

    internal virtual void TestGoto_KO_InvalidContent() {
        var gotoAction = new PDActionRemoteGoTo();
        gotoAction.D = new COSDictionary();
        gotoAction.File = new Anonymous_66_28();
        Valid(
            gotoAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionInvalidType)
        );
    }

    sealed class Anonymous_66_28 : PDFileSpecification {
        public Anonymous_66_28() { }

        public override COSName COSObject => COSName.GetPDFName("ADest");

        public override string File {
            get => "pouey";
            set { }
        }
    }

    internal virtual void TestGoto_KO_MissingD() {
        var gotoAction = new PDActionRemoteGoTo();
        gotoAction.File = new Anonymous_92_28();
        Valid(
            gotoAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    sealed class Anonymous_92_28 : PDFileSpecification {
        public Anonymous_92_28() { }

        public override COSName COSObject => COSName.GetPDFName("ADest");

        public override string File {
            get => "pouey";
            set { }
        }
    }

    internal virtual void TestGoto_KO_MissingF() {
        var gotoAction = new PDActionRemoteGoTo();
        gotoAction.D = COSName.GetPDFName("ADest");
        Valid(
            gotoAction,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    [Xunit.Fact]
    public void __Upstream_2863796787_e2878687f4ac771c() {
        try {
            TestGoto_KO_InvalidContent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1524469775_046c6988635bd65b() {
        try {
            TestGoto_KO_MissingD();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1524469777_7edeaf33a8fdea24() {
        try {
            TestGoto_KO_MissingF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1966848326_03ddf084fd03aeee() {
        try {
            TestGoto_OK();
        } finally { }
    }
}
