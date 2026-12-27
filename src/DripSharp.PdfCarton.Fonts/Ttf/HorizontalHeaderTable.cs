// Mechanically translated from: org/apache/fontbox/ttf/HorizontalHeaderTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public class HorizontalHeaderTable : TTFTable {
    public const string TableTag = "hhea";

    float version = default;

    short ascender = default;

    short descender = default;

    short lineGap = default;

    int advanceWidthMax = default;

    short minLeftSideBearing = default;

    short minRightSideBearing = default;

    short xMaxExtent = default;

    short caretSlopeRise = default;

    short caretSlopeRun = default;

    short reserved1 = default;

    short reserved2 = default;

    short reserved3 = default;

    short reserved4 = default;

    short reserved5 = default;

    short metricDataFormat = default;

    int numberOfHMetrics = default;

    internal HorizontalHeaderTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.version = data.Read32Fixed();
        this.ascender = data.ReadSignedShort();
        this.descender = data.ReadSignedShort();
        this.lineGap = data.ReadSignedShort();
        this.advanceWidthMax = data.ReadUnsignedShort();
        this.minLeftSideBearing = data.ReadSignedShort();
        this.minRightSideBearing = data.ReadSignedShort();
        this.xMaxExtent = data.ReadSignedShort();
        this.caretSlopeRise = data.ReadSignedShort();
        this.caretSlopeRun = data.ReadSignedShort();
        this.reserved1 = data.ReadSignedShort();
        this.reserved2 = data.ReadSignedShort();
        this.reserved3 = data.ReadSignedShort();
        this.reserved4 = data.ReadSignedShort();
        this.reserved5 = data.ReadSignedShort();
        this.metricDataFormat = data.ReadSignedShort();
        this.numberOfHMetrics = data.ReadUnsignedShort();
        base.initialized = true;
    }

    public virtual int AdvanceWidthMax {
        get => this.advanceWidthMax;
        set => this.advanceWidthMax = value;
    }

    public virtual short Ascender {
        get => this.ascender;
        set => this.ascender = value;
    }

    public virtual short CaretSlopeRise {
        get => this.caretSlopeRise;
        set => this.caretSlopeRise = value;
    }

    public virtual short CaretSlopeRun {
        get => this.caretSlopeRun;
        set => this.caretSlopeRun = value;
    }

    public virtual short Descender {
        get => this.descender;
        set => this.descender = value;
    }

    public virtual short LineGap {
        get => this.lineGap;
        set => this.lineGap = value;
    }

    public virtual short MetricDataFormat {
        get => this.metricDataFormat;
        set => this.metricDataFormat = value;
    }

    public virtual short MinLeftSideBearing {
        get => this.minLeftSideBearing;
        set => this.minLeftSideBearing = value;
    }

    public virtual short MinRightSideBearing {
        get => this.minRightSideBearing;
        set => this.minRightSideBearing = value;
    }

    public virtual int NumberOfHMetrics {
        get => this.numberOfHMetrics;
        set => this.numberOfHMetrics = value;
    }

    public virtual short Reserved1 {
        get => this.reserved1;
        set => this.reserved1 = value;
    }

    public virtual short Reserved2 {
        get => this.reserved2;
        set => this.reserved2 = value;
    }

    public virtual short Reserved3 {
        get => this.reserved3;
        set => this.reserved3 = value;
    }

    public virtual short Reserved4 {
        get => this.reserved4;
        set => this.reserved4 = value;
    }

    public virtual short Reserved5 {
        get => this.reserved5;
        set => this.reserved5 = value;
    }

    public virtual float Version {
        get => this.version;
        set => this.version = value;
    }

    public virtual short XMaxExtent {
        get => this.xMaxExtent;
        set => this.xMaxExtent = value;
    }
}
