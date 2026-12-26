// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PlainTextTest {
    internal virtual void CharacterCR() {
        var text = new PlainText("CR\rCR");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    internal virtual void CharacterLF() {
        var text = new PlainText("LF\nLF");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    internal virtual void CharacterCRLF() {
        var text = new PlainText("CRLF\r\nCRLF");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    internal virtual void CharacterLFCR() {
        var text = new PlainText("LFCR\n\rLFCR");
        JavaAssertions.Equal(3, text.Paragraphs.Count, null);
    }

    internal virtual void CharacterUnicodeLinebreak() {
        var text = new PlainText("linebreak\u2028linebreak");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    internal virtual void CharacterUnicodeParagraphbreak() {
        var text = new PlainText("paragraphbreak\u2029paragraphbreak");
        JavaAssertions.Equal(2, text.Paragraphs.Count, null);
    }

    [Xunit.Fact]
    public void __Upstream_2100927832_e609725779b62c45() {
        try {
            CharacterCR();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0357019858_becd24d18ed5c443() {
        try {
            CharacterCRLF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2100928099_8a055db474fe95f1() {
        try {
            CharacterLF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0357276178_34d3596e33774eb1() {
        try {
            CharacterLFCR();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1456970871_33ecc7a88cca73a6() {
        try {
            CharacterUnicodeLinebreak();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1964055781_48b0b5ad9f4a984c() {
        try {
            CharacterUnicodeParagraphbreak();
        } finally { }
    }
}
