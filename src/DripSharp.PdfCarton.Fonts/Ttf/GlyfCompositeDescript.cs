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

    readonly IList<GlyfCompositeComp> components;

    readonly IDictionary<int, IGlyphDescription> descriptions;

    GlyphTable glyphTable;

    bool beingResolved;

    bool resolved;

    int pointCount;

    int contourCount;

    internal GlyfCompositeDescript(TTFDataStream bais, GlyphTable glyphTable, int level)
        : base((short)-1) {
        this.components = new List<GlyfCompositeComp>();
        this.descriptions = JavaCompat.NewJavaDictionary<int, IGlyphDescription>();
        this.glyphTable = null;
        this.beingResolved = false;
        this.resolved = false;
        this.pointCount = -1;
        this.contourCount = -1;

        this.glyphTable = glyphTable;
        GlyfCompositeComp comp;
        do {
            comp = new GlyfCompositeComp(bais);
            this.components.Add(comp);
        } while ((comp.Flags & GlyfCompositeComp.MoreComponents) != 0);
        if ((comp.Flags & GlyfCompositeComp.WeHaveInstructions) != 0) {
            ReadInstructions(bais, bais.ReadUnsignedShort());
        }
        InitDescriptions(level);
    }

    public override void Resolve() {
        if (this.resolved) {
            return;
        }
        if (this.beingResolved) {
            LOG.LogError("Circular reference in GlyfCompositeDesc");
            return;
        }
        this.beingResolved = true;
        int firstIndex = 0;
        int firstContour = 0;
        foreach (var comp in this.components) {
            comp.FirstIndex = firstIndex;
            comp.FirstContour = firstContour;
            var desc = JavaCompat.MapGet(this.descriptions, comp.GlyphIndex);
            if (desc != null) {
                desc.Resolve();
                firstIndex += desc.PointCount;
                firstContour += desc.ContourCount;
            }
        }
        this.resolved = true;
        this.beingResolved = false;
    }

    public override int GetEndPtOfContours(int i) {
        var c = GetCompositeCompEndPt(i);
        if (c != null) {
            var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
            return gd.GetEndPtOfContours(i - c.FirstContour) + c.FirstIndex;
        }
        return 0;
    }

    public override byte GetFlags(int i) {
        var c = GetCompositeComp(i);
        if (c != null) {
            var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
            return gd.GetFlags(i - c.FirstIndex);
        }
        return (byte)0;
    }

    public override short GetXCoordinate(int i) {
        var c = GetCompositeComp(i);
        if (c != null) {
            var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
            var n = i - c.FirstIndex;
            int x = gd.GetXCoordinate(n);
            int y = gd.GetYCoordinate(n);
            return (short)(c.ScaleX(x, y) + c.XTranslate);
        }
        return (short)0;
    }

    public override short GetYCoordinate(int i) {
        var c = GetCompositeComp(i);
        if (c != null) {
            var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
            var n = i - c.FirstIndex;
            int x = gd.GetXCoordinate(n);
            int y = gd.GetYCoordinate(n);
            return (short)(c.ScaleY(x, y) + c.YTranslate);
        }
        return (short)0;
    }

    public override bool IsComposite => true;

    public override int PointCount {
        get {
            if (!this.resolved) {
                LOG.LogError("getPointCount called on unresolved GlyfCompositeDescript");
            }
            if (this.pointCount < 0) {
                var c = this.components[this.components.Count - 1];
                var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
                if (gd == null) {
                    LOG.LogError(
                        "GlyphDescription for index {GlyphIndex} is null, returning 0",
                        c.GlyphIndex
                    );
                    this.pointCount = 0;
                } else {
                    this.pointCount = c.FirstIndex + gd.PointCount;
                }
            }
            return this.pointCount;
        }
    }

    public override int ContourCount {
        get {
            if (!this.resolved) {
                LOG.LogError("getContourCount called on unresolved GlyfCompositeDescript");
            }
            if (this.contourCount < 0) {
                var c = this.components[this.components.Count - 1];
                var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
                if (gd == null) {
                    LOG.LogError("missing glyph description for index {GlyphIndex}", c.GlyphIndex);
                    this.contourCount = 0;
                } else {
                    this.contourCount = c.FirstContour + gd.ContourCount;
                }
            }
            return this.contourCount;
        }
    }

    public virtual int ComponentCount => this.components.Count;

    public virtual IList<GlyfCompositeComp> Components => JavaCompat.UnmodifiableList(this.components);

    GlyfCompositeComp GetCompositeComp(int i) {
        foreach (var c in this.components) {
            var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
            if (c.FirstIndex <= i && gd != null && i < c.FirstIndex + gd.PointCount) {
                return c;
            }
        }
        return null;
    }

    GlyfCompositeComp GetCompositeCompEndPt(int i) {
        foreach (var c in this.components) {
            var gd = JavaCompat.MapGet(this.descriptions, c.GlyphIndex);
            if (c.FirstContour <= i && gd != null && i < c.FirstContour + gd.ContourCount) {
                return c;
            }
        }
        return null;
    }

    void InitDescriptions(int level) {
        foreach (var component in this.components) {
            try {
                var index = component.GlyphIndex;
                var glyph = this.glyphTable.GetGlyph(index, level);
                if (glyph != null) {
                    this.descriptions[index] = glyph.Description;
                }
            } catch (IOException e) {
                LOG.LogError("{E}", e);
            }
        }
    }
}
