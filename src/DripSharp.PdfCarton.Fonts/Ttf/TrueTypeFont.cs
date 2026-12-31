// Mechanically translated from: org/apache/fontbox/ttf/TrueTypeFont.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Ttf.Model;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TrueTypeFont : IDisposable, IFontBoxFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(TrueTypeFont));

    float version = default;

    int numberOfGlyphs = -1;

    int unitsPerEm = -1;

    bool enableGsub = true;

    protected internal readonly IDictionary<string, TTFTable> tables =
        JavaCompat.NewJavaDictionary<string, TTFTable>();

    readonly TTFDataStream data = null;

    volatile IDictionary<string, int> postScriptNames = null;

    readonly object lockReadtable = new object();

    readonly object lockPSNames = new object();

    readonly IList<string> enabledGsubFeatures = new List<string>();

    internal TrueTypeFont(TTFDataStream fontData) {
        this.data = fontData;
    }

    public virtual void Dispose() {
        this.data.Dispose();
    }

    public virtual float Version {
        get => this.version;
        internal set => this.version = value;
    }

    public virtual bool EnableGsub {
        get => this.enableGsub;
        set => this.enableGsub = value;
    }

    internal virtual void AddTable(TTFTable table) {
        this.tables[table.Tag] = table;
    }

    public virtual ICollection<TTFTable> Tables => this.tables.Values;

    public virtual IDictionary<string, TTFTable> TableMap => this.tables;

    public virtual byte[] GetTableBytes(TTFTable table) {
        lock (this.lockReadtable) {
            var currentPosition = this.data.CurrentPosition;
            this.data.Seek(table.Offset);
            var bytes = this.data.Read((int)table.Length);
            this.data.Seek(currentPosition);
            return bytes;
        }
    }

    protected internal virtual TTFTable GetTable(string tag) {
        var table = JavaCompat.MapGet(this.tables, tag);
        if (table != null && !table.Initialized) {
            ReadTable(table);
        }
        return table;
    }

    public virtual byte[] GetTableNBytes(TTFTable table, int limit) {
        lock (this.lockReadtable) {
            var currentPosition = this.data.CurrentPosition;
            this.data.Seek(table.Offset);
            var bytes = this.data.Read(Math.Min(limit, (int)table.Length));
            this.data.Seek(currentPosition);
            return bytes;
        }
    }

    public virtual NamingTable Naming => (NamingTable)GetTable(NamingTable.TableTag);

    public virtual PostScriptTable PostScript =>
        (PostScriptTable)GetTable(PostScriptTable.TableTag);

    public virtual OS2WindowsMetricsTable OS2Windows =>
        (OS2WindowsMetricsTable)GetTable(OS2WindowsMetricsTable.TableTag);

    public virtual MaximumProfileTable MaximumProfile =>
        (MaximumProfileTable)GetTable(MaximumProfileTable.TableTag);

    public virtual HeaderTable Header => (HeaderTable)GetTable(HeaderTable.TableTag);

    public virtual HorizontalHeaderTable HorizontalHeader =>
        (HorizontalHeaderTable)GetTable(HorizontalHeaderTable.TableTag);

    public virtual HorizontalMetricsTable HorizontalMetrics =>
        (HorizontalMetricsTable)GetTable(HorizontalMetricsTable.TableTag);

    public virtual IndexToLocationTable IndexToLocation =>
        (IndexToLocationTable)GetTable(IndexToLocationTable.TableTag);

    public virtual GlyphTable Glyph => (GlyphTable)GetTable(GlyphTable.TableTag);

    public virtual CmapTable Cmap => (CmapTable)GetTable(CmapTable.TableTag);

    public virtual VerticalHeaderTable VerticalHeader =>
        (VerticalHeaderTable)GetTable(VerticalHeaderTable.TableTag);

    public virtual VerticalMetricsTable VerticalMetrics =>
        (VerticalMetricsTable)GetTable(VerticalMetricsTable.TableTag);

    public virtual VerticalOriginTable VerticalOrigin =>
        (VerticalOriginTable)GetTable(VerticalOriginTable.TableTag);

    public virtual KerningTable Kerning => (KerningTable)GetTable(KerningTable.TableTag);

    public virtual GlyphSubstitutionTable Gsub =>
        (GlyphSubstitutionTable)GetTable(GlyphSubstitutionTable.TableTag);

    public virtual Stream GetOriginalData() {
        return this.data.GetOriginalData();
    }

    public virtual long OriginalDataSize => this.data.OriginalDataSize;

    internal virtual void ReadTable(TTFTable table) {
        var currentPosition = this.data.CurrentPosition;
        this.data.Seek(table.Offset);
        table.Read(this, this.data);
        this.data.Seek(currentPosition);
    }

    internal virtual void ReadTableHeaders(string tag, FontHeaders outHeaders) {
        var table = JavaCompat.MapGet(this.tables, tag);
        if (table != null) {
            var currentPosition = this.data.CurrentPosition;
            this.data.Seek(table.Offset);
            table.ReadHeaders(this, this.data, outHeaders);
            this.data.Seek(currentPosition);
        }
    }

    public virtual int NumberOfGlyphs {
        get {
            if (this.numberOfGlyphs == -1) {
                var maximumProfile = MaximumProfile;
                if (maximumProfile != null) {
                    this.numberOfGlyphs = maximumProfile.NumGlyphs;
                } else {
                    this.numberOfGlyphs = 0;
                }
            }
            return this.numberOfGlyphs;
        }
    }

    public virtual int UnitsPerEm {
        get {
            if (this.unitsPerEm == -1) {
                var header = Header;
                if (header != null) {
                    this.unitsPerEm = header.UnitsPerEm;
                } else {
                    this.unitsPerEm = 0;
                }
            }
            return this.unitsPerEm;
        }
    }

    public virtual int GetAdvanceWidth(int gid) {
        var hmtx = HorizontalMetrics;
        if (hmtx != null) {
            return hmtx.GetAdvanceWidth(gid);
        } else {
            return 250;
        }
    }

    public virtual int GetAdvanceHeight(int gid) {
        var vmtx = VerticalMetrics;
        if (vmtx != null) {
            return vmtx.GetAdvanceHeight(gid);
        } else {
            return 250;
        }
    }

    public virtual string Name {
        get {
            var namingTable = Naming;
            if (namingTable != null) {
                return namingTable.PostScriptName;
            } else {
                return null;
            }
        }
    }

    void ReadPostScriptNames() {
        var psnames = this.postScriptNames;
        if (psnames == null) {
            var post = PostScript;
            lock (this.lockPSNames) {
                psnames = this.postScriptNames;
                if (psnames == null) {
                    string[] names = post != null ? post.GlyphNames : (string[])null;
                    if (names != null) {
                        psnames = JavaCompat.NewJavaDictionary<string, int>(names.Length);
                        for (int i = 0; i < names.Length; i++) {
                            psnames[names[i]] = i;
                        }
                    } else {
                        psnames = JavaCompat.NewJavaDictionary<string, int>();
                    }
                    this.postScriptNames = psnames;
                }
            }
        }
    }

    public virtual ICmapLookup UnicodeCmapLookup => GetUnicodeCmapLookup(true);

    public virtual ICmapLookup GetUnicodeCmapLookup(bool isStrict) {
        var cmap = GetUnicodeCmapImpl(isStrict);
        if (this.enabledGsubFeatures.Count > 0) {
            var table = Gsub;
            if (table != null) {
                return new SubstitutingCmapLookup(
                    cmap,
                    table,
                    JavaCompat.UnmodifiableList(this.enabledGsubFeatures)
                );
            }
        }
        return cmap;
    }

    CmapSubtable GetUnicodeCmapImpl(bool isStrict) {
        var cmapTable = Cmap;
        if (cmapTable == null) {
            if (isStrict) {
                throw new IOException($"The TrueType font {Name} does not contain a 'cmap' table");
            } else {
                return null;
            }
        }
        var cmap =
            cmapTable.GetSubtable(CmapTable.PlatformUnicode, CmapTable.EncodingUnicode20Full);
        if (cmap == null) {
            cmap =
                cmapTable.GetSubtable(CmapTable.PlatformWindows, CmapTable.EncodingWinUnicodeFull);
        }
        if (cmap == null) {
            cmap = cmapTable.GetSubtable(CmapTable.PlatformUnicode, CmapTable.EncodingUnicode20Bmp);
        }
        if (cmap == null) {
            cmap =
                cmapTable.GetSubtable(CmapTable.PlatformWindows, CmapTable.EncodingWinUnicodeBmp);
        }
        if (cmap == null) {
            cmap = cmapTable.GetSubtable(CmapTable.PlatformWindows, CmapTable.EncodingWinSymbol);
        }
        if (cmap == null) {
            cmap = cmapTable.GetSubtable(CmapTable.PlatformUnicode, CmapTable.EncodingUnicode11);
        }
        if (cmap == null) {
            if (isStrict) {
                throw new IOException("The TrueType font does not contain a Unicode cmap");
            } else {
                if (cmapTable.Cmaps.Length > 0) {
                    cmap = cmapTable.Cmaps[0];
                }
            }
        }
        return cmap;
    }

    public virtual int NameToGID(string name) {
        ReadPostScriptNames();
        if (this.postScriptNames != null) {
            var gid = JavaCompat.MapGetNullable(this.postScriptNames, name);
            if (gid != null && gid.Value > 0 && gid.Value < MaximumProfile.NumGlyphs) {
                return JavaCompat.UnboxObject<int>(gid);
            }
        }
        var uni = ParseUniName(name);
        if (uni > -1) {
            var cmap = GetUnicodeCmapLookup(false);
            // Embedded fonts need no cmap.
            return cmap == null ? 0 : cmap.GetGlyphId(uni);
        }
        if (JavaCompat.StringMatches(name, "g\\d+")) {
            try {
                return JavaCompat.ParseInt(name.Substring(1), 10);
            } catch (JavaNumberFormatException) {
                LOG.LogWarning("Glyph name {Name} has a number that is too large", name);
            }
        }
        return 0;
    }

    public virtual IGsubData GsubData {
        get {
            if (!this.enableGsub) {
                return GsubDataStatics.NoDataFound;
            }
            var table = Gsub;
            if (table == null) {
                return GsubDataStatics.NoDataFound;
            }
            return table.GsubData;
        }
    }

    int ParseUniName(string name) {
        if (name.StartsWith("uni", StringComparison.Ordinal) && name.Length == 7) {
            var nameLength = name.Length;
            var uniStr = new StringBuilder();
            try {
                for (int chPos = 3; chPos + 4 <= nameLength; chPos += 4) {
                    var codePoint =
                        JavaCompat.ParseInt(name.Substring(chPos, chPos + 4 - chPos), 16);
                    if (codePoint <= 55295 || codePoint >= 57344) {
                        uniStr.Append((char)codePoint);
                    }
                }
                var unicode = uniStr.ToString();
                if (unicode.Length == 0) {
                    return -1;
                }
                return JavaCompat.CodePointAt(unicode, 0);
            } catch (JavaNumberFormatException) {
                return -1;
            }
        }
        return -1;
    }

    public virtual Path2D GetPath(string name) {
        var gid = NameToGID(name);
        var glyph = Glyph?.GetGlyph(gid);
        if (glyph == null) {
            return PathHelpers.CreatePath();
        } else {
            return glyph.Path;
        }
    }

    public virtual float GetWidth(string name) {
        var gid = NameToGID(name);
        return GetAdvanceWidth(gid);
    }

    public virtual bool HasGlyph(string name) {
        return NameToGID(name) != 0;
    }

    public virtual BoundingBox FontBBox {
        get {
            var headerTable = Header;
            var xMin = headerTable.XMin;
            var xMax = headerTable.XMax;
            var yMin = headerTable.YMin;
            var yMax = headerTable.YMax;
            var scale = 1000.0F / UnitsPerEm;
            return new BoundingBox(xMin * scale, yMin * scale, xMax * scale, yMax * scale);
        }
    }

    public virtual IList<IConvertible> FontMatrix {
        get {
            var scale = 1000.0F / UnitsPerEm;
            return JavaCompat.AsList<IConvertible>(0.001F * scale, 0, 0, 0.001F * scale, 0, 0);
        }
    }

    public virtual void EnableGsubFeature(string featureTag) {
        this.enabledGsubFeatures.Add(featureTag);
    }

    public virtual void DisableGsubFeature(string featureTag) {
        JavaCompat.CollectionRemove(this.enabledGsubFeatures, featureTag);
    }

    public virtual void EnableVerticalSubstitutions() {
        EnableGsubFeature("vrt2");
        EnableGsubFeature("vert");
    }

    public override string ToString() {
        try {
            var namingTable = Naming;
            if (namingTable != null) {
                return namingTable.PostScriptName;
            } else {
                return "(null)";
            }
        } catch (IOException e) {
            LOG.LogDebug(e, "Error getting the NamingTable for the font");
            return $"(null - {e.Message})";
        }
    }
}
