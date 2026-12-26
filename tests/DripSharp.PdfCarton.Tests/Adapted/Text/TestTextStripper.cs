// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DripSharp.PdfCarton.Text;

public class TestTextStripper {
    static readonly ILogger log;

    bool bFail;

    static PDFTextStripper stripper = null;

    const string ENCODING = "UTF-8";

    internal static void Init() {
        stripper = new PDFTextStripper();
        stripper.LineSeparator = "\n";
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
                        log.LogWarning(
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
                        log.LogWarning("Expected line is longer at:{ExpectedIndex}", expectedIndex);
                    }
                    if (actualIndex != actualArray.Length) {
                        equals = false;
                        log.LogWarning("Actual line is longer at:{ActualIndex}", actualIndex);
                    }
                    if (expectedArray.Length != actualArray.Length) {
                        equals = false;
                        log.LogWarning(
                            "Expected lines: {ExpectedArrayLength}, actual lines: {ActualArrayLength}",
                            expectedArray.Length,
                            actualArray.Length
                        );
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

    void DoTestFile(JavaFile inFile, JavaFile outDir, bool bLogResult, bool bSort) {
        if (bSort) {
            log.LogInformation("Preparing to parse {InFileName} for sorted test", inFile.Name);
        } else {
            log.LogInformation("Preparing to parse {InFileName} for standard test", inFile.Name);
        }
        JavaCompat.CreateDirectories(JavaCompat.FileToPath(outDir));

        using (var document = Loader.LoadPDF(inFile)) {
            JavaFile outFile;
            JavaFile diffFile;
            JavaFile expectedFile;
            if (bSort) {
                outFile = JavaCompat.NewJavaFile(
                    outDir,
                    Support.TestPath("pdfbox", $"{inFile.Name}-sorted.txt")
                );
                diffFile = JavaCompat.NewJavaFile(
                    outDir,
                    Support.TestPath("pdfbox", $"{inFile.Name}-sorted-diff.txt")
                );
                expectedFile = JavaCompat.NewJavaFile(
                    Support.ParentFile(inFile),
                    Support.TestPath("pdfbox", $"{inFile.Name}-sorted.txt")
                );
            } else {
                outFile = JavaCompat.NewJavaFile(
                    outDir,
                    Support.TestPath("pdfbox", $"{inFile.Name}.txt")
                );
                diffFile = JavaCompat.NewJavaFile(
                    outDir,
                    Support.TestPath("pdfbox", $"{inFile.Name}-diff.txt")
                );
                expectedFile = JavaCompat.NewJavaFile(
                    Support.ParentFile(inFile),
                    Support.TestPath("pdfbox", $"{inFile.Name}.txt")
                );
            }
            JavaCompat.FileDelete(diffFile);
            using (var os = JavaCompat.OpenFileOutput(outFile)) {
                os.WriteByte((byte)239);
                os.WriteByte((byte)187);
                os.WriteByte((byte)191);
                using (TextWriter writer = new StreamWriter(
                    os,
                    Support.EncodingByName(Support.TestPath("pdfbox", ENCODING)),
                    1024,
                    false
                )) {
                    stripper.SortByPosition = bSort;
                    stripper.WriteText(document, writer);
                }
            }
            if (bLogResult) {
                log.LogInformation("Text for {InFileName}:", inFile.Name);
                log.LogInformation("{Text}", stripper.GetText(document));
            }
            if (!File.Exists(expectedFile.FullName)) {
                this.bFail = true;
                log.LogError(
                    "FAILURE: Input verification file: {ExpectedFile} did not exist",
                    JavaCompat.FileGetAbsolutePath(expectedFile)
                );
                return;
            }
            CompareResult(expectedFile, outFile, inFile, bSort, diffFile);
        }
    }

    void CompareResult(
        JavaFile expectedFile,
        JavaFile outFile,
        JavaFile inFile,
        bool bSort,
        JavaFile diffFile
    ) {
        bool localFail = false;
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
                    this.bFail = true;
                    localFail = true;
                    log.LogError(
                        "FAILURE: Line mismatch for file {InFileName} (sort = {BSort}) at expected line: {Value} at actual line: {Value2}\nexpected line was: \"{ExpectedLine}\"\nactual line was:   \"{ActualLine}\"\n",
                        inFile.Name,
                        bSort,
                        0,
                        0,
                        expectedLine,
                        actualLine
                    );
                }
                if (expectedLine == null || actualLine == null) {
                    break;
                }
            }
        }
        if (!localFail) {
            JavaCompat.FileDelete(outFile);
        } else {
            var original = FileToLines(expectedFile);
            var revised = FileToLines(outFile);
            var patch = JavaDiffUtils.Diff(original, revised);
            using (TextWriter diffPS = new StreamWriter(
                diffFile.FullName,
                false,
                Support.EncodingByName(Support.TestPath("pdfbox", ENCODING))
            )) {
                JavaCompat.ForEach(
                    patch.Deltas,
                    (delta) => {
                        if (delta is JavaChangeDelta) {
                            var cdelta = (JavaChangeDelta<string>)delta;
                            diffPS.WriteLine(Support.TestPath("pdfbox", $"Org: {cdelta.Original}"));
                            diffPS.WriteLine(Support.TestPath("pdfbox", $"New: {cdelta.Revised}"));
                            diffPS.WriteLine();
                        } else {
                            if (delta is JavaDeleteDelta) {
                                var ddelta = (JavaDeleteDelta<string>)delta;
                                diffPS.WriteLine(
                                    Support.TestPath("pdfbox", $"Org: {ddelta.Original}")
                                );
                                diffPS.WriteLine(
                                    Support.TestPath("pdfbox", $"New: {ddelta.Revised}")
                                );
                                diffPS.WriteLine();
                            } else {
                                if (delta is JavaInsertDelta) {
                                    var idelta = (JavaInsertDelta<string>)delta;
                                    diffPS.WriteLine(
                                        Support.TestPath("pdfbox", $"Org: {idelta.Original}")
                                    );
                                    diffPS.WriteLine(
                                        Support.TestPath("pdfbox", $"New: {idelta.Revised}")
                                    );
                                    diffPS.WriteLine();
                                } else {
                                    diffPS.WriteLine(delta);
                                }
                            }
                        }
                    }
                );
            }
        }
    }

    static IList<string> FileToLines(JavaFile file) {
        IList<string> lines = new List<string>();
        string line;
        using (var @in = Support.NewInputStreamReader(
            JavaCompat.OpenFileInput(file),
            Support.TestPath("pdfbox", ENCODING)
        )) {
            while ((line = @in.ReadLine()) != null) {
                lines.Add(line);
            }
        }
        return lines;
    }

    int FindOutlineItemDestPageNum(PDDocument doc, PDOutlineItem oi) {
        var pageDest = (PDPageDestination)oi.Destination;
        var indexOfPage = doc.Pages.IndexOf(oi.FindDestinationPage(doc));
        var pageNum = pageDest.RetrievePageNumber();
        JavaAssertions.Equal(indexOfPage, pageNum, null);
        return pageNum;
    }

    internal virtual void TestStripByOutlineItems() {
        var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    ((object)this).GetType(),
                    Support.TestPath("pdfbox", "../pdmodel/with_outline.pdf")
                )
            )
        );
        var outline = doc.DocumentCatalog.DocumentOutline;
        var children = outline.Children();
        var it = JavaCompat.Iterator(children);
        var oi0 = it.Next();
        var oi2 = it.Next();
        var oi3 = it.Next();
        var oi4 = it.Next();
        JavaAssertions.Equal(0, FindOutlineItemDestPageNum(doc, oi0), null);
        JavaAssertions.Equal(2, FindOutlineItemDestPageNum(doc, oi2), null);
        JavaAssertions.Equal(3, FindOutlineItemDestPageNum(doc, oi3), null);
        JavaAssertions.Equal(4, FindOutlineItemDestPageNum(doc, oi4), null);
        var textFull = stripper.GetText(doc);
        JavaAssertions.False(textFull.Length == 0, null);
        var expectedTextFull =
            "First level 1\nFirst level 2\nFist level 3\nSome content\nSome other content\nSecond at level 1\nSecond level 2\nContent\nThird level 1\nThird level 2\nThird level 3\nContent\nFourth level 1\nContent\nContent\n";
        JavaAssertions.Equal(
            expectedTextFull,
            JavaCompat.StringReplaceAll(textFull, "\r", ""),
            null
        );
        stripper.StartBookmark = oi2;
        stripper.EndBookmark = oi3;
        var textoi23 = stripper.GetText(doc);
        JavaAssertions.False(textoi23.Length == 0, null);
        JavaAssertions.NotEqual(textoi23, textFull, null);
        var expectedTextoi23 =
            "Second at level 1\nSecond level 2\nContent\nThird level 1\nThird level 2\nThird level 3\nContent\n";
        JavaAssertions.Equal(
            expectedTextoi23,
            JavaCompat.StringReplaceAll(textoi23, "\r", ""),
            null
        );
        stripper.StartBookmark = (PDOutlineItem)null;
        stripper.EndBookmark = (PDOutlineItem)null;
        stripper.StartPage = 3;
        stripper.EndPage = 4;
        var textp34 = stripper.GetText(doc);
        JavaAssertions.False(textp34.Length == 0, null);
        JavaAssertions.NotEqual(textoi23, textFull, null);
        JavaAssertions.Equal(textoi23, textp34, null);
        stripper.StartBookmark = oi2;
        stripper.EndBookmark = oi2;
        var textoi2 = stripper.GetText(doc);
        JavaAssertions.False(textoi2.Length == 0, null);
        JavaAssertions.NotEqual(textoi2, textoi23, null);
        JavaAssertions.NotEqual(textoi23, textFull, null);
        var expectedTextoi2 = "Second at level 1\nSecond level 2\nContent\n";
        JavaAssertions.Equal(expectedTextoi2, JavaCompat.StringReplaceAll(textoi2, "\r", ""), null);
        stripper.StartBookmark = (PDOutlineItem)null;
        stripper.EndBookmark = (PDOutlineItem)null;
        stripper.StartPage = 3;
        stripper.EndPage = 3;
        var textp3 = stripper.GetText(doc);
        JavaAssertions.False(textp3.Length == 0, null);
        JavaAssertions.NotEqual(textp3, textp34, null);
        JavaAssertions.NotEqual(textoi23, textFull, null);
        JavaAssertions.Equal(textoi2, textp3, null);
        var oiOrphan = new PDOutlineItem();
        stripper.StartBookmark = oiOrphan;
        stripper.EndBookmark = oiOrphan;
        var textOiOrphan = stripper.GetText(doc);
        JavaAssertions.True(textOiOrphan.Length == 0, null);
    }

    void DoTestDir(JavaFile inDir, JavaFile outDir) {
        var testFiles = Support.ListFiles(
            inDir,
            (dir, name) =>
                name.EndsWith(Support.TestPath("pdfbox", ".pdf"), StringComparison.Ordinal)
        );
        foreach (var testFile in testFiles) {
            DoTestFile(testFile, outDir, false, false);
            DoTestFile(testFile, outDir, false, true);
        }
    }

    internal virtual void TestExtract() {
        var filename = JavaCompat.GetProperty(
            Support.TestPath("pdfbox", "org.apache.pdfbox.util.TextStripper.file")
        );
        var inDir = Support.TestFile(Support.TestPath("pdfbox", "src/test/resources/input"));
        var outDir = Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));
        var inDirExt = Support.TestFile(Support.TestPath("pdfbox", "target/test-input-ext"));
        var outDirExt = Support.TestFile(Support.TestPath("pdfbox", "target/test-output-ext"));
        if (filename == null || filename.Length == 0) {
            DoTestDir(inDir, outDir);
            if (File.Exists(inDirExt.FullName)) {
                DoTestDir(inDirExt, outDirExt);
            }
        } else {
            DoTestFile(
                JavaCompat.NewJavaFile(inDir, Support.TestPath("pdfbox", filename)),
                outDir,
                true,
                false
            );
            DoTestFile(
                JavaCompat.NewJavaFile(inDir, Support.TestPath("pdfbox", filename)),
                outDir,
                true,
                true
            );
        }
        if (this.bFail) {
            JavaAssertions.Fail("Assertion failed.");
        }
    }

    internal virtual void TestTabula() {
        var pdfFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "src/test/resources/input"),
            Support.TestPath("pdfbox", "eu-001.pdf")
        );
        var outFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/test-output"),
            Support.TestPath("pdfbox", "eu-001.pdf-tabula.txt")
        );
        var expectedOutFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "src/test/resources/input"),
            Support.TestPath("pdfbox", "eu-001.pdf-tabula.txt")
        );
        var diffFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/test-output"),
            Support.TestPath("pdfbox", "eu-001.pdf-tabula-diff.txt")
        );
        var tabulaDocument = Loader.LoadPDF(pdfFile);
        PDFTextStripper tabulaStripper = new PDFTabulaTextStripper(this);
        using (var os = JavaCompat.OpenFileOutput(outFile)) {
            os.WriteByte((byte)239);
            os.WriteByte((byte)187);
            os.WriteByte((byte)191);
            using (TextWriter writer = new StreamWriter(
                os,
                Support.EncodingByName(Support.TestPath("pdfbox", ENCODING)),
                1024,
                false
            )) {
                tabulaStripper.WriteText(tabulaDocument, writer);
            }
        }
        CompareResult(expectedOutFile, outFile, pdfFile, false, diffFile);
        JavaAssertions.False(this.bFail, null);
    }

    internal class PDFTabulaTextStripper : PDFTextStripper {
        internal PDFTabulaTextStripper(TestTextStripper __outer) {
            this.outer = __outer;
        }

        protected internal override float ComputeFontHeight(PDFont font) {
            var bbox = font.BoundingBox;
            if (bbox.LowerLeftY < short.MinValue) {
                bbox.LowerLeftY = -(bbox.LowerLeftY + 65536);
            }
            var glyphHeight = bbox.Height / 2;
            var fontDescriptor = font.FontDescriptor;
            if (fontDescriptor != null) {
                var capHeight = fontDescriptor.CapHeight;
                if (JavaCompat.CompareFloat(capHeight, 0) != 0
                    && (capHeight < glyphHeight || JavaCompat.CompareFloat(glyphHeight, 0) == 0)
                ) {
                    glyphHeight = capHeight;
                }
                var ascent = fontDescriptor.Ascent;
                var descent = fontDescriptor.Descent;
                if (ascent > 0
                    && descent < 0
                    && ((ascent - descent) / 2 < glyphHeight
                        || JavaCompat.CompareFloat(glyphHeight, 0) == 0
                    )
                ) {
                    glyphHeight = (ascent - descent) / 2;
                }
            }
            float height;
            if (font is PDType3Font) {
                height = (float)font.FontMatrix.TransformPoint(0, glyphHeight).Y;
            } else {
                height = glyphHeight / 1000;
            }
            return height;
        }

        static readonly bool __UpstreamBeforeAll;

        static bool __RunUpstreamBeforeAll() {
            Init();
            return true;
        }

        static PDFTabulaTextStripper() {
            __UpstreamBeforeAll = __RunUpstreamBeforeAll();
        }

        readonly TestTextStripper outer;
    }

    internal virtual void TestStartEndPage() {
        var pdfFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "src/test/resources/input"),
            Support.TestPath("pdfbox", "eu-001.pdf")
        );
        using (var doc = Loader.LoadPDF(pdfFile)) {
            var textStripper = new PDFTextStripper();
            textStripper.StartPage = 2;
            textStripper.EndPage = 2;
            var text = JavaCompat.StringTrim(textStripper.GetText(doc));
            JavaAssertions.True(text.StartsWith("Pesticides", StringComparison.Ordinal), null);
            JavaAssertions.True(text.EndsWith("1 000 10 10", StringComparison.Ordinal), null);
            JavaAssertions.Equal(1378, JavaCompat.StringReplaceAll(text, "\r", "").Length, null);
        }
    }

    internal virtual void TestIgnoreContentStreamSpaceGlyphs() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            using (var cs = new PDPageContentStream(doc, page)) {
                float fontHeight = 8;
                float x = 50;
                var y = page.MediaBox.Height - 50;
                PDFont font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
                cs.BeginText();
                cs.SetFont(font, fontHeight);
                cs.NewLineAtOffset(x, y);
                cs.ShowText("(                                      )");
                cs.EndText();
                int indent = 6;
                var overlapX = x + indent * font.AverageFontWidth / 1000.0F * fontHeight;
                PDFont overlapFont = new PDType1Font(Standard14Fonts.FontName.TimesRoman);
                cs.BeginText();
                cs.SetFont(overlapFont, fontHeight * 2.0F);
                cs.NewLineAtOffset(overlapX, y);
                cs.ShowText("overlap");
                cs.EndText();
            }
            doc.AddPage(page);
            var localStripper = new PDFTextStripper();
            localStripper.LineSeparator = "\n";
            localStripper.PageEnd = "\n";
            localStripper.StartPage = 1;
            localStripper.EndPage = 1;
            localStripper.SortByPosition = true;
            localStripper.IgnoreContentStreamSpaceGlyphs = true;
            var text = localStripper.GetText(doc);
            JavaAssertions.Equal("( overlap )\n", text, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_0449595279_e7ab607af03ba9d9() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestExtract();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0382577528_7d45aa92e60bf618() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestIgnoreContentStreamSpaceGlyphs();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1436764410_e555e9ec80b2c1a2() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStartEndPage();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4170066395_d6f6178682221445() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestStripByOutlineItems();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3885849639_5425036c4232698c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestTabula();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        Init();
        return true;
    }

    static TestTextStripper() {
        log = NullLogger.Instance;
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }

    public TestTextStripper() {
        this.bFail = false;
    }
}
