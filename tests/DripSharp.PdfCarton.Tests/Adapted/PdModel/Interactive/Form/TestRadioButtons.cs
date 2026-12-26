// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestRadioButtons {
    internal static readonly JavaFile TESTFILE3656 = Support.TestFile(
        Support.TestPath(
            "pdfbox",
            "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form/PDFBOX-3656-SF1199AEG (Complete).pdf"
        )
    );

    internal virtual void TestRadioButtonPDModel() {
        using (var doc = new PDDocument()) {
            var form = new PDAcroForm(doc);
            var radioButton = new PDRadioButton(form);
            JavaAssertions.NotNull(radioButton.DefaultValue, null);
            JavaAssertions.NotNull(radioButton.GetSelectedExportValues(), null);
            JavaAssertions.NotNull(radioButton.ExportValues, null);
            JavaAssertions.NotNull(radioButton.Value, null);
            IList<string> options = new List<string>();
            options.Add("Value01");
            options.Add("Value02");
            radioButton.ExportValues = options;
            IList<PDAnnotationWidget> widgets = new List<PDAnnotationWidget>();
            for (int i = 0; i < options.Count; i++) {
                var widget = new PDAnnotationWidget();
                var apNDict = new COSDictionary();
                apNDict.SetItem(COSName.Off, new PDAppearanceStream(doc));
                apNDict.SetItem(
                    Support.TestPath("pdfbox", options[i]),
                    new PDAppearanceStream(doc)
                );
                var appearance = new PDAppearanceDictionary();
                var appearanceNEntry = new PDAppearanceEntry(apNDict);
                appearance.NormalAppearance = appearanceNEntry;
                widget.Appearance = appearance;
                widget.SetAppearanceState("Off");
                widgets.Add(widget);
            }
            radioButton.SetWidgets(widgets);
            radioButton.SetValue("Value01");
            JavaAssertions.Equal("Value01", radioButton.Value, null);
            JavaAssertions.Equal(1, radioButton.GetSelectedExportValues().Count, null);
            JavaAssertions.Equal("Value01", radioButton.GetSelectedExportValues()[0], null);
            JavaAssertions.Equal("Value01", widgets[0].AppearanceState.Value, null);
            JavaAssertions.Equal("Off", widgets[1].AppearanceState.Value, null);
            radioButton.SetValue("Value02");
            JavaAssertions.Equal("Value02", radioButton.Value, null);
            JavaAssertions.Equal(1, radioButton.GetSelectedExportValues().Count, null);
            JavaAssertions.Equal("Value02", radioButton.GetSelectedExportValues()[0], null);
            JavaAssertions.Equal("Off", widgets[0].AppearanceState.Value, null);
            JavaAssertions.Equal("Value02", widgets[1].AppearanceState.Value, null);
            radioButton.SetValue("Off");
            JavaAssertions.Equal("Off", radioButton.Value, null);
            JavaAssertions.Equal(0, radioButton.GetSelectedExportValues().Count, null);
            JavaAssertions.Equal("Off", widgets[0].AppearanceState.Value, null);
            JavaAssertions.Equal("Off", widgets[1].AppearanceState.Value, null);
            var optItem = (COSArray)radioButton.COSObject.GetItem(COSName.Opt);
            JavaAssertions.NotNull(radioButton.COSObject.GetItem(COSName.Opt), null);
            JavaAssertions.Equal(2, optItem.Count, null);
            JavaAssertions.Equal(options[0], optItem.GetString(0), null);
            var retrievedOptions = radioButton.ExportValues;
            JavaAssertions.Equal(2, retrievedOptions.Count, null);
            JavaAssertions.Equal(retrievedOptions, options, null);
            radioButton.ExportValues = (IList<string>)null;
            JavaAssertions.Null(radioButton.COSObject.GetItem(COSName.Opt), null);
            JavaAssertions.Equal(radioButton.ExportValues, new List<object>(), null);
        }
    }

    internal virtual void TestPDFBox3656NotInUnison() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            JavaAssertions.False(
                field.IsRadiosInUnison,
                "the radio buttons can be selected individually although having the same ON value"
            );
        }
    }

    internal virtual void TestPDFBox3656ByValidExportValue() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            JavaAssertions.False(
                field.IsRadiosInUnison,
                "the radio buttons can be selected individually although having the same ON value"
            );
            JavaAssertions.Equal("Off", field.Value, "initially no option shall be selected");
            field.SetValue("Checking");
            JavaAssertions.Equal(
                "Checking",
                field.Value,
                "setting by the export value should also return that"
            );
        }
    }

    internal virtual void TestPDFBox3656ByInvalidExportValue() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            JavaAssertions.False(
                field.IsRadiosInUnison,
                "the radio buttons can be selected individually although having the same ON value"
            );
            JavaAssertions.Equal("Off", field.Value, "initially no option shall be selected");
            Exception exception = JavaAssertions.Throws<ArgumentException>(
                () => {
                    field.SetValue("Invalid");
                },
                null
            );
            string expectedMessage =
                "value 'Invalid' is not a valid option for the field Checking/Savings, valid values are: [Checking, Savings] and Off";
            var actualMessage = exception.Message;
            JavaAssertions.True(actualMessage.Contains(expectedMessage), null);
            JavaAssertions.Equal("Off", field.Value, "no option shall be selected");
            JavaAssertions.True(
                field.GetSelectedExportValues().Count == 0,
                "no export values are selected"
            );
        }
    }

    internal virtual void TestPDFBox3656ByValidIndex() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            JavaAssertions.False(
                field.IsRadiosInUnison,
                "the radio buttons can be selected individually although having the same ON value"
            );
            JavaAssertions.Equal("Off", field.Value, "initially no option shall be selected");
            field.SetValue(4);
            JavaAssertions.Equal(
                "Checking",
                field.Value,
                "setting by the index value should return the corresponding export"
            );
        }
    }

    internal virtual void TestPDFBox3656ByInvalidIndex() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            JavaAssertions.False(
                field.IsRadiosInUnison,
                "the radio buttons can be selected individually although having the same ON value"
            );
            JavaAssertions.Equal("Off", field.Value, "initially no option shall be selected");
            Exception exception = JavaAssertions.Throws<ArgumentException>(
                () => {
                    field.SetValue(6);
                },
                null
            );
            string expectedMessage =
                "index '6' is not a valid index for the field Checking/Savings, valid indices are from 0 to 5";
            var actualMessage = exception.Message;
            JavaAssertions.True(actualMessage.Contains(expectedMessage), null);
            JavaAssertions.Equal("Off", field.Value, "no option shall be selected");
            JavaAssertions.True(
                field.GetSelectedExportValues().Count == 0,
                "no export values are selected"
            );
        }
    }

    internal virtual void TestPDFBox4617IndexNoneSelected() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            JavaAssertions.Equal(
                -1,
                field.SelectedIndex,
                "if there is no value set the index shall be -1"
            );
        }
    }

    internal virtual void TestPDFBox4617IndexForSetByOption() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            field.SetValue("Checking");
            JavaAssertions.Equal(
                0,
                field.SelectedIndex,
                "the index shall be equal with the first entry of Checking which is 0"
            );
        }
    }

    internal virtual void TestPDFBox4617IndexForSetByIndex() {
        using (var testPdf = Loader.LoadPDF(TESTFILE3656)) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field =
                (PDRadioButton)acroForm.GetField(Support.TestPath("pdfbox", "Checking/Savings"));
            field.SetValue(4);
            JavaAssertions.Equal(
                "Checking",
                field.Value,
                "setting by the index value should return the corresponding export"
            );
            JavaAssertions.Equal(
                4,
                field.SelectedIndex,
                "the index shall be equals with the set value of 4"
            );
        }
    }

    internal virtual void TestPDFBox5831NumericValueForOpt() {
        string sourceUrl =
            "https://issues.apache.org/jira/secure/attachment/13069137/AU_Erklaerung_final.pdf";
        using (var testPdf = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                JavaCompat.OpenUrlStream(
                    JavaCompat.NewUri(Support.TestPath("pdfbox", sourceUrl))
                )
            )
        )) {
            var acroForm = testPdf.DocumentCatalog.AcroForm;
            var field = (PDRadioButton)
                acroForm.GetField(
                    Support.TestPath("pdfbox", "Formular1[0].Seite1[0].TF_P[0].Optionsfeldliste[0]")
                );
            field.SetValue(0);
            JavaAssertions.Equal("1", field.Value, null);
            JavaAssertions.Equal(
                COSName.GetPDFName("0"),
                field.COSObject.GetDictionaryObject(COSName.V),
                null
            );
            JavaAssertions.Equal(0, field.SelectedIndex, null);
            field.SetValue("1");
            JavaAssertions.Equal("1", field.Value, null);
            JavaAssertions.Equal(
                COSName.GetPDFName("0"),
                field.COSObject.GetDictionaryObject(COSName.V),
                null
            );
            JavaAssertions.Equal(0, field.SelectedIndex, null);
            field.SetValue(1);
            JavaAssertions.Equal("2", field.Value, null);
            JavaAssertions.Equal(
                COSName.GetPDFName("1"),
                field.COSObject.GetDictionaryObject(COSName.V),
                null
            );
            JavaAssertions.Equal(1, field.SelectedIndex, null);
            field.SetValue("2");
            JavaAssertions.Equal("2", field.Value, null);
            JavaAssertions.Equal(
                COSName.GetPDFName("1"),
                field.COSObject.GetDictionaryObject(COSName.V),
                null
            );
            JavaAssertions.Equal(1, field.SelectedIndex, null);
        }
    }

    internal virtual void TestPDFBox6178NonAsciiRadioButtonValue() {
        var pdfFile = Support.TestFile(Support.TestPath("pdfbox", "target/pdfs/PDFBOX-6178.pdf"));
        if (!File.Exists(pdfFile.FullName)) {
            return;
        }
        var baos = new JavaByteArrayOutputStream();
        using (var document = Loader.LoadPDF(pdfFile)) {
            var acroForm = document.DocumentCatalog.AcroForm;
            var field2 = acroForm.GetField("Geschlecht");
            field2.SetValue("m\u00E4nnlich");
            var vEntry = (COSName)field2.COSObject.GetDictionaryObject(COSName.V);
            JavaAssertions.NotNull(vEntry, "V entry should not be null after setValue");
            var vBytes = vEntry.GetBytes();
            JavaAssertions.False(
                ContainsSequence(vBytes, new byte[] { (byte)0xC3, (byte)0xA4 }),
                "V entry should not contain UTF-8 encoded \u00E4 (0xC3 0xA4)"
            );
            JavaAssertions.True(
                ContainsSequence(vBytes, new byte[] { (byte)0xE4 }),
                "V entry should contain ISO-8859-1 encoded \u00E4 (0xE4)"
            );
            var asEntry = (COSName)field2.Widgets[0].COSObject.GetDictionaryObject(COSName.As);
            JavaAssertions.NotNull(asEntry, "AS entry should not be null after setValue");
            var asBytes = asEntry.GetBytes();
            JavaAssertions.False(
                ContainsSequence(asBytes, new byte[] { (byte)0xC3, (byte)0xA4 }),
                "AS entry should not contain UTF-8 encoded \u00E4 (0xC3 0xA4)"
            );
            JavaAssertions.True(
                ContainsSequence(asBytes, new byte[] { (byte)0xE4 }),
                "AS entry should contain ISO-8859-1 encoded \u00E4 (0xE4)"
            );
            document.Save(baos);
        }

        using (var document = Loader.LoadPDF(baos.ToArray())) {
            var acroForm = document.DocumentCatalog.AcroForm;
            var field2 = acroForm.GetField("Geschlecht");
            var vEntry = (COSName)field2.COSObject.GetDictionaryObject(COSName.V);
            JavaAssertions.NotNull(vEntry, "V entry should not be null after reload");
            var vBytes = vEntry.GetBytes();
            JavaAssertions.False(
                ContainsSequence(vBytes, new byte[] { (byte)0xC3, (byte)0xA4 }),
                "V entry should still not contain UTF-8 \u00E4 after reload"
            );
            JavaAssertions.True(
                ContainsSequence(vBytes, new byte[] { (byte)0xE4 }),
                "V entry should still contain ISO-8859-1 \u00E4 after reload"
            );
            var asEntry = (COSName)field2.Widgets[0].COSObject.GetDictionaryObject(COSName.As);
            JavaAssertions.NotNull(asEntry, "AS entry should not be null after reload");
            var asBytes = asEntry.GetBytes();
            JavaAssertions.False(
                ContainsSequence(asBytes, new byte[] { (byte)0xC3, (byte)0xA4 }),
                "AS entry should still not contain UTF-8 \u00E4 after reload"
            );
            JavaAssertions.True(
                ContainsSequence(asBytes, new byte[] { (byte)0xE4 }),
                "AS entry should still contain ISO-8859-1 \u00E4 after reload"
            );
        }
    }

    bool ContainsSequence(byte[] haystack, byte[] needle) {
        if (needle.Length == 0) {
            return true;
        }
        if (needle.Length > haystack.Length) {
            return false;
        }
        for (int i = 0; i <= haystack.Length - needle.Length; i++) {
            bool match = true;
            for (int j = 0; j < needle.Length; j++) {
                if ((sbyte)haystack[i + j] != (sbyte)needle[j]) {
                    match = false;
                    break;
                }
            }
            if (match) {
                return true;
            }
        }
        return false;
    }

    [Xunit.Fact]
    public void __Upstream_0493884524_ff5bd98cb58440ad() {
        try {
            TestPDFBox3656ByInvalidExportValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1046816353_a898c4854f2a4da0() {
        try {
            TestPDFBox3656ByInvalidIndex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0155085511_1c9c1985e24833b7() {
        try {
            TestPDFBox3656ByValidExportValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3755875580_a4c6b239851da2d8() {
        try {
            TestPDFBox3656ByValidIndex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0678697771_31bb2a0be5c0cdac() {
        try {
            TestPDFBox3656NotInUnison();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1456745635_5812cd1d82dbfd9d() {
        try {
            TestPDFBox4617IndexForSetByIndex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2383544004_11d481556295ee60() {
        try {
            TestPDFBox4617IndexForSetByOption();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1202868946_82e0027eca3232c7() {
        try {
            TestPDFBox4617IndexNoneSelected();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1361097530_e81376033bb53d2f() {
        try {
            TestPDFBox5831NumericValueForOpt();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4270431791_6b384de466bb11f0() {
        try {
            TestPDFBox6178NonAsciiRadioButtonValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0835666458_f8f5b910bfda3331() {
        try {
            TestRadioButtonPDModel();
        } finally { }
    }
}
