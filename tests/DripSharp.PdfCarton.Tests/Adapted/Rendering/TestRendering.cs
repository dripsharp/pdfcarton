// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Rendering;

public class TestRendering {
    const string INPUT_DIR = "src/test/resources/input/rendering";

    const string OUTPUT_DIR = "target/test-output/rendering";

    const int MAX_NUM_FILES = 20;

    static ICollection<object[]> Data() {
        var testFiles = Support.ListFiles(
            Support.TestFile(Support.TestPath("pdfbox", INPUT_DIR)),
            (dir, name) => name.EndsWith(
                    Support.TestPath("pdfbox", ".pdf"),
                    StringComparison.Ordinal
                ) || name.EndsWith(Support.TestPath("pdfbox", ".ai"), StringComparison.Ordinal)
        );
        return JavaCompat.ToListValues(
            JavaCompat.Map(JavaCompat.StreamOf(testFiles), (file) => new object[] { file.Name })
        );
    }

    static ICollection<object[]> DataSubset() {
        var testFiles = Support.ListFiles(
            Support.TestFile(Support.TestPath("pdfbox", INPUT_DIR)),
            (dir, name) => name.EndsWith(
                    Support.TestPath("pdfbox", ".pdf"),
                    StringComparison.Ordinal
                ) || name.EndsWith(Support.TestPath("pdfbox", ".ai"), StringComparison.Ordinal)
        );
        return JavaCompat.ToListValues(
            Support.Limit(
                JavaCompat.Map(
                    JavaCompat.StreamOf(testFiles),
                    (file) => new object[] { file.Name }
                ),
                MAX_NUM_FILES
            )
        );
    }

    internal virtual void Render(string fileName) {
        var file = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", INPUT_DIR),
            Support.TestPath("pdfbox", fileName)
        );
        using (var document = Loader.LoadPDF(file)) {
            var renderer = new PDFRenderer(document);
            JavaAssertions.DoesNotThrow(() => renderer.RenderImage(0), null);
        }
    }

    internal virtual void RenderAndCompare(string fileName) {
        Support.Mkdirs(Support.TestFile(Support.TestPath("pdfbox", OUTPUT_DIR)));
        if (!TestPDFToImage.DoTestFile(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", INPUT_DIR),
                Support.TestPath("pdfbox", fileName)
            ),
            Support.TestPath("pdfbox", INPUT_DIR),
            Support.TestPath("pdfbox", OUTPUT_DIR)
        )) {
            JavaAssertions.Fail("Assertion failed.");
        }
    }

    public static IEnumerable<object[]> __Data_7d79ca178630efaa() {
        foreach (var value in DataSubset()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] { Support.TheoryArgument<string>(row[0]) };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_7d79ca178630efaa))]
    public void __Upstream_1212891542_5147fad8ad619184(string fileName) {
        try {
            Render(fileName);
        } finally { }
    }
}
