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
public static class PdfCartonSettings {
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

    /// <summary>The value <see cref="MaxPageCharacters"/> starts with: 1 million.</summary>
    public const long DefaultMaxPageCharacters = 1_000_000;

    /// <summary>The value <see cref="MaxPages"/> starts with: 100 thousand.</summary>
    public const int DefaultMaxPages = 100_000;

    /// <summary>The value <see cref="MaxPageTime"/> starts with: 2 minutes.</summary>
    public static readonly TimeSpan DefaultMaxPageTime = TimeSpan.FromMinutes(2);

    const long NoLimit = long.MaxValue;

    // Data that expands less than this is not taken for an attack.
    const int NormalExpansion = 20;

    static volatile ILoggerFactory? loggerFactory;
    static long maxImagePixels = DefaultMaxImagePixels;
    static long maxPagePixels = DefaultMaxPagePixels;
    static long maxDecodedStreamBytes = DefaultMaxDecodedStreamBytes;
    static long maxPageCharacters = DefaultMaxPageCharacters;
    static long maxPageTicks = DefaultMaxPageTime.Ticks;
    static long maxPages = DefaultMaxPages;
    static volatile bool useFontCache = true;
    static volatile string? fontCacheDirectory;

    /// <summary>
    /// Where PdfCarton's log messages go, such as the reason an image or a font
    /// in a damaged file was skipped. Null, the default, discards them. The
    /// category of a message is the full name of the class that logs it.
    /// Set this back to null before disposing the factory.
    /// </summary>
    public static ILoggerFactory? LoggerFactory {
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
    /// It also applies to an image file that you make a <c>PDImageXObject</c> or a visible
    /// signature from, if its pixels have to be decoded. Many JPEG, PNG and fax files are
    /// added as they are. Preflight reports a larger thumbnail in the metadata as an error.
    /// A JBIG2 image is made of others. While it is decoded, all of them together may
    /// take the memory of four of the largest, at one bit per pixel, or 16 MB if that is more.
    /// Decoding them may take about as much work as decoding four of the largest, or 134
    /// million pixels if that is more.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static long? MaxImagePixels {
        get => Get(ref maxImagePixels);
        set => Set(ref maxImagePixels, value);
    }

