// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Imaging;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

sealed class ImageReadParam {
    internal int SubsamplingX { get; private set; } = 1;
    internal int SubsamplingY { get; private set; } = 1;
    internal int SubsamplingOffsetX { get; private set; }
    internal int SubsamplingOffsetY { get; private set; }
    internal SKRectI? SourceRegion { get; private set; }

    public void SetSourceSubsampling(
        int subsamplingX,
        int subsamplingY,
        int subsamplingOffsetX,
        int subsamplingOffsetY
    ) {
        if (subsamplingX <= 0 || subsamplingY <= 0) {
            throw new ArgumentException("Subsampling periods must be positive.");
        }
        if (subsamplingOffsetX < 0
            || subsamplingOffsetX >= subsamplingX
            || subsamplingOffsetY < 0
            || subsamplingOffsetY >= subsamplingY
        ) {
            throw new ArgumentException("Subsampling offsets must lie within their periods.");
        }
        SubsamplingX = subsamplingX;
        SubsamplingY = subsamplingY;
        SubsamplingOffsetX = subsamplingOffsetX;
        SubsamplingOffsetY = subsamplingOffsetY;
    }

    public void SetSourceRegion(SKRectI sourceRegion) {
        if (sourceRegion == default) {
            SourceRegion = null;
            return;
        }
        if (sourceRegion.Width <= 0 || sourceRegion.Height <= 0) {
            throw new ArgumentException("The image source region must be non-empty.");
        }
        SourceRegion = sourceRegion;
    }
}

sealed class ImageReader : IDisposable {
    readonly string formatName;
    ImageInputStream? input;

    // The size of image sizeIndex of the current input, when known (not -1).
    int sizeIndex = -1;
    SKSizeI imageSize;

    internal ImageReader(string formatName) => this.formatName = formatName;

    public bool CanReadRaster => true;

    public void SetInput(object? source) => SetInput(source, false, false);

    public void SetInput(object? source, bool seekForwardOnly, bool ignoreMetadata) {
        sizeIndex = -1;
        if (source is null) {
            input = null;
            return;
        }
        var stream = source as ImageInputStream
            ?? throw new ArgumentException(
                "ImageReader input must be an ImageInputStream.",
                nameof(source)
            );
        // The image starts at the stream's position, as in ImageIO: DCTFilter skips a line feed
        // before a JPEG. The rest of this class reads from the start of its input.
        var start = (int)stream.StreamPosition;
        input = start == 0
            ? stream
            : new ImageInputStream(
                new MemoryStream(stream.Bytes, start, stream.Bytes.Length - start, writable: false)
            );
        _ = seekForwardOnly;
        _ = ignoreMetadata;
    }

    public ImageReadParam DefaultReadParam => new();

    public int GetWidth(int imageIndex) => GetSize(imageIndex).Width;

    public int GetHeight(int imageIndex) => GetSize(imageIndex).Height;

    // ImageIO reads an image's size from its header. Skia's codec reads the
    // header alone for the formats it decodes (JPEG among them), and the JPX
    // adapter reads the codestream's main header; JBIG2 and TIFF have no
    // header-only read, so their size is that of the last decode of the
    // current input, or a decode. A read remembers its image's full size.
    SKSizeI GetSize(int imageIndex) {
        RequireImageIndex(imageIndex);
        if (imageIndex == sizeIndex) {
            return imageSize;
        }
        var size = imageIndex == 0 && !IsTiff ? ReadHeaderSize() : null;
        if (size is null) {
            _ = Decode(imageIndex);
            return imageSize;
        }
        sizeIndex = imageIndex;
        imageSize = size.Value;
        return imageSize;
    }

