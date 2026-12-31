// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.IO;

namespace DripSharp.PdfCarton.Cos;

/// <summary>
/// Why an object, or an object stream, could not be read. To read it again would fail the same way
/// each time, at the same cost, unless it was over a limit that has been changed since.
/// </summary>
sealed class ReadFailure {
    readonly (long?, long?) limits = CurrentLimits;

    internal ReadFailure(IOException error) {
        Error = error;
        for (Exception? cause = error; cause != null; cause = cause.InnerException) {
            IsOverLimit |= cause is LimitExceededException;
        }
    }

    internal IOException Error { get; }

    /// <summary>Whether it is a limit of <see cref="PdfCartonSettings"/>, and not the file, that is the reason.</summary>
    internal bool IsOverLimit { get; }

    internal bool MayBeOver => IsOverLimit && this.limits != CurrentLimits;

    internal IOException Again() => new IOException(Error.Message, Error);

    // The two that apply to what the filters of an object stream decode.
    static (long?, long?) CurrentLimits =>
        (PdfCartonSettings.MaxDecodedStreamBytes, PdfCartonSettings.MaxImagePixels);
}
