// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/image/PDImage.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public interface IPDImage : ICOSObjectable {
    public Bitmap Image { get; }

    public Raster RawRaster { get; }

    public Bitmap RawImage { get; }

    public Bitmap GetImage(SKRectI region, int subsampling);

    public Bitmap GetStencilImage(IPaint paint);

    public Stream CreateInputStream();

    public Stream CreateInputStream(IList<string> stopFilters);

    public Stream CreateInputStream(DecodeOptions options);

    public bool IsEmpty { get; }

    public bool IsStencil { get; set; }

    public int BitsPerComponent { get; set; }

    public PDColorSpace ColorSpace { get; set; }

    public int Height { get; set; }

    public int Width { get; set; }

    public COSArray Decode { get; set; }

    public bool Interpolate { get; set; }

    public string Suffix { get; }

    public new COSDictionary COSObject { get; }
}
