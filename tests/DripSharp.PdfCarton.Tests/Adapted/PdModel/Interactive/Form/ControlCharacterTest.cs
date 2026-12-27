// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class ControlCharacterTest : System.IDisposable {
    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    const string NAME_OF_PDF = "ControlCharacters.pdf";

    PDDocument document = null;

    PDAcroForm acroForm = null;

    public ControlCharacterTest() {
        SetUp();
    }

    public void Dispose() {
        TearDown();
    }

    internal virtual void SetUp() {
        this.document =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.acroForm = this.document.DocumentCatalog.AcroForm;
    }

    [Fact]
    public void CharacterNUL() {
        var field = this.acroForm.GetField("pdfbox-nul");
        JavaAssertions.Throws<ArgumentException>(() => field.SetValue("NUL\u0000NUL"), null);
    }

    [Fact]
    public void CharacterTAB() {
        var field = this.acroForm.GetField("pdfbox-tab");
        field.SetValue("TAB\tTAB");
        var pdfboxValues = TestUtils.GetStringsFromStream(field);
        JavaCompat.ForEach(pdfboxValues, (token) => JavaAssertions.Equal("TAB", token, null));
    }

    static IEnumerable<object[]> ProvideParameters() {
        return JavaCompat.StreamOf(
            new object[] { "space", "SPACE SPACE" },
            new object[] { "cr", "CR\rCR" },
            new object[] { "lf", "LF\nLF" },
            new object[] { "crlf", "CRLF\r\nCRLF" },
            new object[] { "lfcr", "LFCR\n\rLFCR" },
            new object[] { "linebreak", "linebreak\u2028linebreak" },
            new object[] { "paragraphbreak", "paragraphbreak\u2029paragraphbreak" }
        );
    }

    [Theory]
    [MemberData(nameof(TestCharacterData))]
    public void TestCharacter(string nameSuffix, string value) {
        var field = this.acroForm.GetField(Support.TestPath("pdfbox", $"pdfbox-{nameSuffix}"));
        field.SetValue(Support.TestPath("pdfbox", value));
        var pdfboxValues = TestUtils.GetStringsFromStream(field);
        var acrobatValues = TestUtils.GetStringsFromStream(
            this.acroForm.GetField(Support.TestPath("pdfbox", $"acrobat-{nameSuffix}"))
        );
        JavaAssertions.Equal(pdfboxValues, acrobatValues, null);
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    public static IEnumerable<object[]> TestCharacterData() {
        foreach (var value in ProvideParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<string>(row[1]),
            };
        }
    }
}
