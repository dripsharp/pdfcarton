// Mechanically translated from: org/apache/fontbox/ttf/GlyfCompositeDescript.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class GlyfCompositeDescript : GlyfDescript {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(GlyfCompositeDescript));

    /// <summary>The indexes of points are 16-bit numbers, also in the maxp table.</summary>
    const int MAX_POINTS = 65536;

    readonly IList<GlyfCompositeComp> components;

    // The points and contours of all components, moved and scaled. Asking the components for them
    // each time would take twice as long for every level of glyphs made of other glyphs.
    readonly List<short> xCoordinates = new List<short>();

    readonly List<short> yCoordinates = new List<short>();

    readonly List<byte> flags = new List<byte>();

    readonly List<int> endPtsOfContours = new List<int>();

    readonly int pointCount;

    readonly int contourCount;

    internal GlyfCompositeDescript(TTFDataStream bais, GlyphTable glyphTable, int level)
        : base((short)-1) {
        this.components = new List<GlyfCompositeComp>();
        GlyfCompositeComp comp;
        do {
            glyphTable.CountComponent();
            comp = new GlyfCompositeComp(bais);
            this.components.Add(comp);
        } while ((comp.Flags & GlyfCompositeComp.MoreComponents) != 0);
        if ((comp.Flags & GlyfCompositeComp.WeHaveInstructions) != 0) {
            ReadInstructions(bais, bais.ReadUnsignedShort());
        }

        IGlyphDescription last = null;
        foreach (var component in this.components) {
            component.FirstIndex = this.xCoordinates.Count;
            component.FirstContour = this.endPtsOfContours.Count;
            last = ReadDescription(glyphTable, component.GlyphIndex, level);
            if (last != null) {
                AddPoints(component, last);
            }
        }
        if (last == null) {
            // Like PDFBox, which counts up to the end of the last component.
            LOG.LogError(
                "GlyphDescription for index {GlyphIndex} is null, leaving out the whole glyph",
                comp.GlyphIndex
            );
        } else {
            this.pointCount = this.xCoordinates.Count;
            this.contourCount = this.endPtsOfContours.Count;
        }
    }

    static IGlyphDescription ReadDescription(GlyphTable glyphTable, int index, int level) {
        try {
            return glyphTable.GetGlyph(index, level)?.Description;
        } catch (IOException e) when (e is not (LimitExceededException or PageLimitException)) {
            LOG.LogError("{E}", e);
            return null;
        }
    }

    void AddPoints(GlyfCompositeComp component, IGlyphDescription description) {
        var points = description.PointCount;
        var contours = description.ContourCount;
        if (component.FirstIndex + points > MAX_POINTS || component.FirstContour + contours > MAX_POINTS) {
            throw new LimitExceededException(
                $"Composite glyph has more than {MAX_POINTS} points or contours"
            );
        }
        for (int i = 0; i < points; i++) {
            int x = description.GetXCoordinate(i);
            int y = description.GetYCoordinate(i);
            this.xCoordinates.Add((short)(component.ScaleX(x, y) + component.XTranslate));
            this.yCoordinates.Add((short)(component.ScaleY(x, y) + component.YTranslate));
            this.flags.Add(description.GetFlags(i));
        }
        for (int i = 0; i < contours; i++) {
            this.endPtsOfContours.Add(description.GetEndPtOfContours(i) + component.FirstIndex);
        }
    }

    public override int GetEndPtOfContours(int i) => ValueAt(this.endPtsOfContours, i);

    public override byte GetFlags(int i) => ValueAt(this.flags, i);

    public override short GetXCoordinate(int i) => ValueAt(this.xCoordinates, i);

    public override short GetYCoordinate(int i) => ValueAt(this.yCoordinates, i);

    static T ValueAt<T>(List<T> values, int i) => i >= 0 && i < values.Count ? values[i] : default;

    public override bool IsComposite => true;

    public override int PointCount => this.pointCount;

    public override int ContourCount => this.contourCount;

    public virtual int ComponentCount => this.components.Count;

    public virtual IList<GlyfCompositeComp> Components => JavaCompat.UnmodifiableList(this.components);
}
