// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestUriAction : AbstractTestAction {
    protected internal virtual PDActionURI CreateAction() {
        var action = new PDActionURI();
        action.URI = Support.TestPath("preflight", "http://www.apache.org");
        return action;
    }

    internal virtual void Test() {
        PDAction action = CreateAction();
        Valid(action, true);
    }

    internal virtual void TestMissingURI() {
        var action = new PDActionURI();
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    internal virtual void TestInvalidURI() {
        var action = new PDActionURI();
        action.COSObject.SetBoolean(COSName.Uri, true);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionInvalidType)
        );
    }

    internal virtual void TestNextValid() {
        var action = CreateAction();
        action.Next = JavaCompat.AsList<PDAction>(CreateAction());
        Valid(action, true);
    }

    internal virtual void TestNextInvalid() {
        var action = CreateAction();
        action.Next = JavaCompat.AsList<PDAction>(new PDActionJavaScript());
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    [Xunit.Fact]
    public void __Upstream_2151040146_0fa358b8cc0deb03() {
        try {
            Test();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3896578599_fc5dce34e404a518() {
        try {
            TestInvalidURI();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1338415192_9faac8a10809e39e() {
        try {
            TestMissingURI();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0504662930_03de32c882ef740a() {
        try {
            TestNextInvalid();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4025537623_008ae9fe3b1fb6b6() {
        try {
            TestNextValid();
        } finally { }
    }
}
