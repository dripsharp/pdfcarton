// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdModel;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Where the links of a file lead after it is split.</summary>
public sealed class SplitDestinationTests {
    const string Link = "<</Type/Annot/Subtype/Link/Rect[0 0 9 9]";

    // The pages are the objects 3 to 6. The array of object 7 is shared.
    static readonly string[] links = [
        "/Dest[3 0 R/Fit]",
        "/Dest[4 0 R/XYZ 1 2 0]",
        "/Dest[6 0 R/FitH 5]",
        "/Dest 7 0 R",
        "/A<</S/GoTo/D[5 0 R/Fit]>>",
        "/A<</S/GoTo/D 7 0 R>>",
        // Names in the tree, one of which has its destination in a dictionary.
        "/Dest(a)",
        "/Dest(b)",
        "/A<</S/GoTo/D(c)>>",
        // Names in the old dictionary, and nowhere.
        "/Dest/old",
        "/Dest(old)",
        "/Dest(missing)",
        // A name in a kid whose limits do not have it.
        "/Dest(z)",
        // Damaged: an unknown type, no type, no page, a page number, another object, a missing one.
        "/Dest[3 0 R/Foo]",
        "/Dest[3 0 R]",
        "/A<</S/GoTo/D[3 0 R/Foo]>>",
        "/Dest[null/Fit]",
        "/Dest[1/Fit]",
        "/Dest[<<>>/Fit]",
        "/Dest[99 0 R/Fit]",
        "/A<</S/URI/URI(x)>>",
        "",
    ];

    [Theory]
    [InlineData(
        1,
        1,
        4,
        new[] {
            "0 gone gone gone gone gone 0 gone gone gone gone",
            "gone 0 gone 0 gone 0 gone gone 0 gone gone",
            "gone gone gone gone 0 gone gone gone gone 0 0",
            "gone gone 0 gone gone gone gone 0 gone gone gone",
        }
    )]
    [InlineData(
        2,
        1,
        4,
        new[] { "0 1 gone 1 gone 1 0 gone 1 gone gone", "gone gone 1 gone 0 gone gone 1 gone 0 0" }
    )]
    [InlineData(4, 1, 4, new[] { "0 1 3 1 2 1 0 3 1 2 2" })]
    [InlineData(
        1,
        2,
        3,
        new[] {
            "gone 0 gone 0 gone 0 gone gone 0 gone gone",
            "gone gone gone gone 0 gone gone gone gone 0 0",
        }
    )]
    [InlineData(2, 2, 3, new[] { "gone 0 gone 0 1 0 gone gone 0 1 1" })]
    public void LinksLeadToTheSamePagesAsBefore(
        int length,
        int first,
        int last,
        string[] expected
    ) {
        using var document = Loader.LoadPDF(MixedPdf());
        var splitter = new Splitter();
        splitter.SetSplitAtPage(length);
        splitter.SetStartPage(first);
        splitter.SetEndPage(last);
        var parts = splitter.Split(document);
        Assert.Equal(expected.Length, parts.Count);
        foreach (var (part, targets) in parts.Zip(expected)) {
            Assert.Equal(length, part.NumberOfPages);
            for (var page = 0; page < part.NumberOfPages; page++) {
                var annotations = part.GetPage(page).COSObject.GetCOSArray(COSName.Annots);
                Assert.Equal(links.Length, annotations.Count);
                Assert.Equal(
                    targets + " (missing) (z) none none none gone #1 gone gone none none",
                    string.Join(' ', annotations.Select(link => Target(link, part)))
                );
            }
            part.Dispose();
        }
    }

    // The page in the part, "gone" for null, or what else is there.
    static string Target(COSBase annotation, PDDocument part) {
        var link = (COSDictionary)(annotation is COSObject reference ? reference.GetObject() : annotation);
        var destination = link.GetDictionaryObject(COSName.Dest)
            ?? link.GetCOSDictionary(COSName.A)?.GetDictionaryObject(COSName.D);
        return destination switch {
            null => "none",
            COSArray array => array.GetObject(0) switch {
                null => "gone",
                COSNumber number => $"#{number.IntValue}",
                COSDictionary page
                    when part.Pages.IndexOf(new PDPage(page)) is >= 0 and var index => $"{index}",
                COSDictionary page => page.ContainsKey(COSName.Type) ? "source" : "other",
                var other => other.GetType().Name,
            },
            COSString name => $"({name.String})",
            COSName name => $"/{name.Value}",
            _ => destination.GetType().Name,
        };
    }

    static byte[] MixedPdf() => Pdf([
        "<</Type/Catalog/Pages 2 0 R/Dests<</old[5 0 R/Fit]>>/Names<</Dests<</Kids["
            + "<</Limits[(a)(b)]/Names[(a)[3 0 R/Fit](b)<</D[6 0 R/Fit]>>]>>"
            + "<</Limits[(c)(d)]/Names[(c)[4 0 R/Fit](z)[4 0 R/Fit]]>>]>>>>>>",
        "<</Type/Pages/Count 4/Kids[3 0 R 4 0 R 5 0 R 6 0 R]>>",
        .. Enumerable.Repeat(Page(string.Concat(links.Select(link => $"{Link}{link}>>"))), 4),
        "[4 0 R/Fit]",
    ]);

