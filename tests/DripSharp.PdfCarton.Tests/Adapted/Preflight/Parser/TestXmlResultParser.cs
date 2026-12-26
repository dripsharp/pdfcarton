// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Xml;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Preflight.Parser;

public class TestXmlResultParser {
    public const string ErrorCode = "000";

    protected internal readonly XmlResultParser Parser = new XmlResultParser();

    protected internal XmlDocument Document = null;

    protected internal XmlElement Preflight = null;

    protected internal JavaTestXPath Xpath = null;

    public virtual void Before() {
        this.Document = new XmlDocument();
        this.Preflight = this.Parser.GenerateResponseSkeleton(this.Document, "myname", 14);
        this.Xpath = JavaTestXPathFactory.Instance.NewXPath();
    }

    internal virtual void TestOneError() {
        var result = new ValidationResult(false);
        result.AddError(new ValidationResult.ValidationError("7"));
        this.Parser.CreateResponseWithError(this.Document, "pdftype", result, this.Preflight);
        JavaAssertions.NotNull(
            this.Xpath.Evaluate("errors[@count='1']", this.Preflight, JavaTestXPathConstants.NODE),
            null
        );
        var nl = (XmlNodeList)
            this.Xpath.Evaluate(
                Support.TestPath("preflight", "errors/error[@count='1']"),
                this.Preflight,
                JavaTestXPathConstants.NODESET
            );
        JavaAssertions.Equal(1, nl.Count, null);
    }

    internal virtual void TestTwoError() {
        var result = new ValidationResult(false);
        result.AddError(new ValidationResult.ValidationError("7"));
        result.AddError(
            new ValidationResult.ValidationError(Support.TestPath("preflight", ErrorCode))
        );
        this.Parser.CreateResponseWithError(this.Document, "pdftype", result, this.Preflight);
        JavaAssertions.NotNull(
            this.Xpath.Evaluate("errors[@count='2']", this.Preflight, JavaTestXPathConstants.NODE),
            null
        );
        var nl = (XmlNodeList)
            this.Xpath.Evaluate(
                Support.TestPath("preflight", "errors/error[@count='1']"),
                this.Preflight,
                JavaTestXPathConstants.NODESET
            );
        JavaAssertions.Equal(2, nl.Count, null);
    }

    internal virtual void TestSameErrorTwice() {
        var result = new ValidationResult(false);
        result.AddError(
            new ValidationResult.ValidationError(Support.TestPath("preflight", ErrorCode))
        );
        result.AddError(
            new ValidationResult.ValidationError(Support.TestPath("preflight", ErrorCode))
        );
        this.Parser.CreateResponseWithError(this.Document, "pdftype", result, this.Preflight);
        JavaAssertions.NotNull(
            this.Xpath.Evaluate("errors[@count='2']", this.Preflight, JavaTestXPathConstants.NODE),
            null
        );
        JavaAssertions.NotNull(
            this.Xpath.Evaluate(
                Support.TestPath("preflight", "errors/error[@count='2']"),
                this.Preflight,
                JavaTestXPathConstants.NODE
            ),
            null
        );
        var code = (XmlElement)
            this.Xpath.Evaluate(
                Support.TestPath("preflight", "errors/error[@count='2']/code"),
                this.Preflight,
                JavaTestXPathConstants.NODE
            );
        JavaAssertions.NotNull(code, null);
        JavaAssertions.Equal(ErrorCode, code.InnerText, null);
    }

    internal virtual void TestSameCodeWithDifferentMessages() {
        var result = new ValidationResult(false);
        result.AddError(
            new ValidationResult.ValidationError(
                Support.TestPath("preflight", ErrorCode),
                "message 1"
            )
        );
        result.AddError(
            new ValidationResult.ValidationError(
                Support.TestPath("preflight", ErrorCode),
                "message 2"
            )
        );
        this.Parser.CreateResponseWithError(this.Document, "pdftype", result, this.Preflight);
        JavaAssertions.NotNull(
            this.Xpath.Evaluate("errors[@count='2']", this.Preflight, JavaTestXPathConstants.NODE),
            null
        );
        var nl = (XmlNodeList)
            this.Xpath.Evaluate(
                Support.TestPath("preflight", "errors/error[@count='1']"),
                this.Preflight,
                JavaTestXPathConstants.NODESET
            );
        JavaAssertions.Equal(2, nl.Count, null);
    }

    [Xunit.Fact]
    public void __Upstream_0545208820_85a052d553baad60() {
        Before();
        try {
            TestOneError();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0216314714_6b7d89195abeab06() {
        Before();
        try {
            TestSameCodeWithDifferentMessages();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3896251960_2625dc07c4180c9b() {
        Before();
        try {
            TestSameErrorTwice();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0353215950_b37bdf9806cf14fc() {
        Before();
        try {
            TestTwoError();
        } finally { }
    }
}
