// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class PNGConverterTest {
    static readonly JavaFile PARENTDIR;

    internal static void Setup() {
        Support.Mkdirs(PARENTDIR);
    }

    public virtual void DumpChunkTypes() {
        var chunkTypes = new string[] {
            "IHDR",
            "IDAT",
            "PLTE",
            "IEND",
            "tRNS",
            "cHRM",
            "gAMA",
            "iCCP",
            "sBIT",
            "sRGB",
            "tEXt",
            "zTXt",
            "iTXt",
            "kBKG",
            "hIST",
            "pHYs",
            "sPLT",
            "tIME",
        };
        foreach (var chunkType in chunkTypes) {
            var bytes = JavaCompat.StringGetBytes(chunkType, Encoding.UTF8);
            JavaAssertions.Equal(4, bytes.Length, null);
            JavaCompat.@out.WriteLine(
                Support.TestPath(
                    "pdfbox",
                    JavaCompat.JavaStringFormat(
                        Support.TestPath(
                            "pdfbox",
                            $"\tprivate static final int CHUNK_{chunkType} = 0x%02X%02X%02X%02X; // %s: %d %d %d %d"
                        ),
                        (int)bytes[0],
                        (int)bytes[1],
                        (int)bytes[2],
                        (int)bytes[3],
                        chunkType,
                        (int)bytes[0],
                        (int)bytes[1],
                        (int)bytes[2],
                        (int)bytes[3]
                    )
                )
            );
        }
    }

    internal virtual void TestImageConversionRGB() {
        CheckImageConvert(Support.TestPath("pdfbox", "png.png"));
    }

    internal virtual void TestImageConversionRGBGamma() {
        CheckImageConvert(Support.TestPath("pdfbox", "png_rgb_gamma.png"));
    }

    internal virtual void TestImageConversionRGB16BitICC() {
        CheckImageConvert(Support.TestPath("pdfbox", "png_rgb_romm_16bit.png"));
    }

    internal virtual void TestImageConversionRGBIndexed() {
        CheckImageConvert(Support.TestPath("pdfbox", "png_indexed.png"));
    }

    internal virtual void TestImageConversionRGBIndexedAlpha1Bit() {
        CheckImageConvert(Support.TestPath("pdfbox", "png_indexed_1bit_alpha.png"));
    }

    internal virtual void TestImageConversionRGBIndexedAlpha2Bit() {
        CheckImageConvert(Support.TestPath("pdfbox", "png_indexed_2bit_alpha.png"));
    }

    internal virtual void TestImageConversionRGBIndexedAlpha4Bit() {
        CheckImageConvert(Support.TestPath("pdfbox", "png_indexed_4bit_alpha.png"));
    }

    internal virtual void TestImageConversionRGBIndexedAlpha8Bit() {
        CheckImageConvert(Support.TestPath("pdfbox", "png_indexed_8bit_alpha.png"));
    }

    internal virtual void TestImageConversionRGBAlpha() {
        CheckImageConvertFail(Support.TestPath("pdfbox", "png_alpha_rgb.png"));
    }

    internal virtual void TestImageConversionGrayAlpha() {
        CheckImageConvertFail(Support.TestPath("pdfbox", "png_alpha_gray.png"));
    }

    internal virtual void TestImageConversionGray() {
        CheckImageConvertFail(Support.TestPath("pdfbox", "png_gray.png"));
    }

    internal virtual void TestImageConversionGrayGamma() {
        CheckImageConvertFail(Support.TestPath("pdfbox", "png_gray_with_gama.png"));
    }

    void CheckImageConvertFail(string name) {
        using (var doc = new PDDocument())
        using (var @is =
            Support.ResourceStream(typeof(PNGConverterTest), Support.TestPath("pdfbox", name))
        ) {
            var imageBytes = IOUtils.ToByteArray(@is);
            var pdImageXObject = PNGConverter.ConvertPNGImage(doc, imageBytes);
            JavaAssertions.Null(pdImageXObject, null);
        }
    }

    void CheckImageConvert(string name) {
        using (var doc = new PDDocument())
        using (var @is =
            Support.ResourceStream(typeof(PNGConverterTest), Support.TestPath("pdfbox", name))
        ) {
            var imageBytes = IOUtils.ToByteArray(@is);
            var pdImageXObject = PNGConverter.ConvertPNGImage(doc, imageBytes);
            JavaAssertions.NotNull(pdImageXObject, null);
            IccProfile imageProfile = null;
            if (pdImageXObject.ColorSpace is PDICCBased) {
                var iccColorSpace = (PDICCBased)pdImageXObject.ColorSpace;
                imageProfile = DrawingHelpers.GetIccProfile(iccColorSpace.PDStream.ToByteArray());
            }
            var page = new PDPage();
            doc.AddPage(page);
            using (var contentStream = new PDPageContentStream(doc, page)) {
                contentStream.SetNonStrokingColor((RgbColor)SKColors.Pink);
                contentStream.AddRect(0, 0, page.CropBox.Width, page.CropBox.Height);
                contentStream.Fill();
                contentStream.DrawImage(
                    pdImageXObject,
                    0,
                    0,
                    pdImageXObject.Width,
                    pdImageXObject.Height
                );
            }
            doc.Save(JavaCompat.NewJavaFile(PARENTDIR, Support.TestPath("pdfbox", $"{name}.pdf")));
            var image = pdImageXObject.Image;
            JavaAssertions.NotNull(pdImageXObject.RawRaster, null);
            var expectedImage = DrawingHelpers.ReadImage(JavaCompat.NewMemoryStream(imageBytes));
            if (imageProfile != null && DrawingHelpers.GetColorModel(expectedImage).ColorSpace.IsSrgb) {
                expectedImage = GetImageWithProfileData(expectedImage, imageProfile);
            }
            ValidateXImage.CheckIdent(expectedImage, image);
            var rawImage = pdImageXObject.RawImage;
            if (rawImage != null) {
                JavaAssertions.Equal(
                    DrawingHelpers.GetImageWidth(rawImage),
                    pdImageXObject.Width,
                    null
                );
                JavaAssertions.Equal(
                    DrawingHelpers.GetImageHeight(rawImage),
                    pdImageXObject.Height,
                    null
                );
                LosslessFactoryTest.CheckIdentRaw(expectedImage, pdImageXObject);
            }
        }
    }

    public static Bitmap GetImageWithProfileData(Bitmap sourceImage, IccProfile realProfile) {
        var properties = new JavaHashtable<string, object>();
        var propertyNames = Array.Empty<string>();
        if (propertyNames != null) {
            foreach (var propertyName in propertyNames) {
                properties[propertyName] = null;
            }
        }
        var oldColorModel = DrawingHelpers.GetColorModel(sourceImage);
        var hasAlpha = oldColorModel.HasAlpha;
        var transparency = Support.ColorModelTransparency(oldColorModel);
        bool alphaPremultiplied = false;
        var raster = DrawingHelpers.GetRaster(sourceImage);
        var dataType = raster.DataBuffer.DataType;
        var componentSize = Support.ComponentSizes(oldColorModel);
        var colorModel =
            new ColorModel(new IccColorSpace(realProfile), hasAlpha, dataType, componentSize);
        return DrawingHelpers.CreateImage(
            colorModel,
            raster,
            Support.IsAlphaPremultiplied(sourceImage),
            properties
        );
    }

    internal virtual void TestCheckConverterState() {
        JavaAssertions.False(
            PNGConverter.CheckConverterState((PNGConverter.PNGConverterState)null),
            null
        );
        var state = new PNGConverter.PNGConverterState();
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        var invalidChunk = new PNGConverter.Chunk();
        invalidChunk.bytes = new byte[0];
        JavaAssertions.False(PNGConverter.CheckChunkSane(invalidChunk), null);
        var validChunk = new PNGConverter.Chunk();
        validChunk.bytes = new byte[16];
        validChunk.start = 4;
        validChunk.length = 8;
        validChunk.crc = 2077607535;
        JavaAssertions.True(PNGConverter.CheckChunkSane(validChunk), null);
        state.IHDR = invalidChunk;
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.IDATs = JavaCompat.ListOf(validChunk);
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.IHDR = validChunk;
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.IDATs = new List<PNGConverter.Chunk>();
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.IDATs = JavaCompat.ListOf(validChunk);
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.PLTE = invalidChunk;
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.PLTE = validChunk;
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.cHRM = invalidChunk;
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.cHRM = validChunk;
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.tRNS = invalidChunk;
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.tRNS = validChunk;
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.iCCP = invalidChunk;
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.iCCP = validChunk;
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.sRGB = invalidChunk;
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.sRGB = validChunk;
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.gAMA = invalidChunk;
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
        state.gAMA = validChunk;
        JavaAssertions.True(PNGConverter.CheckConverterState(state), null);
        state.IDATs = JavaCompat.AsList(validChunk, invalidChunk);
        JavaAssertions.False(PNGConverter.CheckConverterState(state), null);
    }

    internal virtual void TestChunkSane() {
        var chunk = new PNGConverter.Chunk();
        JavaAssertions.True(PNGConverter.CheckChunkSane((PNGConverter.Chunk)null), null);
        chunk.bytes =
            JavaCompat.StringGetBytes("IHDRsomedummyvaluesDummyValuesAtEnd", Encoding.UTF8);
        chunk.length = 19;
        JavaAssertions.Equal(35, chunk.bytes.Length, null);
        JavaAssertions.Equal(
            "IHDRsomedummyvalues",
            JavaCompat.NewString(chunk.Data, Encoding.UTF8),
            null
        );
        JavaAssertions.False(PNGConverter.CheckChunkSane(chunk), null);
        chunk.start = 4;
        JavaAssertions.Equal(
            "somedummyvaluesDumm",
            JavaCompat.NewString(chunk.Data, Encoding.UTF8),
            null
        );
        JavaAssertions.False(PNGConverter.CheckChunkSane(chunk), null);
        chunk.crc = -1729802258;
        JavaAssertions.True(PNGConverter.CheckChunkSane(chunk), null);
        chunk.start = 6;
        JavaAssertions.False(PNGConverter.CheckChunkSane(chunk), null);
        chunk.length = 60;
        JavaAssertions.False(PNGConverter.CheckChunkSane(chunk), null);
    }

    internal virtual void TestCRCImpl() {
        var b1 = JavaCompat.StringGetBytes("Hello World!", Encoding.UTF8);
        JavaAssertions.Equal(472456355, PNGConverter.Crc(b1, 0, b1.Length), null);
        JavaAssertions.Equal(-632335482, PNGConverter.Crc(b1, 2, b1.Length - 4), null);
    }

    internal virtual void TestMapPNGRenderIntent() {
        JavaAssertions.Equal(COSName.Perceptual, PNGConverter.MapPNGRenderIntent(0), null);
        JavaAssertions.Equal(
            COSName.RelativeColorimetric,
            PNGConverter.MapPNGRenderIntent(1),
            null
        );
        JavaAssertions.Equal(COSName.Saturation, PNGConverter.MapPNGRenderIntent(2), null);
        JavaAssertions.Equal(
            COSName.AbsoluteColorimetric,
            PNGConverter.MapPNGRenderIntent(3),
            null
        );
        JavaAssertions.Null(PNGConverter.MapPNGRenderIntent(-1), null);
        JavaAssertions.Null(PNGConverter.MapPNGRenderIntent(4), null);
    }

    internal virtual void TestImageConversionIntentIndexed() {
        CheckImageConvert(Support.TestPath("pdfbox", "929316.png"));
        using (var doc = new PDDocument())
        using (var @is = Support.ResourceStream(
            typeof(PNGConverterTest),
            Support.TestPath("pdfbox", "929316.png")
        )) {
            var imageBytes = IOUtils.ToByteArray(@is);
            var pdImageXObject = PNGConverter.ConvertPNGImage(doc, imageBytes);
            JavaAssertions.Equal(
                COSName.Perceptual,
                pdImageXObject.COSObject.GetItem(COSName.Intent),
                null
            );
            var indexedColorspace = (PDIndexed)pdImageXObject.ColorSpace;
            var iccColorspace = (PDICCBased)indexedColorspace.BaseColorSpace;
            var rgbProfile = DrawingHelpers.GetIccProfile(ColorSpace.CS_sRGB);
            var sRGB_bytes = rgbProfile.GetData();
            JavaAssertions.Equal(sRGB_bytes, iccColorspace.PDStream.ToByteArray(), null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1835185442_a15c53644bb77887() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCRCImpl();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2994853895_fbd3bb1255bf0e7d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCheckConverterState();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0550844448_1188407c271f96a2() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestChunkSane();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3956705506_a97516ac8eaffc77() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionGray();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2725016988_ab936f493850d64e() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionGrayAlpha();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2730227685_7bde87eab1695ddb() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionGrayGamma();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0097592086_8ecd9203c0b12e4a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionIntentIndexed();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1651665518_a8d69b17ac66565c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGB();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1561822511_75f7fa8786ba43fa() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGB16BitICC();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4126911376_b865066f2888b6ef() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGBAlpha();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4132122073_6a7e6354e4f82e7f() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGBGamma();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0263224995_d4f48d83befca5c9() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGBIndexed();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2596242967_3d68d64d78fed7d9() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGBIndexedAlpha1Bit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2596272758_b842b4f0c7074889() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGBIndexedAlpha2Bit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2596332340_19d1aa7915ec0ae2() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGBIndexedAlpha4Bit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2596451504_3b621d3db7129fe8() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestImageConversionRGBIndexedAlpha8Bit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1023563729_986c378992c0ca3d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestMapPNGRenderIntent();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        Setup();
        return true;
    }

    static PNGConverterTest() {
        PARENTDIR =
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/graphics/graphics"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
