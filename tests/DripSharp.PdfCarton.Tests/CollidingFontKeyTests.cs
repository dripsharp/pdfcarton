// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Runtime.ExceptionServices;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Fonts whose ligatures or glyph names all have the same hash in Java.</summary>
public sealed class CollidingFontKeyTests {
    // Linear work takes about a second. Comparing each key with all before it takes longer than this.
    const int Seconds = 60;

    [Fact]
    public void LigaturesWithTheSameJavaHashAreReadInLinearTime() {
        var ligatures = Ligatures(30, 2000);
        var font = LigatureFont(ligatures);

        Within(() => {
            var data = new TTFParser(true).Parse(new RandomAccessReadBuffer(font)).GsubData;
            var feature = data.GetFeature("liga");
            Assert.Equal(ligatures, feature.AllGlyphIdsForSubstitution);
            for (var i = 0; i < ligatures.Length; i++) {
                Assert.Equal(1 + i, feature.GetReplacementForGlyphs([.. ligatures[i]]));
            }
            Assert.False(feature.CanReplaceGlyphs([1, 2, 3]));
        });
    }

    // Counts instead of measuring time: a search goes through the numbers of each key it compares.
    [Fact]
    public void KeysWithTheSameJavaHashAreSeldomCompared() {
        const int count = 2000;
        var reads = 0;
        var keys = Ligatures(1, count)
            .Select(numbers => new CountedList(numbers, () => reads++))
            .ToArray();
        var map = new JavaLinkedHashMap<IList<int>, int>();

        for (var i = 0; i < count; i++) {
            map[keys[i]] = i;
        }

        Assert.Equal(count, map.Count);
        Assert.Equal(keys, map.Keys);
        // One for each key and all before it would be about two million.
        Assert.InRange(reads, 0, 10 * count);
    }

    [Fact]
    public void ListsOfAnyTypeFindTheSameKey() {
        int[][] all = [
            [],
            [7],
            [7, 8, 9],
            [.. Enumerable.Range(0, 1000)],
        ];
        var map = new JavaLinkedHashMap<IList<int>, int>();
        foreach (var numbers in all) {
            map[JavaCompat.ListOf(numbers)] = numbers.Length;
        }

        foreach (var numbers in all) {
            Assert.Equal(numbers.Length, map[numbers.ToList()]);
            Assert.Equal(numbers.Length, map[new CountedList(numbers, () => { })]);
            Assert.False(map.ContainsKey([.. numbers, 1]));
        }
        Assert.Equal(all.Select(numbers => numbers.Length), map.Values);
    }

    [Fact]
    public void GlyphNamesWithTheSameJavaHashAreReadInLinearTime() {
        const int bits = 18;
        // Any names of these pairs have the same Java hash.
        string[] names = [
            .. Enumerable
                .Range(0, 1 << bits)
                .Select(number => string.Concat(
                    Enumerable.Range(0, bits).Select(bit => (number >> bit & 1) == 0 ? "Aa" : "BB")
                )),
        ];
        Assert.Equal(JavaCompat.HashCode(names[0]), JavaCompat.HashCode(names[^1]));
        var (clear, encrypted) = Type1(names);

        Within(() => {
            var font = Type1Font.CreateWithSegments(clear, encrypted);
            Assert.Equal(names, font.CharStringsDict.Keys);
            Assert.All(names, name => Assert.True(font.HasGlyph(name)));
            Assert.False(font.HasGlyph("A"));
        });
    }

    /// <summary>Three glyphs each, with the same hash. So many share their first glyph.</summary>
    static int[][] Ligatures(int firstGlyphs, int each) {
        int[][] ligatures = [
            .. Enumerable
                .Range(0, firstGlyphs)
                .SelectMany(first => Enumerable
                    .Range(0, each)
                    .Select(i => (int[])[100 + first, 1000 - 31 * first + i, 65000 - 31 * i])
                ),
        ];
        Assert.Single(ligatures.Select(glyphs => JavaCompat.HashCode(glyphs.ToList())).Distinct());
        return ligatures;
    }

