// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.IO;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton;

/// <summary>
/// Settings for the whole process. They can be changed at any time, from any
/// thread, and apply to every document.
/// </summary>
public static class PdfCartonSettings
{
    /// <summary>
    /// The value <see cref="MaxImagePixels"/> starts with: 180 million, enough
    /// for a page of A4 scanned at 1200 dpi or of A0 at 300 dpi.
    /// </summary>
    public const long DefaultMaxImagePixels = 180_000_000;

    /// <summary>
    /// The value <see cref="MaxPagePixels"/> starts with: 180 million, enough
    /// for an A0 page at 300 dpi.
    /// </summary>
    public const long DefaultMaxPagePixels = 180_000_000;

    /// <summary>The value <see cref="MaxDecodedStreamBytes"/> starts with: 100 million.</summary>
    public const long DefaultMaxDecodedStreamBytes = 100_000_000;

    private const long NoLimit = long.MaxValue;

    // Data that expands less than this is not taken for an attack.
    private const int NormalExpansion = 20;

    private static volatile ILoggerFactory? loggerFactory;
    private static long maxImagePixels = DefaultMaxImagePixels;
    private static long maxPagePixels = DefaultMaxPagePixels;
    private static long maxDecodedStreamBytes = DefaultMaxDecodedStreamBytes;

    /// <summary>
    /// Where PdfCarton's log messages go, such as the reason an image or a font
    /// in a damaged file was skipped. Null, the default, discards them. The
    /// category of a message is the full name of the class that logs it.
    /// Set this back to null before disposing the factory.
    /// </summary>
    public static ILoggerFactory? LoggerFactory
    {
        get => loggerFactory;
        set => loggerFactory = value;
    }

    /// <summary>
    /// The most pixels (width times height) an image inside a PDF may have, or
    /// null for no limit. A file of a few hundred bytes can declare an image
    /// that takes gigabytes to decode. An image at the default limit can take
    /// about 2 GB, so set a lower one if files come from people you do not
    /// trust and memory is short.
    /// </summary>
    /// <remarks>
    /// Reading a larger image throws an <see cref="IOException"/>. Rendering a
    /// page leaves the image out, logs a warning and draws the rest. The limit
    /// does not apply to the rendered page: see <see cref="MaxPagePixels"/>.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static long? MaxImagePixels
    {
        get => Get(ref maxImagePixels);
        set => Set(ref maxImagePixels, value);
    }

    /// <summary>
    /// The most pixels (width times height) a page may be rendered to, or null
    /// for no limit of our own. Rendering a larger one throws an
    /// <see cref="IOException"/>. A PDF states the size of its pages, so a tiny
    /// file can ask for a huge picture. A pixel takes up to 4 bytes.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static long? MaxPagePixels
    {
        get => Get(ref maxPagePixels);
        set => Set(ref maxPagePixels, value);
    }

    /// <summary>
    /// The most bytes a compressed stream in a PDF may decode to, or null for no
    /// limit. A few megabytes can decode to gigabytes. Page contents made of
    /// several streams count as one.
    /// </summary>
    /// <remarks>
    /// Two things may exceed it: a stream may always decode to 20 times its
    /// compressed size, so large attachments still open, and an image to what its
    /// width and height need on top, since <see cref="MaxImagePixels"/> limits those.
    /// Reading a larger stream throws an <see cref="IOException"/>. Rendering a
    /// page leaves out what is over the limit, logs a warning and draws the rest.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static long? MaxDecodedStreamBytes
    {
        get => Get(ref maxDecodedStreamBytes);
        set => Set(ref maxDecodedStreamBytes, value);
    }

    private static long? Get(ref long setting)
    {
        var value = Interlocked.Read(ref setting);
        return value == NoLimit ? null : value;
    }

    private static void Set(ref long setting, long? value)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(value), value, "The limit must be positive, or null for no limit.");
        Interlocked.Exchange(ref setting, value ?? NoLimit);
    }

    /// <summary>What a stream may decode to; long.MaxValue when there is no limit.</summary>
    internal static long AllowedDecodedBytes(long encodedLength) =>
        Math.Max(Interlocked.Read(ref maxDecodedStreamBytes), encodedLength * NormalExpansion);

    internal static bool IsImageSizeAllowed(long width, long height) =>
        width <= Interlocked.Read(ref maxImagePixels) / height;

    /// <summary>Throws when a page of this size is over the limit.</summary>
    internal static void CheckPageSize(long width, long height)
    {
        var limit = Interlocked.Read(ref maxPagePixels);
        if (width > limit / height)
            throw new LimitExceededException(FormattableString.Invariant(
                $"Page of {width}x{height} pixels is over the limit of {limit} pixels; use a smaller scale, or raise {nameof(PdfCartonSettings)}.{nameof(MaxPagePixels)} to allow it."));
    }

    /// <summary>Throws when an image of this size is over the limit.</summary>
    internal static void CheckImageSize(long width, long height)
    {
        if (width <= 0 || height <= 0)
            return;
        var limit = Interlocked.Read(ref maxImagePixels);
        if (width > limit / height)
            throw new LimitExceededException(FormattableString.Invariant(
                $"Image of {width}x{height} pixels is over the limit of {limit} pixels; raise {nameof(PdfCartonSettings)}.{nameof(MaxImagePixels)} to allow it."));
    }
}

/// <summary>Tells going over a limit from other errors in a file.</summary>
internal sealed class LimitExceededException(string message) : IOException(message);
