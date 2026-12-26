// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Runtime.InteropServices;
using System.Threading;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// An image's pixel array pinned and wrapped in a Skia bitmap (and a canvas
// on request) until Dispose, which releases the bitmap and canvas before it
// unpins the array. Compat disposes every lease before returning, except a
// Graphics2D's, which lives until Graphics2D.dispose(). A lease left
// undisposed (an undisposed Graphics2D) is finalized at the first collection
// after it became unreachable, which releases the canvas and unpins the
// array, so the next collection can free the pixels.
internal sealed class PixelLease : IDisposable
{
    private GCHandle handle;
    private SKCanvas? canvas;
    private int disposed;

    internal PixelLease(Bitmap image)
    {
        Image = image;
        var pixels = image.Storage;
        handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        Bitmap = new SKBitmap();
        if (!Bitmap.InstallPixels(image.Info, handle.AddrOfPinnedObject(), image.RowBytes))
        {
            Dispose();
            throw new InvalidOperationException("Unable to wrap the image's pixels.");
        }
    }

    internal Bitmap Image { get; }
    internal SKBitmap Bitmap { get; }
    internal SKCanvas Canvas => canvas ??= new SKCanvas(Bitmap);

    public void Dispose()
    {
        Release();
        GC.SuppressFinalize(this);
    }

    ~PixelLease() => Release();

    private void Release()
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0) return;
        canvas?.Dispose();
        Bitmap?.Dispose();
        if (handle.IsAllocated) handle.Free();
    }
}
