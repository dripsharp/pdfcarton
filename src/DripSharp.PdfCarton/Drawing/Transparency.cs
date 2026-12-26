// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public static class Transparency {
    public const int OPAQUE = 1;
    public const int BITMASK = 2;
    public const int TRANSLUCENT = 3;
}
