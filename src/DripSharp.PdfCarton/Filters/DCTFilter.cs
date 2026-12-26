// Mechanically translated from: org/apache/pdfbox/filter/DCTFilter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Xml;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Imaging;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Filters;

sealed class DCTFilter : Filter {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(DCTFilter));

    const int POS_TRANSFORM = 11;

    const string ADOBE = "Adobe";

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index,
        DecodeOptions options
    ) {
        var reader =
            Filter.FindRasterReader("JPEG", "a suitable JAI I/O image filter is not installed");
        try {
            using (var iis = ImageIO.CreateImageInputStream(encoded)) {
                if (iis.Read() != 10) {
                    iis.Seek(0);
                }
                reader.SetInput(iis);
                var irp = reader.DefaultReadParam;
                irp.SetSourceSubsampling(
                    options.SubsamplingX,
                    options.SubsamplingY,
                    options.SubsamplingOffsetX,
                    options.SubsamplingOffsetY
                );
                irp.SetSourceRegion(options.SourceRegion);
                options.IsFilterSubsampled = true;
                var raster = ReadImageRaster(reader, irp);
                if (raster.NumberOfBands == 4) {
                    int colorTransform;
                    try {
                        colorTransform = JavaCompat.UnboxObject<int>(
                            GetAdobeTransform(reader.GetImageMetadata(0))
                        );
                    } catch (Exception e) when (e is IOException or OverflowException) {
                        LOG.LogDebug(
                            e,
                            "Couldn't read us\u00EDng getAdobeTransform() - using getAdobeTransformByBruteForce() as fallback"
                        );
                        colorTransform = GetAdobeTransformByBruteForce(iis);
                    }
                    switch (colorTransform) {
                        case var __case_101_26_0 when __case_101_26_0 == 0:
                            break;
                        case var __case_104_26_0 when __case_104_26_0 == 1:
                            LOG.LogWarning("There is no 4 channel YCbCr, using YCCK");
                            break;
                        case var __case_107_26_0 when __case_107_26_0 == 2:
                            raster = FromYCCKtoCMYK(raster);
                            break;
                        default:
                            throw new ArgumentException("Unknown colorTransform");
                    }
                } else {
                    if (raster.NumberOfBands == 3) {
                        raster = FromBGRtoRGB(raster);
                    }
                }
                var dataBuffer = (DataBufferByte)raster.DataBuffer;
                decoded.Write(dataBuffer.Data, 0, dataBuffer.Data.Length);
            }
        } catch (InvalidOperationException ex) {
            throw new IOException(null, ex);
        } finally {
            reader.Dispose();
        }
        return new DecodeResult(parameters);
    }

    Raster ReadImageRaster(ImageReader reader, ImageReadParam irp) {
        var numChannels = GetNumChannels(reader);
        DrawingHelpers.SetImageIoUseCache(false);
        Raster raster;
        if ("3" == numChannels || numChannels.Length == 0) {
            try {
                var image = reader.Read(0, irp);
                if (DrawingHelpers.GetColorModel(image).NumberOfColorComponents == 4) {
                    throw new IOException("CMYK image");
                }
                raster = DrawingHelpers.GetRaster(image);
            } catch (IOException e) {
                LOG.LogDebug(
                    e,
                    "Couldn't read use read() for RGB image - using readRaster() as fallback"
                );
                raster = reader.ReadRaster(0, irp);
            }
        } else {
            raster = reader.ReadRaster(0, irp);
        }
        return raster;
    }

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        return Decode(encoded, decoded, parameters, index, DecodeOptions.Default);
    }

    int? GetAdobeTransform(ImageMetadata metadata) {
        var tree = (XmlElement)metadata.GetAsTree("javax_imageio_jpeg_image_1.0");
        var markerSequence = (XmlElement)tree.GetElementsByTagName("markerSequence").Item(0);
        var app14AdobeNodeList = markerSequence.GetElementsByTagName("app14Adobe");
        if (app14AdobeNodeList != null) {
            var app14AdobeNodeListLength = app14AdobeNodeList.Count;
            if (app14AdobeNodeListLength > 0) {
                if (app14AdobeNodeListLength > 1) {
                    LOG.LogWarning("app14Adobe entry appears several times, using the last one");
                }
                var adobe = (XmlElement)app14AdobeNodeList.Item(app14AdobeNodeListLength - 1);
                return JavaCompat.ParseInt(adobe.GetAttribute("transform"), 10);
            }
        }
        return 0;
    }

    int GetAdobeTransformByBruteForce(ImageInputStream iis) {
        int a = 0;
        iis.Seek(0);
        int by;
        while ((by = iis.Read()) != -1) {
            if ((int)ADOBE[a] == by) {
                ++a;
                if (a != ADOBE.Length) {
                    continue;
                }
                a = 0;
                var afterAdobePos = iis.StreamPosition;
                iis.Seek(afterAdobePos - 9);
                var tag = iis.ReadUnsignedShort();
                if (tag != 65518) {
                    iis.Seek(afterAdobePos);
                    continue;
                }
                var len = iis.ReadUnsignedShort();
                if (len >= unchecked(POS_TRANSFORM + 1)) {
                    var app14 = new byte[Math.Max(len, unchecked(POS_TRANSFORM + 1))];
                    if (iis.Read(app14) >= unchecked(POS_TRANSFORM + 1)) {
                        return (sbyte)app14[POS_TRANSFORM];
                    }
                }
            } else {
                a = 0;
            }
        }
        return 0;
    }

    Raster FromYCCKtoCMYK(Raster raster) {
        var writableRaster = raster.CreateCompatibleWritableRaster();
        var value = new int[4];
        for (int y = 0, height = raster.Height; y < height; y++) {
            for (int x = 0, width = raster.Width; x < width; x++) {
                raster.GetPixel(x, y, value);
                float Y = value[0];
                float Cb = value[1];
                float Cr = value[2];
                float K = value[3];
                var r = Clamp(Y + 1.402F * Cr - 179.456F);
                var g = Clamp(Y - 0.34414F * Cb - 0.71414F * Cr + 135.45984F);
                var b = Clamp(Y + 1.772F * Cb - 226.816F);
                var cyan = 255 - r;
                var magenta = 255 - g;
                var yellow = 255 - b;
                value[0] = cyan;
                value[1] = magenta;
                value[2] = yellow;
                value[3] = JavaCompat.NumberIntValue(K);
                writableRaster.SetPixel(x, y, value);
            }
        }
        return writableRaster;
    }

    Raster FromBGRtoRGB(Raster raster) {
        var writableRaster = raster.CreateCompatibleWritableRaster();
        var width = raster.Width;
        var height = raster.Height;
        var w3 = width * 3;
        var tab = new int[w3];
        for (int y = 0; y < height; y++) {
            raster.GetPixels(0, y, width, 1, tab);
            for (int off = 0; off < w3; off += 3) {
                var tmp = tab[off];
                tab[off] = tab[off + 2];
                tab[off + 2] = tmp;
            }
            writableRaster.SetPixels(0, y, width, 1, tab);
        }
        return writableRaster;
    }

    string GetNumChannels(ImageReader reader) {
        try {
            var imageMetadata = reader.GetImageMetadata(0);
            if (imageMetadata == null) {
                return "";
            }
            var metaTree = (XmlElement)imageMetadata.GetAsTree("javax_imageio_1.0");
            var numChannelsItem = (XmlElement)metaTree.GetElementsByTagName("NumChannels").Item(0);
            if (numChannelsItem == null) {
                return "";
            }
            return numChannelsItem.GetAttribute("value");
        } catch (Exception e) when (e is IOException or OverflowException) {
            LOG.LogDebug(e, "Couldn't read metadata - returning empty string");
            return "";
        }
    }

    int Clamp(float value) {
        return JavaCompat.NumberIntValue(value < 0 ? 0 : (value > 255 ? 255 : value));
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        throw new NotSupportedException(
            "DCTFilter encoding not implemented, use the JPEGFactory methods instead"
        );
    }
}
