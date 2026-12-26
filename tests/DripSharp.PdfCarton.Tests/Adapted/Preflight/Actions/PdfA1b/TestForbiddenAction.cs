// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestForbiddenAction : AbstractTestAction {
    protected internal virtual COSDictionary CreateAction(string type) {
        var action = new COSDictionary();
        action.SetItem(COSName.Type, COSName.GetPDFName("Action"));
        action.SetItem(COSName.S, COSName.GetPDFName(Support.TestPath("preflight", type)));
        return action;
    }

    internal virtual void TestLaunch() {
        var action = CreateAction("Launch");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    internal virtual void TestSound() {
        var action = CreateAction("Sound");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    internal virtual void TestMovie() {
        var action = CreateAction("Movie");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    internal virtual void TestImportData() {
        var action = CreateAction("ImportData");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    internal virtual void TestResetForm() {
        var action = CreateAction("ResetForm");
        Valid(
            action,
            false,
            Support.TestPath(
                "preflight",
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden
            )
        );
    }

    internal virtual void TestJS() {
        var action = CreateAction("JavaScript");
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
    public void __Upstream_3558248225_d431895c42e6053f() {
        try {
            TestImportData();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1270313307_61f6102ebf9e5380() {
        try {
            TestJS();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3657375461_c3d81dee341f3164() {
        try {
            TestLaunch();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0950605246_d8cc0c77e4fdd84f() {
        try {
            TestMovie();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0545603137_be33e0dd18d64d68() {
        try {
            TestResetForm();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0956145565_f6e71bb8f3ad3b91() {
        try {
            TestSound();
        } finally { }
    }
}
