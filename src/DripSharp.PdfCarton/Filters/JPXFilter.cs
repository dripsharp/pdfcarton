// Mechanically translated from: org/apache/pdfbox/filter/JPXFilter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

public sealed class JPXFilter : Filter {
    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index,
        DecodeOptions options
    ) {
        var result = new DecodeResult(new COSDictionary());
        result.Parameters.AddAll(parameters);
        var image = ReadJPX(encoded, options, result);
        var raster = DrawingHelpers.GetRaster(image);
        switch (raster.DataBuffer.DataType) {
            case var __case_72_18_0 when __case_72_18_0 == DrawingHelpers.DATA_BUFFER_TYPE_BYTE:
                var byteBuffer = (DataBufferByte)raster.DataBuffer;
                decoded.Write(byteBuffer.Data, 0, byteBuffer.Data.Length);
                return result;
            case var __case_77_18_0 when __case_77_18_0 == DrawingHelpers.DATA_BUFFER_TYPE_USHORT:
                var wordBuffer = (DataBufferUShort)raster.DataBuffer;
                foreach (var w in wordBuffer.Data) {
                    decoded.WriteByte((byte)(w >> 8));
                    decoded.WriteByte((byte)(int)w);
                }
                return result;
            case var __case_86_18_0 when __case_86_18_0 == DrawingHelpers.DATA_BUFFER_TYPE_INT:
                var ar = new int[raster.NumberOfBands];
                for (int y = 0; y < DrawingHelpers.GetImageHeight(image); ++y) {
                    for (int x = 0; x < DrawingHelpers.GetImageWidth(image); ++x) {
                        raster.GetPixel(x, y, ar);
                        for (int i = 0; i < ar.Length; ++i) {
                            decoded.WriteByte((byte)ar[i]);
                        }
                    }
                }
                return result;
            default:
                throw new IOException($"Data type {raster.DataBuffer.DataType} not implemented");
        }
    }

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        return Decode(encoded, decoded, parameters, index, DecodeOptions.Default);
    }

    Bitmap ReadJPX(Stream input, DecodeOptions options, DecodeResult result) {
        var reader = Filter.FindImageReader(
            "JPEG2000",
            "Java Advanced Imaging (JAI) Image I/O Tools are not installed"
        );
        try {
            using (var iis = new ImageInputStream(input)) {
                reader.SetInput(iis, true, true);
                var irp = reader.DefaultReadParam;
                irp.SetSourceRegion(options.SourceRegion);
                irp.SetSourceSubsampling(
                    options.SubsamplingX,
                    options.SubsamplingY,
                    options.SubsamplingOffsetX,
                    options.SubsamplingOffsetY
                );
                options.IsFilterSubsampled = true;
                Bitmap image;
                try {
                    image = reader.Read(0, irp);
                } catch (Exception e) when (e is not TypeInitializationException) {
                    throw new IOException("Could not read JPEG 2000 (JPX) image", e);
                }
                var parameters = result.Parameters;
                var bpc = JavaCompat.IntegralDivide(
                    DrawingHelpers.GetColorModel(image).PixelSize,
                    DrawingHelpers.GetRaster(image).NumberOfBands
                );
                parameters.SetInt(COSName.BitsPerComponent, bpc);
                if (!parameters.GetBoolean(COSName.ImageMask, false)) {
                    parameters.SetItem(COSName.Decode, (COSBase)null);
                }
                parameters.SetInt(COSName.Width, reader.GetWidth(0));
                parameters.SetInt(COSName.Height, reader.GetHeight(0));
                if (!parameters.ContainsKey(COSName.Colorspace)) {
                    if (DrawingHelpers.GetSampleModel(image) is MultiPixelPackedSampleModel
                        && DrawingHelpers.GetColorModel(image).PixelSize == 1
                        && DrawingHelpers.GetRaster(image).NumberOfBands == 1
                        && DrawingHelpers.GetColorModel(image) is ColorModel
                    ) {
                        result.SetColorSpace(
                            new PDJPXColorSpace(DrawingHelpers.GetColorSpace(ColorSpace.CS_GRAY))
                        );
                    } else {
                        if (DrawingHelpers.GetTransparency(image) == Transparency.TRANSLUCENT
                            && parameters.GetInt(COSName.SmaskInData) > 0
                        ) {
                            var smask = DrawingHelpers.CreateBitmap(
                                DrawingHelpers.GetImageWidth(image),
                                DrawingHelpers.GetImageHeight(image),
                                DrawingHelpers.TYPE_BYTE_GRAY
                            );
                            DrawingHelpers.SetImageData(
                                smask,
                                DrawingHelpers.GetAlphaRaster(image)
                            );
                            result.JPXSMask = smask;
                            var bim = DrawingHelpers.CreateBitmap(
                                DrawingHelpers.GetImageWidth(image),
                                DrawingHelpers.GetImageHeight(image),
                                DrawingHelpers.TYPE_INT_RGB
                            );
                            var g2d = DrawingHelpers.CreateGraphics(bim);
                            g2d.DrawImage(image, 0, 0, (object)null);
                            g2d.Dispose();
                            image = bim;
                            result.SetColorSpace(
                                new PDJPXColorSpace(DrawingHelpers.GetColorModel(image).ColorSpace)
                            );
                        } else {
                            result.SetColorSpace(
                                new PDJPXColorSpace(DrawingHelpers.GetColorModel(image).ColorSpace)
                            );
                        }
                    }
                }
                return image;
            }
        } finally {
            reader.Dispose();
        }
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        throw new NotSupportedException("JPX encoding not implemented");
    }
}
