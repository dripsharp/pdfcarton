// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDPage {
    internal virtual void TestAddingPageAfterCreatingAnnotation() {
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            var acroForm = new PDAcroForm(document);
            document.DocumentCatalog.AcroForm = acroForm;
            var textField = new PDTextField(acroForm);
            textField.PartialName = "testField";
            var widget = textField.Widgets[0];
            widget.Rectangle = new PDRectangle(100, 700, 200, 20);
            widget.Page = page;
            page.Annotations.Add(widget);
            acroForm.Fields.Add(textField);
            JavaAssertions.DoesNotThrow(() => document.AddPage(page), null);
            document.Save(new JavaByteArrayOutputStream());
            document.Dispose();
        }
    }

    internal virtual void TestNullThreadBeads() {
        using (var document = new PDDocument()) {
            var page = new PDPage();
            JavaAssertions.Equal(0, page.ThreadBeads.Count, null);
            page.ThreadBeads = new List<PDThreadBead>();
            JavaAssertions.Equal(0, page.ThreadBeads.Count, null);
            page.ThreadBeads = (IList<PDThreadBead>)null;
            JavaAssertions.Equal(0, page.ThreadBeads.Count, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_2741754722_cce5ba33a3fb4bd3() {
        try {
            TestAddingPageAfterCreatingAnnotation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4286385834_fb3042ee298a6d3a() {
        try {
            TestNullThreadBeads();
        } finally { }
    }
}
