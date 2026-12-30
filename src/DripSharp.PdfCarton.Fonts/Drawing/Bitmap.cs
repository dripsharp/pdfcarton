// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Runtime.InteropServices;
using System.Threading;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// A java.awt.image.BufferedImage (also java.awt.Image, RenderedImage and
// RenderableImage). As in Java, its pixels are a plain array on the managed
// heap: it has no finalizer, owns no native object and needs no disposal, so
// an image code drops is collected like any other garbage. Its layout is that
// of a Skia raster with minimal row bytes and no colour space. Compat code
// that draws into or reads the image through Skia wraps the pinned array in a
// Skia bitmap for that call only (Lease) and releases the wrapper before it
// returns; a Graphics2D over the image keeps its lease until dispose().
public sealed class Bitmap {
    Array? pixels;

    // Set by RenderOnFirstUse until the render ran, with the lock it runs
    // under and the thread running it.
    volatile Action<Bitmap>? pendingRender;
    object? pendingRenderGate;
    int pendingRenderThread;

    // An image of info's size and pixel format (its colour space is not
    // kept), all zero (transparent black), allocated on first access. Gray
    // images keep one byte per pixel, others whole ints, which for a
    // little-endian straight BGRA image are Java's packed 0xAARRGGBB pixels.
    public Bitmap(SKImageInfo info) : this(info, tracked: true) { }

    // tracked: false for a compat-internal intermediate no Java code holds,
    // which Tracked leaves out.
    internal Bitmap(SKImageInfo info, bool tracked) {
        if (info.Width <= 0 || info.Height <= 0) {
            throw new ArgumentException("Image dimensions must be positive.", nameof(info));
        }
        Width = info.Width;
        Height = info.Height;
        ColorType = info.ColorType;
        AlphaType = info.AlphaType;
        BytesPerPixel = info.BytesPerPixel;
        RowBytes = info.RowBytes;
        ByteCount = (long)RowBytes * Height;
        // Skia's CPU paths compute pixel offsets as signed 32-bit values.
        if (BytesPerPixel <= 0 || ByteCount > int.MaxValue) {
            throw new ArgumentException("Unsupported image size or pixel format.", nameof(info));
        }
        if (tracked && Tracked is { } list) {
            lock (list) {
                // Drops the collected images now and then, so the list stays
                // about as long as the images still reachable.
                if (list.Count >= 1024 && (list.Count & (list.Count - 1)) == 0) {
                    list.RemoveAll(reference => !reference.IsAlive);
                }
                list.Add(new WeakReference(this));
            }
        }
    }

    // Tests only: when set, every image made from then on (but compat-internal
    // intermediates) is recorded weakly, so a test can count the images (and
    // pixel bytes) still reachable.
    internal static System.Collections.Generic.List<WeakReference>? Tracked;

    public int Width { get; }
    public int Height { get; }
    internal SKColorType ColorType { get; }
    internal SKAlphaType AlphaType { get; }
    internal int BytesPerPixel { get; }

    // The bytes from the start of one row of PixelBytes to the next.
    public int RowBytes { get; }
    internal long ByteCount { get; }

    // The size and pixel format of PixelBytes.
    public SKImageInfo Info => new(Width, Height, ColorType, AlphaType);

    // Set by compat when Java code holds the pixel array itself
    // (DataBufferInt/DataBufferByte.getData() returning the image's storage).
    internal bool IntBacked { get; set; }
    internal bool ByteBacked { get; set; }

    // The pixel array, allocated on first use; a due deferred render runs
    // first (except when called from inside it).
    internal Array Storage {
        get {
            if (pendingRender is not null) {
                RunPendingRender();
            }
            var current = Volatile.Read(ref pixels);
            if (current is not null) {
                return current;
            }
            Array created = ColorType == SKColorType.Gray8 && RowBytes == Width
                ? new byte[ByteCount]
                : new int[(ByteCount + sizeof(int) - 1) / sizeof(int)];
            return Interlocked.CompareExchange(ref pixels, created, null) ?? created;
        }
    }

    internal bool HasPixels => Volatile.Read(ref pixels) is not null;

    // The pixel bytes, row by row (RowBytes apart).
    internal Span<byte> PixelSpan => Storage switch {
        int[] ints => MemoryMarshal.AsBytes(ints.AsSpan()).Slice(0, (int)ByteCount),
        byte[] bytes => bytes,
        _ => throw new InvalidOperationException("Unknown pixel storage."),
    };

