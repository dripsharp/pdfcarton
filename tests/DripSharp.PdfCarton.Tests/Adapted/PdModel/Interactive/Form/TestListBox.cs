// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestListBox : System.IDisposable {
    IList<string> exportValues = null;

    IList<string> displayValues = null;

    PDDocument doc = null;

    internal PDListBox choice = null;

    public TestListBox() {
        SetUp();
    }

    public void Dispose() {
        TearDown();
    }

    internal virtual void SetUp() {
        this.exportValues = new List<string>();
        this.exportValues.Add("export01");
        this.exportValues.Add("export02");
        this.exportValues.Add("export03");
        this.displayValues = new List<string>();
        this.displayValues.Add("display02");
        this.displayValues.Add("display01");
        this.displayValues.Add("display03");
        this.doc = new PDDocument();
        var page = new PDPage(PDRectangle.A4);
        this.doc.AddPage(page);
        var form = new PDAcroForm(this.doc);
        PDFont font = new PDType1Font(Standard14Fonts.FontName.Helvetica);
        var resources = new PDResources();
        resources.Put(COSName.Helv, font);
        form.DefaultResources = resources;
        string defaultAppearanceString = "/Helv 0 Tf 0 g";
        form.DefaultAppearance = Support.TestPath("pdfbox", defaultAppearanceString);
        this.choice = new PDListBox(form);
        this.choice.DefaultAppearance = Support.TestPath("pdfbox", "/Helv 12 Tf 0g");
        var widget = this.choice.Widgets[0];
        var rect = new PDRectangle(50, 750, 200, 50);
        widget.Rectangle = rect;
        widget.Page = page;
        page.Annotations.Add(widget);
    }

    [Fact]
    public void TestNoNullsReturned() {
        JavaAssertions.NotNull(this.choice.Options, null);
        JavaAssertions.NotNull(this.choice.Value, null);
    }

    [Fact]
    public void TestExportValuesGetterSetter() {
        this.choice.Options = this.exportValues;
        JavaAssertions.Equal(this.exportValues, this.choice.OptionsDisplayValues, null);
        JavaAssertions.Equal(this.exportValues, this.choice.OptionsExportValues, null);
        this.choice.SetTopIndex((int?)1);
        this.choice.SetValue(Support.TestPath("pdfbox", this.exportValues[2]));
        JavaAssertions.Equal(this.exportValues[2], this.choice.Value[0], null);
        this.choice.SetTopIndex((int?)null);
        var optItem = (COSArray)this.choice.COSObject.GetItem(COSName.Opt);
        JavaAssertions.NotNull(this.choice.COSObject.GetItem(COSName.Opt), null);
        JavaAssertions.Equal(optItem.Count, this.exportValues.Count, null);
        JavaAssertions.Equal(this.exportValues[0], optItem.GetString(0), null);
        var retrievedOptions = this.choice.Options;
        JavaAssertions.Equal(retrievedOptions.Count, this.exportValues.Count, null);
        JavaAssertions.Equal(retrievedOptions, this.exportValues, null);
    }

    [Fact]
    public void TestFieldValueSetterGetter() {
        this.choice.Options = this.exportValues;
        this.choice.IsMultiSelect = true;
        this.choice.Value = this.exportValues;
        var valueItems = (COSArray)this.choice.COSObject.GetItem(COSName.V);
        JavaAssertions.NotNull(valueItems, null);
        JavaAssertions.Equal(valueItems.Count, this.exportValues.Count, null);
        JavaAssertions.Equal(this.exportValues[0], valueItems.GetString(0), null);
        var indexItems = (COSArray)this.choice.COSObject.GetItem(COSName.I);
        JavaAssertions.NotNull(indexItems, null);
        JavaAssertions.Equal(indexItems.Count, this.exportValues.Count, null);
        this.choice.SetValue("export01");
        indexItems = (COSArray)this.choice.COSObject.GetItem(COSName.I);
        JavaAssertions.Null(indexItems, null);
    }

    [Fact]
    public void TestMultiselect() {
        this.choice.Options = this.exportValues;
        this.choice.IsMultiSelect = false;
        Exception exception = JavaAssertions.Throws<ArgumentException>(
            () => {
                this.choice.Value = this.exportValues;
            },
            null
        );
        JavaAssertions.Equal(
            "The list box does not allow multiple selections.",
            exception.Message,
            null
        );
        this.choice.IsMultiSelect = true;
        this.choice.Value = this.exportValues;
    }

    [Fact]
    public void TestOptIsRemovedForNull() {
        this.choice.Options = this.exportValues;
        JavaAssertions.NotNull(this.choice.COSObject.GetItem(COSName.Opt), null);
        this.choice.Options = (IList<string>)null;
        JavaAssertions.Null(this.choice.COSObject.GetItem(COSName.Opt), null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.Options, null);
    }

    [Fact]
    public void TestSetExportAndDisplay() {
        this.choice.SetOptions(this.exportValues, this.displayValues);
        JavaAssertions.Equal(this.displayValues, this.choice.OptionsDisplayValues, null);
        JavaAssertions.Equal(this.exportValues, this.choice.OptionsExportValues, null);
    }

    [Fact]
    public void TestSortOption() {
        this.choice.SetOptions(this.exportValues, this.displayValues);
        JavaAssertions.Equal("display02", this.choice.OptionsDisplayValues[0], null);
        this.choice.IsSort = true;
        this.choice.SetOptions(this.exportValues, this.displayValues);
        JavaAssertions.Equal("display01", this.choice.OptionsDisplayValues[0], null);
        JavaAssertions.Equal("display02", this.choice.OptionsDisplayValues[1], null);
        JavaAssertions.Equal("display03", this.choice.OptionsDisplayValues[2], null);
    }

    [Fact]
    public void TestEmptyOptionsNotNull() {
        this.choice.SetOptions((IList<string>)null, this.displayValues);
        JavaAssertions.Null(this.choice.COSObject.GetItem(COSName.Opt), null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.Options, null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.OptionsDisplayValues, null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.OptionsExportValues, null);
    }

    [Fact]
    public void TestExceptionForDifferentNumberOfEntries() {
        JavaCompat.ListRemove(this.exportValues, 1);
        Exception exception = JavaAssertions.Throws<ArgumentException>(
            () => {
                this.choice.SetOptions(this.exportValues, this.displayValues);
            },
            null
        );
        JavaAssertions.Equal(
            "The number of entries for exportValue and displayValue shall be the same.",
            exception.Message,
            null
        );
    }

    internal virtual void TearDown() {
        IOUtils.CloseQuietly(this.doc);
    }
}
