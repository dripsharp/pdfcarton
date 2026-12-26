// Mechanically translated from: org/apache/pdfbox/rendering/PDFRenderer.java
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
using DripSharp.PdfCarton.PdModel.Graphics.Blend;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Rendering;

public class PDFRenderer {
    protected internal readonly PDDocument Document = null;

    AnnotationFilter annotationFilter = (annotation) => true;

    bool subsamplingAllowed = false;

    RenderDestination defaultDestination = null;

    RenderingHints renderingHints = null;

    Bitmap pageImage = null;

    float imageDownscalingOptimizationThreshold = 0.5F;

    readonly PDPageTree pageTree = null;

    public PDFRenderer(PDDocument document) {
        this.Document = document;
        this.pageTree = document.Pages;
    }

    public virtual AnnotationFilter AnnotationsFilter {
        get => this.annotationFilter;
        set => this.annotationFilter = value;
    }

    public virtual bool IsSubsamplingAllowed {
        get => this.subsamplingAllowed;
        set => this.subsamplingAllowed = value;
    }

    public virtual RenderDestination DefaultDestination {
        get => this.defaultDestination;
        set => this.defaultDestination = value;
    }

    public virtual RenderingHints RenderingHints {
        get => this.renderingHints;
        set => this.renderingHints = value;
    }

    public virtual float ImageDownscalingOptimizationThreshold {
        get => this.imageDownscalingOptimizationThreshold;
        set => this.imageDownscalingOptimizationThreshold = value;
    }

    public virtual Bitmap RenderImage(int pageIndex) {
        return RenderImage(pageIndex, 1);
    }

    public virtual Bitmap RenderImage(int pageIndex, float scale) {
        return RenderImage(pageIndex, scale, ImageType.Rgb);
    }

    public virtual Bitmap RenderImageWithDPI(int pageIndex, float dpi) {
        return RenderImage(pageIndex, dpi / 72.0F, ImageType.Rgb);
    }

    public virtual Bitmap RenderImageWithDPI(int pageIndex, float dpi, ImageType imageType) {
        return RenderImage(pageIndex, dpi / 72.0F, imageType);
    }

    public virtual Bitmap RenderImage(int pageIndex, float scale, ImageType imageType) {
        return RenderImage(
            pageIndex,
            scale,
            imageType,
            this.defaultDestination == null ? RenderDestination.Export : this.defaultDestination
        );
    }

