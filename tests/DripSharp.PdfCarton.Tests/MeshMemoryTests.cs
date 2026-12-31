// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.IO.Compression;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.Util;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Triangle meshes (shading types 4 and 5) with far more triangles than fit in memory.</summary>
public sealed class MeshMemoryTests {
    const long Megabyte = 1 << 20;

    // Few enough that a failure takes 150 MB and not the memory of the other tests.
    const int Vertices = 500_000;

    const string Sh = "/S sh";

    const string Fill = "/Pattern cs /P scn 0 0 100 100 re f";

    const string Stroke = "/Pattern CS /P SCN 40 w 30 50 m 70 50 l S";

    [Theory]
    [InlineData(4, 0, Sh)]
    [InlineData(4, 0, Fill)]
    [InlineData(4, 0, Stroke)]
    [InlineData(5, 2, Sh)]
    [InlineData(5, 2, Fill)]
    [InlineData(5, 2, Stroke)]
    // Two rows that are the whole stream.
    [InlineData(5, Vertices / 2, Sh)]
    public void TriangleMeshesStayWithinMemory(int type, int verticesPerRow, string paint) {
        var pdf = Page(type, verticesPerRow, paint, Vertices);
        Assert.InRange(pdf.Length, 1, 20_000);
        // What the first page of a process loads does not count.
        RenderPage(Page(type, Math.Min(verticesPerRow, 2), paint, 100)).Dispose();

        using var page = new SKBitmap(100, 100);
        var peak = PeakLiveMemory(() => {
            using var rendered = RenderPage(pdf);
            rendered.CopyTo(page);
        });

        Assert.InRange(peak, 0, 50 * Megabyte);
        // The mesh is drawn, and so is the page before and after it.
        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        Assert.Equal(SKColors.Lime, page.GetPixel(20, 20));
        Assert.Equal(SKColors.Blue, page.GetPixel(5, 95));
    }

    [Fact]
    public void TrianglesShareTheSideThatTheirFlagNames() {
        // The second triangle goes on from the last two corners, the third from the first and last.
        byte[] first = [.. Vertex(0, 0, 0), .. Vertex(0, 10, 0), .. Vertex(0, 10, 10)];

        Assert.Equal(new SKRect(0, 0, 10, 10), Bounds(4, 0, first));
        Assert.Equal(new SKRect(0, 0, 20, 10), Bounds(4, 0, [.. first, .. Vertex(1, 20, 5)]));
        Assert.Equal(new SKRect(0, 0, 10, 30), Bounds(4, 0, [.. first, .. Vertex(2, 5, 30)]));
        // Without its last byte, a vertex does not count. Nor does what follows a flag of 3.
        Assert.Equal(new SKRect(0, 0, 10, 10), Bounds(4, 0, [.. first, .. Vertex(1, 20, 5)[..^1]]));
        Assert.Equal(new SKRect(0, 0, 10, 10), Bounds(4, 0, [.. first, .. Vertex(3, 20, 5)]));
        // There is no triangle to go on from.
        Assert.Equal(default, Bounds(4, 0, [.. Vertex(1, 20, 5), .. first]));
    }

    [Fact]
    public void OnlyWholeRowsOfALatticeCount() {
        byte[] rows = [
            .. Corner(0, 0),
            .. Corner(10, 0),
            .. Corner(20, 0),
            .. Corner(0, 10),
            .. Corner(10, 10),
            .. Corner(20, 10),
        ];
        byte[] third = [.. Corner(0, 30), .. Corner(10, 30), .. Corner(20, 30)];

        Assert.Equal(new SKRect(0, 0, 20, 10), Bounds(5, 3, rows));
        Assert.Equal(new SKRect(0, 0, 20, 30), Bounds(5, 3, [.. rows, .. third]));
        Assert.Equal(new SKRect(0, 0, 20, 10), Bounds(5, 3, [.. rows, .. third[..^1]]));
        // A single row, or rows of one vertex, have no triangles.
        Assert.Equal(default, Bounds(5, 6, rows));
        Assert.Equal(default, Bounds(5, 1, rows));
        Assert.Equal(default, Bounds(5, 0, rows));
        Assert.Equal(default, Bounds(5, -1, rows));
        Assert.Equal(default, Bounds(5, int.MaxValue, rows));
    }

    static byte[] Vertex(byte flag, byte x, byte y) => [flag, .. Corner(x, y)];

    static byte[] Corner(byte x, byte y) => [x, y, 255, 0, 0];

    static SKRect Bounds(int type, int verticesPerRow, byte[] mesh) {
        using var stream = new COSStream();
        stream.SetInt(COSName.ShadingType, type);
        stream.SetItem(COSName.Colorspace, COSName.Devicergb);
        stream.SetInt(COSName.BitsPerCoordinate, 8);
        stream.SetInt(COSName.BitsPerComponent, 8);
        stream.SetInt(COSName.BitsPerFlag, 8);
        stream.SetInt(COSName.VerticesPerRow, verticesPerRow);
        var decode = new COSArray();
        foreach (var value in (int[])[0, 255, 0, 255, 0, 1, 0, 1, 0, 1]) {
            decode.Add(COSInteger.Get(value));
        }
        stream.SetItem(COSName.Decode, decode);
        using (var output = stream.CreateOutputStream()) {
            output.Write(mesh);
        }
        return PDShading.Create(stream).GetBounds(SKMatrix.Identity, new Matrix());
    }

    /// <summary>A green page with a red mesh in the middle and then a blue corner.</summary>
    static byte[] Page(int type, int verticesPerRow, string paint, int vertices) {
        using var mesh = new MemoryStream();
        using (var deflate = new ZLibStream(mesh, CompressionLevel.SmallestSize, leaveOpen: true)) {
            // In each row of a lattice, x goes from side to side. Two rows are at different heights.
            for (var i = 0; i < vertices; i++) {
                var row = type == 5 ? i / verticesPerRow : i / 2;
                var corner = Corner((byte)(i % 2 * 255), (byte)(row % 2 * 255));
                deflate.Write(type == 5 ? corner : [(byte)(i < 3 ? 0 : 1), .. corner]);
            }
        }
        return Pdf(
            "/MediaBox[0 0 100 100]/Resources<</Shading<</S 5 0 R>>"
                + "/Pattern<</P<</PatternType 2/Shading 5 0 R>>>>>>",
            "4 0 R",
            Stream("", Bytes($"0 1 0 rg 0 0 100 100 re f q {paint} Q 0 0 1 rg 0 0 10 10 re f")),
            Stream(
                $"/ShadingType {type}/ColorSpace/DeviceRGB/BitsPerCoordinate 8/BitsPerComponent 8"
                    + $"/BitsPerFlag 8/VerticesPerRow {verticesPerRow}"
                    + "/Decode[49 51 49 51 0 1 0 1 0 1]/Filter/FlateDecode",
                mesh.ToArray()
            )
        );
    }
}
