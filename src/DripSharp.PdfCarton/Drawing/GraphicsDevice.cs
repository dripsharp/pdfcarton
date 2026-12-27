// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

sealed class DisplayMode {
    internal DisplayMode(int bitDepth) {
        BitDepth = bitDepth;
    }

    public int BitDepth { get; }
}

sealed class GraphicsDevice {
    public const int TYPE_RASTER_SCREEN = 0;
    public const int TYPE_PRINTER = 1;

    readonly DisplayMode displayMode;

    internal GraphicsDevice(int bitDepth) {
        displayMode = new DisplayMode(bitDepth);
    }

    public DisplayMode DisplayMode => displayMode;
    public int Type => TYPE_RASTER_SCREEN;
}

sealed class GraphicsConfiguration {
    readonly GraphicsDevice device;

    internal GraphicsConfiguration(int bitDepth) {
        device = new GraphicsDevice(bitDepth);
    }

    public GraphicsDevice Device => device;
}

sealed class GraphicsFont {
    public GraphicsFont(float size = 12f) => Size = size;

    public float Size { get; }
}
