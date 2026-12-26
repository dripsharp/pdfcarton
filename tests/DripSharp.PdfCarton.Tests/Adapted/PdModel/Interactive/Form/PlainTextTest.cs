// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PlainTextTest {
  internal virtual void CharacterCR() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText text
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "CR\rCR"));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(text.GetParagraphs()), null);
  }

  internal virtual void CharacterLF() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText text
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "LF\nLF"));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(text.GetParagraphs()), null);
  }

  internal virtual void CharacterCRLF() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText text
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "CRLF\r\nCRLF"));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(text.GetParagraphs()), null);
  }

  internal virtual void CharacterLFCR() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText text
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "LFCR\n\rLFCR"));
    global::DripSharp.Testing.JavaAssertions.Equal(3,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(text.GetParagraphs()), null);
  }

  internal virtual void CharacterUnicodeLinebreak() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText text
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "linebreak\u2028linebreak"));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(text.GetParagraphs()), null);
  }

  internal virtual void CharacterUnicodeParagraphbreak() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText text
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PlainText(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "paragraphbreak\u2029paragraphbreak"));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(text.GetParagraphs()), null);
  }

  [Xunit.Fact]
  public void __Upstream_2100927832_e609725779b62c45() {
    try {
      this.CharacterCR();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0357019858_becd24d18ed5c443() {
    try {
      this.CharacterCRLF();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2100928099_8a055db474fe95f1() {
    try {
      this.CharacterLF();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0357276178_34d3596e33774eb1() {
    try {
      this.CharacterLFCR();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1456970871_33ecc7a88cca73a6() {
    try {
      this.CharacterUnicodeLinebreak();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1964055781_48b0b5ad9f4a984c() {
    try {
      this.CharacterUnicodeParagraphbreak();
    } finally {
    }
  }
}
