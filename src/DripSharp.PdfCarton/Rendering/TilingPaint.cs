// Mechanically translated from: org/apache/pdfbox/rendering/TilingPaint.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.Rendering;

class TilingPaint : IPaint {
    static readonly ILogger LOG;

    readonly IPaint paint = null;

    readonly Matrix patternMatrix = null;

    static readonly int MAXEDGE = default;

    const string DEFAULTMAXEDGE = "3000";

    static TilingPaint() {
        LOG = PdfCartonLogger.For(typeof(TilingPaint));
        {
            var s = JavaCompat.GetProperty("pdfbox.rendering.tilingpaint.maxedge", DEFAULTMAXEDGE);
            int val;
            try {
                val = JavaCompat.ParseInt(s, 10);
            } catch (JavaNumberFormatException ex) {
                LOG.LogError(ex, "Default will be used");
                val = JavaCompat.ParseInt(DEFAULTMAXEDGE, 10);
            }
            MAXEDGE = val;
        }
    }

    internal TilingPaint(PageDrawer drawer, PDTilingPattern pattern, SKMatrix xform)
        : this(drawer, pattern, (PDColorSpace)null, (PDColor)null, xform) { }

    internal TilingPaint(
        PageDrawer drawer,
        PDTilingPattern pattern,
        PDColorSpace colorSpace,
        PDColor color,
        SKMatrix xform
    ) {
        this.patternMatrix = Matrix.Concatenate(drawer.InitialMatrix, pattern.Matrix);
        var anchorRect = GetAnchorRect(pattern);
        var image = GetImage(drawer, pattern, colorSpace, color, xform, anchorRect);
        if (image != null) {
            this.paint = new TexturePaint(image, anchorRect);
        }
    }

    /// <summary>The cell or its contents are over a limit, so there is nothing to paint with.</summary>
    internal bool IsLeftOut => this.paint == null;

    /// <summary>The contents are over a limit, and would be again.</summary>
    internal bool AreContentsLeftOut { get; private set; }

    public virtual IPaintContext CreateContext(
        ColorModel cm,
        SKRectI deviceBounds,
        SKRect userBounds,
        SKMatrix xform,
        RenderingHints hints
    ) {
        var xformPattern = xform;
        var patternNoScale = this.patternMatrix.CreateAffineTransform();
        DrawingHelpers.ScaleInPlace(
            ref patternNoScale,
            1 / this.patternMatrix.ScalingFactorX,
            1 / this.patternMatrix.ScalingFactorY
        );
        DrawingHelpers.ConcatenateInPlace(ref xformPattern, patternNoScale);
        return this.paint.CreateContext(cm, deviceBounds, userBounds, xformPattern, hints);
    }

    Bitmap GetImage(
        PageDrawer drawer,
        PDTilingPattern pattern,
        PDColorSpace colorSpace,
        PDColor color,
        SKMatrix xform,
        SKRect anchorRect
    ) {
        var width = Math.Abs(anchorRect.Width);
        var height = Math.Abs(anchorRect.Height);
        var xformMatrix = new Matrix(xform);
        var xScale = Math.Abs(xformMatrix.ScalingFactorX);
        var yScale = Math.Abs(xformMatrix.ScalingFactorY);
        width *= xScale;
        height *= yScale;
        int rasterWidth;
        int rasterHeight;
        long pixels;
        try {
            CheckCellSize(width, height, xScale, yScale);
            rasterWidth = Math.Max(1, Ceiling(width));
            rasterHeight = Math.Max(1, Ceiling(height));
            pixels = (long)rasterWidth * rasterHeight;
            drawer.OpenTilingCell(pixels);
        } catch (LimitExceededException e) {
            LOG.LogWarning(e, "Tiling pattern is left out: {Message}", e.Message);
            return null;
        }
        try {
            return DrawCell(
                drawer,
                pattern,
                colorSpace,
                color,
                rasterWidth,
                rasterHeight,
                xScale,
                yScale
            );
        } catch (IOException e)
            when (e is LimitExceededException || e.InnerException is LimitExceededException) {
            // What the contents draw is checked by their own operators, so this is their stream.
            LOG.LogWarning(e, "Tiling pattern is left out: {Message}", e.Message);
            this.AreContentsLeftOut = true;
            return null;
        } finally {
            drawer.CloseTilingCell(pixels);
        }
    }

