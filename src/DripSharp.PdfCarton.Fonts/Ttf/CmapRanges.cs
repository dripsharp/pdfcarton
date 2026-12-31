// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Fonts.Ttf;

/// <summary>
/// The groups of a cmap subtable of format 12 or 13. Twelve bytes of a font can map all of
/// Unicode, so the groups are kept as they are, not as one entry for each character code.
/// Where groups overlap, the last one counts, as if each had been written into one map.
/// </summary>
sealed class CmapRanges {
    // In a range of format 12 each code has the glyph after the one of the code before it.
    // In a range of format 13 all codes have the same glyph.
    readonly bool consecutive;

    // In the order of their codes, without overlaps.
    readonly Range[] byCode;

    // Only for format 12: the same ranges in the order of their first glyphs. They may overlap
    // here. Together they are a balanced search tree: the middle of a span is the parent of the
    // middles of both halves. highestGlyph has the highest glyph of the span with that middle.
    readonly Range[] byGlyph = [];
    readonly int[] highestGlyph = [];

    // Only for format 13: the last code of the last group of each glyph.
    readonly Dictionary<int, int> codes = [];

    /// <param name="groups">The groups in the order of the font. None may be empty.</param>
    internal CmapRanges(List<Range> groups, bool consecutive) {
        this.consecutive = consecutive;
        this.byCode = WithoutOverlaps(groups);
        if (consecutive) {
            this.byGlyph = (Range[])this.byCode.Clone();
            Array.Sort(this.byGlyph, (left, right) => left.Glyph.CompareTo(right.Glyph));
            this.highestGlyph = new int[this.byGlyph.Length];
            FindHighestGlyphs(0, this.byGlyph.Length);
        } else {
            foreach (var group in groups) {
                this.codes[group.Glyph] = group.Last;
            }
        }
    }

    /// <summary>The glyph of a character code, or 0.</summary>
    internal int GetGlyphId(int code) {
        var low = 0;
        var high = this.byCode.Length - 1;
        while (low <= high) {
            var middle = (low + high) >>> 1;
            var range = this.byCode[middle];
            if (code < range.First) {
                high = middle - 1;
            } else if (code > range.Last) {
                low = middle + 1;
            } else {
                return this.consecutive ? range.Glyph + (code - range.First) : range.Glyph;
            }
        }
        return 0;
    }

    /// <summary>The character codes of a glyph in ascending order, or null.</summary>
    internal IList<int>? GetCharCodes(int glyph) {
        var found = new List<int>(1);
        if (this.consecutive) {
            AddCodes(0, this.byGlyph.Length, glyph, found);
            found.Sort();
        } else if (this.codes.TryGetValue(glyph, out var code)) {
            found.Add(code);
        }
        return found.Count == 0 ? null : found;
    }

    void AddCodes(int start, int end, int glyph, List<int> found) {
        if (start == end) {
            return;
        }
        var middle = (start + end) >>> 1;
        if (this.highestGlyph[middle] < glyph) {
            return;
        }
        AddCodes(start, middle, glyph, found);
        var range = this.byGlyph[middle];
        if (range.Glyph <= glyph) {
            if (glyph <= LastGlyph(range)) {
                found.Add(range.First + (glyph - range.Glyph));
            }
            AddCodes(middle + 1, end, glyph, found);
        }
    }

    int FindHighestGlyphs(int start, int end) {
        if (start == end) {
            return -1;
        }
        var middle = (start + end) >>> 1;
        return this.highestGlyph[middle] = Math.Max(
            LastGlyph(this.byGlyph[middle]),
            Math.Max(FindHighestGlyphs(start, middle), FindHighestGlyphs(middle + 1, end))
        );
    }

    static int LastGlyph(Range range) => range.Glyph + (range.Last - range.First);

    Range[] WithoutOverlaps(List<Range> groups) {
        var ordered = true;
        for (var i = 1; i < groups.Count && ordered; i++) {
            ordered = groups[i - 1].Last < groups[i].First;
        }
        if (ordered) {
            return groups.ToArray();
        }

        // Goes through the codes in ascending order, from one place where a group starts or ends
        // to the next. There are at most twice as many of those as groups.
        var byFirst = new int[groups.Count];
        for (var i = 0; i < byFirst.Length; i++) {
            byFirst[i] = i;
        }
        Array.Sort(byFirst, (left, right) => groups[left].First.CompareTo(groups[right].First));
        var ranges = new List<Range>();
        // The groups that have started. Those that have ended are removed once they would be used.
        var started = new SortedSet<int>();
        var next = 0;
        var code = 0;
        while (true) {
            PageBudget.Check();
            while (started.Count > 0 && groups[started.Max].Last < code) {
                started.Remove(started.Max);
            }
            if (started.Count == 0) {
                if (next == byFirst.Length) {
                    return ranges.ToArray();
                }
                code = groups[byFirst[next]].First;
            }
            while (next < byFirst.Length && groups[byFirst[next]].First == code) {
                started.Add(byFirst[next++]);
            }
            var group = groups[started.Max];
            var last = group.Last;
            if (next < byFirst.Length) {
                last = Math.Min(last, groups[byFirst[next]].First - 1);
            }
            var glyph = this.consecutive ? group.Glyph + (code - group.First) : group.Glyph;
            ranges.Add(new Range(code, last, glyph));
            code = last + 1;
        }
    }

    /// <summary>Character codes, and the glyph of the first one.</summary>
    internal readonly struct Range(int first, int last, int glyph) {
        internal int First { get; } = first;

        internal int Last { get; } = last;

        internal int Glyph { get; } = glyph;
    }
}
