// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Fixup.Processor;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Parser;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Fields that share a long array of kids. All of it was read for each field, to find a kid with a
/// name. The tests count how often a kid is taken from an array: once for each field and kid was
/// <c>count * count</c> times, and now it is a few times <c>count</c>.
/// </summary>
public sealed class SharedFieldKidsTests {
    const string Unnamed = "<<>>";

    [Theory]
    [InlineData(2000, false)]
    [InlineData(4000, false)]
    [InlineData(2000, true)]
    [InlineData(4000, true)]
    public void TheFieldsOfAFormReadSharedKidsOnce(int count, bool isLastKidNamed) {
        using var document = Loader.LoadPDF(HostileFile(count, isLastKidNamed));
        var form = document.DocumentCatalog.AcroForm;
        var reads = CountReads(form.COSObject.GetCOSArray(COSName.Fields));

        var fields = form.Fields;

        Assert.Equal(count, reads.Count);
        Assert.Equal(count, fields.Count);
        Assert.All(
            fields,
            field => Assert.IsType(
                isLastKidNamed ? typeof(PDNonTerminalField) : typeof(PDTextField),
                field
            )
        );
    }

    // Each field that shares the kids is the only kid of another one.
    [Theory]
    [InlineData(2000)]
    [InlineData(4000)]
    public void AWalkThroughNestedFieldsReadsSharedKidsOnce(int count) {
        using var document = Loader.LoadPDF(HostileFile(count, false));
        var form = document.DocumentCatalog.AcroForm;
        var fields = form.COSObject.GetCOSArray(COSName.Fields);
        var reads = CountReads(fields);
        for (var i = 0; i < count; i++) {
            var parent = new COSDictionary();
            parent.SetString(COSName.T, $"p{i}");
            var kids = new COSArray();
            kids.Add(fields.Get(i));
            parent.SetItem(COSName.Kids, kids);
            fields.Set(i, parent);
        }

        var names = form.FieldTree.Select(field => field.FullyQualifiedName).ToList();

        Assert.Equal(
            Enumerable.Range(0, count).SelectMany(i => new[] { $"p{i}", $"p{i}.f{i}" }),
            names
        );
        Assert.Equal(count, reads.Count);

        reads.Count = 0;
        using var exported = form.ExportFDF();
        Assert.Equal(count, exported.Catalog.FDF.Fields.Count);
        Assert.Equal(count, reads.Count);
    }

    [Theory]
    [InlineData(2000)]
    [InlineData(4000)]
    public void AMergeReadsSharedKidsOnce(int count) {
        using var source = Loader.LoadPDF(HostileFile(count, false));
        using var destination = Loader.LoadPDF(HostileFile(count, false));
        var sourceForm = source.DocumentCatalog.AcroForm;
        var form = destination.DocumentCatalog.AcroForm;
        var sourceReads = CountReads(sourceForm.COSObject.GetCOSArray(COSName.Fields));
        var destinationReads = CountReads(form.COSObject.GetCOSArray(COSName.Fields));
        var cloner = new CountingCloner(destination);

        new PDFMergerUtility().AcroFormLegacyMode(cloner, form, sourceForm);

        // The source's kids are read for its fields, and once more to copy them.
        Assert.InRange(sourceReads.Count, count, 2 * count);
        Assert.Equal(count, destinationReads.Count);
        // The copies are read once for the names, once when the first field is added to the form,
        // and once to look for shared arrays.
        Assert.InRange(cloner.Reads.Count, count, 3 * count);
        Assert.Equal(
            Enumerable
                .Range(0, count)
                .Select(i => $"f{i}")
                .Concat(Enumerable.Range(1, count).Select(i => $"dummyFieldName{i}")),
            form.Fields.Select(field => field.PartialName)
        );
    }

    // The array of kids was written again for each field, 125 MB in all for 4,000 in each file.
    [Theory]
    [InlineData(2000)]
    [InlineData(4000)]
    public void AMergeWritesSharedKidsOnce(int count) {
        var pdf = HostileFile(count, false);

        var file = Merge(pdf, pdf);

        // It has 4 * count fields and kids. They take about 17 bytes each. Before, it was 1,400 for a count
        // of 2,000, and twice that for twice the count.
        Assert.InRange(file.Length, 1, 4 * count * 50);
        using var merged = Loader.LoadPDF(file);

        var fields = merged.DocumentCatalog.AcroForm.Fields;
        Assert.Equal(2 * count, fields.Count);
        Assert.Equal(2 * count, fields.Select(field => field.PartialName).Distinct().Count());
        Assert.All(fields, field => Assert.IsType<PDTextField>(field));
    }

    // The field b.c has no type, so it is a field only because the merge names its kid, object 5.
    // Then its full name is taken, and the last field, which has the same, needs another.
    [Fact]
    public void AKidThatAMergeNamesCountsForTheFieldsAfterIt() {
        var source = Pdf(
            "<</T(a)/FT/Tx/Kids 6 0 R>>5 0 R<</T(b)/Kids[<</T(c)/Kids 6 0 R>>]>><</T(b.c)/FT/Tx>>",
            "<</FT/Tx>>",
            "[5 0 R]"
        );

        using var merged = Loader.LoadPDF(Merge(Pdf("<</FT/Tx>>", "null", "null"), source));

        Assert.Equal(
            [null, "a", "dummyFieldName1", "b", "dummyFieldName2"],
            merged.DocumentCatalog.AcroForm.Fields.Select(field => field.PartialName)
        );
    }

