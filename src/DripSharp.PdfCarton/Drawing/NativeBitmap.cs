// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// A Skia bitmap compat makes for the length of one call (a snapshot, or a
// colour-converted copy to read): Java images are PdfCartonImages, whose
// pixels are managed arrays. Its pixels are native memory compat allocates
// (NativePixels), which reports its bytes as GC memory pressure and counts
// them in NativeBytes until Skia releases the pixels: when the bitmap is
// disposed or finalized and no canvas or image still shares them.
internal sealed class NativeBitmap : SKBitmap
{
    // Native pixel memory for one bitmap, zeroed as Skia's own allocation is.
    // Its bytes stay in NativeBytes and in the GC's memory pressure until
    // Skia releases the pixels, which a canvas or image sharing them delays
    // past the bitmap's disposal.
    private sealed class NativePixels
    {
        private static readonly byte[] Zeros = new byte[16384];
        private readonly long bytes;
        private int released;

        internal NativePixels(long bytes)
        {
            Address = Marshal.AllocHGlobal(new IntPtr(bytes));
            this.bytes = bytes;
            for (long offset = 0; offset < bytes; offset += Zeros.Length)
                Marshal.Copy(Zeros, 0, new IntPtr(Address.ToInt64() + offset),
                    (int)Math.Min(Zeros.Length, bytes - offset));
            Interlocked.Add(ref nativeBytes, bytes);
            GC.AddMemoryPressure(bytes);
        }

        internal IntPtr Address { get; }

        internal void Release()
        {
            if (Interlocked.Exchange(ref released, 1) != 0) return;
            Marshal.FreeHGlobal(Address);
            Interlocked.Add(ref nativeBytes, -bytes);
            GC.RemoveMemoryPressure(bytes);
        }
    }

    private static readonly SKBitmapReleaseDelegate ReleaseNativePixels =
        (_, context) => ((NativePixels)context).Release();

    // Installs zeroed native pixels for info (see NativePixels); false when
    // Skia refuses them, which releases them. Like Skia's own allocation it
    // refuses a buffer over int.MaxValue bytes, whose offsets Skia's CPU
    // paths compute as signed 32-bit values.
    private bool TryInstallNativePixels(SKImageInfo info)
    {
        var bytes = (long)info.RowBytes * info.Height;
        if (bytes <= 0) return TryAllocPixels(info);
        if (bytes > int.MaxValue) return false;
        var pixels = new NativePixels(bytes);
        try
        {
            // Skia calls the release delegate on failure too.
            return InstallPixels(info, pixels.Address, info.RowBytes, ReleaseNativePixels, pixels);
        }
        catch
        {
            // Thrown before Skia took the pixels (preparing the callback):
            // no release callback will run. Release is idempotent.
            pixels.Release();
            throw;
        }
    }

    private static long liveCount;
    private static long outstandingBytes;
    private static long nativeBytes;
    private readonly long pixelBytes;
    private int registered;

    internal NativeBitmap(SKImageInfo info)
    {
        pixelBytes = (long)info.RowBytes * info.Height;
        Interlocked.Add(ref outstandingBytes, pixelBytes);
        Interlocked.Increment(ref liveCount);
        registered = 1;
        bool installed;
        try
        {
            installed = TryInstallNativePixels(info);
        }
        catch
        {
            Dispose();
            throw;
        }
        if (!installed)
        {
            Dispose();
            throw new System.ArgumentException("Unable to allocate pixels for the bitmap.", nameof(info));
        }
    }

    // Compat bitmaps not yet disposed or finalized, and the bytes of the
    // pixel memory they hold.
    internal static long LiveCount => Interlocked.Read(ref liveCount);
    internal static long OutstandingBytes => Interlocked.Read(ref outstandingBytes);

    // The native pixel memory compat allocated for bitmaps that Skia has not
    // released yet: unlike OutstandingBytes it counts per allocation, so
    // pixels a canvas or image still shares after their bitmap was disposed
    // or finalized stay counted.
    internal static long NativeBytes => Interlocked.Read(ref nativeBytes);

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (Interlocked.Exchange(ref registered, 0) != 1) return;
        Interlocked.Add(ref outstandingBytes, -pixelBytes);
        Interlocked.Decrement(ref liveCount);
    }
}
