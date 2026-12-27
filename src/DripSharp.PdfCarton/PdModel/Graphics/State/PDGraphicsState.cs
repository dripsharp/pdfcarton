// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/PDGraphicsState.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Blend;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Util;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public class PDGraphicsState {
    bool isClippingPathDirty = default;

    IList<Path2D> clippingPaths = new List<Path2D>(1);

    Area clippingPathCache = null;

    Matrix currentTransformationMatrix = new Matrix();

    PDColor strokingColor = PDDeviceGray.Instance.InitialColor;

    PDColor nonStrokingColor = PDDeviceGray.Instance.InitialColor;

    PDColorSpace strokingColorSpace = PDDeviceGray.Instance;

    PDColorSpace nonStrokingColorSpace = PDDeviceGray.Instance;

    PDTextState textState = new PDTextState();

    float lineWidth = 1;

    int lineCap = BasicStroke.CAP_BUTT;

    int lineJoin = BasicStroke.JOIN_MITER;

    float miterLimit = 10;

    PDLineDashPattern lineDashPattern = new PDLineDashPattern();

    RenderingIntent renderingIntent = RenderingIntent.RelativeColorimetric;

    bool strokeAdjustment = false;

    BlendMode blendMode = BlendMode.Normal;

    PDSoftMask softMask = null;

    double alphaConstant = 1.0D;

    double nonStrokingAlphaConstant = 1.0D;

    bool alphaSource = false;

    Matrix textMatrix = null;

    Matrix textLineMatrix = null;

    bool overprint = false;

    bool nonStrokingOverprint = false;

    int overprintMode = 0;

    COSBase transfer = null;

    double flatness = 1.0D;

    double smoothness = 0;

    public PDGraphicsState(PDRectangle page) {
        this.clippingPaths.Add(PathHelpers.CreateDoublePath(page.ToGeneralPath()));
    }

    public virtual Matrix CurrentTransformationMatrix {
        get => this.currentTransformationMatrix;
        set => this.currentTransformationMatrix = value;
    }

    public virtual float LineWidth {
        get => this.lineWidth;
        set => this.lineWidth = value;
    }

    public virtual int LineCap {
        get => this.lineCap;
        set => this.lineCap = value;
    }

    public virtual int LineJoin {
        get => this.lineJoin;
        set => this.lineJoin = value;
    }

    public virtual float MiterLimit {
        get => this.miterLimit;
        set => this.miterLimit = value;
    }

    public virtual bool IsStrokeAdjustment {
        get => this.strokeAdjustment;
        set => this.strokeAdjustment = value;
    }

    public virtual double AlphaConstant {
        get => this.alphaConstant;
        set => this.alphaConstant = value;
    }

    public virtual double NonStrokeAlphaConstant {
        get => this.nonStrokingAlphaConstant;
        set => this.nonStrokingAlphaConstant = value;
    }

    public virtual bool IsAlphaSource {
        get => this.alphaSource;
        set => this.alphaSource = value;
    }

    public virtual PDSoftMask SoftMask {
        get => this.softMask;
        set => this.softMask = value;
    }

    public virtual BlendMode BlendMode {
        get => this.blendMode;
        set {
            if (value == null) {
                throw new ArgumentException("blendMode parameter cannot be null");
            }
            this.blendMode = value;
        }
    }

    public virtual bool IsOverprint {
        get => this.overprint;
        set => this.overprint = value;
    }

    public virtual bool IsNonStrokingOverprint {
        get => this.nonStrokingOverprint;
        set => this.nonStrokingOverprint = value;
    }

    public virtual int OverprintMode {
        get => this.overprintMode;
        set => this.overprintMode = value;
    }

    public virtual double Flatness {
        get => this.flatness;
        set => this.flatness = value;
    }

    public virtual double Smoothness {
        get => this.smoothness;
        set => this.smoothness = value;
    }

    public virtual PDTextState TextState {
        get => this.textState;
        set => this.textState = value;
    }

    public virtual PDLineDashPattern LineDashPattern {
        get => this.lineDashPattern;
        set => this.lineDashPattern = value;
    }

    public virtual RenderingIntent RenderingIntent {
        get => this.renderingIntent;
        set => this.renderingIntent = value;
    }

    public virtual PDGraphicsState Clone() {
        try {
            var clone = (PDGraphicsState)MemberwiseClone();
            clone.textState = this.textState.Clone();
            clone.currentTransformationMatrix = this.currentTransformationMatrix.Clone();
            clone.strokingColor = this.strokingColor;
            clone.nonStrokingColor = this.nonStrokingColor;
            clone.lineDashPattern = this.lineDashPattern;
            clone.clippingPaths = this.clippingPaths;
            clone.clippingPathCache = this.clippingPathCache;
            clone.isClippingPathDirty = false;
            clone.textLineMatrix =
                this.textLineMatrix == null ? (Matrix)null : this.textLineMatrix.Clone();
            clone.textMatrix = this.textMatrix == null ? (Matrix)null : this.textMatrix.Clone();
            return clone;
        } catch (NotSupportedException e) {
            throw new Exception(null, e);
        }
    }

    public virtual PDColor StrokingColor {
        get => this.strokingColor;
        set => this.strokingColor = value;
    }

    public virtual PDColor NonStrokingColor {
        get => this.nonStrokingColor;
        set => this.nonStrokingColor = value;
    }

    public virtual PDColorSpace StrokingColorSpace {
        get => this.strokingColorSpace;
        set => this.strokingColorSpace = value;
    }

    public virtual PDColorSpace NonStrokingColorSpace {
        get => this.nonStrokingColorSpace;
        set => this.nonStrokingColorSpace = value;
    }

    public virtual void IntersectClippingPath(Path2D path) {
        IntersectClippingPath(PathHelpers.CreateDoublePath(path), true);
    }

    void IntersectClippingPath(Path2D path, bool clonePath) {
        if (!this.isClippingPathDirty) {
            this.clippingPaths = new List<Path2D>(this.clippingPaths);
            this.isClippingPathDirty = true;
        }
        this.clippingPaths.Add(clonePath ? PathHelpers.ClonePath(path) : path);
        this.clippingPathCache = null;
    }

    public virtual void IntersectClippingPath(Area area) {
        IntersectClippingPath(PathHelpers.CreateDoublePath(area), false);
    }

    public virtual Area GetCurrentClippingPath() {
        if (this.clippingPaths.Count == 1) {
            if (this.clippingPathCache == null) {
                this.clippingPathCache = PathHelpers.CreateArea(this.clippingPaths[0]);
            }
            return this.clippingPathCache;
        }
        var boundingBox = DrawingHelpers.ShapeBounds(this.clippingPaths[0]);
        for (int i = 1; i < this.clippingPaths.Count; i++) {
            DrawingHelpers.IntersectRectangles(
                boundingBox,
                DrawingHelpers.ShapeBounds(this.clippingPaths[i]),
                ref boundingBox
            );
        }
        var clippingArea = PathHelpers.CreateArea(boundingBox);
        for (int i = 0; i < this.clippingPaths.Count; i++) {
            var nextArea = PathHelpers.CreateArea(this.clippingPaths[i]);
            clippingArea.Intersect(nextArea);
            nextArea.Reset();
        }
        this.clippingPathCache = clippingArea;
        this.clippingPaths = new List<Path2D>(1);
        this.clippingPaths.Add(PathHelpers.CreateDoublePath(clippingArea));
        return clippingArea;
    }

    public virtual IList<Path2D> CurrentClippingPaths => this.clippingPaths;

    public virtual IComposite StrokingJavaComposite =>
        BlendComposite.GetInstance(this.blendMode, (float)this.alphaConstant);

    public virtual IComposite NonStrokingJavaComposite =>
        BlendComposite.GetInstance(this.blendMode, (float)this.nonStrokingAlphaConstant);

    public virtual COSBase Transfer {
        get => this.transfer;
        set => this.transfer = value;
    }

    public virtual Matrix TextLineMatrix {
        get => this.textLineMatrix;
        set => this.textLineMatrix = value;
    }

    public virtual Matrix TextMatrix {
        get => this.textMatrix;
        set => this.textMatrix = value;
    }
}
