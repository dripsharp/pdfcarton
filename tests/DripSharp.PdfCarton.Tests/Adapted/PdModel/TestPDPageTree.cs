// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageTree : System.IDisposable {
    PDDocument doc = null;

    public void Dispose() {
        TearDown();
    }

    internal virtual void TearDown() {
        if (this.doc != null) {
            this.doc.Dispose();
        }
    }

    [Fact]
    public void IndexOfPageFromOutlineDestination() {
        this.doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDPageTree),
                    Support.TestPath("pdfbox", "with_outline.pdf")
                )
            )
        );
        var outline = this.doc.DocumentCatalog.DocumentOutline;
        foreach (var current in outline.Children()) {
            if (current.Title.Contains("Second")) {
                JavaAssertions.Equal(
                    2,
                    this.doc.Pages.IndexOf(current.FindDestinationPage(this.doc)),
                    null
                );
            }
        }
    }

    [Fact]
    public void PositiveSingleLevel() {
        this.doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDPageTree),
                    Support.TestPath("pdfbox", "with_outline.pdf")
                )
            )
        );
        for (int i = 0; i < this.doc.NumberOfPages; i++) {
            JavaAssertions.Equal(i, this.doc.Pages.IndexOf(this.doc.GetPage(i)), null);
        }
    }

    [Fact]
    public void PositiveMultipleLevel() {
        this.doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDPageTree),
                    Support.TestPath("pdfbox", "page_tree_multiple_levels.pdf")
                )
            )
        );
        for (int i = 0; i < this.doc.NumberOfPages; i++) {
            JavaAssertions.Equal(i, this.doc.Pages.IndexOf(this.doc.GetPage(i)), null);
        }
    }

    [Fact]
    public void Negative() {
        this.doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDPageTree),
                    Support.TestPath("pdfbox", "with_outline.pdf")
                )
            )
        );
        JavaAssertions.Equal(-1, this.doc.Pages.IndexOf(new PDPage()), null);
    }

    [Fact]
    public void TestInsertBeforeBlankPage() {
        using (var document = new PDDocument()) {
            var pageOne = new PDPage();
            var pageTwo = new PDPage();
            var pageThree = new PDPage();
            document.AddPage(pageOne);
            document.AddPage(pageTwo);
            document.Pages.InsertBefore(pageThree, pageTwo);
            JavaAssertions.Equal(
                0,
                document.Pages.IndexOf(pageOne),
                Support.TestPath("pdfbox", "Page one should be placed at index 0.")
            );
            JavaAssertions.Equal(
                2,
                document.Pages.IndexOf(pageTwo),
                Support.TestPath("pdfbox", "Page two should be placed at index 2.")
            );
            JavaAssertions.Equal(
                1,
                document.Pages.IndexOf(pageThree),
                Support.TestPath("pdfbox", "Page three should be placed at index 1.")
            );
        }
    }

    [Fact]
    public void TestInsertAfterBlankPage() {
        using (var document = new PDDocument()) {
            var pageOne = new PDPage();
            var pageTwo = new PDPage();
            var pageThree = new PDPage();
            document.AddPage(pageOne);
            document.AddPage(pageTwo);
            document.Pages.InsertAfter(pageThree, pageTwo);
            JavaAssertions.Equal(
                0,
                document.Pages.IndexOf(pageOne),
                Support.TestPath("pdfbox", "Page one should be placed at index 0.")
            );
            JavaAssertions.Equal(
                1,
                document.Pages.IndexOf(pageTwo),
                Support.TestPath("pdfbox", "Page two should be placed at index 1.")
            );
            JavaAssertions.Equal(
                2,
                document.Pages.IndexOf(pageThree),
                Support.TestPath("pdfbox", "Page three should be placed at index 2.")
            );
        }
    }

    [Fact]
    public void TestNodeLoop() {
        this.doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDPageTree),
                    Support.TestPath("pdfbox", "PDFBOX-6040-nodeloop.pdf")
                )
            )
        );
        JavaAssertions.Null(this.doc.GetPage(0).Resources, null);
    }
}
