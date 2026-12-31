// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;

namespace DripSharp.PdfCarton.Util;

/// <summary>
/// The numbers of a page are too large for its matrices. Callers of <see cref="Matrix"/> get the
/// ArgumentException that Java has; the stream engine leaves out what needs the matrix.
/// </summary>
sealed class MatrixOverflowException()
    : ArgumentException("Multiplying two matrices produces illegal values");
