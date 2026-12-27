// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public interface IPaint {
    internal IPaintContext CreateContext(
        ColorModel colorModel,
        SKRectI deviceBounds,
        SKRect userBounds,
        SKMatrix transform,
        RenderingHints hints
    );

    int Transparency { get; }
}

interface IPaintContext : IDisposable {
    ColorModel ColorModel { get; }
    Raster GetRaster(int x, int y, int width, int height);
}
