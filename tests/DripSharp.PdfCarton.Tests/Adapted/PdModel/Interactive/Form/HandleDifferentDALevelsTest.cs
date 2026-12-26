// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class HandleDifferentDALevelsTest : System.IDisposable {
    static readonly JavaFile OUT_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));

    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    const string NAME_OF_PDF = "DifferentDALevels.pdf";

    PDDocument document = null;

    PDAcroForm acroForm = null;

    public HandleDifferentDALevelsTest() {
        SetUp();
    }

    public void Dispose() {
        TearDown();
    }

    internal virtual void SetUp() {
        this.document =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.acroForm = this.document.DocumentCatalog.AcroForm;
        Support.Mkdirs(OUT_DIR);
        var field = (PDTextField)this.acroForm.GetField("SingleAnnotation");
        field.SetValue("single annotation");
        field = (PDTextField)this.acroForm.GetField("MultipeAnnotations-SameLayout");
        field.SetValue("same layout");
        field = (PDTextField)this.acroForm.GetField("MultipleAnnotations-DifferentLayout");
        field.SetValue("different layout");
        var file = JavaCompat.NewJavaFile(OUT_DIR, Support.TestPath("pdfbox", NAME_OF_PDF));
        this.document.Save(file);
    }

    [Fact]
    public void CheckSingleAnnotation() {
        var field = (PDTextField)this.acroForm.GetField("SingleAnnotation");
        var fieldFontSetting = GetFontSettingFromDA(field);
        var widgets = field.Widgets;
        foreach (var widget in widgets) {
            var contentAsString = JavaCompat.NewString(
                widget.GetNormalAppearanceStream().ContentStream.ToByteArray(),
                Encoding.UTF8
            );
            JavaAssertions.True(
                contentAsString.IndexOf(
                        Support.TestPath("pdfbox", fieldFontSetting),
                        StringComparison.Ordinal
                    ) > 0,
                null
            );
        }
    }

    [Fact]
    public void CheckSameLayout() {
        var field = (PDTextField)this.acroForm.GetField("MultipeAnnotations-SameLayout");
        var fieldFontSetting = GetFontSettingFromDA(field);
        var widgets = field.Widgets;
        foreach (var widget in widgets) {
            var contentAsString = JavaCompat.NewString(
                widget.GetNormalAppearanceStream().ContentStream.ToByteArray(),
                Encoding.UTF8
            );
            JavaAssertions.True(
                contentAsString.IndexOf(
                        Support.TestPath("pdfbox", fieldFontSetting),
                        StringComparison.Ordinal
                    ) > 0,
                Support.TestPath(
                    "pdfbox",
                    $"font setting in content stream shall be {fieldFontSetting}"
                )
            );
        }
    }

    [Fact]
    public void CheckDifferentLayout() {
        var field = (PDTextField)this.acroForm.GetField("MultipleAnnotations-DifferentLayout");
        var fieldFontSetting = GetFontSettingFromDA(field);
        var widgets = field.Widgets;
        foreach (var widget in widgets) {
            var widgetFontSetting = GetFontSettingFromDA(widget);
            string fontSetting = widgetFontSetting == null ? fieldFontSetting : widgetFontSetting;
            var contentAsString = JavaCompat.NewString(
                widget.GetNormalAppearanceStream().ContentStream.ToByteArray(),
                Encoding.UTF8
            );
            JavaAssertions.True(
                contentAsString.IndexOf(
                        Support.TestPath("pdfbox", fontSetting),
                        StringComparison.Ordinal
                    ) > 0,
                Support.TestPath("pdfbox", $"font setting in content stream shall be {fontSetting}")
            );
        }
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    string GetFontSettingFromDA(PDTextField field) {
        var defaultAppearance = field.DefaultAppearance;
        return defaultAppearance.Substring(
            0,
            defaultAppearance.LastIndexOf("Tf", StringComparison.Ordinal) + 2
        );
    }

    string GetFontSettingFromDA(PDAnnotationWidget widget) {
        var defaultAppearance = widget.COSObject.GetString(COSName.Da);
        if (defaultAppearance != null) {
            return defaultAppearance.Substring(
                0,
                defaultAppearance.LastIndexOf("Tf", StringComparison.Ordinal) + 2
            );
        }
        return defaultAppearance;
    }
}
