// Mechanically translated from: org/apache/fontbox/ttf/PostScriptTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class PostScriptTable : TTFTable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PostScriptTable));

    float formatType = default;

    float italicAngle = default;

    short underlinePosition = default;

    short underlineThickness = default;

    long isFixedPitch = default;

    long minMemType42 = default;

    long maxMemType42 = default;

    long mimMemType1 = default;

    long maxMemType1 = default;

    string[] glyphNames;

    public const string TableTag = "post";

    internal PostScriptTable() : base() {
        this.glyphNames = null;
    }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.formatType = data.Read32Fixed();
        this.italicAngle = data.Read32Fixed();
        this.underlinePosition = data.ReadSignedShort();
        this.underlineThickness = data.ReadSignedShort();
        this.isFixedPitch = data.ReadUnsignedInt();
        this.minMemType42 = data.ReadUnsignedInt();
        this.maxMemType42 = data.ReadUnsignedInt();
        this.mimMemType1 = data.ReadUnsignedInt();
        this.maxMemType1 = data.ReadUnsignedInt();
        if (data.CurrentPosition == data.OriginalDataSize) {
            LOG.LogWarning("No PostScript name data is provided for the font {TtfName}", ttf.Name);
        } else {
            if (JavaCompat.CompareFloat(this.formatType, 1.0F) == 0) {
                this.glyphNames = WGL4Names.AllNames;
            } else {
                if (JavaCompat.CompareFloat(this.formatType, 2.0F) == 0) {
                    var numGlyphs = data.ReadUnsignedShort();
                    var glyphNameIndex = new int[numGlyphs];
                    this.glyphNames = new string[numGlyphs];
                    int maxIndex = int.MinValue;
                    for (int i = 0; i < numGlyphs; i++) {
                        var index = data.ReadUnsignedShort();
                        glyphNameIndex[i] = index;
                        if (index <= 32767) {
                            maxIndex = Math.Max(maxIndex, index);
                        }
                    }
                    string[] nameArray = null;
                    if (maxIndex >= WGL4Names.NumberOfMacGlyphs) {
                        nameArray = new string[(maxIndex - WGL4Names.NumberOfMacGlyphs + 1)];
                        for (int i = 0; i < nameArray.Length; i++) {
                            var numberOfChars = data.ReadUnsignedByte();
                            try {
                                nameArray[i] = data.ReadString(numberOfChars);
                            } catch (IOException ex) {
                                LOG.LogWarning(
                                    ex,
                                    "Error reading names in PostScript table at entry {I} of {Length}, setting remaining entries to .notdef",
                                    i,
                                    nameArray.Length
                                );
                                for (int j = i; j < nameArray.Length; ++j) {
                                    nameArray[j] = ".notdef";
                                }
                                break;
                            }
                        }
                    }
                    for (int i = 0; i < numGlyphs; i++) {
                        var index = glyphNameIndex[i];
                        if (index >= 0 && index < WGL4Names.NumberOfMacGlyphs) {
                            this.glyphNames[i] = WGL4Names.GetGlyphName(index);
                        } else {
                            if (index >= WGL4Names.NumberOfMacGlyphs
                                && index <= 32767
                                && nameArray != null
                            ) {
                                this.glyphNames[i] = nameArray[index - WGL4Names.NumberOfMacGlyphs];
                            } else {
                                this.glyphNames[i] = ".undefined";
                            }
                        }
                    }
                } else {
                    if (JavaCompat.CompareFloat(this.formatType, 2.5F) == 0) {
                        var glyphNameIndex = new int[ttf.NumberOfGlyphs];
                        for (int i = 0; i < glyphNameIndex.Length; i++) {
                            var offset = data.ReadSignedByte();
                            glyphNameIndex[i] = i + 1 + offset;
                        }
                        this.glyphNames = new string[glyphNameIndex.Length];
                        for (int i = 0; i < this.glyphNames.Length; i++) {
                            var index = glyphNameIndex[i];
                            if (index >= 0 && index < WGL4Names.NumberOfMacGlyphs) {
                                var name = WGL4Names.GetGlyphName(index);
                                if (name != null) {
                                    this.glyphNames[i] = name;
                                }
                            } else {
                                LOG.LogDebug(
                                    "incorrect glyph name index {Index}, valid numbers 0..{NumberOfMacGlyphs}",
                                    index,
                                    WGL4Names.NumberOfMacGlyphs
                                );
                            }
                        }
                    } else {
                        if (JavaCompat.CompareFloat(this.formatType, 3.0F) == 0) {
                            LOG.LogDebug(
                                "No PostScript name information is provided for the font {TtfName}",
                                ttf.Name
                            );
                        }
                    }
                }
            }
        }
        base.initialized = true;
    }

    public virtual float FormatType {
        get => this.formatType;
        set => this.formatType = value;
    }

    public virtual long IsFixedPitch {
        get => this.isFixedPitch;
        set => this.isFixedPitch = value;
    }

    public virtual float ItalicAngle {
        get => this.italicAngle;
        set => this.italicAngle = value;
    }

    public virtual long MaxMemType1 {
        get => this.maxMemType1;
        set => this.maxMemType1 = value;
    }

    public virtual long MaxMemType42 {
        get => this.maxMemType42;
        set => this.maxMemType42 = value;
    }

    public virtual long MinMemType1 => this.mimMemType1;

    public virtual void SetMimMemType1(long mimMemType1Value) {
        this.mimMemType1 = mimMemType1Value;
    }

    public virtual long MinMemType42 {
        get => this.minMemType42;
        set => this.minMemType42 = value;
    }

    public virtual short UnderlinePosition {
        get => this.underlinePosition;
        set => this.underlinePosition = value;
    }

    public virtual short UnderlineThickness {
        get => this.underlineThickness;
        set => this.underlineThickness = value;
    }

    public virtual string[] GlyphNames {
        get => this.glyphNames;
        set => this.glyphNames = value;
    }

    public virtual string GetName(int gid) {
        if (gid < 0 || this.glyphNames == null || gid >= this.glyphNames.Length) {
            return null;
        }
        return this.glyphNames[gid];
    }
}