    SKSizeI? ReadHeaderSize() {
        var encoded = RequireInput().Bytes;
        if (ImageCodecs.Supports(formatName)) {
            return ImageCodecs.ReadSize(formatName, encoded);
        }
        // The other formats are JPEG. Skia finds the format from the data, and
        // would hand anything else to its PNG, WebP, GIF, BMP, ICO or RAW decoder.
        // Every decode by Skia starts here. These are the bytes it looks for.
        if (!encoded.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xff, 0xd8, 0xff])) {
            throw new IOException($"The {formatName} image data does not start as a JPEG.");
        }
        using var stream = new MemoryStream(encoded, writable: false);
        using var codec = SKCodec.Create(stream)
            ?? throw new IOException($"Unable to decode {formatName} image data.");
        return new SKSizeI(codec.Info.Width, codec.Info.Height);
    }

    // A decoded JBIG2 or JPX image keeps its pixels unrendered until they
    // are first used (DrawingHelpers.RenderOnFirstNativeUse), so
    // JBIG2Filter and JPXFilter, which read only its raster, never render
    // them, while a caller drawing or reading its pixels sees them.
    public Bitmap Read(int imageIndex, ImageReadParam? parameters) {
        var bitmap = ReadDeferred(imageIndex, parameters);
        DrawingHelpers.RenderOnFirstNativeUse(bitmap);
        return bitmap;
    }

    // Read leaving the native pixels to EnsureNativePixels alone, for compat
    // callers that read its raster or draw it through compat graphics.
    internal Bitmap ReadDeferred(int imageIndex, ImageReadParam? parameters) {
        RequireImageIndex(imageIndex);
        var bitmap = Decode(imageIndex);
        return ApplyReadParameters(bitmap, parameters);
    }

    // ImageIO's readRaster returns a four-component JPEG's stored samples,
    // CMYK or YCCK, without colour conversion; DCTFilter interprets them.
    public Raster ReadRaster(int imageIndex, ImageReadParam? parameters) {
        RequireImageIndex(imageIndex);
        if (imageIndex == 0
            && formatName.Equals("JPEG", StringComparison.OrdinalIgnoreCase)
            && new ImageMetadata(RequireInput().Bytes).ComponentCount == 4
            && ImageCodecs.ReadJpegSamples(RequireInput().Bytes) is { } samples
        ) {
            decodesOnCurrentThread++;
            sizeIndex = 0;
            imageSize = new SKSizeI(samples.Width, samples.Height);
            return ApplyReadParameters(samples, parameters);
        }
        // Skia decodes other four-component JPEGs to RGB only, so their K is
        // lost; ImageIO's libjpeg rejects most of them (arithmetic coding,
        // 12-bit samples).
        var image = ReadDeferred(imageIndex, parameters);
        var raster = DrawingHelpers.GetImageData(image);
        if (!formatName.Equals("JPEG", StringComparison.OrdinalIgnoreCase)) {
            return raster;
        }
        var metadata = new ImageMetadata(RequireInput().Bytes);
        return metadata.ComponentCount == 4 && raster.NumberOfBands == 3
            ? CreateFourChannelJpegRaster(raster, metadata.AdobeTransform)
            : raster;
    }

    static Raster CreateFourChannelJpegRaster(Raster rgb, int? adobeTransform) {
        var result = new Raster(DrawingHelpers.DATA_BUFFER_TYPE_BYTE, rgb.Width, rgb.Height, 4);
        var source = new int[3];
        var destination = new int[4];
        for (var y = 0; y < rgb.Height; y++) {
            for (var x = 0; x < rgb.Width; x++) {
                rgb.GetPixel(x, y, source);
                var red = source[0];
                var green = source[1];
                var blue = source[2];
                if (adobeTransform is 1 or 2) {
                    destination[0] = JavaCompat.Clamp(
                        (int)Math.Round(0.299 * red + 0.587 * green + 0.114 * blue),
                        0,
                        255
                    );
                    destination[1] = JavaCompat.Clamp(
                        (int)Math.Round(128 - 0.168736 * red - 0.331264 * green + 0.5 * blue),
                        0,
                        255
                    );
                    destination[2] = JavaCompat.Clamp(
                        (int)Math.Round(128 + 0.5 * red - 0.418688 * green - 0.081312 * blue),
                        0,
                        255
                    );
                    destination[3] = 0;
                } else {
                    destination[0] = 255 - red;
                    destination[1] = 255 - green;
                    destination[2] = 255 - blue;
                    destination[3] = 0;
                }
                result.SetPixel(x, y, destination);
            }
        }
        return result;
    }

    public ImageMetadata GetImageMetadata(int imageIndex) {
        RequireImageIndex(imageIndex);
        if (formatName.Equals("JPEG", StringComparison.OrdinalIgnoreCase)) {
            return new ImageMetadata(RequireInput().Bytes);
        }
        var bitmap = Decode(imageIndex);
        return new ImageMetadata(DrawingHelpers.GetColorModel(bitmap).NumberOfComponents);
    }

    public void Dispose() {
        input = null;
        sizeIndex = -1;
    }

    // Pixel decodes run on this thread, for tests.
    [ThreadStatic]
    static int decodesOnCurrentThread;

    internal static int DecodesOnCurrentThread => decodesOnCurrentThread;

    bool IsTiff => formatName.Equals("TIFF", StringComparison.OrdinalIgnoreCase)
        || formatName.Equals("TIF", StringComparison.OrdinalIgnoreCase);

    Bitmap Decode(int imageIndex) {
        decodesOnCurrentThread++;
        var bitmap = DecodePixels(imageIndex);
        sizeIndex = imageIndex;
        imageSize = new SKSizeI(bitmap.Width, bitmap.Height);
        return bitmap;
    }

    Bitmap DecodePixels(int imageIndex) {
        if (IsTiff) {
            return DrawingHelpers.DecodeImage(RequireInput().Bytes, imageIndex);
        }
        if (imageIndex != 0) {
            throw new IndexOutOfRangeException("This image reader exposes a single image.");
        }
        if (ImageCodecs.Supports(formatName)) {
            return ImageCodecs.Decode(formatName, RequireInput().Bytes);
        }
        if (ReadHeaderSize() is { } size) {
            PdfCartonSettings.CheckImageSize(size.Width, size.Height);
            if (string.Equals(formatName, "JPEG", StringComparison.OrdinalIgnoreCase)) {
                PdfCartonJpegSamples.CheckScans(RequireInput().Bytes, size.Width, size.Height);
            }
        }
        using var stream = new MemoryStream(RequireInput().Bytes, writable: false);
        var bitmap = DrawingHelpers.DecodeStream(stream)
            ?? throw new IOException($"Unable to decode {formatName} image data.");
        DrawingHelpers.RegisterDecodedImageType(
            bitmap,
            string.Equals(formatName, "JPEG", StringComparison.OrdinalIgnoreCase)
                && bitmap.ColorType != SKColorType.Gray8
                    ? DrawingHelpers.TYPE_3BYTE_BGR
                    : DrawingHelpers.InferImageType(bitmap),
            RequireInput().Bytes
        );
        return bitmap;
    }

    ImageInputStream RequireInput() =>
        input ?? throw new InvalidOperationException("No image input has been assigned.");

    static void RequireImageIndex(int imageIndex) {
        if (imageIndex < 0) {
            throw new IndexOutOfRangeException("Image index must not be negative.");
        }
    }

    // Returns source when the parameters select every pixel unchanged
    // (ImageIO reads a full-bounds region with 1x1 subsampling without a
    // copy), otherwise the selected pixels in an image of the source's type
    // and colour type.
    internal static Bitmap ApplyReadParameters(Bitmap source, ImageReadParam? parameters) {
        if (parameters is null) {
            return source;
        }
        var (firstX, firstY, outputWidth, outputHeight, span) =
            Selection(source.Width, source.Height, parameters);
        // Output pixel (x, y) reads source pixel (firstX + x * periodX,
        // firstY + y * periodY), so a source-sized output is the source.
        if (outputWidth == source.Width && outputHeight == source.Height) {
            return source;
        }

        var periodX = parameters.SubsamplingX;
        var periodY = parameters.SubsamplingY;
        if (DrawingHelpers.HasManagedImageData(source)) {
            var colorModel = DrawingHelpers.GetColorModel(source);
            var sourceRaster = DrawingHelpers.GetRaster(source);
            var destinationRaster =
                colorModel.CreateCompatibleWritableRaster(outputWidth, outputHeight);
            var bands = sourceRaster.NumberOfBands;
            var row = new int[checked(span * bands)];
            for (var y = 0; y < outputHeight; y++) {
                sourceRaster.GetPixels(firstX, firstY + y * periodY, span, 1, row);
                // Selected pixels move left in place, never over unread ones.
                for (var x = 1; periodX != 1 && x < outputWidth; x++) {
                    Array.Copy(row, x * periodX * bands, row, x * bands, bands);
                }
                destinationRaster.SetPixels(0, y, outputWidth, 1, row);
            }
            // Like the source, the copy is read through its raster and
            // rendered only if drawn.
            var managedDestination = DrawingHelpers.CreateDeferredImage(
                colorModel,
                destinationRaster,
                isRasterPremultiplied: false,
                null
            );
            return managedDestination;
        }

        // Native pixels are copied as bytes, so the copy keeps the source's
        // colour type: a Gray8 image stays a one-band image.
        var info = source.Info;
        var destination = new Bitmap(info.WithSize(outputWidth, outputHeight));
        var imageType = DrawingHelpers.GetImageType(source);
        var pixelBytes = info.BytesPerPixel;
        var input = source.PixelSpan;
        var output = destination.PixelSpan;
        for (var y = 0; y < outputHeight; y++) {
            var inputRow = input.Slice(
                (firstY + y * periodY) * source.RowBytes + firstX * pixelBytes,
                span * pixelBytes
            );
            var outputRow = output.Slice(y * destination.RowBytes, outputWidth * pixelBytes);
            if (periodX == 1) {
                inputRow.Slice(0, outputRow.Length).CopyTo(outputRow);
                continue;
            }
            for (var x = 0; x < outputWidth; x++) {
                inputRow
                    .Slice(x * periodX * pixelBytes, pixelBytes)
                    .CopyTo(outputRow.Slice(x * pixelBytes, pixelBytes));
            }
        }
        DrawingHelpers.RegisterImageType(destination, imageType);
        return destination;
    }

    // The samples a read selects from a raster of interleaved byte samples:
    // the source itself when that is every pixel, as for an image.
    static Raster ApplyReadParameters(Raster source, ImageReadParam? parameters) {
        if (parameters is null) {
            return source;
        }
        var (firstX, firstY, outputWidth, outputHeight, _) =
            Selection(source.Width, source.Height, parameters);
        if (outputWidth == source.Width && outputHeight == source.Height) {
            return source;
        }
        var bands = source.NumberOfBands;
        var destination =
            new Raster(DrawingHelpers.DATA_BUFFER_TYPE_BYTE, outputWidth, outputHeight, bands);
        var input = source.ByteData;
        var output = destination.ByteData;
        var periodX = parameters.SubsamplingX;
        for (var y = 0; y < outputHeight; y++) {
            var inputRow = ((firstY + y * parameters.SubsamplingY) * source.Width + firstX) * bands;
            var outputRow = y * outputWidth * bands;
            if (periodX == 1) {
                Array.Copy(input, inputRow, output, outputRow, outputWidth * bands);
                continue;
            }
            for (var x = 0; x < outputWidth; x++) {
                Array.Copy(
                    input,
                    inputRow + x * periodX * bands,
                    output,
                    outputRow + x * bands,
                    bands
                );
            }
        }
        return destination;
    }

    // ImageIO's source region, clipped to the image, and subsampling: output
    // pixel (x, y) is source pixel (FirstX + x * periodX, FirstY + y *
    // periodY), and source columns FirstX .. FirstX + Span - 1 hold every
    // selected column.
    static (int FirstX, int FirstY, int Width, int Height, int Span) Selection(
        int width,
        int height,
        ImageReadParam parameters
    ) {
        var sourceRegion = parameters.SourceRegion ?? new SKRectI(0, 0, width, height);
        sourceRegion = new SKRectI(
            Math.Max(0, sourceRegion.Left),
            Math.Max(0, sourceRegion.Top),
            Math.Min(width, sourceRegion.Right),
            Math.Min(height, sourceRegion.Bottom)
        );
        var firstX = sourceRegion.Left + parameters.SubsamplingOffsetX;
        var firstY = sourceRegion.Top + parameters.SubsamplingOffsetY;
        var outputWidth = Math.Max(
            0,
            (sourceRegion.Right - firstX + parameters.SubsamplingX - 1) / parameters.SubsamplingX
        );
        var outputHeight = Math.Max(
            0,
            (sourceRegion.Bottom - firstY + parameters.SubsamplingY - 1) / parameters.SubsamplingY
        );
        if (outputWidth == 0 || outputHeight == 0) {
            throw new ArgumentException("The source region and subsampling produce an empty image.");
        }
        return (firstX, firstY, outputWidth, outputHeight, sourceRegion.Right - firstX);
    }
}
