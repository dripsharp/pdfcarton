// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// Java 2D moves an antialiased BasicStroke's path before stroking it unless
// KEY_STROKE_CONTROL is VALUE_STROKE_PURE (PDFBox never sets it). The rule was
// inferred from black-box Java 2D probes (OpenJDK 25 drawing on BufferedImages
// with antialiasing on, read back as alpha masks): a stroke's edges, measured
// to 1/255 pixel while its line was shifted in 1/16 pixel steps, stay put for
// a whole pixel and then jump by one, the line sitting on the pixel centre.
// Rendering a candidate device path with VALUE_STROKE_PURE gave Java's
// normalised masks exactly on random polylines, quadratics, cubics, closed
// and reopened subpaths, dashes, all caps and joins, widths 0 to 2.7 and
// random rotated, sheared and scaled transforms:
// - Every device end point v moves to floor(v) + 1/2 on each axis.
// - A cubic's first control point moves as far as its start did and its
//   second as far as its end did; a quadratic's moves by the mean of the two.
// - The stroke itself (width, dashes, caps, joins) still applies in user
//   space, to the moved path.
// Antialiased fills are never moved (the same probes gave identical masks for
// both stroke-control values). Aliased drawing follows AliasedFill.
internal static class StrokeNormalization
{
    // The path moved as above, in user space again, or null when the
    // transform cannot be inverted.
    internal static SKPath? Normalize(SKPath path, SKMatrix transform)
    {
        double a = transform.ScaleX, c = transform.SkewX, e = transform.TransX;
        double b = transform.SkewY, d = transform.ScaleY, f = transform.TransY;
        var determinant = a * d - b * c;
        if (transform.Persp0 != 0 || transform.Persp1 != 0 || determinant == 0 ||
            double.IsNaN(determinant) || double.IsInfinity(determinant))
            return null;
        double ia = d / determinant, ib = -b / determinant, ic = -c / determinant, id = a / determinant;
        var result = new SKPath { FillType = path.FillType };
        var points = new SKPoint[4];
        // How far the current point and the subpath's start moved.
        (double X, double Y) moved = default, startMoved = default;
        using var iterator = path.CreateRawIterator();
        SKPathVerb verb;
        while ((verb = iterator.Next(points)) != SKPathVerb.Done)
        {
            switch (verb)
            {
                case SKPathVerb.Move:
                    result.MoveTo(End(points[0], out moved));
                    startMoved = moved;
                    break;
                case SKPathVerb.Line:
                    result.LineTo(End(points[1], out moved));
                    break;
                case SKPathVerb.Quad:
                    Quad(points[1], points[2]);
                    break;
                case SKPathVerb.Conic:
                    // Java has no conics; a Skia-made arc is followed as quadratics.
                    var quads = SKPath.ConvertConicToQuads(
                        points[0], points[1], points[2], iterator.ConicWeight(), 2);
                    for (var index = 1; index + 1 < quads.Length; index += 2)
                        Quad(quads[index], quads[index + 1]);
                    break;
                case SKPathVerb.Cubic:
                    var start = moved;
                    var end = End(points[3], out moved);
                    result.CubicTo(Shift(points[1], start), Shift(points[2], moved), end);
                    break;
                case SKPathVerb.Close:
                    result.Close();
                    moved = startMoved;
                    break;
            }
        }
        return result;

        void Quad(SKPoint control, SKPoint endPoint)
        {
            var start = moved;
            var end = End(endPoint, out moved);
            result.QuadTo(Shift(control, ((start.X + moved.X) / 2, (start.Y + moved.Y) / 2)), end);
        }

        // The end point moved to its device pixel's centre, in user space.
        SKPoint End(SKPoint point, out (double X, double Y) shift)
        {
            var (x, y) = Device(point);
            shift = (Math.Floor(x) + 0.5 - x, Math.Floor(y) + 0.5 - y);
            return User(x + shift.X, y + shift.Y);
        }

        SKPoint Shift(SKPoint point, (double X, double Y) shift)
        {
            var (x, y) = Device(point);
            return User(x + shift.X, y + shift.Y);
        }

        (double X, double Y) Device(SKPoint point) =>
            (a * point.X + c * point.Y + e, b * point.X + d * point.Y + f);

        SKPoint User(double x, double y)
        {
            x -= e;
            y -= f;
            return new SKPoint((float)(ia * x + ic * y), (float)(ib * x + id * y));
        }
    }
}
