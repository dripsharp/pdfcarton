// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfParser;

public class EndstreamFilterStreamTest {
    internal virtual void TestEndstreamFilterStream() {
        var feos = new EndstreamFilterStream();
        var tab1 = new byte[] { (byte)1, (byte)2, (byte)3, (byte)4 };
        var tab2 = new byte[] {
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\r'),
            unchecked((byte)'\n'),
        };
        var tab3 = new byte[] { (byte)8, (byte)9, unchecked((byte)'\r'), unchecked((byte)'\n') };
        feos.Filter(tab1, 0, tab1.Length);
        feos.Filter(tab2, 0, tab2.Length);
        feos.Filter(tab3, 0, tab3.Length);
        var expectedResult1 = new byte[] {
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\r'),
            unchecked((byte)'\n'),
            (byte)8,
            (byte)9,
        };
        JavaAssertions.Equal((long)expectedResult1.Length, feos.CalculateLength(), null);
        feos = new EndstreamFilterStream();
        var tab4 = new byte[] { (byte)1, (byte)2, (byte)3, (byte)4 };
        var tab5 = new byte[] { (byte)5, (byte)6, (byte)7, unchecked((byte)'\r') };
        var tab6 = new byte[] { (byte)8, (byte)9, unchecked((byte)'\n') };
        feos.Filter(tab4, 0, tab4.Length);
        feos.Filter(tab5, 0, tab5.Length);
        feos.Filter(tab6, 0, tab6.Length);
        var expectedResult2 = new byte[] {
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\r'),
            (byte)8,
            (byte)9,
        };
        JavaAssertions.Equal((long)expectedResult2.Length, feos.CalculateLength(), null);
        feos = new EndstreamFilterStream();
        var tab7 = new byte[] { (byte)1, (byte)2, (byte)3, (byte)4, unchecked((byte)'\r') };
        var tab8 = new byte[] {
            unchecked((byte)'\n'),
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\n'),
        };
        var tab9 = new byte[] { (byte)8, (byte)9, unchecked((byte)'\r') };
        feos.Filter(tab7, 0, tab7.Length);
        feos.Filter(tab8, 0, tab8.Length);
        feos.Filter(tab9, 0, tab9.Length);
        var expectedResult3 = new byte[] {
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            unchecked((byte)'\r'),
            unchecked((byte)'\n'),
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\n'),
            (byte)8,
            (byte)9,
            unchecked((byte)'\r'),
        };
        JavaAssertions.Equal((long)expectedResult3.Length, feos.CalculateLength(), null);
        feos = new EndstreamFilterStream();
        var tab10 = new byte[] { (byte)1, (byte)2, (byte)3, (byte)4, unchecked((byte)'\r') };
        var tab11 = new byte[] {
            unchecked((byte)'\n'),
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\r'),
        };
        var tab12 = new byte[] { (byte)8, (byte)9, unchecked((byte)'\r') };
        var tab13 = new byte[] { unchecked((byte)'\n') };
        feos.Filter(tab10, 0, tab10.Length);
        feos.Filter(tab11, 0, tab11.Length);
        feos.Filter(tab12, 0, tab12.Length);
        feos.Filter(tab13, 0, tab13.Length);
        var expectedResult4 = new byte[] {
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            unchecked((byte)'\r'),
            unchecked((byte)'\n'),
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\r'),
            (byte)8,
            (byte)9,
        };
        JavaAssertions.Equal((long)expectedResult4.Length, feos.CalculateLength(), null);
        feos = new EndstreamFilterStream();
        var tab14 = new byte[] { (byte)1, (byte)2, (byte)3, (byte)4, unchecked((byte)'\r') };
        var tab15 = new byte[] {
            unchecked((byte)'\n'),
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\r'),
        };
        var tab16 = new byte[] { (byte)8, (byte)9, unchecked((byte)'\n') };
        var tab17 = new byte[] { unchecked((byte)'\r') };
        feos.Filter(tab14, 0, tab14.Length);
        feos.Filter(tab15, 0, tab15.Length);
        feos.Filter(tab16, 0, tab16.Length);
        feos.Filter(tab17, 0, tab17.Length);
        var expectedResult5 = new byte[] {
            (byte)1,
            (byte)2,
            (byte)3,
            (byte)4,
            unchecked((byte)'\r'),
            unchecked((byte)'\n'),
            (byte)5,
            (byte)6,
            (byte)7,
            unchecked((byte)'\r'),
            (byte)8,
            (byte)9,
            unchecked((byte)'\n'),
            unchecked((byte)'\r'),
        };
        JavaAssertions.Equal((long)expectedResult5.Length, feos.CalculateLength(), null);
    }

    internal virtual void TestPDFBox2079EmbeddedFile() {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdfparser"),
                Support.TestPath("pdfbox", "embedded_zip.pdf")
            )
        )) {
            var catalog = doc.DocumentCatalog;
            var names = catalog.Names;
            var node = names.EmbeddedFiles;
            var map = node.Names;
            JavaAssertions.Equal(1, map.Count, null);
            var spec = JavaCompat.MapGet(map, "My first attachment");
            var file = spec.EmbeddedFile;
            Stream input = file.CreateInputStream();
            var d = Support.TestFile(Support.TestPath("pdfbox", "target/test-output"));
            Support.Mkdirs(d);
            var f = JavaCompat.NewJavaFile(d, Support.TestPath("pdfbox", spec.File));
            using (var os = JavaCompat.OpenFileOutput(f)) {
                IOUtils.Copy(input, os);
            }
            JavaAssertions.Equal((long)17660, f.Length, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_3414365025_6f7e1572ca709527() {
        try {
            TestEndstreamFilterStream();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0249735569_9bbaa4ee5f9e2a89() {
        try {
            TestPDFBox2079EmbeddedFile();
        } finally { }
    }
}
