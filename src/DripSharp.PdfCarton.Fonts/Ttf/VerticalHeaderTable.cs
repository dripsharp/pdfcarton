// Mechanically translated from: org/apache/fontbox/ttf/VerticalHeaderTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public class VerticalHeaderTable : TTFTable {
    public const string TableTag = "vhea";

    float version = default;

    short ascender = default;

    short descender = default;

    short lineGap = default;

    int advanceHeightMax = default;

    short minTopSideBearing = default;

    short minBottomSideBearing = default;

    short yMaxExtent = default;

    short caretSlopeRise = default;

    short caretSlopeRun = default;

    short caretOffset = default;

    short reserved1 = default;

    short reserved2 = default;

    short reserved3 = default;

    short reserved4 = default;

    short metricDataFormat = default;

    int numberOfVMetrics = default;

    internal VerticalHeaderTable() : base() { }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.version = data.Read32Fixed();
        this.ascender = data.ReadSignedShort();
        this.descender = data.ReadSignedShort();
        this.lineGap = data.ReadSignedShort();
        this.advanceHeightMax = data.ReadUnsignedShort();
        this.minTopSideBearing = data.ReadSignedShort();
        this.minBottomSideBearing = data.ReadSignedShort();
        this.yMaxExtent = data.ReadSignedShort();
        this.caretSlopeRise = data.ReadSignedShort();
        this.caretSlopeRun = data.ReadSignedShort();
        this.caretOffset = data.ReadSignedShort();
        this.reserved1 = data.ReadSignedShort();
        this.reserved2 = data.ReadSignedShort();
        this.reserved3 = data.ReadSignedShort();
        this.reserved4 = data.ReadSignedShort();
        this.metricDataFormat = data.ReadSignedShort();
        this.numberOfVMetrics = data.ReadUnsignedShort();
        base.initialized = true;
    }

    public virtual int AdvanceHeightMax => this.advanceHeightMax;

    public virtual short Ascender => this.ascender;

    public virtual short CaretSlopeRise => this.caretSlopeRise;

    public virtual short CaretSlopeRun => this.caretSlopeRun;

    public virtual short CaretOffset => this.caretOffset;

    public virtual short Descender => this.descender;

    public virtual short LineGap => this.lineGap;

    public virtual short MetricDataFormat => this.metricDataFormat;

    public virtual short MinTopSideBearing => this.minTopSideBearing;

    public virtual short MinBottomSideBearing => this.minBottomSideBearing;

    public virtual int NumberOfVMetrics => this.numberOfVMetrics;

    public virtual short Reserved1 => this.reserved1;

    public virtual short Reserved2 => this.reserved2;

    public virtual short Reserved3 => this.reserved3;

    public virtual short Reserved4 => this.reserved4;

    public virtual float Version => this.version;

    public virtual short YMaxExtent => this.yMaxExtent;
}
