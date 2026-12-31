// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/CloudyBorder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

class CloudyBorder {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(CloudyBorder));

    // The smallest curls around an A0 page are 14,000, and normal ones around the largest
    // page of PDF 1.7 (200 inches) are 8,000. A few numbers can ask for billions.
    const int MaxCurls = 20_000;

    static readonly double ANGLE_180_DEG = Math.PI;

    static readonly double ANGLE_90_DEG = Math.PI / 2;

    static readonly double ANGLE_34_DEG = JavaCompat.ToRadians(34);

    static readonly double ANGLE_30_DEG = JavaCompat.ToRadians(30);

    static readonly double ANGLE_12_DEG = JavaCompat.ToRadians(12);

    readonly PDAppearanceContentStream output = null;

    readonly PDRectangle annotRect = null;

    readonly double intensity = default;

    readonly double lineWidth = default;

    PDRectangle rectWithDiff = null;

    bool outputStarted = false;

    double bboxMinX = default;

    double bboxMinY = default;

    double bboxMaxX = default;

    double bboxMaxY = default;

    internal CloudyBorder(
        PDAppearanceContentStream stream,
        double intensity,
        double lineWidth,
        PDRectangle rect
    ) {
        this.output = stream;
        this.intensity = intensity;
        this.lineWidth = lineWidth;
        this.annotRect = rect;
    }

    internal virtual void CreateCloudyRectangle(PDRectangle rd) {
        this.rectWithDiff = ApplyRectDiff(rd, (float)(this.lineWidth / 2));
        double left = this.rectWithDiff.LowerLeftX;
        double bottom = this.rectWithDiff.LowerLeftY;
        double right = this.rectWithDiff.UpperRightX;
        double top = this.rectWithDiff.UpperRightY;
        CloudyRectangleImpl(left, bottom, right, top, false);
        Finish();
    }

    internal virtual void CreateCloudyPolygon(float[][] path) {
        var n = path.Length;
        var polygon = new Point2D[n];
        for (int i = 0; i < n; i++) {
            var array = path[i];
            if (array.Length == 2) {
                polygon[i] = new Point2D(array[0], array[1]);
            } else {
                if (array.Length == 6) {
                    polygon[i] = new Point2D(array[4], array[5]);
                }
            }
        }
        CloudyPolygonImpl(polygon, false);
        Finish();
    }

    internal virtual void CreateCloudyEllipse(PDRectangle rd) {
        this.rectWithDiff = ApplyRectDiff(rd, 0);
        double left = this.rectWithDiff.LowerLeftX;
        double bottom = this.rectWithDiff.LowerLeftY;
        double right = this.rectWithDiff.UpperRightX;
        double top = this.rectWithDiff.UpperRightY;
        CloudyEllipseImpl(left, bottom, right, top);
        Finish();
    }

    internal virtual PDRectangle BBox => Rectangle;

    internal virtual PDRectangle Rectangle =>
        new PDRectangle(
            (float)this.bboxMinX,
            (float)this.bboxMinY,
            (float)(this.bboxMaxX - this.bboxMinX),
            (float)(this.bboxMaxY - this.bboxMinY)
        );

    internal virtual SKMatrix Matrix => PathHelpers.Translation(-this.bboxMinX, -this.bboxMinY);

    internal virtual PDRectangle RectDifference {
        get {
            if (this.annotRect == null) {
                var d = (float)this.lineWidth / 2;
                return new PDRectangle(d, d, (float)this.lineWidth, (float)this.lineWidth);
            }
            PDRectangle re = this.rectWithDiff != null ? this.rectWithDiff : this.annotRect;
            var left = re.LowerLeftX - (float)this.bboxMinX;
            var bottom = re.LowerLeftY - (float)this.bboxMinY;
            var right = (float)this.bboxMaxX - re.UpperRightX;
            var top = (float)this.bboxMaxY - re.UpperRightY;
            return new PDRectangle(left, bottom, right - left, top - bottom);
        }
    }

    static double Cosine(double dx, double hypot) {
        if (JavaCompat.CompareDouble(hypot, 0.0D) == 0) {
            return 0;
        }
        return dx / hypot;
    }

    static double Sine(double dy, double hypot) {
        if (JavaCompat.CompareDouble(hypot, 0.0D) == 0) {
            return 0;
        }
        return dy / hypot;
    }

    void CloudyRectangleImpl(double left, double bottom, double right, double top, bool isEllipse) {
        var w = right - left;
        var h = top - bottom;
        if (this.intensity <= 0.0D) {
            this.output.AddRect((float)left, (float)bottom, (float)w, (float)h);
            this.bboxMinX = left;
            this.bboxMinY = bottom;
            this.bboxMaxX = right;
            this.bboxMaxY = top;
            return;
        }
        Point2D[] polygon;
        if (w < 1.0D) {
            polygon = new Point2D[] {
                new Point2D(left, bottom),
                new Point2D(left, top),
                new Point2D(left, bottom),
            };
        } else {
            if (h < 1.0D) {
                polygon = new Point2D[] {
                    new Point2D(left, bottom),
                    new Point2D(right, bottom),
                    new Point2D(left, bottom),
                };
            } else {
                polygon = new Point2D[] {
                    new Point2D(left, bottom),
                    new Point2D(right, bottom),
                    new Point2D(right, top),
                    new Point2D(left, top),
                    new Point2D(left, bottom),
                };
            }
        }
        CloudyPolygonImpl(polygon, isEllipse);
    }

    void CloudyPolygonImpl(Point2D[] vertices, bool isEllipse) {
        var polygon = RemoveZeroLengthSegments(vertices);
        GetPositivePolygon(polygon);
        var numPoints = polygon.Length;
        if (numPoints < 2) {
            return;
        }
        if (this.intensity <= 0.0D) {
            DrawBasicPolygon(polygon);
            return;
        }
        double cloudRadius = isEllipse ? EllipseCloudRadius : PolygonCloudRadius;
        if (cloudRadius < 0.5D) {
            cloudRadius = 0.5D;
        }
        var k = Math.Cos(ANGLE_34_DEG);
        var advIntermDefault = 2 * k * cloudRadius;
        var advCornerDefault = k * cloudRadius;
        // Each corner has a curl too.
        double curls = numPoints;
        for (int i = 1; i < numPoints; i++) {
            curls += polygon[i - 1].Distance(polygon[i]) / advIntermDefault;
        }
        if (IsOverLimit(curls)) {
            DrawBasicPolygon(polygon);
            return;
        }
        var array = new double[2];
        double anglePrev = 0;
        var n0 = ComputeParamsPolygon(
            advIntermDefault,
            advCornerDefault,
            k,
            cloudRadius,
            polygon[numPoints - 2].Distance(polygon[0]),
            array
        );
        double alphaPrev = n0 == 0 ? array[0] : ANGLE_34_DEG;
        for (int j = 0; j + 1 < numPoints; j++) {
            var pt = polygon[j];
            var ptNext = polygon[j + 1];
            var length = pt.Distance(ptNext);
            if (JavaCompat.CompareDouble(length, 0.0D) == 0) {
                alphaPrev = ANGLE_34_DEG;
                continue;
            }
            var n = ComputeParamsPolygon(
                advIntermDefault,
                advCornerDefault,
                k,
                cloudRadius,
                length,
                array
            );
            if (n < 0) {
                if (!this.outputStarted) {
                    MoveTo(pt);
                }
                continue;
            }
            var alpha = array[0];
            var dx = array[1];
            var angleCur = Math.Atan2(ptNext.Y - pt.Y, ptNext.X - pt.X);
            if (j == 0) {
                var ptPrev = polygon[numPoints - 2];
                anglePrev = Math.Atan2(pt.Y - ptPrev.Y, pt.X - ptPrev.X);
            }
            var cos = Cosine(ptNext.X - pt.X, length);
            var sin = Sine(ptNext.Y - pt.Y, length);
            var x = pt.X;
            var y = pt.Y;
            AddCornerCurl(
                anglePrev,
                angleCur,
                cloudRadius,
                pt.X,
                pt.Y,
                alpha,
                alphaPrev,
                !this.outputStarted
            );
            var adv = 2 * k * cloudRadius + 2 * dx;
            x += adv * cos;
            y += adv * sin;
            var numInterm = n;
            if (n >= 1) {
                AddFirstIntermediateCurl(angleCur, cloudRadius, alpha, x, y);
                x += advIntermDefault * cos;
                y += advIntermDefault * sin;
                numInterm = n - 1;
            }
            var template = GetIntermediateCurlTemplate(angleCur, cloudRadius);
            for (int i = 0; i < numInterm; i++) {
                OutputCurlTemplate(template, x, y);
                x += advIntermDefault * cos;
                y += advIntermDefault * sin;
            }
            anglePrev = angleCur;
            alphaPrev = n == 0 ? alpha : ANGLE_34_DEG;
        }
    }

    int ComputeParamsPolygon(
        double advInterm,
        double advCorner,
        double k,
        double r,
        double length,
        double[] array
    ) {
        if (JavaCompat.CompareDouble(length, 0.0D) == 0) {
            array[0] = ANGLE_34_DEG;
            array[1] = 0;
            return -1;
        }
        var n = JavaCompat.NumberIntValue(Math.Ceiling((length - 2 * advCorner) / advInterm));
        var e = length - (2 * advCorner + n * advInterm);
        var dx = e / 2;
        var arg = (k * r + dx) / r;
        double alpha = arg < -1.0D || arg > 1.0D ? 0.0D : Math.Acos(arg);
        array[0] = alpha;
        array[1] = dx;
        return n;
    }

    void AddCornerCurl(
        double anglePrev,
        double angleCur,
        double radius,
        double cx,
        double cy,
        double alpha,
        double alphaPrev,
        bool addMoveTo
    ) {
        var a = anglePrev + ANGLE_180_DEG + alphaPrev;
        var b = anglePrev + ANGLE_180_DEG + alphaPrev - JavaCompat.ToRadians(22);
        GetArcSegment(a, b, cx, cy, radius, radius, (List<Point2D>)null, addMoveTo);
        a = b;
        b = angleCur - alpha;
        GetArc(a, b, radius, radius, cx, cy, (List<Point2D>)null, false);
    }

    void AddFirstIntermediateCurl(double angleCur, double r, double alpha, double cx, double cy) {
        var a = angleCur + ANGLE_180_DEG;
        GetArcSegment(
            a + alpha,
            a + alpha - ANGLE_30_DEG,
            cx,
            cy,
            r,
            r,
            (List<Point2D>)null,
            false
        );
        GetArcSegment(
            a + alpha - ANGLE_30_DEG,
            a + ANGLE_90_DEG,
            cx,
            cy,
            r,
            r,
            (List<Point2D>)null,
            false
        );
        GetArcSegment(
            a + ANGLE_90_DEG,
            a + ANGLE_180_DEG - ANGLE_34_DEG,
            cx,
            cy,
            r,
            r,
            (List<Point2D>)null,
            false
        );
    }

    Point2D[] GetIntermediateCurlTemplate(double angleCur, double r) {
        var points = new List<Point2D>();
        var a = angleCur + ANGLE_180_DEG;
        GetArcSegment(a + ANGLE_34_DEG, a + ANGLE_12_DEG, 0, 0, r, r, points, false);
        GetArcSegment(a + ANGLE_12_DEG, a + ANGLE_90_DEG, 0, 0, r, r, points, false);
        GetArcSegment(
            a + ANGLE_90_DEG,
            a + ANGLE_180_DEG - ANGLE_34_DEG,
            0,
            0,
            r,
            r,
            points,
            false
        );
        return JavaCompat.CollectionToArray(points, new Point2D[points.Count]);
    }

    void OutputCurlTemplate(Point2D[] template, double x, double y) {
        var n = template.Length;
        int i = 0;
        if ((n % 3) == 1) {
            var a = template[0];
            MoveTo(a.X + x, a.Y + y);
            i++;
        }
        for (; i + 2 < n; i += 3) {
            var a = template[i];
            var b = template[i + 1];
            var c = template[i + 2];
            CurveTo(a.X + x, a.Y + y, b.X + x, b.Y + y, c.X + x, c.Y + y);
        }
    }

    PDRectangle ApplyRectDiff(PDRectangle rd, float min) {
        var rectLeft = this.annotRect.LowerLeftX;
        var rectBottom = this.annotRect.LowerLeftY;
        var rectRight = this.annotRect.UpperRightX;
        var rectTop = this.annotRect.UpperRightY;
        rectLeft = Math.Min(rectLeft, rectRight);
        rectBottom = Math.Min(rectBottom, rectTop);
        rectRight = Math.Max(rectLeft, rectRight);
        rectTop = Math.Max(rectBottom, rectTop);
        float rdLeft;
        float rdBottom;
        float rdRight;
        float rdTop;
        if (rd != null) {
            rdLeft = Math.Max(rd.LowerLeftX, min);
            rdBottom = Math.Max(rd.LowerLeftY, min);
            rdRight = Math.Max(rd.UpperRightX, min);
            rdTop = Math.Max(rd.UpperRightY, min);
        } else {
            rdLeft = min;
            rdBottom = min;
            rdRight = min;
            rdTop = min;
        }
        rectLeft += rdLeft;
        rectBottom += rdBottom;
        rectRight -= rdRight;
        rectTop -= rdTop;
        return new PDRectangle(rectLeft, rectBottom, rectRight - rectLeft, rectTop - rectBottom);
    }

    void ReversePolygon(Point2D[] points) {
        var len = points.Length;
        var n = len / 2;
        for (int i = 0; i < n; i++) {
            var j = len - i - 1;
            var pi = points[i];
            var pj = points[j];
            points[i] = pj;
            points[j] = pi;
        }
    }

    void GetPositivePolygon(Point2D[] points) {
        if (GetPolygonDirection(points) < 0) {
            ReversePolygon(points);
        }
    }

    double GetPolygonDirection(Point2D[] points) {
        double a = 0;
        var len = points.Length;
        for (int i = 0; i < len; i++) {
            var j = JavaCompat.IntegralRemainder(i + 1, len);
            a += points[i].X * points[j].Y - points[i].Y * points[j].X;
        }
        return a;
    }

    void GetArc(
        double startAng,
        double endAng,
        double rx,
        double ry,
        double cx,
        double cy,
        List<Point2D> @out,
        bool addMoveTo
    ) {
        double angleIncr = Math.PI / 2;
        var startx = rx * Math.Cos(startAng) + cx;
        var starty = ry * Math.Sin(startAng) + cy;
        var angleTodo = endAng - startAng;
        while (angleTodo < 0) {
            angleTodo += 2 * Math.PI;
        }
        var sweep = angleTodo;
        double angleDone = 0;
        if (addMoveTo) {
            if (@out != null) {
                @out.Add(new Point2D(startx, starty));
            } else {
                MoveTo(startx, starty);
            }
        }
        while (angleTodo > angleIncr) {
            GetArcSegment(
                startAng + angleDone,
                startAng + angleDone + angleIncr,
                cx,
                cy,
                rx,
                ry,
                @out,
                false
            );
            angleDone += angleIncr;
            angleTodo -= angleIncr;
        }
        if (angleTodo > 0) {
            GetArcSegment(startAng + angleDone, startAng + sweep, cx, cy, rx, ry, @out, false);
        }
    }

    void GetArcSegment(
        double startAng,
        double endAng,
        double cx,
        double cy,
        double rx,
        double ry,
        List<Point2D> @out,
        bool addMoveTo
    ) {
        var cosA = Math.Cos(startAng);
        var sinA = Math.Sin(startAng);
        var cosB = Math.Cos(endAng);
        var sinB = Math.Sin(endAng);
        var denom = Math.Sin((endAng - startAng) / 2.0D);
        if (JavaCompat.CompareDouble(denom, 0.0D) == 0) {
            if (addMoveTo) {
                var xs = cx + rx * cosA;
                var ys = cy + ry * sinA;
                if (@out != null) {
                    @out.Add(new Point2D(xs, ys));
                } else {
                    MoveTo(xs, ys);
                }
            }
            return;
        }
        var bcp = 1.333333333D * (1 - Math.Cos((endAng - startAng) / 2.0D)) / denom;
        var p1x = cx + rx * (cosA - bcp * sinA);
        var p1y = cy + ry * (sinA + bcp * cosA);
        var p2x = cx + rx * (cosB + bcp * sinB);
        var p2y = cy + ry * (sinB - bcp * cosB);
        var p3x = cx + rx * cosB;
        var p3y = cy + ry * sinB;
        if (addMoveTo) {
            var xs = cx + rx * cosA;
            var ys = cy + ry * sinA;
            if (@out != null) {
                @out.Add(new Point2D(xs, ys));
            } else {
                MoveTo(xs, ys);
            }
        }
        if (@out != null) {
            @out.Add(new Point2D(p1x, p1y));
            @out.Add(new Point2D(p2x, p2y));
            @out.Add(new Point2D(p3x, p3y));
        } else {
            CurveTo(p1x, p1y, p2x, p2y, p3x, p3y);
        }
    }

    static Point2D[] FlattenEllipse(double left, double bottom, double right, double top) {
        var ellipse = new Ellipse(left, bottom, right - left, top - bottom);
        double flatness = 0.5D;
        var iterator = ellipse.GetPathIterator(default, flatness);
        var coords = new double[6];
        var points = new List<Point2D>();
        while (!iterator.IsDone) {
            switch (iterator.CurrentSegment(coords)) {
                case PathIterator.SEG_MOVETO:
                case PathIterator.SEG_LINETO:
                    points.Add(new Point2D(coords[0], coords[1]));
                    break;
                default:
                    break;
            }
            iterator.Next();
        }
        var size = points.Count;
        double closeTestLimit = 0.05D;
        if (size >= 2 && points[size - 1].Distance(points[0]) > closeTestLimit) {
            points.Add(points[points.Count - 1]);
        }
        return JavaCompat.CollectionToArray(points, new Point2D[points.Count]);
    }

    void CloudyEllipseImpl(double leftOrig, double bottomOrig, double rightOrig, double topOrig) {
        if (this.intensity <= 0.0D) {
            DrawBasicEllipse(leftOrig, bottomOrig, rightOrig, topOrig);
            return;
        }
        var left = leftOrig;
        var bottom = bottomOrig;
        var right = rightOrig;
        var top = topOrig;
        var width = right - left;
        var height = top - bottom;
        var cloudRadius = EllipseCloudRadius;
        var threshold1 = 0.5D * cloudRadius;
        if (width < threshold1 && height < threshold1) {
            DrawBasicEllipse(left, bottom, right, top);
            return;
        }
        double threshold2 = 5;
        if ((width < threshold2 && height > 20) || (width > 20 && height < threshold2)) {
            CloudyRectangleImpl(left, bottom, right, top, true);
            return;
        }
        var radiusAdj = Math.Sin(ANGLE_12_DEG) * cloudRadius - 1.5D;
        if (width > 2 * radiusAdj) {
            left += radiusAdj;
            right -= radiusAdj;
        } else {
            var mid = (left + right) / 2;
            left = mid - 0.1D;
            right = mid + 0.1D;
        }
        if (height > 2 * radiusAdj) {
            top -= radiusAdj;
            bottom += radiusAdj;
        } else {
            var mid = (top + bottom) / 2;
            top = mid + 0.1D;
            bottom = mid - 0.1D;
        }
        var flatPolygon = FlattenEllipse(left, bottom, right, top);
        var numPoints = flatPolygon.Length;
        if (numPoints < 2) {
            return;
        }
        double totLen = 0;
        for (int i = 1; i < numPoints; i++) {
            totLen += flatPolygon[i - 1].Distance(flatPolygon[i]);
        }
        var k = Math.Cos(ANGLE_34_DEG);
        var curlAdvance = 2 * k * cloudRadius;
        if (IsOverLimit(totLen / curlAdvance)) {
            DrawBasicEllipse(leftOrig, bottomOrig, rightOrig, topOrig);
            return;
        }
        var n = JavaCompat.NumberIntValue(Math.Ceiling(totLen / curlAdvance));
        if (n < 2) {
            DrawBasicEllipse(leftOrig, bottomOrig, rightOrig, topOrig);
            return;
        }
        curlAdvance = totLen / n;
        cloudRadius = curlAdvance / (2 * k);
        if (cloudRadius < 0.5D) {
            cloudRadius = 0.5D;
            curlAdvance = 2 * k * cloudRadius;
        } else {
            if (cloudRadius < 3.0D) {
                DrawBasicEllipse(leftOrig, bottomOrig, rightOrig, topOrig);
                return;
            }
        }
        var centerPointsLength = n;
        var centerPoints = new Point2D[centerPointsLength];
        int centerPointsIndex = 0;
        double lengthRemain = 0;
        var comparisonToler = this.lineWidth * 0.1D;
        for (int i = 0; i + 1 < numPoints; i++) {
            var p1 = flatPolygon[i];
            var p2 = flatPolygon[i + 1];
            var dx = p2.X - p1.X;
            var dy = p2.Y - p1.Y;
            var length = p1.Distance(p2);
            if (JavaCompat.CompareDouble(length, 0.0D) == 0) {
                continue;
            }
            var lengthTodo = length + lengthRemain;
            if (lengthTodo >= curlAdvance - comparisonToler || i == numPoints - 2) {
                var cos = Cosine(dx, length);
                var sin = Sine(dy, length);
                var d = curlAdvance - lengthRemain;
                do {
                    var x = p1.X + d * cos;
                    var y = p1.Y + d * sin;
                    if (centerPointsIndex < centerPointsLength) {
                        centerPoints[centerPointsIndex++] = new Point2D(x, y);
                    }
                    lengthTodo -= curlAdvance;
                    d += curlAdvance;
                } while (lengthTodo >= curlAdvance - comparisonToler);
                lengthRemain = lengthTodo;
                if (lengthRemain < 0) {
                    lengthRemain = 0;
                }
            } else {
                lengthRemain += length;
            }
        }
        numPoints = centerPointsIndex;
        double anglePrev = 0;
        double alphaPrev = 0;
        for (int i = 0; i < numPoints; i++) {
            var idxNext = i + 1;
            if (i + 1 >= numPoints) {
                idxNext = 0;
            }
            var pt = centerPoints[i];
            var ptNext = centerPoints[idxNext];
            if (i == 0) {
                var ptPrev = centerPoints[numPoints - 1];
                anglePrev = Math.Atan2(pt.Y - ptPrev.Y, pt.X - ptPrev.X);
                alphaPrev = ComputeParamsEllipse(ptPrev, pt, cloudRadius, curlAdvance);
            }
            var angleCur = Math.Atan2(ptNext.Y - pt.Y, ptNext.X - pt.X);
            var alpha = ComputeParamsEllipse(pt, ptNext, cloudRadius, curlAdvance);
            AddCornerCurl(
                anglePrev,
                angleCur,
                cloudRadius,
                pt.X,
                pt.Y,
                alpha,
                alphaPrev,
                !this.outputStarted
            );
            anglePrev = angleCur;
            alphaPrev = alpha;
        }
    }

    double ComputeParamsEllipse(Point2D pt, Point2D ptNext, double r, double curlAdv) {
        var length = pt.Distance(ptNext);
        if (JavaCompat.CompareDouble(length, 0.0D) == 0) {
            return ANGLE_34_DEG;
        }
        var e = length - curlAdv;
        var arg = (curlAdv / 2 + e / 2) / r;
        return arg < -1.0D || arg > 1.0D ? 0.0D : Math.Acos(arg);
    }

    Point2D[] RemoveZeroLengthSegments(Point2D[] polygon) {
        var np = polygon.Length;
        if (np <= 2) {
            return polygon;
        }
        double toler = 0.5D;
        var npNew = np;
        var ptPrev = polygon[0];
        for (int i = 1; i < np; i++) {
            var pt = polygon[i];
            if (Math.Abs(pt.X - ptPrev.X) < toler && Math.Abs(pt.Y - ptPrev.Y) < toler) {
                polygon[i] = null;
                npNew--;
            }
            ptPrev = pt;
        }
        if (npNew == np) {
            return polygon;
        }
        var polygonNew = new Point2D[npNew];
        int j = 0;
        for (int i = 0; i < np; i++) {
            var pt = polygon[i];
            if (pt != null) {
                polygonNew[j++] = pt;
            }
        }
        return polygonNew;
    }

    // The border is then drawn without the cloud. Throwing would leave a half-made appearance
    // in the document, since the handlers catch every IOException.
    static bool IsOverLimit(double curls) {
        if (curls <= MaxCurls) {
            return false;
        }
        LOG.LogWarning(
            "Cloudy border needs more than {MaxCurls} curls; it is drawn as a plain one",
            MaxCurls
        );
        return true;
    }

    void DrawBasicPolygon(Point2D[] polygon) {
        MoveTo(polygon[0]);
        for (int i = 1; i < polygon.Length; i++) {
            LineTo(polygon[i]);
        }
    }

    void DrawBasicEllipse(double left, double bottom, double right, double top) {
        var rx = Math.Abs(right - left) / 2;
        var ry = Math.Abs(top - bottom) / 2;
        var cx = (left + right) / 2;
        var cy = (bottom + top) / 2;
        GetArc(0, 2 * Math.PI, rx, ry, cx, cy, (List<Point2D>)null, true);
    }

    void BeginOutput(double x, double y) {
        this.bboxMinX = x;
        this.bboxMinY = y;
        this.bboxMaxX = x;
        this.bboxMaxY = y;
        this.outputStarted = true;
        this.output.SetLineJoinStyle(2);
    }

    void UpdateBBox(double x, double y) {
        this.bboxMinX = Math.Min(this.bboxMinX, x);
        this.bboxMinY = Math.Min(this.bboxMinY, y);
        this.bboxMaxX = Math.Max(this.bboxMaxX, x);
        this.bboxMaxY = Math.Max(this.bboxMaxY, y);
    }

    void MoveTo(Point2D p) {
        MoveTo(p.X, p.Y);
    }

    void MoveTo(double x, double y) {
        if (this.outputStarted) {
            UpdateBBox(x, y);
        } else {
            BeginOutput(x, y);
        }
        this.output.MoveTo((float)x, (float)y);
    }

    void LineTo(Point2D p) {
        LineTo(p.X, p.Y);
    }

    void LineTo(double x, double y) {
        if (this.outputStarted) {
            UpdateBBox(x, y);
        } else {
            BeginOutput(x, y);
        }
        this.output.LineTo((float)x, (float)y);
    }

    void CurveTo(double ax, double ay, double bx, double by, double cx, double cy) {
        UpdateBBox(ax, ay);
        UpdateBBox(bx, by);
        UpdateBBox(cx, cy);
        this.output.CurveTo((float)ax, (float)ay, (float)bx, (float)by, (float)cx, (float)cy);
    }

    void Finish() {
        if (this.outputStarted) {
            this.output.ClosePath();
        }
        if (this.lineWidth > 0) {
            var d = this.lineWidth / 2;
            this.bboxMinX -= d;
            this.bboxMinY -= d;
            this.bboxMaxX += d;
            this.bboxMaxY += d;
        }
    }

    double EllipseCloudRadius => 4.75D * this.intensity + 0.5D * this.lineWidth;

    double PolygonCloudRadius => 4 * this.intensity + 0.5D * this.lineWidth;
}
