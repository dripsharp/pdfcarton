// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PlainTextTest {
    [Fact]
    public void CharacterCR() {
        var text = new PlainText("CR\rCR");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    [Fact]
    public void CharacterLF() {
        var text = new PlainText("LF\nLF");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    [Fact]
    public void CharacterCRLF() {
        var text = new PlainText("CRLF\r\nCRLF");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    [Fact]
    public void CharacterLFCR() {
        var text = new PlainText("LFCR\n\rLFCR");
        JavaAssertions.Equal(3, text.Paragraphs.Count, null);
    }

    [Fact]
    public void CharacterUnicodeLinebreak() {
        var text = new PlainText("linebreak\u2028linebreak");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    [Fact]
    public void CharacterUnicodeParagraphbreak() {
        var text = new PlainText("paragraphbreak\u2029paragraphbreak");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }
}
