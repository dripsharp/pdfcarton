// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using DripSharp.PdfCarton.Util;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

public sealed class LargeNumberFormatTests {
    // Zeros after the first digits leave a rest that fits an int, more than nine places up.
    [Theory]
    [InlineData(1e10f)]
    [InlineData(4e15f)]
    [InlineData(-1e11f)]
    [InlineData(-2e16f)]
    [InlineData(1e18f)]
    [InlineData(-9e18f)]
    public void LargeNumbersWithZerosAreWritten(float value) {
        var buffer = new byte[32];

        var length = NumberFormatUtil.FormatFloatFast(value, 5, buffer);

        Assert.Equal(
            ((long)value).ToString(CultureInfo.InvariantCulture),
            Encoding.ASCII.GetString(buffer, 0, length)
        );
    }
}
