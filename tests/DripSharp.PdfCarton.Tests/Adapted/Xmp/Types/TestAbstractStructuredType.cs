// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

public class TestAbstractStructuredType {
  public class MyStructuredType : global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType {
    [global::DripSharp.PdfCarton.Xmp.Types.PropertyTypeAttribute("Text", "Simple")]
    public const string MytextKey = "my-text";

    [global::DripSharp.PdfCarton.Xmp.Types.PropertyTypeAttribute("Date", "Simple")]
    public const string MydateKey = "my-date";

    internal MyStructuredType(global::DripSharp.PdfCarton.Xmp.XMPMetadata metadata,
      string namespaceURI, string fieldPrefix) : base(metadata,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", namespaceURI),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", fieldPrefix),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", "structuredPN")) {

    }

    static MyStructuredType() {
      global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DripSharp.PdfCarton.Xmp.Types.AbstractStructuredType).TypeHandle);
    }
  }

  internal readonly global::DripSharp.PdfCarton.Xmp.XMPMetadata xmp
    = global::DripSharp.PdfCarton.Xmp.XMPMetadata.CreateXMPMetadata();

  public const string MyNs = "http://www.apache.org/test#";

  public const string MyPrefix = "test";

  protected internal readonly global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType St;

  internal virtual void Validate() {
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyNs,
      this.St.Namespace, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyPrefix,
      this.St.Prefix, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyPrefix,
      this.St.Prefix, null);
  }

  internal virtual void TestNonExistingProperty() {
    global::DripSharp.Testing.JavaAssertions.Null(this.St.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      "NOT_EXISTING")), null);
  }

  internal virtual void TestNotValuatedPropertyProperty() {
    global::DripSharp.Testing.JavaAssertions.Null(this.St.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MytextKey)),
      null);
  }

  internal virtual void TestValuatedTextProperty() {
    string s = "my value";
    this.St.AddSimpleProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MytextKey), s);
    global::DripSharp.Testing.JavaAssertions.Equal(s,
      this.St.GetPropertyValueAsString(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MytextKey)),
      null);
    global::DripSharp.Testing.JavaAssertions.Null(this.St.GetPropertyValueAsString(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MydateKey)),
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(this.St.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MytextKey)),
      null);
  }

  internal virtual void TestValuatedDateProperty() {
    global::System.DateTimeOffset? c = global::System.DateTimeOffset.Now;
    this.St.AddSimpleProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MydateKey), c);
    global::DripSharp.Testing.JavaAssertions.Equal(c,
      this.St.GetDatePropertyAsCalendar(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MydateKey)),
      null);
    global::DripSharp.Testing.JavaAssertions.Null(this.St.GetDatePropertyAsCalendar(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MytextKey)),
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(this.St.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType.MydateKey)),
      null);
  }

  [Xunit.Fact]
  public void __Upstream_0125417339_6c2d0ec0ca7c5818() {
    try {
      this.TestNonExistingProperty();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0286764145_1779d3c7c070f4af() {
    try {
      this.TestNotValuatedPropertyProperty();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2297067003_e4ffcd2b74a40329() {
    try {
      this.TestValuatedDateProperty();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3636452474_fd8c6c49503b71e9() {
    try {
      this.TestValuatedTextProperty();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0726210838_5848c22cbd312611() {
    try {
      this.Validate();
    } finally {
    }
  }

  public TestAbstractStructuredType() {
    this.St
      = new global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyStructuredType(this.xmp,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyNs),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      global::DripSharp.PdfCarton.Xmp.Types.TestAbstractStructuredType.MyPrefix));
  }
}
