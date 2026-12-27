// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System;

namespace DripSharp.Runtime;

static class EnumNames {
    /// <summary>
    /// Finds the member with exactly this name. <see cref="Enum.TryParse{T}(string, out T)"/>
    /// alone also takes numbers, lists and spaces, and names in files can be anything.
    /// </summary>
    internal static bool TryParse<T>(string name, out T value)
        where T : struct, Enum {
        value = default;
        return name != null && Enum.IsDefined(typeof(T), name) && Enum.TryParse(name, out value);
    }

    internal static T Parse<T>(string name)
        where T : struct, Enum => TryParse(name, out T value)
        ? value
        : throw new ArgumentException(
            $"There is no {typeof(T).Name} named '{name}'.",
            nameof(name)
        );
}