    // GetAnchorRect limits the area of a cell, as Java does. An edge shorter than a pixel
    // still takes a whole one, so a thin cell within that area can need any number of pixels.
    static void CheckCellSize(double width, double height, double xScale, double yScale) {
        var pixels = Math.Max(1, width) * Math.Max(1, height);
        // One more on each edge, for rounding.
        var allowed = (MAXEDGE + 1.0) * (MAXEDGE + 1.0) * Math.Max(1, xScale) * Math.Max(1, yScale);
        // Not "pixels > allowed", which NaN would pass.
        if (!(pixels <= allowed)) {
            throw PdfCartonSettings.TilingCellTooLarge(width, height, allowed);
        }
    }

    Bitmap DrawCell(
        PageDrawer drawer,
        PDTilingPattern pattern,
        PDColorSpace colorSpace,
        PDColor color,
        int rasterWidth,
        int rasterHeight,
        float xScale,
        float yScale
    ) {
        var image =
            DrawingHelpers.CreateBitmap(rasterWidth, rasterHeight, DrawingHelpers.TYPE_INT_ARGB);
        var graphics = DrawingHelpers.CreateGraphics(image);
        if (pattern.YStep < 0) {
            graphics.Translate(0, rasterHeight);
            graphics.Scale(1, -1);
        }
        if (pattern.XStep < 0) {
            graphics.Translate(rasterWidth, 0);
            graphics.Scale(-1, 1);
        }
        graphics.Scale(xScale, yScale);
        var newPatternMatrix = Matrix.GetScaleInstance(
            Math.Abs(this.patternMatrix.ScalingFactorX),
            Math.Abs(this.patternMatrix.ScalingFactorY)
        );
        var bBox = pattern.BBox;
        newPatternMatrix.Translate(-bBox.LowerLeftX, -bBox.LowerLeftY);
        try {
            drawer.DrawTilingPattern(graphics, pattern, colorSpace, color, newPatternMatrix);
        } finally {
            graphics.Dispose();
        }
        return image;
    }

    static int Ceiling(double num) {
        var @decimal = JavaCompat.JavaBigDecimalValueOf(num);
        @decimal = JavaCompat.JavaBigDecimalSetScale(@decimal, 5, JavaRoundingMode.Ceiling);
        return JavaCompat.JavaBigDecimalIntValue(@decimal);
    }

    public virtual int Transparency => Drawing.Transparency.TRANSLUCENT;

    SKRect GetAnchorRect(PDTilingPattern pattern) {
        var bbox = pattern.BBox;
        if (bbox == null) {
            throw new IOException("Pattern /BBox is missing");
        }
        var xStep = pattern.XStep;
        if (JavaCompat.CompareFloat(xStep, 0) == 0) {
            LOG.LogWarning("/XStep is 0, using pattern /BBox width");
            xStep = bbox.Width;
        }
        var yStep = pattern.YStep;
        if (JavaCompat.CompareFloat(yStep, 0) == 0) {
            LOG.LogWarning("/YStep is 0, using pattern /BBox height");
            yStep = bbox.Height;
        }
        var xScale = this.patternMatrix.ScalingFactorX;
        var yScale = this.patternMatrix.ScalingFactorY;
        var width = xStep * xScale;
        var height = yStep * yScale;
        if (Math.Abs(width * height) > MAXEDGE * MAXEDGE) {
            LOG.LogWarning(
                "Pattern surface larger than {MAXEDGE} x {MAXEDGE2}, will be clipped",
                MAXEDGE,
                MAXEDGE
            );
            LOG.LogWarning("width: {Width}, height: {Height}", width, height);
            LOG.LogWarning("XStep: {XStep}, YStep: {YStep}", xStep, yStep);
            LOG.LogWarning("bbox: {Bbox}", bbox);
            LOG.LogWarning("pattern matrix: {Matrix}", pattern.Matrix);
            LOG.LogWarning("concatenated matrix: {PatternMatrix}", this.patternMatrix);
            LOG.LogWarning("increase the property 'pdfbox.rendering.tilingpaint.maxedge'");
            width = Math.Min(MAXEDGE, Math.Abs(width)) * JavaCompat.SignumFloat(width);
            height = Math.Min(MAXEDGE, Math.Abs(height)) * JavaCompat.SignumFloat(height);
        }
        return DrawingHelpers.Rectangle(
            bbox.LowerLeftX * xScale,
            bbox.LowerLeftY * yScale,
            width,
            height
        );
    }
}
