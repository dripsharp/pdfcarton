// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Pdfparser;

public class EndstreamFilterStreamTest {
  internal virtual void testEndstreamFilterStream() {
    global::DripSharp.PdfCarton.Pdfparser.EndstreamFilterStream feos
      = new global::DripSharp.PdfCarton.Pdfparser.EndstreamFilterStream();
    byte[] tab1 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)) };
    byte[] tab2 = new byte[] { unchecked((byte)(5)), unchecked((byte)(6)),
      unchecked((byte)(7)), unchecked((byte)('\r')), unchecked((byte)('\n')) };
    byte[] tab3 = new byte[] { unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)('\r')), unchecked((byte)('\n')) };
    feos.Filter(tab1, 0, tab1.Length);
    feos.Filter(tab2, 0, tab2.Length);
    feos.Filter(tab3, 0, tab3.Length);
    byte[] expectedResult1 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)), unchecked((byte)(6)),
      unchecked((byte)(7)), unchecked((byte)('\r')), unchecked((byte)('\n')),
      unchecked((byte)(8)), unchecked((byte)(9)) };
    global::DripSharp.Testing.JavaAssertions.Equal((long)(expectedResult1.Length),
      feos.CalculateLength(), null);
    feos = new global::DripSharp.PdfCarton.Pdfparser.EndstreamFilterStream();
    byte[] tab4 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)) };
    byte[] tab5 = new byte[] { unchecked((byte)(5)), unchecked((byte)(6)),
      unchecked((byte)(7)), unchecked((byte)('\r')) };
    byte[] tab6 = new byte[] { unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)('\n')) };
    feos.Filter(tab4, 0, tab4.Length);
    feos.Filter(tab5, 0, tab5.Length);
    feos.Filter(tab6, 0, tab6.Length);
    byte[] expectedResult2 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)), unchecked((byte)(6)),
      unchecked((byte)(7)), unchecked((byte)('\r')), unchecked((byte)(8)),
      unchecked((byte)(9)) };
    global::DripSharp.Testing.JavaAssertions.Equal((long)(expectedResult2.Length),
      feos.CalculateLength(), null);
    feos = new global::DripSharp.PdfCarton.Pdfparser.EndstreamFilterStream();
    byte[] tab7 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)('\r')) };
    byte[] tab8 = new byte[] { unchecked((byte)('\n')), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)('\n')) };
    byte[] tab9 = new byte[] { unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)('\r')) };
    feos.Filter(tab7, 0, tab7.Length);
    feos.Filter(tab8, 0, tab8.Length);
    feos.Filter(tab9, 0, tab9.Length);
    byte[] expectedResult3 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)('\r')),
      unchecked((byte)('\n')), unchecked((byte)(5)), unchecked((byte)(6)), unchecked((byte)(7)),
      unchecked((byte)('\n')), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)('\r')) };
    global::DripSharp.Testing.JavaAssertions.Equal((long)(expectedResult3.Length),
      feos.CalculateLength(), null);
    feos = new global::DripSharp.PdfCarton.Pdfparser.EndstreamFilterStream();
    byte[] tab10 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)('\r')) };
    byte[] tab11 = new byte[] { unchecked((byte)('\n')), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)('\r')) };
    byte[] tab12 = new byte[] { unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)('\r')) };
    byte[] tab13 = new byte[] { unchecked((byte)('\n')) };
    feos.Filter(tab10, 0, tab10.Length);
    feos.Filter(tab11, 0, tab11.Length);
    feos.Filter(tab12, 0, tab12.Length);
    feos.Filter(tab13, 0, tab13.Length);
    byte[] expectedResult4 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)('\r')),
      unchecked((byte)('\n')), unchecked((byte)(5)), unchecked((byte)(6)), unchecked((byte)(7)),
      unchecked((byte)('\r')), unchecked((byte)(8)), unchecked((byte)(9)) };
    global::DripSharp.Testing.JavaAssertions.Equal((long)(expectedResult4.Length),
      feos.CalculateLength(), null);
    feos = new global::DripSharp.PdfCarton.Pdfparser.EndstreamFilterStream();
    byte[] tab14 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)('\r')) };
    byte[] tab15 = new byte[] { unchecked((byte)('\n')), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)('\r')) };
    byte[] tab16 = new byte[] { unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)('\n')) };
    byte[] tab17 = new byte[] { unchecked((byte)('\r')) };
    feos.Filter(tab14, 0, tab14.Length);
    feos.Filter(tab15, 0, tab15.Length);
    feos.Filter(tab16, 0, tab16.Length);
    feos.Filter(tab17, 0, tab17.Length);
    byte[] expectedResult5 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)('\r')),
      unchecked((byte)('\n')), unchecked((byte)(5)), unchecked((byte)(6)), unchecked((byte)(7)),
      unchecked((byte)('\r')), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)('\n')), unchecked((byte)('\r')) };
    global::DripSharp.Testing.JavaAssertions.Equal((long)(expectedResult5.Length),
      feos.CalculateLength(), null);
  }

  internal virtual void testPDFBox2079EmbeddedFile() { {
      global::DripSharp.PdfCarton.Pdmodel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.Pdmodel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "src/test/resources/org/apache/pdfbox/pdfparser"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "embedded_zip.pdf")) });
      global::System.Exception __dripsharpPrimary_111_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.Pdmodel.PDDocumentCatalog catalog = doc.GetDocumentCatalog();
        global::DripSharp.PdfCarton.Pdmodel.PDDocumentNameDictionary names = catalog.GetNames();
        global::DripSharp.PdfCarton.Pdmodel.PDEmbeddedFilesNameTreeNode node
          = names.GetEmbeddedFiles();
        global::System.Collections.Generic.IDictionary<string,
          global::DripSharp.PdfCarton.Pdmodel.Common.Filespecification.PDComplexFileSpecification> map
          = node.GetNames();
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.Runtime.JavaCompat.MapCount(map), null);
        global::DripSharp.PdfCarton.Pdmodel.Common.Filespecification.PDComplexFileSpecification spec
          = global::DripSharp.Runtime.JavaCompat.MapGet(map, "My first attachment");
        global::DripSharp.PdfCarton.Pdmodel.Common.Filespecification.PDEmbeddedFile file
          = spec.GetEmbeddedFile();
        global::System.IO.Stream input = file.CreateInputStream();
        global::DripSharp.Runtime.JavaFile d
          = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "target/test-output"));
        global::DripSharp.PdfCarton.Tests.Support.Mkdirs(d);
        global::DripSharp.Runtime.JavaFile f = global::DripSharp.Runtime.JavaCompat.NewJavaFile(d,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", spec.GetFile())); {
          global::System.IO.Stream os = global::DripSharp.Runtime.JavaCompat.OpenFileOutput(f);
          global::System.Exception __dripsharpPrimary_125_31_0 = null!;
          try {
            global::DripSharp.PdfCarton.IO.IOUtils.Copy(input, os);
          } catch (global::System.Exception __dripsharpCaught_125_31_0) {
            __dripsharpPrimary_125_31_0 = __dripsharpCaught_125_31_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(os, __dripsharpPrimary_125_31_0);
          }
        }
        global::DripSharp.Testing.JavaAssertions.Equal((long)(17660), f.Length, null);
      } catch (global::System.Exception __dripsharpCaught_111_25_0) {
        __dripsharpPrimary_111_25_0 = __dripsharpCaught_111_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_111_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_3414365025_6f7e1572ca709527() {
    try {
      this.testEndstreamFilterStream();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0249735569_9bbaa4ee5f9e2a89() {
    try {
      this.testPDFBox2079EmbeddedFile();
    } finally {
    }
  }
}
