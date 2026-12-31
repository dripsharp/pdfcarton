// Mechanically translated from: org/apache/pdfbox/rendering/PageDrawer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Blend;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.Rendering;

public class PageDrawer : PDFGraphicsStreamEngine {
    static readonly ILogger LOG;

    static readonly string OS_NAME;

    static readonly bool IS_WINDOWS;

    static readonly bool IS_LINUX;

    readonly PDFRenderer renderer = null;

    readonly bool subsamplingAllowed = default;

    Graphics2D graphics = null;

    SKMatrix xform = default;

    float xformScalingFactorX = default;

    float xformScalingFactorY = default;

    PDRectangle pageSize = null;

    bool flipTG;

    int clipWindingRule;

    Path2D linePath;

    // The clip list last transferred to graphics, and the list that left in the
    // graphics state: a list of several paths is replaced by their intersection
    // there, but comes back when an outer graphics state is restored.
    (object Given, object Left) lastClips;

    object initialClip = null;

    IList<object> textClippings = new List<object>();

    // Glyphs added to the clipping path on this page, and the points of their outlines.
    long clipGlyphs;

    long clipPoints;

    readonly IDictionary<PDFont, GlyphCache> glyphCaches;

    readonly TilingPaintFactory tilingPaintFactory;

    readonly JavaDeque<TransparencyGroup> transparencyGroupStack;

    // Pixels of the groups and pattern cells being drawn, each inside the one before.
    long openGroupPixels;

    // Far deeper than any real page. A pattern can paint with itself.
    const int MaxOpenTilingCells = 8;

    int openTilingCells;

    // Bytes of the appearances made for annotations of this page. The document keeps them.
    long madeAppearanceBytes;

    // Stands for a tiling pattern that is over a limit, or a color whose function fails. An exception
    // would leave out more than the paint, such as the stroke of a filled path, or the place of the
    // text after it.
    static readonly IPaint LeftOutPaint = DrawingHelpers.ColorFromComponents(0, 0, 0, 0);

    int nestedHiddenOCGCount = default;

    readonly RenderDestination destination;

    readonly RenderingHints renderingHints = null;

    readonly float imageDownscalingOptimizationThreshold = default;

    LookupTable invTable;

    readonly IDictionary<COSBase, bool> blendModeMap;

    AnnotationFilter annotationFilter;

    public PageDrawer(PageDrawerParameters parameters) : base(parameters.Page) {
        this.flipTG = false;
        this.clipWindingRule = -1;
        this.linePath = PathHelpers.CreatePath();
        this.glyphCaches = JavaCompat.NewJavaDictionary<PDFont, GlyphCache>();
        this.tilingPaintFactory = new TilingPaintFactory(this);
        this.transparencyGroupStack = new JavaDeque<TransparencyGroup>();
        this.invTable = null;
        this.blendModeMap = JavaCompat.NewJavaDictionary<COSBase, bool>();
        this.annotationFilter = (annotation) => true;

        this.renderer = parameters.Renderer;
        this.subsamplingAllowed = parameters.IsSubsamplingAllowed;
        this.destination = parameters.Destination;
        this.renderingHints = parameters.RenderingHints;
        this.imageDownscalingOptimizationThreshold = parameters.ImageDownscalingOptimizationThreshold;
    }

    public virtual AnnotationFilter AnnotationFilter {
        get => this.annotationFilter;
        set => this.annotationFilter = value;
    }

    public PDFRenderer Renderer => this.renderer;

    protected internal Graphics2D Graphics => this.graphics;

    protected internal Path2D LinePath => this.linePath;

    void SetRenderingHints() {
        this.graphics.AddRenderingHints(JavaCompat.CastDictionary<object, object>(this.renderingHints));
    }

    public virtual void DrawPage(Graphics2D g, PDRectangle pageSize) {
        using var budget = PageBudget.Begin();
        this.clipGlyphs = this.clipPoints = 0;
        this.lastSoftMask = default;
        this.graphics = g;
        this.xform = this.graphics.Transform;
        var m = new Matrix(this.xform);
        this.xformScalingFactorX = Math.Abs(m.ScalingFactorX);
        this.xformScalingFactorY = Math.Abs(m.ScalingFactorY);
        this.initialClip = this.graphics.Clip;
        this.pageSize = pageSize;
        SetRenderingHints();
        this.graphics.Translate(0, pageSize.Height);
        this.graphics.Scale(1, -1);
        this.graphics.Translate(-pageSize.LowerLeftX, -pageSize.LowerLeftY);
        ProcessPage(Page);
        foreach (var annotation in Page.GetAnnotations(this.annotationFilter)) {
            PageBudget.Check();
            ShowAnnotation(annotation);
        }
        budget.Complete();
        this.graphics = null;
    }

    void OpenPixels(long pixels) {
        if (this.openGroupPixels > PdfCartonSettings.AllowedOpenGroupPixels - pixels) {
            throw PdfCartonSettings.TooManyGroupPixels();
        }
        this.openGroupPixels += pixels;
    }

    /// <summary>
    /// Call before the cell of a tiling pattern is allocated, and <see cref="CloseTilingCell"/>
    /// once it is drawn. Throws when too many are open, or take too many pixels together.
    /// </summary>
    internal void OpenTilingCell(long pixels) {
        if (this.openTilingCells >= MaxOpenTilingCells) {
            throw new LimitExceededException(
                $"More than {MaxOpenTilingCells} tiling patterns are painted with each other."
            );
        }
        OpenPixels(pixels);
        this.openTilingCells++;
    }

    internal void CloseTilingCell(long pixels) {
        this.openTilingCells--;
        this.openGroupPixels -= pixels;
    }

    internal virtual void DrawTilingPattern(
        Graphics2D g,
        PDTilingPattern pattern,
        PDColorSpace colorSpace,
        PDColor color,
        Matrix patternMatrix
    ) {
        var savedGraphics = this.graphics;
        this.graphics = g;
        var savedLinePath = this.linePath;
        this.linePath = PathHelpers.CreatePath();
        var savedClipWindingRule = this.clipWindingRule;
        this.clipWindingRule = -1;
        var savedLastClips = this.lastClips;
        this.lastClips = default;
        var savedInitialClip = this.initialClip;
        this.initialClip = null;
        var savedFlipTG = this.flipTG;
        this.flipTG = true;
        var savedTextClippings = this.textClippings;
        this.textClippings = new List<object>();
        var savedHiddenOCGCount = this.nestedHiddenOCGCount;
        var savedGroups = this.transparencyGroupStack.Count;
        try {
            SetRenderingHints();
            ProcessTilingPattern(pattern, color, colorSpace, patternMatrix);
        } finally {
            // The page can go on without the pattern. Its contents can also end inside text or
            // hidden content, or have a group that failed.
            while (this.transparencyGroupStack.Count > savedGroups) {
                this.transparencyGroupStack.Pop();
            }
            this.nestedHiddenOCGCount = savedHiddenOCGCount;
            this.textClippings = savedTextClippings;
            this.flipTG = savedFlipTG;
            this.graphics = savedGraphics;
            this.linePath = savedLinePath;
            this.lastClips = savedLastClips;
            this.initialClip = savedInitialClip;
            this.clipWindingRule = savedClipWindingRule;
        }
    }

    float ClampColor(float color) {
        return color < 0 ? 0 : (color > 1 ? 1 : color);
    }

    protected internal virtual IPaint GetPaint(PDColor color) {
        var colorSpace = color.ColorSpace;
        if (colorSpace == null) {
            LOG.LogError("colorSpace is null, will be rendered as transparency");
            return DrawingHelpers.ColorFromComponents(0, 0, 0, 0);
        } else {
            if (colorSpace is PDSeparation && "None" == ((PDSeparation)colorSpace).ColorantName) {
                return DrawingHelpers.ColorFromComponents(0, 0, 0, 0);
            } else {
                if (colorSpace is not PDPattern) {
                    float[] rgb;
                    try {
                        rgb = colorSpace.ToRGB(color.Components);
                    } catch (IOException e) when (e is not PageLimitException) {
                        LOG.LogWarning(e, "Color is left out: {Message}", e.Message);
                        return LeftOutPaint;
                    }
                    return DrawingHelpers.ColorFromFractions(
                        ClampColor(rgb[0]),
                        ClampColor(rgb[1]),
                        ClampColor(rgb[2])
                    );
                } else {
                    var patternSpace = (PDPattern)colorSpace;
                    var pattern = patternSpace.GetPattern(color);
                    if (pattern is PDTilingPattern) {
                        var tilingPattern = (PDTilingPattern)pattern;
                        if (tilingPattern.PaintType == PDTilingPattern.PaintColored) {
                            return this.tilingPaintFactory.Create(
                                    tilingPattern,
                                    (PDColorSpace)null,
                                    (PDColor)null,
                                    this.xform
                                ) ?? LeftOutPaint;
                        } else {
                            return this.tilingPaintFactory.Create(
                                    tilingPattern,
                                    patternSpace.UnderlyingColorSpace,
                                    color,
                                    this.xform
                                ) ?? LeftOutPaint;
                        }
                    } else {
                        var shadingPattern = (PDShadingPattern)pattern;
                        var shading = shadingPattern.Shading;
                        if (shading == null) {
                            LOG.LogError("shadingPattern is null, will be filled with transparency");
                            return DrawingHelpers.ColorFromComponents(0, 0, 0, 0);
                        }
                        return shading.ToPaint(
                            Matrix.Concatenate(InitialMatrix, shadingPattern.Matrix)
                        );
                    }
                }
            }
        }
    }

