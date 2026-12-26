// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Text;

public class PDFTextStripperByAreaTest {
    internal virtual void TestSomeMethod() {
        var pdfFile = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "src/test/resources/input"),
            Support.TestPath("pdfbox", "eu-001.pdf")
        );
        using (var doc = Loader.LoadPDF(pdfFile)) {
            string regionName = "region";
            var textAreaStripper = new PDFTextStripperByArea();
            textAreaStripper.SetShouldSeparateByBeads(false);
            textAreaStripper.SortByPosition = true;
            var rect = DrawingHelpers.Rectangle(65, 227, 472, 34);
            textAreaStripper.AddRegion(Support.TestPath("pdfbox", regionName), rect);
            textAreaStripper.LineSeparator = "";
            textAreaStripper.ExtractRegions(doc.GetPage(0));
            var textForRegion =
                textAreaStripper.GetTextForRegion(Support.TestPath("pdfbox", regionName));
            textForRegion = JavaCompat.StringTrim(textForRegion);
            JavaAssertions.Equal(
                "In the following tables you will find the 91 E-PRTR pollutants and their thresholds broken down by the 7 groups used in all the searches of the E-PRTR website.",
                textForRegion,
                null
            );
            textAreaStripper.RemoveRegion(Support.TestPath("pdfbox", regionName));
            rect = DrawingHelpers.Rectangle(230, 370, 369, 10);
            textAreaStripper.AddRegion(Support.TestPath("pdfbox", regionName), rect);
            textAreaStripper.ExtractRegions(doc.GetPage(2));
            textForRegion =
                textAreaStripper.GetTextForRegion(Support.TestPath("pdfbox", regionName));
            textForRegion = JavaCompat.StringTrim(textForRegion);
            JavaAssertions.Equal("Inorganic substances", textForRegion, null);
            JavaAssertions.Equal(1, textAreaStripper.Regions.Count, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_4277878055_5b0f17632c6ea298() {
        try {
            TestSomeMethod();
        } finally { }
    }
}
