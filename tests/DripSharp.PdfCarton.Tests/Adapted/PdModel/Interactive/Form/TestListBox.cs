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

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestListBox {
    IList<string> exportValues = null;

    IList<string> displayValues = null;

    PDDocument doc = null;

    internal PDListBox choice = null;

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

    internal virtual void TestNoNullsReturned() {
        JavaAssertions.NotNull(this.choice.Options, null);
        JavaAssertions.NotNull(this.choice.Value, null);
    }

    internal virtual void TestExportValuesGetterSetter() {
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

    internal virtual void TestFieldValueSetterGetter() {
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

    internal virtual void TestMultiselect() {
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

    internal virtual void TestOptIsRemovedForNull() {
        this.choice.Options = this.exportValues;
        JavaAssertions.NotNull(this.choice.COSObject.GetItem(COSName.Opt), null);
        this.choice.Options = (IList<string>)null;
        JavaAssertions.Null(this.choice.COSObject.GetItem(COSName.Opt), null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.Options, null);
    }

    internal virtual void TestSetExportAndDisplay() {
        this.choice.SetOptions(this.exportValues, this.displayValues);
        JavaAssertions.Equal(this.displayValues, this.choice.OptionsDisplayValues, null);
        JavaAssertions.Equal(this.exportValues, this.choice.OptionsExportValues, null);
    }

    internal virtual void TestSortOption() {
        this.choice.SetOptions(this.exportValues, this.displayValues);
        JavaAssertions.Equal("display02", this.choice.OptionsDisplayValues[0], null);
        this.choice.IsSort = true;
        this.choice.SetOptions(this.exportValues, this.displayValues);
        JavaAssertions.Equal("display01", this.choice.OptionsDisplayValues[0], null);
        JavaAssertions.Equal("display02", this.choice.OptionsDisplayValues[1], null);
        JavaAssertions.Equal("display03", this.choice.OptionsDisplayValues[2], null);
    }

    internal virtual void TestEmptyOptionsNotNull() {
        this.choice.SetOptions((IList<string>)null, this.displayValues);
        JavaAssertions.Null(this.choice.COSObject.GetItem(COSName.Opt), null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.Options, null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.OptionsDisplayValues, null);
        JavaAssertions.Equal(Array.Empty<object>(), this.choice.OptionsExportValues, null);
    }

    internal virtual void TestExceptionForDifferentNumberOfEntries() {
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

    [Xunit.Fact]
    public void __Upstream_2986283831_9f157f6d871153b8() {
        SetUp();
        try {
            TestEmptyOptionsNotNull();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_4167512003_e827b92272664052() {
        SetUp();
        try {
            TestExceptionForDifferentNumberOfEntries();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1175854386_65cec81e2a78f69b() {
        SetUp();
        try {
            TestExportValuesGetterSetter();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0672552915_a68cfc4631b87a45() {
        SetUp();
        try {
            TestFieldValueSetterGetter();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2130096003_772f58c54ce36c15() {
        SetUp();
        try {
            TestMultiselect();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2634957448_291aa75967d201d3() {
        SetUp();
        try {
            TestNoNullsReturned();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3019016219_20b49bf1ea50cf27() {
        SetUp();
        try {
            TestOptIsRemovedForNull();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3131828303_e9ca74b454ceedab() {
        SetUp();
        try {
            TestSetExportAndDisplay();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0602099173_1a82dd5483eb9c0f() {
        SetUp();
        try {
            TestSortOption();
        } finally {
            TearDown();
        }
    }
}