    /// <summary>The ligatures become the glyphs from 1.</summary>
    static byte[] LigatureFont(int[][] ligatures) {
        // One subtable for each first glyph. Only the offsets of an extension have 32 bits.
        var sets = ligatures
            .Select((glyphs, i) => (Glyphs: glyphs, Ligature: 1 + i))
            .GroupBy(ligature => ligature.Glyphs[0])
            .ToArray();
        using var extensions = new MemoryStream();
        using var subtables = new MemoryStream();
        for (var i = 0; i < sets.Length; i++) {
            var set = sets[i].ToArray();
            extensions.Write(Words(1, 4));
            extensions.Write(BigEndian32(8 * (sets.Length - i) + (int)subtables.Length));
            // The coverage has 6 bytes, and follows the 8 bytes with its offset and that of the set.
            subtables.Write(Words(1, 8, 1, 14, 1, 1, sets[i].Key, set.Length));
            subtables.Write(Words([.. set.Select((_, j) => 2 + 2 * set.Length + 8 * j)]));
            subtables.Write(
                Words([
                    .. set.SelectMany(ligature =>
                        (int[])[ligature.Ligature, 3, ligature.Glyphs[1], ligature.Glyphs[2]]
                    ),
                ])
            );
        }
        byte[] gsub = [
            .. Words(1, 0, 10, 30, 44),
            // The script latn, whose default language has the feature 0.
            .. Words(1, 0x6c61, 0x746e, 8, 4, 0, 0, 65535, 1, 0),
            // The feature liga with the lookup 0.
            .. Words(1, 0x6c69, 0x6761, 8, 0, 1, 0),
            .. Words(1, 4, 7, 0, sets.Length),
            .. Words([.. sets.Select((_, i) => 6 + 2 * sets.Length + 8 * i)]),
            .. extensions.ToArray(),
            .. subtables.ToArray(),
        ];
        var font = TrueTypeFont(65535, gsub);
        // The first table is the cmap, which this font does not need.
        Bytes("GSUB").CopyTo(font, 12);
        return font;
    }

    static (byte[] Clear, byte[] Encrypted) Type1(string[] names) {
        var clear = Bytes(
            "%!PS-AdobeFont-1.0: X\n10 dict begin\n/FontName /X def\n/FontType 1 def\n"
                + "/FontMatrix [0.001 0 0 0.001 0 0] readonly def\n/Encoding StandardEncoding def\n"
                + "/FontBBox {0 0 1000 1000} readonly def\ncurrentdict end\ncurrentfile eexec\n"
        );
        var encrypted = Bytes(
            "0000dup /Private 5000 dict dup begin\n"
                + $"2 index /CharStrings {names.Length} dict dup begin\n"
                + string.Concat(names.Select(name => $"/{name} 4 RD 0000 ND\n"))
                + "end\nend\n"
        );
        var key = 55665;
        for (var i = 0; i < encrypted.Length; i++) {
            encrypted[i] ^= (byte)(key >> 8);
            key = ((encrypted[i] + key) * 52845 + 22719) & 0xffff;
        }
        return (clear, encrypted);
    }

    static byte[] Words(params int[] values) => [
        .. values.SelectMany(value => (byte[])[(byte)(value >> 8), (byte)value]),
    ];

    /// <summary>Fails if the action takes longer. It may never end, so its thread is left behind.</summary>
    internal static void Within(Action action) {
        ExceptionDispatchInfo? error = null;
        var thread = new Thread(() => {
            try {
                action();
            } catch (Exception exception) {
                error = ExceptionDispatchInfo.Capture(exception);
            }
        }) {
            IsBackground = true,
        };
        thread.Start();
        Assert.True(
            thread.Join(TimeSpan.FromSeconds(Seconds)),
            $"Still running after {Seconds} seconds."
        );
        error?.Throw();
    }

    /// <summary>Calls back whenever something begins to go through its numbers.</summary>
    sealed class CountedList(IList<int> numbers, Action read) : IList<int> {
        public int this[int index] {
            get => numbers[index];
            set => throw new NotSupportedException();
        }

        public int Count => numbers.Count;

        public bool IsReadOnly => true;

        public IEnumerator<int> GetEnumerator() {
            read();
            return numbers.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public int IndexOf(int item) => numbers.IndexOf(item);

        public bool Contains(int item) => numbers.Contains(item);

        public void CopyTo(int[] array, int arrayIndex) => numbers.CopyTo(array, arrayIndex);

        public void Add(int item) => throw new NotSupportedException();

        public void Insert(int index, int item) => throw new NotSupportedException();

        public bool Remove(int item) => throw new NotSupportedException();

        public void RemoveAt(int index) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();
    }
}
