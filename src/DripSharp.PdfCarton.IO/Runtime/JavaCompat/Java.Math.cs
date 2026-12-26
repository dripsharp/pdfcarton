// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

// Ordinary generated-product support for Java contracts with no direct .NET API.
// Each JDK-area source is copied unchanged into disposable projects; these files
// are not a second AST and contain no destination-product behavior.
#nullable enable

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace DripSharp.Runtime;

// JDK compatibility area: Java.Math

internal enum JavaRoundingMode
{
    Up,
    Down,
    Ceiling,
    Floor,
    HalfUp,
    HalfDown,
    HalfEven,
    Unnecessary
}


internal static partial class JavaCompat
{
    internal readonly struct JavaBigDecimal : IComparable<JavaBigDecimal>, IEquatable<JavaBigDecimal>
    {
        internal JavaBigDecimal(BigInteger unscaledValue, int scale)
        {
            UnscaledValue = unscaledValue;
            Scale = scale;
        }

        internal BigInteger UnscaledValue { get; }
        internal int Scale { get; }

        public int CompareTo(JavaBigDecimal other) => JavaBigDecimalCompare(this, other);
        public bool Equals(JavaBigDecimal other) => CompareTo(other) == 0;
        public override bool Equals(object? obj) => obj is JavaBigDecimal other && Equals(other);
        public override int GetHashCode()
        {
            var normalized = JavaBigDecimalStripTrailingZeros(this);
            return CombineHash(normalized.UnscaledValue, normalized.Scale);
        }
        public override string ToString() => JavaBigDecimalToString(this);
    }
    internal static long MathRound(double value) => double.IsNaN(value) ? 0
        : value >= long.MaxValue ? long.MaxValue
        : value <= long.MinValue ? long.MinValue
        : (long)Math.Floor(value) + (value - Math.Floor(value) >= 0.5d ? 1L : 0L);
    internal static int MathRoundFloat(float value) => float.IsNaN(value) ? 0
        : value >= int.MaxValue ? int.MaxValue
        : value <= int.MinValue ? int.MinValue
        : (int)Math.Floor(value) + ((double)value - Math.Floor(value) >= 0.5d ? 1 : 0);
    internal static int FloorDiv(int left, int right)
    {
        if (left == int.MinValue && right == -1) return int.MinValue;
        var quotient = left / right;
        var remainder = left % right;
        return remainder != 0 && (left ^ right) < 0 ? quotient - 1 : quotient;
    }
    internal static double ToDegrees(double value) => value * (180d / Math.PI);
    internal static double ToRadians(double value) => value * (Math.PI / 180d);
    internal static float SignumFloat(float value) => float.IsNaN(value) || value == 0.0f
        ? value
        : value > 0.0f ? 1.0f : -1.0f;
    internal static BigInteger NewBigInteger(int signum, byte[] magnitude) =>
        BigIntegerFromUnsignedBigEndian(magnitude) * Math.Sign(signum);
    internal static byte[] BigIntegerToByteArray(BigInteger value) =>
        Enumerable.Reverse(value.ToByteArray()).ToArray();
    internal static BigInteger BigIntegerMod(BigInteger value, BigInteger modulus)
    {
        if (modulus.Sign <= 0)
            throw new ArithmeticException("BigInteger modulus must be positive.");
        var remainder = value % modulus;
        return remainder.Sign < 0 ? remainder + modulus : remainder;
    }
    internal static int BigIntegerIntValue(BigInteger value) =>
        unchecked((int)(uint)(value & uint.MaxValue));

    internal static JavaBigDecimal JavaBigDecimalParse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var match = Regex.Match(
            value,
            @"^([+-]?)(?:(\d+)(?:\.(\d*))?|\.(\d+))(?:[eE]([+-]?\d+))?$",
            RegexOptions.CultureInvariant);
        if (!match.Success) throw new FormatException($"Invalid BigDecimal value: {value}");

