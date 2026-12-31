// Mechanically translated from: org/apache/fontbox/ttf/NamingTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class NamingTable : TTFTable {
    public const string TableTag = "name";

    /// <summary>
    /// Strings that do not overlap take no more bytes than the table. The rest is for fonts where some do.
    /// </summary>
    const int MaxStringBytesPerTableByte = 4;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(NamingTable));

    IList<NameRecord> nameRecords = null;

    /// <summary>
    /// The names by name, platform, encoding and language. Dictionaries inside each other, as in Java,
    /// take hundreds of bytes for each record that shares none of these.
    /// </summary>
    Dictionary<(int, int, int, int), string> lookupTable = null;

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
        // Any number of records can name the same bytes, so these are read once.
        var strings = new Dictionary<(int, int, int, bool), string>();
        var bytesLeft = MaxStringBytesPerTableByte * Length;
        var leftOut = 0;
        foreach (var nr in this.nameRecords) {
            if (nr.StringOffset > Length) {
                nr.String = (string)null;
                continue;
            }
            var charset = GetCharset(nr);
            // UTF16 and UTF16BE have the same code page, but only the first looks for a byte order mark.
            var key = (
                nr.StringOffset,
                nr.StringLength,
                charset.CodePage,
                ReferenceEquals(charset, JavaStandardCharsets.UTF16)
            );
            if (!strings.TryGetValue(key, out var @string)) {
                if (nr.StringLength > bytesLeft) {
                    leftOut++;
                    continue;
                }
                bytesLeft -= nr.StringLength;
                data.Seek(Offset + unchecked(2L * 3) + numberOfNameRecords * 2L * 6 + nr.StringOffset);
                @string = data.ReadString(nr.StringLength, charset);
                strings[key] = @string;
            }
            nr.String = @string;
        }
        if (leftOut > 0) {
            LOG.LogWarning(
                "Left out {Count} names of a font because its names overlap too much",
                leftOut
            );
        }
        this.lookupTable = new Dictionary<(int, int, int, int), string>(this.nameRecords.Count);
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
                        case 0:
                            charset = JavaStandardCharsets.USASCII;
                            break;
                        case 1:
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
            this.lookupTable[(nr.NameId, nr.PlatformId, nr.PlatformEncodingId, nr.LanguageId)] = nr.String;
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
        return this.lookupTable != null
            && this.lookupTable.TryGetValue(
                (nameId, platformId, encodingId, languageId),
                out var name
            )
                ? name
                : null;
    }

    public virtual IList<NameRecord> NameRecords => this.nameRecords;

    public virtual string FontFamily => this.fontFamily;

    public virtual string FontSubFamily => this.fontSubFamily;

    public virtual string PostScriptName => this.psName;
}
