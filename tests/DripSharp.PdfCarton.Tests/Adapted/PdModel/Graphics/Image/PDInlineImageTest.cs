// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class PDInlineImageTest {
    static readonly JavaFile TESTRESULTSDIR;

    internal static void SetUp() {
        Support.Mkdirs(TESTRESULTSDIR);
    }

    internal virtual void TestInlineImage() {
        var dict = new COSDictionary();
        dict.SetBoolean(COSName.Im, true);
        int width = 31;
        int height = 27;
        dict.SetInt(COSName.W, width);
        dict.SetInt(COSName.H, height);
        dict.SetInt(COSName.Bpc, 1);
        var rowbytes = width / 8;
        if (rowbytes * 8 < width) {
            ++rowbytes;
        }
        var datalen = rowbytes * height;
        var data = new byte[datalen];
        for (int i = 0; i < datalen; ++i) {
            data[i] =
                (byte)(((i / 4) % 2) == 0 ? (sbyte)(byte)JavaCompat.ParseInt("10101010", 2) : 0);
        }
        var inlineImage1 = new PDInlineImage(dict, data, (PDResources)null);
        JavaAssertions.True(inlineImage1.IsStencil, null);
        JavaAssertions.Equal(width, inlineImage1.Width, null);
        JavaAssertions.Equal(height, inlineImage1.Height, null);
        JavaAssertions.Equal(1, inlineImage1.BitsPerComponent, null);
        var dict2 = new COSDictionary();
        dict2.AddAll(dict);
        var decodeArray = new COSArray();
        decodeArray.Add(COSInteger.One);
        decodeArray.Add(COSInteger.Zero);
        dict2.SetItem(COSName.Decode, decodeArray);
        var inlineImage2 = new PDInlineImage(dict2, data, (PDResources)null);
        IPaint paint = DrawingHelpers.ColorFromComponents(0, 0, 0);
        var stencilImage = inlineImage1.GetStencilImage(paint);
        JavaAssertions.Equal(width, DrawingHelpers.GetImageWidth(stencilImage), null);
        JavaAssertions.Equal(height, DrawingHelpers.GetImageHeight(stencilImage), null);
        var stencilImage2 = inlineImage2.GetStencilImage(paint);
        JavaAssertions.Equal(width, DrawingHelpers.GetImageWidth(stencilImage2), null);
        JavaAssertions.Equal(height, DrawingHelpers.GetImageHeight(stencilImage2), null);
        var image1 = inlineImage1.Image;
        JavaAssertions.Equal(width, DrawingHelpers.GetImageWidth(image1), null);
        JavaAssertions.Equal(height, DrawingHelpers.GetImageHeight(image1), null);
        var image2 = inlineImage2.Image;
        JavaAssertions.Equal(width, DrawingHelpers.GetImageWidth(image2), null);
        JavaAssertions.Equal(height, DrawingHelpers.GetImageHeight(image2), null);
        var writeOk = Support.WriteImage(
            image1,
            "png",
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/inline-grid1.png"
                )
            )
        );
        JavaAssertions.True(writeOk, null);
        var bim1 = DrawingHelpers.ReadImage(
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/inline-grid1.png"
                )
            )
        );
        JavaAssertions.NotNull(bim1, null);
        JavaAssertions.Equal(width, DrawingHelpers.GetImageWidth(bim1), null);
        JavaAssertions.Equal(height, DrawingHelpers.GetImageHeight(bim1), null);
        writeOk = Support.WriteImage(
            image2,
            "png",
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/inline-grid2.png"
                )
            )
        );
        JavaAssertions.True(writeOk, null);
        var bim2 = DrawingHelpers.ReadImage(
            Support.TestFile(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/inline-grid2.png"
                )
            )
        );
        JavaAssertions.NotNull(bim2, null);
        JavaAssertions.Equal(width, DrawingHelpers.GetImageWidth(bim2), null);
        JavaAssertions.Equal(height, DrawingHelpers.GetImageHeight(bim2), null);
        for (int x = 0; x < width; ++x) {
            for (int y = 0; y < height; ++y) {
                if ((x % 2) == 0 && (y % 2) == 0) {
                    JavaAssertions.Equal(
                        16777215,
                        DrawingHelpers.GetRgb(bim1, x, y) & 16777215,
                        null
                    );
                } else {
                    JavaAssertions.Equal(0, DrawingHelpers.GetRgb(bim1, x, y) & 16777215, null);
                }
            }
        }
        for (int x = 0; x < width; ++x) {
            for (int y = 0; y < height; ++y) {
                if ((x % 2) == 0 && (y % 2) == 0) {
                    JavaAssertions.Equal(0, DrawingHelpers.GetRgb(bim2, x, y) & 16777215, null);
                } else {
                    JavaAssertions.Equal(
                        16777215,
                        DrawingHelpers.GetRgb(bim2, x, y) & 16777215,
                        null
                    );
                }
            }
        }
        var pdfFile =
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "inline.pdf"));
        using (var document = new PDDocument()) {
            var page = new PDPage();
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                contentStream.DrawImage(inlineImage1, 150, 400);
                contentStream.DrawImage(
                    inlineImage1,
                    150,
                    500,
                    inlineImage1.Width * 2,
                    inlineImage1.Height * 2
                );
                contentStream.DrawImage(
                    inlineImage1,
                    150,
                    600,
                    inlineImage1.Width * 4,
                    inlineImage1.Height * 4
                );
                contentStream.DrawImage(inlineImage2, 350, 400);
                contentStream.DrawImage(
                    inlineImage2,
                    350,
                    500,
                    inlineImage2.Width * 2,
                    inlineImage2.Height * 2
                );
                contentStream.DrawImage(
                    inlineImage2,
                    350,
                    600,
                    inlineImage2.Width * 4,
                    inlineImage2.Height * 4
                );
            }
            document.Save(pdfFile);
        }

        using (var document = Loader.LoadPDF(pdfFile)) {
            new PDFRenderer(document).RenderImage(0);
        }
    }

    internal virtual void TestShortCCITT1() {
        var ba = new byte[] {
            (byte)8,
            (byte)16,
            (byte)32,
            (byte)64,
            (byte)0x81,
            (byte)2,
            (byte)4,
            (byte)8,
            (byte)16,
            (byte)0,
            (byte)64,
            (byte)4,
            (byte)0,
            (byte)64,
            (byte)4,
            (byte)0,
            (byte)64,
            (byte)4,
        };
        DoInlineCcittImage(23, 10, ba);
    }

    internal virtual void TestShortCCITT2() {
        var ba = new byte[] {
            (byte)8,
            (byte)16,
            (byte)32,
            (byte)64,
            (byte)0x81,
            (byte)2,
            (byte)0,
            (byte)8,
            (byte)0,
            (byte)0x80,
            (byte)8,
            (byte)8,
            (byte)0x80,
            (byte)8,
            (byte)0,
            (byte)0x80,
        };
        DoInlineCcittImage(23, 7, ba);
    }

    internal virtual void TestShortCCITT3() {
        var ba = new byte[] {
            (byte)103,
            (byte)44,
            (byte)103,
            (byte)44,
            (byte)103,
            (byte)44,
            (byte)103,
            (byte)44,
            (byte)0,
            (byte)16,
            (byte)1,
            (byte)0,
            (byte)16,
            (byte)1,
            (byte)0,
            (byte)16,
            (byte)1,
            (byte)10,
        };
        DoInlineCcittImage(683, 4, ba);
    }

    void DoInlineCcittImage(int width, int height, byte[] ba) {
        var dict = new COSDictionary();
        dict.SetInt(COSName.W, width);
        dict.SetInt(COSName.H, height);
        dict.SetInt(COSName.Bpc, 1);
        var array = new COSArray();
        array.Add(COSInteger.One);
        array.Add(COSInteger.Zero);
        dict.SetItem(COSName.D, array);
        dict.SetBoolean(COSName.Im, true);
        dict.SetItem(COSName.F, COSName.CcittfaxDecodeAbbreviation);
        var dict2 = new COSDictionary();
        dict2.SetInt(COSName.Columns, dict.GetInt(COSName.W));
        dict.SetItem(COSName.Dp, dict2);
        var inlineImage = new PDInlineImage(dict, ba, (PDResources)null);
        JavaAssertions.Equal(true, inlineImage.IsStencil, null);
        JavaAssertions.Equal(false, inlineImage.IsEmpty, null);
        JavaAssertions.Equal(false, inlineImage.Interpolate, null);
        JavaAssertions.Equal(dict, inlineImage.COSObject, null);
        JavaAssertions.Equal(PDDeviceGray.Instance, inlineImage.ColorSpace, null);
        JavaAssertions.Equal(1, inlineImage.BitsPerComponent, null);
        JavaAssertions.Equal("tiff", inlineImage.Suffix, null);
        var bim = inlineImage.Image;
        JavaAssertions.Equal(width, DrawingHelpers.GetImageWidth(bim), null);
        JavaAssertions.Equal(height, DrawingHelpers.GetImageHeight(bim), null);
        JavaAssertions.Equal(inlineImage.Width, DrawingHelpers.GetImageWidth(bim), null);
        JavaAssertions.Equal(inlineImage.Height, DrawingHelpers.GetImageHeight(bim), null);
        JavaAssertions.Equal(DrawingHelpers.TYPE_BYTE_GRAY, DrawingHelpers.GetImageType(bim), null);
        var dbb = (DataBufferByte)DrawingHelpers.GetRaster(bim).DataBuffer;
        JavaAssertions.Equal(
            DrawingHelpers.GetImageWidth(bim) * DrawingHelpers.GetImageHeight(bim),
            dbb.Size,
            null
        );
        var data = dbb.Data;
        for (int i = 0; i < data.Length; ++i) {
            JavaAssertions.Equal(0, (int)(sbyte)data[i], null);
        }
    }

    internal virtual void TestGetDecodeWithInvalidType() {
        var dict = new COSDictionary();
        dict.SetBoolean(COSName.Im, true);
        dict.SetInt(COSName.W, 1);
        dict.SetInt(COSName.H, 1);
        dict.SetInt(COSName.Bpc, 1);
        dict.SetInt(COSName.D, 123);
        var data = new byte[] { (byte)0 };
        var inlineImage = new PDInlineImage(dict, data, (PDResources)null);
        JavaAssertions.Null(
            inlineImage.Decode,
            Support.TestPath("pdfbox", "getDecode() should return null for non-array /D value")
        );
        var dict2 = new COSDictionary();
        dict2.SetBoolean(COSName.Im, true);
        dict2.SetInt(COSName.W, 1);
        dict2.SetInt(COSName.H, 1);
        dict2.SetInt(COSName.Bpc, 1);
        var decodeArray = new COSArray();
        decodeArray.Add(COSInteger.One);
        decodeArray.Add(COSInteger.Zero);
        dict2.SetItem(COSName.D, decodeArray);
        var inlineImage2 = new PDInlineImage(dict2, data, (PDResources)null);
        JavaAssertions.NotNull(
            inlineImage2.Decode,
            Support.TestPath("pdfbox", "getDecode() should return array for valid /D value")
        );
        JavaAssertions.Equal(2, inlineImage2.Decode.Count, null);
        var dict3 = new COSDictionary();
        dict3.SetBoolean(COSName.Im, true);
        dict3.SetInt(COSName.W, 1);
        dict3.SetInt(COSName.H, 1);
        dict3.SetInt(COSName.Bpc, 1);
        var inlineImage3 = new PDInlineImage(dict3, data, (PDResources)null);
        JavaAssertions.Null(
            inlineImage3.Decode,
            Support.TestPath("pdfbox", "getDecode() should return null when /D is not set")
        );
    }

    [Xunit.Fact]
    public void __Upstream_2701292121_2d1dba1ceccccd6c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetDecodeWithInvalidType();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4123394640_d94a1c9e7d3f221a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestInlineImage();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1940895922_4bcf937853fb99bc() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestShortCCITT1();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1940895923_00255b1a3ffe4d7a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestShortCCITT2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1940895924_7e96819c067b281b() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestShortCCITT3();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static PDInlineImageTest() {
        TESTRESULTSDIR =
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/graphics"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
