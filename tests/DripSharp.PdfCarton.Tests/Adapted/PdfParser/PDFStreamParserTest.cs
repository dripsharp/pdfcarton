// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdfParser;

public class PDFStreamParserTest {
  internal virtual void TestInlineImages() {
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI Q"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI EMC"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI Q "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI EMC "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI  Q"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI  EMC"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI  Q "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI  EMC "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI \u0000Q"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI Q                             "),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI EMC                           "),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage1op(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"));
    this.TestInlineImage1op(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI                               "),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI                               Q "),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI                               EMC "),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI                               Q"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12345EI                               EMC"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12345"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage1op(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"));
    this.TestInlineImage1op(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"));
    this.TestInlineImage1op(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EIQEI"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5EIQ"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EIQEI Q"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5EIQ"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI Q"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI Q "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI EMC"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI EMC "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI                                Q"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI                                Q "),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI                                EMC"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI                                EMC "),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "12EI5"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI       EMC "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI        EMC "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI         EMC "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI          EMC "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "EMC"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI       Q   "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI        Q   "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI         Q   "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
    this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "ID\n12EI5EI          Q   "), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "12EI5"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "Q"));
  }

  internal virtual void TestNestedBI() {
    global::System.IO.IOException ex
      = global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => this.TestInlineImage2ops(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "BI/IB/IB BI/ BI"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", ""),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "")), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("Nested '",
      global::DripSharp.PdfCarton.ContentStream.Operators.OperatorName.BeginInlineImage),
      "' operator not allowed at offset 11, first: 2"),
      global::DripSharp.Runtime.JavaCompat.ExceptionMessage(ex), null);
  }

  private void TestInlineImage2ops(string s, string imageDataString, string opName) {
    global::System.Collections.Generic.IList<object> tokens
      = this.ParseTokenString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", s));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(tokens), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.ContentStream.Operators.OperatorName.BeginInlineImageData,
      ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
      0)!)).GetName(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(imageDataString.Length,
      ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
      0)!)).GetImageData().Length, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.StringGetBytes(imageDataString,
      global::System.Text.Encoding.UTF8),
      ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
      0)!)).GetImageData(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(opName,
      ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
      1)!)).GetName(), null);
  }

  private void TestInlineImage1op(string s, string imageDataString) {
    global::System.Collections.Generic.IList<object> tokens
      = this.ParseTokenString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", s));
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(tokens), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.ContentStream.Operators.OperatorName.BeginInlineImageData,
      ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
      0)!)).GetName(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(imageDataString.Length,
      ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
      0)!)).GetImageData().Length, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.StringGetBytes(imageDataString,
      global::System.Text.Encoding.UTF8),
      ((global::DripSharp.PdfCarton.ContentStream.Operators.Operator)(global::DripSharp.Runtime.JavaCompat.ListGet(tokens,
      0)!)).GetImageData(), null);
  }

  private global::System.Collections.Generic.IList<object> ParseTokenString(string s) {
    global::DripSharp.PdfCarton.PdfParser.PDFStreamParser pdfStreamParser
      = new global::DripSharp.PdfCarton.PdfParser.PDFStreamParser(global::DripSharp.Runtime.JavaCompat.StringGetBytes(s,
      global::System.Text.Encoding.UTF8));
    return pdfStreamParser.Parse();
  }

  [Xunit.Fact]
  public void __Upstream_3271182371_e76ea85cd58becda() {
    try {
      this.TestInlineImages();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4143578672_8f2059ed4a4161e4() {
    try {
      this.TestNestedBI();
    } finally {
    }
  }
}
