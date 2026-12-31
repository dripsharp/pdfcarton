// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.IO;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

/// <summary>
/// A calculator function could not be evaluated. Only what is painted with it is left out, and the
/// page goes on.
/// </summary>
sealed class CalculatorFunctionException(Exception cause)
    : IOException($"Damaged calculator function: {cause.Message}", cause);
