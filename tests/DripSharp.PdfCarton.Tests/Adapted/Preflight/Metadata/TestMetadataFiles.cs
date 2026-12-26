// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Preflight.Metadata;

public class TestMetadataFiles {
    internal virtual void Validate() {
        string testfileDirectory = "src/test/resources/org/apache/pdfbox/preflight/metadata/";
        var validFile = Support.TestFile(
            Support.TestPath(
                "preflight",
                $"{testfileDirectory}PDFAMetaDataValidationTestTrailingNul.pdf"
            )
        );
        JavaAssertions.True(
            CheckPDF(validFile),
            Support.TestPath(
                "preflight",
                $"Metadata test file {JavaCompat.StringValueOf(validFile)} has to be valid "
            )
        );
        var invalidFile1 = Support.TestFile(
            Support.TestPath(
                "preflight",
                $"{testfileDirectory}PDFAMetaDataValidationTestTrailingSpaces.pdf"
            )
        );
        JavaAssertions.False(
            CheckPDF(invalidFile1),
            Support.TestPath(
                "preflight",
                $"Metadata test file {JavaCompat.StringValueOf(invalidFile1)} has to be invalid "
            )
        );
        var invalidFile2 = Support.TestFile(
            Support.TestPath(
                "preflight",
                $"{testfileDirectory}PDFAMetaDataValidationTestTrailingControlChar.pdf"
            )
        );
        JavaAssertions.False(
            CheckPDF(invalidFile2),
            Support.TestPath(
                "preflight",
                $"Metadata test file {JavaCompat.StringValueOf(invalidFile2)} has to be invalid "
            )
        );
        var invalidFile3 = Support.TestFile(
            Support.TestPath(
                "preflight",
                $"{testfileDirectory}PDFAMetaDataValidationTestMiddleNul.pdf"
            )
        );
        JavaAssertions.False(
            CheckPDF(invalidFile3),
            Support.TestPath(
                "preflight",
                $"Metadata test file {JavaCompat.StringValueOf(invalidFile3)} has to be invalid "
            )
        );
        var invalidFile4 = Support.TestFile(
            Support.TestPath(
                "preflight",
                $"{testfileDirectory}PDFAMetaDataValidationTestMiddleControlChar.pdf"
            )
        );
        JavaAssertions.False(
            CheckPDF(invalidFile4),
            Support.TestPath(
                "preflight",
                $"Metadata test file {JavaCompat.StringValueOf(invalidFile4)} has to be invalid "
            )
        );
    }

    bool CheckPDF(JavaFile pdf) {
        bool testResult = false;
        if (File.Exists(pdf.FullName)) {
            ValidationResult result = null;
            try {
                result = PreflightParser.Validate(pdf);
            } catch (IOException e) {
                JavaAssertions.Fail("Assertion failed.");
            }
            if (result != null) {
                testResult = result.IsValid;
            }
        } else {
            JavaAssertions.Fail("Assertion failed.");
        }
        return testResult;
    }

    [Xunit.Fact]
    public void __Upstream_0726210838_3966aa54e178caab() {
        try {
            Validate();
        } finally { }
    }
}
