// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

/// <summary>
/// Whether arrays of kids have one with a name, which makes their field a non-terminal one. Many
/// fields can share a long array, so each array is read once. Use an instance only while the fields
/// of one form are read, because it does not see later changes, other than those given to
/// <see cref="WasNamed"/>.
/// </summary>
sealed class NamedKids {
    readonly Dictionary<COSArray, bool> known = new();

    // The arrays that each kid without a name was found in. Null if no kid gets a name.
    readonly Dictionary<COSDictionary, List<COSArray>>? arraysOf;

    internal NamedKids(bool kidsGetNames = false) {
        if (kidsGetNames) {
            this.arraysOf = new();
        }
    }

    internal bool IsAnyIn(COSArray kids) {
        if (!this.known.TryGetValue(kids, out var isAny)) {
            // Reading a kid can throw if the time of a page is up. Then the array stays unknown.
            isAny = Find(kids);
            this.known[kids] = isAny;
        }
        return isAny;
    }

    bool Find(COSArray kids) {
        for (int i = 0; i < kids.Count; i++) {
            if (kids.GetObject(i) is COSDictionary kid) {
                if (kid.GetString(COSName.T) != null) {
                    return true;
                }
                if (this.arraysOf != null) {
                    if (!this.arraysOf.TryGetValue(kid, out var arrays)) {
                        this.arraysOf[kid] = arrays = new List<COSArray>(1);
                    }
                    // An array can name the same kid many times.
                    if (arrays.Count == 0 || arrays[arrays.Count - 1] != kids) {
                        arrays.Add(kids);
                    }
                }
            }
        }
        return false;
    }

    /// <summary>Call this after a dictionary that can be a kid has got a name.</summary>
    internal void WasNamed(COSDictionary kid) {
        if (this.arraysOf != null && this.arraysOf.TryGetValue(kid, out var arrays)) {
            foreach (var array in arrays) {
                this.known[array] = true;
            }
            this.arraysOf.Remove(kid);
        }
    }
}
