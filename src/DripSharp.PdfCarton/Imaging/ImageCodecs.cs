// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CoreJ2K;
using CoreJ2K.j2k.codestream;
using CoreJ2K.j2k.codestream.reader;
using CoreJ2K.j2k.fileformat.reader;
using CoreJ2K.j2k.util;
using DripSharp.Runtime.Codecs.Jbig2;
using SkiaSharp;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Imaging;

internal static class ImageCodecs
{
    internal static bool Supports(string formatName) =>
        IsJbig2(formatName) || IsJpx(formatName);

    // The stored samples of a JPEG (ImageIO's readRaster), or null when its
    // coding process is not decoded here.
    internal static Raster? ReadJpegSamples(byte[] encoded) =>
        PdfCartonJpegSamples.Decode(encoded);

    internal static Bitmap Decode(string formatName, byte[] encoded)
    {
        ArgumentNullException.ThrowIfNull(formatName);
        ArgumentNullException.ThrowIfNull(encoded);
        try
        {
            return IsJbig2(formatName)
                ? DecodeJbig2(encoded)
                : IsJpx(formatName)
                    ? DecodeJpx(encoded)
                    : throw new IOException(
                        $"Unsupported internal image codec `{formatName}`.");
        }
        catch (IOException)
        {
            throw;
        }
        catch (Exception error)
        {
            throw new IOException(
                $"Unable to decode {formatName} image data.",
                error);
        }
    }

    // The size of a JPX image from its JP2 boxes and codestream main header
    // (SIZ), which is the size Decode returns, without decoding it. JBIG2 has
    // no such read: null.
    internal static SKSizeI? ReadSize(string formatName, byte[] encoded)
    {
        ArgumentNullException.ThrowIfNull(formatName);
        ArgumentNullException.ThrowIfNull(encoded);
        if (!IsJpx(formatName)) return null;
        try
        {
            using var stream = new MemoryStream(
                encoded, 0, encoded.Length, writable: false, publiclyVisible: true);
            var input = new ISRandomAccessIO(stream);
            var fileFormat = new FileFormatReader(input);
            fileFormat.readFileFormat();
            if (fileFormat.JP2FFUsed) input.seek(fileFormat.FirstCodeStreamPos);
            var header = new HeaderDecoder(
                input,
                new ParameterList(J2kImage.GetDefaultDecoderParameterList()),
                new HeaderInfo());
            return new SKSizeI(header.ImgWidth, header.ImgHeight);
        }
        catch (IOException)
        {
            throw;
        }
        catch (Exception error)
        {
            throw new IOException(
                $"Unable to decode {formatName} image data.",
                error);
        }
    }

    private static Bitmap DecodeJbig2(byte[] encoded)
    {
        var page = Jbig2Decoder.Decode(encoded);
        if (page.Width == 0 || page.Height == 0)
            throw new IOException("JBIG2 image is empty.");

        var colorModel = DrawingHelpers.IndexColorModel(
            1,
            2,
            [0, 0xFF],
            [0, 0xFF],
            [0, 0xFF]);
        var raster = Raster.Packed(
            page.Width,
            page.Height,
            1,
            WhiteAsOne(page));
        // JBIG2Filter reads the raster; a draw renders the pixels on demand.
        return DrawingHelpers.CreateDeferredImage(colorModel, raster, false, null);
    }

    // The page as palette indexes (0 = black, 1 = white) with zero row padding, in
    // the page's own array.
    private static byte[] WhiteAsOne(Jbig2Bitmap page)
    {
        var data = page.Data;
        for (var i = 0; i < data.Length; i++)
            data[i] = (byte)~data[i];
        if ((page.Width & 7) != 0)
            for (var last = page.Stride - 1; last < data.Length; last += page.Stride)
                data[last] &= (byte)(0xff << (8 - (page.Width & 7)));
        return data;
    }

