// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/PDInlineImage.java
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
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public sealed class PDInlineImage : IPDImage {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDInlineImage));

    readonly COSDictionary parameters = null;

    readonly PDResources resources = null;

    readonly byte[] rawData = null;

    readonly byte[] decodedData = null;

    public PDInlineImage(COSDictionary parameters, byte[] data, PDResources resources) {
        this.parameters = parameters;
        this.resources = resources;
        this.rawData = data;
        this.decodedData = ApplyFilters(Array.Empty<string>(), out var decodeResult);
        if (decodeResult != null) {
            parameters.AddAll(decodeResult.Parameters);
        }
    }

    /// <summary>
    /// Decodes the image up to the first of these filters. Like <see cref="Filter"/> does for a stream,
    /// it applies a filter only once: each copies up to 100 MB, and a name takes just a few bytes.
    /// </summary>
    byte[] ApplyFilters(IList<string> stopFilters, out DecodeResult result) {
        result = null;
        var data = this.rawData;
        var filters = Filters;
        var applied = new HashSet<Filter>();
        var duplicates = false;
        for (int i = 0; i < filters.Count; i++) {
            if (stopFilters.Contains(filters[i])) {
                break;
            }
            var filter = FilterFactory.Instance.GetFilter(filters[i]);
            // PDF does not allow these here, and preflight has no time limit for them.
            if (filter is JBIG2Filter or JPXFilter) {
                throw new LimitExceededException(
                    $"Inline image uses {filters[i]}, which is only allowed in an image XObject"
                );
            }
            if (!applied.Add(filter)) {
                duplicates = true;
                continue;
            }
            PageBudget.Check();
            var decoded = new JavaByteArrayOutputStream(data.Length);
            // The index is that in the whole list, as in the list of parameters.
            result = filter.Decode(
                JavaCompat.NewMemoryStream(data),
                DecodeLimit.Limit(
                    new TimedOutputStream(decoded),
                    this.rawData.Length,
                    DecodeLimit.ImageBytes(this.parameters)
                ),
                this.parameters,
                i
            );
            data = decoded.ToArray();
        }
        if (duplicates) {
            LOG.LogWarning("Removed duplicated filter entries");
        }
        return data;
    }

    public COSDictionary COSObject => this.parameters;

    public int BitsPerComponent {
        get {
            if (IsStencil) {
                return 1;
            } else {
                return this.parameters.GetInt(COSName.Bpc, COSName.BitsPerComponent, -1);
            }
        }
        set => this.parameters.SetInt(COSName.Bpc, value);
    }

    public PDColorSpace ColorSpace {
        get {
            var cs = this.parameters.GetDictionaryObject(COSName.Cs, COSName.Colorspace);
            if (cs != null) {
                return CreateColorSpace(cs);
            } else {
                if (IsStencil) {
                    return PDDeviceGray.Instance;
                } else {
                    throw new IOException("could not determine inline image color space");
                }
            }
        }
        set {
            COSBase @base = null;
            if (value != null) {
                @base = value.COSObject;
            }
            this.parameters.SetItem(COSName.Cs, @base);
        }
    }

    COSBase ToLongName(COSBase cs) {
        if (COSName.Rgb.Equals(cs)) {
            return COSName.Devicergb;
        }
        if (COSName.Cmyk.Equals(cs)) {
            return COSName.Devicecmyk;
        }
        if (COSName.G.Equals(cs)) {
            return COSName.Devicegray;
        }
        return cs;
    }

    PDColorSpace CreateColorSpace(COSBase cs) {
        if (cs is COSName) {
            return PDColorSpace.Create(ToLongName(cs), this.resources);
        }
        if (cs is COSArray && ((COSArray)cs).Count > 1) {
            var srcArray = (COSArray)cs;
            var csType = srcArray.Get(0);
            if (COSName.I.Equals(csType) || COSName.Indexed.Equals(csType)) {
                var dstArray = new COSArray();
                dstArray.AddAll(srcArray);
                dstArray.Set(0, COSName.Indexed);
                dstArray.Set(1, ToLongName(srcArray.Get(1)));
                return PDColorSpace.Create(dstArray, this.resources);
            }
            throw new IOException($"Illegal type of inline image color space: {csType?.ShortText}");
        }
        throw new IOException($"Illegal type of object for inline image color space: {cs?.ShortText}");
    }

    public int Height {
        get => this.parameters.GetInt(COSName.H, COSName.Height, -1);
        set => this.parameters.SetInt(COSName.H, value);
    }

    public int Width {
        get => this.parameters.GetInt(COSName.W, COSName.Width, -1);
        set => this.parameters.SetInt(COSName.W, value);
    }

    public bool Interpolate {
        get => this.parameters.GetBoolean(COSName.I, COSName.Interpolate, false);
        set => this.parameters.SetBoolean(COSName.I, value);
    }

    public IList<string> Filters {
        get {
            var filters = this.parameters.GetDictionaryObject(COSName.F, COSName.Filter);
            if (filters is COSName) {
                var name = (COSName)filters;
                return JavaCompat.ListOf(name.Value);
            } else {
                if (filters is COSArray) {
                    return ((COSArray)filters).ToCOSNameStringList();
                }
            }
            return Array.Empty<string>();
        }
        set {
            COSBase obj = COSArray.OfCOSNames(value);
            this.parameters.SetItem(COSName.F, obj);
        }
    }

    public COSArray Decode {
        get {
            var decode = this.parameters.GetDictionaryObject(COSName.D, COSName.Decode);
            if (decode is COSArray) {
                return (COSArray)decode;
            }
            return null;
        }
        set => this.parameters.SetItem(COSName.D, value);
    }

    public bool IsStencil {
        get => this.parameters.GetBoolean(COSName.Im, COSName.ImageMask, false);
        set => this.parameters.SetBoolean(COSName.Im, value);
    }

    public Stream CreateInputStream() {
        return JavaCompat.NewMemoryStream(this.decodedData);
    }

    public Stream CreateInputStream(DecodeOptions options) {
        return CreateInputStream();
    }

    public Stream CreateInputStream(IList<string> stopFilters) {
        return JavaCompat.NewMemoryStream(ApplyFilters(stopFilters, out _));
    }

    public bool IsEmpty => this.decodedData.Length == 0;

    public byte[] Data => this.decodedData;

    public Bitmap Image => SampledImageReader.GetRGBImage(this, (COSArray)null);

    public Bitmap GetImage(SKRectI region, int subsampling) {
        return SampledImageReader.GetRGBImage(this, region, subsampling, (COSArray)null);
    }

    public Raster RawRaster => SampledImageReader.GetRawRaster(this);

    public Bitmap RawImage => ColorSpace.ToRawImage(RawRaster);

    public Bitmap GetStencilImage(IPaint paint) {
        if (!IsStencil) {
            throw new InvalidOperationException("Image is not a stencil");
        }
        return SampledImageReader.GetStencilImage(this, paint);
    }

    public string Suffix {
        get {
            var filters = Filters;
            if (filters == null || filters.Count == 0) {
                return "png";
            }
            if (filters.Contains(COSName.DctDecode.Value)
                || filters.Contains(COSName.DctDecodeAbbreviation.Value)
            ) {
                return "jpg";
            }
            if (filters.Contains(COSName.CcittfaxDecode.Value)
                || filters.Contains(COSName.CcittfaxDecodeAbbreviation.Value)
            ) {
                return "tiff";
            }
            return "png";
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;

    /// <summary>
    /// Checks the time of the page as a filter writes. IOUtils.Copy must not do that for every stream:
    /// an object or a font that is loaded for a page is kept, and would stay missing in the document.
    /// </summary>
    sealed class TimedOutputStream(Stream output) : OutputStream {
        const int Interval = 1 << 16;

        int sinceCheck;

        internal override void Write(int value) {
            Count(1);
            output.WriteByte((byte)value);
        }

        public override void Write(byte[] buffer, int offset, int count) {
            Count(count);
            output.Write(buffer, offset, count);
        }

        public override void Flush() => output.Flush();

        void Count(int count) {
            this.sinceCheck += Math.Min(count, Interval);
            if (this.sinceCheck >= Interval) {
                this.sinceCheck = 0;
                PageBudget.Check();
            }
        }
    }
}
