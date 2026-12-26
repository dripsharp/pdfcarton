// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfParser;

public class PDFStreamParserTest {
    internal virtual void TestInlineImages() {
        TestInlineImage2ops("ID\n12345EI Q", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI EMC", "12345", "EMC");
        TestInlineImage2ops("ID\n12345EI Q ", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI EMC ", "12345", "EMC");
        TestInlineImage2ops("ID\n12345EI  Q", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI  EMC", "12345", "EMC");
        TestInlineImage2ops("ID\n12345EI  Q ", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI  EMC ", "12345", "EMC");
        TestInlineImage2ops("ID\n12345EI \u0000Q", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI Q                             ", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI EMC                           ", "12345", "EMC");
        TestInlineImage1op("ID\n12345EI", "12345");
        TestInlineImage1op("ID\n12345EI                               ", "12345");
        TestInlineImage2ops("ID\n12345EI                               Q ", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI                               EMC ", "12345", "EMC");
        TestInlineImage2ops("ID\n12345EI                               Q", "12345", "Q");
        TestInlineImage2ops("ID\n12345EI                               EMC", "12345", "EMC");
        TestInlineImage1op("ID\n12EI5EI", "12EI5");
        TestInlineImage1op("ID\n12EI5EI ", "12EI5");
        TestInlineImage1op("ID\n12EI5EIQEI", "12EI5EIQ");
        TestInlineImage2ops("ID\n12EI5EIQEI Q", "12EI5EIQ", "Q");
        TestInlineImage2ops("ID\n12EI5EI Q", "12EI5", "Q");
        TestInlineImage2ops("ID\n12EI5EI Q ", "12EI5", "Q");
        TestInlineImage2ops("ID\n12EI5EI EMC", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI EMC ", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI                                Q", "12EI5", "Q");
        TestInlineImage2ops("ID\n12EI5EI                                Q ", "12EI5", "Q");
        TestInlineImage2ops("ID\n12EI5EI                                EMC", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI                                EMC ", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI       EMC ", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI        EMC ", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI         EMC ", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI          EMC ", "12EI5", "EMC");
        TestInlineImage2ops("ID\n12EI5EI       Q   ", "12EI5", "Q");
        TestInlineImage2ops("ID\n12EI5EI        Q   ", "12EI5", "Q");
        TestInlineImage2ops("ID\n12EI5EI         Q   ", "12EI5", "Q");
        TestInlineImage2ops("ID\n12EI5EI          Q   ", "12EI5", "Q");
    }

    internal virtual void TestNestedBI() {
        var ex = JavaAssertions.Throws<IOException>(
            () => TestInlineImage2ops(Support.TestPath("pdfbox", "BI/IB/IB BI/ BI"), "", ""),
            null
        );
        JavaAssertions.Equal(
            $"Nested '{OperatorName.BeginInlineImage}' operator not allowed at offset 11, first: 2",
            ex.Message,
            null
        );
    }

    void TestInlineImage2ops(string s, string imageDataString, string opName) {
        var tokens = ParseTokenString(Support.TestPath("pdfbox", s));
        JavaAssertions.Equal(2, tokens.Count, null);
        JavaAssertions.Equal(OperatorName.BeginInlineImageData, ((Operator)tokens[0]).Name, null);
        JavaAssertions.Equal(imageDataString.Length, ((Operator)tokens[0]).ImageData.Length, null);
        JavaAssertions.Equal(
            JavaCompat.StringGetBytes(imageDataString, Encoding.UTF8),
            ((Operator)tokens[0]).ImageData,
            null
        );
        JavaAssertions.Equal(opName, ((Operator)tokens[1]).Name, null);
    }

    void TestInlineImage1op(string s, string imageDataString) {
        var tokens = ParseTokenString(Support.TestPath("pdfbox", s));
        JavaAssertions.Equal(1, tokens.Count, null);
        JavaAssertions.Equal(OperatorName.BeginInlineImageData, ((Operator)tokens[0]).Name, null);
        JavaAssertions.Equal(imageDataString.Length, ((Operator)tokens[0]).ImageData.Length, null);
        JavaAssertions.Equal(
            JavaCompat.StringGetBytes(imageDataString, Encoding.UTF8),
            ((Operator)tokens[0]).ImageData,
            null
        );
    }

    IList<object> ParseTokenString(string s) {
        var pdfStreamParser = new PDFStreamParser(JavaCompat.StringGetBytes(s, Encoding.UTF8));
        return pdfStreamParser.Parse();
    }

    [Xunit.Fact]
    public void __Upstream_3271182371_e76ea85cd58becda() {
        try {
            TestInlineImages();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4143578672_8f2059ed4a4161e4() {
        try {
            TestNestedBI();
        } finally { }
    }
}
