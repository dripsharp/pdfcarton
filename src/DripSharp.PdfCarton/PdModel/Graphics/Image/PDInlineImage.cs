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
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public sealed class PDInlineImage : IPDImage {
    readonly COSDictionary parameters = null;

    readonly PDResources resources = null;

    readonly byte[] rawData = null;

    readonly byte[] decodedData = null;

    public PDInlineImage(COSDictionary parameters, byte[] data, PDResources resources) {
        this.parameters = parameters;
        this.resources = resources;
        this.rawData = data;
        DecodeResult decodeResult = null;
        var filters = Filters;
        if (filters.Count == 0) {
            this.decodedData = data;
        } else {
            var @in = JavaCompat.NewMemoryStream(data);
            var @out = new JavaByteArrayOutputStream(data.Length);
            Stream limited;
            var imageBytes = DecodeLimit.ImageBytes(parameters);
            byte[] ba = null;
            for (int i = 0; i < filters.Count; i++) {
                JavaCompat.ResetMemoryStream(@out);
                var filter = FilterFactory.Instance.GetFilter(filters[i]);
                limited = DecodeLimit.Limit(@out, data.Length, imageBytes);
                decodeResult = filter.Decode(@in, limited, parameters, i);
                ba = @out.ToArray();
                @in = JavaCompat.NewMemoryStream(ba);
            }
            this.decodedData = ba;
        }
        if (decodeResult != null) {
            parameters.AddAll(decodeResult.Parameters);
        }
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
            throw new IOException($"Illegal type of inline image color space: {csType}");
        }
        throw new IOException($"Illegal type of object for inline image color space: {cs}");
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
        var filters = Filters;
        var @in = JavaCompat.NewMemoryStream(this.rawData);
        var @out = new JavaByteArrayOutputStream(this.rawData.Length);
        for (int i = 0; i < filters.Count; i++) {
            if (stopFilters.Contains(filters[i])) {
                break;
            }
            var filter = FilterFactory.Instance.GetFilter(filters[i]);
            JavaCompat.ResetMemoryStream(@out);
            filter.Decode(
                @in,
                DecodeLimit.Limit(
                    @out,
                    this.rawData.Length,
                    DecodeLimit.ImageBytes(this.parameters)
                ),
                this.parameters,
                i
            );
            @in = JavaCompat.NewMemoryStream(@out.ToArray());
        }
        return @in;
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
}
