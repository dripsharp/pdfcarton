// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using DripSharp.PdfCarton;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>
/// Limits the memory for decoding one JBIG2 image. A few bytes can ask for a bitmap of
/// the largest size, or for millions of tiny ones. What is taken counts until the end of
/// the segment, unless it is released before that or kept for later segments.
/// It also limits the work, which only ever adds up: pixels can be decoded from no data at
/// all, any number of times. Unlike <see cref="PageBudget" />, that holds outside a page too.
/// </summary>
sealed class Jbig2Memory {
    /// <summary>A place in a list of symbols, and what decoding needs for each.</summary>
    internal const int SymbolReference = 16;

    // The objects of a bitmap besides its pixels, and its place in a list.
    const int BitmapObjects = 80;

    // Enough for the symbols of any page, however small the largest image may be.
    const long Least = 16 << 20;

    // Work is counted in pixels. Clearing or copying eight bytes is far less than one.
    const int BytesPerPixel = 8;

    readonly long limit;
    readonly long workLimit;
    long work;
    long used;
    long kept;

    // Four of the largest image: the page, a region, the one it changes, and the symbols.
    // As many pixels as fit in that may be decoded.
    internal Jbig2Memory() {
        limit = PdfCartonSettings.MaxImagePixels is { } pixels
            ? Math.Max(Least, pixels / 8 * 4)
            : long.MaxValue;
        workLimit = limit > long.MaxValue / 8 ? long.MaxValue : limit * 8;
    }

    internal static long BitmapSize(int width, int height) =>
        BitmapObjects + ((long)width + 7) / 8 * height;

    /// <summary>Throws when there is no room for this many bytes.</summary>
    internal void Require(long bytes) {
        if (bytes > limit - used) {
            throw new LimitExceededException(
                FormattableString.Invariant(
                    $"JBIG2 image needs more than {limit} bytes of memory to decode; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxImagePixels)} to allow it."
                )
            );
        }
    }

    /// <summary>Call this before allocating.</summary>
    internal void Take(long bytes) {
        Require(bytes);
        used += bytes;
        Work(bytes / BytesPerPixel);
    }

    /// <summary>Call this before decoding this many pixels, or before work that takes as long.</summary>
    internal void Work(long pixels) {
        if (pixels > workLimit - work) {
            throw new LimitExceededException(
                FormattableString.Invariant(
                    $"JBIG2 image needs more work to decode than {workLimit} pixels; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxImagePixels)} to allow it."
                )
            );
        }
        work += pixels;
    }

    internal void Release(long bytes) => used -= bytes;

    /// <summary>Makes bytes that were taken outlast the segment, or no longer if negative.</summary>
    internal void Keep(long bytes) => kept += bytes;

    /// <summary>Releases everything that is not kept.</summary>
    internal void EndSegment() => used = kept;
}
