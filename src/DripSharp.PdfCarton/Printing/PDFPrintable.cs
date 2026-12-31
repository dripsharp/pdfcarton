// Mechanically translated from: org/apache/pdfbox/printing/PDFPrintable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Printing;

public sealed class PDFPrintable : IPrintable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFPrintable));

    public const float RasterizeOff = 0.0F;

    public const float RasterizeDpiAuto = -1.0F;

    readonly PDPageTree pageTree = null;

    readonly PDFRenderer renderer = null;

    readonly bool showPageBorder = default;

    readonly Scaling scaling;

    readonly float dpi = default;

    readonly bool center = default;

    bool subsamplingAllowed = false;

    RenderingHints renderingHints = null;

    public PDFPrintable(PDDocument document) : this(document, Scaling.ShrinkToFit) { }

    public PDFPrintable(PDDocument document, Scaling scaling) : this(document, scaling, false) { }

    public PDFPrintable(PDDocument document, Scaling scaling, bool showPageBorder)
        : this(document, scaling, showPageBorder, RasterizeOff) { }

    public PDFPrintable(PDDocument document, Scaling scaling, bool showPageBorder, float dpi)
        : this(document, scaling, showPageBorder, dpi, true) { }

    public PDFPrintable(
        PDDocument document,
        Scaling scaling,
        bool showPageBorder,
        float dpi,
        bool center
    )
        : this(document, scaling, showPageBorder, dpi, center, new PDFRenderer(document)) { }

    public PDFPrintable(
        PDDocument document,
        Scaling scaling,
        bool showPageBorder,
        float dpi,
        bool center,
        PDFRenderer renderer
    ) {
        this.pageTree = document.Pages;
        this.renderer = renderer;
        this.scaling = scaling;
        this.showPageBorder = showPageBorder;
        this.dpi = dpi;
        this.center = center;
    }

    public bool IsSubsamplingAllowed {
        get => this.subsamplingAllowed;
        set => this.subsamplingAllowed = value;
    }

    public RenderingHints RenderingHints {
        get => this.renderingHints;
        set => this.renderingHints = value;
    }

    public int Print(Graphics2D graphics, PageFormat pageFormat, int pageIndex) {
        if (pageIndex < 0 || pageIndex >= this.pageTree.Count) {
            return PrintConstants.NO_SUCH_PAGE;
        }
        var printerGraphics = graphics.Create();
        var graphics2D = printerGraphics;
        try {
            var rasterDpi = this.dpi;
            if (rasterDpi == RasterizeDpiAuto) {
                var transform = graphics2D.Transform;
                rasterDpi = new Matrix(transform).ScalingFactorX * 72.0F;
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug(
                        "auto raster dpi: {RasterDpi}, g2d: {Graphics2D}, g2d transform: {Transform}",
                        rasterDpi,
                        graphics2D,
                        transform
                    );
                }
            }
            var page = this.pageTree.Get(pageIndex);
            var cropBox = GetRotatedCropBox(page);
            var imageableWidth = pageFormat.ImageableWidth;
            var imageableHeight = pageFormat.ImageableHeight;
            double scale = 1;
            if (this.scaling != Scaling.ActualSize) {
                var scaleX = imageableWidth / cropBox.Width;
                var scaleY = imageableHeight / cropBox.Height;
                scale = Math.Min(scaleX, scaleY);
                if (scale > 1 && this.scaling == Scaling.ShrinkToFit) {
                    scale = 1;
                }
                if (scale < 1 && this.scaling == Scaling.StretchToFit) {
                    scale = 1;
                }
            }
            graphics2D.Translate(pageFormat.ImageableX, pageFormat.ImageableY);
            if (this.center) {
                var dx = (imageableWidth - cropBox.Width * scale) / 2;
                var dy = (imageableHeight - cropBox.Height * scale) / 2;
                if (dx >= 0 && dy >= 0) {
                    graphics2D.Translate(dx, dy);
                } else {
                    LOG.LogWarning(
                        "Centering disabled because of negative translation value ({Dx},{Dy})",
                        dx,
                        dy
                    );
                }
            }
            var printerBorderTransform = printerGraphics.Transform;
            var borderScale = scale;
            Bitmap image = null;
            if (rasterDpi > 0) {
                var dpiScale = rasterDpi / 72;
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug(
                        "rasterDpi: {RasterDpi}, dpiScale: {DpiScale}",
                        rasterDpi,
                        dpiScale
                    );
                }
                var widthPx =
                    Math.Max(1, JavaCompat.NumberIntValue(imageableWidth * dpiScale / scale));
                var heightPx =
                    Math.Max(1, JavaCompat.NumberIntValue(imageableHeight * dpiScale / scale));
                PdfCartonSettings.CheckPageSize(widthPx, heightPx);
                image =
                    DrawingHelpers.CreateBitmap(widthPx, heightPx, DrawingHelpers.TYPE_INT_ARGB);
                graphics2D = DrawingHelpers.CreateGraphics(image);
                printerGraphics.Scale(scale / dpiScale, scale / dpiScale);
                scale = dpiScale;
            }
            graphics2D.Background = RgbColor.White;
            this.renderer.IsSubsamplingAllowed = this.subsamplingAllowed;
            this.renderer.RenderingHints = this.renderingHints;
            this.renderer.RenderPageToGraphics(
                pageIndex,
                graphics2D,
                (float)scale,
                (float)scale,
                RenderDestination.Print
            );
            if (image != null) {
                printerGraphics.Background = RgbColor.White;
                printerGraphics.ClearRect(
                    0,
                    0,
                    DrawingHelpers.GetImageWidth(image),
                    DrawingHelpers.GetImageHeight(image)
                );
                printerGraphics.DrawImage(image, 0, 0, (object)null);
            }
            if (this.showPageBorder) {
                printerGraphics.Transform = printerBorderTransform;
                printerGraphics.SetClip(
                    0,
                    0,
                    JavaCompat.NumberIntValue(imageableWidth),
                    JavaCompat.NumberIntValue(imageableHeight)
                );
                printerGraphics.Scale(borderScale, borderScale);
                printerGraphics.Color = RgbColor.Gray;
                printerGraphics.Stroke = new BasicStroke(0.5F);
                printerGraphics.DrawRect(
                    0,
                    0,
                    JavaCompat.NumberIntValue(cropBox.Width),
                    JavaCompat.NumberIntValue(cropBox.Height)
                );
            }
            return PrintConstants.PAGE_EXISTS;
        } catch (IOException e) {
            // The message names the setting when the page is over a limit.
            throw new IOException(e.Message, e);
        } finally {
            if (graphics2D != printerGraphics) {
                graphics2D.Dispose();
            }
            printerGraphics.Dispose();
        }
    }

    internal static PDRectangle GetRotatedCropBox(PDPage page) {
        var cropBox = page.CropBox;
        var rotationAngle = page.Rotation;
        if (rotationAngle == 90 || rotationAngle == 270) {
            return new PDRectangle(
                cropBox.LowerLeftY,
                cropBox.LowerLeftX,
                cropBox.Height,
                cropBox.Width
            );
        } else {
            return cropBox;
        }
    }

    internal static PDRectangle GetRotatedMediaBox(PDPage page) {
        var mediaBox = page.MediaBox;
        var rotationAngle = page.Rotation;
        if (rotationAngle == 90 || rotationAngle == 270) {
            return new PDRectangle(
                mediaBox.LowerLeftY,
                mediaBox.LowerLeftX,
                mediaBox.Height,
                mediaBox.Width
            );
        } else {
            return mediaBox;
        }
    }
}
