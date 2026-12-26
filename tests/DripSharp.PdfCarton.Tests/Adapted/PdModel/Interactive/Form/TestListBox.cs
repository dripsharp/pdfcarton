// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestListBox {
  private global::System.Collections.Generic.IList<string> exportValues = null!;

  private global::System.Collections.Generic.IList<string> displayValues = null!;

  private global::DripSharp.PdfCarton.PdModel.PDDocument doc = null!;

  internal global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDListBox choice = null!;

  internal virtual void SetUp() {
    this.exportValues = new global::System.Collections.Generic.List<string>();
    global::DripSharp.Runtime.JavaCompat.Add(this.exportValues, "export01");
    global::DripSharp.Runtime.JavaCompat.Add(this.exportValues, "export02");
    global::DripSharp.Runtime.JavaCompat.Add(this.exportValues, "export03");
    this.displayValues = new global::System.Collections.Generic.List<string>();
    global::DripSharp.Runtime.JavaCompat.Add(this.displayValues, "display02");
    global::DripSharp.Runtime.JavaCompat.Add(this.displayValues, "display01");
    global::DripSharp.Runtime.JavaCompat.Add(this.displayValues, "display03");
    this.doc = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.PdModel.PDPage page
      = new global::DripSharp.PdfCarton.PdModel.PDPage(global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A4);
    this.doc.AddPage(page);
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm form
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm(this.doc);
    global::DripSharp.PdfCarton.PdModel.Font.PDFont font
      = new global::DripSharp.PdfCarton.PdModel.Font.PDType1Font(global::DripSharp.PdfCarton.PdModel.Font.Standard14Fonts.FontName.Helvetica);
    global::DripSharp.PdfCarton.PdModel.PDResources resources
      = new global::DripSharp.PdfCarton.PdModel.PDResources();
    resources.Put(global::DripSharp.PdfCarton.Cos.COSName.Helv, font);
    form.DefaultResources = resources;
    string defaultAppearanceString = "/Helv 0 Tf 0 g";
    form.DefaultAppearance = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      defaultAppearanceString);
    this.choice = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDListBox(form);
    this.choice.DefaultAppearance = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "/Helv 12 Tf 0g");
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget widget
      = global::DripSharp.Runtime.JavaCompat.ListGet(this.choice.Widgets, 0);
    global::DripSharp.PdfCarton.PdModel.Common.PDRectangle rect
      = new global::DripSharp.PdfCarton.PdModel.Common.PDRectangle((float)(50), (float)(750),
      (float)(200), (float)(50));
    widget.Rectangle = rect;
    widget.Page = page;
    global::DripSharp.Runtime.JavaCompat.Add(page.Annotations, widget);
  }

  internal virtual void TestNoNullsReturned() {
    global::DripSharp.Testing.JavaAssertions.NotNull(this.choice.Options, null);
    global::DripSharp.Testing.JavaAssertions.NotNull(this.choice.Value, null);
  }

  internal virtual void TestExportValuesGetterSetter() {
    this.choice.Options = this.exportValues;
    global::DripSharp.Testing.JavaAssertions.Equal(this.exportValues,
      this.choice.OptionsDisplayValues, null);
    global::DripSharp.Testing.JavaAssertions.Equal(this.exportValues,
      this.choice.OptionsExportValues, null);
    this.choice.SetTopIndex((int?)(1));
    this.choice.SetValue(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.ListGet(this.exportValues, 2)));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.ListGet(this.exportValues,
      2), global::DripSharp.Runtime.JavaCompat.ListGet(this.choice.Value, 0), null);
    this.choice.SetTopIndex((int?)default!);
    global::DripSharp.PdfCarton.Cos.COSArray optItem
      = (global::DripSharp.PdfCarton.Cos.COSArray)(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Opt)!);
    global::DripSharp.Testing.JavaAssertions.NotNull(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Opt),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(optItem.Size(),
      global::DripSharp.Runtime.JavaCompat.CollectionCount(this.exportValues), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.ListGet(this.exportValues,
      0), optItem.GetString(0), null);
    global::System.Collections.Generic.IList<string> retrievedOptions = this.choice.Options;
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.CollectionCount(retrievedOptions),
      global::DripSharp.Runtime.JavaCompat.CollectionCount(this.exportValues), null);
    global::DripSharp.Testing.JavaAssertions.Equal(retrievedOptions, this.exportValues, null);
  }

  internal virtual void TestFieldValueSetterGetter() {
    this.choice.Options = this.exportValues;
    this.choice.IsMultiSelect = true;
    this.choice.Value = this.exportValues;
    global::DripSharp.PdfCarton.Cos.COSArray valueItems
      = (global::DripSharp.PdfCarton.Cos.COSArray)(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.V)!);
    global::DripSharp.Testing.JavaAssertions.NotNull(valueItems, null);
    global::DripSharp.Testing.JavaAssertions.Equal(valueItems.Size(),
      global::DripSharp.Runtime.JavaCompat.CollectionCount(this.exportValues), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.ListGet(this.exportValues,
      0), valueItems.GetString(0), null);
    global::DripSharp.PdfCarton.Cos.COSArray indexItems
      = (global::DripSharp.PdfCarton.Cos.COSArray)(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.I)!);
    global::DripSharp.Testing.JavaAssertions.NotNull(indexItems, null);
    global::DripSharp.Testing.JavaAssertions.Equal(indexItems.Size(),
      global::DripSharp.Runtime.JavaCompat.CollectionCount(this.exportValues), null);
    this.choice.SetValue(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "export01"));
    indexItems
      = (global::DripSharp.PdfCarton.Cos.COSArray)(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.I)!);
    global::DripSharp.Testing.JavaAssertions.Null(indexItems, null);
  }

  internal virtual void TestMultiselect() {
    this.choice.Options = this.exportValues;
    this.choice.IsMultiSelect = false;
    global::System.Exception exception
      = global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(() => {
        this.choice.Value = this.exportValues;
      }, null);
    global::DripSharp.Testing.JavaAssertions.Equal("The list box does not allow multiple selections.",
      global::DripSharp.Runtime.JavaCompat.ExceptionMessage(exception), null);
    this.choice.IsMultiSelect = true;
    this.choice.Value = this.exportValues;
  }

  internal virtual void TestOptIsRemovedForNull() {
    this.choice.Options = this.exportValues;
    global::DripSharp.Testing.JavaAssertions.NotNull(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Opt),
      null);
    this.choice.Options = (global::System.Collections.Generic.IList<string>)default!;
    global::DripSharp.Testing.JavaAssertions.Null(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Opt),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::System.Array.Empty<object>(),
      this.choice.Options, null);
  }

  internal virtual void TestSetExportAndDisplay() {
    this.choice.SetOptions(this.exportValues, this.displayValues);
    global::DripSharp.Testing.JavaAssertions.Equal(this.displayValues,
      this.choice.OptionsDisplayValues, null);
    global::DripSharp.Testing.JavaAssertions.Equal(this.exportValues,
      this.choice.OptionsExportValues, null);
  }

  internal virtual void TestSortOption() {
    this.choice.SetOptions(this.exportValues, this.displayValues);
    global::DripSharp.Testing.JavaAssertions.Equal("display02",
      global::DripSharp.Runtime.JavaCompat.ListGet(this.choice.OptionsDisplayValues, 0), null);
    this.choice.IsSort = true;
    this.choice.SetOptions(this.exportValues, this.displayValues);
    global::DripSharp.Testing.JavaAssertions.Equal("display01",
      global::DripSharp.Runtime.JavaCompat.ListGet(this.choice.OptionsDisplayValues, 0), null);
    global::DripSharp.Testing.JavaAssertions.Equal("display02",
      global::DripSharp.Runtime.JavaCompat.ListGet(this.choice.OptionsDisplayValues, 1), null);
    global::DripSharp.Testing.JavaAssertions.Equal("display03",
      global::DripSharp.Runtime.JavaCompat.ListGet(this.choice.OptionsDisplayValues, 2), null);
  }

  internal virtual void TestEmptyOptionsNotNull() {
    this.choice.SetOptions((global::System.Collections.Generic.IList<string>)default!,
      this.displayValues);
    global::DripSharp.Testing.JavaAssertions.Null(this.choice.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Opt),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::System.Array.Empty<object>(),
      this.choice.Options, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::System.Array.Empty<object>(),
      this.choice.OptionsDisplayValues, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::System.Array.Empty<object>(),
      this.choice.OptionsExportValues, null);
  }

  internal virtual void TestExceptionForDifferentNumberOfEntries() {
    global::DripSharp.Runtime.JavaCompat.ListRemove(this.exportValues, 1);
    global::System.Exception exception
      = global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(() => {
        this.choice.SetOptions(this.exportValues, this.displayValues);
      }, null);
    global::DripSharp.Testing.JavaAssertions.Equal("The number of entries for exportValue and displayValue shall be the same.",
      global::DripSharp.Runtime.JavaCompat.ExceptionMessage(exception), null);
  }

  internal virtual void TearDown() {
    global::DripSharp.PdfCarton.IO.IOUtils.CloseQuietly(this.doc);
  }

  [Xunit.Fact]
  public void __Upstream_2986283831_9f157f6d871153b8() {
    this.SetUp();
    try {
      this.TestEmptyOptionsNotNull();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_4167512003_e827b92272664052() {
    this.SetUp();
    try {
      this.TestExceptionForDifferentNumberOfEntries();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_1175854386_65cec81e2a78f69b() {
    this.SetUp();
    try {
      this.TestExportValuesGetterSetter();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0672552915_a68cfc4631b87a45() {
    this.SetUp();
    try {
      this.TestFieldValueSetterGetter();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_2130096003_772f58c54ce36c15() {
    this.SetUp();
    try {
      this.TestMultiselect();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_2634957448_291aa75967d201d3() {
    this.SetUp();
    try {
      this.TestNoNullsReturned();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3019016219_20b49bf1ea50cf27() {
    this.SetUp();
    try {
      this.TestOptIsRemovedForNull();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3131828303_e9ca74b454ceedab() {
    this.SetUp();
    try {
      this.TestSetExportAndDisplay();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0602099173_1a82dd5483eb9c0f() {
    this.SetUp();
    try {
      this.TestSortOption();
    } finally {
      this.TearDown();
    }
  }
}
