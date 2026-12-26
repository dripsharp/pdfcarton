// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageTree {
    PDDocument doc = null;

    internal virtual void TearDown() {
        if (this.doc != null) {
            this.doc.Dispose();
        }
    }

    internal virtual void IndexOfPageFromOutlineDestination() {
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

    internal virtual void PositiveSingleLevel() {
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

    internal virtual void PositiveMultipleLevel() {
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

    internal virtual void Negative() {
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

    internal virtual void TestInsertBeforeBlankPage() {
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

    internal virtual void TestInsertAfterBlankPage() {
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

    internal virtual void TestNodeLoop() {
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

    [Xunit.Fact]
    public void __Upstream_0741398094_1d48805557be044d() {
        try {
            IndexOfPageFromOutlineDestination();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3068595253_b2ce2c46fa0dee58() {
        try {
            Negative();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0380740059_dc9e2175b8531e7c() {
        try {
            PositiveMultipleLevel();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3337411683_dca72a9c74c04875() {
        try {
            PositiveSingleLevel();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0260301394_c4248996fbf60349() {
        try {
            TestInsertAfterBlankPage();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2065400793_6955cc28279dfeec() {
        try {
            TestInsertBeforeBlankPage();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3984658040_5ec56271287c11c4() {
        try {
            TestNodeLoop();
        } finally {
            TearDown();
        }
    }
}
