// Mechanically translated from: org/apache/pdfbox/rendering/ImageType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.Rendering;

public enum ImageType {
    Binary,
    Gray,
    Rgb,
    Argb,
    Bgr,
}

static class ImageTypeExtensions {
    internal static int ToBufferedImageType(this ImageType type) => type switch {
        ImageType.Binary => DrawingHelpers.TYPE_BYTE_BINARY,
        ImageType.Gray => DrawingHelpers.TYPE_BYTE_GRAY,
        ImageType.Rgb => DrawingHelpers.TYPE_INT_RGB,
        ImageType.Argb => DrawingHelpers.TYPE_INT_ARGB,
        ImageType.Bgr => DrawingHelpers.TYPE_3BYTE_BGR,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };
}
