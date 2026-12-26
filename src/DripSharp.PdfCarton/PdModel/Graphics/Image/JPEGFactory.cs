// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/JPEGFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public sealed class JPEGFactory {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(JPEGFactory));

    JPEGFactory() { }

    public static PDImageXObject CreateFromStream(PDDocument document, Stream stream) {
        return CreateFromByteArray(document, IOUtils.ToByteArray(stream));
    }

    public static PDImageXObject CreateFromByteArray(PDDocument document, byte[] byteArray) {
        var byteStream = JavaCompat.NewMemoryStream(byteArray);
        var meta = RetrieveDimensions(byteStream);
        PDColorSpace colorSpace;
        switch (meta.numComponents) {
            case var __case_107_18_0 when __case_107_18_0 == 1:
                colorSpace = PDDeviceGray.Instance;
                break;
            case var __case_110_18_0 when __case_110_18_0 == 3:
                colorSpace = PDDeviceRGB.Instance;
                break;
            case var __case_113_18_0 when __case_113_18_0 == 4:
                colorSpace = PDDeviceCMYK.Instance;
                break;
            default:
                throw new NotSupportedException(
                    $"number of data elements not supported: {meta.numComponents}"
                );
        }
        var pdImage = new PDImageXObject(
            document,
            byteStream,
            COSName.DctDecode,
            meta.width,
            meta.height,
            8,
            colorSpace
        );
        if (colorSpace is PDDeviceCMYK) {
            var decode = new COSArray();
            decode.Add(COSInteger.One);
            decode.Add(COSInteger.Zero);
            decode.Add(COSInteger.One);
            decode.Add(COSInteger.Zero);
            decode.Add(COSInteger.One);
            decode.Add(COSInteger.Zero);
            decode.Add(COSInteger.One);
            decode.Add(COSInteger.Zero);
            pdImage.Decode = decode;
        }
        return pdImage;
    }

    internal class Dimensions {
        internal int width = default;

        internal int height = default;

        internal int numComponents = default;
    }

    static Dimensions RetrieveDimensions(MemoryStream stream) {
        var reader =
            Filter.FindRasterReader("JPEG", "a suitable JAI I/O image filter is not installed");
        try {
            using (var iis = ImageIO.CreateImageInputStream(stream)) {
                reader.SetInput(iis);
                var meta = new Dimensions();
                meta.width = reader.GetWidth(0);
                meta.height = reader.GetHeight(0);
                try {
                    meta.numComponents = GetNumComponentsFromImageMetadata(reader);
                    if (meta.numComponents != 0) {
                        return meta;
                    }
                    LOG.LogInformation("No image metadata, will decode image and use raster size");
                } catch (IOException) {
                    LOG.LogWarning("Error reading image metadata, will decode image and use raster size");
                }
                DrawingHelpers.SetImageIoUseCache(false);
                var raster = reader.ReadRaster(0, (ImageReadParam)null);
                meta.numComponents = raster.NumberOfBands;
                return meta;
            }
        } finally {
            JavaCompat.InputStreamReset(stream);
            reader.Dispose();
        }
    }

    static int GetNumComponentsFromImageMetadata(ImageReader reader) {
        var imageMetadata = reader.GetImageMetadata(0);
        if (imageMetadata == null) {
            return 0;
        }
        var root = (XmlElement)imageMetadata.GetAsTree("javax_imageio_jpeg_image_1.0");
        if (root == null) {
            return 0;
        }
        try {
            var xpath = JavaXPathFactory.Instance.NewXPath();
            var numFrameComponents = xpath.Evaluate("markerSequence/sof/@numFrameComponents", root);
            if (numFrameComponents.Length == 0) {
                return 0;
            }
            return JavaCompat.ParseInt(numFrameComponents, 10);
        } catch (Exception ex) when (ex is JavaNumberFormatException or XPathException) {
            LOG.LogWarning(ex, "{Message}", ex.Message);
            return 0;
        }
    }

    public static PDImageXObject CreateFromImage(PDDocument document, Bitmap image) {
        return CreateFromImage(document, image, 0.75F);
    }

    public static PDImageXObject CreateFromImage(PDDocument document, Bitmap image, float quality) {
        return CreateFromImage(document, image, quality, 72);
    }

    public static PDImageXObject CreateFromImage(
        PDDocument document,
        Bitmap image,
        float quality,
        int dpi
    ) {
        return CreateJPEG(document, image, quality, dpi);
    }

    static Bitmap GetAlphaImage(Bitmap image) {
        if (!DrawingHelpers.GetColorModel(image).HasAlpha) {
            return null;
        }
        if (DrawingHelpers.GetTransparency(image) == Transparency.BITMASK) {
            throw new NotSupportedException(
                "BITMASK Transparency JPEG compression is not useful, use LosslessImageFactory instead"
            );
        }
        var alphaRaster = DrawingHelpers.GetAlphaRaster(image);
        if (alphaRaster == null) {
            return null;
        }
        var alphaImage = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            DrawingHelpers.TYPE_BYTE_GRAY
        );
        DrawingHelpers.SetImageData(alphaImage, alphaRaster);
        return alphaImage;
    }

    static PDImageXObject CreateJPEG(PDDocument document, Bitmap image, float quality, int dpi) {
        var awtColorImage = GetColorImage(image);
        var encoded = EncodeImageToJPEGStream(awtColorImage, quality, dpi);
        var encodedByteStream = JavaCompat.NewMemoryStream(encoded);
        var pdImage = new PDImageXObject(
            document,
            encodedByteStream,
            COSName.DctDecode,
            DrawingHelpers.GetImageWidth(awtColorImage),
            DrawingHelpers.GetImageHeight(awtColorImage),
            8,
            GetColorSpaceFromAWT(awtColorImage)
        );
        var awtAlphaImage = GetAlphaImage(image);
        if (awtAlphaImage != null) {
            PDImage xAlpha = CreateFromImage(document, awtAlphaImage, quality);
            pdImage.COSObject.SetItem(COSName.Smask, xAlpha);
        }
        return pdImage;
    }

    static ImageWriter GetJPEGImageWriter() {
        var writers = ImageIO.GetImageWritersBySuffix("jpeg");
        while (writers.HasNext) {
            var writer = writers.Next();
            if (writer == null) {
                continue;
            }
            if (writer.DefaultWriteParam is ImageWriteParam) {
                return writer;
            }
            writer.Dispose();
        }
        throw new IOException("No ImageWriter found for JPEG format");
    }

    static byte[] EncodeImageToJPEGStream(Bitmap image, float quality, int dpi) {
        var imageWriter = GetJPEGImageWriter();
        var baos = new JavaByteArrayOutputStream();
        try {
            using (var ios = ImageIO.CreateImageOutputStream(baos)) {
                if (ios == null) {
                    throw new IOException("ImageIO.createImageOutputStream() returned null");
                }
                imageWriter.SetOutput(ios);
                var jpegParam = imageWriter.DefaultWriteParam;
                jpegParam.SetCompressionMode(ImageWriteParam.MODE_EXPLICIT);
                jpegParam.SetCompressionQuality(quality);
                var imageTypeSpecifier = new ImageTypeSpecifier(image);
                var data = imageWriter.GetDefaultImageMetadata(imageTypeSpecifier, jpegParam);
                var tree = (XmlElement)data.GetAsTree("javax_imageio_jpeg_image_1.0");
                var jfif = (XmlElement)tree.GetElementsByTagName("app0JFIF").Item(0);
                var dpiString = JavaCompat.StringValueOf(dpi);
                jfif.SetAttribute("Xdensity", dpiString);
                jfif.SetAttribute("Ydensity", dpiString);
                jfif.SetAttribute("resUnits", "1");
                imageWriter.Write(
                    data,
                    new IioImage(image, (IList<Bitmap>)null, (ImageMetadata)null),
                    jpegParam
                );
                return baos.ToArray();
            }
        } finally {
            imageWriter.Dispose();
        }
    }

    static PDColorSpace GetColorSpaceFromAWT(Bitmap awtImage) {
        if (DrawingHelpers.GetColorModel(awtImage).NumberOfComponents == 1) {
            return PDDeviceGray.Instance;
        }
        var awtColorSpace = DrawingHelpers.GetColorModel(awtImage).ColorSpace;
        if (awtColorSpace is IccColorSpace && !awtColorSpace.IsSrgb) {
            throw new NotSupportedException("ICC color spaces not implemented");
        }
        switch (awtColorSpace.Type) {
            case var __case_408_18_0 when __case_408_18_0 == ColorSpace.TYPE_RGB:
                return PDDeviceRGB.Instance;
            case var __case_410_18_0 when __case_410_18_0 == ColorSpace.TYPE_GRAY:
                return PDDeviceGray.Instance;
            case var __case_412_18_0 when __case_412_18_0 == ColorSpace.TYPE_CMYK:
                return PDDeviceCMYK.Instance;
            default:
                throw new NotSupportedException($"color space not implemented: {awtColorSpace.Type}");
        }
    }

    static Bitmap GetColorImage(Bitmap image) {
        if (!DrawingHelpers.GetColorModel(image).HasAlpha) {
            return image;
        }
        if (DrawingHelpers.GetColorModel(image).ColorSpace.Type != ColorSpace.TYPE_RGB) {
            throw new NotSupportedException("only RGB color spaces are implemented");
        }
        var rgbImage = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            DrawingHelpers.TYPE_3BYTE_BGR
        );
        return new ColorConvertOp().Filter(image, rgbImage);
    }
}
