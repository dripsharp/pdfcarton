// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDAcroFormTest {
    PDDocument document = null;

    PDAcroForm acroForm = null;

    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));

    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
        this.document.DocumentCatalog.AcroForm = this.acroForm;
    }

    internal virtual void TestFieldsEntry() {
        JavaAssertions.NotNull(this.acroForm.Fields, null);
        JavaAssertions.Equal(0, this.acroForm.Fields.Count, null);
        JavaAssertions.Null(this.acroForm.GetField("foo"), null);
        this.acroForm.COSObject.RemoveItem(COSName.Fields);
        JavaAssertions.NotNull(this.acroForm.Fields, null);
        JavaAssertions.Equal(0, this.acroForm.Fields.Count, null);
        JavaAssertions.Null(this.acroForm.GetField("foo"), null);
    }

    internal virtual void TestAcroFormProperties() {
        JavaAssertions.True(this.acroForm.DefaultAppearance.Length == 0, null);
        this.acroForm.DefaultAppearance = Support.TestPath("pdfbox", "/Helv 0 Tf 0 g");
        JavaAssertions.Equal("/Helv 0 Tf 0 g", this.acroForm.DefaultAppearance, null);
    }

    internal virtual void TestFlatten() {
        var file = JavaCompat.NewJavaFile(
            OUT_DIR,
            Support.TestPath("pdfbox", "AlignmentTests-flattened.pdf")
        );

        using (var testPdf = Loader.LoadPDF(
            JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "AlignmentTests.pdf"))
        )) {
            testPdf.DocumentCatalog.AcroForm.Flatten();
            JavaAssertions.True(testPdf.DocumentCatalog.AcroForm.Fields.Count == 0, null);
            testPdf.Save(file);
        }
        if (!TestPDFToImage.DoTestFile(
            file,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            JavaCompat.@out.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(file)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
    }

    internal virtual void TestFlattenWidgetNoRef() {
        var file = JavaCompat.NewJavaFile(
            OUT_DIR,
            Support.TestPath("pdfbox", "AlignmentTests-flattened-noRef.pdf")
        );
        using (var testPdf = Loader.LoadPDF(
            JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "AlignmentTests.pdf"))
        )) {
            var acroFormToTest = testPdf.DocumentCatalog.AcroForm;
            foreach (var field in acroFormToTest.FieldTree) {
                JavaCompat.ForEach(
                    field.Widgets,
                    (widget) => widget.COSObject.RemoveItem(COSName.P)
                );
            }
            acroFormToTest.Flatten();
            JavaAssertions.Equal(36, testPdf.GetPage(0).Annotations.Count, null);
            JavaAssertions.True(acroFormToTest.Fields.Count == 0, null);
            testPdf.Save(file);
        }
        if (!TestPDFToImage.DoTestFile(
            file,
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(IN_DIR)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(OUT_DIR))
        )) {
            JavaCompat.@out.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    $"Rendering of {JavaCompat.StringValueOf(file)} failed or is not identical to expected rendering in {JavaCompat.StringValueOf(IN_DIR)} directory"
                )
            );
        }
    }

    internal virtual void TestFlattenSpecificFieldsOnly() {
        var file = JavaCompat.NewJavaFile(
            OUT_DIR,
            Support.TestPath("pdfbox", "AlignmentTests-flattened-specificFields.pdf")
        );
        IList<PDField> fieldsToFlatten = new List<PDField>();

        using (var testPdf = Loader.LoadPDF(
            JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", "AlignmentTests.pdf"))
        )) {
            var acroFormToFlatten = testPdf.DocumentCatalog.AcroForm;
            var numFieldsBeforeFlatten = acroFormToFlatten.Fields.Count;
            var numWidgetsBeforeFlatten = CountWidgets(testPdf);
            fieldsToFlatten.Add(acroFormToFlatten.GetField("AlignLeft-Border_Small-Filled"));
            fieldsToFlatten.Add(acroFormToFlatten.GetField("AlignLeft-Border_Medium-Filled"));
            fieldsToFlatten.Add(acroFormToFlatten.GetField("AlignLeft-Border_Wide-Filled"));
            fieldsToFlatten.Add(acroFormToFlatten.GetField("AlignLeft-Border_Wide_Clipped-Filled"));
            acroFormToFlatten.Flatten(fieldsToFlatten, true);
            var numFieldsAfterFlatten = acroFormToFlatten.Fields.Count;
            var numWidgetsAfterFlatten = CountWidgets(testPdf);
            JavaAssertions.Equal(
                numFieldsBeforeFlatten,
                numFieldsAfterFlatten + fieldsToFlatten.Count,
                null
            );
            JavaAssertions.Equal(
                numWidgetsBeforeFlatten,
                numWidgetsAfterFlatten + fieldsToFlatten.Count,
                null
            );
            testPdf.Save(file);
        }
    }

    internal virtual void TestDontAddMissingInformationOnDocumentLoad() {
        try {
            var pdfBytes = CreateAcroFormWithMissingResourceInformation();
            using (var pdfDocument = Loader.LoadPDF(pdfBytes)) {
                var documentCatalog = pdfDocument.DocumentCatalog;
                var catalogDictionary = documentCatalog.COSObject;
                var acroFormDictionary =
                    (COSDictionary)catalogDictionary.GetDictionaryObject(COSName.AcroForm);
                JavaAssertions.Null(acroFormDictionary.GetDictionaryObject(COSName.Da), null);
                JavaAssertions.Null(
                    acroFormDictionary.GetDictionaryObject(COSName.Resources),
                    null
                );
            }
        } catch (IOException) {
            Support.ErrorStream.WriteLine("Couldn't create test document, test skipped");
        }
    }

    internal virtual void TestAddMissingInformationOnAcroFormAccess() {
        try {
            var pdfBytes = CreateAcroFormWithMissingResourceInformation();
            using (var pdfDocument = Loader.LoadPDF(pdfBytes)) {
                var documentCatalog = pdfDocument.DocumentCatalog;
                var theAcroForm = documentCatalog.AcroForm;
                JavaAssertions.Equal("/Helv 0 Tf 0 g ", theAcroForm.DefaultAppearance, null);
                JavaAssertions.NotNull(theAcroForm.DefaultResources, null);
                var acroFormResources = theAcroForm.DefaultResources;
                JavaAssertions.NotNull(acroFormResources.GetFont(COSName.GetPDFName("Helv")), null);
                JavaAssertions.Equal(
                    "Helvetica",
                    acroFormResources.GetFont(COSName.GetPDFName("Helv")).Name,
                    null
                );
                JavaAssertions.NotNull(acroFormResources.GetFont(COSName.GetPDFName("ZaDb")), null);
                JavaAssertions.Equal(
                    "ZapfDingbats",
                    acroFormResources.GetFont(COSName.GetPDFName("ZaDb")).Name,
                    null
                );
            }
        } catch (IOException) {
            Support.ErrorStream.WriteLine("Couldn't create test document, test skipped");
        }
    }

    internal virtual void TestBadDA() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var theAcroForm = new PDAcroForm(this.document);
            doc.DocumentCatalog.AcroForm = theAcroForm;
            theAcroForm.DefaultResources = new PDResources();
            var textBox = new PDTextField(theAcroForm);
            textBox.PartialName = "SampleField";
            textBox.DefaultAppearance = Support.TestPath("pdfbox", "/Helv 0 tf 0 g");
            theAcroForm.Fields.Add(textBox);
            var widget = textBox.Widgets[0];
            var rect = new PDRectangle(50, 750, 200, 20);
            widget.Rectangle = rect;
            widget.Page = page;
            page.Annotations.Add(widget);
            JavaAssertions.Throws<ArgumentException>(
                () => textBox.SetValue("huhu"),
                "IllegalArgumentException should have been thrown"
            );
        }
    }

    internal virtual void TestAcroFormDefaultFonts() {
        var baos = new JavaByteArrayOutputStream();
        using (var doc = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            doc.AddPage(page);
            var acroForm2 = new PDAcroForm(doc);
            doc.DocumentCatalog.AcroForm = acroForm2;
            var defaultResources = acroForm2.DefaultResources;
            JavaAssertions.Null(defaultResources, null);
            defaultResources = new PDResources();
            acroForm2.DefaultResources = defaultResources;
            JavaAssertions.Null(defaultResources.GetFont(COSName.Helv), null);
            JavaAssertions.Null(defaultResources.GetFont(COSName.ZaDb), null);
            acroForm2 = doc.DocumentCatalog.AcroForm;
            defaultResources = acroForm2.DefaultResources;
            JavaAssertions.NotNull(defaultResources.GetFont(COSName.Helv), null);
            JavaAssertions.NotNull(defaultResources.GetFont(COSName.ZaDb), null);
            doc.DocumentCatalog.AcroForm = new PDAcroForm(doc);
            acroForm2 = doc.DocumentCatalog.AcroForm;
            defaultResources = acroForm2.DefaultResources;
            var helv = defaultResources.GetFont(COSName.Helv);
            var zadb = defaultResources.GetFont(COSName.ZaDb);
            JavaAssertions.NotNull(helv, null);
            JavaAssertions.NotNull(zadb, null);
            doc.Save(baos);
        }

        using (var doc = Loader.LoadPDF(baos.ToArray())) {
            var acroForm2 = doc.DocumentCatalog.AcroForm;
            var defaultResources = acroForm2.DefaultResources;
            var helv = defaultResources.GetFont(COSName.Helv);
            var zadb = defaultResources.GetFont(COSName.ZaDb);
            JavaAssertions.NotNull(helv, null);
            JavaAssertions.NotNull(zadb, null);
            JavaAssertions.InstanceOf<PDType1Font>(helv, null);
            JavaAssertions.InstanceOf<PDType1Font>(zadb, null);
            var helvType1 = (PDType1Font)helv;
            var zadbType1 = (PDType1Font)zadb;
            JavaAssertions.Equal(Standard14Fonts.FontName.Helvetica.Name, helv.Name, null);
            JavaAssertions.Equal(Standard14Fonts.FontName.ZapfDingbats.Name, zadb.Name, null);
            JavaAssertions.Null(helvType1.Type1Font, null);
            JavaAssertions.Null(zadbType1.Type1Font, null);
        }
    }

    internal virtual void TestIllegalFieldsDefinition() {
        string sourceUrl = "https://issues.apache.org/jira/secure/attachment/12866226/D1790B.PDF";
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var catalog = testPdf.DocumentCatalog;
            JavaAssertions.DoesNotThrow(
                () => catalog.AcroForm,
                "Getting the AcroForm shall not throw an exception"
            );
        }
    }

    internal virtual void TestPDFBox3347() {
        string sourceUrl =
            "https://issues.apache.org/jira/secure/attachment/12968302/KYF%20211%20Best%C3%A4llning%202014.pdf";

        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var field = doc.DocumentCatalog.AcroForm.GetField("Krematorier");
            var widgets = field.Widgets;
            ISet<string> set = JavaCompat.NewSortedSet<string>();
            foreach (var annot in widgets) {
                var ap = annot.Appearance;
                var normalAppearance = ap.NormalAppearance;
                var nameSet = JavaCompat.MapKeySet(normalAppearance.GetSubDictionary());
                JavaAssertions.True(nameSet.Contains(COSName.Off), null);
                foreach (var name in nameSet) {
                    if (!name.Equals(COSName.Off)) {
                        set.Add(name.Value);
                    }
                }
            }
            JavaAssertions.Equal(
                "[Nyn\u00E4shamn, R\u00E5cksta, Silverdal, Skogskrem, St Botvid, Stork\u00E4llan]",
                JavaCompat.StringValueOf(set),
                null
            );
        }
    }

    internal virtual void TestPDFBox5797() {
        using (var doc = Loader.LoadPDF(
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    "src/test/resources/org/apache/pdfbox/pdmodel/interactive/annotation/PDFBOX-5797-SO79271803.pdf"
                )
            )
        )) {
            var load = PDType0Font.Load(
                doc,
                Support.ResourceStream(
                    typeof(PDAcroFormFromAnnotsTest),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                    )
                ),
                false
            );
            var theAcroForm = doc.DocumentCatalog.AcroForm;
            var resources = theAcroForm.DefaultResources;
            var fontName = resources.Add(load).Value;
            var defaultAppearanceString = $"/{fontName} 12 Tf 0 g";
            var myField = (PDTextField)theAcroForm.GetField("Name");
            myField.DefaultAppearance = Support.TestPath("pdfbox", defaultAppearanceString);
            myField.Widgets[0].Appearance = (PDAppearanceDictionary)null;
            myField.SetValue("\u015E\u015E");
            JavaAssertions.Equal("\u015E\u015E", myField.Value, null);
        }
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    byte[] CreateAcroFormWithMissingResourceInformation() {
        using (var tmpDocument = new PDDocument())
        using (var baos = new JavaByteArrayOutputStream()) {
            var page = new PDPage();
            tmpDocument.AddPage(page);
            var newAcroForm = new PDAcroForm(this.document);
            tmpDocument.DocumentCatalog.AcroForm = newAcroForm;
            var textBox = new PDTextField(newAcroForm);
            textBox.PartialName = "SampleField";
            newAcroForm.Fields.Add(textBox);
            var widget = textBox.Widgets[0];
            var rect = new PDRectangle(50, 750, 200, 20);
            widget.Rectangle = rect;
            widget.Page = page;
            page.Annotations.Add(widget);
            tmpDocument.Save(baos);
            return baos.ToArray();
        }
    }

    int CountWidgets(PDDocument documentToTest) {
        int count = 0;
        foreach (var page in documentToTest.Pages) {
            try {
                foreach (var annotation in page.Annotations) {
                    if (annotation is PDAnnotationWidget) {
                        count++;
                    }
                }
            } catch (IOException) { }
        }
        return count;
    }

    [Xunit.Fact]
    public void __Upstream_2642120408_a1c7d05cafb47d84() {
        SetUp();
        try {
            TestAcroFormDefaultFonts();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1866220808_104c4d6cb4fe6b89() {
        SetUp();
        try {
            TestAcroFormProperties();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2294800731_5313730badd3c885() {
        SetUp();
        try {
            TestAddMissingInformationOnAcroFormAccess();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0940010960_262a5840a096fd69() {
        SetUp();
        try {
            TestBadDA();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3571568676_4db49048fd5fafc5() {
        SetUp();
        try {
            TestDontAddMissingInformationOnDocumentLoad();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2719684935_373809b1fcf1742c() {
        SetUp();
        try {
            TestFieldsEntry();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0976080146_77b34c716d884d85() {
        SetUp();
        try {
            TestFlatten();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2515182985_a91e1844a4be5b75() {
        SetUp();
        try {
            TestFlattenSpecificFieldsOnly();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2400234172_2eca8f3053d0da5e() {
        SetUp();
        try {
            TestFlattenWidgetNoRef();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0125007760_0dd12c2ed92c5189() {
        SetUp();
        try {
            TestIllegalFieldsDefinition();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1724546574_dc059680ccba31bb() {
        SetUp();
        try {
            TestPDFBox3347();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1724610155_e5910a96478bc1c2() {
        SetUp();
        try {
            TestPDFBox5797();
        } finally {
            TearDown();
        }
    }
}
