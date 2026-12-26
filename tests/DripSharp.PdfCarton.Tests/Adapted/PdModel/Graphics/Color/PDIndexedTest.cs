// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDIndexedTest {
    internal virtual void TestFactory() {
        PDColorSpace baseColorspace = PDDeviceRGB.Instance;
        int hival = 5;
        var stringLookupData =
            JavaCompat.ReplaceOrdinal("AA1166 112233 000000 FEDC01 4561FE DC34DA", " ", "");
        var outputString = $"/Indexed /DeviceRGB 5 <{stringLookupData}>";
        var lookupData =
            COSString.ParseHex(Support.TestPath("pdfbox", stringLookupData)).GetBytes();
        var pdIndexed = PDIndexed.Create(baseColorspace, hival, lookupData);
        var indexedCOSArray = (COSArray)pdIndexed.COSObject;
        JavaAssertions.Equal(
            hival,
            ((COSNumber)indexedCOSArray.GetObject(2)).IntValue,
            "unexpected value for hival"
        );
        JavaAssertions.Equal(COSName.Indexed.Value, pdIndexed.Name, "unexpected value for name");
        JavaAssertions.Equal(
            baseColorspace,
            pdIndexed.BaseColorSpace,
            "unexpected value for base colorspace"
        );
        var lookupDataString = ((COSString)indexedCOSArray.GetObject(3)).ToHexString();
        JavaAssertions.Equal(
            stringLookupData,
            lookupDataString,
            "unexpected value for lookup data"
        );
        using (var document = new PDDocument()) {
            var page = new PDPage();
            var resources = new PDResources();
            resources.Add(pdIndexed);
            page.Resources = resources;
            document.AddPage(page);
            var baos = new JavaByteArrayOutputStream();
            document.Save(baos, CompressParameters.NoCompression);
            var pdfAsString = Support.OutputText(baos);
            JavaAssertions.True(
                pdfAsString.Contains(outputString),
                "output doesn't match expected string"
            );
        }
    }

    internal virtual void TestFactoryParameterChecks() {
        PDColorSpace baseColorspace = PDDeviceRGB.Instance;
        var lookupDataEmpty = new byte[5];
        int hival = 5;
        var stringLookupData =
            JavaCompat.ReplaceOrdinal("AA1166 112233 000000 FEDC01 4561FE DC34DA", " ", "");
        var lookupData =
            COSString.ParseHex(Support.TestPath("pdfbox", stringLookupData)).GetBytes();
        JavaAssertions.Throws<ArgumentException>(
            () => PDIndexed.Create(baseColorspace, 0, (byte[])null),
            null
        );
        JavaAssertions.Throws<ArgumentException>(
            () => PDIndexed.Create((PDColorSpace)null, 0, lookupDataEmpty),
            null
        );
        JavaAssertions.Throws<ArgumentException>(
            () => PDIndexed.Create(baseColorspace, -1, lookupDataEmpty),
            null
        );
        JavaAssertions.Throws<ArgumentException>(
            () => PDIndexed.Create(baseColorspace, 256, lookupDataEmpty),
            null
        );
        JavaAssertions.Throws<ArgumentException>(
            () => PDIndexed.Create(baseColorspace, hival, lookupDataEmpty),
            null
        );
        var lookupDataOK = lookupData;
        JavaAssertions.DoesNotThrow(
            () => PDIndexed.Create(baseColorspace, hival, lookupDataOK),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_0663002136_6d62f590f88936c0() {
        try {
            TestFactory();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0722903612_c94f64557b823b84() {
        try {
            TestFactoryParameterChecks();
        } finally { }
    }
}
