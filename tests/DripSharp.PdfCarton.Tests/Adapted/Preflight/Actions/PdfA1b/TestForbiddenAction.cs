// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestForbiddenAction
: global::DripSharp.PdfCarton.Preflight.Actions.PdfA1b.AbstractTestAction {
  protected internal virtual global::DripSharp.PdfCarton.Cos.COSDictionary CreateAction(string type) {
    global::DripSharp.PdfCarton.Cos.COSDictionary action
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    action.SetItem(global::DripSharp.PdfCarton.Cos.COSName.Type,
      global::DripSharp.PdfCarton.Cos.COSName.GetPDFName(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      "Action")));
    action.SetItem(global::DripSharp.PdfCarton.Cos.COSName.S,
      global::DripSharp.PdfCarton.Cos.COSName.GetPDFName(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      type)));
    return action;
  }

  internal virtual void TestLaunch() {
    global::DripSharp.PdfCarton.Cos.COSDictionary action
      = this.CreateAction(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      "Launch"));
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden));
  }

  internal virtual void TestSound() {
    global::DripSharp.PdfCarton.Cos.COSDictionary action
      = this.CreateAction(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight", "Sound"));
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden));
  }

  internal virtual void TestMovie() {
    global::DripSharp.PdfCarton.Cos.COSDictionary action
      = this.CreateAction(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight", "Movie"));
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden));
  }

  internal virtual void TestImportData() {
    global::DripSharp.PdfCarton.Cos.COSDictionary action
      = this.CreateAction(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      "ImportData"));
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden));
  }

  internal virtual void TestResetForm() {
    global::DripSharp.PdfCarton.Cos.COSDictionary action
      = this.CreateAction(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      "ResetForm"));
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden));
  }

  internal virtual void TestJS() {
    global::DripSharp.PdfCarton.Cos.COSDictionary action
      = this.CreateAction(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      "JavaScript"));
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden));
  }

  [Xunit.Fact]
  public void __Upstream_3558248225_d431895c42e6053f() {
    try {
      this.TestImportData();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1270313307_61f6102ebf9e5380() {
    try {
      this.TestJS();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3657375461_c3d81dee341f3164() {
    try {
      this.TestLaunch();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0950605246_d8cc0c77e4fdd84f() {
    try {
      this.TestMovie();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0545603137_be33e0dd18d64d68() {
    try {
      this.TestResetForm();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0956145565_f6e71bb8f3ad3b91() {
    try {
      this.TestSound();
    } finally {
    }
  }

  static TestForbiddenAction() {
    global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DripSharp.PdfCarton.Preflight.Actions.PdfA1b.AbstractTestAction).TypeHandle);
  }
}
