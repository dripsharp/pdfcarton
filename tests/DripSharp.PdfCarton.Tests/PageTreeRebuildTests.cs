// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Files without a cross-reference table, whose page trees lose the kids that cannot be read.
/// </summary>
public sealed class PageTreeRebuildTests {
    // Objects that all files have besides the catalog and the root. 90 and up do not exist.
    const string Objects = "3 0 obj<</Type/Page>>endobj\n"
        + "4 0 obj<</Type/Page>>endobj\n"
        + "5 0 obj<</Type/Page>>endobj\n"
        + "6 0 obj<</Type/Pages/Kids[3 0 R 90 0 R]>>endobj\n"
        + "7 0 obj<</Type/Pages/Kids[91 0 R 4 0 R]>>endobj\n"
        + "8 0 obj<</Type/Font>>endobj\n"
        + "9 0 obj null endobj\n";

    // The expected values are what removing the kids one by one gave.
    [Theory]
    [InlineData("", "", 0)]
    [InlineData("3 4 5", "3 4 5", 3)]
    [InlineData("90 91 92", "", 0)]
    [InlineData("90 90 90", "", 0)]
    [InlineData("3 90 4 91 5", "3 4 5", 3)]
    [InlineData("90 3 90 4 90", "3 4", 2)]
    [InlineData("9 3 9", "3", 1)]
    // A page may be listed twice, but not a node.
    [InlineData("3 4 3", "3 4 3", 3)]
    [InlineData("6 6", "6", 1)]
    // The first ones of a node that is listed again are removed, not the last ones.
    [InlineData("6 5 6", "5 6", 2)]
    [InlineData("6 5 6 90 4 6 3", "5 4 6 3", 4)]
    [InlineData("6 7 6 5 7", "6 5 7", 3)]
    // The root lists itself. It is not known to be a node until it is found as a kid.
    [InlineData("3 2 4", "3 4", 4)]
    [InlineData("90 3 2 4 2 91", "3 4", 4)]
    // Other dictionaries are kept, but not counted.
    [InlineData("8 3 90", "8 3", 1)]
    public void ARebuiltTreeKeepsTheKidsThatCanBeRead(string kids, string kept, int count) {
        using var document = Load(Pdf(References(kids), Objects));

        Assert.Equal((kept, count), Node(document, 2));
    }

    [Fact]
    public void KidsThatAreNotReferencesAreRemoved() {
        using var document = Load(
            Pdf("3 0 R 1 1 1.0 /A null 90 0 R (a) <</Type/Page>> 4 0 R [5 0 R] true", Objects)
        );

        Assert.Equal(("3 4", 2), Node(document, 2));
    }

    // The nodes 10 and 11 have the same array of kids as the root.
    [Theory]
    [InlineData("3 90 10 4 90", "3 4", 4, 2)]
    [InlineData("90 10 3 11 91 4", "3 4", 6, 4)]
    [InlineData("90 6 10 3 6 11 4", "3 4", 7, 4)]
    [InlineData("6 5 10 6 6 4", "5 4", 5, 2)]
    public void NodesThatShareTheirKidsKeepTheSameOnes(
        string kids,
        string kept,
        int count,
        int countOf10
    ) {
        using var document = Load(
            Pdf(
                null,
                Objects
                    + "10 0 obj<</Type/Pages/Kids 12 0 R>>endobj\n"
                    + "11 0 obj<</Type/Pages/Kids 12 0 R>>endobj\n"
                    + $"12 0 obj[{References(kids)}]endobj\n"
            )
        );

        Assert.Equal((kept, count), Node(document, 2));
        Assert.Equal((kept, countOf10), Node(document, 10));
    }

    // Each kid to remove was searched for from the start of the array, so that a file with
    // 4,000 kids took millions of comparisons.
    [Theory]
    [InlineData("missing objects")]
    [InlineData("names")]
    [InlineData("one node")]
    [InlineData("missing objects between nodes")]
    public void RemovingKidsTakesAFewComparisonsForEach(string removed) {
        const int half = 2_000;
        var comparisons = new StrongBox<long>();
        COSObject Kid(COSName? type) {
            var node = type == null ? null : new COSDictionary();
            node?.SetItem(COSName.Type, type);
            return new CountingKid(node, comparisons);
        }
        IEnumerable<COSBase> Kids(int count, Func<COSBase> kid) =>
            Enumerable.Range(0, count).Select(_ => kid());
        var node = Kid(COSName.Pages);
        var kids = removed switch {
            "missing objects" => Kids(half, () => Kid(COSName.Page))
                .Concat(Kids(half, () => Kid(null))),
            "names" => Kids(half, () => Kid(COSName.Page)).Concat(Kids(half, () => COSName.A)),
            "one node" => Kids(half, () => Kid(COSName.Page)).Concat(Kids(half + 1, () => node)),
            _ => Kids(half, () => Kid(COSName.Pages)).SelectMany(kid => new[] { kid, Kid(null) }),
        };
        var array = new COSArray();
        foreach (var kid in kids) {
            array.Add(kid);
        }

        using var source = new RandomAccessReadBuffer(Pdf("", Objects));
        using var document = new ParserWithKids(source, array).Parse();

        Assert.Equal(removed == "one node" ? half + 1 : half, array.Count);
        Assert.InRange(comparisons.Value, 0, 20 * half);
    }

    // The first half of the streams ends in the middle of the file, and the second half nowhere.
    [Fact]
    public void PagesWhoseStreamsHaveNoEndAreRemoved() {
        const int half = 500;
        var numbers = Enumerable.Range(3, 2 * half).ToArray();
        var streams = numbers.Select(number => $"{number} 0 obj<</Type/Page>>stream\n{(number == half + 2 ? "\nendstream\nendobj\n" : "")}");
        using var document =
            Load(Pdf(References(string.Join(' ', numbers)), string.Concat(streams)));

        Assert.Equal((string.Join(' ', numbers.Take(half)), half), Node(document, 2));
    }

    sealed class ParserWithKids(IRandomAccessRead source, COSArray kids) : PDFParser(source) {
        protected internal override void CheckPages(COSDictionary root) {
            root.GetCOSDictionary(COSName.Pages).SetItem(COSName.Kids, kids);
            base.CheckPages(root);
        }
    }

    sealed class CountingKid(COSBase? @object, StrongBox<long> comparisons) : COSObject(@object) {
        public override bool Equals(object? other) {
            comparisons.Value++;
            return base.Equals(other);
        }

        public override int GetHashCode() => base.GetHashCode();
    }

    static PDDocument Load(byte[] pdf) => Loader.LoadPDF(pdf);

    static string References(string numbers) => string.Concat(
        numbers.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(number => $"{number} 0 R ")
    );

    static byte[] Pdf(string? kids, string objects) => Bytes(
        "%PDF-1.7\n1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj\n"
            + $"2 0 obj<</Type/Pages/Count 99/Kids {(kids == null ? "12 0 R" : $"[{kids}]")}>>endobj\n"
            + objects
    );

    static (string Kids, int Count) Node(PDDocument document, int number) {
        var node = Assert.IsType<COSDictionary>(
            document.Document.GetObjectFromPool(new COSObjectKey(number, 0)).GetObject()
        );
        var kids = node.GetCOSArray(COSName.Kids).ToList();
        return (
            string.Join(' ', kids.Select(kid => Assert.IsType<COSObject>(kid).ObjectNumber)),
            node.GetInt(COSName.Count)
        );
    }
}
