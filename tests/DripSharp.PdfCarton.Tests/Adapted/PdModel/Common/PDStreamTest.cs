// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDStreamTest {
    [Fact]
    public void TestCreateInputStreamNullFilters() {
        using (var doc = new PDDocument()) {
            Stream @is =
                JavaCompat.NewMemoryStream(new byte[] { (byte)12, (byte)34, (byte)56, (byte)78 });
            var pdStream = new PDStream(doc, @is, (COSArray)null);
            JavaAssertions.True(pdStream.Filters.Count == 0, null);
            IList<string> stopFilters = new List<string>();
            stopFilters.Add(COSName.DctDecode.ToString());
            stopFilters.Add(COSName.DctDecodeAbbreviation.ToString());
            @is = pdStream.CreateInputStream(stopFilters);
            JavaAssertions.Equal(12, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(34, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(56, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(78, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(-1, JavaCompat.InputStreamRead(@is), null);
        }
    }

    [Fact]
    public void TestCreateInputStreamEmptyFilters() {
        using (var doc = new PDDocument()) {
            Stream @is =
                JavaCompat.NewMemoryStream(new byte[] { (byte)12, (byte)34, (byte)56, (byte)78 });
            var pdStream = new PDStream(doc, @is, new COSArray());
            JavaAssertions.Equal(0, pdStream.Filters.Count, null);
            IList<string> stopFilters = new List<string>();
            stopFilters.Add(COSName.DctDecode.ToString());
            stopFilters.Add(COSName.DctDecodeAbbreviation.ToString());
            @is = pdStream.CreateInputStream(stopFilters);
            JavaAssertions.Equal(12, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(34, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(56, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(78, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(-1, JavaCompat.InputStreamRead(@is), null);
        }
    }

    [Fact]
    public void TestCreateInputStreamNullStopFilters() {
        using (var doc = new PDDocument()) {
            Stream @is =
                JavaCompat.NewMemoryStream(new byte[] { (byte)12, (byte)34, (byte)56, (byte)78 });
            var pdStream = new PDStream(doc, @is, new COSArray());
            JavaAssertions.Equal(0, pdStream.Filters.Count, null);
            @is = pdStream.CreateInputStream((IList<string>)null);
            JavaAssertions.Equal(12, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(34, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(56, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(78, JavaCompat.InputStreamRead(@is), null);
            JavaAssertions.Equal(-1, JavaCompat.InputStreamRead(@is), null);
        }
    }
}
