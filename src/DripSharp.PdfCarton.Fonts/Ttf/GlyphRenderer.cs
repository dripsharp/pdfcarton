// Mechanically translated from: org/apache/fontbox/ttf/GlyphRenderer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Globalization;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

class GlyphRenderer {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GlyphRenderer));

    readonly IGlyphDescription glyphDescription = null;

    internal GlyphRenderer(IGlyphDescription glyphDescription) {
        this.glyphDescription = glyphDescription;
    }

    public virtual Path2D GetPath() {
        var points = Describe(this.glyphDescription);
        return CalculatePath(points);
    }

    Point[] Describe(IGlyphDescription gd) {
        int endPtIndex = 0;
        int endPtOfContourIndex = -1;
        var points = new Point[gd.PointCount];
        for (int i = 0; i < points.Length; i++) {
            if (endPtOfContourIndex == -1) {
                endPtOfContourIndex = gd.GetEndPtOfContours(endPtIndex);
            }
            var endPt = endPtOfContourIndex == i;
            if (endPt) {
                endPtIndex++;
                endPtOfContourIndex = -1;
            }
            points[i] = new Point(
                gd.GetXCoordinate(i),
                gd.GetYCoordinate(i),
                (gd.GetFlags(i) & GlyfDescript.OnCurve) != 0,
                endPt
            );
        }
        return points;
    }

    Path2D CalculatePath(Point[] points) {
        var path = PathHelpers.CreatePath();
        int start = 0;
        for (int p = 0, len = points.Length; p < len; ++p) {
            if (points[p].endOfContour) {
                var firstPoint = points[start];
                var lastPoint = points[p];
                IList<Point> contour = new List<Point>(p - start + 3);
                for (int q = start; q <= p; ++q) {
                    contour.Add(points[q]);
                }
                if (points[start].onCurve) {
                    contour.Add(firstPoint);
                } else {
                    if (points[p].onCurve) {
                        JavaCompat.ListAdd(contour, 0, lastPoint);
                    } else {
                        var pmid = MidValue(firstPoint, lastPoint);
                        JavaCompat.ListAdd(contour, 0, pmid);
                        contour.Add(pmid);
                    }
                }
                MoveTo(path, contour[0]);
                for (int j = 1, clen = contour.Count; j < clen; j++) {
                    var pnow = contour[j];
                    if (pnow.onCurve) {
                        LineTo(path, pnow);
                    } else {
                        if (contour[j + 1].onCurve) {
                            QuadTo(path, pnow, contour[j + 1]);
                            ++j;
                        } else {
                            QuadTo(path, pnow, MidValue(pnow, contour[j + 1]));
                        }
                    }
                }
                PathHelpers.Close(path);
                start = p + 1;
            }
        }
        return path;
    }

    void MoveTo(Path2D path, Point point) {
        PathHelpers.MoveTo(path, (float)point.x, (float)point.y);
        if (LOG.IsEnabled(LogLevel.Trace)) {
            LOG.LogTrace(
                "moveTo: {InvariantCulture}",
                JavaCompat.JavaStringFormat(CultureInfo.InvariantCulture, "%d,%d", point.x, point.y)
            );
        }
    }

    void LineTo(Path2D path, Point point) {
        PathHelpers.LineTo(path, (float)point.x, (float)point.y);
        if (LOG.IsEnabled(LogLevel.Trace)) {
            LOG.LogTrace(
                "lineTo: {InvariantCulture}",
                JavaCompat.JavaStringFormat(CultureInfo.InvariantCulture, "%d,%d", point.x, point.y)
            );
        }
    }

    void QuadTo(Path2D path, Point ctrlPoint, Point point) {
        PathHelpers.QuadTo(
            path,
            (float)ctrlPoint.x,
            (float)ctrlPoint.y,
            (float)point.x,
            (float)point.y
        );
        if (LOG.IsEnabled(LogLevel.Trace)) {
            LOG.LogTrace(
                "quadTo: {InvariantCulture}",
                JavaCompat.JavaStringFormat(
                    CultureInfo.InvariantCulture,
                    "%d,%d %d,%d",
                    ctrlPoint.x,
                    ctrlPoint.y,
                    point.x,
                    point.y
                )
            );
        }
    }

    int MidValue(int a, int b) {
        return a + (b - a) / 2;
    }

    Point MidValue(Point point1, Point point2) {
        return new Point(MidValue(point1.x, point2.x), MidValue(point1.y, point2.y));
    }

    internal class Point {
        internal int x = 0;

        internal int y = 0;

        internal bool onCurve = true;

        internal bool endOfContour = false;

        internal Point(int xValue, int yValue, bool onCurveValue, bool endOfContourValue) {
            this.x = xValue;
            this.y = yValue;
            this.onCurve = onCurveValue;
            this.endOfContour = endOfContourValue;
        }

        internal Point(int xValue, int yValue) : this(xValue, yValue, true, false) { }

        public override string ToString() {
            return JavaCompat.JavaStringFormat(
                CultureInfo.InvariantCulture,
                "Point(%d,%d,%s,%s)",
                this.x,
                this.y,
                this.onCurve ? (object)"onCurve" : (object)"",
                this.endOfContour ? (object)"endOfContour" : (object)""
            );
        }
    }
}
