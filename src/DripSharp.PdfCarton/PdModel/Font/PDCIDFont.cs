// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDCIDFont.java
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
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public abstract class PDCIDFont : ICOSObjectable, IPDFontLike, IPDVectorFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDCIDFont));

    protected internal readonly PDType0Font parent = null;

    readonly IDictionary<int, float> widths = JavaCompat.NewJavaDictionary<int, float>();

    float defaultWidth = default;

    float averageWidth = default;

    readonly IDictionary<int, float> verticalDisplacementY = JavaCompat.NewJavaDictionary<int, float>();

    readonly IDictionary<int, Vector> positionVectors = JavaCompat.NewJavaDictionary<int, Vector>();

    readonly IList<VerticalDisplacementRange> displacementRanges = new List<VerticalDisplacementRange>();

    readonly float[] dw2 = new float[] { 880, -1000 };

    protected internal readonly COSDictionary Dict = null;

    PDFontDescriptor fontDescriptor = null;

    internal PDCIDFont(COSDictionary fontDictionary, PDType0Font parent) {
        this.Dict = fontDictionary;
        this.parent = parent;
        ReadWidths();
        ReadVerticalDisplacements();
    }

    // The highest CID there is.
    const int maxCid = 65535;

    // Ranges can name every CID any number of times. No real font has this many widths.
    const int maxRangeWidths = 1000000;

    void ReadWidths() {
        var wArray = this.Dict.GetCOSArray(COSName.W);
        int rangeWidths = 0;
        if (wArray != null) {
            var size = wArray.Count;
            int counter = 0;
            while (counter < size - 1) {
                var firstCodeBase = wArray.GetObject(counter++);
                if (firstCodeBase is not COSNumber) {
                    LOG.LogWarning(
                        "Expected a number array member, got {FirstCodeBase}",
                        firstCodeBase
                    );
                    continue;
                }
                var firstCode = (COSNumber)firstCodeBase;
                var next = wArray.GetObject(counter++);
                if (next is COSArray) {
                    var array = (COSArray)next;
                    var startRange = firstCode.IntValue;
                    var arraySize = array.Count;
                    for (int i = 0; i < arraySize; i++) {
                        var widthBase = array.GetObject(i);
                        if (widthBase is COSNumber) {
                            var width = (COSNumber)widthBase;
                            this.widths[startRange + i] = width.FloatValue;
                        } else {
                            LOG.LogWarning(
                                "Expected a number array member, got {WidthBase}",
                                widthBase
                            );
                        }
                    }
                } else {
                    if (counter >= size) {
                        LOG.LogWarning("premature end of widths array");
                        break;
                    }
                    var secondCodeBase = next;
                    var rangeWidthBase = wArray.GetObject(counter++);
                    if (secondCodeBase is not COSNumber || rangeWidthBase is not COSNumber) {
                        LOG.LogWarning(
                            "Expected two numbers, got {SecondCodeBase} and {RangeWidthBase}",
                            secondCodeBase,
                            rangeWidthBase
                        );
                        continue;
                    }
                    var secondCode = (COSNumber)secondCodeBase;
                    var rangeWidth = (COSNumber)rangeWidthBase;
                    var startRange = firstCode.IntValue;
                    var endRange = Math.Min(maxCid, secondCode.IntValue);
                    var width = rangeWidth.FloatValue;
                    for (int i = Math.Max(0, startRange); i <= endRange; i++) {
                        if (++rangeWidths > maxRangeWidths) {
                            LOG.LogWarning("Too many widths; the rest are ignored");
                            return;
                        }
                        this.widths[i] = width;
                    }
                }
            }
        }
    }

    void ReadVerticalDisplacements() {
        var dw2Array = this.Dict.GetCOSArray(COSName.Dw2);
        if (dw2Array != null && dw2Array.Count >= 2) {
            var base0 = dw2Array.GetObject(0);
            var base1 = dw2Array.GetObject(1);
            if (base0 is COSNumber && base1 is COSNumber) {
                this.dw2[0] = ((COSNumber)base0).FloatValue;
                this.dw2[1] = ((COSNumber)base1).FloatValue;
            }
        }
        var w2Array = this.Dict.GetCOSArray(COSName.W2);
        if (w2Array != null) {
            for (int i = 0; i < w2Array.Count; i++) {
                if (w2Array.GetObject(i) is not COSNumber c) {
                    LOG.LogWarning("Expected a number in the W2 array at {Index}", i);
                    continue;
                }
                var next = ++i < w2Array.Count ? w2Array.GetObject(i) : null;
                if (next is COSArray) {
                    var array = (COSArray)next;
                    for (int j = 0; j < array.Count; j++) {
                        var cid = c.IntValue + j / 3;
                        if (!TryGetMetrics(array, j, out var w1y, out var v1x, out var v1y)) {
                            break;
                        }
                        j += 2;
                        this.verticalDisplacementY[cid] = w1y.FloatValue;
                        this.positionVectors[cid] = new Vector(v1x.FloatValue, v1y.FloatValue);
                    }
                } else {
                    var first = c.IntValue;
                    if (next is not COSNumber lastCid
                        || !TryGetMetrics(w2Array, i + 1, out var w1y, out var v1x, out var v1y)
                    ) {
                        LOG.LogWarning("Incomplete range in the W2 array; the rest is ignored");
                        return;
                    }
                    i += 3;
                    var last = lastCid.IntValue;
                    this.displacementRanges.Add(
                        new VerticalDisplacementRange(
                            first,
                            last,
                            new Vector(v1x.FloatValue, v1y.FloatValue),
                            w1y.FloatValue
                        )
                    );
                }
            }
        }
    }

    static bool TryGetMetrics(
        COSArray array,
        int index,
        out COSNumber w1y,
        out COSNumber v1x,
        out COSNumber v1y
    ) {
        w1y = v1x = v1y = null;
        if (index + 2 < array.Count) {
            w1y = array.GetObject(index) as COSNumber;
            v1x = array.GetObject(index + 1) as COSNumber;
            v1y = array.GetObject(index + 2) as COSNumber;
        }
        if (w1y != null && v1x != null && v1y != null) {
            return true;
        }
        LOG.LogWarning("Expected three numbers in the W2 array at {Index}", index);
        return false;
    }

    public virtual COSDictionary COSObject => this.Dict;

    public virtual string BaseFont => this.Dict.GetNameAsString(COSName.BaseFont);

    public virtual string Name => BaseFont;

    public virtual PDFontDescriptor FontDescriptor {
        get {
            if (this.fontDescriptor == null) {
                var fd = this.Dict.GetCOSDictionary(COSName.FontDesc);
                if (fd != null) {
                    this.fontDescriptor = new PDFontDescriptor(fd);
                }
            }
            return this.fontDescriptor;
        }
    }

    public PDType0Font Parent => this.parent;

    float DefaultWidth {
        get {
            if (JavaCompat.CompareFloat(this.defaultWidth, 0) == 0) {
                var @base = this.Dict.GetDictionaryObject(COSName.Dw);
                if (@base is COSNumber) {
                    this.defaultWidth = ((COSNumber)@base).FloatValue;
                } else {
                    this.defaultWidth = 1000;
                }
            }
            return this.defaultWidth;
        }
    }

    Vector GetDefaultPositionVector(int cid) {
        return new Vector(GetWidthForCID(cid) / 2, this.dw2[0]);
    }

    float GetWidthForCID(int cid) {
        var width = JavaCompat.MapGetNullable(this.widths, cid);
        if (width == null) {
            width = DefaultWidth;
        }
        return JavaCompat.UnboxObject<float>(width);
    }

    public virtual bool HasExplicitWidth(int code) {
        return JavaCompat.MapGetNullable(this.widths, CodeToCID(code)) != null;
    }

    public virtual Vector GetPositionVector(int code) {
        var cid = CodeToCID(code);
        var v = JavaCompat.MapGet(this.positionVectors, cid);
        if (v == null) {
            var vdRange = JavaCompat
                .FindFirstOptional(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(this.displacementRanges),
                        (vdr) => vdr.RangeMatches(cid)
                    )
                )
                .OrElse(null);
            if (vdRange != null) {
                v = vdRange.PositionVector;
            } else {
                v = GetDefaultPositionVector(cid);
            }
        }
        return v;
    }

    public virtual float GetVerticalDisplacementVectorY(int code) {
        var cid = CodeToCID(code);
        var w1y = JavaCompat.MapGetNullable(this.verticalDisplacementY, cid);
        if (w1y == null) {
            var vdRange = JavaCompat
                .FindFirstOptional(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(this.displacementRanges),
                        (vdr) => vdr.RangeMatches(cid)
                    )
                )
                .OrElse(null);
            if (vdRange != null) {
                w1y = vdRange.VerticalDisplacement;
            } else {
                w1y = this.dw2[1];
            }
        }
        return JavaCompat.UnboxObject<float>(w1y);
    }

    public virtual float GetWidth(int code) {
        return GetWidthForCID(CodeToCID(code));
    }

    public virtual float AverageFontWidth {
        get {
            if (JavaCompat.CompareFloat(this.averageWidth, 0) == 0) {
                float totalWidths = 0.0F;
                int characterCount = 0;
                if (this.widths.Count > 0) {
                    foreach (var width in this.widths.Values) {
                        if (width > 0) {
                            totalWidths += width;
                            ++characterCount;
                        }
                    }
                }
                if (characterCount != 0) {
                    this.averageWidth = totalWidths / characterCount;
                }
                if (this.averageWidth <= 0 || float.IsNaN(this.averageWidth)) {
                    this.averageWidth = DefaultWidth;
                }
            }
            return this.averageWidth;
        }
    }

    public virtual PDCIDSystemInfo CIDSystemInfo {
        get {
            var cidSystemInfo = this.Dict.GetCOSDictionary(COSName.Cidsysteminfo);
            return cidSystemInfo != null
                ? new PDCIDSystemInfo(cidSystemInfo)
                : (PDCIDSystemInfo)null;
        }
    }

    public abstract int CodeToCID(int code);

    public abstract int CodeToGID(int code);

    public abstract byte[] EncodeGlyphId(int glyphId);

    public abstract byte[] Encode(int unicode);

    internal int[] ReadCIDToGIDMap() {
        int[] cid2gid = null;
        var stream = this.Dict.GetCOSStream(COSName.CidToGidMap);
        if (stream != null) {
            byte[] mapAsBytes;
            using (Stream @is = stream.CreateInputStream()) {
                mapAsBytes = IOUtils.ToByteArray(@is);
            }
            var numberOfInts = mapAsBytes.Length / 2;
            cid2gid = new int[numberOfInts];
            int offset = 0;
            for (int index = 0; index < numberOfInts; index++) {
                var gid = (mapAsBytes[offset] << 8) | mapAsBytes[offset + 1];
                cid2gid[index] = gid;
                offset += 2;
            }
        }
        return cid2gid;
    }

    internal class VerticalDisplacementRange {
        internal readonly int rangeStart = default;

        internal readonly int rangeEnd = default;

        internal readonly Vector positionVector = null;

        internal readonly float verticalDisplacment = default;

        public VerticalDisplacementRange(int start, int end, Vector vector, float displacement) {
            this.rangeStart = start;
            this.rangeEnd = end;
            this.positionVector = vector;
            this.verticalDisplacment = displacement;
        }

        public virtual bool RangeMatches(int value) {
            return value >= this.rangeStart && value <= this.rangeEnd;
        }

        public virtual Vector PositionVector => this.positionVector;

        public virtual float VerticalDisplacement => this.verticalDisplacment;
    }

    public abstract BoundingBox BoundingBox { get; }

    COSBase ICOSObjectable.COSObject => COSObject;

    public abstract Matrix FontMatrix { get; }

    public abstract float GetHeight(int code);

    public abstract Path2D GetNormalizedPath(int code);

    public abstract Path2D GetPath(int code);

    public abstract float GetWidthFromFont(int code);

    public abstract bool HasGlyph(int code);

    public abstract bool IsDamaged { get; }

    public abstract bool IsEmbedded { get; }
}
