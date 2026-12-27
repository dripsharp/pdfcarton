// Mechanically translated from: org/apache/fontbox/ttf/OS2WindowsMetricsTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class OS2WindowsMetricsTable : TTFTable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(OS2WindowsMetricsTable));

    public const int WeightClassThin = 100;

    public const int WeightClassUltraLight = 200;

    public const int WeightClassLight = 300;

    public const int WeightClassNormal = 400;

    public const int WeightClassMedium = 500;

    public const int WeightClassSemiBold = 600;

    public const int WeightClassBold = 700;

    public const int WeightClassExtraBold = 800;

    public const int WeightClassBlack = 900;

    public const int WidthClassUltraCondensed = 1;

    public const int WidthClassExtraCondensed = 2;

    public const int WidthClassCondensed = 3;

    public const int WidthClassSemiCondensed = 4;

    public const int WidthClassMedium = 5;

    public const int WidthClassSemiExpanded = 6;

    public const int WidthClassExpanded = 7;

    public const int WidthClassExtraExpanded = 8;

    public const int WidthClassUltraExpanded = 9;

    public const int FamilyClassNoClassification = 0;

    public const int FamilyClassOldstyleSerifs = 1;

    public const int FamilyClassTransitionalSerifs = 2;

    public const int FamilyClassModernSerifs = 3;

    public const int FamilyClassClaredonSerifs = 4;

    public const int FamilyClassSlabSerifs = 5;

    public const int FamilyClassFreeformSerifs = 7;

    public const int FamilyClassSansSerif = 8;

    public const int FamilyClassOrnamentals = 9;

    public const int FamilyClassScripts = 10;

    public const int FamilyClassSymbolic = 12;

    public const short FstypeRestricted = (short)2;

    public const short FstypePreviewAndPrint = (short)4;

    public const short FstypeEditible = (short)8;

    public const short FstypeNoSubsetting = (short)256;

    public const short FstypeBitmapOnly = (short)512;

    int version = default;

    short averageCharWidth = default;

    int weightClass = default;

    int widthClass = default;

    short fsType = default;

    short subscriptXSize = default;

    short subscriptYSize = default;

    short subscriptXOffset = default;

    short subscriptYOffset = default;

    short superscriptXSize = default;

    short superscriptYSize = default;

    short superscriptXOffset = default;

    short superscriptYOffset = default;

    short strikeoutSize = default;

    short strikeoutPosition = default;

    int familyClass = default;

    byte[] panose;

    long unicodeRange1 = default;

    long unicodeRange2 = default;

    long unicodeRange3 = default;

    long unicodeRange4 = default;

    string achVendId;

    int fsSelection = default;

    int firstCharIndex = default;

    int lastCharIndex = default;

    int typoAscender = default;

    int typoDescender = default;

    int typoLineGap = default;

    int winAscent = default;

    int winDescent = default;

    long codePageRange1;

    long codePageRange2;

    int sxHeight = default;

    int sCapHeight = default;

    int usDefaultChar = default;

    int usBreakChar = default;

    int usMaxContext = default;

    internal OS2WindowsMetricsTable() : base() {
        this.panose = new byte[10];
        this.achVendId = "XXXX";
        this.codePageRange1 = 0;
        this.codePageRange2 = 0;
    }

    public virtual string AchVendId {
        get => this.achVendId;
        set => this.achVendId = value;
    }

    public virtual short AverageCharWidth {
        get => this.averageCharWidth;
        set => this.averageCharWidth = value;
    }

    public virtual long CodePageRange1 {
        get => this.codePageRange1;
        set => this.codePageRange1 = value;
    }

    public virtual long CodePageRange2 {
        get => this.codePageRange2;
        set => this.codePageRange2 = value;
    }

    public virtual int FamilyClass {
        get => this.familyClass;
        set => this.familyClass = value;
    }

    public virtual int FirstCharIndex {
        get => this.firstCharIndex;
        set => this.firstCharIndex = value;
    }

    public virtual int FsSelection {
        get => this.fsSelection;
        set => this.fsSelection = value;
    }

    public virtual short FsType {
        get => this.fsType;
        set => this.fsType = value;
    }

    public virtual int LastCharIndex {
        get => this.lastCharIndex;
        set => this.lastCharIndex = value;
    }

    public virtual byte[] Panose {
        get => this.panose;
        set => this.panose = value;
    }

    public virtual short StrikeoutPosition {
        get => this.strikeoutPosition;
        set => this.strikeoutPosition = value;
    }

    public virtual short StrikeoutSize {
        get => this.strikeoutSize;
        set => this.strikeoutSize = value;
    }

    public virtual short SubscriptXOffset {
        get => this.subscriptXOffset;
        set => this.subscriptXOffset = value;
    }

    public virtual short SubscriptXSize {
        get => this.subscriptXSize;
        set => this.subscriptXSize = value;
    }

    public virtual short SubscriptYOffset {
        get => this.subscriptYOffset;
        set => this.subscriptYOffset = value;
    }

    public virtual short SubscriptYSize {
        get => this.subscriptYSize;
        set => this.subscriptYSize = value;
    }

    public virtual short SuperscriptXOffset {
        get => this.superscriptXOffset;
        set => this.superscriptXOffset = value;
    }

    public virtual short SuperscriptXSize {
        get => this.superscriptXSize;
        set => this.superscriptXSize = value;
    }

    public virtual short SuperscriptYOffset {
        get => this.superscriptYOffset;
        set => this.superscriptYOffset = value;
    }

    public virtual short SuperscriptYSize {
        get => this.superscriptYSize;
        set => this.superscriptYSize = value;
    }

    public virtual int TypoLineGap {
        get => this.typoLineGap;
        set => this.typoLineGap = value;
    }

    public virtual int TypoAscender {
        get => this.typoAscender;
        set => this.typoAscender = value;
    }

    public virtual int TypoDescender {
        get => this.typoDescender;
        set => this.typoDescender = value;
    }

    public virtual long UnicodeRange1 {
        get => this.unicodeRange1;
        set => this.unicodeRange1 = value;
    }

    public virtual long UnicodeRange2 {
        get => this.unicodeRange2;
        set => this.unicodeRange2 = value;
    }

    public virtual long UnicodeRange3 {
        get => this.unicodeRange3;
        set => this.unicodeRange3 = value;
    }

    public virtual long UnicodeRange4 {
        get => this.unicodeRange4;
        set => this.unicodeRange4 = value;
    }

    public virtual int Version {
        get => this.version;
        set => this.version = value;
    }

    public virtual int WeightClass {
        get => this.weightClass;
        set => this.weightClass = value;
    }

    public virtual int WidthClass {
        get => this.widthClass;
        set => this.widthClass = value;
    }

    public virtual int WinAscent {
        get => this.winAscent;
        set => this.winAscent = value;
    }

    public virtual int WinDescent {
        get => this.winDescent;
        set => this.winDescent = value;
    }

    public virtual int Height => this.sxHeight;

    public virtual int CapHeight => this.sCapHeight;

    public virtual int DefaultChar => this.usDefaultChar;

    public virtual int BreakChar => this.usBreakChar;

    public virtual int MaxContext => this.usMaxContext;

    public const string TableTag = "OS/2";

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        this.version = data.ReadUnsignedShort();
        this.averageCharWidth = data.ReadSignedShort();
        this.weightClass = data.ReadUnsignedShort();
        this.widthClass = data.ReadUnsignedShort();
        this.fsType = data.ReadSignedShort();
        this.subscriptXSize = data.ReadSignedShort();
        this.subscriptYSize = data.ReadSignedShort();
        this.subscriptXOffset = data.ReadSignedShort();
        this.subscriptYOffset = data.ReadSignedShort();
        this.superscriptXSize = data.ReadSignedShort();
        this.superscriptYSize = data.ReadSignedShort();
        this.superscriptXOffset = data.ReadSignedShort();
        this.superscriptYOffset = data.ReadSignedShort();
        this.strikeoutSize = data.ReadSignedShort();
        this.strikeoutPosition = data.ReadSignedShort();
        this.familyClass = data.ReadSignedShort();
        this.panose = data.Read(10);
        this.unicodeRange1 = data.ReadUnsignedInt();
        this.unicodeRange2 = data.ReadUnsignedInt();
        this.unicodeRange3 = data.ReadUnsignedInt();
        this.unicodeRange4 = data.ReadUnsignedInt();
        this.achVendId = data.ReadString(4);
        this.fsSelection = data.ReadUnsignedShort();
        this.firstCharIndex = data.ReadUnsignedShort();
        this.lastCharIndex = data.ReadUnsignedShort();
        try {
            this.typoAscender = data.ReadSignedShort();
            this.typoDescender = data.ReadSignedShort();
            this.typoLineGap = data.ReadSignedShort();
            this.winAscent = data.ReadUnsignedShort();
            this.winDescent = data.ReadUnsignedShort();
        } catch (EndOfStreamException) {
            LOG.LogDebug("EOF, probably some legacy TrueType font");
            base.initialized = true;
            return;
        }
        if (this.version >= 1) {
            try {
                this.codePageRange1 = data.ReadUnsignedInt();
                this.codePageRange2 = data.ReadUnsignedInt();
            } catch (EndOfStreamException ex) {
                this.version = 0;
                LOG.LogWarning(
                    ex,
                    "Could not read all expected parts of version >= 1, setting version to 0"
                );
                base.initialized = true;
                return;
            }
        }
        if (this.version >= 2) {
            try {
                this.sxHeight = data.ReadSignedShort();
                this.sCapHeight = data.ReadSignedShort();
                this.usDefaultChar = data.ReadUnsignedShort();
                this.usBreakChar = data.ReadUnsignedShort();
                this.usMaxContext = data.ReadUnsignedShort();
            } catch (EndOfStreamException ex) {
                this.version = 1;
                LOG.LogWarning(
                    ex,
                    "Could not read all expected parts of version >= 2, setting version to 1"
                );
                base.initialized = true;
                return;
            }
        }
        base.initialized = true;
    }
}
