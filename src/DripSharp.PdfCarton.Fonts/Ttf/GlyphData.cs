// Mechanically translated from: org/apache/fontbox/ttf/GlyphData.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Util;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyphData {
    short xMin = default;

    short yMin = default;

    short xMax = default;

    short yMax = default;

    BoundingBox boundingBox = null;

    short numberOfContours = default;

    GlyfDescript glyphDescription = null;

    internal virtual void InitData(
        GlyphTable glyphTable,
        TTFDataStream data,
        int leftSideBearing,
        int level
    ) {
        this.numberOfContours = data.ReadSignedShort();
        this.xMin = data.ReadSignedShort();
        this.yMin = data.ReadSignedShort();
        this.xMax = data.ReadSignedShort();
        this.yMax = data.ReadSignedShort();
        this.boundingBox = new BoundingBox(this.xMin, this.yMin, this.xMax, this.yMax);
        if (this.numberOfContours >= 0) {
            var x0 = (short)(leftSideBearing - this.xMin);
            this.glyphDescription = new GlyfSimpleDescript(this.numberOfContours, data, x0);
        } else {
            this.glyphDescription = new GlyfCompositeDescript(data, glyphTable, level + 1);
        }
    }

    internal virtual void InitEmptyData() {
        this.glyphDescription = new GlyfSimpleDescript();
        this.boundingBox = new BoundingBox();
    }

    public virtual BoundingBox BoundingBox => this.boundingBox;

    public virtual short NumberOfContours => this.numberOfContours;

    public virtual IGlyphDescription Description => this.glyphDescription;

    public virtual Path2D Path => new GlyphRenderer(this.glyphDescription).GetPath();

    public virtual short XMaximum => this.xMax;

    public virtual short XMinimum => this.xMin;

    public virtual short YMaximum => this.yMax;

    public virtual short YMinimum => this.yMin;
}
