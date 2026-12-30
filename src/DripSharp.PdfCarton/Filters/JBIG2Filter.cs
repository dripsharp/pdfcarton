// Mechanically translated from: org/apache/pdfbox/filter/JBIG2Filter.java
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
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Filters;

sealed class JBIG2Filter : Filter {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(JBIG2Filter));

    static bool levigoLogged = false;

    static void LogLevigoDonated() {
        if (!levigoLogged) {
            LOG.LogInformation("The Levigo JBIG2 plugin has been donated to the Apache Foundation");
            LOG.LogInformation(
                "and an improved version is available for download at https://pdfbox.apache.org/download.cgi"
            );
            levigoLogged = true;
        }
    }

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index,
        DecodeOptions options
    ) {
        var reader = Filter.FindImageReader("JBIG2", "jbig2-imageio is not installed");
        if (JavaCompat
            .ClassName(((object)reader).GetType(), "DripSharp.PdfCarton", "org.apache.pdfbox")
            .Contains("levigo")
        ) {
            LogLevigoDonated();
        }
        var bits = parameters.GetInt(COSName.BitsPerComponent, 1);
        var @params = GetDecodeParams(parameters, index);
        var irp = reader.DefaultReadParam;
        irp.SetSourceSubsampling(
            options.SubsamplingX,
            options.SubsamplingY,
            options.SubsamplingOffsetX,
            options.SubsamplingOffsetY
        );
        irp.SetSourceRegion(options.SourceRegion);
        options.IsFilterSubsampled = true;
        var source = encoded;
        if (@params != null) {
            var globals = @params.GetCOSStream(COSName.Jbig2Globals);
            if (globals != null) {
                // They hold plain segments. Decoding them as JBIG2 could need this stream again, without end.
                if (globals.GetFilterList().Contains(this)) {
                    throw new IOException("JBIG2Globals stream is itself JBIG2 encoded");
                }
                source = new JavaSequenceInputStream(globals.CreateInputStream(), encoded);
            }
        }
        try {
            using (var iis = ImageIO.CreateImageInputStream(source)) {
                reader.SetInput(iis);
                Bitmap image;
                try {
                    image = reader.Read(0, irp);
                } catch (Exception e) when (e is not TypeInitializationException) {
                    throw new IOException("Could not read JBIG2 image", e);
                }
                if (DrawingHelpers.GetColorModel(image).PixelSize != bits) {
                    if (bits != 1) {
                        LOG.LogWarning("Attempting to handle a JBIG2 with more than 1-bit depth");
                    }
                    var packedImage = DrawingHelpers.CreateBitmap(
                        DrawingHelpers.GetImageWidth(image),
                        DrawingHelpers.GetImageHeight(image),
                        DrawingHelpers.TYPE_BYTE_BINARY
                    );
                    var graphics = DrawingHelpers.CreateGraphics(packedImage);
                    graphics.DrawImage(image, 0, 0, (object)null);
                    graphics.Dispose();
                    image = packedImage;
                }
                var dBuf = DrawingHelpers.GetImageData(image).DataBuffer;
                if (dBuf.DataType == DrawingHelpers.DATA_BUFFER_TYPE_BYTE) {
                    decoded.Write(
                        ((DataBufferByte)dBuf).Data,
                        0,
                        ((DataBufferByte)dBuf).Data.Length
                    );
                } else {
                    throw new IOException("Unexpected image buffer type");
                }
            }
        } finally {
            reader.Dispose();
        }
        return new DecodeResult(parameters);
    }

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        return Decode(encoded, decoded, parameters, index, DecodeOptions.Default);
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        throw new NotSupportedException("JBIG2 encoding not implemented");
    }
}
