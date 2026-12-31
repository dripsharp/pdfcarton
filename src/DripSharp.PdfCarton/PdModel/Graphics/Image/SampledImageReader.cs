// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/SampledImageReader.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Runtime.InteropServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

sealed class SampledImageReader {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(SampledImageReader));

    SampledImageReader() { }

    public static Bitmap GetStencilImage(IPDImage pdImage, IPaint paint) {
        var width = pdImage.Width;
        var height = pdImage.Height;
        PdfCartonSettings.CheckImageSize(width, height);
        var masked = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_ARGB);
        var g = DrawingHelpers.CreateGraphics(masked);
        g.Paint = paint;
        g.FillRect(0, 0, width, height);
        g.Dispose();
        var pixels = MemoryMarshal.Cast<byte, int>(masked.PixelSpan);
        using (var iis = pdImage.CreateInputStream()) {
            var decode = GetDecodeArray(pdImage);
            int value = decode[0] < decode[1] ? 1 : 0;
            var rowLen = width / 8;
            if ((width % 8) > 0) {
                rowLen++;
            }
            var buff = new byte[rowLen];
            int invert = value == 1 ? 0 : 255;
            for (int y = 0; y < height; y++) {
                var readLen = (int)IOUtils.PopulateBuffer(iis, buff);
                var row = pixels.Slice(y * width, width);
                for (int r = 0; r < rowLen && r < readLen; r++) {
                    var transparent = buff[r] ^ invert;
                    if (transparent == 0) {
                        continue;
                    }
                    var cells = row.Slice(r * 8, Math.Min(8, width - r * 8));
                    if (transparent == 255) {
                        cells.Clear();
                        continue;
                    }
                    for (int i = 0; i < cells.Length; i++) {
                        if ((transparent & (128 >> i)) != 0) {
                            cells[i] = 0;
                        }
                    }
                }
                if (readLen != rowLen) {
                    LOG.LogWarning("premature EOF, image will be incomplete");
                    break;
                }
            }
        }
        return masked;
    }

    public static Bitmap GetRGBImage(IPDImage pdImage, COSArray colorKey) {
        return GetRGBImage(pdImage, default, 1, colorKey);
    }

    static SKRectI ClipRegion(IPDImage pdImage, SKRectI region) {
        if (region == default) {
            return DrawingHelpers.RectangleI(0, 0, pdImage.Width, pdImage.Height);
        } else {
            var x = Math.Max(0, region.Left);
            var y = Math.Max(0, region.Top);
            var width = Math.Min(region.Width, pdImage.Width - x);
            var height = Math.Min(region.Height, pdImage.Height - y);
            return DrawingHelpers.RectangleI(x, y, width, height);
        }
    }

    public static Bitmap GetRGBImage(
        IPDImage pdImage,
        SKRectI region,
        int subsampling,
        COSArray colorKey
    ) {
        if (pdImage.IsEmpty) {
            throw new IOException("Image stream is empty");
        }
        var clipped = ClipRegion(pdImage, region);
        var colorSpace = pdImage.ColorSpace;
        CheckColorSpace(colorSpace);
        var numComponents = colorSpace.NumberOfComponents;
        var width = JavaCompat.NumberIntValue(Math.Ceiling((double)clipped.Width / subsampling));
        var height = JavaCompat.NumberIntValue(Math.Ceiling((double)clipped.Height / subsampling));
        var bitsPerComponent = pdImage.BitsPerComponent;
        if (width <= 0 || height <= 0 || pdImage.Width <= 0 || pdImage.Height <= 0) {
            throw new IOException("image width and height must be positive");
        }
        PdfCartonSettings.CheckImageSize(pdImage.Width, pdImage.Height);
        try {
            if (bitsPerComponent == 1 && colorKey == null && numComponents == 1) {
                return From1Bit(pdImage, clipped, subsampling, width, height);
            }
            var raster = DrawingHelpers.CreateInterleavedRaster(
                DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
                width,
                height,
                numComponents,
                new PixelPoint(0, 0)
            );
            var defaultDecode = pdImage.ColorSpace.GetDefaultDecode(8);
            var decode = GetDecodeArray(pdImage);
            if (bitsPerComponent == 8
                && colorKey == null
                && JavaCompat.ArrayEquals(decode, defaultDecode)
            ) {
                return From8bit(pdImage, raster, clipped, subsampling, width, height);
            }
            return FromAny(pdImage, raster, colorKey, clipped, subsampling, width, height);
        } catch (Exception ex) when (ExceptionFilters.ShouldWrap(ex)) {
            throw new IOException(null, ex);
        }
    }

    static void CheckColorSpace(PDColorSpace colorSpace) {
        if (colorSpace is PDPattern) {
            throw new IOException("The color space of an image can not be Pattern");
        }
    }

    public static Raster GetRawRaster(IPDImage pdImage) {
        if (pdImage.IsEmpty) {
            throw new IOException("Image stream is empty");
        }
        var colorSpace = pdImage.ColorSpace;
        CheckColorSpace(colorSpace);
        var numComponents = colorSpace.NumberOfComponents;
        var width = pdImage.Width;
        var height = pdImage.Height;
        var bitsPerComponent = pdImage.BitsPerComponent;
        if (width <= 0 || height <= 0) {
            throw new IOException("image width and height must be positive");
        }
        PdfCartonSettings.CheckImageSize(pdImage.Width, pdImage.Height);
        try {
            int dataBufferType = DrawingHelpers.DATA_BUFFER_TYPE_BYTE;
            if (bitsPerComponent > 8) {
                dataBufferType = DrawingHelpers.DATA_BUFFER_TYPE_USHORT;
            }
            var raster = DrawingHelpers.CreateInterleavedRaster(
                dataBufferType,
                width,
                height,
                numComponents,
                new PixelPoint(0, 0)
            );
            ReadRasterFromAny(pdImage, raster);
            return raster;
        } catch (Exception ex) when (ExceptionFilters.ShouldWrap(ex)) {
            throw new IOException(null, ex);
        }
    }

    static void ReadRasterFromAny(IPDImage pdImage, Raster raster) {
        var colorSpace = pdImage.ColorSpace;
        var numComponents = colorSpace.NumberOfComponents;
        var bitsPerComponent = pdImage.BitsPerComponent;
        var decode = GetDecodeArray(pdImage);
        var options = new DecodeOptions();
        using (var imageStream = pdImage.CreateInputStream(options))
        using (var iis = new ImageInputStream(imageStream)) {
            var inputWidth = pdImage.Width;
            var scanWidth = pdImage.Width;
            var scanHeight = pdImage.Height;
            var sampleMax = (float)Math.Pow(2, bitsPerComponent) - 1.0F;
            var isIndexed = colorSpace is PDIndexed;
            var padding = inputWidth * numComponents * bitsPerComponent % 8;
            if (padding > 0) {
                padding = 8 - padding;
            } else {
                padding = 0;
            }
            var isShort = raster.DataBuffer.DataType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT;
            JavaCompat.Assert(() => !isIndexed || !isShort);
            byte[] srcColorValuesBytes = isShort ? (byte[])null : new byte[numComponents];
            short[] srcColorValuesShort = isShort ? new short[numComponents] : (short[])null;
            for (int y = 0; y < scanHeight; y++) {
                PageBudget.Check();
                for (int x = 0; x < scanWidth; x++) {
                    for (int c = 0; c < numComponents; c++) {
                        var value = (int)iis.ReadBits(bitsPerComponent);
                        var dMin = decode[c * 2];
                        var dMax = decode[c * 2 + 1];
                        var output = dMin + value * ((dMax - dMin) / sampleMax);
                        if (isIndexed) {
                            srcColorValuesBytes[c] = (byte)JavaCompat.MathRoundFloat(output);
                        } else {
                            if (isShort) {
                                var outputShort = JavaCompat.MathRoundFloat(
                                    (output - Math.Min(dMin, dMax))
                                        / Math.Abs(dMax - dMin)
                                        * 65535.0F
                                );
                                srcColorValuesShort[c] = (short)outputShort;
                            } else {
                                var outputByte = JavaCompat.MathRoundFloat(
                                    (output - Math.Min(dMin, dMax)) / Math.Abs(dMax - dMin) * 255.0F
                                );
                                srcColorValuesBytes[c] = (byte)outputByte;
                            }
                        }
                    }
                    if (isShort) {
                        raster.SetDataElements(x, y, srcColorValuesShort);
                    } else {
                        raster.SetDataElements(x, y, srcColorValuesBytes);
                    }
                }
                iis.ReadBits(padding);
            }
        }
    }

    static Bitmap From1Bit(
        IPDImage pdImage,
        SKRectI clipped,
        int subsampling,
        int width,
        int height
    ) {
        var currentSubsampling = subsampling;
        var colorSpace = pdImage.ColorSpace;
        var decode = GetDecodeArray(pdImage);
        Bitmap bim = null;
        Raster raster;
        var options = new DecodeOptions(currentSubsampling);
        options.SourceRegion = clipped;
        using (var iis = pdImage.CreateInputStream(options)) {
            int inputWidth;
            int startx;
            int starty;
            int scanWidth;
            int scanHeight;
            if (options.IsFilterSubsampled) {
                inputWidth = width;
                startx = 0;
                starty = 0;
                scanWidth = width;
                scanHeight = height;
                currentSubsampling = 1;
            } else {
                inputWidth = pdImage.Width;
                startx = clipped.Left;
                starty = clipped.Top;
                scanWidth = clipped.Width;
                scanHeight = clipped.Height;
            }
            if (colorSpace is PDDeviceGray) {
                bim = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_BYTE_GRAY);
                raster = DrawingHelpers.GetRaster(bim);
            } else {
                raster = DrawingHelpers.CreateBandedRaster(
                    DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
                    width,
                    height,
                    1,
                    new PixelPoint(0, 0)
                );
            }
            var output = ((DataBufferByte)raster.DataBuffer).Data;
            int idx = 0;
            var nosubsampling = currentSubsampling == 1;
            var stride = (inputWidth + 7) / 8;
            int invert = decode[0] < decode[1] ? 0 : -1;
            var endX = startx + scanWidth;
            var buff = new byte[stride];
            for (int y = 0; y < starty + scanHeight; y++) {
                var read = (int)IOUtils.PopulateBuffer(iis, buff);
                if (y >= starty && JavaCompat.IntegralRemainder(y, currentSubsampling) == 0) {
                    var x = startx;
                    for (int r = x / 8; r < stride && r < read; r++) {
                        var value = ((sbyte)buff[r] ^ invert) << (24 + (x & 7));
                        for (int count = Math.Min(8 - (x & 7), endX - x); count > 0; x++, count--) {
                            if (nosubsampling
                                || JavaCompat.IntegralRemainder(x, currentSubsampling) == 0
                            ) {
                                if (value < 0) {
                                    output[idx] = (byte)0xFF;
                                }
                                idx++;
                            }
                            value <<= 1;
                        }
                    }
                }
                if (read != stride) {
                    LOG.LogWarning("premature EOF, image will be incomplete");
                    break;
                }
            }
            if (bim != null) {
                return bim;
            }
            return colorSpace.ToRGBImage(raster);
        }
    }

    static Bitmap From8bit(
        IPDImage pdImage,
        Raster raster,
        SKRectI clipped,
        int subsampling,
        int width,
        int height
    ) {
        var currentSubsampling = subsampling;
        var options = new DecodeOptions(currentSubsampling);
        options.SourceRegion = clipped;
        using (var input = pdImage.CreateInputStream(options)) {
            int inputWidth;
            int startx;
            int starty;
            int scanWidth;
            int scanHeight;
            if (options.IsFilterSubsampled) {
                inputWidth = width;
                startx = 0;
                starty = 0;
                scanWidth = width;
                scanHeight = height;
                currentSubsampling = 1;
            } else {
                inputWidth = pdImage.Width;
                startx = clipped.Left;
                starty = clipped.Top;
                scanWidth = clipped.Width;
                scanHeight = clipped.Height;
            }
            var numComponents = pdImage.ColorSpace.NumberOfComponents;
            var bank = ((DataBufferByte)raster.DataBuffer).Data;
            if (startx == 0
                && starty == 0
                && scanWidth == width
                && scanHeight == height
                && currentSubsampling == 1
            ) {
                var inputResult = IOUtils.PopulateBuffer(input, bank);
                if (LOG.IsEnabled(LogLevel.Debug)
                    && JavaCompat.CompareLong(inputResult, (long)width * height * numComponents)
                        != 0
                ) {
                    LOG.LogDebug(
                        "Tried reading {Value} bytes but only {InputResult} bytes read",
                        (long)width * height * numComponents,
                        inputResult
                    );
                }
                return pdImage.ColorSpace.ToRGBImage(raster);
            }
            var tempBytes = new byte[(numComponents * inputWidth)];
            int i = 0;
            for (int y = 0; y < starty + scanHeight; ++y) {
                var inputResult = IOUtils.PopulateBuffer(input, tempBytes);
                if (JavaCompat.CompareLong(inputResult, tempBytes.Length) != 0) {
                    LOG.LogDebug(
                        "Tried reading {TempBytesLength} bytes but only {InputResult} bytes read",
                        tempBytes.Length,
                        inputResult
                    );
                }
                if (y < starty || JavaCompat.IntegralRemainder(y, currentSubsampling) > 0) {
                    continue;
                }
                if (currentSubsampling == 1) {
                    JavaCompat.ArrayCopy(
                        tempBytes,
                        startx * numComponents,
                        bank,
                        y * inputWidth * numComponents,
                        scanWidth * numComponents
                    );
                } else {
                    for (int x = startx; x < startx + scanWidth; x += currentSubsampling) {
                        for (int c = 0; c < numComponents; c++) {
                            bank[i] = tempBytes[x * numComponents + c];
                            ++i;
                        }
                    }
                }
            }
            return pdImage.ColorSpace.ToRGBImage(raster);
        }
    }

    static Bitmap FromAny(
        IPDImage pdImage,
        Raster raster,
        COSArray colorKey,
        SKRectI clipped,
        int subsampling,
        int width,
        int height
    ) {
        var currentSubsampling = subsampling;
        var colorSpace = pdImage.ColorSpace;
        var numComponents = colorSpace.NumberOfComponents;
        var bitsPerComponent = pdImage.BitsPerComponent;
        var decode = GetDecodeArray(pdImage);
        var options = new DecodeOptions(currentSubsampling);
        options.SourceRegion = clipped;
        using (var imageStream = pdImage.CreateInputStream(options))
        using (var iis = new ImageInputStream(imageStream)) {
            int inputWidth;
            int startx;
            int starty;
            int scanWidth;
            int scanHeight;
            if (options.IsFilterSubsampled) {
                inputWidth = width;
                startx = 0;
                starty = 0;
                scanWidth = width;
                scanHeight = height;
                currentSubsampling = 1;
            } else {
                inputWidth = pdImage.Width;
                startx = clipped.Left;
                starty = clipped.Top;
                scanWidth = clipped.Width;
                scanHeight = clipped.Height;
            }
            var sampleMax = (float)Math.Pow(2, bitsPerComponent) - 1.0F;
            var isIndexed = colorSpace is PDIndexed;
            float[] colorKeyRanges = null;
            Bitmap colorKeyMask = null;
            if (colorKey != null) {
                if (colorKey.Count >= numComponents * 2) {
                    colorKeyRanges = colorKey.ToFloatArray();
                    colorKeyMask =
                        DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_BYTE_GRAY);
                } else {
                    LOG.LogWarning(
                        "colorKey mask size is {ColorKeyCount}, should be {Value}, ignored",
                        colorKey.Count,
                        numComponents * 2
                    );
                }
            }
            var padding = inputWidth * numComponents * bitsPerComponent % 8;
            if (padding > 0) {
                padding = 8 - padding;
            } else {
                padding = 0;
            }
            // The sample byte of each value of up to eight bits, component after component.
            var valueCount = bitsPerComponent is > 0 and <= 8 ? 1 << bitsPerComponent : 0;
            var sampleBytes = new byte[numComponents * valueCount];
            for (int i = 0; i < sampleBytes.Length; i++) {
                sampleBytes[i] =
                    SampleByte(i % valueCount, i / valueCount, decode, sampleMax, isIndexed);
            }
            var samples = ((DataBufferByte)raster.DataBuffer).Data;
            var alpha = colorKeyMask != null
                ? ((DataBufferByte)DrawingHelpers.GetRaster(colorKeyMask).DataBuffer).Data
                : null;
            for (int y = 0; y < starty + scanHeight; y++) {
                PageBudget.Check();
                var keepRow =
                    y >= starty && JavaCompat.IntegralRemainder(y, currentSubsampling) == 0;
                var pixel =
                    keepRow ? JavaCompat.IntegralDivide(y - starty, currentSubsampling) * width : 0;
                for (int x = 0; x < startx + scanWidth; x++) {
                    var keep = keepRow
                        && x >= startx
                        && (currentSubsampling == 1
                            || JavaCompat.IntegralRemainder(x, currentSubsampling) == 0
                        );
                    bool isMasked = true;
                    for (int c = 0; c < numComponents; c++) {
                        var value = (int)iis.ReadBits(bitsPerComponent);
                        if (!keep) {
                            continue;
                        }
                        if (colorKeyRanges != null) {
                            isMasked &= value >= colorKeyRanges[c * 2]
                                && value <= colorKeyRanges[c * 2 + 1];
                        }
                        samples[pixel * numComponents + c] = valueCount != 0
                            ? sampleBytes[c * valueCount + value]
                            : SampleByte(value, c, decode, sampleMax, isIndexed);
                    }
                    if (keep) {
                        if (alpha != null) {
                            alpha[pixel] = (byte)(isMasked ? 255 : 0);
                        }
                        pixel++;
                    }
                }
                iis.ReadBits(padding);
            }
            var rgbImage = colorSpace.ToRGBImage(raster);
            if (colorKeyMask != null) {
                return ApplyColorKeyMask(rgbImage, colorKeyMask);
            } else {
                return rgbImage;
            }
        }
    }

    static byte SampleByte(int value, int c, float[] decode, float sampleMax, bool isIndexed) {
        var dMin = decode[c * 2];
        var dMax = decode[c * 2 + 1];
        var output = dMin + value * ((dMax - dMin) / sampleMax);
        if (isIndexed) {
            return (byte)JavaCompat.MathRoundFloat(output);
        }
        return (byte)
            JavaCompat.MathRoundFloat(
                (output - Math.Min(dMin, dMax)) / Math.Abs(dMax - dMin) * 255.0F
            );
    }

    static Bitmap ApplyColorKeyMask(Bitmap image, Bitmap mask) {
        var width = DrawingHelpers.GetImageWidth(image);
        var height = DrawingHelpers.GetImageHeight(image);
        var masked = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_ARGB);
        var src = DrawingHelpers.GetRaster(image);
        var dest = DrawingHelpers.GetRaster(masked);
        var alpha = DrawingHelpers.GetRaster(mask);
        var rgb = new float[3];
        var rgba = new float[4];
        float[] alphaPixel = null;
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                src.GetPixel(x, y, rgb);
                rgba[0] = rgb[0];
                rgba[1] = rgb[1];
                rgba[2] = rgb[2];
                alphaPixel = alpha.GetPixel(x, y, alphaPixel);
                rgba[3] = 255 - alphaPixel[0];
                dest.SetPixel(x, y, rgba);
            }
        }
        return masked;
    }

    static float[] GetDecodeArray(IPDImage pdImage) {
        var cosDecode = pdImage.Decode;
        if (cosDecode != null) {
            var numberOfComponents = pdImage.ColorSpace.NumberOfComponents;
            if (cosDecode.Count >= numberOfComponents * 2) {
                bool error = false;
                var decode = new float[(numberOfComponents * 2)];
                for (int i = 0; i < decode.Length; ++i) {
                    var @base = cosDecode.Get(i);
                    if (@base is COSNumber) {
                        decode[i] = ((COSNumber)@base).FloatValue;
                    } else {
                        error = true;
                        break;
                    }
                }
                if (pdImage.IsStencil
                    && (decode[0] < 0 || decode[0] > 1 || decode[1] < 0 || decode[1] > 1)
                ) {
                    error = true;
                }
                if (!error) {
                    return decode;
                }
            }
            LOG.LogError(
                "decode array {CosDecode} not compatible with color space, using default",
                cosDecode
            );
        }
        return pdImage.ColorSpace.GetDefaultDecode(pdImage.BitsPerComponent);
    }
}