    public virtual Bitmap RenderImage(
        int pageIndex,
        float scale,
        ImageType imageType,
        RenderDestination destination
    ) {
        using var budget = PageBudget.Begin();
        var page = this.pageTree.Get(pageIndex);
        var cropBox = page.CropBox;
        var widthPt = cropBox.Width;
        var heightPt = cropBox.Height;
        var widthPx = JavaCompat.NumberIntValue(Math.Max(Math.Floor(widthPt * scale), 1));
        var heightPx = JavaCompat.NumberIntValue(Math.Max(Math.Floor(heightPt * scale), 1));
        if (widthPx * heightPx > int.MaxValue) {
            throw new IOException(
                $"Maximum size of image exceeded (w * h * scale ^ 2) = {JavaCompat.StringValueOf(widthPt)} * {JavaCompat.StringValueOf(heightPt)} * {JavaCompat.StringValueOf(scale)} ^ 2 > {int.MaxValue}"
            );
        }
        PdfCartonSettings.CheckPageSize(widthPx, heightPx);
        var rotationAngle = page.Rotation;
        int bimType;
        if (imageType != ImageType.Argb && HasBlendMode(page)) {
            bimType = DrawingHelpers.TYPE_INT_ARGB;
        } else {
            bimType = imageType.ToBufferedImageType();
        }
        Bitmap image;
        if (rotationAngle == 90 || rotationAngle == 270) {
            image = DrawingHelpers.CreateBitmap(heightPx, widthPx, bimType);
        } else {
            image = DrawingHelpers.CreateBitmap(widthPx, heightPx, bimType);
        }
        this.pageImage = image;
        var g = DrawingHelpers.CreateGraphics(image);
        try {
            if (DrawingHelpers.GetImageType(image) == DrawingHelpers.TYPE_INT_ARGB) {
                g.Background = DrawingHelpers.ColorFromComponents(0, 0, 0, 0);
            } else {
                g.Background = RgbColor.White;
            }
            g.ClearRect(
                0,
                0,
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image)
            );
            transform(g, page.Rotation, cropBox, scale, scale);
            RenderingHints actualRenderingHints =
                this.renderingHints == null ? CreateDefaultRenderingHints(g) : this.renderingHints;
            var parameters = new PageDrawerParameters(
                this,
                page,
                this.subsamplingAllowed,
                destination,
                actualRenderingHints,
                this.imageDownscalingOptimizationThreshold
            );
            var drawer = CreatePageDrawer(parameters);
            drawer.DrawPage(g, cropBox);
        } finally {
            g.Dispose();
        }
        if (DrawingHelpers.GetImageType(image) != imageType.ToBufferedImageType()) {
            var newImage = DrawingHelpers.CreateBitmap(
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image),
                imageType.ToBufferedImageType()
            );
            var dstGraphics = DrawingHelpers.CreateGraphics(newImage);
            dstGraphics.Background = RgbColor.White;
            dstGraphics.ClearRect(
                0,
                0,
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image)
            );
            dstGraphics.DrawImage(image, 0, 0, (object)null);
            dstGraphics.Dispose();
            image = newImage;
        }
        return image;
    }

    public virtual void RenderPageToGraphics(int pageIndex, Graphics2D graphics) {
        RenderPageToGraphics(pageIndex, graphics, 1);
    }

    public virtual void RenderPageToGraphics(int pageIndex, Graphics2D graphics, float scale) {
        RenderPageToGraphics(pageIndex, graphics, scale, scale);
    }

    public virtual void RenderPageToGraphics(
        int pageIndex,
        Graphics2D graphics,
        float scaleX,
        float scaleY
    ) {
        RenderPageToGraphics(
            pageIndex,
            graphics,
            scaleX,
            scaleY,
            this.defaultDestination == null ? RenderDestination.View : this.defaultDestination
        );
    }

    public virtual void RenderPageToGraphics(
        int pageIndex,
        Graphics2D graphics,
        float scaleX,
        float scaleY,
        RenderDestination destination
    ) {
        var page = this.pageTree.Get(pageIndex);
        var cropBox = page.CropBox;
        transform(graphics, page.Rotation, cropBox, scaleX, scaleY);
        graphics.ClearRect(
            0,
            0,
            JavaCompat.NumberIntValue(cropBox.Width),
            JavaCompat.NumberIntValue(cropBox.Height)
        );
        RenderingHints actualRenderingHints = this.renderingHints == null
            ? CreateDefaultRenderingHints(graphics)
            : this.renderingHints;
        var parameters = new PageDrawerParameters(
            this,
            page,
            this.subsamplingAllowed,
            destination,
            actualRenderingHints,
            this.imageDownscalingOptimizationThreshold
        );
        var drawer = CreatePageDrawer(parameters);
        drawer.DrawPage(graphics, cropBox);
    }

    public virtual bool IsGroupEnabled(PDOptionalContentGroup group) {
        var ocProperties = this.Document.DocumentCatalog.OCProperties;
        return ocProperties == null || ocProperties.IsGroupEnabled(group);
    }

    void transform(
        Graphics2D graphics,
        int rotationAngle,
        PDRectangle cropBox,
        float scaleX,
        float scaleY
    ) {
        graphics.Scale(scaleX, scaleY);
        if (rotationAngle != 0) {
            float translateX = 0;
            float translateY = 0;
            switch (rotationAngle) {
                case var __case_492_22_0 when __case_492_22_0 == 90:
                    translateX = cropBox.Height;
                    break;
                case var __case_495_22_0 when __case_495_22_0 == 270:
                    translateY = cropBox.Width;
                    break;
                case var __case_498_22_0 when __case_498_22_0 == 180:
                    translateX = cropBox.Width;
                    translateY = cropBox.Height;
                    break;
                default:
                    break;
            }
            graphics.Translate(translateX, translateY);
            graphics.Rotate(JavaCompat.ToRadians(rotationAngle));
        }
    }

    bool IsBitonal(Graphics2D graphics) {
        var deviceConfiguration = graphics.DeviceConfiguration;
        if (deviceConfiguration == null) {
            return false;
        }
        var device = deviceConfiguration.Device;
        if (device == null) {
            return false;
        }
        var displayMode = device.DisplayMode;
        if (displayMode == null) {
            return false;
        }
        return displayMode.BitDepth == 1;
    }

    RenderingHints CreateDefaultRenderingHints(Graphics2D graphics) {
        var isBitonal = IsBitonal(graphics);
        var r = new RenderingHints(JavaCompat.CastDictionary<object, object>(null));
        r.Put(
            RenderingHints.KEY_INTERPOLATION,
            isBitonal
                ? RenderingHints.VALUE_INTERPOLATION_NEAREST_NEIGHBOR
                : RenderingHints.VALUE_INTERPOLATION_BICUBIC
        );
        r.Put(RenderingHints.KEY_RENDERING, RenderingHints.VALUE_RENDER_QUALITY);
        r.Put(
            RenderingHints.KEY_ANTIALIASING,
            isBitonal ? RenderingHints.VALUE_ANTIALIAS_OFF : RenderingHints.VALUE_ANTIALIAS_ON
        );
        return r;
    }

    protected internal virtual PageDrawer CreatePageDrawer(PageDrawerParameters parameters) {
        var pageDrawer = new PageDrawer(parameters);
        pageDrawer.AnnotationFilter = this.annotationFilter;
        return pageDrawer;
    }

    bool HasBlendMode(PDPage page) {
        var resources = page.Resources;
        if (resources == null) {
            return false;
        }
        foreach (var name in resources.ExtGStateNames) {
            var extGState = resources.GetExtGState(name);
            if (extGState != null) {
                var blendMode = extGState.BlendMode;
                if (blendMode != BlendMode.Normal) {
                    return true;
                }
            }
        }
        return false;
    }

    internal virtual Bitmap PageImage => this.pageImage;
}
