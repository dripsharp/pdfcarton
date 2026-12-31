// Mechanically translated from: org/apache/pdfbox/rendering/TilingPaintFactory.java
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
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.Rendering;

class TilingPaintFactory {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(TilingPaintFactory));

    readonly PageDrawer drawer = null;

    readonly IDictionary<TilingPaintParameter, JavaWeakReference<IPaint>> weakCache =
        new JavaWeakHashMap<TilingPaintParameter, JavaWeakReference<IPaint>>();

    // Patterns whose contents are over a limit. Every glyph painted with one asks for it, and each
    // time the contents would be decoded up to the limit.
    readonly HashSet<COSDictionary> leftOut = new HashSet<COSDictionary>();

    internal TilingPaintFactory(PageDrawer drawer) {
        this.drawer = drawer;
    }

    /// <summary>Null when the pattern is over a limit and is left out.</summary>
    internal virtual IPaint Create(
        PDTilingPattern pattern,
        PDColorSpace colorSpace,
        PDColor color,
        SKMatrix xform
    ) {
        if (this.leftOut.Contains(pattern.COSObject)) {
            return null;
        }
        IPaint paint = null;
        var tilingPaintParameter = new TilingPaintParameter(
            this.drawer.InitialMatrix,
            pattern.COSObject,
            colorSpace,
            color,
            xform
        );
        var weakRef = JavaCompat.MapGet(this.weakCache, tilingPaintParameter);
        if (weakRef != null) {
            paint = weakRef.Get();
        }
        if (paint == null) {
            var created = new TilingPaint(this.drawer, pattern, colorSpace, color, xform);
            if (created.IsLeftOut) {
                if (created.AreContentsLeftOut) {
                    this.leftOut.Add(pattern.COSObject);
                }
                // A cell that is too large is not kept: it can fit where fewer cells are open.
                return null;
            }
            paint = created;
            this.weakCache[tilingPaintParameter] = new JavaWeakReference<IPaint>(paint);
        }
        return paint;
    }

    internal class TilingPaintParameter {
        internal readonly Matrix matrix = null;

        internal readonly COSDictionary patternDict = null;

        internal readonly PDColorSpace colorSpace = null;

        internal readonly PDColor color = null;

        internal readonly SKMatrix xform = default;

        internal TilingPaintParameter(
            Matrix matrix,
            COSDictionary patternDict,
            PDColorSpace colorSpace,
            PDColor color,
            SKMatrix xform
        ) {
            this.matrix = matrix.Clone();
            this.patternDict = patternDict;
            this.colorSpace = colorSpace;
            this.color = color;
            this.xform = xform;
        }

        public override bool Equals(object obj) {
            if (this == obj) {
                return true;
            }
            if (obj is not TilingPaintParameter) {
                return false;
            }
            var other = (TilingPaintParameter)obj;
            if (!object.Equals(this.matrix, other.matrix)) {
                return false;
            }
            if (!object.Equals(this.patternDict, other.patternDict)) {
                return false;
            }
            if (!object.Equals(this.colorSpace, other.colorSpace)) {
                return false;
            }
            if (this.color == null && other.color != null) {
                return false;
            }
            if (this.color != null && other.color == null) {
                return false;
            }
            if (this.color != null && this.color.ColorSpace != other.color.ColorSpace) {
                return false;
            }
            try {
                if (this.color != null
                    && other.color != null
                    && this.color != other.color
                    && this.color.ToRGB() != other.color.ToRGB()
                ) {
                    return false;
                }
            } catch (IOException ex) {
                LOG.LogDebug(ex, "Couldn't convert color to RGB - treating as not equal");
                return false;
            }
            return JavaCompat.Equals(this.xform, other.xform);
        }

        public override int GetHashCode() {
            int hash = 7;
            hash = 23 * hash + (this.matrix != null ? this.matrix.GetHashCode() : 0);
            hash = 23 * hash + (this.patternDict != null ? this.patternDict.GetHashCode() : 0);
            hash = 23 * hash + (this.colorSpace != null ? this.colorSpace.GetHashCode() : 0);
            hash = 23 * hash + (this.color != null ? this.color.GetHashCode() : 0);
            hash = 23 * hash + (this.xform != default ? this.xform.GetHashCode() : 0);
            return hash;
        }

        public override string ToString() {
            return $"TilingPaintParameter{{matrix={this.matrix}, pattern={this.patternDict}, colorSpace={this.colorSpace}, color={this.color}, xform={JavaCompat.StringValueOf(this.xform)}}}";
        }
    }
}
