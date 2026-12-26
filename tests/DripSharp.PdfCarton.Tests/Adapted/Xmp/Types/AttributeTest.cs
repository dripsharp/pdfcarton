// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

public class AttributeTest {
  internal virtual void TestAtt() {
    string nsUri = "nsUri";
    string localName = "localName";
    string value = "value";
    global::DripSharp.PdfCarton.Xmp.Types.Attribute att
      = new global::DripSharp.PdfCarton.Xmp.Types.Attribute(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      nsUri), global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", localName),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", value));
    global::DripSharp.Testing.JavaAssertions.Equal(nsUri, att.Namespace, null);
    global::DripSharp.Testing.JavaAssertions.Equal(localName, att.Name, null);
    global::DripSharp.Testing.JavaAssertions.Equal(value, att.Value, null);
    string nsUri2 = "nsUri2";
    string localName2 = "localName2";
    string value2 = "value2";
    att.SetNsURI(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", nsUri2));
    att.Name = global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", localName2);
    att.Value = global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", value2);
    global::DripSharp.Testing.JavaAssertions.Equal(nsUri2, att.Namespace, null);
    global::DripSharp.Testing.JavaAssertions.Equal(localName2, att.Name, null);
    global::DripSharp.Testing.JavaAssertions.Equal(value2, att.Value, null);
  }

  internal virtual void TestAttWithoutPrefix() {
    string nsUri = "nsUri";
    string localName = "localName";
    string value = "value";
    global::DripSharp.PdfCarton.Xmp.Types.Attribute att
      = new global::DripSharp.PdfCarton.Xmp.Types.Attribute(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      nsUri), global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", localName),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", value));
    global::DripSharp.Testing.JavaAssertions.Equal(nsUri, att.Namespace, null);
    global::DripSharp.Testing.JavaAssertions.Equal(localName, att.Name, null);
    att
      = new global::DripSharp.PdfCarton.Xmp.Types.Attribute(global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox",
      nsUri), global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", localName),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("xmpbox", value));
    global::DripSharp.Testing.JavaAssertions.Equal(nsUri, att.Namespace, null);
    global::DripSharp.Testing.JavaAssertions.Equal(localName, att.Name, null);
  }

  [Xunit.Fact]
  public void __Upstream_0724999343_b1545e70abfaba50() {
    try {
      this.TestAtt();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0012636427_c04ccbdbc793b4d0() {
    try {
      this.TestAttWithoutPrefix();
    } finally {
    }
  }
}
