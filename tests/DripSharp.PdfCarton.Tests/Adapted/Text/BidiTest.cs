// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DripSharp.PdfCarton.Text;

public class BidiTest {
    static readonly ILogger LOG = NullLogger.Instance;

    static readonly JavaFile IN_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/text/"));

    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));

    const string NAME_OF_PDF = "BidiSample.pdf";

    const string ENCODING = "UTF-8";

    PDDocument document = null;

    PDFTextStripper stripper = null;

    internal virtual void SetUp() {
        JavaCompat.CreateDirectories(JavaCompat.FileToPath(OUT_DIR));
        this.document =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.stripper = new PDFTextStripper();
        this.stripper.LineSeparator = "\n";
    }

    internal virtual void TestSorted() {
        var testFile = JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF));
        DoTestFile(testFile, OUT_DIR, false, true);
    }

    internal virtual void TestNotSorted() {
        var testFile = JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF));
        DoTestFile(testFile, OUT_DIR, false, false);
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    void DoTestFile(JavaFile inFile, JavaFile outDir, bool bLogResult, bool bSort) {
        if (bSort) {
            LOG.LogInformation("Preparing to parse {InFileName} for sorted test", inFile.Name);
        } else {
            LOG.LogInformation("Preparing to parse {InFileName} for standard test", inFile.Name);
        }
        JavaFile outFile;
        JavaFile expectedFile;
        if (bSort) {
            outFile = JavaCompat.NewJavaFile(
                outDir,
                Support.TestPath("pdfbox", $"{inFile.Name}-sorted.txt")
            );
            expectedFile = JavaCompat.NewJavaFile(
                Support.ParentFile(inFile),
                Support.TestPath("pdfbox", $"{inFile.Name}-sorted.txt")
            );
        } else {
            outFile =
                JavaCompat.NewJavaFile(outDir, Support.TestPath("pdfbox", $"{inFile.Name}.txt"));
            expectedFile = JavaCompat.NewJavaFile(
                Support.ParentFile(inFile),
                Support.TestPath("pdfbox", $"{inFile.Name}.txt")
            );
        }
        using (var os = JavaCompat.OpenFileOutput(outFile))
        using (TextWriter writer = new StreamWriter(
            os,
            Support.EncodingByName(Support.TestPath("pdfbox", ENCODING)),
            1024,
            false
        )) {
            this.stripper.SortByPosition = bSort;
            this.stripper.WriteText(this.document, writer);
        }
        if (bLogResult) {
            LOG.LogInformation("Text for {InFileName}:", inFile.Name);
            LOG.LogInformation("{Text}", this.stripper.GetText(this.document));
        }
        if (!File.Exists(expectedFile.FullName)) {
            JavaAssertions.Fail("Assertion failed.");
            return;
        }
        using (var expectedReader = new JavaLineNumberReader(
            Support.NewInputStreamReader(
                JavaCompat.OpenFileInput(expectedFile),
                Support.TestPath("pdfbox", ENCODING)
            )
        ))
        using (var actualReader = new JavaLineNumberReader(
            Support.NewInputStreamReader(
                JavaCompat.OpenFileInput(outFile),
                Support.TestPath("pdfbox", ENCODING)
            )
        )) {
            while (true) {
                var expectedLine = expectedReader.ReadLine();
                while (expectedLine != null && JavaCompat.StringTrim(expectedLine).Length == 0) {
                    expectedLine = expectedReader.ReadLine();
                }
                var actualLine = actualReader.ReadLine();
                while (actualLine != null && JavaCompat.StringTrim(actualLine).Length == 0) {
                    actualLine = actualReader.ReadLine();
                }
                if (!StringsEqual(
                    Support.TestPath("pdfbox", expectedLine),
                    Support.TestPath("pdfbox", actualLine)
                )) {
                    JavaAssertions.Fail("Assertion failed.");
                }
                if (expectedLine == null || actualLine == null) {
                    break;
                }
            }
        }
    }

    bool StringsEqual(string expected, string actual) {
        bool equals = true;
        if (expected == null && actual == null) {
            return true;
        } else {
            if (expected != null && actual != null) {
                expected = JavaCompat.StringTrim(expected);
                actual = JavaCompat.StringTrim(actual);
                var expectedArray = expected.ToCharArray();
                var actualArray = actual.ToCharArray();
                int expectedIndex = 0;
                int actualIndex = 0;
                while (expectedIndex < expectedArray.Length && actualIndex < actualArray.Length) {
                    if ((int)expectedArray[expectedIndex] != (int)actualArray[actualIndex]) {
                        equals = false;
                        LOG.LogWarning(
                            "Lines differ at index expected:{ExpectedIndex}-{ExpectedArray} actual:{ActualIndex}-{ActualArray}",
                            expectedIndex,
                            (int)expectedArray[expectedIndex],
                            actualIndex,
                            (int)actualArray[actualIndex]
                        );
                        break;
                    }
                    expectedIndex = SkipWhitespace(expectedArray, expectedIndex);
                    actualIndex = SkipWhitespace(actualArray, actualIndex);
                    expectedIndex++;
                    actualIndex++;
                }
                if (equals) {
                    if (expectedIndex != expectedArray.Length) {
                        equals = false;
                        LOG.LogWarning("Expected line is longer at:{ExpectedIndex}", expectedIndex);
                    }
                    if (actualIndex != actualArray.Length) {
                        equals = false;
                        LOG.LogWarning("Actual line is longer at:{ActualIndex}", actualIndex);
                    }
                }
            } else {
                equals = (expected == null
                        && actual != null
                        && JavaCompat.StringTrim(actual).Length == 0
                    )
                    || (actual == null
                        && expected != null
                        && JavaCompat.StringTrim(expected).Length == 0
                    );
            }
        }
        return equals;
    }

    int SkipWhitespace(char[] array, int index) {
        if ((int)array[index] == (int)' ' || (int)array[index] > 256) {
            while (index < array.Length && ((int)array[index] == (int)' ' || (int)array[index] > 256)) {
                index++;
            }
            index--;
        }
        return index;
    }

    [Xunit.Fact]
    public void __Upstream_4097564414_9fd6dec80f016149() {
        SetUp();
        try {
            TestNotSorted();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3870625263_2da028b332e062ae() {
        SetUp();
        try {
            TestSorted();
        } finally {
            TearDown();
        }
    }
}
