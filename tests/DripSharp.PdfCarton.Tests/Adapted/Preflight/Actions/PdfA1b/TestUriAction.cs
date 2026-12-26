// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public class TestUriAction
: global::DripSharp.PdfCarton.Preflight.Actions.PdfA1b.AbstractTestAction {
  protected internal virtual global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI CreateAction() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI action
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI();
    action.SetURI(global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      "http://www.apache.org"));
    return action;
  }

  internal virtual void Test() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDAction action = this.CreateAction();
    this.Valid(action, true);
  }

  internal virtual void TestMissingURI() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI action
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI();
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionMisingKey));
  }

  internal virtual void TestInvalidURI() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI action
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI();
    action.GetCOSObject().SetBoolean(global::DripSharp.PdfCarton.Cos.COSName.Uri, true);
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionInvalidType));
  }

  internal virtual void TestNextValid() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI action = this.CreateAction();
    action.SetNext(global::DripSharp.Runtime.JavaCompat.AsList<global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDAction>(this.CreateAction()));
    this.Valid(action, true);
  }

  internal virtual void TestNextInvalid() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionURI action = this.CreateAction();
    action.SetNext(global::DripSharp.Runtime.JavaCompat.AsList<global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDAction>(new global::DripSharp.PdfCarton.PdModel.Interactive.Actions.PDActionJavaScript()));
    this.Valid(action, false, global::DripSharp.PdfCarton.Tests.Support.TestPath("preflight",
      global::DripSharp.PdfCarton.Preflight.PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden));
  }

  [Xunit.Fact]
  public void __Upstream_2151040146_0fa358b8cc0deb03() {
    try {
      this.Test();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3896578599_fc5dce34e404a518() {
    try {
      this.TestInvalidURI();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1338415192_9faac8a10809e39e() {
    try {
      this.TestMissingURI();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0504662930_03de32c882ef740a() {
    try {
      this.TestNextInvalid();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4025537623_008ae9fe3b1fb6b6() {
    try {
      this.TestNextValid();
    } finally {
    }
  }

  static TestUriAction() {
    global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DripSharp.PdfCarton.Preflight.Actions.PdfA1b.AbstractTestAction).TypeHandle);
  }
}
