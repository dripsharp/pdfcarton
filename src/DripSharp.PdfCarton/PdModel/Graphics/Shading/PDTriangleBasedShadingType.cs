// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDTriangleBasedShadingType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public abstract class PDTriangleBasedShadingType : PDShading {
    COSArray decode;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDTriangleBasedShadingType));

    int bitsPerCoordinate;

    int bitsPerColorComponent;

    int numberOfColorComponents;

    internal PDTriangleBasedShadingType(COSDictionary shadingDictionary) : base(shadingDictionary) {
        this.decode = null;
        this.bitsPerCoordinate = -1;
        this.bitsPerColorComponent = -1;
        this.numberOfColorComponents = -1;
    }

    public virtual int BitsPerComponent {
        get {
            if (this.bitsPerColorComponent == -1) {
                this.bitsPerColorComponent = COSObject.GetInt(COSName.BitsPerComponent, -1);
                LOG.LogDebug(
                    "bitsPerColorComponent: {BitsPerColorComponent}",
                    this.bitsPerColorComponent
                );
            }
            return this.bitsPerColorComponent;
        }
        set {
            COSObject.SetInt(COSName.BitsPerComponent, value);
            this.bitsPerColorComponent = value;
        }
    }

    public virtual int BitsPerCoordinate {
        get {
            if (this.bitsPerCoordinate == -1) {
                this.bitsPerCoordinate = COSObject.GetInt(COSName.BitsPerCoordinate, -1);
                if (LOG.IsEnabled(LogLevel.Debug)) {
                    LOG.LogDebug(
                        "bitsPerCoordinate: {Pow}",
                        Math.Pow(2, this.bitsPerCoordinate) - 1
                    );
                }
            }
            return this.bitsPerCoordinate;
        }
        set {
            COSObject.SetInt(COSName.BitsPerCoordinate, value);
            this.bitsPerCoordinate = value;
        }
    }

    public virtual int NumberOfColorComponents {
        get {
            if (this.numberOfColorComponents == -1) {
                this.numberOfColorComponents = Function != null ? 1 : ColorSpace.NumberOfComponents;
                LOG.LogDebug(
                    "numberOfColorComponents: {NumberOfColorComponents}",
                    this.numberOfColorComponents
                );
            }
            return this.numberOfColorComponents;
        }
    }

    public virtual COSArray DecodeValues {
        get {
            if (this.decode == null) {
                this.decode = COSObject.GetCOSArray(COSName.Decode);
            }
            return this.decode;
        }
        set {
            this.decode = value;
            COSObject.SetItem(COSName.Decode, value);
        }
    }

    public virtual PDRange GetDecodeForParameter(int paramNum) {
        PDRange retval = null;
        var decodeValues = DecodeValues;
        if (decodeValues != null && decodeValues.Count >= paramNum * 2 + 1) {
            retval = new PDRange(decodeValues, paramNum);
        }
        return retval;
    }

    protected internal virtual float Interpolate(
        float src,
        long srcMax,
        float dstMin,
        float dstMax
    ) {
        return dstMin + src * (dstMax - dstMin) / srcMax;
    }

    void CheckVertexSize() {
        if (this.bitsPerCoordinate <= 0
            || this.numberOfColorComponents <= 0
            || this.bitsPerColorComponent <= 0
        ) {
            throw new IOException(
                "nothing to read, check bitsPerCoordinate, numberOfColorComponents and bitsPerColorComponent"
            );
        }
    }

    /// <summary>The size of a vertex without a flag. What is left of its last byte is not used.</summary>
    internal long VertexBytes {
        get {
            CheckVertexSize();
            return (2L * this.bitsPerCoordinate
                    + (long)this.numberOfColorComponents * this.bitsPerColorComponent
                    + 7
                ) / 8;
        }
    }

    internal virtual Vertex ReadVertex(
        ImageInputStream input,
        long maxSrcCoord,
        long maxSrcColor,
        PDRange rangeX,
        PDRange rangeY,
        PDRange[] colRangeTab,
        Matrix matrix,
        SKMatrix xform
    ) {
        CheckVertexSize();
        var colorComponentTab = new float[this.numberOfColorComponents];
        var x = input.ReadBits(this.bitsPerCoordinate);
        var y = input.ReadBits(this.bitsPerCoordinate);
        var dstX = Interpolate(x, maxSrcCoord, rangeX.Min, rangeX.Max);
        var dstY = Interpolate(y, maxSrcCoord, rangeY.Min, rangeY.Max);
        // Formatting takes longer than drawing a small triangle.
        var isDebugEnabled = LOG.IsEnabled(LogLevel.Debug);
        if (isDebugEnabled) {
            LOG.LogDebug(
                "coord: {Value}",
                JavaCompat.JavaStringFormat("[%06X,%06X] -> [%f,%f]", x, y, dstX, dstY)
            );
        }
        var p = matrix.TransformPoint(dstX, dstY);
        DrawingHelpers.TransformPoint(xform, p, p);
        for (int n = 0; n < this.numberOfColorComponents; ++n) {
            var color = (int)input.ReadBits(this.bitsPerColorComponent);
            colorComponentTab[n] =
                Interpolate(color, maxSrcColor, colRangeTab[n].Min, colRangeTab[n].Max);
            if (isDebugEnabled) {
                LOG.LogDebug(
                    "color[{N}]: {Color}/{Value}-> color[{N2}]: {ColorComponentTab}",
                    n,
                    color,
                    JavaCompat.JavaStringFormat("%02x", color),
                    n,
                    colorComponentTab[n]
                );
            }
        }
        var bitOffset = input.BitOffset;
        if (bitOffset != 0) {
            input.ReadBits(8 - bitOffset);
        }
        return new Vertex(p, colorComponentTab);
    }

    /// <summary>
    /// Reads the triangles one at a time. Each takes about 300 bytes, for as little as one byte
    /// of data, so a caller must not keep them.
    /// </summary>
    internal abstract IEnumerable<ShadedTriangle> ReadTriangles(SKMatrix xform, Matrix matrix);

    public override SKRect GetBounds(SKMatrix xform, Matrix matrix) {
        SKRect bounds = default;
        foreach (var shadedTriangle in ReadTriangles(xform, matrix)) {
            if (bounds == default) {
                bounds = DrawingHelpers.Rectangle(
                    shadedTriangle.Corner[0].X,
                    shadedTriangle.Corner[0].Y,
                    0,
                    0
                );
            }
            DrawingHelpers.AddPoint(ref bounds, shadedTriangle.Corner[0]);
            DrawingHelpers.AddPoint(ref bounds, shadedTriangle.Corner[1]);
            DrawingHelpers.AddPoint(ref bounds, shadedTriangle.Corner[2]);
        }
        if (bounds == default) {
            return new SKRect();
        }
        return bounds;
    }
}
