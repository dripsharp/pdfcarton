// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/PDImageXObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Util.FileTypes;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public sealed class PDImageXObject : PDXObject, IPDImage {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDImageXObject));

    JavaSoftReference<Bitmap> cachedImage = null;

    PDColorSpace colorSpace = null;

    int cachedImageSubsampling;

    bool hasJPXFilter;

    bool jpxValuesInitialized;

    Bitmap jpxSMask;

    // The samples InitJPXValues decoded, until the first draw takes them. Held
    // softly, as the drawn image is, in case nothing draws.
    JavaSoftReference<COSInputStream> jpxSamples;

    readonly PDResources resources = null;

    public PDImageXObject(PDDocument document) : this(new PDStream(document), (PDResources)null) { }

    public PDImageXObject(
        PDDocument document,
        Stream encodedStream,
        COSBase cosFilter,
        int width,
        int height,
        int bitsPerComponent,
        PDColorSpace initColorSpace
    )
        : base(CreateRawStream(document, encodedStream), COSName.Image) {
        this.cachedImageSubsampling = int.MaxValue;
        this.hasJPXFilter = false;
        this.jpxValuesInitialized = false;
        this.jpxSMask = null;

        COSObject.SetItem(COSName.Filter, cosFilter);
        this.resources = null;
        this.colorSpace = null;
        BitsPerComponent = bitsPerComponent;
        Width = width;
        Height = height;
        ColorSpace = initColorSpace;
    }

    public PDImageXObject(PDStream stream, PDResources resources) : base(stream, COSName.Image) {
        this.cachedImageSubsampling = int.MaxValue;
        this.hasJPXFilter = false;
        this.jpxValuesInitialized = false;
        this.jpxSMask = null;

        this.resources = resources;
        var filters = stream.Filters;
        if (filters.Count > 0 && COSName.JpxDecode.Equals(filters[filters.Count - 1])) {
            this.hasJPXFilter = true;
        }
    }

    public static PDImageXObject CreateThumbnail(COSStream cosStream) {
        var pdStream = new PDStream(cosStream);
        return new PDImageXObject(pdStream, (PDResources)null);
    }

    static COSStream CreateRawStream(PDDocument document, Stream rawInput) {
        var stream = document.Document.CreateCOSStream();
        using (var output = stream.CreateRawOutputStream()) {
            IOUtils.Copy(rawInput, output);
        }
        return stream;
    }

    public static PDImageXObject CreateFromFile(string imagePath, PDDocument doc) {
        return CreateFromFileByExtension(JavaCompat.NewJavaFile(imagePath), doc);
    }

    public static PDImageXObject CreateFromFileByExtension(FileInfo file, PDDocument doc) {
        var name = file.Name;
        var dot = JavaCompat.StringLastIndexOf(name, (int)'.');
        if (dot == -1) {
            throw new ArgumentException($"Image type not supported: {name}");
        }
        var ext = name.Substring(dot + 1).ToLowerInvariant();
        if ("jpg" == ext || "jpeg" == ext) {
            using (var fis = JavaCompat.OpenFileInput(file)) {
                return JPEGFactory.CreateFromStream(doc, fis);
            }
        }
        if ("tif" == ext || "tiff" == ext) {
            try {
                return CCITTFactory.CreateFromFile(doc, file);
            } catch (IOException ex) {
                LOG.LogDebug(ex, "Reading as TIFF failed, setting fileType to PNG");
                ext = "png";
            }
        }
        if ("gif" == ext || "bmp" == ext || "png" == ext) {
            var bim = DrawingHelpers.ReadImage(file);
            return LosslessFactory.CreateFromImage(doc, bim);
        }
        throw new ArgumentException($"Image type not supported: {name}");
    }

    public static PDImageXObject CreateFromFileByContent(FileInfo file, PDDocument doc) {
        FileType fileType;
        try {
            using (var bufferedInputStream = new BufferedStream(JavaCompat.OpenFileInput(file))) {
                fileType = FileTypeDetector.DetectFileType(bufferedInputStream);
            }
        } catch (IOException e) {
            throw new IOException($"Could not determine file type: {file.Name}", e);
        }
        if (fileType == FileType.Jpeg) {
            using (var fis = JavaCompat.OpenFileInput(file)) {
                return JPEGFactory.CreateFromStream(doc, fis);
            }
        }
        if (fileType == FileType.Tiff) {
            try {
                return CCITTFactory.CreateFromFile(doc, file);
            } catch (IOException ex) {
                LOG.LogDebug(ex, "Reading as TIFF failed, setting fileType to PNG");
                fileType = FileType.Png;
            }
        }
        if (fileType == FileType.Bmp || fileType == FileType.Gif || fileType == FileType.Png) {
            var bim = DrawingHelpers.ReadImage(file);
            return LosslessFactory.CreateFromImage(doc, bim);
        }
        throw new ArgumentException($"Image type {fileType} not supported: {file.Name}");
    }

    public static PDImageXObject CreateFromByteArray(
        PDDocument document,
        byte[] byteArray,
        string name
    ) {
        return CreateFromByteArray(document, byteArray, name, (CustomFactory)null);
    }

    public static PDImageXObject CreateFromByteArray(
        PDDocument document,
        byte[] byteArray,
        string name,
        CustomFactory customFactory
    ) {
        var fileType = FileTypeDetector.DetectFileType(byteArray);
        if (fileType == FileType.Jpeg) {
            return JPEGFactory.CreateFromByteArray(document, byteArray);
        }
        if (fileType == FileType.Png) {
            var image = PNGConverter.ConvertPNGImage(document, byteArray);
            if (image != null) {
                return image;
            }
        }
        if (fileType == FileType.Tiff) {
            try {
                return CCITTFactory.CreateFromByteArray(document, byteArray);
            } catch (IOException ex) {
                LOG.LogDebug(ex, "Reading as TIFF failed, setting fileType to PNG");
                fileType = FileType.Png;
            }
        }
        if (fileType == FileType.Bmp || fileType == FileType.Gif || fileType == FileType.Png) {
            if (customFactory != null) {
                return customFactory(document, byteArray);
            }
            var bais = JavaCompat.NewMemoryStream(byteArray);
            var bim = DrawingHelpers.ReadImage(bais);
            return LosslessFactory.CreateFromImage(document, bim);
        }
        throw new ArgumentException($"Image type {fileType} not supported: {name}");
    }

    public PDMetadata Metadata {
        get {
            var cosStream = COSObject.GetCOSStream(COSName.Metadata);
            if (cosStream != null) {
                return new PDMetadata(cosStream);
            }
            return null;
        }
        set => COSObject.SetItem(COSName.Metadata, value);
    }

    public int StructParent {
        get => COSObject.GetInt(COSName.StructParent);
        set => COSObject.SetInt(COSName.StructParent, value);
    }

    public Bitmap Image => GetImage(default, 1);

    public Bitmap GetImage(SKRectI region, int subsampling) {
        if (region == default && subsampling == this.cachedImageSubsampling && this.cachedImage != null) {
            var cached = this.cachedImage.Get();
            if (cached != null) {
                return cached;
            }
        }
        // A page has its own; this is for an image that is read directly.
        using var budget = PageBudget.Begin();
        InitJPXValues();
        Bitmap image;
        var softMask = SoftMask;
        var mask = Mask;
        if (this.jpxSMask != null) {
            image = ApplyMask(
                SampledImageReader.GetRGBImage(this, region, subsampling, ColorKeyMask),
                this.jpxSMask,
                false,
                true,
                (float[])null
            );
        } else {
            if (softMask != null) {
                image = ApplyMask(
                    SampledImageReader.GetRGBImage(this, region, subsampling, ColorKeyMask),
                    softMask.GetOpaqueImage(region, subsampling),
                    softMask.Interpolate,
                    true,
                    ExtractMatte(softMask)
                );
            } else {
                if (mask != null && mask.IsStencil) {
                    image = ApplyMask(
                        SampledImageReader.GetRGBImage(this, region, subsampling, ColorKeyMask),
                        mask.GetOpaqueImage(region, subsampling),
                        mask.Interpolate,
                        false,
                        (float[])null
                    );
                } else {
                    image = SampledImageReader.GetRGBImage(this, region, subsampling, ColorKeyMask);
                }
            }
        }
        budget.Complete();
        if (region == default && subsampling <= this.cachedImageSubsampling) {
            this.cachedImageSubsampling = subsampling;
            this.cachedImage = new JavaSoftReference<Bitmap>(image);
        }
        return image;
    }

    public Bitmap RawImage => ColorSpace.ToRawImage(RawRaster);

    public Raster RawRaster => SampledImageReader.GetRawRaster(this);

    float[] ExtractMatte(PDImageXObject softMask) {
        var @base = softMask.COSObject.GetItem(COSName.Matte);
        float[] matte = null;
        if (@base is COSArray) {
            matte = ((COSArray)@base).ToFloatArray();
            if (matte.Length < ColorSpace.NumberOfComponents) {
                LOG.LogError("Image /Matte entry not long enough for colorspace, skipped");
                return null;
            }
            matte = ColorSpace.ToRGB(matte);
        }
        return matte;
    }

    public Bitmap GetStencilImage(IPaint paint) {
        if (!IsStencil) {
            throw new InvalidOperationException("Image is not a stencil");
        }
        return SampledImageReader.GetStencilImage(this, paint);
    }

    public Bitmap OpaqueImage => GetOpaqueImage(default, 1);

    public Bitmap GetOpaqueImage(SKRectI region, int subsampling) {
        return SampledImageReader.GetRGBImage(this, region, subsampling, (COSArray)null);
    }

    Bitmap ApplyMask(Bitmap image, Bitmap mask, bool interpolateMask, bool isSoft, float[] matte) {
        if (mask == null) {
            return image;
        }
        var width =
            Math.Max(DrawingHelpers.GetImageWidth(image), DrawingHelpers.GetImageWidth(mask));
        var height =
            Math.Max(DrawingHelpers.GetImageHeight(image), DrawingHelpers.GetImageHeight(mask));
        if (DrawingHelpers.GetImageWidth(mask) < width || DrawingHelpers.GetImageHeight(mask) < height) {
            mask = ScaleImage(mask, width, height, DrawingHelpers.TYPE_BYTE_GRAY, interpolateMask);
        } else {
            if (DrawingHelpers.GetImageType(mask) != DrawingHelpers.TYPE_BYTE_GRAY) {
                mask = ScaleImage(mask, width, height, DrawingHelpers.TYPE_BYTE_GRAY, false);
            }
        }
        if (DrawingHelpers.GetImageWidth(image) < width || DrawingHelpers.GetImageHeight(image) < height) {
            image = ScaleImage(image, width, height, DrawingHelpers.TYPE_INT_ARGB, Interpolate);
        } else {
            if (DrawingHelpers.GetImageType(image) != DrawingHelpers.TYPE_INT_ARGB) {
                image = ScaleImage(image, width, height, DrawingHelpers.TYPE_INT_ARGB, false);
            }
        }
        var raster = DrawingHelpers.GetRaster(image);
        var alpha = DrawingHelpers.GetRaster(mask);
        if (!isSoft && raster.DataBuffer.Size == alpha.DataBuffer.Size) {
            var dst = raster.DataBuffer;
            var src = alpha.DataBuffer;
            for (int i = 0, c = dst.Size; c > 0; i++, c--) {
                dst.SetElement(i, (dst.GetElement(i) & 16777215) | (~src.GetElement(i) << 24));
            }
        } else {
            if (matte == null) {
                var samples = new int[width];
                for (int y = 0; y < height; y++) {
                    alpha.GetSamples(0, y, width, 1, 0, samples);
                    if (!isSoft) {
                        for (int x = 0; x < width; x++) {
                            samples[x] ^= -1;
                        }
                    }
                    raster.SetSamples(0, y, width, 1, 3, samples);
                }
            } else {
                var alphas = new int[width];
                var pixels = new int[(4 * width)];
                int fraction = 15;
                var factor = 255 << fraction;
                var m0 = JavaCompat.MathRoundFloat(factor * matte[0]) * 255;
                var m1 = JavaCompat.MathRoundFloat(factor * matte[1]) * 255;
                var m2 = JavaCompat.MathRoundFloat(factor * matte[2]) * 255;
                var m0h = m0 / 255 + (1 << (fraction - 1));
                var m1h = m1 / 255 + (1 << (fraction - 1));
                var m2h = m2 / 255 + (1 << (fraction - 1));
                for (int y = 0; y < height; y++) {
                    raster.GetPixels(0, y, width, 1, pixels);
                    alpha.GetSamples(0, y, width, 1, 0, alphas);
                    int offset = 0;
                    for (int x = 0; x < width; x++) {
                        var a = alphas[x];
                        if (a == 0) {
                            offset += 3;
                        } else {
                            pixels[offset] = ClampColor(
                                JavaCompat.IntegralDivide(pixels[offset++] * factor - m0, a) + m0h
                                    >> fraction
                            );
                            pixels[offset] = ClampColor(
                                JavaCompat.IntegralDivide(pixels[offset++] * factor - m1, a) + m1h
                                    >> fraction
                            );
                            pixels[offset] = ClampColor(
                                JavaCompat.IntegralDivide(pixels[offset++] * factor - m2, a) + m2h
                                    >> fraction
                            );
                        }
                        pixels[offset++] = a;
                    }
                    raster.SetPixels(0, y, width, 1, pixels);
                }
            }
        }
        return image;
    }

    static int ClampColor(int color) {
        return color < 0 ? 0 : (color > 255 ? 255 : color);
    }

    void InitJPXValues() {
        if (!this.hasJPXFilter || this.jpxValuesInitialized) {
            return;
        }
        var stream = Stream;
        try {
            var samples = stream.COSObject.CreateImageInputStream(DecodeOptions.Default);
            var decodeResult = samples.GetDecodeResult();
            stream.COSObject.AddAll(decodeResult.Parameters);
            if (this.colorSpace == null) {
                this.colorSpace = decodeResult.JPXColorSpace;
            }
            this.jpxSMask = decodeResult.JPXSMask;
            this.jpxValuesInitialized = true;
            this.jpxSamples = new JavaSoftReference<COSInputStream>(samples);
        } catch (IOException exception) {
            LOG.LogDebug(exception, "Can't initialize JPX based values");
        }
    }

    static Bitmap ScaleImage(Bitmap image, int width, int height, int type, bool interpolate) {
        // An image and a mask that are each within the limit can need more than it together.
        PdfCartonSettings.CheckImageSize(width, height);
        var imgWidth = DrawingHelpers.GetImageWidth(image);
        var imgHeight = DrawingHelpers.GetImageHeight(image);
        var largeScale = width * height
            > unchecked(3000 * 3000) * (type == DrawingHelpers.TYPE_BYTE_GRAY ? 3 : 1);
        interpolate &= imgWidth != width || imgHeight != height;
        var image2 = DrawingHelpers.CreateBitmap(width, height, type);
        if (interpolate) {
            var af = DrawingHelpers.Scale((double)width / imgWidth, (double)height / imgHeight);
            var afo = new AffineTransformOp(
                af,
                largeScale ? AffineTransformOp.TYPE_BILINEAR : AffineTransformOp.TYPE_BICUBIC
            );
            try {
                afo.Filter(image, image2);
                return image2;
            } catch (InvalidOperationException e) {
                LOG.LogWarning(e, "{Message}", e.Message);
            }
        }
        var g = DrawingHelpers.CreateGraphics(image2);
        if (interpolate) {
            g.SetRenderingHint(
                RenderingHints.KEY_INTERPOLATION,
                largeScale
                    ? RenderingHints.VALUE_INTERPOLATION_BILINEAR
                    : RenderingHints.VALUE_INTERPOLATION_BICUBIC
            );
            g.SetRenderingHint(
                RenderingHints.KEY_RENDERING,
                largeScale
                    ? RenderingHints.VALUE_RENDER_DEFAULT
                    : RenderingHints.VALUE_RENDER_QUALITY
            );
        }
        g.DrawImage(image, 0, 0, width, height, 0, 0, imgWidth, imgHeight, (object)null);
        g.Dispose();
        return image2;
    }

    public PDImageXObject Mask {
        get {
            var mask = COSObject.GetCOSArray(COSName.Mask);
            if (mask != null) {
                return null;
            } else {
                var cosStream = COSObject.GetCOSStream(COSName.Mask);
                if (cosStream != null) {
                    return new PDImageXObject(new PDStream(cosStream), (PDResources)null);
                }
                return null;
            }
        }
    }

    public COSArray ColorKeyMask => COSObject.GetCOSArray(COSName.Mask);

    public PDImageXObject SoftMask {
        get {
            var cosStream = COSObject.GetCOSStream(COSName.Smask);
            if (cosStream != null) {
                return new PDImageXObject(new PDStream(cosStream), (PDResources)null);
            }
            return null;
        }
    }

    public int BitsPerComponent {
        get {
            if (IsStencil) {
                return 1;
            } else {
                InitJPXValues();
                return COSObject.GetInt(COSName.BitsPerComponent, COSName.Bpc);
            }
        }
        set => COSObject.SetInt(COSName.BitsPerComponent, value);
    }

    public PDColorSpace ColorSpace {
        get {
            if (this.colorSpace == null) {
                var cosBase = COSObject.GetItem(COSName.Colorspace, COSName.Cs);
                if (cosBase != null) {
                    COSObject indirect = null;
                    if (cosBase is COSObject
                        && this.resources != null
                        && this.resources.ResourceCache != null
                    ) {
                        indirect = (COSObject)cosBase;
                        this.colorSpace = this.resources.ResourceCache.GetColorSpace(indirect);
                        if (this.colorSpace != null) {
                            return this.colorSpace;
                        }
                    }
                    this.colorSpace = PDColorSpace.Create(cosBase, this.resources);
                    if (indirect != null) {
                        this.resources.ResourceCache.Put(indirect, this.colorSpace);
                    }
                } else {
                    if (IsStencil) {
                        this.colorSpace = PDDeviceGray.Instance;
                    } else {
                        InitJPXValues();
                    }
                }
                if (this.colorSpace == null) {
                    throw new IOException("could not determine color space");
                }
            }
            return this.colorSpace;
        }
        set {
            COSObject.SetItem(COSName.Colorspace, value != null ? value.COSObject : (COSBase)null);
            this.colorSpace = null;
            this.cachedImage = null;
            this.jpxSamples = null;
        }
    }

    public Stream CreateInputStream() {
        return CreateInputStream(DecodeOptions.Default);
    }

    public Stream CreateInputStream(DecodeOptions options) {
        var samples = this.jpxSamples?.Get();
        this.jpxSamples = null;
        if (samples != null && SelectsWholeImage(options, samples.GetDecodeResult().Parameters)) {
            options.IsFilterSubsampled = true;
            return samples;
        }
        return Stream.COSObject.CreateImageInputStream(options);
    }

    static bool SelectsWholeImage(DecodeOptions options, COSDictionary parameters) {
        var region = options.SourceRegion;
        return options.SubsamplingX == 1
            && options.SubsamplingY == 1
            && options.SubsamplingOffsetX == 0
            && options.SubsamplingOffsetY == 0
            && (region == default
                || region
                    == DrawingHelpers.RectangleI(
                        0,
                        0,
                        parameters.GetInt(COSName.Width),
                        parameters.GetInt(COSName.Height)
                    )
            );
    }

    public Stream CreateInputStream(IList<string> stopFilters) {
        return Stream.CreateInputStream(stopFilters);
    }

    public bool IsEmpty => Stream.COSObject.Length == 0;

    public int Height {
        get {
            InitJPXValues();
            return COSObject.GetInt(COSName.Height);
        }
        set => COSObject.SetInt(COSName.Height, value);
    }

    public int Width {
        get {
            InitJPXValues();
            return COSObject.GetInt(COSName.Width);
        }
        set => COSObject.SetInt(COSName.Width, value);
    }

    public bool Interpolate {
        get => COSObject.GetBoolean(COSName.Interpolate, false);
        set => COSObject.SetBoolean(COSName.Interpolate, value);
    }

    public COSArray Decode {
        get => COSObject.GetCOSArray(COSName.Decode);
        set => COSObject.SetItem(COSName.Decode, value);
    }

    public bool IsStencil {
        get => COSObject.GetBoolean(COSName.ImageMask, false);
        set => COSObject.SetBoolean(COSName.ImageMask, value);
    }

    public string Suffix {
        get {
            var filters = Stream.Filters;
            if (filters.Count == 0) {
                return "png";
            } else {
                if (filters.Contains(COSName.DctDecode)) {
                    return "jpg";
                } else {
                    if (filters.Contains(COSName.JpxDecode)) {
                        return "jpx";
                    } else {
                        if (filters.Contains(COSName.CcittfaxDecode)) {
                            return "tiff";
                        } else {
                            if (filters.Contains(COSName.FlateDecode)
                                || filters.Contains(COSName.LzwDecode)
                                || filters.Contains(COSName.RunLengthDecode)
                            ) {
                                return "png";
                            } else {
                                if (filters.Contains(COSName.Jbig2Decode)) {
                                    return "jb2";
                                } else {
                                    LOG.LogWarning(
                                        "getSuffix() returns null, filters: {Filters}",
                                        filters
                                    );
                                    return null;
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    public PDPropertyList OptionalContent {
        get {
            var optionalContent = COSObject.GetCOSDictionary(COSName.Oc);
            return optionalContent != null
                ? PDPropertyList.Create(optionalContent)
                : (PDPropertyList)null;
        }
        set => COSObject.SetItem(COSName.Oc, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;

    COSDictionary IPDImage.COSObject => COSObject;
}