    private static Bitmap DecodeJpx(byte[] encoded)
    {
        var normalized = JpxTilePartCounts.Normalize(JpxChannelDefinitions.Normalize(encoded));
        var palette = JpxIndexPalette.Read(normalized);
        if (palette is not null) return DecodeIndexedJpx(normalized, palette);
        using var stream = new MemoryStream(normalized, writable: false);
        using var image = J2kImage.FromStream(stream, out var metadata);
        var hasAlpha = metadata.ChannelDefinitions?.HasAlphaChannel == true;
        var colorComponents = image.NumberOfComponents - (hasAlpha ? 1 : 0);
        if (colorComponents <= 0 || colorComponents > 15)
            throw new IOException(
                $"JPEG 2000 image has unsupported component count {image.NumberOfComponents}.");

        var bits = image.BitDepths.ToArray();
        var dataType = DataType(bits.Max());
        var colorSpace = CreateColorSpace(colorComponents);
        var colorModel =
            new ColorModel(colorSpace, hasAlpha, dataType, bits);
        var raster = colorModel.CreateCompatibleWritableRaster(
            image.Width,
            image.Height);
        // One component buffer serves every component.
        var samples = new int[checked(image.Width * image.Height)];
        for (var component = 0; component < image.NumberOfComponents; component++)
        {
            image.CopyComponentTo(component, samples);
            raster.SetSamples(
                0,
                0,
                image.Width,
                image.Height,
                component,
                samples);
        }
        // JPXFilter reads the raster; a draw renders the pixels on demand.
        return DrawingHelpers.CreateDeferredImage(
            colorModel,
            raster,
            isRasterPremultiplied: false,
            null);
    }

    // A palettized JP2 decodes to its palette indexes, as jai-imageio-jpeg2000
    // 1.4.0 reads it for Java PDFBox, so JPXFilter writes the indexes.
    private static Bitmap DecodeIndexedJpx(byte[] encoded, JpxIndexPalette palette)
    {
        var parameters = new ParameterList(J2kImage.GetDefaultDecoderParameterList());
        parameters["nocolorspace"] = "on";
        using var stream = new MemoryStream(encoded, writable: false);
        using var image = J2kImage.FromStream(stream, out _, parameters);
        if (image.NumberOfComponents != 1)
            throw new IOException(
                $"Palettized JPEG 2000 image decoded {image.NumberOfComponents} index components.");
        var colorModel = palette.CreateColorModel(image.BitDepths[0]);
        var raster = colorModel.CreateCompatibleWritableRaster(image.Width, image.Height);
        var samples = new int[checked(image.Width * image.Height)];
        image.CopyComponentTo(0, samples);
        raster.SetSamples(0, 0, image.Width, image.Height, 0, samples);
        // JPXFilter reads the raster; a draw renders the pixels on demand.
        return DrawingHelpers.CreateDeferredImage(
            colorModel,
            raster,
            isRasterPremultiplied: false,
            null);
    }

    internal static int DataType(int bits) =>
        bits switch
        {
            <= 8 => DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
            <= 16 => DrawingHelpers.DATA_BUFFER_TYPE_USHORT,
            _ => DrawingHelpers.DATA_BUFFER_TYPE_INT
        };

    private static ColorSpace CreateColorSpace(int components) =>
        components switch
        {
            1 => DrawingHelpers.GetColorSpace(ColorSpace.CS_GRAY),
            3 => DrawingHelpers.GetColorSpace(ColorSpace.CS_sRGB),
            4 => new ColorSpace(ColorSpace.TYPE_CMYK),
            _ => new ColorSpace(0, components + 10, components)
        };

    private static bool IsJbig2(string formatName) =>
        formatName.Equals("JBIG2", StringComparison.OrdinalIgnoreCase);

    private static bool IsJpx(string formatName) =>
        formatName.Equals("JPEG2000", StringComparison.OrdinalIgnoreCase) ||
        formatName.Equals("JPEG 2000", StringComparison.OrdinalIgnoreCase) ||
        formatName.Equals("JP2", StringComparison.OrdinalIgnoreCase) ||
        formatName.Equals("JPX", StringComparison.OrdinalIgnoreCase);
}
