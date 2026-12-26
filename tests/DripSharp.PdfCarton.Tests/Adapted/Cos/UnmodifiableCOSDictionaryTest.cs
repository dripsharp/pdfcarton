// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Cos;

public class UnmodifiableCOSDictionaryTest {
  internal virtual void TestUnmodifiableCOSDictionary() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(unmodifiableCOSDictionary.Clear,
      null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.RemoveItem(global::DripSharp.PdfCarton.Cos.COSName.A), null);
    global::DripSharp.PdfCarton.Cos.COSDictionary cosDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.AddAll(cosDictionary), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetFlag(global::DripSharp.PdfCarton.Cos.COSName.A, 0, true),
      null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => ((global::DripSharp.PdfCarton.Cos.COSUpdateInfo)(unmodifiableCOSDictionary)).SetNeedToBeUpdated(true),
      null);
  }

  internal virtual void TestSetItem() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetItem(global::DripSharp.PdfCarton.Cos.COSName.A,
      global::DripSharp.PdfCarton.Cos.COSName.A), null);
    global::DripSharp.PdfCarton.PdModel.Font.Encodings.Encoding standardEncoding
      = global::DripSharp.PdfCarton.PdModel.Font.Encodings.Encoding.GetInstance(global::DripSharp.PdfCarton.Cos.COSName.StandardEncoding);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetItem(global::DripSharp.PdfCarton.Cos.COSName.A,
      standardEncoding), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetItem(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), global::DripSharp.PdfCarton.Cos.COSName.A), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetItem(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), standardEncoding), null);
  }

  internal virtual void TestSetBoolean() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetBoolean(global::DripSharp.PdfCarton.Cos.COSName.A, true),
      null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetBoolean(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), true), null);
  }

  internal virtual void TestSetName() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetName(global::DripSharp.PdfCarton.Cos.COSName.A,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "A")), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "A")), null);
  }

  internal virtual void TestSetDate() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::System.DateTimeOffset? calendar = global::System.DateTimeOffset.Now;
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetDate(global::DripSharp.PdfCarton.Cos.COSName.A, calendar),
      null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetDate(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), calendar), null);
  }

  internal virtual void TestSetEmbeddedDate() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::System.DateTimeOffset? calendar = global::System.DateTimeOffset.Now;
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetEmbeddedDate(global::DripSharp.PdfCarton.Cos.COSName.Params,
      global::DripSharp.PdfCarton.Cos.COSName.A, calendar), null);
  }

  internal virtual void TestSetString() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetString(global::DripSharp.PdfCarton.Cos.COSName.A,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "A")), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "A")), null);
  }

  internal virtual void TestSetEmbeddedString() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetEmbeddedString(global::DripSharp.PdfCarton.Cos.COSName.Params,
      global::DripSharp.PdfCarton.Cos.COSName.A,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "A")), null);
  }

  internal virtual void TestSetInt() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetInt(global::DripSharp.PdfCarton.Cos.COSName.A, 0), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetInt(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), 0), null);
  }

  internal virtual void TestSetEmbeddedInt() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetEmbeddedInt(global::DripSharp.PdfCarton.Cos.COSName.Params,
      global::DripSharp.PdfCarton.Cos.COSName.A, 0), null);
  }

  internal virtual void TestSetLong() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetLong(global::DripSharp.PdfCarton.Cos.COSName.A, (long)(0)),
      null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetLong(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), (long)(0)), null);
  }

  internal virtual void TestSetFloat() {
    global::DripSharp.PdfCarton.Cos.COSDictionary unmodifiableCOSDictionary
      = new global::DripSharp.PdfCarton.Cos.COSDictionary().AsUnmodifiableDictionary();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetFloat(global::DripSharp.PdfCarton.Cos.COSName.A, (float)(0)),
      null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => unmodifiableCOSDictionary.SetFloat(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "A"), (float)(0)), null);
  }

  [Xunit.Fact]
  public void __Upstream_0176883608_e862db543f636ca0() {
    try {
      this.TestSetBoolean();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3739388478_b688b3b08b8eddc2() {
    try {
      this.TestSetDate();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1852519400_dab27b91e3fa617a() {
    try {
      this.TestSetEmbeddedDate();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2137973877_cac8b26f93fa8876() {
    try {
      this.TestSetEmbeddedInt();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2601614795_7216e7e68552457d() {
    try {
      this.TestSetEmbeddedString();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4254063052_ee39f608d799b979() {
    try {
      this.TestSetFloat();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3861408607_65fc66c5ada0a3c4() {
    try {
      this.TestSetInt();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3739555235_cda42010b550955b() {
    try {
      this.TestSetItem();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3739640076_7365be0117aeb8cc() {
    try {
      this.TestSetLong();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3739686171_f784745f02296860() {
    try {
      this.TestSetName();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3406599841_1f2a02dcb1231ace() {
    try {
      this.TestSetString();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4197954478_95aac2f4fe04f641() {
    try {
      this.TestUnmodifiableCOSDictionary();
    } finally {
    }
  }
}
