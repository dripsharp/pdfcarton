// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestUriAction : AbstractTestAction {
    protected internal virtual PDActionURI CreateAction() {
        var action = new PDActionURI();
        action.URI = Support.TestPath("preflight", "http://www.apache.org");
        return action;
    }

    [Fact]
    public void Test() {
        PDAction action = CreateAction();
        Valid(action, true);
    }

    [Fact]
    public void TestMissingURI() {
        var action = new PDActionURI();
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionMisingKey)
        );
    }

    [Fact]
    public void TestInvalidURI() {
        var action = new PDActionURI();
        action.COSObject.SetBoolean(COSName.Uri, true);
        Valid(
            action,
            false,
            Support.TestPath("preflight", PreflightConstants.ErrorActionInvalidType)
        );
    }

    [Fact]
    public void TestNextValid() {
        var action = CreateAction();
        action.Next = JavaCompat.AsList<PDAction>(CreateAction());
        Valid(action, true);
    }

    [Fact]
    public void TestNextInvalid() {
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
}
