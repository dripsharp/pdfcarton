// Mechanically translated from: org/apache/fontbox/ttf/NameRecord.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public class NameRecord {
    public const int PlatformUnicode = 0;

    public const int PlatformMacintosh = 1;

    public const int PlatformIso = 2;

    public const int PlatformWindows = 3;

    public const int EncodingUnicode10 = 0;

    public const int EncodingUnicode11 = 1;

    public const int EncodingUnicode20Bmp = 3;

    public const int EncodingUnicode20Full = 4;

    public const int LanguageUnicode = 0;

    public const int EncodingWindowsSymbol = 0;

    public const int EncodingWindowsUnicodeBmp = 1;

    public const int EncodingWindowsUnicodeUcs4 = 10;

    public const int LanguageWindowsEnUs = 1033;

    public const int EncodingMacintoshRoman = 0;

    public const int LanguageMacintoshEnglish = 0;

    public const int NameCopyright = 0;

    public const int NameFontFamilyName = 1;

    public const int NameFontSubFamilyName = 2;

    public const int NameUniqueFontId = 3;

    public const int NameFullFontName = 4;

    public const int NameVersion = 5;

    public const int NamePostscriptName = 6;

    public const int NameTrademark = 7;

    int platformId = default;

    int platformEncodingId = default;

    int languageId = default;

    int nameId = default;

    int stringLength = default;

    int stringOffset = default;

    string @string = null;

    public virtual int StringLength {
        get => this.stringLength;
        set => this.stringLength = value;
    }

    public virtual int StringOffset {
        get => this.stringOffset;
        set => this.stringOffset = value;
    }

    public virtual int LanguageId {
        get => this.languageId;
        set => this.languageId = value;
    }

    public virtual int NameId {
        get => this.nameId;
        set => this.nameId = value;
    }

    public virtual int PlatformEncodingId {
        get => this.platformEncodingId;
        set => this.platformEncodingId = value;
    }

    public virtual int PlatformId {
        get => this.platformId;
        set => this.platformId = value;
    }

    internal virtual void InitData(TrueTypeFont ttf, TTFDataStream data) {
        this.platformId = data.ReadUnsignedShort();
        this.platformEncodingId = data.ReadUnsignedShort();
        this.languageId = data.ReadUnsignedShort();
        this.nameId = data.ReadUnsignedShort();
        this.stringLength = data.ReadUnsignedShort();
        this.stringOffset = data.ReadUnsignedShort();
    }

    public override string ToString() {
        return $"platform={this.platformId} pEncoding={this.platformEncodingId} language={this.languageId} name={this.nameId} {this.@string}";
    }

    public virtual string String {
        get => this.@string;
        set => this.@string = value;
    }
}
