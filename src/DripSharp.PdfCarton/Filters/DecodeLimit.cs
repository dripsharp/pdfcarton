// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Filters;

/// <summary>
/// Applies <see cref="PdfCartonSettings.MaxDecodedStreamBytes"/>. Lengths stated
/// in the PDF are not used: only bytes that are really there count.
/// </summary>
static class DecodeLimit {
    const int MaxComponents = 32;

    /// <summary>The bytes left in a stream with encoded data, or 0 when unknown.</summary>
    internal static long EncodedLength(Stream encoded) => encoded switch {
        MemoryStream memory => memory.Length - memory.Position,
        InputStream input => input.Available(),
        _ => 0,
    };

    /// <summary>A stream that throws once more is written to it than the limit allows.</summary>
    internal static Stream Limit(
        Stream decoded,
        long encodedLength,
        long imageBytes = 0,
        DecodeBudget? budget = null
    ) {
        var allowed = PdfCartonSettings.AllowedDecodedBytes(encodedLength);
        return allowed == long.MaxValue && budget == null
            ? decoded
            : new LimitedOutputStream(
                decoded,
                allowed == long.MaxValue ? allowed : allowed + imageBytes,
                budget
            );
    }

    /// <summary>
    /// The bytes an image's samples can need, at most. 0 for an image over
    /// <see cref="PdfCartonSettings.MaxImagePixels"/>, which is never drawn.
    /// </summary>
    internal static long ImageBytes(COSDictionary image) {
        long width = image.GetInt(COSName.Width, COSName.W, 0);
        long height = image.GetInt(COSName.Height, COSName.H, 0);
        if (width <= 0 || height <= 0 || !PdfCartonSettings.IsImageSizeAllowed(width, height)) {
            return 0;
        }
        var components = 4;
        if (image.GetDictionaryObject(COSName.Colorspace, COSName.Cs) is COSArray space
            && space.Count > 1
            && COSName.Devicen.Equals(space.GetObject(0))
            && space.GetObject(1) is COSArray names
        ) {
            components = Math.Min(MaxComponents, Math.Max(components, names.Count));
        }
        // JPEG 2000 images need not state their depth.
        var bits = image.GetInt(COSName.BitsPerComponent, COSName.Bpc, 16);
        bits = Math.Min(16, Math.Max(1, bits));
        // An array holds no more than int.MaxValue bytes anyway.
        var row = (width * components * bits + 7) / 8;
        return row > int.MaxValue / height ? int.MaxValue : row * height;
    }

    internal static IOException Exceeded(long allowed) =>
        new LimitExceededException(Message(allowed));

    internal static string Message(long allowed) => FormattableString.Invariant(
        $"Stream decodes to more than the {allowed} bytes allowed; raise {nameof(PdfCartonSettings)}.{nameof(PdfCartonSettings.MaxDecodedStreamBytes)} to allow it."
    );
}

/// <summary>
/// The limit for several streams read as one. A PDF can name the same stream any
/// number of times, so its encoded length counts once and its data every time.
/// Streams can also lie inside each other: together they count for no more than the file.
/// </summary>
sealed class CombinedDecodeLimit {
    readonly HashSet<COSStream> streams = [];
    long encodedInFile;
    long fileLength;
    long encodedElsewhere;
    long decoded;

    internal void Add(COSStream stream, long length) {
        if (streams.Add(stream)) {
            var encoded = DecodeLimit.EncodedLength(stream.CreateRawInputStream());
            if (stream.SourceLength > 0) {
                encodedInFile += encoded;
                fileLength = Math.Max(fileLength, stream.SourceLength);
            } else {
                encodedElsewhere += encoded;
            }
        }
        var allowed = PdfCartonSettings.AllowedDecodedBytes(
            encodedElsewhere + Math.Min(encodedInFile, fileLength)
        );
        if (length > allowed - decoded) {
            throw DecodeLimit.Exceeded(allowed);
        }
        decoded += length;
    }
}

/// <summary>
/// The limit for streams that are decoded one after another and can lie inside each other,
/// for the work rather than the result: what each filter of each stream writes counts, also
/// if the stream turns out to be damaged. Once it is used up, every other stream is refused.
/// </summary>
sealed class DecodeBudget {
    readonly long allowed;
    long left;

    DecodeBudget(long allowed) {
        this.allowed = allowed;
        left = allowed;
    }

    /// <summary>For streams that together decode to what one as long as the file may; null for no limit.</summary>
    internal static DecodeBudget? ForFile(long fileLength) {
        var allowed = PdfCartonSettings.AllowedDecodedBytes(fileLength);
        // The encoded data counts too, and takes no more than the file if nothing overlaps.
        return allowed == long.MaxValue ? null : new DecodeBudget(allowed + fileLength);
    }

    internal void Check(long count) {
        if (count > left) {
            left = 0;
            throw DecodeLimit.Exceeded(allowed);
        }
    }

    internal void Use(long count) {
        Check(count);
        left -= count;
    }
}

sealed class LimitedOutputStream(Stream output, long allowed, DecodeBudget? budget = null)
    : OutputStream {
    long written;

    /// <summary>Throws if this many more bytes would be too many.</summary>
    internal void Check(long count) {
        if (count > allowed - written) {
            throw DecodeLimit.Exceeded(allowed);
        }
        budget?.Check(count);
    }

    internal override void Write(int value) {
        Check(1);
        budget?.Use(1);
        written++;
        output.WriteByte((byte)value);
    }

    public override void Write(byte[] buffer, int offset, int count) {
        Check(count);
        budget?.Use(count);
        written += count;
        output.Write(buffer, offset, count);
    }

    public override void Flush() => output.Flush();
}

/// <summary>
/// Page contents that are decoded while they are drawn. At the limit they end, as
/// damaged contents do, and what came before is drawn.
/// </summary>
sealed class LimitedInputStream(Stream input, long allowed, ILogger log) : InputStream {
    long read;
    bool ended;

    internal override int Read() {
        if (AtLimit()) {
            return -1;
        }
        var value = JavaCompat.InputStreamRead(input);
        if (value >= 0) {
            read++;
        }
        return value;
    }

    internal override int ReadBytes(byte[] buffer, int offset, int count) {
        if (count == 0) {
            return 0;
        }
        if (AtLimit()) {
            return -1;
        }
        var copied =
            JavaCompat.InputStreamRead(input, buffer, offset, (int)Math.Min(count, allowed - read));
        if (copied > 0) {
            read += copied;
        }
        return copied;
    }

    public override void Dispose() => input.Dispose();

    bool AtLimit() {
        if (read < allowed) {
            return false;
        }
        // The contents may end right here, with nothing cut off.
        if (!ended && JavaCompat.InputStreamRead(input) >= 0) {
            log.LogWarning("Page contents cut off. " + DecodeLimit.Message(allowed));
        }
        ended = true;
        return true;
    }
}
