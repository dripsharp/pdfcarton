// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/GouraudShadingContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

abstract class GouraudShadingContext : TriangleBasedShadingContext {
    // Read as they are drawn, never kept.
    IEnumerable<ShadedTriangle> triangles;

    bool isDataEmpty = true;

    protected internal GouraudShadingContext(
        PDShading shading,
        ColorModel colorModel,
        SKMatrix xform,
        Matrix matrix
    )
        : base(shading, colorModel, xform, matrix) {
        this.triangles = Array.Empty<ShadedTriangle>();
    }

    internal void SetTriangles(IEnumerable<ShadedTriangle> triangles) {
        this.triangles = triangles;
    }

    protected internal override IDictionary<PixelPoint, int> CalcPixelTable(SKRectI deviceBounds) {
        return JavaCompat.EmptyMap<PixelPoint, int>();
    }

    protected internal override int[][] CalcPixelTableArray(SKRectI deviceBounds) {
        var array = JavaCompat.NewJaggedArray<int>(deviceBounds.Width + 1, deviceBounds.Height + 1);
        int initialValue = Background != null ? RgbBackground : -1;
        for (int i = 0; i < deviceBounds.Width + 1; i++) {
            JavaCompat.Fill(array[i], initialValue);
        }
        CalcPixelTable(DrawnTriangles(), array, deviceBounds);
        return array;
    }

    IEnumerable<ShadedTriangle> DrawnTriangles() {
        foreach (var triangle in this.triangles) {
            this.isDataEmpty = false;
            yield return triangle;
        }
    }

    public override void Dispose() {
        this.triangles = null;
        base.Dispose();
    }

    protected internal override bool IsDataEmpty => this.isDataEmpty;
}