    /// <summary>
    /// The most pixels (width times height) a page may be rendered to, or null
    /// for no limit of our own. Rendering a larger one throws an
    /// <see cref="IOException"/>. A PDF states the size of its pages, so a tiny
    /// file can ask for a huge picture. A pixel takes up to 4 bytes. Printing
    /// a page at a raster DPI renders it to a picture first, so the limit
    /// applies there too.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static long? MaxPagePixels {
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
    /// The appearances generated for the fields of a form may take this many bytes together, and
    /// <see cref="MaxPageTime"/>. If opening or merging the form generates them, the other fields keep
    /// the appearance they had, if any, a warning is logged, and <c>NeedAppearances</c> stays true.
    /// Flattening the form then throws an <see cref="IOException"/>. So does refreshing the appearances,
    /// importing values or setting one if that goes over a limit; the values set by then stay.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static long? MaxDecodedStreamBytes {
        get => Get(ref maxDecodedStreamBytes);
        set => Set(ref maxDecodedStreamBytes, value);
    }

    /// <summary>
    /// The longest that rendering a page, or extracting its text, may take, or null
    /// for no limit. A few hundred bytes can describe a page that would take years,
    /// such as forms that each draw the next one ten times. Most real pages take well
    /// under a second, but large function-based shadings can take many seconds, and
    /// more at a high resolution.
    /// </summary>
    /// <remarks>
    /// It also applies to <c>PDImageXObject.GetImage</c> and <c>Image</c> when they are called
    /// outside a page, for each image.
    /// Preflight has this time for each page, with its annotations and resources, and once for all
    /// form fields. It then leaves out the rest and reports a validation error, not an exception.
    /// Generating the appearances of a form's fields has this time once for all of them: see
    /// <see cref="MaxDecodedStreamBytes"/>.
    /// A page that takes longer ends with an <see cref="IOException"/>. The time is
    /// checked between steps, and a single step, such as filling one very long path or
    /// decoding one huge image, can take many seconds, so a page can run that much over.
    /// For a hard limit, run the work in a process you can end.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static TimeSpan? MaxPageTime {
        get => Get(ref maxPageTicks) is { } ticks ? TimeSpan.FromTicks(ticks) : null;
        set => Set(ref maxPageTicks, value?.Ticks);
    }

    /// <summary>
    /// The most characters text extraction may find on one page, or null for no limit.
    /// Going over it throws an <see cref="IOException"/>. The text of a page is kept
    /// in memory until the page ends, at a few hundred bytes per character, and a
    /// small file can repeat the same text any number of times.
    /// </summary>
    /// <remarks>
    /// Rendering counts only the characters that become part of the clipping path (text
    /// rendering modes 4 to 7), since it keeps their outlines. Those may also have no more
    /// than 5 million points together, or 5 for each character allowed if that is more.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static long? MaxPageCharacters {
        get => Get(ref maxPageCharacters);
        set => Set(ref maxPageCharacters, value);
    }

    /// <summary>
    /// The most pages a PDF may have, or null for no limit. Loading one with more
    /// throws an <see cref="IOException"/>. The other limits are for a single page, and
    /// a small file can list the same page any number of times.
    /// </summary>
    /// <remarks>
    /// Pages you add to a document yourself are not limited. A damaged file can hide
    /// how many pages it has; going through them then throws, instead of loading. One can
    /// also claim more pages than it has. Only those that exist count here, so it loads,
    /// and the document's NumberOfPages, which is what the file claims, can be over the limit.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public static int? MaxPages {
        get => (int?)Get(ref maxPages);
        set => Set(ref maxPages, value);
    }

    /// <summary>
    /// Whether to keep a list of the fonts of the system in a file, <c>.pdfbox.cache</c>, so that the next
    /// process does not have to read them all. True by default. Set <see cref="FontCacheDirectory"/> to
    /// choose where the file goes.
    /// </summary>
    /// <remarks>
    /// The fonts are looked up once in a process, the first time that a document needs a font that is not
    /// embedded, so set this before you open a document. Setting it later has no effect. When it is false,
    /// no such file is read or written, and each process reads the fonts again.
    /// </remarks>
    public static bool UseFontCache {
        get => useFontCache;
        set => useFontCache = value;
    }

    /// <summary>
    /// The directory of the font cache (see <see cref="UseFontCache"/>). Null, the default, means the
    /// profile of the user, or the temporary directory if the profile cannot be written to.
    /// </summary>
    /// <remarks>
    /// Set this before you open a document. The directory must exist. If it does not, or cannot be written
    /// to, a warning is logged and there is no cache: the file never goes to another place than the one you
    /// chose. Only people you trust should be able to write to it, because the file says which fonts there are.
    /// </remarks>
    /// <exception cref="ArgumentException">The path is empty or not valid.</exception>
    public static string? FontCacheDirectory {
        get => fontCacheDirectory;
        set => fontCacheDirectory = value == null ? null : Path.GetFullPath(value);
    }

    static long? Get(ref long setting) {
        var value = Interlocked.Read(ref setting);
        return value == NoLimit ? null : value;
    }

    static void Set(ref long setting, long? value) {
        if (value <= 0) {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                "The limit must be positive, or null for no limit."
            );
        }
        Interlocked.Exchange(ref setting, value ?? NoLimit);
    }

    /// <summary>What a stream may decode to; long.MaxValue when there is no limit.</summary>
    internal static long AllowedDecodedBytes(long encodedLength) =>
        Math.Max(Interlocked.Read(ref maxDecodedStreamBytes), encodedLength * NormalExpansion);

    /// <summary>What a page may take, in milliseconds; uint.MaxValue when there is no limit.</summary>
    internal static uint AllowedPageMilliseconds =>
        (uint)
            Math.Min(
                uint.MaxValue,
                Interlocked.Read(ref maxPageTicks) / TimeSpan.TicksPerMillisecond
            );

    /// <summary>How many pages a file may have; long.MaxValue when there is no limit.</summary>
    internal static long AllowedPages => Interlocked.Read(ref maxPages);

    internal static IOException TooManyPages() =>
        new LimitExceededException(
            FormattableString.Invariant(
                $"PDF has more than {AllowedPages} pages; raise {nameof(PdfCartonSettings)}.{nameof(MaxPages)} to allow it."
            )
        );

    /// <summary>Throws when a page has more characters than allowed.</summary>
    internal static void CheckPageCharacters(long characters) {
        var limit = Interlocked.Read(ref maxPageCharacters);
        if (characters > limit) {
            throw new PageLimitException(
                FormattableString.Invariant(
                    $"Page has more than {limit} characters; raise {nameof(PdfCartonSettings)}.{nameof(MaxPageCharacters)} to allow it."
                )
            );
        }
    }

    // An "a" of Helvetica has about 70 points, and a glyph of a Chinese font can have a few hundred, so
    // a full page of text stays far below this. A point takes about 100 bytes at the end of the text.
    const int ClipPointsPerCharacter = 5;

    /// <summary>
    /// Throws when the text that a page clips to has more characters, or more points in
    /// their outlines, than allowed.
    /// </summary>
    internal static void CheckTextClip(long characters, long points) {
        CheckPageCharacters(characters);
        var limit = Math.Max(Interlocked.Read(ref maxPageCharacters), DefaultMaxPageCharacters);
        if (points / ClipPointsPerCharacter >= limit) {
            throw new PageLimitException(
                FormattableString.Invariant(
                    $"Text that the page clips to has {limit * ClipPointsPerCharacter} points or more; raise {nameof(PdfCartonSettings)}.{nameof(MaxPageCharacters)} to allow it."
                )
            );
        }
    }

    /// <summary>
    /// The most pixels that transparency groups and the cells of tiling patterns drawn
    /// inside each other may take together. Three as large as the largest page is more than real files need.
    /// </summary>
    internal static long AllowedOpenGroupPixels {
        get {
            var limit = Interlocked.Read(ref maxPagePixels);
            return limit > NoLimit / 3 ? NoLimit : limit * 3;
        }
    }

    internal static IOException TooManyGroupPixels() =>
        new LimitExceededException(
            FormattableString.Invariant(
                $"Transparency groups inside each other, with pattern cells, take more than {AllowedOpenGroupPixels} pixels, three times {nameof(PdfCartonSettings)}.{nameof(MaxPagePixels)}; use a smaller scale, or raise it to allow them."
            )
        );

    internal static IOException TilingCellTooLarge(double width, double height, double allowed) =>
        new LimitExceededException(
            FormattableString.Invariant(
                $"Tiling pattern cell of {width}x{height} pixels is over the limit of {allowed:F0} pixels."
            )
        );

    internal static bool IsImageSizeAllowed(long width, long height) =>
        width <= Interlocked.Read(ref maxImagePixels) / height;

    /// <summary>Throws when a page of this size is over the limit.</summary>
    internal static void CheckPageSize(long width, long height) {
        var limit = Interlocked.Read(ref maxPagePixels);
        if (width > limit / height) {
            throw new LimitExceededException(
                FormattableString.Invariant(
                    $"Page of {width}x{height} pixels is over the limit of {limit} pixels; use a smaller scale, or raise {nameof(PdfCartonSettings)}.{nameof(MaxPagePixels)} to allow it."
                )
            );
        }
    }

    // Progressive JPEGs normally have about ten scans.
    const int NormalScans = 20;

    /// <summary>
    /// Throws when the scans of an image go over more pixels than those of the largest image.
    /// </summary>
    internal static void CheckImageScans(long width, long height, long scans) {
        var limit = Interlocked.Read(ref maxImagePixels);
        if (scans > NormalScans && width * height > limit / scans * NormalScans) {
            throw new LimitExceededException(
                FormattableString.Invariant(
                    $"Image of {width}x{height} pixels has {scans} scans, over the limit of {NormalScans} for an image of {limit} pixels; raise {nameof(PdfCartonSettings)}.{nameof(MaxImagePixels)} to allow it."
                )
            );
        }
    }

    /// <summary>Throws when an image of this size is over the limit.</summary>
    internal static void CheckImageSize(long width, long height) {
        if (width <= 0 || height <= 0) {
            return;
        }
        var limit = Interlocked.Read(ref maxImagePixels);
        if (width > limit / height) {
            throw new LimitExceededException(
                FormattableString.Invariant(
                    $"Image of {width}x{height} pixels is over the limit of {limit} pixels; raise {nameof(PdfCartonSettings)}.{nameof(MaxImagePixels)} to allow it."
                )
            );
        }
    }
}

/// <summary>Tells going over a limit from other errors in a file.</summary>
sealed class LimitExceededException(string message) : IOException(message);
