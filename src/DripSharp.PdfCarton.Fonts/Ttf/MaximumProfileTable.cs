// Mechanically translated from: org/apache/fontbox/ttf/MaximumProfileTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public class MaximumProfileTable : TTFTable {
    public const string TableTag = "maxp";

    float version = default;

    int numGlyphs = default;

    int maxPoints = default;

    int maxContours = default;

    int maxCompositePoints = default;

    int maxCompositeContours = default;

    int maxZones = default;

    int maxTwilightPoints = default;

    int maxStorage = default;

    int maxFunctionDefs = default;

    int maxInstructionDefs = default;

    int maxStackElements = default;

    int maxSizeOfInstructions = default;

    int maxComponentElements = default;

    int maxComponentDepth = default;

    internal MaximumProfileTable() { }

    public virtual int MaxComponentDepth {
        get => this.maxComponentDepth;
        set => this.maxComponentDepth = value;
    }

    public virtual int MaxComponentElements {
        get => this.maxComponentElements;
        set => this.maxComponentElements = value;
    }

    public virtual int MaxCompositeContours {
        get => this.maxCompositeContours;
        set => this.maxCompositeContours = value;
    }

    public virtual int MaxCompositePoints {
        get => this.maxCompositePoints;
        set => this.maxCompositePoints = value;
    }

    public virtual int MaxContours {
        get => this.maxContours;
        set => this.maxContours = value;
    }

    public virtual int MaxFunctionDefs {
        get => this.maxFunctionDefs;
        set => this.maxFunctionDefs = value;
    }

    public virtual int MaxInstructionDefs {
        get => this.maxInstructionDefs;
        set => this.maxInstructionDefs = value;
    }

    public virtual int MaxPoints {
        get => this.maxPoints;
        set => this.maxPoints = value;
    }

    public virtual int MaxSizeOfInstructions {
        get => this.maxSizeOfInstructions;
        set => this.maxSizeOfInstructions = value;
    }

    public virtual int MaxStackElements {
        get => this.maxStackElements;
        set => this.maxStackElements = value;
    }

    public virtual int MaxStorage {
        get => this.maxStorage;
        set => this.maxStorage = value;
    }

    public virtual int MaxTwilightPoints {
        get => this.maxTwilightPoints;
        set => this.maxTwilightPoints = value;
    }

    public virtual int MaxZones {
        get => this.maxZones;
        set => this.maxZones = value;
    }

    public virtual int NumGlyphs {
        get => this.numGlyphs;
        set => this.numGlyphs = value;
    }

    public virtual float Version {
        get => this.version;
        set => this.version = value;
    }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.version = data.Read32Fixed();
        this.numGlyphs = data.ReadUnsignedShort();
        if (this.version >= 1.0F) {
            this.maxPoints = data.ReadUnsignedShort();
            this.maxContours = data.ReadUnsignedShort();
            this.maxCompositePoints = data.ReadUnsignedShort();
            this.maxCompositeContours = data.ReadUnsignedShort();
            this.maxZones = data.ReadUnsignedShort();
            this.maxTwilightPoints = data.ReadUnsignedShort();
            this.maxStorage = data.ReadUnsignedShort();
            this.maxFunctionDefs = data.ReadUnsignedShort();
            this.maxInstructionDefs = data.ReadUnsignedShort();
            this.maxStackElements = data.ReadUnsignedShort();
            this.maxSizeOfInstructions = data.ReadUnsignedShort();
            this.maxComponentElements = data.ReadUnsignedShort();
            this.maxComponentDepth = data.ReadUnsignedShort();
            if (this.maxComponentDepth == 0) {
                this.maxComponentDepth = 1;
            }
        }
        base.initialized = true;
    }
}
