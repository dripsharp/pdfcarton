// Mechanically translated from: org/apache/fontbox/ttf/OpenTypeFont.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class OpenTypeFont : TrueTypeFont {
    bool hasPostScriptTag = default;

    internal OpenTypeFont(TTFDataStream fontData) : base(fontData) { }

    public override float Version {
        get => base.Version;
        internal set {
            this.hasPostScriptTag = JavaCompat.FloatToIntBits(value) == 1184802985;
            base.Version = value;
        }
    }

    public virtual CFFTable CFF {
        get {
            if (!this.hasPostScriptTag && !JavaCompat.MapContainsKey(base.tables, CFFTable.TableTag)) {
                throw new NotSupportedException("TTF fonts do not have a CFF table");
            }
            return (CFFTable)GetTable(CFFTable.TableTag);
        }
    }

    /// <summary>The font of <see cref="CFF"/>. Throws if the table is missing, as a damaged one does.</summary>
    internal CFFFont RequiredCFFFont =>
        CFF?.Font ?? throw new IOException("OpenType font has no 'CFF ' table");

    public override GlyphTable Glyph {
        get {
            if (this.hasPostScriptTag) {
                throw new NotSupportedException("OTF fonts do not have a glyf table");
            }
            return base.Glyph;
        }
    }

    public override Path2D GetPath(string name) {
        if (this.hasPostScriptTag && IsSupportedOTF) {
            var gid = NameToGID(name);
            return RequiredCFFFont.GetType2CharString(gid).Path;
        } else {
            return base.GetPath(name);
        }
    }

    public virtual bool IsPostScript => this.hasPostScriptTag
        || JavaCompat.MapContainsKey(base.tables, CFFTable.TableTag)
        || JavaCompat.MapContainsKey(base.tables, "CFF2");

    public virtual bool IsSupportedOTF =>
        !(this.hasPostScriptTag
            && !JavaCompat.MapContainsKey(base.tables, CFFTable.TableTag)
            && JavaCompat.MapContainsKey(base.tables, "CFF2")
        );

    public virtual bool HasLayoutTables => JavaCompat.MapContainsKey(base.tables, "BASE")
        || JavaCompat.MapContainsKey(base.tables, "GDEF")
        || JavaCompat.MapContainsKey(base.tables, "GPOS")
        || JavaCompat.MapContainsKey(base.tables, GlyphSubstitutionTable.TableTag)
        || JavaCompat.MapContainsKey(base.tables, OTLTable.TableTag);
}