    protected internal void SetClip() {
        var clippingPaths = GraphicsState.ClippingPathsIdentity;
        if (clippingPaths != this.lastClips.Given && clippingPaths != this.lastClips.Left) {
            TransferClip(this.graphics);
            if (this.initialClip != null) { }
            this.lastClips = (clippingPaths, GraphicsState.ClippingPathsIdentity);
        }
    }

    protected internal virtual void TransferClip(Graphics2D graphics) {
        var clippingPath = GraphicsState.GetCurrentClippingPath();
        if (clippingPath.GetPathIterator(default).IsDone) {
            graphics.Clip = new SKRectI();
        } else {
            graphics.Clip = clippingPath;
        }
    }

    public override void BeginText() {
        SetClip();
        BeginTextClip();
    }

    public override void EndText() {
        EndTextClip();
    }

    void BeginTextClip() {
        this.textClippings = new List<object>();
    }

    void EndTextClip() {
        var state = GraphicsState;
        var renderingMode = state.TextState.RenderingMode;
        if (renderingMode.IsClip() && this.textClippings.Count > 0) {
            var path = PathHelpers.CreatePath(PathIterator.WIND_NON_ZERO, this.textClippings.Count);
            JavaCompat.ForEach(
                this.textClippings,
                (shape) => PathHelpers.AppendPath(path, shape, false)
            );
            state.IntersectClippingPath(path);
            this.textClippings = new List<object>();
            this.lastClips = default;
        }
    }

    protected internal override void ShowFontGlyph(
        Matrix textRenderingMatrix,
        PDFont font,
        int code,
        Vector displacement
    ) {
        var at = textRenderingMatrix.CreateAffineTransform();
        DrawingHelpers.ConcatenateInPlace(ref at, font.FontMatrix.CreateAffineTransform());
        var vectorFont = (IPDVectorFont)font;
        var cache = JavaCompat.MapGet(this.glyphCaches, font);
        if (cache == null) {
            cache = new GlyphCache(vectorFont);
            this.glyphCaches[font] = cache;
        }
        var path = cache.GetPathForCharacterCode(code);
        DrawGlyph(path, font, code, displacement, at);
    }

    void DrawGlyph(Path2D path, PDFont font, int code, Vector displacement, SKMatrix at) {
        var state = GraphicsState;
        var renderingMode = state.TextState.RenderingMode;
        if (path != null) {
            if (!font.IsEmbedded
                && !font.IsVertical
                && !font.IsStandard14
                && font.HasExplicitWidth(code)
            ) {
                var fontWidth = font.GetWidthFromFont(code);
                if (displacement.X > 0
                    && fontWidth > 0
                    && Math.Abs(fontWidth - displacement.X * 1000) > 1.0E-4D
                ) {
                    var pdfWidth = displacement.X * 1000;
                    DrawingHelpers.ScaleInPlace(ref at, pdfWidth / fontWidth, 1);
                }
            }
            object glyph = PathHelpers.CreateTransformedShape(at, path);
            if (IsContentRendered) {
                if (renderingMode.IsFill()) {
                    this.graphics.Composite = state.NonStrokingJavaComposite;
                    this.graphics.Paint = NonStrokingPaint;
                    SetClip();
                    this.graphics.Fill(glyph);
                }
                if (renderingMode.IsStroke()) {
                    this.graphics.Composite = state.StrokingJavaComposite;
                    this.graphics.Paint = StrokingPaint;
                    this.graphics.Stroke = Stroke;
                    SetClip();
                    this.graphics.Draw(glyph);
                }
            }
            if (renderingMode.IsClip()) {
                // Kept until the text ends, and then by each graphics state saved with this clip.
                this.clipPoints += path.TotalPoints;
                PdfCartonSettings.CheckTextClip(++this.clipGlyphs, this.clipPoints);
                this.textClippings.Add(glyph);
            }
        }
    }

    protected internal override void ShowType3Glyph(
        Matrix textRenderingMatrix,
        PDType3Font font,
        int code,
        Vector displacement
    ) {
        var state = GraphicsState;
        var renderingMode = state.TextState.RenderingMode;
        if (RenderingMode.Neither != renderingMode) {
            base.ShowType3Glyph(textRenderingMatrix, font, code, displacement);
        }
    }

    public override void AppendRectangle(Point2D p0, Point2D p1, Point2D p2, Point2D p3) {
        PathHelpers.MoveTo(this.linePath, (float)p0.X, (float)p0.Y);
        PathHelpers.LineTo(this.linePath, (float)p1.X, (float)p1.Y);
        PathHelpers.LineTo(this.linePath, (float)p2.X, (float)p2.Y);
        PathHelpers.LineTo(this.linePath, (float)p3.X, (float)p3.Y);
        PathHelpers.Close(this.linePath);
    }