    // The image's own pixels, not a copy: row by row from the top, RowBytes
    // apart, in the format of Info. Drawing on the image changes them.
    public ReadOnlySpan<byte> PixelBytes => PixelSpan;

    // The int array of an int-backed image, the byte array of a
    // byte-backed one, else null.
    internal int[]? IntPixels => IntBacked ? Storage as int[] : null;
    internal byte[]? BytePixels => ByteBacked ? Storage as byte[] : null;

    // Defers render (run under a lock on gate) to the first access of the
    // pixels, so an image only read through its raster never holds any.
    internal void RenderOnFirstUse(object gate, Action<Bitmap> render) {
        pendingRenderGate = gate;
        pendingRender = render;
    }

    // Runs the deferred render now; false when none is due, or when called
    // from inside the render.
    internal bool RunPendingRender() {
        if (pendingRender is null
            || Volatile.Read(ref pendingRenderThread) == Environment.CurrentManagedThreadId
        ) {
            return false;
        }
        lock (pendingRenderGate!) {
            var render = pendingRender;
            if (render is null) {
                return true;
            }
            Volatile.Write(ref pendingRenderThread, Environment.CurrentManagedThreadId);
            try {
                render(this);
                pendingRender = null;
            } finally {
                Volatile.Write(ref pendingRenderThread, 0);
            }
            return true;
        }
    }

    // Fills every pixel with color as Skia erases. Pixels not allocated yet
    // are zero, which is already a transparent (or, gray, black) erase.
    internal void Erase(SKColor color) {
        if (!HasPixels
            && pendingRender is null
            && (color.Alpha == 0 && (uint)color == 0
                || ColorType == SKColorType.Gray8
                    && color.Red == 0
                    && color.Green == 0
                    && color.Blue == 0
            )
        ) {
            return;
        }
        using var lease = Lease();
        lease.Bitmap.Erase(color);
    }

    // Every pixel, row by row, as Skia reads it.
    internal SKColor[] Pixels {
        get {
            using var lease = Lease();
            return lease.Bitmap.Pixels;
        }
    }

    // One pixel as Skia reads and writes it.
    internal SKColor GetPixel(int x, int y) {
        using var lease = Lease();
        return lease.Bitmap.GetPixel(x, y);
    }

    internal void SetPixel(int x, int y, SKColor color) {
        using var lease = Lease();
        lease.Bitmap.SetPixel(x, y, color);
    }

    // Wraps the pinned pixels in a Skia bitmap until the lease is disposed.
    internal PixelLease Lease() => new(this);

    // A copy of the pixels as a new Skia bitmap the caller owns.
    public SKBitmap ToSKBitmap() {
        // Resolve the pixels first: a deferred render can throw, and must not
        // leave a native bitmap behind for the finalizer.
        var source = PixelSpan;
        var bitmap = new SKBitmap(Info);
        try {
            source.CopyTo(bitmap.GetPixelSpan());
            bitmap.NotifyPixelsChanged();
            return bitmap;
        } catch {
            bitmap.Dispose();
            throw;
        }
    }

    // The image encoded as PNG (or another format Skia encodes).
    public byte[] EncodePng() => Encode(SKEncodedImageFormat.Png, 100);

    public byte[] Encode(SKEncodedImageFormat format, int quality) {
        using var lease = Lease();
        using var pixmap = lease.Bitmap.PeekPixels();
        using var data = pixmap?.Encode(format, quality)
            ?? throw new InvalidOperationException($"Unable to encode the image as {format}.");
        return data.ToArray();
    }

    // A copy of a Skia bitmap's pixels as an image, converted to straight
    // BGRA (Gray8 stays gray).
    public static Bitmap FromSKBitmap(SKBitmap bitmap) {
        if (bitmap is null) {
            throw new ArgumentNullException(nameof(bitmap));
        }
        var source = bitmap.Info;
        var image = new Bitmap(
            new SKImageInfo(
                source.Width,
                source.Height,
                source.ColorType == SKColorType.Gray8 ? SKColorType.Gray8 : SKColorType.Bgra8888,
                source.ColorType == SKColorType.Gray8 || source.AlphaType == SKAlphaType.Opaque
                    ? SKAlphaType.Opaque
                    : SKAlphaType.Unpremul
            )
        );
        using var lease = image.Lease();
        using var from = bitmap.PeekPixels();
        using var to = lease.Bitmap.PeekPixels();
        if (from is null || to is null || !from.ReadPixels(to)) {
            throw new InvalidOperationException("Unable to read the bitmap's pixels.");
        }
        return image;
    }
}
