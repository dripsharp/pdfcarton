// Mechanically translated from: org/apache/pdfbox/filter/DecodeResult.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.Filters;

public sealed class DecodeResult {
    readonly COSDictionary parameters = null;

    PDJPXColorSpace colorSpace = null;

    Bitmap smask = null;

    internal DecodeResult(COSDictionary parameters) {
        this.parameters = parameters;
    }

    internal DecodeResult(COSDictionary parameters, PDJPXColorSpace colorSpace) {
        this.parameters = parameters;
        this.colorSpace = colorSpace;
    }

    public static DecodeResult CreateDefault() {
        return new DecodeResult(new COSDictionary());
    }

    public COSDictionary Parameters => this.parameters;

    public PDJPXColorSpace JPXColorSpace => this.colorSpace;

    internal void SetColorSpace(PDJPXColorSpace colorSpace) {
        this.colorSpace = colorSpace;
    }

    public Bitmap JPXSMask {
        get => this.smask;
        internal set => this.smask = value;
    }
}
