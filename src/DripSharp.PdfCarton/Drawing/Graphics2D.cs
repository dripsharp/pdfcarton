// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public class Graphics2D : IDisposable {
    readonly Bitmap? bitmap;
    readonly SKCanvas? canvas;
    readonly bool ownsCanvas;

    // The Skia wrapper of bitmap's pinned pixels that canvas draws into,
    // owned by the graphics that created it and released by its Dispose
    // (an undisposed one's lease is finalized: PixelLease).
    readonly PixelLease? lease;

    // The lease of the graphics a Create copy was made from, which the copy
    // keeps reachable (so not finalized) while it draws on the shared canvas;
    // the owner's dispose() still releases it.
    PixelLease? sharedLease;

    // The Skia bitmap canvas draws into, shared with Create copies.
    readonly SKBitmap? leasedBitmap;

    // The INT_ARGB image paint tiles are copied into for a custom composite,
    // reused from band to band (and fill to fill) while the size holds.
    Bitmap? compositeTile;

    // The bitmap's retained raster is its storage (a CreateImage image, or
    // one whose byte samples getData exposed, possibly after this instance was
    // created): native drawing is reported to it (BeginDrawing) and custom
    // composites go through it.
    bool TracksNativeDrawing => bitmap is not null && DrawingHelpers.TracksNativeDrawing(bitmap);
    readonly SKRectI initialDeviceClip;
    int restoreCount;
    bool disposed;
    SKSamplingOptions samplingOptions = SKSamplingOptions.Default;

    // Java 2D samples an image or a texture at each device pixel and, for
    // nearest neighbour, a sample position exactly on the edge between two
    // source pixels takes the pixel before the edge; Skia's nearest sampling
    // does not always. Drawing the source this far right of and below where
    // it belongs (in device pixels) makes such positions fall inside the
    // earlier pixel.
    internal const float NearestEdgeBias = 1f / 1024;
    RgbColor color = new(SKColors.Black);
    RgbColor background = new(SKColors.Transparent);
    IPaint paint;
    IComposite composite = AlphaComposite.GetInstance(AlphaComposite.SRC_OVER, 1f);
    IStroke stroke = new BasicStroke(1f);
    GraphicsFont font = new();
    RenderingHints renderingHints = new(null);
    SKMatrix transform = SKMatrix.CreateIdentity();

    // Keep clips in device coordinates so later transforms do not move them.
    SKPath? clipPath;

    // The clip's device rectangle while Java 2D would keep it as a rectangle
    // (AliasedFill.ClipRectangle), else null.
    (double Left, double Top, double Right, double Bottom)? clipRectangle;

    // The device pixels the clip keeps; canvases clip to it without
    // antialiasing.
    SKPath? clipRegion;

    // FillAntialiased's reusable device path (never shared with a copy).
    SKPath? scratchDevicePath;

    // See GrayBlends.
    byte[]? grayBlends;
    int grayBlendsLuma;
    int grayBlendsUses;

    // The reused Skia path managed shapes are drawn and clipped through
    // (LeasePath); made on first use, kept until Dispose.
    SKPath? scratchPath;
    bool scratchPathOut;

    protected Graphics2D() {
        paint = color;
        initialDeviceClip = SKRectI.Empty;
    }

    public Graphics2D(Bitmap bitmap)
        : this((bitmap ?? throw new ArgumentNullException(nameof(bitmap))).Lease()) { }

    Graphics2D(PixelLease lease) : this(lease.Canvas, lease.Image, ownsCanvas: true, lease.Bitmap) {
        this.lease = lease;
    }

    public Graphics2D(SKCanvas canvas)
        : this(
            canvas ?? throw new ArgumentNullException(nameof(canvas)),
            null,
            ownsCanvas: false,
            null) { }

    public Graphics2D(SKSurface surface)
        : this((surface ?? throw new ArgumentNullException(nameof(surface))).Canvas) { }

    Graphics2D(SKCanvas canvas, Bitmap? bitmap, bool ownsCanvas, SKBitmap? leasedBitmap) {
        this.bitmap = bitmap;
        this.leasedBitmap = leasedBitmap;
        this.canvas = canvas;
        this.ownsCanvas = ownsCanvas;
        initialDeviceClip = canvas.DeviceClipBounds;
        restoreCount = canvas.Save();
        transform = canvas.TotalMatrix;
        paint = color;
    }

    public virtual Graphics2D Create() {
        ThrowIfDisposed();
        var copy = bitmap is null
            ? canvas is null
                ? new Graphics2D()
                : new Graphics2D(canvas, null, ownsCanvas: false, null)
            : new Graphics2D(canvas!, bitmap, ownsCanvas: false, leasedBitmap);
        copy.sharedLease = lease ?? sharedLease;
        copy.samplingOptions = samplingOptions;
        copy.color = color;
        copy.background = background;
        copy.paint = paint;
        copy.composite = composite;
        copy.stroke = stroke;
        copy.font = font;
        copy.renderingHints = new RenderingHints(renderingHints);
        copy.transform = transform;
        copy.clipPath = clipPath is null ? null : new SKPath(clipPath);
        copy.clipRectangle = clipRectangle;
        copy.clipRegion = clipRegion is null ? null : new SKPath(clipRegion);
        return copy;
    }

    // A BufferedImage's device reports the bit depth of its image type
    // (black-box probes of Java 25: 1 for TYPE_BYTE_BINARY, 8 for
    // TYPE_BYTE_GRAY, 24 for TYPE_INT_RGB and TYPE_3BYTE_BGR, 32 for
    // TYPE_INT_ARGB), so PDFRenderer draws a BINARY page aliased.
    internal virtual GraphicsConfiguration DeviceConfiguration => new(
        bitmap is null
            ? 32
            : DrawingHelpers.GetImageType(bitmap) switch {
                DrawingHelpers.TYPE_BYTE_BINARY => 1,
                DrawingHelpers.TYPE_BYTE_GRAY => 8,
                DrawingHelpers.TYPE_INT_RGB
                or DrawingHelpers.TYPE_INT_BGR
                or DrawingHelpers.TYPE_3BYTE_BGR => 24,
                _ => 32,
            }
    );

    public virtual void SetRenderingHint(object key, object value) {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        renderingHints[key] = value;
        if (ReferenceEquals(key, RenderingHints.KEY_INTERPOLATION)) {
            // Java's bicubic interpolates with the Catmull-Rom cubic (a = -0.5):
            // black-box probes of Java 25 drawing an impulse at quarter-pixel
            // offsets give weights -7, 87, 23, -2 per 100 at 0.25.
            samplingOptions = ReferenceEquals(value, RenderingHints.VALUE_INTERPOLATION_BICUBIC)
                ? new SKSamplingOptions(SKCubicResampler.CatmullRom)
                : ReferenceEquals(value, RenderingHints.VALUE_INTERPOLATION_BILINEAR)
                    ? new SKSamplingOptions(SKFilterMode.Linear)
                    : SKSamplingOptions.Default;
        } else if (ReferenceEquals(key, RenderingHints.KEY_RENDERING)
            && ReferenceEquals(value, RenderingHints.VALUE_RENDER_QUALITY)
            && samplingOptions == SKSamplingOptions.Default
        ) {
            samplingOptions = new SKSamplingOptions(SKCubicResampler.Mitchell);
        }
    }

    public virtual void AddRenderingHints(IDictionary<object, object> hints) {
        ArgumentNullException.ThrowIfNull(hints);
        foreach (var pair in hints) {
            SetRenderingHint(pair.Key, pair.Value);
        }
    }

    public virtual void SetRenderingHints(IDictionary<object, object> hints) {
        ArgumentNullException.ThrowIfNull(hints);
        renderingHints.Clear();
        samplingOptions = SKSamplingOptions.Default;
        AddRenderingHints(hints);
    }

    public virtual object? GetRenderingHint(object hintKey) => renderingHints.GetValueOrDefault(hintKey);

    public virtual RenderingHints RenderingHints => new(renderingHints);

    public virtual bool DrawImage(
        Bitmap image,
        int destinationX1,
        int destinationY1,
        int destinationX2,
        int destinationY2,
        int sourceX1,
        int sourceY1,
        int sourceX2,
        int sourceY2,
        object? observer
    ) {
        ArgumentNullException.ThrowIfNull(image);
        _ = observer;
        DrawingHelpers.EnsureNativePixels(image);
        RenderImageLayer(
            image,
            (layer, view, imagePaint) => {
                var restore = layer.Save();
                BiasNearestSampling(layer);
                layer.DrawImage(
                    view,
                    new SKRect(sourceX1, sourceY1, sourceX2, sourceY2),
                    new SKRect(destinationX1, destinationY1, destinationX2, destinationY2),
                    samplingOptions,
                    imagePaint
                );
                layer.RestoreToCount(restore);
            },
            new SKRect(
                Math.Min(destinationX1, destinationX2),
                Math.Min(destinationY1, destinationY2),
                Math.Max(destinationX1, destinationX2),
                Math.Max(destinationY1, destinationY2)
            )
        );
        return true;
    }

    public virtual bool DrawImage(Bitmap image, int x, int y, object? observer) => DrawImage(
        image,
        x,
        y,
        x + DrawingHelpers.GetImageWidth(image),
        y + DrawingHelpers.GetImageHeight(image),
        0,
        0,
        DrawingHelpers.GetImageWidth(image),
        DrawingHelpers.GetImageHeight(image),
        observer
    );

    public virtual bool DrawImage(
        Bitmap image,
        int x,
        int y,
        RgbColor backgroundColor,
        object? observer
    ) {
        FillImageBackground(
            x,
            y,
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            backgroundColor
        );
        return DrawImage(image, x, y, observer);
    }

    public virtual bool DrawImage(
        Bitmap image,
        int x,
        int y,
        int width,
        int height,
        object? observer
    ) => DrawImage(
        image,
        x,
        y,
        x + width,
        y + height,
        0,
        0,
        DrawingHelpers.GetImageWidth(image),
        DrawingHelpers.GetImageHeight(image),
        observer
    );

    public virtual bool DrawImage(
        Bitmap image,
        int x,
        int y,
        int width,
        int height,
        RgbColor backgroundColor,
        object? observer
    ) {
        FillImageBackground(x, y, width, height, backgroundColor);
        return DrawImage(image, x, y, width, height, observer);
    }

    public virtual bool DrawImage(
        Bitmap image,
        int destinationX1,
        int destinationY1,
        int destinationX2,
        int destinationY2,
        int sourceX1,
        int sourceY1,
        int sourceX2,
        int sourceY2,
        RgbColor backgroundColor,
        object? observer
    ) {
        FillImageBackground(
            destinationX1,
            destinationY1,
            destinationX2 - destinationX1,
            destinationY2 - destinationY1,
            backgroundColor
        );
        return DrawImage(
            image,
            destinationX1,
            destinationY1,
            destinationX2,
            destinationY2,
            sourceX1,
            sourceY1,
            sourceX2,
            sourceY2,
            observer
        );
    }

    public virtual bool DrawImage(Bitmap image, SKMatrix imageTransform, object? observer) {
        ArgumentNullException.ThrowIfNull(image);
        _ = observer;
        DrawingHelpers.EnsureNativePixels(image);
        if (PathHelpers.IsDefaultMatrix(imageTransform)) {
            imageTransform = SKMatrix.Identity;
        }
        RenderImageLayer(
            image,
            (layer, view, imagePaint) => {
                var restore = layer.Save();
                BiasNearestSampling(layer);
                layer.Concat(imageTransform);
                if (!DrawWithWholePixelEdges(layer, view, imagePaint)) {
                    layer.DrawImage(view, 0, 0, samplingOptions, imagePaint);
                }
                layer.RestoreToCount(restore);
            },
            imageTransform.MapRect(new SKRect(0, 0, image.Width, image.Height))
        );
        return true;
    }

    // An upright image covers the pixels whose centres it holds, as in Java 2D,
    // which never antialiases image edges. Pages cut into strips would otherwise
    // show a line at each seam. It is drawn as a rectangle filled with the image,
    // because Skia moves the contents of an image drawn without antialiasing to
    // whole pixels too. Returns false, without drawing, for images already on
    // whole pixels, tilted ones, and ones thinner than a pixel, which could miss
    // every centre and vanish.
    bool DrawWithWholePixelEdges(SKCanvas layer, SKImage image, SKPaint imagePaint) {
        var matrix = layer.TotalMatrix;
        var skewed = Math.Abs(matrix.SkewX * image.Height) + Math.Abs(matrix.SkewY * image.Width);
        var scaled = Math.Abs(matrix.ScaleX * image.Width) + Math.Abs(matrix.ScaleY * image.Height);
        var device = matrix.MapRect(new SKRect(0, 0, image.Width, image.Height));
        if (Math.Min(skewed, scaled) > 0.01f || !(device.Width >= 1f) || !(device.Height >= 1f)) {
            return false;
        }
        var pixels = new SKRect(
            (float)Math.Ceiling(device.Left - 0.5f),
            (float)Math.Ceiling(device.Top - 0.5f),
            (float)Math.Ceiling(device.Right - 0.5f),
            (float)Math.Ceiling(device.Bottom - 0.5f)
        );
        if (Math.Abs(pixels.Left - device.Left)
                + Math.Abs(pixels.Top - device.Top)
                + Math.Abs(pixels.Right - device.Right)
                + Math.Abs(pixels.Bottom - device.Bottom)
            < 0.01f
        ) {
            return false;
        }
        using var shader =
            image.ToShader(SKShaderTileMode.Clamp, SKShaderTileMode.Clamp, samplingOptions, matrix);
        imagePaint.Shader = shader;
        layer.ResetMatrix();
        layer.DrawRect(pixels, imagePaint);
        imagePaint.Shader = null;
        return true;
    }

    // See NearestEdgeBias.
    void BiasNearestSampling(SKCanvas layer) {
        if (samplingOptions != SKSamplingOptions.Default) {
            return;
        }
        layer.SetMatrix(
            SKMatrix.Concat(
                SKMatrix.CreateTranslation(NearestEdgeBias, NearestEdgeBias),
                layer.TotalMatrix
            )
        );
    }

    public virtual void DrawRenderableImage(Bitmap image, SKMatrix imageTransform) =>
        DrawImage(image, imageTransform, null);

    public virtual void DrawRenderedImage(Bitmap image, SKMatrix imageTransform) =>
        DrawImage(image, imageTransform, null);

    public virtual void SetColor(SKColor color) => Color = new RgbColor(color);

    public virtual RgbColor Color {
        get => color;
        set {
            this.color = value ?? throw new ArgumentNullException(nameof(value));
            paint = value;
        }
    }
    public virtual RgbColor Background {
        get => background;
        set => background = value ?? throw new ArgumentNullException(nameof(value));
    }
    public virtual IPaint Paint {
        get => paint;
        set => this.paint = value ?? throw new ArgumentNullException(nameof(value));
    }
    public virtual IComposite Composite {
        get => composite;
        set => this.composite = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual IStroke Stroke {
        get => stroke;
        set => this.stroke = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual void ClearRect(int x, int y, int width, int height) {
        using var clearPaint = new SKPaint { Color = background, BlendMode = SKBlendMode.Src };
        ApplyDestinationLuma(clearPaint);
        var rectangle = new SKRect(x, y, x + width, y + height);
        using (BeginDrawing(rectangle))
            RequireCanvas().DrawRect(rectangle, clearPaint);
        QuantizeBinaryDestination(DrawingBounds(rectangle, stroked: false));
    }

    public virtual void ClipRect(int x, int y, int width, int height) =>
        IntersectClipCore(new SKRectI(x, y, x + width, y + height));

    public virtual void SetClip(int x, int y, int width, int height) =>
        Clip = new SKRectI(x, y, x + width, y + height);

    // As in Java 2D, a rectangular clip comes back as a Rectangle2D while the
    // transform keeps it axis-aligned, and any other clip as a path.
    public virtual object? Clip {
        get {
            if (clipPath is null || !transform.TryInvert(out var inverse)) {
                return null;
            }
            if (clipRectangle is not null && AliasedFill.IsAxisAligned(inverse)) {
                return inverse.MapRect(clipPath.Bounds);
            }
            // Java has no inverse fills; an inverse Skia path a caller clipped to
            // comes back as such a path, which the caller owns.
            if (clipPath.FillType is SKPathFillType.InverseWinding or SKPathFillType.InverseEvenOdd) {
                var inverted = new SKPath();
                clipPath.Transform(in inverse, inverted);
                return inverted;
            }
            using var userPath = new SKPath();
            clipPath.Transform(in inverse, userPath);
            var result =
                new Path2D(Path2D.WIND_NON_ZERO, userPath.VerbCount, doublePrecision: false);
            result.ReadFrom(userPath);
            return result;
        }
        set {
            ClearClip();
            if (value is not null) {
                IntersectClipCore(value);
                return;
            }
            ResetCanvasState();
        }
    }

    public virtual SKRectI ClipBounds {
        get {
            var userClip = Clip;
            if (userClip is SKRect rectangle) {
                return new SKRectI(
                    (int)Math.Floor(rectangle.Left),
                    (int)Math.Floor(rectangle.Top),
                    (int)Math.Ceiling(rectangle.Right),
                    (int)Math.Ceiling(rectangle.Bottom)
                );
            }
            if (userClip is SKPath inverted) {
                using (inverted) {
                    var bounds = inverted.Bounds;
                    return new SKRectI(
                        (int)Math.Floor(bounds.Left),
                        (int)Math.Floor(bounds.Top),
                        (int)Math.Ceiling(bounds.Right),
                        (int)Math.Ceiling(bounds.Bottom)
                    );
                }
            }
            return userClip is Path2D path ? DrawingHelpers.PathBounds(path) : CanvasClipBounds();
        }
    }

    public virtual void IntersectClip(object shape) {
        ArgumentNullException.ThrowIfNull(shape);
        IntersectClipCore(shape);
    }

    public virtual void CopyArea(
        int x,
        int y,
        int width,
        int height,
        int destinationX,
        int destinationY
    ) {
        if (bitmap is null) {
            throw new InvalidOperationException("This graphics instance has no bitmap.");
        }
        BitmapView.Publish(bitmap);
        var activeCanvas = RequireCanvas();
        // Under an integer translation, snapshot the source area plus the
        // pixels around it that sampling can reach. Otherwise snapshot the
        // whole bitmap: filtering at other offsets rounds by the image origin.
        var area = new SKRectI(0, 0, bitmap.Width, bitmap.Height);
        var matrix = activeCanvas.TotalMatrix;
        if (width > 0
            && height > 0
            && matrix
                is { ScaleX: 1, ScaleY: 1, SkewX: 0, SkewY: 0, Persp0: 0, Persp1: 0, Persp2: 1 }
            && matrix.TransX == Math.Floor(matrix.TransX)
            && matrix.TransY == Math.Floor(matrix.TransY)
        ) {
            area = new SKRectI(
                (int)Math.Max(0L, x - 3L),
                (int)Math.Max(0L, y - 3L),
                (int)Math.Min(area.Right, (long)x + width + 3),
                (int)Math.Min(area.Bottom, (long)y + height + 3)
            );
            if (area.Width <= 0 || area.Height <= 0) {
                area = new SKRectI(0, 0, 1, 1);
            }
        }
        using var snapshot = new NativeBitmap(bitmap.Info.WithSize(area.Width, area.Height));
        using (var pixels = leasedBitmap!.PeekPixels())
            if (!pixels.ReadPixels(
                snapshot.Info,
                snapshot.GetPixels(),
                snapshot.RowBytes,
                area.Left,
                area.Top
            )) {
                throw new InvalidOperationException("Unable to copy the graphics bitmap.");
            }
        using var imagePaint = new SKPaint();
        var source = new SKRect(x, y, x + width, y + height);
        source.Offset(-area.Left, -area.Top);
        var destination = new SKRect(
            x + destinationX,
            y + destinationY,
            x + destinationX + width,
            y + destinationY + height
        );
        using (BeginDrawing(destination))
        using (var image = DrawingHelpers.DrawableImage(snapshot, leasedBitmap)) {
            activeCanvas.DrawImage(image!, source, destination, samplingOptions, imagePaint);
        }
    }

    public virtual void DrawRect(int x, int y, int width, int height) =>
        DrawShape(new SKRect(x, y, x + width, y + height), fill: false);

    public virtual void FillRect(int x, int y, int width, int height) =>
        DrawShape(new SKRect(x, y, x + width, y + height), fill: true);

    public virtual void DrawLine(int x1, int y1, int x2, int y2) {
        using var path = new SKPath();
        path.MoveTo(x1, y1);
        path.LineTo(x2, y2);
        DrawShape(path, fill: false);
    }

    public virtual void DrawOval(int x, int y, int width, int height) =>
        DrawShape(new Ellipse(x, y, width, height), fill: false);

    public virtual void FillOval(int x, int y, int width, int height) =>
        DrawShape(new Ellipse(x, y, width, height), fill: true);

    // Java draws drawArc as an Arc2D.OPEN shape and fillArc as Arc2D.PIE.
    public virtual void DrawArc(int x, int y, int width, int height, int startAngle, int arcAngle) {
        using var path = ArcPath(x, y, width, height, startAngle, arcAngle, pie: false);
        DrawShape(path, fill: false);
    }

    public virtual void FillArc(int x, int y, int width, int height, int startAngle, int arcAngle) {
        using var path = ArcPath(x, y, width, height, startAngle, arcAngle, pie: true);
        DrawShape(path, fill: true);
    }

    // As java.awt.geom.Arc2D documents, angles are degrees counter-clockwise
    // on screen, scaled to the frame so that 45 degrees lies on the line to
    // its upper-right corner, and an extent is limited to one turn. Java
    // splits the arc into ceil(|extent| / 90) equal cubic Bezier segments with
    // the usual control distance 4/3 tan(segment / 4); a pie closes through
    // the centre. A frame with a negative size has no path.
    static SKPath ArcPath(
        double x,
        double y,
        double width,
        double height,
        double startAngle,
        double arcAngle,
        bool pie
    ) {
        var path = new SKPath();
        if (width < 0 || height < 0) {
            return path;
        }
        var radiusX = width / 2;
        var radiusY = height / 2;
        var centerX = x + radiusX;
        var centerY = y + radiusY;
        var extent = Math.Max(-360, Math.Min(360, arcAngle));
        var segments = (int)Math.Ceiling(Math.Abs(extent) / 90);
        var start = startAngle * Math.PI / 180;
        var step = segments == 0 ? 0 : extent * Math.PI / 180 / segments;
        var control = 4.0 / 3 * Math.Tan(step / 4);
        var cos = Math.Cos(start);
        var sin = Math.Sin(start);
        path.MoveTo((float)(centerX + radiusX * cos), (float)(centerY - radiusY * sin));
        for (var segment = 1; segment <= segments; segment++) {
            var angle = start + segment * step;
            var nextCos = Math.Cos(angle);
            var nextSin = Math.Sin(angle);
            path.CubicTo(
                (float)(centerX + radiusX * (cos - control * sin)),
                (float)(centerY - radiusY * (sin + control * cos)),
                (float)(centerX + radiusX * (nextCos + control * nextSin)),
                (float)(centerY - radiusY * (nextSin - control * nextCos)),
                (float)(centerX + radiusX * nextCos),
                (float)(centerY - radiusY * nextSin)
            );
            cos = nextCos;
            sin = nextSin;
        }

        if (pie) {
            path.LineTo((float)centerX, (float)centerY);
            path.Close();
        }

        return path;
    }

    public virtual void DrawRoundRect(
        int x,
        int y,
        int width,
        int height,
        int arcWidth,
        int arcHeight
    ) {
        using var path = Curves.RoundRectangle(x, y, width, height, arcWidth, arcHeight);
        DrawShape(path, fill: false);
    }

    public virtual void FillRoundRect(
        int x,
        int y,
        int width,
        int height,
        int arcWidth,
        int arcHeight
    ) {
        using var path = Curves.RoundRectangle(x, y, width, height, arcWidth, arcHeight);
        DrawShape(path, fill: true);
    }

    public virtual void DrawPolygon(int[] xPoints, int[] yPoints, int pointCount) =>
        DrawCoordinates(xPoints, yPoints, pointCount, close: true, fill: false);

    public virtual void DrawPolyline(int[] xPoints, int[] yPoints, int pointCount) =>
        DrawCoordinates(xPoints, yPoints, pointCount, close: false, fill: false);

    public virtual void FillPolygon(int[] xPoints, int[] yPoints, int pointCount) =>
        DrawCoordinates(xPoints, yPoints, pointCount, close: true, fill: true);

    public virtual void Draw(object shape) => DrawShape(shape, fill: false);

    public virtual void Fill(object shape) => DrawShape(shape, fill: true);

    public virtual void DrawString(string text, int x, int y) => DrawString(text, (float)x, y);

    public virtual void DrawString(string text, float x, float y) {
        ArgumentNullException.ThrowIfNull(text);
        using var skiaFont = new SKFont { Size = font.Size };
        using var textPath = skiaFont.GetTextPath(text, new SKPoint(x, y));
        DrawShape(textPath, fill: true);
    }

    public virtual bool Hit(SKRectI rectangle, object shape, bool onStroke) {
        ArgumentNullException.ThrowIfNull(shape);
        var hitShape = onStroke ? stroke.CreateStrokedShape(shape) : shape;
        using var path = DrawingHelpers.CreateSkiaPath(hitShape);
        path.Transform(transform);
        var bounds = path.Bounds;
        return bounds.IntersectsWith(
            new SKRect(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom)
        );
    }

    public virtual void Translate(int x, int y) => Translate((double)x, y);

    public virtual void Translate(double x, double y) {
        DrawingHelpers.TranslateInPlace(ref transform, x, y);
        canvas?.SetMatrix(transform);
    }

    public virtual void Rotate(double theta) {
        DrawingHelpers.RotateInPlace(ref transform, theta);
        canvas?.SetMatrix(transform);
    }

    public virtual void Rotate(double theta, double x, double y) {
        DrawingHelpers.RotateInPlace(ref transform, theta, x, y);
        canvas?.SetMatrix(transform);
    }

    public virtual void Scale(double x, double y) {
        DrawingHelpers.ScaleInPlace(ref transform, x, y);
        canvas?.SetMatrix(transform);
    }

    public virtual void Shear(double x, double y) {
        DrawingHelpers.ShearInPlace(ref transform, x, y);
        canvas?.SetMatrix(transform);
    }

    public virtual void ConcatTransform(SKMatrix transform) {
        DrawingHelpers.ConcatenateInPlace(ref this.transform, transform);
        canvas?.SetMatrix(this.transform);
    }

    public virtual SKMatrix Transform {
        get => transform;
        set {
            this.transform = value;
            canvas?.SetMatrix(this.transform);
        }
    }

    public virtual void SetPaintMode() { }

    public virtual void SetXORMode(RgbColor color) =>
        throw new NotSupportedException("XOR paint mode is not supported by Skia.");

    public virtual void SetXorMode(RgbColor color) => SetXORMode(color);

    public virtual void Dispose() {
        if (disposed) {
            return;
        }
        disposed = true;
        ClearClip();
        scratchDevicePath?.Dispose();
        scratchDevicePath = null;
        if (!scratchPathOut) {
            scratchPath?.Dispose();
        }
        scratchPath = null;
        if (canvas is null) {
            return;
        }
        canvas.RestoreToCount(restoreCount);
        if (ownsCanvas) {
            canvas.Dispose();
        }
        lease?.Dispose();
    }

    void FillImageBackground(int x, int y, int width, int height, RgbColor backgroundColor) {
        var previous = color;
        var previousPaint = paint;
        Color = backgroundColor;
        FillRect(x, y, width, height);
        color = previous;
        paint = previousPaint;
    }

    void DrawCoordinates(int[] xPoints, int[] yPoints, int pointCount, bool close, bool fill) {
        ArgumentNullException.ThrowIfNull(xPoints);
        ArgumentNullException.ThrowIfNull(yPoints);
        if (pointCount < 0 || pointCount > xPoints.Length || pointCount > yPoints.Length) {
            throw new ArgumentOutOfRangeException(nameof(pointCount));
        }
        if (pointCount == 0) {
            return;
        }
        using var path = new SKPath();
        path.MoveTo(xPoints[0], yPoints[0]);
        for (var index = 1; index < pointCount; index++) {
            path.LineTo(xPoints[index], yPoints[index]);
        }
        if (close) {
            path.Close();
        }
        DrawShape(path, fill);
    }

    void DrawShape(object shape, bool fill) {
        ArgumentNullException.ThrowIfNull(shape);
        if (shape is Path2D managed) {
            // A managed path is drawn as the Skia path of its segments, made
            // once for the whole draw in this graphics' reused path, except
            // for an antialiased fill, whose coverage is computed from the
            // segments themselves.
            if (fill && FillManagedAntialiased(managed)) {
                return;
            }
            using var managedLease = LeasePath(managed);
            DrawShape(managedLease.Path, fill);
            return;
        }
        if (!fill && stroke is not BasicStroke) {
            var strokedShape = stroke.CreateStrokedShape(shape);
            DrawShape(strokedShape, fill: true);
            return;
        }

        if (fill && !IsAntialiasEnabled) {
            FillAliased(shape);
            return;
        }

        // A Java paint sees the bounds of the shape as given (probed), even
        // when the drawn geometry is moved or outlined below.
        SKRect? paintBounds = !fill && paint is not RgbColor ? DrawingHelpers.ShapeBounds(shape) : null;
        // Java 2D moves an antialiased stroke's path first (StrokeNormalization).
        using var normalized = !fill && NormalizesStrokes() ? NormalizedStroke(shape) : null;
        if (normalized is not null) {
            shape = normalized;
        }
        // On a bitmap, an antialiased fill of a path, or of a BasicStroke's
        // outline, takes Java 2D's coverage (AntialiasedFill). An
        // axis-aligned Rectangle2D keeps Skia's exact coverage, as in Java,
        // and a zero-width stroke stays a Skia hairline.
        if (bitmap is not null
            && IsAntialiasEnabled
            && (fill ? shape is not (SKRect or SKRectI) : stroke is BasicStroke { Width: > 0 })
            && FillAntialiased(shape, stroked: !fill, paintBounds)
        ) {
            return;
        }

        if (paint is RgbColor) {
            if (shape is SKRect rectangle) {
                RenderLayer(
                    (layer, _, drawingPaint) => layer.DrawRect(rectangle, drawingPaint),
                    stroked: !fill,
                    imagePaint: false,
                    userBounds: rectangle
                );
            } else if (shape is SKRectI integerRectangle) {
                var convertedRectangle = new SKRect(
                    integerRectangle.Left,
                    integerRectangle.Top,
                    integerRectangle.Right,
                    integerRectangle.Bottom
                );
                RenderLayer(
                    (layer, _, drawingPaint) => layer.DrawRect(convertedRectangle, drawingPaint),
                    stroked: !fill,
                    imagePaint: false,
                    userBounds: convertedRectangle
                );
            } else {
                // A shape that is already a path is drawn in place.
                using var lease = DrawingHelpers.BorrowPath(shape);
                var path = lease.Path;
                RenderLayer(
                    (layer, _, drawingPaint) => layer.DrawPath(path, drawingPaint),
                    stroked: !fill,
                    imagePaint: false,
                    userBounds: PathBounds(path)
                );
            }
        } else {
            using var lease = DrawingHelpers.BorrowPath(shape);
            RenderPaintLayer(lease.Path, stroked: !fill, paintBounds: paintBounds);
        }
    }

    // Java 2D chooses the pixels of an aliased fill by its own rules (see
    // AliasedFill), so the shape is mapped to device space, moved
    // onto Skia's pixel-centre sampling, and drawn without a canvas matrix.
    void FillAliased(object shape) {
        var copiesOpaqueColor =
            paint is RgbColor { Alpha: 255 } && composite is AlphaComposite { Alpha: 1f };
        var thinStroke =
            stroke is BasicStroke basicStroke && AliasedFill.IsThin(basicStroke.Width, transform);
        using var devicePath = AliasedFill.DevicePath(
            shape,
            transform,
            copiesOpaqueColor,
            thinStroke,
            DrawingBounds(null, stroked: false),
            out var rectilinear
        );
        if (paint is RgbColor) {
            RenderLayer(
                (layer, _, drawingPaint) =>
                    AliasedFill.Draw(layer, devicePath, drawingPaint, rectilinear),
                stroked: false,
                imagePaint: false,
                PathBounds(devicePath),
                deviceSpace: true
            );
        } else {
            using var lease = DrawingHelpers.BorrowPath(shape);
            RenderPaintLayer(lease.Path, stroked: false, devicePath, rectilinear);
        }
    }

    SKPaint CreateDrawingPaint(bool stroked, SKShader? shader = null) {
        var basicStroke = stroke as BasicStroke ?? new BasicStroke(1f);
        var result = basicStroke.CreateSkiaPaint();
        result.Color = shader is not null
            ? SKColors.White
            : paint is RgbColor paintColor
                ? paintColor
                : color;
        result.Shader = shader;
        result.IsStroke = stroked;
        result.IsAntialias = IsAntialiasEnabled;
        // Java 2D draws an aliased BasicStroke at most one device pixel wide
        // (AliasedFill.IsThin) exactly as a zero-width one, dashes
        // included (black-box probes of Java 25 on random paths, transforms,
        // caps and joins); Skia would let it drop out between pixel centres.
        if (stroked
            && bitmap is not null
            && !result.IsAntialias
            && AliasedFill.IsThin(basicStroke.Width, transform)
        ) {
            result.StrokeWidth = 0;
        }
        return result;
    }

    SKPaint CreateImagePaint() {
        var result = new SKPaint { Color = SKColors.White, IsAntialias = IsAntialiasEnabled };
        return result;
    }

    void RenderImageLayer(
        Bitmap image,
        Action<SKCanvas, SKImage, SKPaint> draw,
        SKRect userBounds
    ) => RenderLayer(
        (target, targetBitmap, imagePaint) => {
            using var view = DrawingHelpers.DrawableImage(image, targetBitmap);
            draw(target, view!, imagePaint);
        },
        stroked: false,
        imagePaint: true,
        userBounds
    );

    static SKRect? PathBounds(SKPath path) =>
        path.FillType is SKPathFillType.InverseWinding or SKPathFillType.InverseEvenOdd
            ? null
            : path.Bounds;

    // deviceSpace: the bounds are already in device coordinates.
    SKRectI DrawingBounds(SKRect? userBounds, bool stroked, bool deviceSpace = false) {
        var clip = RequireCanvas().DeviceClipBounds;
        if (bitmap is not null) {
            clip = SKRectI.Intersect(clip, new SKRectI(0, 0, bitmap.Width, bitmap.Height));
        }
        if (userBounds is null || clip.IsEmpty) {
            return clip;
        }
        var bounds = userBounds.Value;
        if (stroked) {
            using var drawingPaint = CreateDrawingPaint(true);
            // A diagonal square cap extends up to sqrt(2) times the half-width on each axis.
            var capScale = drawingPaint.StrokeCap == SKStrokeCap.Square ? (float)Math.Sqrt(2) : 1f;
            var outset =
                drawingPaint.StrokeWidth * Math.Max(capScale, drawingPaint.StrokeMiter) / 2f;
            bounds.Inflate(outset, outset);
        }
        if (!deviceSpace) {
            bounds = transform.MapRect(bounds);
        }
        bounds.Inflate(2f, 2f); // antialiasing and image sampling at the edge
        if (float.IsNaN(bounds.Left)
            || float.IsNaN(bounds.Top)
            || float.IsNaN(bounds.Right)
            || float.IsNaN(bounds.Bottom)
        ) {
            return clip;
        }
        var left = Math.Max(clip.Left, Math.Floor(bounds.Left));
        var top = Math.Max(clip.Top, Math.Floor(bounds.Top));
        var right = Math.Min(clip.Right, Math.Ceiling(bounds.Right));
        var bottom = Math.Min(clip.Bottom, Math.Ceiling(bounds.Bottom));
        return left >= right || top >= bottom
            ? SKRectI.Empty
            : new SKRectI((int)left, (int)top, (int)right, (int)bottom);
    }

    // draw gets the canvas, its bitmap (null if not known to be raster) and the paint.
    // With deviceSpace, draw and userBounds use device coordinates: the canvas
    // matrix is only the offset of the layer, if any.
    void RenderLayer(
        Action<SKCanvas, SKBitmap?, SKPaint> draw,
        bool stroked,
        bool imagePaint,
        SKRect? userBounds,
        SKShader? shader = null,
        bool deviceSpace = false
    ) {
        ArgumentNullException.ThrowIfNull(draw);
        ThrowIfDisposed();
        var bounds = DrawingBounds(userBounds, stroked, deviceSpace);
        if (bounds.IsEmpty) {
            return;
        }
        if (composite is AlphaComposite) {
            using var directPaint =
                imagePaint ? CreateImagePaint() : CreateDrawingPaint(stroked, shader);
            ApplyFallbackComposite(directPaint);
            if ((imagePaint || shader is not null) && IsBinaryDestination) {
                DrawSampledIntoBinary(bounds, deviceSpace, draw, directPaint);
                return;
            }
            ApplyDestinationLuma(directPaint);
            using (BeginDrawing(bounds)) {
                var target = RequireCanvas();
                if (deviceSpace) {
                    target.ResetMatrix();
                }
                draw(target, leasedBitmap, directPaint);
                if (deviceSpace) {
                    target.SetMatrix(transform);
                }
            }
            QuantizeBinaryDestination(bounds);
            return;
        }
        if (bitmap is null) {
            throw new InvalidOperationException(
                "Custom Java composites require a bitmap-backed CPU canvas."
            );
        }

        var source = DrawingHelpers.CreateIntermediate(
            bounds.Width,
            bounds.Height,
            DrawingHelpers.TYPE_INT_ARGB
        );
        using (var layerLease = source.Lease()) {
            var layer = layerLease.Canvas;
            ConfigureLayerCanvas(layer, bounds, deviceSpace);
            using var sourcePaint =
                imagePaint ? CreateImagePaint() : CreateDrawingPaint(stroked, shader);
            draw(layer, layerLease.Bitmap, sourcePaint);
        }
        CompositeLayer(source, bounds);
    }

    // devicePath, when given, is the aliased device-space shape to draw
    // instead of shape (see AliasedFill.Draw).
    // coverage, when given, is an antialiased device-space mask to draw
    // instead of shape (see AntialiasedFill.Draw).
    void RenderPaintLayer(
        SKPath shape,
        bool stroked,
        SKPath? devicePath = null,
        bool rectilinear = false,
        SKRect? paintBounds = null,
        (byte[] Mask, SKRectI Bounds)? coverage = null
    ) {
        var deviceSpace = devicePath is not null || coverage is not null;
        var bounds = coverage is { Bounds: var maskBounds }
            ? DrawingBounds(
                new SKRect(maskBounds.Left, maskBounds.Top, maskBounds.Right, maskBounds.Bottom),
                stroked,
                deviceSpace: true
            )
            : devicePath is not null
                ? DrawingBounds(PathBounds(devicePath), stroked, deviceSpace: true)
                : DrawingBounds(PathBounds(shape), stroked);
        if (bounds.IsEmpty) {
            return;
        }
        var deviceBounds = bounds;
        using var context = paint.CreateContext(
            bitmap is null
                ? new ColorModel(DrawingHelpers.TYPE_INT_ARGB)
                : DrawingHelpers.GetColorModel(bitmap),
            deviceBounds,
            paintBounds ?? shape.Bounds,
            transform,
            renderingHints
        );
        // Texture paints, TilingPaint's among them, fill with a Skia shader.
        if (context is TexturePaint.TexturePaintContext texture) {
            using var shader =
                texture.CreateShader(deviceSpace ? SKMatrix.Identity : transform, leasedBitmap);
            if (shader is not null && coverage is ({ } textureMask, var textureBounds)) {
                RenderLayer(
                    (layer, _, drawingPaint) =>
                        AntialiasedFill.Draw(layer, textureMask, textureBounds, drawingPaint),
                    stroked,
                    imagePaint: false,
                    new SKRect(
                        textureBounds.Left,
                        textureBounds.Top,
                        textureBounds.Right,
                        textureBounds.Bottom
                    ),
                    shader,
                    deviceSpace: true
                );
            } else if (shader is not null && devicePath is not null) {
                RenderLayer(
                    (layer, _, drawingPaint) =>
                        AliasedFill.Draw(layer, devicePath, drawingPaint, rectilinear),
                    stroked,
                    imagePaint: false,
                    PathBounds(devicePath),
                    shader,
                    deviceSpace: true
                );
            } else if (shader is not null) {
                RenderLayer(
                    (layer, _, drawingPaint) => layer.DrawPath(shape, drawingPaint),
                    stroked,
                    imagePaint: false,
                    PathBounds(shape),
                    shader
                );
            }
            return;
        }
        if (bitmap is null) {
            throw new InvalidOperationException(
                "Non-solid Java paints require a bitmap-backed CPU canvas."
            );
        }

        // Java's PaintContext.getRaster(x, y, w, h) may be asked for any part
        // of the fill's device bounds, and Java paints, PDFBox's shading and
        // soft-mask contexts among them, give a pixel the same colour in
        // whichever rectangle holds it. So the context is asked for bands of
        // at most PaintTileArea pixels, which keeps each raster it allocates
        // (16 bytes per pixel for a PDFBox shading) off the large object
        // heap, and each band is drawn, masked by the shape, as the whole fill
        // would be. The bands' pixels are one managed array of this graphics,
        // pinned only while a fill draws, that Skia wraps without allocating
        // pixel memory of its own.
        // A device-space mask (coverage, an aliased device path) is drawn band
        // by band. Skia rasterizes a shape under the transform with rounding
        // that depends on the canvas offset (rotated and skewed shapes moved
        // by a band's offset gain or lose a level of edge coverage), so that
        // mask is drawn once for the whole fill, as before.
        // Only Skia reads it, so its pixels are native, released by the end of
        // the fill.
        using var shapeMask = coverage is null && devicePath is null
            ? new NativeBitmap(
                new SKImageInfo(
                    bounds.Width,
                    bounds.Height,
                    SKColorType.Bgra8888,
                    SKAlphaType.Unpremul
                )
            )
            : null;
        if (shapeMask is not null) {
            using var maskCanvas = new SKCanvas(shapeMask);
            ConfigureLayerCanvas(maskCanvas, bounds, deviceSpace);
            using var maskPaint = CreateDrawingPaint(stroked);
            maskPaint.Color = SKColors.White;
            maskCanvas.DrawPath(shape, maskPaint);
        }
        var pixels = paintTilePixels ?? new int[3 * PaintTileArea];
        // A context drawing on this graphics while it paints (no PDFBox one
        // does) takes a fresh array.
        paintTilePixels = null;
        var pin = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        var coveragePin = coverage is ({ } pinnedMask, _)
            ? GCHandle.Alloc(pinnedMask, GCHandleType.Pinned)
            : default;
        var address = pin.AddrOfPinnedObject();
        var paintTile = new PaintTileSlot(new SKBitmap(), address);
        var source =
            new PaintTileSlot(new SKBitmap(), IntPtr.Add(address, PaintTileArea * sizeof(int)));
        var mask =
            new PaintTileSlot(new SKBitmap(), IntPtr.Add(address, 2 * PaintTileArea * sizeof(int)));
        SKCanvas? deviceCanvas = null;
        var deviceRestore = 0;
        try {
            // With an alpha composite, the masked bands are drawn as images at
            // their device position (or, on a binary image, mapped as Java maps
            // a sampled colour).
            if (composite is AlphaComposite && !IsBinaryDestination) {
                deviceCanvas = RequireCanvas();
                deviceRestore = deviceCanvas.Save();
                deviceCanvas.ResetMatrix();
            }
            using var replacePaint = new SKPaint { BlendMode = SKBlendMode.Src };
            using var maskInPaint = new SKPaint { BlendMode = SKBlendMode.DstIn };
            using var maskPaint = CreateDrawingPaint(stroked);
            maskPaint.Color = SKColors.White;
            using var layerPaint = composite is AlphaComposite ? CreateAlphaLayerPaint() : null;
            using var shapeMaskImage =
                shapeMask is null ? null : DrawingHelpers.DrawableImage(shapeMask, leasedBitmap);
            // The coverage drawn as AntialiasedFill.Draw draws it.
            using var coverageImage = coverage is { Bounds: var coverageBounds }
                ? SKImage.FromPixels(
                    new SKImageInfo(
                        coverageBounds.Width,
                        coverageBounds.Height,
                        SKColorType.Alpha8,
                        SKAlphaType.Premul
                    ),
                    coveragePin.AddrOfPinnedObject(),
                    coverageBounds.Width
                )
                : null;
            // An aliased device path drawn as AliasedFill.Draw draws it, its
            // pixel runs found once for every band.
            using var aliasedPath = devicePath is null
                ? null
                : AliasedFill.DrawnPath(
                    devicePath,
                    rectilinear,
                    new SKRect(bounds.Left - 1, bounds.Top - 1, bounds.Right + 1, bounds.Bottom + 1)
                );
            var rasterRenderer = new DrawingHelpers.PaintRasterRenderer();
            var tileWidth = Math.Min(bounds.Width, PaintTileArea);
            var tileHeight = Math.Max(1, PaintTileArea / tileWidth);
            for (var top = bounds.Top; top < bounds.Bottom; top += tileHeight) {
                for (var left = bounds.Left; left < bounds.Right; left += tileWidth) {
                    var tile = new SKRectI(
                        left,
                        top,
                        Math.Min(bounds.Right, left + tileWidth),
                        Math.Min(bounds.Bottom, top + tileHeight)
                    );
                    var raster = context.GetRaster(tile.Left, tile.Top, tile.Width, tile.Height);
                    var colorModel = context.ColorModel;
                    // Only the requested part of a larger raster is drawn.
                    if (raster.Width > tile.Width || raster.Height > tile.Height) {
                        raster = raster.CopyRegion(
                            0,
                            0,
                            Math.Min(raster.Width, tile.Width),
                            Math.Min(raster.Height, tile.Height)
                        );
                    }
                    var tileInfo = new SKImageInfo(
                        tile.Width,
                        tile.Height,
                        SKColorType.Bgra8888,
                        SKAlphaType.Unpremul
                    );
                    var sourceCanvas = source.Canvas(tileInfo);
                    var paintInfo = new SKImageInfo(
                        raster.Width,
                        raster.Height,
                        SKColorType.Bgra8888,
                        colorModel.HasAlpha ? SKAlphaType.Unpremul : SKAlphaType.Opaque
                    );
                    // The source is the paint's pixels drawn over transparency
                    // with Src: an opaque pixel arrives unchanged, so a band
                    // of only opaque pixels is rendered in place.
                    var inPlace = false;
                    if (paintInfo.Size == tileInfo.Size) {
                        rasterRenderer.Render(source.Bitmap, colorModel, raster);
                        inPlace =
                            AllOpaque(pixels, PaintTileArea, tileInfo.Width * tileInfo.Height);
                        if (!inPlace) {
                            Array.Copy(
                                pixels,
                                PaintTileArea,
                                pixels,
                                0,
                                tileInfo.Width * tileInfo.Height
                            );
                        }
                    } else {
                        rasterRenderer.Render(paintTile.Install(paintInfo), colorModel, raster);
                    }
                    if (!inPlace) {
                        paintTile.Install(paintInfo);
                        source.Bitmap.Erase(SKColors.Transparent);
                        using var paintImage = paintTile.Image();
                        sourceCanvas.DrawImage(paintImage, 0, 0, replacePaint);
                    }
                    if (shapeMaskImage is not null) {
                        sourceCanvas.DrawImage(
                            shapeMaskImage,
                            bounds.Left - tile.Left,
                            bounds.Top - tile.Top,
                            maskInPaint
                        );
                    } else {
                        var maskCanvas = mask.Canvas(tileInfo);
                        mask.Bitmap.Erase(SKColors.Transparent);
                        var restore = maskCanvas.Save();
                        ConfigureLayerCanvas(maskCanvas, tile, deviceSpace: true);
                        if (coverageImage is not null) {
                            maskCanvas.DrawImage(
                                coverageImage,
                                coverage!.Value.Bounds.Left,
                                coverage.Value.Bounds.Top,
                                maskPaint
                            );
                        } else {
                            maskCanvas.DrawPath(aliasedPath ?? devicePath!, maskPaint);
                        }
                        maskCanvas.RestoreToCount(restore);
                        using var maskImage = mask.Image();
                        sourceCanvas.DrawImage(maskImage, 0, 0, maskInPaint);
                    }
                    if (layerPaint is null) {
                        CompositeLayer(
                            compositeTile = DrawingHelpers.CopyTile(source.Bitmap, compositeTile),
                            tile
                        );
                    } else if (deviceCanvas is null) {
                        DrawSampledIntoBinary(
                            tile,
                            deviceSpace: true,
                            (target, targetBitmap, drawingPaint) => {
                                // The layer holds a Java paint's raster, which Java 2D maps like an image.
                                using var layerImage =
                                    DrawingHelpers.DrawableImage(source.Bitmap, targetBitmap);
                                target.DrawImage(layerImage!, tile.Left, tile.Top, drawingPaint);
                            },
                            layerPaint
                        );
                    } else {
                        using (BeginDrawing(tile))
                        using (var layerImage = source.Image())
                            deviceCanvas.DrawImage(layerImage, tile.Left, tile.Top, layerPaint);
                    }
                }
            }
        } finally {
            deviceCanvas?.RestoreToCount(deviceRestore);
            paintTile.Dispose();
            source.Dispose();
            mask.Dispose();
            if (coveragePin.IsAllocated) {
                coveragePin.Free();
            }
            pin.Free();
            paintTilePixels = pixels;
        }
    }

    // The most pixels in one band: PDFBox's int[w * h * 4] of a band
    // (81,920 bytes) stays below the 85,000-byte large object threshold.
    const int PaintTileArea = 5120;

    // RenderPaintLayer's band pixels: the paint's, the masked source's and
    // the mask's, PaintTileArea each.
    int[]? paintTilePixels;

    // A bitmap over pixels RenderPaintLayer owns, with a canvas on it, both
    // remade only when the tile's size changes: a raster canvas draws
    // straight into the pixels, so it serves every tile of one size. Skia
    // allocates no pixel memory for it and frees none.
    sealed class PaintTileSlot(SKBitmap bitmap, IntPtr pixels) : IDisposable {
        SKCanvas? canvas;
        SKImageInfo info;

        internal SKBitmap Bitmap => bitmap;

        internal SKBitmap Install(SKImageInfo tileInfo) {
            if (info == tileInfo) {
                return bitmap;
            }
            canvas?.Dispose();
            canvas = null;
            if (!bitmap.InstallPixels(tileInfo, pixels, tileInfo.RowBytes)) {
                throw new InvalidOperationException("Unable to install paint tile pixels.");
            }
            info = tileInfo;
            return bitmap;
        }

        internal SKCanvas Canvas(SKImageInfo tileInfo) {
            Install(tileInfo);
            return canvas ??= new SKCanvas(bitmap);
        }

        // An image of the pixels as they are now, for one draw.
        internal SKImage Image() => SKImage.FromPixels(info, pixels, info.RowBytes)
            ?? throw new InvalidOperationException("Unable to wrap paint tile pixels.");

        public void Dispose() {
            canvas?.Dispose();
            bitmap.Dispose();
        }
    }

    // True when the count BGRA pixels from start all have alpha 255.
    static bool AllOpaque(int[] pixels, int start, int count) {
        for (var index = start; index < start + count; index++) {
            if ((uint)pixels[index] < 0xff000000u) {
                return false;
            }
        }
        return true;
    }

    // The paint a masked paint layer is drawn with under an alpha composite.
    SKPaint CreateAlphaLayerPaint() {
        var drawingPaint = CreateImagePaint();
        ApplyFallbackComposite(drawingPaint);
        if (!IsBinaryDestination) {
            ApplyDestinationLuma(drawingPaint);
        }
        return drawingPaint;
    }

    bool IsBinaryDestination => bitmap is { ColorType: SKColorType.Gray8 }
        && DrawingHelpers.GetImageType(bitmap) == DrawingHelpers.TYPE_BYTE_BINARY;

    // Java 2D composites a sampled colour (an image's, a texture's or a
    // gradient's) with a TYPE_BYTE_BINARY destination in RGB, rounding, and
    // only then picks black or white by DrawingHelpers.IsJavaBinarySampledBlack
    // (black-box probes of Java 25: 20,000 random translucent ARGB pixels
    // drawn over black and over white all match). So the drawing goes to an
    // RGB copy of the destination's bounds, which is then mapped back.
    void DrawSampledIntoBinary(
        SKRectI bounds,
        bool deviceSpace,
        Action<SKCanvas, SKBitmap?, SKPaint> draw,
        SKPaint paint
    ) {
        var destination = bitmap!;
        // Only Skia and this method read it: native pixels, released on return.
        using var copy = new NativeBitmap(
            new SKImageInfo(bounds.Width, bounds.Height, SKColorType.Bgra8888, SKAlphaType.Opaque)
        );
        using (var copyCanvas = new SKCanvas(copy)) {
            // The live pixels: DrawBitmap would copy the whole destination
            // first, once per band of a paint fill.
            using (var replacePaint = new SKPaint { BlendMode = SKBlendMode.Src })
            using (var destinationImage = DrawingHelpers.DrawableImage(destination, copy))
                copyCanvas.DrawImage(
                    destinationImage!,
                    new SKRect(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom),
                    new SKRect(0, 0, bounds.Width, bounds.Height),
                    replacePaint
                );
            ConfigureLayerCanvas(copyCanvas, bounds, deviceSpace);
            draw(copyCanvas, copy, paint);
        }
        MapSampledIntoBinary(
            copy.GetPixelSpan(),
            destination.PixelSpan,
            destination.RowBytes,
            bounds
        );
    }

    // Optimized from the first call, as AntialiasedFill's loops are.
    [MethodImpl((MethodImplOptions)512)]
    static void MapSampledIntoBinary(
        ReadOnlySpan<byte> sampled,
        Span<byte> grays,
        int rowBytes,
        SKRectI bounds
    ) {
        for (var row = 0; row < bounds.Height; row++) {
            // Opaque BGRA pixels, without gaps between the rows.
            var source = sampled.Slice(row * bounds.Width * 4, bounds.Width * 4);
            var target = grays.Slice((bounds.Top + row) * rowBytes + bounds.Left, bounds.Width);
            for (var x = 0; x < target.Length; x++) {
                target[x] =
                    DrawingHelpers.IsJavaBinarySampledBlack(
                        source[x * 4 + 2],
                        source[x * 4 + 1],
                        source[x * 4]
                    )
                        ? byte.MinValue
                        : byte.MaxValue;
            }
        }
    }

    void CompositeLayer(Bitmap source, SKRectI bounds) {
        var destination = bitmap
            ?? throw new InvalidOperationException("Composite rendering requires a bitmap-backed canvas.");
        var sourceColorModel = DrawingHelpers.GetColorModel(source);
        var destinationColorModel = DrawingHelpers.GetColorModel(destination);
        var sourceRaster = DrawingHelpers.GetRaster(source);
        if (TracksNativeDrawing) {
            // As in Java, compose into the image's own raster, in its colour
            // model, and render only the composed pixels. The output starts
            // as the destination, which Java passes as both rasters.
            var retained = DrawingHelpers.GetDetachedRaster(destination)!;
            var detachedInput =
                retained.CopyRegion(bounds.Left, bounds.Top, bounds.Width, bounds.Height);
            var detachedOutput =
                retained.CopyRegion(bounds.Left, bounds.Top, bounds.Width, bounds.Height);
            using (var context = composite.CreateContext(
                sourceColorModel,
                destinationColorModel,
                renderingHints
            )) {
                context.Compose(sourceRaster, detachedInput, detachedOutput);
            }
            DrawingHelpers.SetDetachedRasterRegion(
                destination,
                bounds.Left,
                bounds.Top,
                detachedOutput
            );
            return;
        }
        var destinationRaster = DrawingHelpers
            .GetRaster(destination)
            .CopyRegion(bounds.Left, bounds.Top, bounds.Width, bounds.Height);
        var output = DrawingHelpers.CreateIntermediate(
            bounds.Width,
            bounds.Height,
            DrawingHelpers.GetImageType(destination)
        );
        var outputRaster = DrawingHelpers.GetRaster(output);
        using (var context =
            composite.CreateContext(sourceColorModel, destinationColorModel, renderingHints)
        ) {
            context.Compose(sourceRaster, destinationRaster, outputRaster);
        }
        // Copy only the affected pixels, preserving straight-alpha values without
        // sending the result through another draw/premultiplication round trip.
        using var outputLease = output.Lease();
        using var outputPixels = outputLease.Bitmap.PeekPixels();
        var destinationInfo = destination.Info;
        var offset = checked(
            bounds.Top * destination.RowBytes + bounds.Left * destinationInfo.BytesPerPixel
        );
        if (!outputPixels.ReadPixels(
            destinationInfo.WithSize(bounds.Width, bounds.Height),
            IntPtr.Add(leasedBitmap!.GetPixels(), offset),
            destination.RowBytes
        )) {
            throw new InvalidOperationException("Unable to copy composite pixels to the destination.");
        }
        leasedBitmap.NotifyPixelsChanged();
    }

    void ConfigureLayerCanvas(SKCanvas layer, SKRectI bounds, bool deviceSpace = false) {
        layer.ResetMatrix();
        layer.Translate(-bounds.Left, -bounds.Top);
        layer.ClipRect(
            new SKRect(
                initialDeviceClip.Left,
                initialDeviceClip.Top,
                initialDeviceClip.Right,
                initialDeviceClip.Bottom
            )
        );
        if (clipRegion is not null) {
            layer.ClipPath(clipRegion, SKClipOperation.Intersect, antialias: false);
        }
        if (!deviceSpace) {
            layer.Concat(transform);
        }
    }

    // Java 2D never antialiases a clip, so canvases clip to whole pixels.
    void ApplyUserClip(SKCanvas target) {
        if (clipRegion is not null) {
            var matrix = target.TotalMatrix;
            target.ResetMatrix();
            target.ClipPath(clipRegion, SKClipOperation.Intersect, antialias: false);
            target.SetMatrix(matrix);
        }
    }

    void ClearClip() {
        clipPath?.Dispose();
        clipPath = null;
        clipRectangle = null;
        clipRegion?.Dispose();
        clipRegion = null;
    }

    // Intersects the clip with a user-space shape, following black-box
    // probes of Java 25's Graphics2D.clip on BufferedImages:
    // - Without a clip, the shape becomes the clip as setClip would set it.
    // - A rectangular clip intersected with a Rectangle2D the transform keeps
    //   axis-aligned stays a rectangle.
    // - Such a Rectangle2D that holds the whole clip leaves it as it is.
    // - Otherwise the device shapes are intersected. A rectangular result
    //   becomes the rectangle of the device pixels it touches, [floor(lo),
    //   ceil(hi)) on each axis; any other result is rasterised once (see
    //   AliasedFill.ClipRegion).
    void IntersectClipCore(object shape) {
        if (shape is Path2D managed) {
            using var managedLease = LeasePath(managed);
            IntersectClipCore(managedLease.Path);
            return;
        }
        var rectangle = AliasedFill.TryDeviceRectangle(
            shape,
            transform,
            out var left,
            out var top,
            out var right,
            out var bottom
        );
        if (clipPath is null) {
            if (rectangle) {
                SetClipRectangle(left, top, right, bottom);
                return;
            }
            var devicePath = DrawingHelpers.CreateSkiaPath(shape);
            devicePath.Transform(transform);
            SetClipShape(devicePath, AliasedFill.ClipRegion(shape, transform, RegionBounds()));
            return;
        }
        if (rectangle && clipRectangle is { } current) {
            SetClipRectangle(
                Math.Max(left, current.Left),
                Math.Max(top, current.Top),
                Math.Min(right, current.Right),
                Math.Min(bottom, current.Bottom)
            );
            return;
        }
        // Java has no inverse fills, but an SKPath clip may: its bounds are
        // those of what it leaves out.
        var clipBounds = clipPath.Bounds;
        if (rectangle
            && !IsInverse(clipPath)
            && left <= clipBounds.Left
            && top <= clipBounds.Top
            && right >= clipBounds.Right
            && bottom >= clipBounds.Bottom
        ) {
            return;
        }
        using var lease = DrawingHelpers.BorrowPath(shape);
        using var deviceAddition = new SKPath(lease.Path);
        deviceAddition.Transform(transform);
        var intersection = new SKPath();
        if (!clipPath.Op(deviceAddition, SKPathOp.Intersect, intersection)) {
            intersection.Dispose();
            throw new InvalidOperationException("Unable to intersect graphics clips.");
        }
        if (!IsInverse(intersection) && intersection.IsRect) {
            var touched = intersection.GetRect();
            intersection.Dispose();
            SetClipRectangle(
                Math.Floor(touched.Left),
                Math.Floor(touched.Top),
                Math.Ceiling(touched.Right),
                Math.Ceiling(touched.Bottom)
            );
            return;
        }
        SetClipShape(
            intersection,
            AliasedFill.ClipRegion(intersection, SKMatrix.Identity, RegionBounds())
        );

        static bool IsInverse(SKPath path) =>
            path.FillType is SKPathFillType.InverseWinding or SKPathFillType.InverseEvenOdd;
    }

    // Makes the device rectangle the clip; an empty one keeps nothing.
    void SetClipRectangle(double left, double top, double right, double bottom) {
        if (!(left < right && top < bottom)) {
            left = top = right = bottom = 0;
        }
        var devicePath = new SKPath();
        devicePath.AddRect(new SKRect((float)left, (float)top, (float)right, (float)bottom));
        SetClipShape(
            devicePath,
            AliasedFill.ClipRectangle(left, top, right, bottom, RegionBounds())
        );
        clipRectangle = (left, top, right, bottom);
    }

    // Makes the device path, whose pixels are region, the clip; both are
    // the graphics' own from now on.
    void SetClipShape(SKPath devicePath, SKPath region) {
        ClearClip();
        clipPath = devicePath;
        clipRegion = region;
        ResetCanvasState();
        ApplyUserClip(RequireCanvas());
    }

    // The device area a clip region has to describe.
    SKRect RegionBounds() {
        var area = initialDeviceClip;
        if (bitmap is not null) {
            area = SKRectI.Intersect(area, new SKRectI(0, 0, bitmap.Width, bitmap.Height));
        }
        return new SKRect(area.Left, area.Top, area.Right, area.Bottom);
    }

    // Only a bitmap has device pixels to move to; a canvas given directly
    // (an SVG or PDF document canvas, say) keeps the exact geometry.
    bool NormalizesStrokes() => bitmap is not null
        && IsAntialiasEnabled
        && !ReferenceEquals(
            renderingHints.GetValueOrDefault(RenderingHints.KEY_STROKE_CONTROL),
            RenderingHints.VALUE_STROKE_PURE
        );

    SKPath? NormalizedStroke(object shape) {
        using var lease = DrawingHelpers.BorrowPath(shape);
        return StrokeNormalization.Normalize(lease.Path, transform);
    }

    // The Skia path of a managed shape's segments for one operation: this
    // graphics' reused path, refilled, or a path of its own while that one
    // is out (a draw within a draw).
    DrawingHelpers.PathLease LeasePath(Path2D shape) {
        if (scratchPathOut || disposed) {
            return DrawingHelpers.BorrowPath(shape);
        }
        var path = scratchPath ??= new SKPath();
        scratchPathOut = true;
        shape.WriteTo(path);
        return new DrawingHelpers.PathLease(path, false, this);
    }

    internal void ReturnScratchPath(SKPath path) {
        scratchPathOut = false;
        if (disposed) {
            path.Dispose();
        }
    }

    // An antialiased fill of a managed shape with a colour: its device
    // segments go straight into Java 2D's coverage (AntialiasedFill),
    // mapped as a Skia path of the shape would be, so no Skia path is made.
    // False when FillAntialiased would not draw it this way.
    bool FillManagedAntialiased(Path2D shape) {
        if (bitmap is null || !IsAntialiasEnabled || paint is not RgbColor) {
            return false;
        }
        if (transform.Persp0 != 0 || transform.Persp1 != 0 || transform.Persp2 != 1) {
            return false;
        }
        var types = shape.DeviceSegments(
            transform,
            out var segmentCount,
            out var points,
            out var pathBounds
        );
        var bounds = DrawingBounds(pathBounds, stroked: false, deviceSpace: true);
        var mask = AntialiasedFill.Mask(
            types,
            segmentCount,
            points,
            shape.WindingRule == Path2D.WIND_EVEN_ODD,
            bounds
        );
        if (mask is null) {
            return true;
        }
        try {
            if (!TryBlendMask(mask, bounds)) {
                RenderMask(mask, bounds);
            }
        } finally {
            AntialiasedFill.Return(mask);
        }
        return true;
    }

    // Draws a colour through a Mask of bounds straight into an opaque image's
    // pixels, storing what RenderMask stores there. False (nothing drawn)
    // when the drawing needs more than that: a translucent colour, a custom
    // composite, an image of another format or with a retained raster, or a
    // clip that is not a rectangle. Skia blends a colour's mask one pixel wide
    // with another rounding, so those are left to it too.
    bool TryBlendMask(byte[] mask, SKRectI bounds) {
        if (paint is not RgbColor paintColor
            || composite is not AlphaComposite { Alpha: 1f }
            || bitmap is null
            || TracksNativeDrawing
        ) {
            return false;
        }
        SKColor drawn = paintColor;
        if (drawn.Alpha != byte.MaxValue || !RequireCanvas().IsClipRect) {
            return false;
        }
        if (bitmap.BytePixels is { } grays) {
            // JavaGrayLumaFilter's luma, times 256.
            var luma = 77 * drawn.Red + 150 * drawn.Green + 29 * drawn.Blue;
            if ((luma & 255) == 0) {
                AntialiasedFill.BlendGray(grays, bitmap.RowBytes, mask, bounds, luma >> 8);
                return true;
            }
            if (GrayBlends(paintColor, luma, bounds) is not { } blends) {
                return false;
            }
            AntialiasedFill.BlendGray(grays, bitmap.RowBytes, mask, bounds, blends);
            return true;
        }
        if (bitmap is not { ColorType: SKColorType.Bgra8888, AlphaType: SKAlphaType.Opaque }
            || bounds.Width < 2
        ) {
            return false;
        }
        AntialiasedFill.Blend(bitmap.PixelSpan, bitmap.RowBytes, mask, bounds, (uint)drawn);
        return true;
    }

    // What RenderMask stores for a colour whose luma, given times 256, falls
    // between two grays: at coverage * 256 + pixel. Skia blends such a luma
    // before it rounds, so it is asked, once the colour is drawn often enough
    // in a row, or over enough pixels, to repay that; null before.
    byte[]? GrayBlends(RgbColor color, int luma, SKRectI bounds) {
        if (luma != grayBlendsLuma) {
            grayBlendsLuma = luma;
            grayBlendsUses = 0;
            grayBlends = null;
        }
        if (grayBlends is not null) {
            return grayBlends;
        }
        // Skia takes about as long for a small mask as for 4096 pixels.
        grayBlendsUses += 1 + bounds.Width * bounds.Height / 4096;
        if (grayBlendsUses > 16) {
            var image = DrawingHelpers.CreateBitmap(256, 256, DrawingHelpers.TYPE_BYTE_GRAY);
            var blends = image.BytePixels!;
            var coverage = new byte[blends.Length];
            for (var index = 0; index < blends.Length; index++) {
                coverage[index] = (byte)(index >> 8);
                blends[index] = (byte)index;
            }
            var graphics = new Graphics2D(image) { Paint = color };
            graphics.RenderMask(coverage, new SKRectI(0, 0, 256, 256));
            graphics.Dispose();
            grayBlends = blends;
        }
        return grayBlends;
    }

    void RenderMask(byte[] mask, SKRectI bounds) => RenderLayer(
        (layer, _, drawingPaint) => AntialiasedFill.Draw(layer, mask, bounds, drawingPaint),
        stroked: false,
        imagePaint: false,
        new SKRect(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom),
        deviceSpace: true
    );

    // Fills shape, or the outline of the current BasicStroke along it, with
    // Java 2D's antialiased coverage; false (nothing drawn) for a perspective
    // transform or an inverse fill.
    bool FillAntialiased(object shape, bool stroked, SKRect? paintBounds) {
        if (transform.Persp0 != 0 || transform.Persp1 != 0 || transform.Persp2 != 1) {
            return false;
        }
        using var lease = DrawingHelpers.BorrowPath(shape);
        if (lease.Path.FillType is SKPathFillType.InverseWinding or SKPathFillType.InverseEvenOdd) {
            return false;
        }
        using var outline = stroked ? StrokeOutline(lease.Path) : null;
        // The device path only feeds the mask, so one path is reused from
        // fill to fill (one per glyph shown), the shape transformed into it.
        var devicePath = scratchDevicePath ?? new SKPath();
        scratchDevicePath = null;
        byte[]? mask;
        SKRectI bounds;
        try {
            (outline ?? lease.Path).Transform(in transform, devicePath);
            bounds = DrawingBounds(devicePath.Bounds, stroked: false, deviceSpace: true);
            mask = AntialiasedFill.Mask(devicePath, bounds);
        } finally {
            if (disposed || scratchDevicePath is not null) {
                devicePath.Dispose();
            } else {
                scratchDevicePath = devicePath;
            }
        }
        if (mask is null) {
            return true;
        }
        try {
            if (paint is RgbColor) {
                if (!TryBlendMask(mask, bounds)) {
                    RenderMask(mask, bounds);
                }
            } else {
                RenderPaintLayer(
                    outline ?? lease.Path,
                    stroked: false,
                    paintBounds: paintBounds,
                    coverage: (mask, bounds)
                );
            }
        } finally {
            AntialiasedFill.Return(mask);
        }
        return true;
    }

    // The outline of the current BasicStroke along path, in user space.
    // Dashes are expanded only within the visible area, as Skia's own
    // stroking does.
    SKPath StrokeOutline(SKPath path) {
        var basicStroke = (BasicStroke)stroke;
        double a = transform.ScaleX, b = transform.SkewY, c = transform.SkewX, d = transform.ScaleY;
        var scale = Math.Max(Math.Sqrt(a * a + b * b), Math.Sqrt(c * c + d * d));
        // Skia's offset curves at 8 times the device resolution came closer
        // to Java's on random curved strokes (total alpha difference 10639
        // -> 6928 over 60 cases) than at the device resolution.
        var resolution = (float)Math.Max(1, scale) * 8;
        var outline = new SKPath();
        var clip = DrawingBounds(null, stroked: false);
        if (clip.IsEmpty) {
            return outline;
        }
        using var strokePaint = basicStroke.CreateSkiaPaint();
        bool stroked;
        if (transform.TryInvert(out var inverse)) {
            var cull = inverse.MapRect(new SKRect(clip.Left, clip.Top, clip.Right, clip.Bottom));
            var margin =
                (float)(basicStroke.Width * Math.Max(basicStroke.MiterLimit, 2) + 1 / scale);
            cull.Inflate(margin, margin);
            stroked = strokePaint.GetFillPath(path, outline, cull, resolution);
        } else {
            stroked = strokePaint.GetFillPath(path, outline, resolution);
        }
        if (!stroked) {
            outline.Reset();
        }
        return outline;
    }

    // A BufferedImage's Java 2D graphics draws aliased unless KEY_ANTIALIASING
    // is VALUE_ANTIALIAS_ON (black-box probes of Java 25: fills and strokes
    // with no hint match VALUE_ANTIALIAS_OFF pixel for pixel). A canvas given
    // directly (an SVG or PDF document canvas, say) has no Java counterpart
    // and keeps its exact, antialiased geometry unless told otherwise.
    bool IsAntialiasEnabled =>
        renderingHints.GetValueOrDefault(RenderingHints.KEY_ANTIALIASING) is var hint
            && (ReferenceEquals(hint, RenderingHints.VALUE_ANTIALIAS_ON)
                || (bitmap is null && !ReferenceEquals(hint, RenderingHints.VALUE_ANTIALIAS_OFF))
            );

    void ApplyFallbackComposite(SKPaint drawingPaint) {
        if (composite is AlphaComposite alphaComposite) {
            drawingPaint.Color = drawingPaint.Color.WithAlpha(
                checked(
                    (byte)
                        Math.Round(
                            drawingPaint.Color.Alpha * alphaComposite.Alpha,
                            MidpointRounding.AwayFromZero
                        )
                )
            );
            return;
        }
        if (bitmap is null) {
            throw new InvalidOperationException(
                "Custom Java composites require a bitmap-backed CPU canvas."
            );
        }
    }

    // A colour drawn into TYPE_BYTE_GRAY becomes Java2D's luma of it. Into
    // TYPE_BYTE_BINARY (stored as Gray8 and quantized at 128 after each
    // draw) a solid colour, the background included, goes by the same luma:
    // black exactly when (77 R + 150 G + 29 B + 128) >> 8 < 128 (black-box
    // probes of Java 25: 0 of 140,608 colours differ, translucent grays over
    // black and white included). Sampled colours go by DrawSampledIntoBinary.
    void ApplyDestinationLuma(SKPaint drawingPaint) {
        if (bitmap is not { ColorType: SKColorType.Gray8 }) {
            return;
        }
        var imageType = DrawingHelpers.GetImageType(bitmap);
        if (imageType is DrawingHelpers.TYPE_BYTE_GRAY or DrawingHelpers.TYPE_BYTE_BINARY) {
            drawingPaint.ColorFilter = DrawingHelpers.JavaGrayLumaFilter;
        }
    }

    void QuantizeBinaryDestination(SKRectI bounds) {
        if (bitmap is null || DrawingHelpers.GetImageType(bitmap) != DrawingHelpers.TYPE_BYTE_BINARY) {
            return;
        }
        if (bitmap.ColorType == SKColorType.Gray8) {
            Quantize(bitmap.PixelSpan, bitmap.RowBytes, bounds);
            return;
        }
        // A decoded GIF of two colours.
        using var access = new PixelAccess(bitmap);
        for (var y = bounds.Top; y < bounds.Bottom; y++) {
            for (var x = bounds.Left; x < bounds.Right; x++) {
                var value = access.Get(x, y).Red < 128 ? byte.MinValue : byte.MaxValue;
                access.Set(x, y, new SKColor(value, value, value));
            }
        }
    }

    // Turns the Gray8 samples below 128 to 0 and the others to 255.
    // Optimized from the first call, as AntialiasedFill's loops are.
    [MethodImpl((MethodImplOptions)512)]
    internal static void Quantize(Span<byte> grays, int rowBytes, SKRectI bounds) {
        for (var y = bounds.Top; y < bounds.Bottom; y++) {
            var row = grays.Slice(y * rowBytes + bounds.Left, bounds.Width);
            var eights = MemoryMarshal.Cast<byte, ulong>(row);
            for (var index = 0; index < eights.Length; index++) {
                eights[index] = (eights[index] >> 7 & 0x0101010101010101) * 255;
            }
            for (var x = eights.Length * 8; x < row.Length; x++) {
                row[x] = row[x] < 128 ? byte.MinValue : byte.MaxValue;
            }
        }
    }

    // Brackets native drawing into device bounds of the bitmap (disposed
    // after the draw); null unless the bitmap is a CreateImage image.
    IDisposable? BeginDrawing(SKRectI bounds) =>
        TracksNativeDrawing ? DrawingHelpers.BeginNativeDrawing(bitmap!, bounds) : null;

    // The same for a user-space rectangle under the current transform.
    IDisposable? BeginDrawing(SKRect userBounds) =>
        TracksNativeDrawing ? BeginDrawing(DrawingBounds(userBounds, stroked: false)) : null;

    SKCanvas RequireCanvas() => !disposed
        ? canvas
            ?? throw new InvalidOperationException("This graphics instance delegates all drawing.")
        : throw new ObjectDisposedException(nameof(Graphics2D));

    void ResetCanvasState() {
        var activeCanvas = RequireCanvas();
        activeCanvas.RestoreToCount(restoreCount);
        restoreCount = activeCanvas.Save();
        activeCanvas.SetMatrix(transform);
    }

    SKRectI CanvasClipBounds() {
        var activeCanvas = RequireCanvas();
        return activeCanvas.DeviceClipBounds;
    }

    void ThrowIfDisposed() {
        if (disposed) {
            throw new ObjectDisposedException(nameof(Graphics2D));
        }
    }
}
