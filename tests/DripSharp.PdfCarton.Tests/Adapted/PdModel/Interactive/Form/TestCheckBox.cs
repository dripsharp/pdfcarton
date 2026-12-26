// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestCheckBox {
    internal virtual void TestCheckboxPDModel() {
        using (var doc = new PDDocument()) {
            var form = new PDAcroForm(doc);
            var checkBox = new PDCheckBox(form);
            JavaAssertions.NotNull(checkBox.ExportValues, null);
            JavaAssertions.NotNull(checkBox.Value, null);
            IList<string> options = new List<string>();
            options.Add("Value01");
            options.Add("Value02");
            checkBox.ExportValues = options;
            var optItem = (COSArray)checkBox.COSObject.GetItem(COSName.Opt);
            JavaAssertions.NotNull(checkBox.COSObject.GetItem(COSName.Opt), null);
            JavaAssertions.Equal(2, optItem.Count, null);
            JavaAssertions.Equal(options[0], optItem.GetString(0), null);
            var retrievedOptions = checkBox.ExportValues;
            JavaAssertions.Equal(2, retrievedOptions.Count, null);
            JavaAssertions.Equal(retrievedOptions, options, null);
            checkBox.ExportValues = (IList<string>)null;
            JavaAssertions.Null(checkBox.COSObject.GetItem(COSName.Opt), null);
            JavaAssertions.True(checkBox.ExportValues.Count == 0, null);
        }
    }

    internal virtual void TestCheckBoxNoAppearance() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            var acroForm = new PDAcroForm(doc);
            acroForm.SetNeedAppearances((bool?)true);
            doc.DocumentCatalog.AcroForm = acroForm;
            IList<PDField> fields = new List<PDField>();
            var checkBox = new PDCheckBox(acroForm);
            checkBox.PartialName = "checkbox";
            var widget = checkBox.Widgets[0];
            widget.Rectangle = new PDRectangle(50, 600, 100, 100);
            var bs = new PDBorderStyleDictionary();
            bs.Style = Support.TestPath("pdfbox", PDBorderStyleDictionary.StyleSolid);
            bs.Width = 1;
            var acd = new COSDictionary();
            var ac = new PDAppearanceCharacteristicsDictionary(acd);
            ac.Background = new PDColor(new float[] { 1, 1, 0 }, PDDeviceRGB.Instance);
            ac.BorderColour = new PDColor(new float[] { 1, 0, 0 }, PDDeviceRGB.Instance);
            ac.NormalCaption = "4";
            widget.AppearanceCharacteristics = ac;
            widget.BorderStyle = bs;
            checkBox.SetValue("Off");
            fields.Add(checkBox);
            page.Annotations.Add(widget);
            acroForm.Fields = fields;
            JavaAssertions.Equal("Off", checkBox.Value, null);
        }
    }

    internal virtual void TestPDFBox6207() {
        var pdfFile = Support.TestFile(Support.TestPath("pdfbox", "target/pdfs/PDFBOX-6207.pdf"));
        if (!File.Exists(pdfFile.FullName)) {
            return;
        }
        using (var testPdf = Loader.LoadPDF(pdfFile)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field = (PDCheckBox)acroForm.GetField("Check_Info_Post_andere");
            JavaAssertions.DoesNotThrow(
                () => {
                    field.SetValue("Yes");
                },
                Support.TestPath(
                    "pdfbox",
                    "Setting a valid value of a checkbox with an invalid /Opt entry should not throw an exception"
                )
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_4258021370_6f1ea82aa9357073() {
        try {
            TestCheckBoxNoAppearance();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3329182080_90a5ca4c24a5fb2c() {
        try {
            TestCheckboxPDModel();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724634862_3f1577c1309cd020() {
        try {
            TestPDFBox6207();
        } finally { }
    }
}
