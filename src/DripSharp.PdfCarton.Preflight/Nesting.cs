// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;

namespace DripSharp.PdfCarton.Preflight;

/// <summary>
/// How deeply things may lie inside each other for preflight to follow them. Without a limit, a deep
/// or endless file ends with an <see cref="System.InsufficientExecutionStackException"/>, and the
/// caller gets no result at all.
/// </summary>
static class Nesting {
    internal const int Limit = 200;

    internal static string Message(string what) =>
        $"{what} are nested over {Limit} levels deep, and the others are not checked";
}

/// <summary>A color space that is not read, as it would need too much of the stack.</summary>
sealed class ColorSpaceNestingException() : IOException(Nesting.Message("Color spaces"));

/// <summary>
/// Follows a color space to those that <see cref="PDColorSpace"/> reads with it, before it does.
/// </summary>
sealed class ColorSpaceNesting {
    // The number of levels from each color space down, or TooMany, also while it is being followed.
    readonly Dictionary<(COSBase ColorSpace, COSDictionary? Resources), int> levels = [];

    const int TooMany = int.MaxValue / 2;

    /// <summary>Throws if the color space is nested too deeply, or is inside itself.</summary>
    internal void Check(COSBase? colorSpace, PDResources? resources) {
        // Only here: an exception that each level catches and throws again overflows the stack.
        if (Follow(colorSpace, resources, 1) > Nesting.Limit) {
            throw new ColorSpaceNestingException();
        }
    }

    int Follow(COSBase? found, PDResources? resources, int level) {
        var colorSpace = found is COSObject reference ? reference.GetObject() : found;
        if (colorSpace is not (COSArray or COSDictionary or COSName)) {
            return 0;
        }
        if (level > Nesting.Limit) {
            return TooMany;
        }
        var key = (colorSpace, resources?.COSObject);
        if (levels.TryGetValue(key, out var known)) {
            return known;
        }
        levels[key] = TooMany;
        var below = 0;
        foreach (var (next, itsResources) in Inside(colorSpace, resources)) {
            below = System.Math.Max(below, Follow(next, itsResources, level + 1));
            if (below + level > Nesting.Limit) {
                // Another way to this color space can be short enough.
                levels.Remove(key);
                return TooMany;
            }
        }
        return levels[key] = below + 1;
    }

    static IEnumerable<(COSBase?, PDResources?)> Inside(
        COSBase colorSpace,
        PDResources? resources
    ) {
        switch (colorSpace) {
            case COSName name when resources != null:
                yield return (Named(name, resources), resources);
                break;
            case COSArray { Count: > 0 } array:
                var kind = array.GetObject(0) as COSName;
                if (IsDevice(kind)) {
                    yield return (kind, resources);
                } else if (array.Count == 1) {
                    yield break;
                } else if (COSName.Indexed.Equals(kind)) {
                    yield return (array.Get(1), resources);
                } else if (COSName.Pattern.Equals(kind)) {
                    yield return (array.Get(1), null);
                } else if (COSName.Iccbased.Equals(kind)) {
                    yield return (
                        (array.GetObject(1) as COSStream)?.GetDictionaryObject(COSName.Alternate),
                        null
                    );
                } else if (COSName.Separation.Equals(kind) && array.Count > 2) {
                    yield return (array.Get(2), resources);
                } else if (COSName.Devicen.Equals(kind) && array.Count > 2) {
                    yield return (array.Get(2), resources);
                    var attributes = array.Count > 4 ? array.GetObject(4) as COSDictionary : null;
                    yield return (
                        attributes
                            ?.GetCOSDictionary(COSName.Process)
                            ?.GetDictionaryObject(COSName.Colorspace),
                        null
                    );
                    if (attributes?.GetCOSDictionary(COSName.Colorants) is { } colorants) {
                        foreach (var colorant in colorants.KeySet()) {
                            yield return (colorants.GetItem(colorant), resources);
                        }
                    }
                }
                break;
            case COSDictionary dictionary:
                yield return (dictionary.GetDictionaryObject(COSName.Colorspace), resources);
                break;
        }
    }

    static COSBase? Named(COSName name, PDResources resources) {
        if (name.Equals(COSName.Pattern)) {
            // Always the Pattern color space itself, whatever the resources have with that name.
            return null;
        }
        var colorSpaces = resources.COSObject.GetCOSDictionary(COSName.Colorspace);
        if (!IsDevice(name)) {
            return colorSpaces?.GetItem(name);
        }
        // It stands for the default one of the resources, in which a device color space is just that.
        var found = colorSpaces?.GetDictionaryObject(
            name.Equals(COSName.Devicegray)
                ? COSName.DefaultGray
                : name.Equals(COSName.Devicergb)
                    ? COSName.DefaultRgb
                    : COSName.DefaultCmyk
        );
        var inside = found;
        // The limit is for those that are inside themselves.
        for (var i = 0; i < Nesting.Limit && inside is COSDictionary dictionary; i++) {
            inside = dictionary.GetDictionaryObject(COSName.Colorspace);
        }
        var kind = inside is COSArray { Count: > 0 } array ? array.GetObject(0) : inside;
        return IsDevice(kind) ? null : found;
    }

    static bool IsDevice(COSBase? kind) => COSName.Devicegray.Equals(kind)
        || COSName.Devicergb.Equals(kind)
        || COSName.Devicecmyk.Equals(kind);
}
