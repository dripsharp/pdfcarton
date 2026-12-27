// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PatchMeshesShadingContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

abstract class PatchMeshesShadingContext : TriangleBasedShadingContext {
    IList<Patch> patchList = null;

    protected internal PatchMeshesShadingContext(
        PDMeshBasedShadingType shading,
        ColorModel colorModel,
        SKMatrix xform,
        Matrix matrix,
        SKRectI deviceBounds,
        int controlPoints
    )
        : base(shading, colorModel, xform, matrix) {
        this.patchList = shading.CollectPatches(xform, matrix, controlPoints);
        CreatePixelTable(deviceBounds);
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
        foreach (var it in this.patchList) {
            PageBudget.Check();
            CalcPixelTable(it.ListOfTriangles, array, deviceBounds);
        }
        return array;
    }

    public override void Dispose() {
        this.patchList = null;
        base.Dispose();
    }

    protected internal override bool IsDataEmpty => this.patchList.Count == 0;
}
