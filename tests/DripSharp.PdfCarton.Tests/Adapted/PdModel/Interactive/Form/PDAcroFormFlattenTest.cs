// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDAcroFormFlattenTest {
    static readonly JavaFile IN_DIR;

    static readonly JavaFile OUT_DIR;

    internal static void SetUp() {
        Support.Mkdirs(IN_DIR);
        Support.Mkdirs(OUT_DIR);
    }

    internal virtual void TestFlatten(string sourceUrl, string targetFileName) {
        FlattenAndCompare(
            Support.TestPath("pdfbox", sourceUrl),
            Support.TestPath("pdfbox", targetFileName)
        );
    }

    internal virtual void FlattenSingleField() {
        string filename =
            "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form/MultilineFields.pdf";
        var document = Loader.LoadPDF(Support.TestFile(Support.TestPath("pdfbox", filename)));
        var acroForm = document.DocumentCatalog.AcroForm;
        var numFieldsBefore = acroForm.Fields.Count;
        IList<PDField> toBeFlattened = new List<PDField>();
        var field = (PDTextField)acroForm.GetField("AlignLeft-Filled");
        toBeFlattened.Add(field);
        acroForm.Flatten(toBeFlattened, false);
        JavaAssertions.Equal(
            numFieldsBefore,
            acroForm.Fields.Count + 1,
            "the number of form fields shall be reduced by one"
        );
        JavaAssertions.Null(
            acroForm.GetField("AlignLeft-Filled"),
            "the flattened field shall no longer exist"
        );
    }

    internal virtual void FlattenTestPDFBOX5254() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/13005793/f1040sb%20test.pdf";
        string targetFileName = "PDFBOX-4889-5254.pdf";
        GenerateSamples(
            Support.TestPath("pdfbox", sourceUrl),
            Support.TestPath("pdfbox", targetFileName)
        );
        var inputFile = JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", targetFileName));
        var outputFile =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", targetFileName));
        using (var testPdf = Loader.LoadPDF(inputFile)) {
            testPdf.DocumentCatalog.AcroForm.Flatten();
            testPdf.IsAllSecurityToBeRemoved = true;
            testPdf.Save(outputFile);
            JavaAssertions.True(
                testPdf.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null).Fields.Count == 0,
                null
            );
            JavaAssertions.Equal(72, testPdf.GetPage(0).Annotations.Count, null);
        }
        if (!TestPDFToImage.DoTestFile(
            outputFile,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            JavaAssertions.Fail("Assertion failed.");
        } else {
            RemoveAllRenditions(inputFile);
            JavaCompat.FileDelete(inputFile);
            JavaCompat.FileDelete(outputFile);
        }
    }

    internal virtual void FlattenTestPDFBOX5225() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/13027311/SourceFailure.pdf";
        string targetFileName = "PDFBOX-5225.pdf";
        GenerateSamples(
            Support.TestPath("pdfbox", sourceUrl),
            Support.TestPath("pdfbox", targetFileName)
        );
        var inputFile = JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", targetFileName));
        var outputFile =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", targetFileName));
        using (var testPdf = Loader.LoadPDF(inputFile)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            IList<PDField> list = new List<PDField>();
            list.Add(acroForm.GetField("VN_NAME"));
            acroForm.Flatten(list, false);
            testPdf.IsAllSecurityToBeRemoved = true;
            testPdf.Save(outputFile);
            int count = 0;
            var iterator = acroForm.FieldTree.Iterator();
            while (iterator.HasNext) {
                iterator.Next();
                ++count;
            }
            JavaAssertions.Equal(76, count, null);
            JavaAssertions.Equal(59, testPdf.GetPage(0).Annotations.Count, null);
        }
        if (!TestPDFToImage.DoTestFile(
            outputFile,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            Support.ErrorStream.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(outputFile)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        } else {
            RemoveAllRenditions(inputFile);
            JavaCompat.FileDelete(inputFile);
            JavaCompat.FileDelete(outputFile);
        }
    }

    static void FlattenAndCompare(string sourceUrl, string targetFileName) {
        GenerateSamples(
            Support.TestPath("pdfbox", sourceUrl),
            Support.TestPath("pdfbox", targetFileName)
        );
        var inputFile = JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", targetFileName));
        var outputFile =
            JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", targetFileName));
        using (var testPdf = Loader.LoadPDF(inputFile)) {
            testPdf.DocumentCatalog.AcroForm.Flatten();
            testPdf.IsAllSecurityToBeRemoved = true;
            JavaAssertions.True(testPdf.DocumentCatalog.AcroForm.Fields.Count == 0, null);
            testPdf.Save(outputFile);
        }
        if (!TestPDFToImage.DoTestFile(
            outputFile,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            JavaAssertions.Fail("Assertion failed.");
        } else {
            RemoveAllRenditions(inputFile);
            JavaCompat.FileDelete(inputFile);
            JavaCompat.FileDelete(outputFile);
        }
    }

    static void GenerateSamples(string sourceUrl, string targetFile) {
        GetFromUrl(Support.TestPath("pdfbox", sourceUrl), Support.TestPath("pdfbox", targetFile));
        var file = JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", targetFile));
        using (var document = Loader.LoadPDF(file, (string)null)) {
            var outputPrefix = $"{JavaCompat.FileGetAbsolutePath(IN_DIR)}/{file.Name}-";
            var numPages = document.NumberOfPages;
            var renderer = new PDFRenderer(document);
            for (int i = 0; i < numPages; i++) {
                var fileName = $"{outputPrefix}{i + 1}.png";
                var image = renderer.RenderImageWithDPI(i, 96);
                Support.WriteImage(
                    image,
                    "PNG",
                    Support.TestFile(Support.TestPath("pdfbox", fileName))
                );
            }
        }
    }

    static void GetFromUrl(string sourceUrl, string targetFile) {
        using (var @is =
            JavaCompat.OpenUrlStream(JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl)))
        ) {
            JavaCompat.Copy(
                @is,
                JavaCompat.FileToPath(
                    JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", targetFile))
                ),
                new object()
            );
        }
    }

    static void RemoveAllRenditions(JavaFile inputFile) {
        var testFiles = Support.ListFiles(
            Support.ParentFile(inputFile),
            (dir, name) => name.StartsWith(
                    Support.TestPath("pdfbox", inputFile.Name),
                    StringComparison.Ordinal
                )
                && name
                    .ToLowerInvariant()
                    .EndsWith(Support.TestPath("pdfbox", ".png"), StringComparison.Ordinal)
        );
        JavaCompat.ForEach(
            JavaCompat.StreamOf(testFiles),
            (value0) => { JavaCompat.FileDelete(value0); }
        );
    }

    [Xunit.Fact]
    public void __Upstream_3301782766_2340da1c5ab40918() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            FlattenSingleField();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3613570543_873443f1a49c2a3a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            FlattenTestPDFBOX5225();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3613570635_5f75f6f9ab2c5dae() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            FlattenTestPDFBOX5254();
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12682897/FormI-9-English.pdf",
        "FormI-9-English.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12689788/test.pdf",
        "test-2586.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12792007/hidden_fields.pdf",
        "hidden_fields.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12816014/Signed-Document-1.pdf",
        "Signed-Document-1.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12816016/Signed-Document-2.pdf",
        "Signed-Document-2.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12821307/Signed-Document-3.pdf",
        "Signed-Document-3.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12821308/Signed-Document-4.pdf",
        "Signed-Document-4.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12986337/stenotypeTest-3_rotate_no_flatten.pdf",
        "PDFBOX-4693-filled.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/12994791/flatten.pdf",
        "PDFBOX-4788.pdf"
    )]
    [Xunit.InlineData(
        "https://issues.apache.org/jira/secure/attachment/13011410/PDFBOX-4955.pdf",
        "PDFBOX-4955.pdf"
    )]
    public void __Upstream_0976080146_e549fbc04dc67b2c(string sourceUrl, string targetFileName) {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestFlatten(sourceUrl, targetFileName);
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static PDAcroFormFlattenTest() {
        IN_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/flatten/in"));
        OUT_DIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output/flatten/out"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
