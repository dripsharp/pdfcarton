// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDStreamTest {
    internal virtual void TestCreateInputStreamNullFilters() {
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

    internal virtual void TestCreateInputStreamEmptyFilters() {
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

    internal virtual void TestCreateInputStreamNullStopFilters() {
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

    [Xunit.Fact]
    public void __Upstream_1289279210_1b46c23f1c073fc1() {
        try {
            TestCreateInputStreamEmptyFilters();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0877342712_c7479e3a009221c7() {
        try {
            TestCreateInputStreamNullFilters();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1869009686_fc3ff4c5c4a0add7() {
        try {
            TestCreateInputStreamNullStopFilters();
        } finally { }
    }
}