        var integral = match.Groups[2].Value;
        var fraction = match.Groups[3].Success
            ? match.Groups[3].Value
            : match.Groups[4].Value;
        var digits = integral + fraction;
        var unscaled = BigInteger.Parse(
            match.Groups[1].Value + digits,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture);
        var exponent = match.Groups[5].Success
            ? int.Parse(match.Groups[5].Value, NumberStyles.Integer, CultureInfo.InvariantCulture)
            : 0;
        return new JavaBigDecimal(unscaled, checked(fraction.Length - exponent));
    }

    internal static JavaBigDecimal JavaBigDecimalValueOf(int value) =>
        new(value, 0);

    internal static JavaBigDecimal JavaBigDecimalValueOf(double value)
    {
        if (!IsFinite(value)) throw new FormatException("BigDecimal requires a finite value.");
        return JavaBigDecimalParse(value.ToString("R", CultureInfo.InvariantCulture));
    }

    internal static JavaBigDecimal JavaBigDecimalFromDouble(double value)
    {
        if (!IsFinite(value)) throw new FormatException("BigDecimal requires a finite value.");
        if (value == 0) return new JavaBigDecimal(BigInteger.Zero, 0);

        var bits = unchecked((ulong)BitConverter.DoubleToInt64Bits(value));
        var negative = (bits >> 63) != 0;
        var exponentBits = (int)((bits >> 52) & 0x7ff);
        var significand = new BigInteger(unchecked((long)(bits & 0x000f_ffff_ffff_ffffUL)));
        var binaryExponent = exponentBits == 0 ? -1074 : exponentBits - 1023 - 52;
        if (exponentBits != 0) significand += BigInteger.One << 52;
        if (negative) significand = -significand;

        JavaBigDecimal exact;
        if (binaryExponent >= 0)
        {
            exact = new JavaBigDecimal(significand << binaryExponent, 0);
        }
        else
        {
            var scale = -binaryExponent;
            exact = new JavaBigDecimal(significand * BigInteger.Pow(5, scale), scale);
        }
        return JavaBigDecimalStripTrailingZeros(exact);
    }

    internal static JavaBigDecimal JavaBigDecimalZero() =>
        new(BigInteger.Zero, 0);

    internal static JavaBigDecimal JavaBigDecimalAdd(
        JavaBigDecimal left,
        JavaBigDecimal right)
    {
        var scale = Math.Max(left.Scale, right.Scale);
        var leftValue = ScaleUnscaled(left, scale);
        var rightValue = ScaleUnscaled(right, scale);
        return new JavaBigDecimal(leftValue + rightValue, scale);
    }

    internal static JavaBigDecimal JavaBigDecimalSubtract(
        JavaBigDecimal left,
        JavaBigDecimal right)
    {
        var scale = Math.Max(left.Scale, right.Scale);
        var leftValue = ScaleUnscaled(left, scale);
        var rightValue = ScaleUnscaled(right, scale);
        return new JavaBigDecimal(leftValue - rightValue, scale);
    }

    internal static JavaBigDecimal JavaBigDecimalAbs(JavaBigDecimal value) =>
        new(BigInteger.Abs(value.UnscaledValue), value.Scale);

    internal static int JavaBigDecimalCompare(JavaBigDecimal left, JavaBigDecimal right)
    {
        var scale = Math.Max(left.Scale, right.Scale);
        return ScaleUnscaled(left, scale).CompareTo(ScaleUnscaled(right, scale));
    }

    internal static JavaBigDecimal JavaBigDecimalSetScale(
        JavaBigDecimal value,
        int scale,
        JavaRoundingMode roundingMode)
    {
        if (scale >= value.Scale)
            return new JavaBigDecimal(ScaleUnscaled(value, scale), scale);
        var divisor = BigInteger.Pow(10, checked(value.Scale - scale));
        return new JavaBigDecimal(
            DivideAndRound(value.UnscaledValue, divisor, roundingMode),
            scale);
    }

    internal static JavaBigDecimal JavaBigDecimalPow(JavaBigDecimal value, int exponent)
    {
        if (exponent >= 0)
            return new JavaBigDecimal(
                BigInteger.Pow(value.UnscaledValue, exponent),
                checked(value.Scale * exponent));

        var positive = JavaBigDecimalPow(value, checked(-exponent));
        var stripped = JavaBigDecimalStripTrailingZeros(positive);
        var absolute = BigInteger.Abs(stripped.UnscaledValue);
        if (absolute != BigInteger.One)
            throw new ArithmeticException("Negative BigDecimal powers require a terminating decimal result.");
        var sign = stripped.UnscaledValue.Sign;
        return new JavaBigDecimal(new BigInteger(sign), checked(-stripped.Scale));
    }

    internal static float JavaBigDecimalFloatValue(JavaBigDecimal value) =>
        float.Parse(JavaBigDecimalToString(value), NumberStyles.Float, CultureInfo.InvariantCulture);

    internal static int JavaBigDecimalIntValue(JavaBigDecimal value)
    {
        var integer = value.Scale switch
        {
            > 0 => value.UnscaledValue / BigInteger.Pow(10, value.Scale),
            < 0 => value.UnscaledValue * BigInteger.Pow(10, checked(-value.Scale)),
            _ => value.UnscaledValue
        };
        return unchecked((int)(uint)(integer & uint.MaxValue));
    }

    internal static JavaBigDecimal JavaBigDecimalStripTrailingZeros(JavaBigDecimal value)
    {
        if (value.UnscaledValue.IsZero) return JavaBigDecimalZero();
        var unscaled = value.UnscaledValue;
        var scale = value.Scale;
        while ((unscaled % 10).IsZero)
        {
            unscaled /= 10;
            scale = checked(scale - 1);
        }
        return new JavaBigDecimal(unscaled, scale);
    }

    internal static string JavaBigDecimalToPlainString(JavaBigDecimal value)
    {
        var negative = value.UnscaledValue.Sign < 0;
        var digits = BigInteger.Abs(value.UnscaledValue).ToString(CultureInfo.InvariantCulture);
        string body;
        if (value.Scale <= 0)
        {
            body = digits + new string('0', checked(-value.Scale));
        }
        else if (digits.Length > value.Scale)
        {
            var point = digits.Length - value.Scale;
            body = digits[..point] + "." + digits[point..];
        }
        else
        {
            body = "0." + new string('0', value.Scale - digits.Length) + digits;
        }
        return negative ? "-" + body : body;
    }

    internal static string JavaBigDecimalToString(JavaBigDecimal value)
    {
        var digits = BigInteger.Abs(value.UnscaledValue).ToString(CultureInfo.InvariantCulture);
        var adjustedExponent = checked(-value.Scale + digits.Length - 1);
        if (value.Scale >= 0 && adjustedExponent >= -6)
            return JavaBigDecimalToPlainString(value);

        var coefficient = digits.Length == 1 ? digits : digits[0] + "." + digits[1..];
        var exponent = adjustedExponent >= 0 ? "+" + adjustedExponent : adjustedExponent.ToString(CultureInfo.InvariantCulture);
        return (value.UnscaledValue.Sign < 0 ? "-" : "") + coefficient + "E" + exponent;
    }

    private static BigInteger ScaleUnscaled(JavaBigDecimal value, int scale) =>
        value.UnscaledValue * BigInteger.Pow(10, checked(scale - value.Scale));

    private static BigInteger DivideAndRound(
        BigInteger dividend,
        BigInteger divisor,
        JavaRoundingMode roundingMode)
    {
        var quotient = BigInteger.DivRem(dividend, divisor, out var remainder);
        if (remainder.IsZero) return quotient;
        if (roundingMode == JavaRoundingMode.Unnecessary)
            throw new ArithmeticException("Rounding was necessary.");

        var sign = dividend.Sign * divisor.Sign;
        var comparison = (BigInteger.Abs(remainder) * 2).CompareTo(BigInteger.Abs(divisor));
        var increment = roundingMode switch
        {
            JavaRoundingMode.Up => true,
            JavaRoundingMode.Down => false,
            JavaRoundingMode.Ceiling => sign > 0,
            JavaRoundingMode.Floor => sign < 0,
            JavaRoundingMode.HalfUp => comparison >= 0,
            JavaRoundingMode.HalfDown => comparison > 0,
            JavaRoundingMode.HalfEven => comparison > 0 || comparison == 0 && !quotient.IsEven,
            _ => throw new ArgumentOutOfRangeException(nameof(roundingMode))
        };
        return increment ? quotient + sign : quotient;
    }

    internal static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    private static BigInteger BigIntegerFromUnsignedBigEndian(byte[] magnitude)
    {
        var littleEndian = new byte[magnitude.Length + 1];
        for (var index = 0; index < magnitude.Length; index++)
            littleEndian[index] = magnitude[magnitude.Length - index - 1];
        return new BigInteger(littleEndian);
    }
}
