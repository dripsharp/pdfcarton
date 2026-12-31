// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;

namespace DripSharp.PdfCarton;

/// <summary>Conditions for the places that catch every exception, to skip or wrap it.</summary>
static class ExceptionFilters {
    /// <summary>
    /// Whether the exception is about the data being read, so that it may be skipped or wrapped.
    /// If not, it says something about the process or the whole page, and the caller must see it.
    /// </summary>
    internal static bool CanHandle(Exception error) =>
        error
            is not (
                OutOfMemoryException
                or InsufficientExecutionStackException
                or PageLimitException
                or TypeInitializationException
            );
}
