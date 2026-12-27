// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

class SampleModel {
    internal SampleModel() { }
}

sealed class MultiPixelPackedSampleModel : SampleModel {
    internal MultiPixelPackedSampleModel(int pixelBitStride) => PixelBitStride = pixelBitStride;

    public int PixelBitStride { get; }
}