    [Theory]
    [InlineData(2000)]
    [InlineData(4000)]
    public void PreflightReadsSharedKidsOnce(int count) {
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        foreach (var name in configuration.ProcessNames.ToArray()) {
            if (name != PreflightConfiguration.AcroFormProcess) {
                configuration.RemoveProcess(name);
            }
        }
        using var input = new RandomAccessReadBuffer(HostileFile(count, false));
        using var document =
            (PreflightDocument)new PreflightParser(input).Parse(Format.PdfA1b, configuration);
        var form = document.DocumentCatalog.GetAcroForm(null);
        var reads = CountReads(form.COSObject.GetCOSArray(COSName.Fields));

        document.Validate();

        // For the names, and for each of the two loops over widgets.
        Assert.Equal(3 * count, reads.Count);
    }

    // The fields are found through the widgets of a page, because the form lists none.
    [Theory]
    [InlineData(2000)]
    [InlineData(4000)]
    public void RebuildingTheFieldsReadsSharedKidsOnce(int count) {
        using var document = Loader.LoadPDF(HostileFile(count, false));
        var form = document.DocumentCatalog.AcroForm;
        var fields = form.COSObject.GetCOSArray(COSName.Fields);
        var reads = CountReads(fields);
        var widgets = new COSArray();
        for (var i = 0; i < count; i++) {
            var widget = new COSDictionary();
            widget.SetItem(COSName.Subtype, COSName.GetPDFName("Widget"));
            widget.SetItem(COSName.Parent, fields.Get(i));
            widgets.Add(widget);
        }
        document.GetPage(0).COSObject.SetItem(COSName.Annots, widgets);
        form.COSObject.SetItem(COSName.Fields, new COSArray());

        new AcroFormOrphanWidgetsProcessor(document).Process();

        // Once to make the fields, and once to go through them.
        Assert.Equal(2 * count, reads.Count);
        Assert.Equal(count, form.Fields.Count);
    }

    // As when the time of a page is up while a kid is loaded.
    [Fact]
    public void AnArrayThatCouldNotBeReadIsReadAgain() {
        var named = new COSDictionary();
        named.SetString(COSName.T, "a");
        var array = new FailingArray([new COSDictionary(), named]);
        var kids = new NamedKids();

        Assert.Throws<PageLimitException>(() => kids.IsAnyIn(array));
        array.Fails = false;

        Assert.True(kids.IsAnyIn(array));
    }

    // Gives all fields the same counting array instead of the one that they share.
    static Counter CountReads(COSArray fields) {
        var reads = new Counter();
        CountingArray? kids = null;
        for (var i = 0; i < fields.Count; i++) {
            var field = (COSDictionary)fields.GetObject(i);
            kids ??= new CountingArray(reads, field.GetCOSArray(COSName.Kids));
            field.SetItem(COSName.Kids, kids);
        }
        // Setting the item reads the array too.
        reads.Count = 0;
        return reads;
    }

    // As many fields as kids. All fields have the same array of kids, object 5.
    static byte[] HostileFile(int count, bool isLastKidNamed) => Pdf(
        string.Concat(Enumerable.Range(0, count).Select(i => $"<</T(f{i})/FT/Tx/Kids 5 0 R>>")),
        $"[{string.Concat(Enumerable.Repeat(Unnamed, count - 1))}{(isLastKidNamed ? "<</T(k)>>" : Unnamed)}]"
    );

    // The objects given start at 5.
    static byte[] Pdf(string fields, params string[] others) {
        string[] objects = [
            "<</Type/Catalog/Pages 2 0 R/AcroForm 4 0 R>>",
            "<</Type/Pages/Kids[3 0 R]/Count 1>>",
            "<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>",
            $"<</Fields[{fields}]>>",
            .. others,
        ];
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

    static byte[] Merge(params byte[][] files) {
        var merger = new PDFMergerUtility();
        foreach (var file in files) {
            merger.AddSource(new RandomAccessReadBuffer(file));
        }
        using var merged = new MemoryStream();
        merger.DestinationStream = merged;
        merger.MergeDocuments(null!);
        return merged.ToArray();
    }

    sealed class Counter {
        internal long Count;
    }

    sealed class CountingArray(Counter reads, IEnumerable<COSBase> items) : COSArray([.. items]) {
        public override COSBase GetObject(int index) {
            reads.Count++;
            return base.GetObject(index);
        }

        public override COSBase Get(int index) {
            reads.Count++;
            return base.Get(index);
        }
    }

    sealed class FailingArray(COSBase[] items) : COSArray(items) {
        internal bool Fails { get; set; } = true;

        public override COSBase GetObject(int index) =>
            this.Fails && index == 1 ? throw new PageLimitException("") : base.GetObject(index);
    }

    // Counts the reads of the kids of the copied fields.
    sealed class CountingCloner(PDDocument destination) : PDFCloneUtility(destination) {
        readonly Dictionary<COSArray, CountingArray> counting = [];

        internal Counter Reads { get; } = new();

        public override T CloneForNewDocument<T>(T @base) {
            var clone = base.CloneForNewDocument(@base);
            if (clone is COSDictionary field
                && field.GetCOSArray(COSName.Kids) is { } kids and not CountingArray
            ) {
                if (!this.counting.TryGetValue(kids, out var array)) {
                    this.counting[kids] = array = new CountingArray(this.Reads, kids);
                }
                var count = this.Reads.Count;
                field.SetItem(COSName.Kids, array);
                this.Reads.Count = count;
            }
            return clone;
        }
    }
}
