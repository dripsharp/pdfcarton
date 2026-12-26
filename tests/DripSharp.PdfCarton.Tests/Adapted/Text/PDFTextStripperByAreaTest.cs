// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Text;

public class PDFTextStripperByAreaTest {
  internal virtual void testSomeMethod() {
    global::DripSharp.Runtime.JavaFile pdfFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "src/test/resources/input"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "eu-001.pdf")); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile });
      global::System.Exception __dripsharpPrimary_38_25_0 = null!;
      try {
        string regionName = "region";
        global::DripSharp.PdfCarton.Text.PDFTextStripperByArea textAreaStripper
          = new global::DripSharp.PdfCarton.Text.PDFTextStripperByArea();
        textAreaStripper.SetShouldSeparateByBeads(false);
        textAreaStripper.SetSortByPosition(true);
        global::SkiaSharp.SKRect rect
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.Rectangle((double)(65), (double)(227),
          (double)(472), (double)(34));
        textAreaStripper.AddRegion(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          regionName), rect);
        textAreaStripper.SetLineSeparator(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          ""));
        textAreaStripper.ExtractRegions(doc.GetPage(0));
        string textForRegion
          = textAreaStripper.GetTextForRegion(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          regionName));
        textForRegion = global::DripSharp.Runtime.JavaCompat.StringTrim(textForRegion);
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("In the following tables you will find the 91 E-PRTR ",
          "pollutants and their thresholds broken down by the 7 groups used in all "),
          "the searches of the E-PRTR website."), textForRegion, null);
        textAreaStripper.RemoveRegion(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          regionName));
        rect = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.Rectangle((double)(230), (double)(370),
          (double)(369), (double)(10));
        textAreaStripper.AddRegion(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          regionName), rect);
        textAreaStripper.ExtractRegions(doc.GetPage(2));
        textForRegion
          = textAreaStripper.GetTextForRegion(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          regionName));
        textForRegion = global::DripSharp.Runtime.JavaCompat.StringTrim(textForRegion);
        global::DripSharp.Testing.JavaAssertions.Equal("Inorganic substances", textForRegion, null);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(textAreaStripper.GetRegions()),
          null);
      } catch (global::System.Exception __dripsharpCaught_38_25_0) {
        __dripsharpPrimary_38_25_0 = __dripsharpCaught_38_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_38_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_4277878055_5b0f17632c6ea298() {
    try {
      this.testSomeMethod();
    } finally {
    }
  }
}
