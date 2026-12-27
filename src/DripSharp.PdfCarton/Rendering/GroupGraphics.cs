// Mechanically translated from: org/apache/pdfbox/rendering/GroupGraphics.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Rendering;

class GroupGraphics : Graphics2D {
    readonly Bitmap groupImage = null;

    readonly Bitmap groupAlphaImage = null;

    readonly Graphics2D groupG2D = null;

    readonly Graphics2D alphaG2D = null;

    internal GroupGraphics(Bitmap groupImage, Graphics2D groupGraphics) {
        this.groupImage = groupImage;
        this.groupG2D = groupGraphics;
        this.groupAlphaImage = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(groupImage),
            DrawingHelpers.GetImageHeight(groupImage),
            DrawingHelpers.TYPE_INT_ARGB
        );
        this.alphaG2D = DrawingHelpers.CreateGraphics(this.groupAlphaImage);
    }

    GroupGraphics(
        Bitmap groupImage,
        Graphics2D groupGraphics,
        Bitmap groupAlphaImage,
        Graphics2D alphaGraphics
    ) {
        this.groupImage = groupImage;
        this.groupG2D = groupGraphics;
        this.groupAlphaImage = groupAlphaImage;
        this.alphaG2D = alphaGraphics;
    }

    public override void ClearRect(int x, int y, int width, int height) {
        this.groupG2D.ClearRect(x, y, width, height);
        this.alphaG2D.ClearRect(x, y, width, height);
    }

    public override void ClipRect(int x, int y, int width, int height) {
        this.groupG2D.ClipRect(x, y, width, height);
        this.alphaG2D.ClipRect(x, y, width, height);
    }

    public override void CopyArea(int x, int y, int width, int height, int dx, int dy) {
        this.groupG2D.CopyArea(x, y, width, height, dx, dy);
        this.alphaG2D.CopyArea(x, y, width, height, dx, dy);
    }

    public override Graphics2D Create() {
        var g = this.groupG2D.Create();
        var a = this.alphaG2D.Create();
        if (g is Graphics2D && a is Graphics2D) {
            return new GroupGraphics(this.groupImage, g, this.groupAlphaImage, a);
        }
        g.Dispose();
        a.Dispose();
        throw new NotSupportedException("Only Graphics2D supported by this method");
    }

    public override void Dispose() {
        this.groupG2D.Dispose();
        this.alphaG2D.Dispose();
    }

    public override void DrawArc(
        int x,
        int y,
        int width,
        int height,
        int startAngle,
        int arcAngle
    ) {
        this.groupG2D.DrawArc(x, y, width, height, startAngle, arcAngle);
        this.alphaG2D.DrawArc(x, y, width, height, startAngle, arcAngle);
    }

    public override bool DrawImage(Bitmap img, int x, int y, RgbColor bgcolor, object observer) {
        this.groupG2D.DrawImage(img, x, y, bgcolor, observer);
        return this.alphaG2D.DrawImage(img, x, y, bgcolor, observer);
    }

    public override bool DrawImage(Bitmap img, int x, int y, object observer) {
        this.groupG2D.DrawImage(img, x, y, observer);
        return this.alphaG2D.DrawImage(img, x, y, observer);
    }

    public override bool DrawImage(
        Bitmap img,
        int x,
        int y,
        int width,
        int height,
        RgbColor bgcolor,
        object observer
    ) {
        this.groupG2D.DrawImage(img, x, y, width, height, bgcolor, observer);
        return this.alphaG2D.DrawImage(img, x, y, width, height, bgcolor, observer);
    }

    public override bool DrawImage(
        Bitmap img,
        int x,
        int y,
        int width,
        int height,
        object observer
    ) {
        this.groupG2D.DrawImage(img, x, y, width, height, observer);
        return this.alphaG2D.DrawImage(img, x, y, width, height, observer);
    }

    public override bool DrawImage(
        Bitmap img,
        int dx1,
        int dy1,
        int dx2,
        int dy2,
        int sx1,
        int sy1,
        int sx2,
        int sy2,
        RgbColor bgcolor,
        object observer
    ) {
        this.groupG2D.DrawImage(img, dx1, dy1, dx2, dy2, sx1, sy1, sx2, sy2, bgcolor, observer);
        return this.alphaG2D.DrawImage(
            img,
            dx1,
            dy1,
            dx2,
            dy2,
            sx1,
            sy1,
            sx2,
            sy2,
            bgcolor,
            observer
        );
    }

    public override bool DrawImage(
        Bitmap img,
        int dx1,
        int dy1,
        int dx2,
        int dy2,
        int sx1,
        int sy1,
        int sx2,
        int sy2,
        object observer
    ) {
        this.groupG2D.DrawImage(img, dx1, dy1, dx2, dy2, sx1, sy1, sx2, sy2, observer);
        return this.alphaG2D.DrawImage(img, dx1, dy1, dx2, dy2, sx1, sy1, sx2, sy2, observer);
    }

    public override void DrawLine(int x1, int y1, int x2, int y2) {
        this.groupG2D.DrawLine(x1, y1, x2, y2);
        this.alphaG2D.DrawLine(x1, y1, x2, y2);
    }

    public override void DrawOval(int x, int y, int width, int height) {
        this.groupG2D.DrawOval(x, y, width, height);
        this.alphaG2D.DrawOval(x, y, width, height);
    }

    public override void DrawPolygon(int[] xPoints, int[] yPoints, int nPoints) {
        this.groupG2D.DrawPolygon(xPoints, yPoints, nPoints);
        this.alphaG2D.DrawPolygon(xPoints, yPoints, nPoints);
    }

    public override void DrawPolyline(int[] xPoints, int[] yPoints, int nPoints) {
        this.groupG2D.DrawPolyline(xPoints, yPoints, nPoints);
        this.alphaG2D.DrawPolyline(xPoints, yPoints, nPoints);
    }

    public override void DrawRoundRect(
        int x,
        int y,
        int width,
        int height,
        int arcWidth,
        int arcHeight
    ) {
        this.groupG2D.DrawRoundRect(x, y, width, height, arcWidth, arcHeight);
        this.alphaG2D.DrawRoundRect(x, y, width, height, arcWidth, arcHeight);
    }

    public override void DrawString(string str, int x, int y) {
        this.groupG2D.DrawString(str, x, y);
        this.alphaG2D.DrawString(str, x, y);
    }

    public override void FillArc(
        int x,
        int y,
        int width,
        int height,
        int startAngle,
        int arcAngle
    ) {
        this.groupG2D.FillArc(x, y, width, height, startAngle, arcAngle);
        this.alphaG2D.FillArc(x, y, width, height, startAngle, arcAngle);
    }

    public override void FillOval(int x, int y, int width, int height) {
        this.groupG2D.FillOval(x, y, width, height);
        this.alphaG2D.FillOval(x, y, width, height);
    }

    public override void FillPolygon(int[] xPoints, int[] yPoints, int nPoints) {
        this.groupG2D.FillPolygon(xPoints, yPoints, nPoints);
        this.alphaG2D.FillPolygon(xPoints, yPoints, nPoints);
    }

    public override void FillRect(int x, int y, int width, int height) {
        this.groupG2D.FillRect(x, y, width, height);
        this.alphaG2D.FillRect(x, y, width, height);
    }

    public override void FillRoundRect(
        int x,
        int y,
        int width,
        int height,
        int arcWidth,
        int arcHeight
    ) {
        this.groupG2D.FillRoundRect(x, y, width, height, arcWidth, arcHeight);
        this.alphaG2D.FillRoundRect(x, y, width, height, arcWidth, arcHeight);
    }

    public override object Clip {
        get => this.groupG2D.Clip;
        set {
            this.groupG2D.Clip = value;
            this.alphaG2D.Clip = value;
        }
    }

    public override SKRectI ClipBounds => this.groupG2D.ClipBounds;

    public override RgbColor Color {
        get => this.groupG2D.Color;
        set {
            this.groupG2D.Color = value;
            this.alphaG2D.Color = value;
        }
    }

    public override void SetClip(int x, int y, int width, int height) {
        this.groupG2D.SetClip(x, y, width, height);
        this.alphaG2D.SetClip(x, y, width, height);
    }

    public override void SetPaintMode() {
        this.groupG2D.SetPaintMode();
        this.alphaG2D.SetPaintMode();
    }

    public override void SetXORMode(RgbColor c1) {
        this.groupG2D.SetXorMode(c1);
        this.alphaG2D.SetXorMode(c1);
    }

    public override void Translate(int x, int y) {
        this.groupG2D.Translate(x, y);
        this.alphaG2D.Translate(x, y);
    }

    public override void AddRenderingHints(IDictionary<object, object> hints) {
        this.groupG2D.AddRenderingHints(JavaCompat.CastDictionary<object, object>(hints));
        this.alphaG2D.AddRenderingHints(JavaCompat.CastDictionary<object, object>(hints));
    }

    public override void IntersectClip(object s) {
        this.groupG2D.IntersectClip(s);
        this.alphaG2D.IntersectClip(s);
    }

    public override void Draw(object s) {
        this.groupG2D.Draw(s);
        this.alphaG2D.Draw(s);
    }

    public override bool DrawImage(Bitmap img, SKMatrix xform, object obs) {
        this.groupG2D.DrawImage(img, xform, obs);
        return this.alphaG2D.DrawImage(img, xform, obs);
    }

    public override void DrawRenderableImage(Bitmap img, SKMatrix xform) {
        this.groupG2D.DrawRenderableImage(img, xform);
        this.alphaG2D.DrawRenderableImage(img, xform);
    }

    public override void DrawRenderedImage(Bitmap img, SKMatrix xform) {
        this.groupG2D.DrawRenderedImage(img, xform);
        this.alphaG2D.DrawRenderedImage(img, xform);
    }

    public override void DrawString(string str, float x, float y) {
        this.groupG2D.DrawString(str, x, y);
        this.alphaG2D.DrawString(str, x, y);
    }

    public override void Fill(object s) {
        this.groupG2D.Fill(s);
        this.alphaG2D.Fill(s);
    }

    public override RgbColor Background {
        get => this.groupG2D.Background;
        set {
            this.groupG2D.Background = value;
            this.alphaG2D.Background = value;
        }
    }

    internal override GraphicsConfiguration DeviceConfiguration =>
        this.groupG2D.DeviceConfiguration;

    public override IPaint Paint {
        get => this.groupG2D.Paint;
        set {
            this.groupG2D.Paint = value;
            this.alphaG2D.Paint = value;
        }
    }

    public override object GetRenderingHint(object hintKey) {
        return this.groupG2D.GetRenderingHint(hintKey);
    }

    public override RenderingHints RenderingHints => this.groupG2D.RenderingHints;

    public override IStroke Stroke {
        get => this.groupG2D.Stroke;
        set {
            this.groupG2D.Stroke = value;
            this.alphaG2D.Stroke = value;
        }
    }

    public override SKMatrix Transform {
        get => this.groupG2D.Transform;
        set {
            this.groupG2D.Transform = value;
            this.alphaG2D.Transform = value;
        }
    }

    public override bool Hit(SKRectI rect, object s, bool onStroke) {
        return this.groupG2D.Hit(rect, s, onStroke);
    }

    public override void Rotate(double theta) {
        this.groupG2D.Rotate(theta);
        this.alphaG2D.Rotate(theta);
    }

    public override void Rotate(double theta, double x, double y) {
        this.groupG2D.Rotate(theta, x, y);
        this.alphaG2D.Rotate(theta, x, y);
    }

    public override void Scale(double sx, double sy) {
        this.groupG2D.Scale(sx, sy);
        this.alphaG2D.Scale(sx, sy);
    }

    public override IComposite Composite {
        set {
            this.groupG2D.Composite = value;
            this.alphaG2D.Composite = value;
        }
    }

    public override void SetRenderingHint(object hintKey, object hintValue) {
        this.groupG2D.SetRenderingHint(hintKey, hintValue);
        this.alphaG2D.SetRenderingHint(hintKey, hintValue);
    }

    public override void SetRenderingHints(IDictionary<object, object> hints) {
        this.groupG2D.SetRenderingHints(JavaCompat.CastDictionary<object, object>(hints));
        this.alphaG2D.SetRenderingHints(JavaCompat.CastDictionary<object, object>(hints));
    }

    public override void Shear(double shx, double shy) {
        this.groupG2D.Shear(shx, shy);
        this.alphaG2D.Shear(shx, shy);
    }

    public override void ConcatTransform(SKMatrix tx) {
        this.groupG2D.ConcatTransform(tx);
        this.alphaG2D.ConcatTransform(tx);
    }

    public override void Translate(double tx, double ty) {
        this.groupG2D.Translate(tx, ty);
        this.alphaG2D.Translate(tx, ty);
    }

    internal virtual void RemoveBackdrop(Bitmap backdrop, int offsetX, int offsetY) {
        var groupWidth = DrawingHelpers.GetImageWidth(this.groupImage);
        var groupHeight = DrawingHelpers.GetImageHeight(this.groupImage);
        var backdropWidth = DrawingHelpers.GetImageWidth(backdrop);
        var backdropHeight = DrawingHelpers.GetImageHeight(backdrop);
        var groupType = DrawingHelpers.GetImageType(this.groupImage);
        var groupAlphaType = DrawingHelpers.GetImageType(this.groupAlphaImage);
        var backdropType = DrawingHelpers.GetImageType(backdrop);
        var groupDataBuffer = DrawingHelpers.GetRaster(this.groupImage).DataBuffer;
        var groupAlphaDataBuffer = DrawingHelpers.GetRaster(this.groupAlphaImage).DataBuffer;
        var backdropDataBuffer = DrawingHelpers.GetRaster(backdrop).DataBuffer;
        if (groupType == DrawingHelpers.TYPE_INT_ARGB
            && groupAlphaType == DrawingHelpers.TYPE_INT_ARGB
            && (backdropType == DrawingHelpers.TYPE_INT_ARGB
                || backdropType == DrawingHelpers.TYPE_INT_RGB
            )
            && groupDataBuffer is DataBufferInt
            && groupAlphaDataBuffer is DataBufferInt
            && backdropDataBuffer is DataBufferInt
        ) {
            var groupData = ((DataBufferInt)groupDataBuffer).Data;
            var groupAlphaData = ((DataBufferInt)groupAlphaDataBuffer).Data;
            var backdropData = ((DataBufferInt)backdropDataBuffer).Data;
            var backdropHasAlpha = backdropType == DrawingHelpers.TYPE_INT_ARGB;
            for (int y = 0; y < groupHeight; y++) {
                for (int x = 0; x < groupWidth; x++) {
                    var index = x + y * groupWidth;
                    var alphagn = (groupAlphaData[index] >> 24) & 255;
                    if (alphagn == 0) {
                        groupData[index] = 0;
                        continue;
                    }
                    var backdropX = x + offsetX;
                    var backdropY = y + offsetY;
                    int backdropRGB;
                    float alpha0;
                    if (backdropX >= 0
                        && backdropX < backdropWidth
                        && backdropY >= 0
                        && backdropY < backdropHeight
                    ) {
                        backdropRGB = backdropData[backdropX + backdropY * backdropWidth];
                        alpha0 = backdropHasAlpha ? (backdropRGB >> 24) & 255 : 255;
                    } else {
                        backdropRGB = 0;
                        alpha0 = 0;
                    }
                    var alphaFactor = alpha0 / alphagn - alpha0 / 255.0F;
                    var groupRGB = groupData[index];
                    var r = BackdropRemoval(groupRGB, backdropRGB, 16, alphaFactor);
                    var g = BackdropRemoval(groupRGB, backdropRGB, 8, alphaFactor);
                    var b = BackdropRemoval(groupRGB, backdropRGB, 0, alphaFactor);
                    groupData[index] = (((alphagn << 24) | (r << 16)) | (g << 8)) | b;
                }
            }
        } else {
            for (int y = 0; y < groupHeight; y++) {
                for (int x = 0; x < groupWidth; x++) {
                    var alphagn = (DrawingHelpers.GetRgb(this.groupAlphaImage, x, y) >> 24) & 255;
                    if (alphagn == 0) {
                        DrawingHelpers.SetRgb(this.groupImage, x, y, 0);
                        continue;
                    }
                    var backdropX = x + offsetX;
                    var backdropY = y + offsetY;
                    int backdropRGB;
                    float alpha0;
                    if (backdropX >= 0
                        && backdropX < backdropWidth
                        && backdropY >= 0
                        && backdropY < backdropHeight
                    ) {
                        backdropRGB = DrawingHelpers.GetRgb(backdrop, backdropX, backdropY);
                        alpha0 = (backdropRGB >> 24) & 255;
                    } else {
                        backdropRGB = 0;
                        alpha0 = 0;
                    }
                    var groupRGB = DrawingHelpers.GetRgb(this.groupImage, x, y);
                    var alphaFactor = alpha0 / alphagn - alpha0 / 255.0F;
                    var r = BackdropRemoval(groupRGB, backdropRGB, 16, alphaFactor);
                    var g = BackdropRemoval(groupRGB, backdropRGB, 8, alphaFactor);
                    var b = BackdropRemoval(groupRGB, backdropRGB, 0, alphaFactor);
                    DrawingHelpers.SetRgb(
                        this.groupImage,
                        x,
                        y,
                        (((alphagn << 24) | (r << 16)) | (g << 8)) | b
                    );
                }
            }
        }
    }

    int BackdropRemoval(int groupRGB, int backdropRGB, int shift, float alphaFactor) {
        float cn = (groupRGB >> shift) & 255;
        float c0 = (backdropRGB >> shift) & 255;
        var c = JavaCompat.MathRoundFloat(cn + (cn - c0) * alphaFactor);
        return c < 0 ? 0 : (c > 255 ? 255 : c);
    }
}
