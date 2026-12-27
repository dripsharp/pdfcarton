// Mechanically translated from: org/apache/fontbox/ttf/HeaderTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class HeaderTable : TTFTable {
    public const string TableTag = "head";

    public const int MacStyleBold = 1;

    public const int MacStyleItalic = 2;

    float version = default;

    float fontRevision = default;

    long checkSumAdjustment = default;

    long magicNumber = default;

    int flags = default;

    int unitsPerEm = default;

    DateTimeOffset? created = null;

    DateTimeOffset? modified = null;

    short xMin = default;

    short yMin = default;

    short xMax = default;

    short yMax = default;

    int macStyle = default;

    int lowestRecPPEM = default;

    short fontDirectionHint = default;

    short indexToLocFormat = default;

    short glyphDataFormat = default;

    internal HeaderTable() : base() { }

    internal override void ReadHeaders(
        TrueTypeFont ttf,
        TTFDataStream data,
        FontHeaders outHeaders
    ) {
        data.Seek(data.CurrentPosition + 44);
        this.macStyle = data.ReadUnsignedShort();
        outHeaders.HeaderMacStyle = (int?)this.macStyle;
    }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.version = data.Read32Fixed();
        this.fontRevision = data.Read32Fixed();
        this.checkSumAdjustment = data.ReadUnsignedInt();
        this.magicNumber = data.ReadUnsignedInt();
        this.flags = data.ReadUnsignedShort();
        this.unitsPerEm = data.ReadUnsignedShort();
        this.created = data.ReadInternationalDate();
        this.modified = data.ReadInternationalDate();
        this.xMin = data.ReadSignedShort();
        this.yMin = data.ReadSignedShort();
        this.xMax = data.ReadSignedShort();
        this.yMax = data.ReadSignedShort();
        this.macStyle = data.ReadUnsignedShort();
        this.lowestRecPPEM = data.ReadUnsignedShort();
        this.fontDirectionHint = data.ReadSignedShort();
        this.indexToLocFormat = data.ReadSignedShort();
        this.glyphDataFormat = data.ReadSignedShort();
        base.initialized = true;
    }

    public virtual long CheckSumAdjustment {
        get => this.checkSumAdjustment;
        set => this.checkSumAdjustment = value;
    }

    public virtual DateTimeOffset? Created {
        get => this.created;
        set => this.created = value;
    }

    public virtual int Flags {
        get => this.flags;
        set => this.flags = value;
    }

    public virtual short FontDirectionHint {
        get => this.fontDirectionHint;
        set => this.fontDirectionHint = value;
    }

    public virtual float FontRevision {
        get => this.fontRevision;
        set => this.fontRevision = value;
    }

    public virtual short GlyphDataFormat {
        get => this.glyphDataFormat;
        set => this.glyphDataFormat = value;
    }

    public virtual short IndexToLocFormat {
        get => this.indexToLocFormat;
        set => this.indexToLocFormat = value;
    }

    public virtual int LowestRecPPEM {
        get => this.lowestRecPPEM;
        set => this.lowestRecPPEM = value;
    }

    public virtual int MacStyle {
        get => this.macStyle;
        set => this.macStyle = value;
    }

    public virtual long MagicNumber {
        get => this.magicNumber;
        set => this.magicNumber = value;
    }

    public virtual DateTimeOffset? Modified {
        get => this.modified;
        set => this.modified = value;
    }

    public virtual int UnitsPerEm {
        get => this.unitsPerEm;
        set => this.unitsPerEm = value;
    }

    public virtual float Version {
        get => this.version;
        set => this.version = value;
    }

    public virtual short XMax {
        get => this.xMax;
        set => this.xMax = value;
    }

    public virtual short XMin {
        get => this.xMin;
        set => this.xMin = value;
    }

    public virtual short YMax {
        get => this.yMax;
        set => this.yMax = value;
    }

    public virtual short YMin {
        get => this.yMin;
        set => this.yMin = value;
    }
}
