// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDIndexedTest {
  internal virtual void testFactory() {
    global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDColorSpace baseColorspace
      = global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance;
    int hival = 5;
    string stringLookupData
      = global::DripSharp.Runtime.JavaCompat.ReplaceOrdinal("AA1166 112233 000000 FEDC01 4561FE DC34DA",
      " ", "");
    string outputString
      = global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("/Indexed /DeviceRGB 5 <",
      stringLookupData), ">");
    byte[] lookupData
      = global::DripSharp.PdfCarton.Cos.COSString.ParseHex(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      stringLookupData)).GetBytes();
    global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed pdIndexed
      = global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed.Create(baseColorspace, hival,
      lookupData);
    global::DripSharp.PdfCarton.Cos.COSArray indexedCOSArray
      = (global::DripSharp.PdfCarton.Cos.COSArray)(pdIndexed.GetCOSObject()!);
    global::DripSharp.Testing.JavaAssertions.Equal(hival,
      ((global::DripSharp.PdfCarton.Cos.COSNumber)(indexedCOSArray.GetObject(2)!)).IntValue(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "unexpected value for hival"));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Indexed.GetName(),
      pdIndexed.GetName(), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "unexpected value for name"));
    global::DripSharp.Testing.JavaAssertions.Equal(baseColorspace, pdIndexed.GetBaseColorSpace(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "unexpected value for base colorspace"));
    string lookupDataString
      = ((global::DripSharp.PdfCarton.Cos.COSString)(indexedCOSArray.GetObject(3)!)).ToHexString();
    global::DripSharp.Testing.JavaAssertions.Equal(stringLookupData, lookupDataString,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "unexpected value for lookup data")); {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_66_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        global::DripSharp.PdfCarton.PdModel.PDResources resources
          = new global::DripSharp.PdfCarton.PdModel.PDResources();
        resources.Add(pdIndexed);
        page.SetResources(resources);
        document.AddPage(page);
        global::DripSharp.Runtime.JavaByteArrayOutputStream baos
          = new global::DripSharp.Runtime.JavaByteArrayOutputStream();
        document.Save(baos,
          global::DripSharp.PdfCarton.PdfWriter.Compress.CompressParameters.NoCompression);
        string pdfAsString = global::DripSharp.PdfCarton.Tests.Support.OutputText(baos);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(pdfAsString,
          outputString), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "output doesn't match expected string"));
      } catch (global::System.Exception __dripsharpCaught_66_25_0) {
        __dripsharpPrimary_66_25_0 = __dripsharpCaught_66_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_66_25_0);
      }
    }
  }

  internal virtual void testFactoryParameterChecks() {
    global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDColorSpace baseColorspace
      = global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance;
    byte[] lookupDataEmpty = new byte[5];
    int hival = 5;
    string stringLookupData
      = global::DripSharp.Runtime.JavaCompat.ReplaceOrdinal("AA1166 112233 000000 FEDC01 4561FE DC34DA",
      " ", "");
    byte[] lookupData
      = global::DripSharp.PdfCarton.Cos.COSString.ParseHex(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      stringLookupData)).GetBytes();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed.Create(baseColorspace, 0,
      (byte[])default!), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed.Create((global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDColorSpace)default!,
      0, lookupDataEmpty), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed.Create(baseColorspace,
      unchecked(-1), lookupDataEmpty), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed.Create(baseColorspace, 256,
      lookupDataEmpty), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed.Create(baseColorspace, hival,
      lookupDataEmpty), null);
    byte[] lookupDataOK = lookupData;
    global::DripSharp.Testing.JavaAssertions.DoesNotThrow(()
      => global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDIndexed.Create(baseColorspace, hival,
      lookupDataOK), null);
  }

  [Xunit.Fact]
  public void __Upstream_0663002136_6d62f590f88936c0() {
    try {
      this.testFactory();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0722903612_c94f64557b823b84() {
    try {
      this.testFactoryParameterChecks();
    } finally {
    }
  }
}