    // As before, a name tree that cannot be read ends the split.
    [Theory]
    [InlineData("(a)[3 0 R/Foo]")]
    [InlineData("1[3 0 R/Fit]")]
    public void ADamagedNameTreeEndsTheSplit(string names) {
        using var document = Loader.LoadPDF(
            Pdf([
                $"<</Type/Catalog/Pages 2 0 R/Names<</Dests<</Names[{names}(b)[3 0 R/Fit]]>>>>>>",
                "<</Type/Pages/Count 1/Kids[3 0 R]>>",
                Page($"{Link}/Dest(b)>>"),
            ])
        );
        var splitter = new Splitter();
        Assert.Throws<IOException>(() => splitter.Split(document));
        Assert.Throws<IOException>(() => splitter.Split(document));
    }

    // The pages of every part were searched for each link of the whole file.
    [Theory]
    [InlineData(2000, 1)]
    [InlineData(4000, 1)]
    [InlineData(2000, 2000)]
    [InlineData(4000, 4000)]
    public void ThePagesOfAPartAreNotSearchedForEachLink(int pages, int length) {
        using var document = Loader.LoadPDF(LinkedPdf(pages, "", page => $"[{page + 3} 0 R/Fit]"));
        var splitter = new CountingSplitter();
        splitter.SetSplitAtPage(length);
        AssertReversed(splitter.Split(document), pages, length, splitter.Reads);
        Assert.InRange(splitter.Reads.Count, 1, 4 * pages);
    }

    // The names of a node were all read again for each link, and so were the limits of its kids.
    [Theory]
    [InlineData(2000, false)]
    [InlineData(4000, false)]
    [InlineData(2000, true)]
    [InlineData(4000, true)]
    public void TheNameTreeIsReadOnce(int pages, bool kids) {
        var names =
            Enumerable.Range(0, pages).Select(page => $"({Name(page)})[{page + 3} 0 R/Fit]");
        var tree = kids
            ? $"/Kids[{string.Concat(names.Select((name, page) => $"<</Limits[({Name(page)})({Name(page)})]/Names[{name}]>>"))}]"
            : $"/Names[{string.Concat(names)}]";
        using var document = Loader.LoadPDF(
            LinkedPdf(pages, $"/Names<</Dests<<{tree}>>>>", page => $"({Name(page)})")
        );
        var reads = new Counter();
        var root = document.DocumentCatalog.Names.Dests.COSObject;
        foreach (var node in root.GetCOSArray(COSName.Kids)?.Cast<COSDictionary>() ?? [root]) {
            foreach (var key in new[] { COSName.Names, COSName.Limits }) {
                if (node.GetCOSArray(key) is { } array) {
                    node.SetItem(key, new CountingArray(reads, array));
                }
            }
        }
        var splitter = new Splitter();
        splitter.SetSplitAtPage(pages);
        AssertReversed(splitter.Split(document), pages, pages, reads);
        Assert.InRange(reads.Count, pages, 8 * pages);
    }

    static string Name(int page) => $"n{page:D6}";

    // The parts are right too. Looking at them is not counted.
    static void AssertReversed(IList<PDDocument> parts, int pages, int length, Counter reads) {
        var count = reads.Count;
        Assert.Equal(pages / length, parts.Count);
        foreach (var part in parts) {
            var partPages = part.Pages.Select(page => page.COSObject).ToArray();
            Assert.Equal(length, partPages.Length);
            for (var i = 0; i < length; i++) {
                var link = (COSDictionary)partPages[i].GetCOSArray(COSName.Annots).GetObject(0);
                var target = link.GetCOSArray(COSName.Dest).GetObject(0);
                Assert.Same(length == 1 ? null : partPages[length - 1 - i], target);
            }
            part.Dispose();
        }
        reads.Count = count;
    }

    // The link of the first page leads to the last page, and so on.
    static byte[] LinkedPdf(int pages, string catalog, Func<int, string> destination) => Pdf([
        $"<</Type/Catalog/Pages 2 0 R{catalog}>>",
        $"<</Type/Pages/Count {pages}/Kids[{string.Concat(Enumerable.Range(3, pages).Select(n => $"{n} 0 R "))}]>>",
        .. Enumerable
            .Range(0, pages)
            .Select(page => Page($"{Link}/Dest{destination(pages - 1 - page)}>>")),
    ]);

    static string Page(string annotations) =>
        $"<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/Annots[{annotations}]>>";

    static byte[] Pdf(string[] objects) {
        var pdf = new StringBuilder("%PDF-1.7\n");
        var entries = new StringBuilder("0000000000 65535 f \n");
        for (var i = 0; i < objects.Length; i++) {
            entries.Append($"{pdf.Length:D10} 00000 n \n");
            pdf.Append($"{i + 1} 0 obj{objects[i]}\nendobj\n");
        }
        var table = pdf.Length;
        pdf.Append($"xref\n0 {objects.Length + 1}\n{entries}");
        pdf.Append($"trailer<</Size {objects.Length + 1}/Root 1 0 R>>\nstartxref\n{table}\n%%EOF");
        return Encoding.Latin1.GetBytes(pdf.ToString());
    }

    sealed class Counter {
        internal long Count;
    }

    sealed class CountingArray(Counter reads, IEnumerable<COSBase> items) : COSArray([.. items]) {
        public override COSBase GetObject(int index) {
            reads.Count++;
            return base.GetObject(index);
        }

        public override string GetString(int index) {
            reads.Count++;
            return base.GetString(index);
        }
    }

    // Its parts count how often a page is taken from the page tree.
    sealed class CountingSplitter : Splitter {
        internal Counter Reads { get; } = new();

        protected internal override PDDocument CreateNewDocument() {
            var document = base.CreateNewDocument();
            document.Pages.COSObject.SetItem(COSName.Kids, new CountingArray(this.Reads, []));
            return document;
        }
    }
}
