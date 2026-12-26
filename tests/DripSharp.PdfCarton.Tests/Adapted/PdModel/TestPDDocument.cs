// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Globalization;
using System.Text;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDDocument {
    static readonly JavaFile TESTRESULTSDIR;

    internal static void SetUp() {
        Support.Mkdirs(TESTRESULTSDIR);
    }

    internal virtual void TestSaveLoadStream() {
        JavaByteArrayOutputStream baos;
        using (var document = new PDDocument()) {
            document.AddPage(new PDPage());
            baos = new JavaByteArrayOutputStream();
            document.Save(baos, CompressParameters.NoCompression);
        }
        var pdf = baos.ToArray();
        JavaAssertions.True(pdf.Length > 200, null);
        JavaAssertions.Equal(
            "%PDF-1.4",
            JavaCompat.NewString(JavaCompat.CopyOfRange(pdf, 0, 8), JavaStandardCharsets.UTF8),
            null
        );
        JavaAssertions.Equal(
            "%%EOF\n",
            JavaCompat.NewString(
                JavaCompat.CopyOfRange(pdf, pdf.Length - 6, pdf.Length),
                JavaStandardCharsets.UTF8
            ),
            null
        );
        using (var loadDoc = Loader.LoadPDF(pdf)) {
            JavaAssertions.Equal(1, loadDoc.NumberOfPages, null);
        }
    }

    internal virtual void TestSaveLoadFile() {
        var targetFile = JavaCompat.NewJavaFile(
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "pddocument-saveloadfile.pdf")
        );

        using (var document = new PDDocument()) {
            document.AddPage(new PDPage());
            document.Save(targetFile, CompressParameters.NoCompression);
        }
        JavaAssertions.True(targetFile.Length > 200, null);
        var pdf = JavaCompat.ReadAllBytes(JavaCompat.FileToPath(targetFile));
        JavaAssertions.True(pdf.Length > 200, null);
        JavaAssertions.Equal(
            "%PDF-1.4",
            JavaCompat.NewString(JavaCompat.CopyOfRange(pdf, 0, 8), JavaStandardCharsets.UTF8),
            null
        );
        JavaAssertions.Equal(
            "%%EOF\n",
            JavaCompat.NewString(
                JavaCompat.CopyOfRange(pdf, pdf.Length - 6, pdf.Length),
                JavaStandardCharsets.UTF8
            ),
            null
        );
        using (var loadDoc = Loader.LoadPDF(targetFile)) {
            JavaAssertions.Equal(1, loadDoc.NumberOfPages, null);
        }
    }

    internal virtual void TestVersions() {
        using (var document = new PDDocument()) {
            JavaAssertions.Equal(1.4F, document.Version, null, (float)0);
            JavaAssertions.Equal(1.4F, document.Document.Version, null, (float)0);
            JavaAssertions.Equal("1.4", document.DocumentCatalog.Version, null);
            document.Document.Version = 1.3F;
            document.DocumentCatalog.Version = (string)null;
            JavaAssertions.Equal(1.3F, document.Version, null, (float)0);
            JavaAssertions.Equal(1.3F, document.Document.Version, null, (float)0);
            JavaAssertions.Null(document.DocumentCatalog.Version, null);
        }

        using (var document = new PDDocument()) {
            document.Version = 1.3F;
            JavaAssertions.Equal(1.4F, document.Version, null, (float)0);
            JavaAssertions.Equal(1.4F, document.Document.Version, null, (float)0);
            JavaAssertions.Equal("1.4", document.DocumentCatalog.Version, null);
            document.Version = 1.5F;
            JavaAssertions.Equal(1.5F, document.Version, null, (float)0);
            JavaAssertions.Equal(1.4F, document.Document.Version, null, (float)0);
            JavaAssertions.Equal("1.5", document.DocumentCatalog.Version, null);
        }
        var baos = new JavaByteArrayOutputStream();
        using (var document = new PDDocument()) {
            document.AddPage(new PDPage());
            document.Save(baos);
        }

        using (var document = Loader.LoadPDF(baos.ToArray())) {
            JavaAssertions.Equal("1.6", document.DocumentCatalog.Version, null);
            JavaAssertions.Equal(1.6F, document.Document.Version, null);
            JavaAssertions.Equal(1.6F, document.Version, null);
        }
        JavaAssertions.Equal(
            "%PDF-1.6",
            JavaCompat.NewString(baos.ToArray(), 0, 8, Encoding.UTF8),
            null
        );
    }

    internal virtual void TestDeleteBadFile() {
        var f = JavaCompat.NewJavaFile(
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "testDeleteBadFile.pdf")
        );
        using (TextWriter pw =
            new StreamWriter(JavaCompat.OpenFileOutput(f), Encoding.UTF8, 1024, false)
        ) {
            pw.Write("<script language='JavaScript'>");
        }
        JavaAssertions.Throws<IOException>(() => Loader.LoadPDF(f), "parsing should fail");
        JavaAssertions.DoesNotThrow(
            () => JavaCompat.DeleteIfExists(JavaCompat.FileToPath(f)),
            "delete bad file failed after failed load"
        );
    }

    internal virtual void TestDeleteGoodFile() {
        var f = JavaCompat.NewJavaFile(
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "testDeleteGoodFile.pdf")
        );
        using (var doc = new PDDocument()) {
            doc.AddPage(new PDPage());
            doc.Save(f);
        }
        Loader.LoadPDF(f).Dispose();
        JavaAssertions.DoesNotThrow(
            () => JavaCompat.DeleteIfExists(JavaCompat.FileToPath(f)),
            "delete good file failed after successful load() and close()"
        );
    }

    internal virtual void TestSaveArabicLocale() {
        var defaultLocale = CultureInfo.CurrentCulture;
        var arabicLocale = new JavaLocaleBuilder().SetLanguageTag("ar-EG-u-nu-arab").Build();
        Support.SetDefaultCulture(arabicLocale);
        var baos = new JavaByteArrayOutputStream();
        using (var doc = new PDDocument()) {
            doc.AddPage(new PDPage());
            doc.Save(baos);
        }
        JavaAssertions.DoesNotThrow(() => Loader.LoadPDF(baos.ToArray()).Dispose(), null);
        Support.SetDefaultCulture(defaultLocale);
    }

    [Xunit.Fact]
    public void __Upstream_3494588292_c47ff2ab59da841c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestDeleteBadFile();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0963902422_31cd1b834aa84dfe() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestDeleteGoodFile();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0079810805_7c23a1bad3acb867() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSaveArabicLocale();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0664400337_fe9fc057a0266964() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSaveLoadFile();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3216083605_36b256aa0700f096() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSaveLoadStream();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0876770637_ae4d1f967beeff32() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestVersions();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static TestPDDocument() {
        TESTRESULTSDIR = Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
