// Mechanically translated from: org/apache/fontbox/ttf/NamingTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class NamingTable : TTFTable {
    public const string TableTag = "name";

    IList<NameRecord> nameRecords = null;

    IDictionary<int, IDictionary<int, IDictionary<int, IDictionary<int, string>>>> lookupTable = null;

    string fontFamily;

    string fontSubFamily;

    string psName;

    internal NamingTable() {
        this.fontFamily = null;
        this.fontSubFamily = null;
        this.psName = null;
    }

    internal override void Read(TrueTypeFont ttf, TTFDataStream data) {
        Read(ttf, data, false);
        base.initialized = true;
    }

    internal override void ReadHeaders(
        TrueTypeFont ttf,
        TTFDataStream data,
        FontHeaders outHeaders
    ) {
        Read(ttf, data, true);
        outHeaders.Name = this.psName;
        outHeaders.SetFontFamily(this.fontFamily, this.fontSubFamily);
    }

    void Read(TrueTypeFont ttf, TTFDataStream data, bool onlyHeaders) {
        var formatSelector = data.ReadUnsignedShort();
        var numberOfNameRecords = data.ReadUnsignedShort();
        var offsetToStartOfStringStorage = data.ReadUnsignedShort();
        this.nameRecords = new List<NameRecord>(numberOfNameRecords);
        for (int i = 0; i < numberOfNameRecords; i++) {
            var nr = new NameRecord();
            nr.InitData(ttf, data);
            if (!onlyHeaders || IsUsefulForOnlyHeaders(nr)) {
                this.nameRecords.Add(nr);
            }
        }
        foreach (var nr in this.nameRecords) {
            if (nr.StringOffset > Length) {
                nr.String = (string)null;
                continue;
            }
            data.Seek(Offset + unchecked(2L * 3) + numberOfNameRecords * 2L * 6 + nr.StringOffset);
            var charset = GetCharset(nr);
            var @string = data.ReadString(nr.StringLength, charset);
            nr.String = @string;
        }
        this.lookupTable =
            JavaCompat.NewJavaDictionary<
                int,
                IDictionary<int, IDictionary<int, IDictionary<int, string>>>
            >(this.nameRecords.Count);
        FillLookupTable();
        ReadInterestingStrings();
    }

    Encoding GetCharset(NameRecord nr) {
        var platform = nr.PlatformId;
        var encoding = nr.PlatformEncodingId;
        var charset = JavaStandardCharsets.ISO88591;
        if (platform == NameRecord.PlatformWindows
            && (encoding == NameRecord.EncodingWindowsSymbol
                || encoding == NameRecord.EncodingWindowsUnicodeBmp
            )
        ) {
            charset = JavaStandardCharsets.UTF16;
        } else {
            if (platform == NameRecord.PlatformUnicode) {
                charset = JavaStandardCharsets.UTF16;
            } else {
                if (platform == NameRecord.PlatformIso) {
                    switch (encoding) {
                        case var __case_127_22_0 when __case_127_22_0 == 0:
                            charset = JavaStandardCharsets.USASCII;
                            break;
                        case var __case_130_22_0 when __case_130_22_0 == 1:
                            charset = JavaStandardCharsets.UTF16BE;
                            break;
                        default:
                            break;
                    }
                }
            }
        }
        return charset;
    }

    void FillLookupTable() {
        foreach (var nr in this.nameRecords) {
            var platformLookup = JavaCompat.ComputeIfAbsent(
                this.lookupTable,
                nr.NameId,
                (k) => JavaCompat.NewJavaDictionary<int, IDictionary<int, IDictionary<int, string>>>()
            );
            var encodingLookup = JavaCompat.ComputeIfAbsent(
                platformLookup,
                nr.PlatformId,
                (k) => JavaCompat.NewJavaDictionary<int, IDictionary<int, string>>()
            );
            var languageLookup = JavaCompat.ComputeIfAbsent(
                encodingLookup,
                nr.PlatformEncodingId,
                (k) => JavaCompat.NewJavaDictionary<int, string>(1)
            );
            languageLookup[nr.LanguageId] = nr.String;
        }
    }

    void ReadInterestingStrings() {
        this.fontFamily = GetEnglishName(NameRecord.NameFontFamilyName);
        this.fontSubFamily = GetEnglishName(NameRecord.NameFontSubFamilyName);
        this.psName = GetName(
            NameRecord.NamePostscriptName,
            NameRecord.PlatformMacintosh,
            NameRecord.EncodingMacintoshRoman,
            NameRecord.LanguageMacintoshEnglish
        );
        if (this.psName == null) {
            this.psName = GetName(
                NameRecord.NamePostscriptName,
                NameRecord.PlatformWindows,
                NameRecord.EncodingWindowsUnicodeBmp,
                NameRecord.LanguageWindowsEnUs
            );
        }
        if (this.psName != null) {
            this.psName = JavaCompat.StringTrim(this.psName);
        }
    }

    static bool IsUsefulForOnlyHeaders(NameRecord nr) {
        var nameId = nr.NameId;
        if (nameId == NameRecord.NamePostscriptName
            || nameId == NameRecord.NameFontFamilyName
            || nameId == NameRecord.NameFontSubFamilyName
        ) {
            var languageId = nr.LanguageId;
            return languageId == NameRecord.LanguageUnicode
                || languageId == NameRecord.LanguageWindowsEnUs;
        }
        return false;
    }

    string GetEnglishName(int nameId) {
        for (int i = 4; i >= 0; i--) {
            var nameUni =
                GetName(nameId, NameRecord.PlatformUnicode, i, NameRecord.LanguageUnicode);
            if (nameUni != null) {
                return nameUni;
            }
        }
        var nameWin = GetName(
            nameId,
            NameRecord.PlatformWindows,
            NameRecord.EncodingWindowsUnicodeBmp,
            NameRecord.LanguageWindowsEnUs
        );
        if (nameWin != null) {
            return nameWin;
        }
        return GetName(
            nameId,
            NameRecord.PlatformMacintosh,
            NameRecord.EncodingMacintoshRoman,
            NameRecord.LanguageMacintoshEnglish
        );
    }

    public virtual string GetName(int nameId, int platformId, int encodingId, int languageId) {
        var platforms = JavaCompat.MapGet(this.lookupTable, nameId);
        if (platforms == null) {
            return null;
        }
        var encodings = JavaCompat.MapGet(platforms, platformId);
        if (encodings == null) {
            return null;
        }
        var languages = JavaCompat.MapGet(encodings, encodingId);
        if (languages == null) {
            return null;
        }
        return JavaCompat.MapGet(languages, languageId);
    }

    public virtual IList<NameRecord> NameRecords => this.nameRecords;

    public virtual string FontFamily => this.fontFamily;

    public virtual string FontSubFamily => this.fontSubFamily;

    public virtual string PostScriptName => this.psName;
}
