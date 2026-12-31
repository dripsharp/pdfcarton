// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Page labels of files whose /Count is not the number of pages that they have.</summary>
public sealed class PageLabelCountTests {
    const string Page = "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>";

    // The labels of one page take a few KB. Those of the pages claimed here take over 300 MB.
    const long MaximumAllocation = 16 * 1024 * 1024;

    [Theory]
    [InlineData("2000000", false)]
    [InlineData("2000000", true)]
    // By label, this many would take all the memory of the PC if the test failed.
    [InlineData("2147483647", false)]
    public void ClaimedPagesHaveNoLabels(string count, bool byLabel) {
        // The first look at any labels also allocates for the code that it runs.
        AssertOneLabel("1", byLabel);

        Assert.InRange(AssertOneLabel(count, byLabel), 0, MaximumAllocation);
    }

    static long AssertOneLabel(string count, bool byLabel) {
        using var document = Load("0<</S/D>>", count, "4 0 R", Page);
        var labels = document.DocumentCatalog.PageLabels;
        var before = GC.GetAllocatedBytesForCurrentThread();
        if (byLabel) {
            Assert.Equal(
                new Dictionary<string, int> { ["1"] = 0 },
                labels.GetPageIndicesByLabels()
            );
        } else {
            Assert.Equal(["1"], labels.GetLabelsByPageIndices());
        }
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    /// <summary>The number of pages in the root, its kids, the other objects from 4 and the labels.</summary>
    public static TheoryData<string, string, string[], string[]> DamagedTrees => new() {
        // Pages without a type and missing ones can be opened, so they have labels. Numbers can not.
        { "1000", "4 0 R null 9 0 R 7", ["<</MediaBox[0 0 9 9]>>"], ["1", "2", "3"] },
        // The same page twice is two pages.
        { "1000", "4 0 R 4 0 R", [Page], ["1", "2"] },
        // A node that contains itself and the root.
        {
            "1000",
            "4 0 R 5 0 R",
            [Page, "<</Type/Pages/Count 1000/Kids[4 0 R 5 0 R 2 0 R]>>"],
            ["1", "2"]
        },
        // Nodes that share their kids.
        {
            "1000",
            "4 0 R 5 0 R 4 0 R",
            [
                "<</Type/Pages/Count 500/Kids 6 0 R>>",
                "<</Type/Pages/Count 500/Kids 6 0 R>>",
                "[7 0 R 7 0 R]",
                Page,
            ],
            ["1", "2"]
        },
        { "1000", "4 0 R", ["<</Type/Pages/Count 1000>>"], [] },
        { "1000", "", [], [] },
        { "-1", "4 0 R", [Page], [] },
        // Fewer than there are.
        { "1", "4 0 R 4 0 R", [Page], ["1"] },
    };

    [Theory]
    [MemberData(nameof(DamagedTrees))]
    public void DamagedTreesHaveLabelsForTheirPages(
        string count,
        string kids,
        string[] objects,
        string[] expected
    ) {
        using var document = Load("0<</S/D>>", count, kids, objects);

        AssertLabels(expected, document);
    }

    // Each level has the next one twice, for 2^31 pages, all of which are the same one.
    [Fact]
    public void NodesThatAreRepeatedCountOnce() {
        const int depth = 31;
        string[] nodes = [
            .. Enumerable
                .Range(5, depth - 1)
                .Select(next => $"<</Type/Pages/Count 2147483647/Kids[{next} 0 R {next} 0 R]>>"),
            Page,
        ];
        using var document = Load("0<</S/D>>", "2147483647", "4 0 R 4 0 R", nodes);

        AssertLabels(["1", "2"], document);
    }

    // Deep enough to end the process, or be refused, if this were recursive.
    [Fact]
    public void DeepTreesHaveLabels() {
        const int depth = 20_000;
        string[] nodes = [
            .. Enumerable
                .Range(5, depth)
                .Select(next => $"<</Type/Pages/Count 1/Kids[{next} 0 R]>>"),
            Page,
        ];
        using var document = Load("0<</S/D>>", "1", "4 0 R", nodes);

        AssertLabels(["1"], document);
    }

    [Theory]
    [InlineData("0<</S/D>>", "1 2 3 4 5 6")]
    [InlineData("0<</S/r>>3<</S/D>>", "i ii iii 1 2 3")]
    [InlineData("0<</S/R/St 8>>4<</S/R/St 1999>>", "VIII IX X XI MCMXCIX MM")]
    [InlineData("0<</S/a/St 25>>3<</S/A>>", "y z aa A B C")]
    [InlineData(
        "0<</S/D/P(A-)/St 7>>2<</P(Cover)>>3<</S/r/P(App )>>",
        "A-7 A-8 Cover App i App ii App iii"
    )]
    // The pages before the first range have numbers.
    [InlineData("2<</S/A>>", "1 2 A B C D")]
    // Ranges that start at the end of the document or beyond it.
    [InlineData("0<</S/r>>4<</S/D>>6<</S/A>>900<</S/D/P(X)>>", "i ii iii iv 1 2")]
    [InlineData("0<</S/D/St 3>>2000000000<</S/D>>", "3 4 5 6 7 8")]
    public void LabelsOfValidFilesAreForAllPages(string ranges, string expected) {
        // The labels are separated by a space, and "App " and its number are one of them.
        var labels =
            expected.Replace("App ", "App_").Split(' ').Select(label => label.Replace('_', ' '));
        string[] all = [.. labels];

        using var flat = Load(
            ranges,
            "6",
            "4 0 R 5 0 R 6 0 R 7 0 R 8 0 R 9 0 R",
            [.. Enumerable.Repeat(Page, 6)]
        );
        AssertLabels(all, flat);

        using var nested = Load(
            ranges,
            "6",
            "4 0 R 5 0 R 6 0 R",
            Page,
            "<</Type/Pages/Parent 2 0 R/Count 4/Kids[7 0 R 8 0 R 9 0 R]>>",
            Page,
            Page,
            "<</Type/Pages/Parent 5 0 R/Count 2/Kids[10 0 R 11 0 R]>>",
            Page,
            Page,
            Page
        );
        AssertLabels(all, nested);
    }

    [Fact]
    public void LabelsFollowPagesThatAreAddedAndRemoved() {
        using var document = new PDDocument();
        var labels = new PDPageLabels(document);
        Assert.Empty(labels.GetLabelsByPageIndices());

        document.AddPage(new PDPage());
        document.AddPage(new PDPage());
        Assert.Equal(["1", "2"], labels.GetLabelsByPageIndices());

        document.RemovePage(0);
        Assert.Equal(["1"], labels.GetLabelsByPageIndices());
    }

    static void AssertLabels(string[] expected, PDDocument document) {
        var labels = document.DocumentCatalog.PageLabels;
        Assert.Equal(expected, labels.GetLabelsByPageIndices());
        Assert.Equal(
            expected.Select((label, index) => (label, index)).ToDictionary(),
            labels.GetPageIndicesByLabels()
        );
    }

    /// <summary>A file with these label ranges and page tree. The objects are numbered from 4.</summary>
    static PDDocument Load(string ranges, string count, string kids, params string[] objects) =>
        Loader.LoadPDF(
            HostileFileTests.Numbered([
                Bytes("<</Type/Catalog/Pages 2 0 R/PageLabels 3 0 R>>"),
                Bytes($"<</Type/Pages/Count {count}/Kids[{kids}]>>"),
                Bytes($"<</Nums[{ranges}]>>"),
                .. objects.Select(Bytes),
            ])
        );
}
