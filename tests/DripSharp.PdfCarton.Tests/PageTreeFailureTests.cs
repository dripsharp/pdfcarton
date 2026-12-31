#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdModel;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;
using static DripSharp.PdfCarton.Tests.HostileFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>A change to a page tree is made completely or not at all.</summary>
public class PageTreeFailureTests {
    public enum Change {
        Add,
        InsertBefore,
        InsertAfter,
        Remove,
        RemoveAt,
    }

    static COSDictionary Node(params COSDictionary[] kids) {
        var array = new COSArray();
        var node = new COSDictionary();
        foreach (var kid in kids) {
            array.Add(kid);
            kid.SetItem(COSName.Parent, node);
        }
        node.SetItem(COSName.Type, COSName.Pages);
        node.SetItem(COSName.Kids, array);
        node.SetInt(COSName.Count, kids.Sum(kid => kid.GetInt(COSName.Count, 1)));
        return node;
    }

    static COSBase[] Kids(COSDictionary node) {
        var kids = node.GetCOSArray(COSName.Kids);
        return [.. Enumerable.Range(0, kids.Count).Select(kids.GetObject)];
    }

    static void Apply(Change change, PDPageTree tree, PDPage page, PDPage added) {
        switch (change) {
            case Change.Add:
                tree.Add(added);
                break;
            case Change.InsertBefore:
                tree.InsertBefore(added, page);
                break;
            case Change.InsertAfter:
                tree.InsertAfter(added, page);
                break;
            case Change.Remove:
                tree.Remove(page);
                break;
            case Change.RemoveAt:
                tree.Remove(0);
                break;
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("7")]
    public void AddToARootWithoutKidsChangesNothing(string? kids) {
        var root = Node();
        root.RemoveItem(COSName.Kids);
        if (kids != null) {
            root.SetItem(COSName.Kids, COSInteger.Get(long.Parse(kids)));
        }
        var held = root.GetDictionaryObject(COSName.Kids);
        var page = new PDPage();
        var other = Node(page.COSObject);

        Assert.Throws<IOException>(() => new PDPageTree(root).Add(page));

        Assert.Same(other, page.COSObject.GetCOSDictionary(COSName.Parent));
        Assert.Same(held, root.GetDictionaryObject(COSName.Kids));
        Assert.Equal(0, root.GetInt(COSName.Count));
    }

    static PDDocument WithoutKids() => Loader.LoadPDF(
        Numbered([Bytes("<</Type/Catalog/Pages 2 0 R>>"), Bytes("<</Type/Pages/Count 0>>")])
    );

    [Fact]
    public void AddPageToAFileWithoutKidsChangesNothing() {
        using var document = WithoutKids();
        var page = new PDPage();

        Assert.Throws<IOException>(() => document.AddPage(page));

        Assert.False(page.COSObject.ContainsKey(COSName.Parent));
        Assert.Equal(0, document.NumberOfPages);
        Assert.False(document.Pages.COSObject.ContainsKey(COSName.Kids));
    }

    [Fact]
    public void ImportingAndMergingIntoAFileWithoutKidsReportTheDamage() {
        using var document = WithoutKids();
        using var source = new PDDocument();
        source.AddPage(new PDPage());

        Assert.Throws<IOException>(() => document.ImportPage(source.GetPage(0)));
        Assert.Throws<IOException>(() => new PDFMergerUtility().AppendDocument(document, source));

        Assert.Equal(0, document.NumberOfPages);
        Assert.Equal(1, source.NumberOfPages);
        Assert.Same(
            source.Pages.COSObject,
            source.GetPage(0).COSObject.GetCOSDictionary(COSName.Parent)
        );
    }

    // Changing the count of a read-only node fails after the counts below it.
    [Theory]
    [InlineData(Change.Add)]
    [InlineData(Change.InsertBefore)]
    [InlineData(Change.InsertAfter)]
    [InlineData(Change.Remove)]
    [InlineData(Change.RemoveAt)]
    public void AReadOnlyNodeAboveLeavesTheTreeAsItWas(Change change) {
        var page = new PDPage();
        var node = Node(page.COSObject);
        var root = Node(node);
        node.SetItem(COSName.Parent, root.AsUnmodifiableDictionary());
        var added = new PDPage();

        Assert.Throws<NotSupportedException>(() =>
            Apply(change, new PDPageTree(node), page, added)
        );

        Assert.Equal([page.COSObject], Kids(node));
        Assert.Equal(1, node.GetInt(COSName.Count));
        Assert.Equal(1, root.GetInt(COSName.Count));
        Assert.Same(node, page.COSObject.GetCOSDictionary(COSName.Parent));
        Assert.False(added.COSObject.ContainsKey(COSName.Parent));
    }

    [Theory]
    [InlineData(Change.Add)]
    [InlineData(Change.InsertBefore)]
    [InlineData(Change.InsertAfter)]
    public void AReadOnlyPageIsNotAdded(Change change) {
        var page = new PDPage();
        var root = Node(page.COSObject);
        var added = new PDPage(new PDPage().COSObject.AsUnmodifiableDictionary());

        Assert.Throws<NotSupportedException>(() =>
            Apply(change, new PDPageTree(root), page, added)
        );

        Assert.Equal([page.COSObject], Kids(root));
        Assert.Equal(1, root.GetInt(COSName.Count));
    }

    // The parent of node 3 is read from the file by the change, which fails if the stack is nearly used up.
    [Theory]
    [InlineData(Change.Add)]
    [InlineData(Change.InsertBefore)]
    [InlineData(Change.InsertAfter)]
    [InlineData(Change.Remove)]
    public void AParentThatCannotBeReadLeavesTheTreeAsItWas(Change change) {
        using var document = Loader.LoadPDF(
            Numbered([
                Bytes("<</Type/Catalog/Pages 2 0 R/Node 3 0 R>>"),
                Bytes("<</Type/Pages/Kids[3 0 R]/Count 2>>"),
                Bytes("<</Type/Pages/Parent 6 0 R/Kids[4 0 R 5 0 R]/Count 2>>"),
                Bytes("<</Type/Page/Parent 3 0 R>>"),
                Bytes("<</Type/Page/Parent 3 0 R>>"),
                Bytes("<</Type/Pages/Kids[3 0 R]/Count 2>>"),
            ])
        );
        var node = document.DocumentCatalog.COSObject.GetCOSDictionary(COSName.GetPDFName("Node"));
        var kids = Kids(node);
        var page = new PDPage((COSDictionary)kids[0]);
        Assert.Same(node, page.COSObject.GetCOSDictionary(COSName.Parent));
        var parent = Assert.IsType<COSObject>(node.GetItem(COSName.Parent));
        Assert.False(parent.IsDereferenced);
        var added = new PDPage();
        var tree = new PDPageTree(node);
        // Compiles all that is needed, so that the compiler does not run on the last of the stack.
        foreach (var warm in Enum.GetValues<Change>()) {
            var first = new PDPage();
            Apply(warm, new PDPageTree(Node(Node(first.COSObject))), first, new PDPage());
        }

        Exception? thrown = null;
        var thread = new Thread(
            () => thrown = Record.Exception(() =>
                    AtTheEndOfTheStack(() => Apply(change, tree, page, added))
                ),
            maxStackSize: 1024 * 1024
        );
        thread.Start();
        thread.Join();

        Assert.IsType<InsufficientExecutionStackException>(thrown);
        Assert.False(parent.IsDereferenced);
        Assert.Equal(kids, Kids(node));
        Assert.Equal(2, node.GetInt(COSName.Count));
        Assert.Same(node, page.COSObject.GetCOSDictionary(COSName.Parent));
        Assert.False(added.COSObject.ContainsKey(COSName.Parent));

        // With enough of the stack the same change is made, and reaches the top.
        Apply(change, tree, page, added);
        var expected = change == Change.Remove ? 1 : 3;
        Assert.Equal(expected, Kids(node).Length);
        Assert.Equal(expected, node.GetInt(COSName.Count));
        Assert.Equal(expected, ((COSDictionary)parent.GetObject()).GetInt(COSName.Count));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void AtTheEndOfTheStack(Action action) {
        if (RuntimeHelpers.TryEnsureSufficientExecutionStack()) {
            AtTheEndOfTheStack(action);
        } else {
            action();
        }
        GC.KeepAlive(action);
    }

    [Theory]
    [InlineData(Change.Add, "abN", 4, 2)]
    [InlineData(Change.InsertBefore, "Nab", 4, 3)]
    [InlineData(Change.InsertAfter, "aNb", 4, 3)]
    [InlineData(Change.Remove, "b", 2, 1)]
    [InlineData(Change.RemoveAt, "b", 2, 1)]
    public void AValidTreeChangesAsBefore(Change change, string order, int count, int nodeCount) {
        var a = new PDPage();
        var b = new PDPage();
        var node = Node(a.COSObject, b.COSObject);
        var last = new PDPage();
        var root = Node(node, last.COSObject);
        var added = new PDPage();
        var tree = new PDPageTree(root);

        Apply(change, tree, a, added);

        var toRoot = change == Change.Add;
        var expected = order
            .Select(name => name == 'a'
                ? a
                : name == 'b'
                    ? b
                    : added
            )
            .Where(page => !toRoot || page != added)
            .Select(page => (COSBase)page.COSObject);
        Assert.Equal(expected, Kids(node));
        Assert.Equal(
            toRoot ? [node, last.COSObject, added.COSObject] : [node, last.COSObject],
            Kids(root)
        );
        Assert.Equal(count, tree.Count);
        Assert.Equal(nodeCount, node.GetInt(COSName.Count));
        Assert.Equal(count, tree.Count());
        if (change is Change.Add or Change.InsertBefore or Change.InsertAfter) {
            Assert.Same(toRoot ? root : node, added.COSObject.GetCOSDictionary(COSName.Parent));
        }
    }
}