    IPaint ApplySoftMaskToPaint(IPaint parentPaint, PDSoftMask softMask) {
        if (softMask == null || softMask.Group == null) {
            return parentPaint;
        }
        // Every glyph and path drawn under a mask asks for it.
        var reusable = IsContentRendered && !(this.textClippings?.Count > 0);
        var key = reusable ? SoftMaskKey(softMask) : null;
        if (reusable && key.Equals(this.lastSoftMask.Key)) {
            return new SoftMask(
                parentPaint,
                this.lastSoftMask.Gray,
                this.lastSoftMask.Bounds,
                this.lastSoftMask.BackdropColor,
                softMask.TransferFunction
            );
        }
        var backdropsBefore = this.backdropsDrawn;
        PDColor backdropColor = null;
        var subType = softMask.SubType;
        var form = softMask.Group;
        if (COSName.Luminosity.Equals(subType)) {
            var backdropColorArray = softMask.BackdropColor;
            if (backdropColorArray != null) {
                var colorSpace = form.Group.GetColorSpace(form.Resources);
                if (colorSpace != null && colorSpace.NumberOfComponents == backdropColorArray.Count) {
                    backdropColor = new PDColor(backdropColorArray, colorSpace);
                }
            }
        }
        var transparencyGroup = new TransparencyGroup(
            form,
            true,
            softMask.InitialTransformationMatrix,
            backdropColor,
            this
        );
        var image = transparencyGroup.Image;
        if (image == null) {
            return parentPaint;
        }
        var gray = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            DrawingHelpers.TYPE_BYTE_GRAY
        );
        if (COSName.Alpha.Equals(subType)) {
            DrawingHelpers.SetImageData(gray, DrawingHelpers.GetAlphaRaster(image));
        } else {
            if (COSName.Luminosity.Equals(subType)) {
                var g = DrawingHelpers.CreateGraphics(gray);
                g.DrawImage(image, 0, 0, (object)null);
                g.Dispose();
            } else {
                throw new IOException($"Invalid soft mask subtype: {subType}");
            }
        }
        gray = AdjustImage(gray);
        var tpgBounds = transparencyGroup.Bounds;
        // A group in the mask can read what the page shows at the moment.
        if (reusable && this.backdropsDrawn == backdropsBefore) {
            this.lastSoftMask = (key, gray, tpgBounds, backdropColor);
        }
        return new SoftMask(parentPaint, gray, tpgBounds, backdropColor, softMask.TransferFunction);
    }

    // Everything a mask's image depends on. That includes the state its form
    // inherits: ProcessSoftMask resets only the colours, matrices, blend mode
    // and alpha.
    object SoftMaskKey(PDSoftMask softMask) {
        var state = GraphicsState;
        var text = state.TextState;
        // Leaves another object whenever the clip has changed.
        state.GetCurrentClippingPath();
        return (
            (
                softMask.COSObject,
                softMask.InitialTransformationMatrix,
                state.ClippingPathsIdentity,
                this.xform,
                this.pageSize,
                this.flipTG,
                Resources
            ),
            (
                state.LineWidth,
                state.LineCap,
                state.LineJoin,
                state.MiterLimit,
                state.LineDashPattern,
                state.Transfer
            ),
            (
                text.CharacterSpacing,
                text.WordSpacing,
                text.HorizontalScaling,
                text.Leading,
                text.Font,
                text.FontSize,
                text.RenderingMode,
                text.Rise
            )
        );
    }

    Bitmap AdjustImage(Bitmap gray) {
        var at = this.xform;
        DrawingHelpers.ScaleInPlace(
            ref at,
            1.0D / this.xformScalingFactorX,
            1.0D / this.xformScalingFactorY
        );
        var originalBounds = DrawingHelpers.RectangleI(
            DrawingHelpers.GetImageWidth(gray),
            DrawingHelpers.GetImageHeight(gray)
        );
        var transformedBounds = DrawingHelpers.TransformedShapeBounds(at, originalBounds);
        DrawingHelpers.PreConcatenateInPlace(
            ref at,
            PathHelpers.Translation(-transformedBounds.Left, -transformedBounds.Top)
        );
        var width = JavaCompat.NumberIntValue(Math.Ceiling(transformedBounds.Width));
        var height = JavaCompat.NumberIntValue(Math.Ceiling(transformedBounds.Height));
        if (width == DrawingHelpers.GetImageWidth(gray)
            && height == DrawingHelpers.GetImageHeight(gray)
            && DrawingHelpers.IsIdentity(at)
        ) {
            return gray;
        }
        var transformedGray =
            DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_BYTE_GRAY);
        var g2 = DrawingHelpers.CreateGraphics(transformedGray);
        g2.DrawImage(gray, at, (object)null);
        g2.Dispose();
        return transformedGray;
    }

    IPaint StrokingPaint {
        get {
            var graphicsState = GraphicsState;
            return ApplySoftMaskToPaint(
                GetPaint(graphicsState.StrokingColor),
                graphicsState.SoftMask
            );
        }
    }

    protected internal IPaint NonStrokingPaint {
        get {
            var graphicsState = GraphicsState;
            return ApplySoftMaskToPaint(
                GetPaint(graphicsState.NonStrokingColor),
                graphicsState.SoftMask
            );
        }
    }

    (object Key, Bitmap Gray, SKRect Bounds, PDColor BackdropColor) lastSoftMask;

    // Groups drawn over a copy of what is below them, so far.
    int backdropsDrawn;

    Bitmap scaledImage = null;

    WeakReference<Bitmap> scaledImageSource = null;

    IStroke Stroke {
        get {
            var state = GraphicsState;
            var lineWidth = TransformWidth(state.LineWidth);
            if (lineWidth < 0.25D) {
                lineWidth = 0.25F;
            }
            var dashPattern = state.LineDashPattern;
            var dashArray = dashPattern.DashArray;
            if (IsAllZeroDash(dashArray)) {
                return new StrokeAdapter((p) => new Area());
            }
            float phaseStart = dashPattern.Phase;
            dashArray = GetDashArray(dashPattern);
            phaseStart = TransformWidth(phaseStart);
            var lineCap = Math.Min(2, Math.Max(0, state.LineCap));
            var lineJoin = Math.Min(2, Math.Max(0, state.LineJoin));
            var miterLimit = state.MiterLimit;
            if (miterLimit < 1) {
                LOG.LogWarning(
                    "Miter limit must be >= 1, value {MiterLimit} is ignored",
                    miterLimit
                );
                miterLimit = 10;
            }
            phaseStart = Math.Min(phaseStart, short.MaxValue);
            return new BasicStroke(lineWidth, lineCap, lineJoin, miterLimit, dashArray, phaseStart);
        }
    }

    bool IsAllZeroDash(float[] dashArray) {
        if (dashArray.Length > 0) {
            for (int i = 0; i < dashArray.Length; ++i) {
                if (dashArray[i] != 0) {
                    return false;
                }
            }
            return true;
        }
        return false;
    }

    float[] GetDashArray(PDLineDashPattern dashPattern) {
        var dashArray = dashPattern.DashArray;
        if (dashArray.Length == 0) {
            return null;
        }
        for (int i = 0; i < dashArray.Length; ++i) {
            if (float.IsInfinity(dashArray[i]) || float.IsNaN(dashArray[i])) {
                return null;
            }
        }
        for (int i = 0; i < dashArray.Length; ++i) {
            var w = TransformWidth(dashArray[i]);
            if (this.xformScalingFactorX < 0.5F) {
                dashArray[i] = Math.Max(w, 0.2F);
            } else {
                dashArray[i] = Math.Max(w, 0.062F);
            }
        }
        return dashArray;
    }

    public override void StrokePath() {
        try {
            if (IsContentRendered) {
                this.graphics.Composite = GraphicsState.StrokingJavaComposite;
                this.graphics.Paint = StrokingPaint;
                this.graphics.Stroke = Stroke;
                SetClip();
                this.graphics.Draw(this.linePath);
            }
        } finally {
            // Also when a paint is refused, or the next path would start with this one.
            PathHelpers.ResetPath(this.linePath);
        }
    }

    public override void FillPath(int windingRule) {
        var graphicsState = GraphicsState;
        this.graphics.Composite = graphicsState.NonStrokingJavaComposite;
        SetClip();
        PathHelpers.SetWindingRule(this.linePath, windingRule);
        var bounds = this.linePath.Bounds;
        var noAntiAlias = IsRectangular(this.linePath) && bounds.Width > 1 && bounds.Height > 1;
        if (noAntiAlias) {
            this.graphics.SetRenderingHint(
                RenderingHints.KEY_ANTIALIASING,
                RenderingHints.VALUE_ANTIALIAS_OFF
            );
        }
        try {
            object shape;
            if (graphicsState.NonStrokingColorSpace is PDPattern) {
                var area = PathHelpers.CreateArea(this.linePath);
                var clip = this.graphics.Clip;
                if (clip != null) {
                    area.Intersect(PathHelpers.CreateArea(clip));
                }
                IntersectShadingBBox(graphicsState.NonStrokingColor, area);
                shape = area;
            } else {
                shape = this.linePath;
            }
            if (IsContentRendered && !PathHelpers.ShapePathIterator(shape, default).IsDone) {
                this.graphics.Paint = NonStrokingPaint;
                this.graphics.Fill(shape);
            }
        } finally {
            // Also when a paint is refused, or the next path would start with this one.
            PathHelpers.ResetPath(this.linePath);
            if (noAntiAlias) {
                SetRenderingHints();
            }
        }
    }

    void IntersectShadingBBox(PDColor color, Area area) {
        if (color.ColorSpace is PDPattern) {
            var colorSpace = color.ColorSpace;
            var pat = ((PDPattern)colorSpace).GetPattern(color);
            if (pat is PDShadingPattern) {
                var shading = ((PDShadingPattern)pat).Shading;
                var bbox = shading.BBox;
                if (bbox != null) {
                    var m = Matrix.Concatenate(InitialMatrix, pat.Matrix);
                    var bboxArea = PathHelpers.CreateArea(bbox.Transform(m));
                    area.Intersect(bboxArea);
                }
            }
        }
    }

    bool IsRectangular(Path2D path) {
        var iter = PathHelpers.PathIterator(path, default);
        var coords = new double[6];
        int count = 0;
        var xs = new int[4];
        var ys = new int[4];
        while (!iter.IsDone) {
            switch (iter.CurrentSegment(coords)) {
                case PathIterator.SEG_MOVETO:
                    if (count == 0) {
                        xs[count] = JavaCompat.NumberIntValue(Math.Floor(coords[0]));
                        ys[count] = JavaCompat.NumberIntValue(Math.Floor(coords[1]));
                    } else {
                        return false;
                    }
                    count++;
                    break;
                case PathIterator.SEG_LINETO:
                    if (count < 4) {
                        xs[count] = JavaCompat.NumberIntValue(Math.Floor(coords[0]));
                        ys[count] = JavaCompat.NumberIntValue(Math.Floor(coords[1]));
                    } else {
                        return false;
                    }
                    count++;
                    break;
                case PathIterator.SEG_CUBICTO:
                    return false;
                default:
                    break;
            }
            iter.Next();
        }
        if (count == 4) {
            return xs[0] == xs[1] || xs[0] == xs[2] || ys[0] == ys[1] || ys[0] == ys[3];
        }
        return false;
    }

    public override void FillAndStrokePath(int windingRule) {
        var path = PathHelpers.ClonePath(this.linePath);
        FillPath(windingRule);
        this.linePath = path;
        StrokePath();
    }

    public override void Clip(int windingRule) {
        this.clipWindingRule = windingRule;
        if (this.clipWindingRule != -1) {
            PathHelpers.SetWindingRule(this.linePath, this.clipWindingRule);
            if (!PathHelpers.PathIterator(this.linePath, default).IsDone) {
                GraphicsState.IntersectClippingPath(AdjustClip(this.linePath));
            }
            this.lastClips = default;
            this.clipWindingRule = -1;
        }
    }

    public override void MoveTo(float x, float y) {
        PathHelpers.MoveTo(this.linePath, x, y);
    }

    public override void LineTo(float x, float y) {
        PathHelpers.LineTo(this.linePath, x, y);
    }

    public override void CurveTo(float x1, float y1, float x2, float y2, float x3, float y3) {
        PathHelpers.CurveTo(this.linePath, x1, y1, x2, y2, x3, y3);
    }

    public override Point2D CurrentPoint => PathHelpers.CurrentPoint(this.linePath);

    public override void ClosePath() {
        PathHelpers.Close(this.linePath);
    }

    public override void EndPath() {
        PathHelpers.ResetPath(this.linePath);
    }

    Path2D AdjustClip(Path2D linePath) {
        var tx = this.graphics.Transform;
        var type = DrawingHelpers.GetTransformType(tx);
        if ((type & ~(DrawingHelpers.TYPE_TRANSLATION | DrawingHelpers.TYPE_FLIP)) == 0) {
            return linePath;
        } else {
            if ((type
                    & ~((DrawingHelpers.TYPE_TRANSLATION | DrawingHelpers.TYPE_FLIP)
                        | DrawingHelpers.TYPE_MASK_SCALE
                    )
                ) == 0
            ) {
                double sx = Math.Abs(tx.ScaleX);
                double sy = Math.Abs(tx.ScaleY);
                if (sx > 1.0D && sy > 1.0D) {
                    return linePath;
                }
                SKRect bounds = DrawingHelpers.PathBounds(linePath);
                double w = bounds.Width;
                double h = bounds.Height;
                var sw = sx * w;
                var sh = sy * h;
                double minSize = 2.0D;
                if (sw < minSize || sh < minSize) {
                    double x = bounds.Left;
                    double y = bounds.Top;
                    if (sw < minSize) {
                        w = minSize / sx;
                        x = DrawingHelpers.ShapeCenterX(bounds) - w / 2;
                    }
                    if (sh < minSize) {
                        h = minSize / sy;
                        y = DrawingHelpers.ShapeCenterY(bounds) - h / 2;
                    }
                    return PathHelpers.CreatePath(DrawingHelpers.Rectangle(x, y, w, h));
                }
            }
        }
        return linePath;
    }

    public override void DrawImage(IPDImage pdImage) {
        if (pdImage is PDImageXObject && IsHiddenOCG(((PDImageXObject)pdImage).OptionalContent)) {
            return;
        }
        if (!IsContentRendered) {
            return;
        }
        try {
            DrawVisibleImage(pdImage);
        } finally {
            if (!pdImage.Interpolate) {
                SetRenderingHints();
            }
        }
    }

    // Can change the rendering hints, which DrawImage sets again.
    void DrawVisibleImage(IPDImage pdImage) {
        var graphicsState = GraphicsState;
        var ctm = graphicsState.CurrentTransformationMatrix;
        var at = ctm.CreateAffineTransform();
        if (!pdImage.Interpolate) {
            Bitmap bim;
            if (this.subsamplingAllowed) {
                bim = pdImage.GetImage(default, GetSubsampling(pdImage, at));
            } else {
                bim = pdImage.Image;
            }
            var isScaledUp = DrawingHelpers.GetImageWidth(bim)
                    <= Math.Abs(JavaCompat.MathRoundFloat(ctm.ScalingFactorX * this.xformScalingFactorX))
                || DrawingHelpers.GetImageHeight(bim)
                    <= Math.Abs(JavaCompat.MathRoundFloat(ctm.ScalingFactorY * this.xformScalingFactorY));
            if (isScaledUp) {
                this.graphics.SetRenderingHint(
                    RenderingHints.KEY_INTERPOLATION,
                    RenderingHints.VALUE_INTERPOLATION_NEAREST_NEIGHBOR
                );
            }
        }
        this.graphics.Composite = graphicsState.NonStrokingJavaComposite;
        SetClip();
        if (pdImage.IsStencil) {
            if (graphicsState.NonStrokingColor.ColorSpace is PDPattern) {
                var paint = GetPaint(graphicsState.NonStrokingColor);
                if (ReferenceEquals(paint, LeftOutPaint)) {
                    return;
                }
                var unitRect = DrawingHelpers.Rectangle((float)0, (float)0, (float)1, (float)1);
                var bounds = DrawingHelpers.TransformedShapeBounds(at, unitRect);
                var w = JavaCompat.NumberIntValue(Math.Ceiling(bounds.Width));
                var h = JavaCompat.NumberIntValue(Math.Ceiling(bounds.Height));
                PdfCartonSettings.CheckImageSize(w, h);
                var renderedPaint = DrawingHelpers.CreateBitmap(w, h, DrawingHelpers.TYPE_INT_ARGB);
                var g = DrawingHelpers.CreateGraphics(renderedPaint);
                g.Translate(-bounds.Left, -bounds.Top);
                g.Paint = paint;
                g.SetRenderingHints(
                    JavaCompat.CastDictionary<object, object>(this.graphics.RenderingHints)
                );
                // Whole pixels, as the mask has the partly covered ones at the edges.
                g.Fill(DrawingHelpers.Rectangle(bounds.Left, bounds.Top, (float)w, (float)h));
                g.Dispose();
                var mask = pdImage.Image;
                var imageTransform = at;
                var maskWidth = DrawingHelpers.GetImageWidth(mask);
                var maskHeight = DrawingHelpers.GetImageHeight(mask);
                DrawingHelpers.ScaleInPlace(
                    ref imageTransform,
                    1.0D / maskWidth,
                    -1.0D / maskHeight
                );
                DrawingHelpers.TranslateInPlace(ref imageTransform, 0, -maskHeight);
                var full = g.Transform;
                DrawingHelpers.ConcatenateInPlace(ref full, imageTransform);
                var m = new Matrix(full);
                double scaleX = Math.Abs(m.ScalingFactorX);
                double scaleY = Math.Abs(m.ScalingFactorY);
                var smallMask = maskWidth <= 8 && maskHeight <= 8;
                if (maskWidth == 1 && maskHeight == 1) {
                    smallMask = false;
                }
                if (!smallMask) {
                    var tmp = DrawingHelpers.CreateBitmap(
                        maskWidth,
                        maskHeight,
                        DrawingHelpers.TYPE_INT_RGB
                    );
                    mask = new LookupOp(GetInvLookupTable(), this.graphics.RenderingHints).Filter(
                        mask,
                        tmp
                    );
                }
                var renderedMask = DrawingHelpers.CreateBitmap(w, h, DrawingHelpers.TYPE_INT_RGB);
                g = DrawingHelpers.CreateGraphics(renderedMask);
                g.Translate(-bounds.Left, -bounds.Top);
                g.SetRenderingHints(
                    JavaCompat.CastDictionary<object, object>(this.graphics.RenderingHints)
                );
                if (smallMask) {
                    g.DrawImage(mask, imageTransform, (object)null);
                } else {
                    if (scaleX != 0 && scaleY != 0) {
                        while (scaleX < 0.25D || JavaCompat.MathRound(maskWidth * scaleX) < 1) {
                            scaleX *= 2.0D;
                        }
                        while (scaleY < 0.25D || JavaCompat.MathRound(maskHeight * scaleY) < 1) {
                            scaleY *= 2.0D;
                        }
                        var w2 = (int)JavaCompat.MathRound(maskWidth * scaleX);
                        var h2 = (int)JavaCompat.MathRound(maskHeight * scaleY);
                        var scaledMask =
                            DrawingHelpers.ScaleImage(mask, w2, h2, DrawingHelpers.SCALE_SMOOTH);
                        DrawingHelpers.ScaleInPlace(
                            ref imageTransform,
                            1.0F / Math.Abs(scaleX),
                            1.0F / Math.Abs(scaleY)
                        );
                        g.DrawImage(scaledMask, imageTransform, (object)null);
                    }
                }
                g.Dispose();
                int[] alphaPixel = null;
                int[] rasterPixel = null;
                var raster = DrawingHelpers.GetRaster(renderedPaint);
                var alpha = DrawingHelpers.GetRaster(renderedMask);
                for (int y = 0; y < h; y++) {
                    for (int x = 0; x < w; x++) {
                        alphaPixel = alpha.GetPixel(x, y, alphaPixel);
                        rasterPixel = raster.GetPixel(x, y, rasterPixel);
                        // Java replaces the alpha, which makes black what the pattern leaves out.
                        rasterPixel[3] = rasterPixel[3] * alphaPixel[0] / 255;
                        raster.SetPixel(x, y, rasterPixel);
                    }
                }
                var placement = PathHelpers.Translation(bounds.Left, bounds.Top);
                if (graphicsState.SoftMask == null) {
                    this.graphics.DrawImage(renderedPaint, placement, (object)null);
                } else {
                    // The soft mask is in the pixels of the page. An image is upside down in its square.
                    DrawingHelpers.TranslateInPlace(ref placement, 0, h);
                    DrawingHelpers.ScaleInPlace(ref placement, w, -h);
                    DrawBufferedImage(pdImage, renderedPaint, placement);
                }
            } else {
                var image = pdImage.GetStencilImage(NonStrokingPaint);
                DrawBufferedImage(pdImage, image, at);
            }
        } else {
            if (this.subsamplingAllowed) {
                var subsampling = GetSubsampling(pdImage, at);
                DrawBufferedImage(pdImage, pdImage.GetImage(default, subsampling), at);
            } else {
                DrawBufferedImage(pdImage, pdImage.Image, at);
            }
        }
    }

    protected internal virtual int GetSubsampling(IPDImage pdImage, SKMatrix at) {
        var scale =
            Math.Abs(DrawingHelpers.Determinant(at) * DrawingHelpers.Determinant(this.xform));
        var imageWidth = pdImage.Width;
        var imageHeight = pdImage.Height;
        var subsampling =
            JavaCompat.NumberIntValue(Math.Floor(Math.Sqrt(imageWidth * imageHeight / scale)));
        if (subsampling > 8) {
            subsampling = 8;
        }
        if (subsampling < 1) {
            subsampling = 1;
        }
        if (subsampling > imageWidth || subsampling > imageHeight) {
            subsampling = Math.Min(imageWidth, imageHeight);
        }
        return subsampling;
    }

    // Some pages draw one large image many times, so the last one scaled is kept.
    Bitmap GetScaledImage(Bitmap image, int width, int height) {
        if (this.scaledImage != null
            && DrawingHelpers.GetImageWidth(this.scaledImage) == width
            && DrawingHelpers.GetImageHeight(this.scaledImage) == height
            && this.scaledImageSource.TryGetTarget(out Bitmap source)
            && object.ReferenceEquals(source, image)
        ) {
            return this.scaledImage;
        }
        this.scaledImage =
            DrawingHelpers.ScaleImage(image, width, height, DrawingHelpers.SCALE_SMOOTH);
        this.scaledImageSource = new WeakReference<Bitmap>(image);
        return this.scaledImage;
    }

    void DrawBufferedImage(IPDImage pdImage, Bitmap image, SKMatrix at) {
        var originalTransform = this.graphics.Transform;
        var imageTransform = at;
        var width = DrawingHelpers.GetImageWidth(image);
        var height = DrawingHelpers.GetImageHeight(image);
        DrawingHelpers.ScaleInPlace(ref imageTransform, 1.0D / width, -1.0D / height);
        DrawingHelpers.TranslateInPlace(ref imageTransform, 0, -height);
        var softMask = GraphicsState.SoftMask;
        var hasImageMask = pdImage.COSObject.ContainsKey(COSName.Mask)
            || pdImage.COSObject.ContainsKey(COSName.Smask);
        if (softMask != null && !hasImageMask) {
            var rectangle =
                DrawingHelpers.Rectangle((float)0, (float)0, (float)width, (float)height);
            IPaint awtPaint = new TexturePaint(image, rectangle);
            awtPaint = ApplySoftMaskToPaint(awtPaint, softMask);
            this.graphics.Paint = awtPaint;
            this.graphics.ConcatTransform(imageTransform);
            try {
                this.graphics.Fill(rectangle);
            } finally {
                this.graphics.Transform = originalTransform;
            }
        } else {
            var transfer = GraphicsState.Transfer;
            if (transfer is COSArray || transfer is COSDictionary) {
                image = ApplyTransferFunction(image, transfer);
            }
            var imageTransformMatrix = new Matrix(imageTransform);
            var graphicsTransformMatrix = new Matrix(originalTransform);
            var scaleX = Math.Abs(
                imageTransformMatrix.ScalingFactorX * graphicsTransformMatrix.ScalingFactorX
            );
            var scaleY = Math.Abs(
                imageTransformMatrix.ScalingFactorY * graphicsTransformMatrix.ScalingFactorY
            );
            if ((scaleX < this.imageDownscalingOptimizationThreshold
                    || scaleY < this.imageDownscalingOptimizationThreshold
                )
                && JavaCompat.Equals(
                    RenderingHints.VALUE_RENDER_QUALITY,
                    this.graphics.GetRenderingHint(RenderingHints.KEY_RENDERING)
                )
                && JavaCompat.Equals(
                    RenderingHints.VALUE_INTERPOLATION_BICUBIC,
                    this.graphics.GetRenderingHint(RenderingHints.KEY_INTERPOLATION)
                )
            ) {
                var w = JavaCompat.MathRoundFloat(DrawingHelpers.GetImageWidth(image) * scaleX);
                var h = JavaCompat.MathRoundFloat(DrawingHelpers.GetImageHeight(image) * scaleY);
                if (w < 1 || h < 1) {
                    this.graphics.DrawImage(image, imageTransform, (object)null);
                    return;
                }
                var imageToDraw = GetScaledImage(image, w, h);
                DrawingHelpers.ScaleInPlace(
                    ref imageTransform,
                    1.0F / w * DrawingHelpers.GetImageWidth(image),
                    1.0F / h * DrawingHelpers.GetImageHeight(image)
                );
                DrawingHelpers.PreConcatenateInPlace(ref imageTransform, originalTransform);
                this.graphics.Transform = DrawingHelpers.Identity();
                try {
                    this.graphics.DrawImage(imageToDraw, imageTransform, (object)null);
                } finally {
                    this.graphics.Transform = originalTransform;
                }
            } else {
                var graphicsConfiguration = this.graphics.DeviceConfiguration;
                int deviceType = GraphicsDevice.TYPE_RASTER_SCREEN;
                if (graphicsConfiguration != null) {
                    var graphicsDevice = graphicsConfiguration.Device;
                    if (graphicsDevice != null) {
                        deviceType = graphicsDevice.Type;
                    }
                }
                if (deviceType == GraphicsDevice.TYPE_PRINTER
                    && DrawingHelpers.GetImageType(image) != DrawingHelpers.TYPE_4BYTE_ABGR
                    && (IS_WINDOWS || IS_LINUX)
                ) {
                    var bim = DrawingHelpers.CreateBitmap(
                        DrawingHelpers.GetImageWidth(image),
                        DrawingHelpers.GetImageHeight(image),
                        DrawingHelpers.TYPE_4BYTE_ABGR
                    );
                    var g = DrawingHelpers.CreateGraphics(bim);
                    g.DrawImage(image, 0, 0, (object)null);
                    g.Dispose();
                    image = bim;
                }
                this.graphics.DrawImage(image, imageTransform, (object)null);
            }
        }
    }

    Bitmap ApplyTransferFunction(Bitmap image, COSBase transfer) {
        Bitmap bim;
        var imageWidth = DrawingHelpers.GetImageWidth(image);
        var imageHeight = DrawingHelpers.GetImageHeight(image);
        if (DrawingHelpers.GetColorModel(image).HasAlpha) {
            bim =
                DrawingHelpers.CreateBitmap(imageWidth, imageHeight, DrawingHelpers.TYPE_INT_ARGB);
        } else {
            bim = DrawingHelpers.CreateBitmap(imageWidth, imageHeight, DrawingHelpers.TYPE_INT_RGB);
        }
        int[] rMap;
        int[] gMap;
        int[] bMap;
        PDFunction rf;
        PDFunction gf;
        PDFunction bf;
        if (transfer is COSArray) {
            var ar = (COSArray)transfer;
            rf = PDFunction.Create(ar.GetObject(0));
            gf = PDFunction.Create(ar.GetObject(1));
            bf = PDFunction.Create(ar.GetObject(2));
            rMap = new int[256];
            gMap = new int[256];
            bMap = new int[256];
        } else {
            rf = PDFunction.Create(transfer);
            gf = rf;
            bf = rf;
            rMap = new int[256];
            gMap = rMap;
            bMap = rMap;
        }
        var input = new float[1];
        for (int x = 0; x < imageWidth; ++x) {
            for (int y = 0; y < imageHeight; ++y) {
                var rgb = DrawingHelpers.GetRgb(image, x, y);
                var ri = (rgb >> 16) & 255;
                var gi = (rgb >> 8) & 255;
                var bi = rgb & 255;
                int ro;
                int go;
                int bo;
                if (rMap[ri] != default) {
                    ro = JavaCompat.UnboxObject<int>(rMap[ri]);
                } else {
                    input[0] = (ri & 255) / 255.0F;
                    ro = JavaCompat.NumberIntValue(rf.Eval(input)[0] * 255);
                    rMap[ri] = ro;
                }
                if (gMap[gi] != default) {
                    go = JavaCompat.UnboxObject<int>(gMap[gi]);
                } else {
                    input[0] = (gi & 255) / 255.0F;
                    go = JavaCompat.NumberIntValue(gf.Eval(input)[0] * 255);
                    gMap[gi] = go;
                }
                if (bMap[bi] != default) {
                    bo = JavaCompat.UnboxObject<int>(bMap[bi]);
                } else {
                    input[0] = (bi & 255) / 255.0F;
                    bo = JavaCompat.NumberIntValue(bf.Eval(input)[0] * 255);
                    bMap[bi] = bo;
                }
                DrawingHelpers.SetRgb(
                    bim,
                    x,
                    y,
                    (((rgb & -16777216) | (ro << 16)) | (go << 8)) | bo
                );
            }
        }
        return bim;
    }

    public override void ShadingFill(COSName shadingName) {
        if (!IsContentRendered) {
            return;
        }
        var shading = Resources.GetShading(shadingName);
        if (shading == null) {
            LOG.LogError(
                "shading {ShadingName} does not exist in resources dictionary",
                shadingName
            );
            return;
        }
        var graphicsState = GraphicsState;
        var ctm = graphicsState.CurrentTransformationMatrix;
        this.graphics.Composite = graphicsState.NonStrokingJavaComposite;
        var savedClip = this.graphics.Clip;
        this.graphics.Clip = (object)null;
        this.lastClips = default;
        try {
            var bbox = shading.BBox;
            Area area;
            var currentClippingPath = graphicsState.GetCurrentClippingPath();
            if (bbox != null) {
                area = PathHelpers.CreateArea(bbox.Transform(ctm));
                area.Intersect(currentClippingPath);
            } else {
                var bounds = shading.GetBounds(DrawingHelpers.Identity(), ctm);
                if (bounds != default) {
                    DrawingHelpers.AddPoint(
                        ref bounds,
                        new Point2D(Math.Floor(bounds.Left - 1), Math.Floor(bounds.Top - 1))
                    );
                    DrawingHelpers.AddPoint(
                        ref bounds,
                        new Point2D(Math.Ceiling(bounds.Right + 1), Math.Ceiling(bounds.Bottom + 1))
                    );
                    area = PathHelpers.CreateArea(bounds);
                    area.Intersect(currentClippingPath);
                } else {
                    area = currentClippingPath;
                }
            }
            if (!area.IsEmpty) {
                var paint = shading.ToPaint(ctm);
                paint = ApplySoftMaskToPaint(paint, graphicsState.SoftMask);
                this.graphics.Paint = paint;
                this.graphics.Fill(area);
            }
        } finally {
            this.graphics.Clip = savedClip;
        }
    }

    public override void ShowAnnotation(PDAnnotation annotation) {
        this.lastClips = default;
        if (ShouldSkipAnnotation(annotation)) {
            return;
        }
        var appearance = annotation.Appearance;
        if (appearance == null || appearance.NormalAppearance == null) {
            MakeAppearance(annotation, this.renderer.Document);
        }
        if (annotation.IsNoRotate && CurrentPage.Rotation != 0) {
            appearance = annotation.Appearance;
            if (appearance != null) {
                var appearanceEntry = appearance.NormalAppearance;
                if (appearanceEntry != null
                    && appearanceEntry.IsStream
                    && HasTransparency(appearanceEntry.AppearanceStream)
                ) {
                    MakeAppearance(annotation, null);
                }
            }
            var rect = annotation.Rectangle;
            var savedTransform = this.graphics.Transform;
            try {
                this.graphics.Rotate(
                    JavaCompat.ToRadians(CurrentPage.Rotation),
                    rect.LowerLeftX,
                    rect.UpperRightY
                );
                base.ShowAnnotation(annotation);
            } finally {
                this.graphics.Transform = savedTransform;
                annotation.Appearance = appearance;
            }
        } else {
            base.ShowAnnotation(annotation);
        }
    }

    // An annotation of 80 bytes can get an appearance of megabytes, and a page can have thousands.
    void MakeAppearance(PDAnnotation annotation, PDDocument document) {
        var allowed = PdfCartonSettings.AllowedDecodedBytes(0);
        if (this.madeAppearanceBytes > allowed) {
            LOG.LogWarning(
                "Appearances made for the annotations of the page take more than {Allowed} bytes; no more are made",
                allowed
            );
            return;
        }
        annotation.ConstructAppearances(document);
        var made = annotation.GetNormalAppearanceStream();
        if (made != null) {
            this.madeAppearanceBytes += made.COSObject.GetInt(COSName.Length, 0);
        }
    }

    bool ShouldSkipAnnotation(PDAnnotation annotation) {
        if (this.destination == RenderDestination.Print && !annotation.IsPrinted) {
            return true;
        }
        if ((this.destination == RenderDestination.View
                || this.destination == RenderDestination.Export
            ) && annotation.IsNoView
        ) {
            return true;
        }
        if (annotation.IsHidden) {
            return true;
        }
        if (annotation.IsInvisible && annotation is PDAnnotationUnknown) {
            return true;
        }
        return IsHiddenOCG(annotation.OptionalContent);
    }

    // Each form is searched once: they can share others, many levels deep.
    bool HasTransparency(PDFormXObject form, HashSet<COSBase> searched = null) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (form == null) {
            return false;
        }
        searched ??= new HashSet<COSBase>();
        if (!searched.Add(form.COSObject)) {
            return false;
        }
        var resources = form.Resources;
        if (resources == null) {
            return false;
        }
        foreach (var name in resources.XObjectNames) {
            var xObject = resources.GetXObject(name);
            if (xObject is PDTransparencyGroup) {
                return true;
            }
            if (xObject is PDFormXObject && HasTransparency((PDFormXObject)xObject, searched)) {
                return true;
            }
        }
        return false;
    }

    public override void ShowForm(PDFormXObject form) {
        if (IsHiddenOCG(form.OptionalContent)) {
            return;
        }
        if (IsContentRendered) {
            var savedLinePath = this.linePath;
            this.linePath = PathHelpers.CreatePath();
            try {
                base.ShowForm(form);
            } finally {
                this.linePath = savedLinePath;
            }
        }
    }

    public override void ShowTransparencyGroup(PDTransparencyGroup form) {
        ShowTransparencyGroupOnGraphics(form, this.graphics);
    }

    protected internal virtual void ShowTransparencyGroupOnGraphics(
        PDTransparencyGroup form,
        Graphics2D graphics
    ) {
        if (IsHiddenOCG(form.OptionalContent)) {
            return;
        }
        if (!IsContentRendered) {
            return;
        }
        var graphicsState = GraphicsState;
        var group = new TransparencyGroup(
            form,
            false,
            graphicsState.CurrentTransformationMatrix,
            (PDColor)null,
            this
        );
        var image = group.Image;
        if (image == null) {
            return;
        }
        // Drawing a large one takes seconds.
        PageBudget.Check();
        graphics.Composite = graphicsState.NonStrokingJavaComposite;
        SetClip();
        var savedTransform = graphics.Transform;
        try {
            var transform = this.xform;
            DrawingHelpers.ScaleInPlace(
                ref transform,
                1.0D / this.xformScalingFactorX,
                1.0D / this.xformScalingFactorY
            );
            graphics.Transform = transform;
            var bbox = group.BBox;
            var x = bbox.LowerLeftX - this.pageSize.LowerLeftX;
            var y = this.pageSize.UpperRightY - bbox.UpperRightY;
            if (this.flipTG) {
                graphics.Translate(0, DrawingHelpers.GetImageHeight(image));
                graphics.Scale(1, -1);
            } else {
                graphics.Translate(x * this.xformScalingFactorX, y * this.xformScalingFactorY);
            }
            var softMask = graphicsState.SoftMask;
            if (softMask != null) {
                IPaint awtPaint = new TexturePaint(
                    image,
                    DrawingHelpers.Rectangle(
                        (float)0,
                        (float)0,
                        (float)DrawingHelpers.GetImageWidth(image),
                        (float)DrawingHelpers.GetImageHeight(image)
                    )
                );
                awtPaint = ApplySoftMaskToPaint(awtPaint, softMask);
                graphics.Paint = awtPaint;
                graphics.Fill(
                    DrawingHelpers.Rectangle(
                        (float)0,
                        (float)0,
                        bbox.Width * this.xformScalingFactorX,
                        bbox.Height * this.xformScalingFactorY
                    )
                );
            } else {
                try {
                    graphics.DrawImage(image, default, (object)null);
                } catch (SystemException ie) when (ExceptionFilters.CanHandle(ie)) {
                    LOG.LogError(
                        ie,
                        "Exception drawing image, see JDK-6689349, try rendering into a BufferedImage instead"
                    );
                }
            }
        } finally {
            // The soft mask can fail, and the page goes on.
            graphics.Transform = savedTransform;
        }
    }

    internal sealed class TransparencyGroup {
        internal readonly Bitmap image = null;

        internal readonly PDRectangle bbox = null;

        internal readonly int minX = default;

        internal readonly int minY = default;

        internal readonly int maxX = default;

        internal readonly int maxY = default;

        internal readonly int width = default;

        internal readonly int height = default;

        internal TransparencyGroup(
            PDTransparencyGroup form,
            bool isSoftMask,
            Matrix ctm,
            PDColor backdropColor,
            PageDrawer outer
        ) {
            this.outer = outer;

            var savedGraphics = this.outer.graphics;
            var savedLastClips = this.outer.lastClips;
            var savedInitialClip = this.outer.initialClip;
            var transform = Matrix.Concatenate(ctm, form.Matrix);
            var formBBox = form.BBox;
            if (formBBox == null) {
                LOG.LogWarning("transparency group ignored because BBox is null");
                formBBox = new PDRectangle();
            }
            var transformedBox = formBBox.Transform(transform);
            var transformed = PathHelpers.CreateArea(transformedBox);
            transformed.Intersect(this.outer.GraphicsState.GetCurrentClippingPath());
            var clipRect = transformed.Bounds;
            if (clipRect.IsEmpty) {
                this.image = null;
                this.bbox = null;
                this.minX = 0;
                this.minY = 0;
                this.maxX = 0;
                this.maxY = 0;
                this.width = 0;
                this.height = 0;
                return;
            }
            this.bbox =
                new PDRectangle(clipRect.Left, clipRect.Top, clipRect.Width, clipRect.Height);
            var xformOriginal = this.outer.xform;
            var savedFlipTG = this.outer.flipTG;
            var pageSizeOriginal = this.outer.pageSize;
            var clipWindingRuleOriginal = this.outer.clipWindingRule;
            var linePathOriginal = this.outer.linePath;
            var openPixels = 0L;
            Graphics2D g = null;
            // A damaged color space or matrix leaves out the group, and the page goes on.
            try {
                this.outer.xform = DrawingHelpers.Scale(
                    this.outer.xformScalingFactorX,
                    this.outer.xformScalingFactorY
                );
                var bounds = DrawingHelpers.TransformedShapeBounds(this.outer.xform, clipRect);
                this.minX = JavaCompat.NumberIntValue(Math.Floor(bounds.Left));
                this.minY = JavaCompat.NumberIntValue(Math.Floor(bounds.Top));
                this.maxX = JavaCompat.NumberIntValue(Math.Floor(bounds.Right)) + 1;
                this.maxY = JavaCompat.NumberIntValue(Math.Floor(bounds.Bottom)) + 1;
                this.width = this.maxX - this.minX;
                this.height = this.maxY - this.minY;
                var pixels = (long)this.width * this.height;
                this.outer.OpenPixels(pixels);
                openPixels = pixels;
                var group = form.Group;
                if (IsGray(group.GetColorSpace(form.Resources))) {
                    this.image = Create2ByteGrayAlphaImage(this.width, this.height);
                } else {
                    this.image = DrawingHelpers.CreateBitmap(
                        this.width,
                        this.height,
                        DrawingHelpers.TYPE_INT_ARGB
                    );
                }
                var needsBackdrop = !isSoftMask
                    && !group.IsIsolated
                    && this.outer.HasBlendMode(form, new HashSet<COSBase>());
                Bitmap backdropImage = null;
                int backdropX = 0;
                int backdropY = 0;
                if (needsBackdrop) {
                    if (this.outer.transparencyGroupStack.Count == 0) {
                        backdropImage = this.outer.renderer.PageImage;
                        if (backdropImage == null) {
                            needsBackdrop = false;
                        } else {
                            backdropX = this.minX;
                            backdropY = DrawingHelpers.GetImageHeight(backdropImage) - this.maxY;
                        }
                    } else {
                        var parentGroup = JavaCompat.DequePeek(this.outer.transparencyGroupStack);
                        backdropImage = parentGroup.image;
                        backdropX = this.minX - parentGroup.minX;
                        backdropY = parentGroup.maxY - this.maxY;
                    }
                }
                g = DrawingHelpers.CreateGraphics(this.image);
                if (needsBackdrop) {
                    this.outer.backdropsDrawn++;
                    g.DrawImage(
                        backdropImage,
                        0,
                        0,
                        this.width,
                        this.height,
                        backdropX,
                        backdropY,
                        backdropX + this.width,
                        backdropY + this.height,
                        (object)null
                    );
                    g = new GroupGraphics(this.image, g);
                }
                if (isSoftMask && backdropColor != null) {
                    try {
                        g.Background = DrawingHelpers.ColorFromRgb(backdropColor.ToRGB());
                        g.ClearRect(0, 0, this.width, this.height);
                    } catch (IOException e) when (e is not PageLimitException) {
                        // As in SoftMask, which keeps its default too.
                        LOG.LogWarning(
                            e,
                            "Backdrop of a soft mask is left out: {Message}",
                            e.Message
                        );
                    }
                }
                g.Translate(0, DrawingHelpers.GetImageHeight(this.image));
                g.Scale(1, -1);
                this.outer.flipTG = false;
                g.ConcatTransform(this.outer.xform);
                this.outer.pageSize = new PDRectangle(
                    this.minX / this.outer.xformScalingFactorX,
                    this.minY / this.outer.xformScalingFactorY,
                    (float)((double)bounds.Width / this.outer.xformScalingFactorX),
                    (float)((double)bounds.Height / this.outer.xformScalingFactorY)
                );
                this.outer.clipWindingRule = -1;
                this.outer.linePath = PathHelpers.CreatePath();
                g.Translate(-clipRect.Left, -clipRect.Top);
                this.outer.graphics = g;
                this.outer.SetRenderingHints();
                if (isSoftMask) {
                    this.outer.ProcessSoftMask(form);
                } else {
                    JavaCompat.DequePush(this.outer.transparencyGroupStack, this);
                    // As in PDFBox, a group whose contents fail stays on the stack.
                    this.outer.ProcessTransparencyGroup(form);
                    if (this.outer.transparencyGroupStack.Count > 0) {
                        this.outer.transparencyGroupStack.Pop();
                    }
                }
                if (needsBackdrop) {
                    ((GroupGraphics)this.outer.graphics).RemoveBackdrop(
                        backdropImage,
                        backdropX,
                        backdropY
                    );
                }
            } finally {
                this.outer.flipTG = savedFlipTG;
                this.outer.lastClips = savedLastClips;
                g?.Dispose();
                this.outer.graphics = savedGraphics;
                this.outer.initialClip = savedInitialClip;
                this.outer.clipWindingRule = clipWindingRuleOriginal;
                this.outer.linePath = linePathOriginal;
                this.outer.pageSize = pageSizeOriginal;
                this.outer.xform = xformOriginal;
                this.outer.openGroupPixels -= openPixels;
            }
        }

        internal Bitmap Create2ByteGrayAlphaImage(int width, int height) {
            var bandOffsets = new int[] { 1, 0 };
            var bands = bandOffsets.Length;
            var CM_GRAY_ALPHA = DrawingHelpers.ComponentColorModel(
                DrawingHelpers.GetColorSpace(ColorSpace.CS_GRAY),
                true,
                false,
                Transparency.TRANSLUCENT,
                DrawingHelpers.DATA_BUFFER_TYPE_BYTE
            );
            DataBuffer buffer = new DataBufferByte(width * height * bands);
            var raster = DrawingHelpers.CreateInterleavedRaster(
                buffer,
                width,
                height,
                width * bands,
                bands,
                bandOffsets,
                new PixelPoint(0, 0)
            );
            return DrawingHelpers.CreateImage(
                CM_GRAY_ALPHA,
                raster,
                false,
                (JavaHashtable<object, object>)null
            );
        }

        internal bool IsGray(PDColorSpace colorSpace) {
            if (colorSpace is PDDeviceGray) {
                return true;
            }
            if (colorSpace is PDICCBased) {
                try {
                    return ((PDICCBased)colorSpace).AlternateColorSpace is PDDeviceGray;
                } catch (IOException ex) {
                    LOG.LogDebug(ex, "Couldn't get an alternate ColorSpace");
                    return false;
                }
            }
            return false;
        }

        internal Bitmap Image => this.image;

        internal PDRectangle BBox => this.bbox;

        internal SKRect Bounds {
            get {
                SKRect r;
                if (this.outer.flipTG) {
                    r = DrawingHelpers.Rectangle(this.minX, this.minY, this.width, this.height);
                } else {
                    r = DrawingHelpers.Rectangle(
                        this.minX - this.outer.pageSize.LowerLeftX * this.outer.xformScalingFactorX,
                        (this.outer.pageSize.LowerLeftY + this.outer.pageSize.Height)
                                * this.outer.xformScalingFactorY
                            - this.minY
                            - this.height,
                        this.width,
                        this.height
                    );
                }
                var adjustedTransform = this.outer.xform;
                DrawingHelpers.ScaleInPlace(
                    ref adjustedTransform,
                    1.0D / this.outer.xformScalingFactorX,
                    1.0D / this.outer.xformScalingFactorY
                );
                return DrawingHelpers.TransformedShapeBounds(adjustedTransform, r);
            }
        }

        readonly PageDrawer outer;
    }

    bool HasBlendMode(PDTransparencyGroup group, ISet<COSBase> groupsDone) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var groupCOSStream = group.COSObject;
        if (JavaCompat.CollectionContains(groupsDone, groupCOSStream)) {
            return false;
        }
        groupsDone.Add(groupCOSStream);
        var val = JavaCompat.MapGetNullable(this.blendModeMap, groupCOSStream);
        if (val != null) {
            return JavaCompat.UnboxObject<bool>(val);
        }
        var resources = group.Resources;
        if (resources == null) {
            this.blendModeMap[groupCOSStream] = false;
            return false;
        }
        foreach (var name in resources.ExtGStateNames) {
            var extGState = resources.GetExtGState(name);
            if (extGState == null) {
                continue;
            }
            var blendMode = extGState.BlendMode;
            if (blendMode != BlendMode.Normal) {
                this.blendModeMap[groupCOSStream] = true;
                return true;
            }
        }
        foreach (var name in resources.XObjectNames) {
            PDXObject xObject;
            try {
                xObject = resources.GetXObject(name);
            } catch (IOException) {
                continue;
            }
            if (xObject is PDTransparencyGroup && HasBlendMode((PDTransparencyGroup)xObject, groupsDone)) {
                this.blendModeMap[groupCOSStream] = true;
                return true;
            }
        }
        this.blendModeMap[groupCOSStream] = false;
        return false;
    }

    public override void BeginMarkedContentSequence(COSName tag, COSDictionary properties) {
        if (this.nestedHiddenOCGCount > 0) {
            this.nestedHiddenOCGCount++;
            return;
        }
        if (properties == null) {
            return;
        }
        if (IsHiddenOCG(PDPropertyList.Create(properties))) {
            this.nestedHiddenOCGCount = 1;
        }
    }

    public override void EndMarkedContentSequence() {
        if (this.nestedHiddenOCGCount > 0) {
            this.nestedHiddenOCGCount--;
        }
    }

    bool IsContentRendered => this.nestedHiddenOCGCount <= 0;

    bool IsHiddenOCG(PDPropertyList propertyList) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        PageBudget.Check();
        if (propertyList is PDOptionalContentGroup) {
            var group = (PDOptionalContentGroup)propertyList;
            var printState = group.GetRenderState(this.destination);
            if (printState == null) {
                if (!Renderer.IsGroupEnabled(group)) {
                    return true;
                }
            } else {
                if (PDOptionalContentGroup.RenderState.Off == printState) {
                    return true;
                }
            }
        } else {
            if (propertyList is PDOptionalContentMembershipDictionary) {
                return IsHiddenOCMD((PDOptionalContentMembershipDictionary)propertyList);
            }
        }
        return false;
    }

    bool IsHiddenOCMD(PDOptionalContentMembershipDictionary ocmd) {
        var veArray = ocmd.COSObject.GetCOSArray(COSName.Ve);
        if (veArray != null && veArray.Count > 0) {
            return IsHiddenVisibilityExpression(veArray);
        }
        var oCGs = ocmd.OCGs;
        if (oCGs.Count == 0) {
            return false;
        }
        IList<bool> visibles = new List<bool>(oCGs.Count);
        JavaCompat.ForEach(oCGs, (prop) => JavaCompat.Add(visibles, !IsHiddenOCG(prop)));
        var visibilityPolicy = ocmd.VisibilityPolicy;
        if (COSName.AnyOff.Equals(visibilityPolicy)) {
            return JavaCompat.AllValues(JavaCompat.Stream(visibles), (v) => v);
        }
        if (COSName.AllOn.Equals(visibilityPolicy)) {
            return JavaCompat.Any(JavaCompat.Stream(visibles), (v) => !v);
        }
        if (COSName.AllOff.Equals(visibilityPolicy)) {
            return JavaCompat.Any(JavaCompat.Stream(visibles), (v) => v);
        }
        return JavaCompat.NoValues(JavaCompat.Stream(visibles), (v) => v);
    }

    bool IsHiddenVisibilityExpression(COSArray veArray) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        PageBudget.Check();
        if (veArray.Count == 0) {
            return false;
        }
        var op = veArray.GetName(0);
        if (op == null) {
            return false;
        }
        switch (op) {
            case "And":
                return IsHiddenAndVisibilityExpression(veArray);
            case "Or":
                return IsHiddenOrVisibilityExpression(veArray);
            case "Not":
                return IsHiddenNotVisibilityExpression(veArray);
            default:
                return false;
        }
    }

    bool IsHiddenAndVisibilityExpression(COSArray veArray) {
        for (int i = 1; i < veArray.Count; ++i) {
            var @base = veArray.GetObject(i);
            if (@base is COSArray) {
                var isHidden = IsHiddenVisibilityExpression((COSArray)@base);
                if (isHidden) {
                    return true;
                }
            } else {
                if (@base is COSDictionary) {
                    var prop = PDPropertyList.Create((COSDictionary)@base);
                    var isHidden = IsHiddenOCG(prop);
                    if (isHidden) {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    bool IsHiddenOrVisibilityExpression(COSArray veArray) {
        for (int i = 1; i < veArray.Count; ++i) {
            var @base = veArray.GetObject(i);
            if (@base is COSArray) {
                var isHidden = IsHiddenVisibilityExpression((COSArray)@base);
                if (!isHidden) {
                    return false;
                }
            } else {
                if (@base is COSDictionary) {
                    var prop = PDPropertyList.Create((COSDictionary)@base);
                    var isHidden = IsHiddenOCG(prop);
                    if (!isHidden) {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    bool IsHiddenNotVisibilityExpression(COSArray veArray) {
        if (veArray.Count != 2) {
            return false;
        }
        var @base = veArray.GetObject(1);
        if (@base is COSArray) {
            return !IsHiddenVisibilityExpression((COSArray)@base);
        } else {
            if (@base is COSDictionary) {
                var prop = PDPropertyList.Create((COSDictionary)@base);
                return !IsHiddenOCG(prop);
            }
        }
        return false;
    }

    LookupTable GetInvLookupTable() {
        if (this.invTable == null) {
            var inv = new byte[256];
            for (int i = 0; i < inv.Length; i++) {
                inv[i] = (byte)(255 - i);
            }
            this.invTable = new LookupTable(0, inv);
        }
        return this.invTable;
    }

    static PageDrawer() {
        LOG = PdfCartonLogger.For(typeof(PageDrawer));
        OS_NAME = JavaCompat.GetProperty("os.name").ToLowerInvariant();
        IS_WINDOWS = OS_NAME.StartsWith("windows", StringComparison.Ordinal);
        IS_LINUX = OS_NAME.StartsWith("linux", StringComparison.Ordinal);
    }
}
