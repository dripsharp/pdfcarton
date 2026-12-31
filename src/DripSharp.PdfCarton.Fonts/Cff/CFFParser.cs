// Mechanically translated from: org/apache/fontbox/cff/CFFParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CFFParser {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(CFFParser));

    const string TAG_OTTO = "OTTO";

    const string TAG_TTCF = "ttcf";

    const string TAG_TTFONLY = "\u0000\u0001\u0000\u0000";

    /// <summary>
    /// INDEX data that does not overlap takes no more bytes than the font. The rest is for fonts where some does.
    /// </summary>
    const int MaxIndexBytesPerFontByte = 4;

    string[] stringIndex = null;

    /// <summary>The INDEX data read so far, by position. Any number of dictionaries can name the same one.</summary>
    Dictionary<int, byte[][]> indexes = null;

    /// <summary>The private dictionaries read so far, by position and size, with their subroutines.</summary>
    Dictionary<(int, int), IDictionary<string, object>> privateDicts = null;

    long indexBytesLeft;

    /// <summary>
    /// Starts at the length of the font, without room for overlaps: numbers take far more memory than bytes.
    /// </summary>
    long privateDictBytesLeft;

    IByteSource source = null;

    string debugFontName = null;

    public interface IByteSource {
        public byte[] GetBytes();
    }

    public virtual IList<CFFFont> Parse(byte[] bytes, IByteSource source) {
        return Parse(bytes, source, int.MaxValue);
    }

    public virtual IList<CFFFont> Parse(IRandomAccessRead randomAccessRead) {
        return Parse(randomAccessRead, int.MaxValue);
    }

    /// <summary>
    /// Reads only the first font, for fonts in a PDF or an OpenType font, which hold one.
    /// </summary>
    internal CFFFont ParseFirst(byte[] bytes, IByteSource source) => Parse(bytes, source, 1)[0];

    /// <inheritdoc cref="ParseFirst(byte[], IByteSource)"/>
    internal CFFFont ParseFirst(IRandomAccessRead randomAccessRead) =>
        Parse(randomAccessRead, 1)[0];

    IList<CFFFont> Parse(byte[] bytes, IByteSource source, int maxFonts) {
        this.source = source;
        return Parse(new DataInputByteArray(bytes), maxFonts);
    }

    IList<CFFFont> Parse(IRandomAccessRead randomAccessRead, int maxFonts) {
        var bytes = new byte[(int)randomAccessRead.Length];
        randomAccessRead.Seek(0);
        var remainingBytes = bytes.Length;
        int amountRead;
        while ((amountRead =
                    randomAccessRead.Read(bytes, bytes.Length - remainingBytes, remainingBytes)
            ) > 0
        ) {
            remainingBytes -= amountRead;
        }
        randomAccessRead.Seek(0);
        this.source = new CFFBytesource(bytes);
        return Parse(new DataInputRandomAccessRead(randomAccessRead), maxFonts);
    }

    public virtual void ParseFirstSubFontROS(
        IRandomAccessRead randomAccessRead,
        FontHeaders outHeaders
    ) {
        try {
            ReadFirstSubFontROS(randomAccessRead, outHeaders);
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException($"Damaged CFF font: {e.Message}", e);
        }
    }

    void ReadFirstSubFontROS(IRandomAccessRead randomAccessRead, FontHeaders outHeaders) {
        randomAccessRead.Seek(0);
        IDataInput input = new DataInputRandomAccessRead(randomAccessRead);
        input = SkipHeader(input);
        var nameIndex = ReadStringIndexData(input);
        if (nameIndex.Length == 0) {
            outHeaders.Error = "Name index missing in CFF font";
            return;
        }
        var topDictIndex = ReadIndexData(input);
        if (topDictIndex.Length == 0) {
            outHeaders.Error = "Top DICT INDEX missing in CFF font";
            return;
        }
        this.stringIndex = ReadStringIndexData(input);
        var topDictInput = new DataInputByteArray(topDictIndex[0]);
        var topDict = ReadDictData(topDictInput);
        var syntheticBaseEntry = topDict.GetEntry("SyntheticBase");
        if (syntheticBaseEntry != null) {
            outHeaders.Error = "Synthetic Fonts are not supported";
            return;
        }
        var cffCIDFont = ParseROS(topDict);
        if (cffCIDFont != null) {
            outHeaders.SetOtfROS(cffCIDFont.Registry, cffCIDFont.Ordering, cffCIDFont.Supplement);
        }
    }

    IDataInput SkipHeader(IDataInput input) {
        var firstTag = ReadTagName(input);
        switch (firstTag) {
            case TAG_OTTO:
                input = CreateTaggedCFFDataInput(input);
                break;
            case TAG_TTCF:
                throw new IOException("True Type Collection fonts are not supported.");
            case TAG_TTFONLY:
                throw new IOException("OpenType fonts containing a true type font are not supported.");
            default:
                input.Position = 0;
                break;
        }
        var header = ReadHeader(input);
        return input;
    }

    IList<CFFFont> Parse(IDataInput input, int maxFonts) {
        try {
            return ParseFonts(input, maxFonts);
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException($"Damaged CFF font: {e.Message}", e);
        }
    }

    IList<CFFFont> ParseFonts(IDataInput input, int maxFonts) {
        input = SkipHeader(input);
        this.indexes = new Dictionary<int, byte[][]>();
        this.privateDicts = new Dictionary<(int, int), IDictionary<string, object>>();
        this.indexBytesLeft = (long)MaxIndexBytesPerFontByte * input.Length;
        this.privateDictBytesLeft = input.Length;
        var nameIndex = ReadStringIndexData(input);
        if (nameIndex.Length == 0) {
            throw new IOException("Name index missing in CFF font");
        }
        var topDictIndex = ReadIndexData(input);
        if (topDictIndex.Length == 0) {
            throw new IOException("Top DICT INDEX missing in CFF font");
        }
        this.stringIndex = ReadStringIndexData(input);
        var globalSubrIndex = ReadIndexData(input);
        var count = Math.Min(nameIndex.Length, maxFonts);
        IList<CFFFont> fonts = new List<CFFFont>(count);
        for (int i = 0; i < count; i++) {
            var font = ParseFont(input, nameIndex[i], topDictIndex[i]);
            font.SetGlobalSubrIndex(globalSubrIndex);
            font.SetData(this.source);
            fonts.Add(font);
        }
        return fonts;
    }

    IDataInput CreateTaggedCFFDataInput(IDataInput input) {
        var numTables = input.ReadShort();
        var searchRange = input.ReadShort();
        var entrySelector = input.ReadShort();
        var rangeShift = input.ReadShort();
        for (int q = 0; q < numTables; q++) {
            var tagName = ReadTagName(input);
            var checksum = ReadLong(input);
            var offset = ReadLong(input);
            var length = ReadLong(input);
            if ("CFF " == tagName) {
                input.Position = (int)offset;
                var bytes2 = input.ReadBytes((int)length);
                return new DataInputByteArray(bytes2);
            }
        }
        throw new IOException("CFF tag not found in this OpenType font.");
    }

    static string ReadTagName(IDataInput input) {
        var b = input.ReadBytes(4);
        return JavaCompat.NewString(b, JavaStandardCharsets.ISO88591);
    }

    static long ReadLong(IDataInput input) {
        return (input.ReadUnsignedShort() << 16) | input.ReadUnsignedShort();
    }

    static int ReadOffSize(IDataInput input) {
        var offSize = input.ReadUnsignedByte();
        if (offSize < 1 || offSize > 4) {
            throw new IOException(
                $"Illegal (< 1 or > 4) offSize value {offSize} in CFF font at position {input.Position - 1}"
            );
        }
        return offSize;
    }

    static Header ReadHeader(IDataInput input) {
        var major = input.ReadUnsignedByte();
        var minor = input.ReadUnsignedByte();
        var hdrSize = input.ReadUnsignedByte();
        var offSize = ReadOffSize(input);
        return new Header(major, minor, hdrSize, offSize);
    }

    static int[] ReadIndexDataOffsets(IDataInput input) {
        var count = input.ReadUnsignedShort();
        if (count == 0) {
            return new int[0];
        }
        var offSize = ReadOffSize(input);
        var offsets = new int[(count + 1)];
        for (int i = 0; i <= count; i++) {
            var offset = input.ReadOffset(offSize);
            // The lengths of the items come from the offsets, so none is longer than the font.
            if (offset < 0 || offset > input.Length) {
                throw new IOException($"illegal offset value {offset} in CFF font");
            }
            offsets[i] = offset;
        }
        return offsets;
    }

    byte[][] ReadIndexDataAt(IDataInput input, int position) {
        if (!this.indexes.TryGetValue(position, out var data)) {
            input.Position = position;
            var offsets = ReadIndexDataOffsets(input);
            if (offsets.Length > 0) {
                Count(
                    ref this.indexBytesLeft,
                    (long)input.Position - position + offsets[offsets.Length - 1] - offsets[0]
                );
            }
            data = ReadIndexData(input, offsets);
            this.indexes[position] = data;
        }
        return data;
    }

    static void Count(ref long bytesLeft, long bytes) {
        bytesLeft -= Math.Max(0, bytes);
        if (bytesLeft < 0) {
            throw new IOException("Data of the CFF font overlaps too much");
        }
    }

    static byte[][] ReadIndexData(IDataInput input) =>
        ReadIndexData(input, ReadIndexDataOffsets(input));

    static byte[][] ReadIndexData(IDataInput input, int[] offsets) {
        if (offsets.Length == 0) {
            return new byte[0][];
        }
        var count = offsets.Length - 1;
        var indexDataValues = new byte[count][];
        for (int i = 0; i < count; i++) {
            var length = offsets[i + 1] - offsets[i];
            indexDataValues[i] = input.ReadBytes(length);
        }
        return indexDataValues;
    }

    static string[] ReadStringIndexData(IDataInput input) {
        var offsets = ReadIndexDataOffsets(input);
        if (offsets.Length == 0) {
            return new string[0];
        }
        var count = offsets.Length - 1;
        var indexDataValues = new string[count];
        for (int i = 0; i < count; i++) {
            var length = offsets[i + 1] - offsets[i];
            if (length < 0) {
                throw new IOException(
                    $"Negative index data length + {length} at {i}: offsets[{i + 1}]={offsets[i
          + 1]}, offsets[{i}]={offsets[i]}"
                );
            }
            indexDataValues[i] =
                JavaCompat.NewString(input.ReadBytes(length), JavaStandardCharsets.ISO88591);
        }
        return indexDataValues;
    }

    static DictData ReadDictData(IDataInput input) {
        var dict = new DictData();
        while (input.HasRemaining) {
            dict.Add(ReadEntry(input));
        }
        return dict;
    }

    static DictData ReadDictData(IDataInput input, int offset, int dictSize) {
        var dict = new DictData();
        if (dictSize > 0) {
            input.Position = offset;
            var endPosition = offset + dictSize;
            while (input.Position < endPosition) {
                dict.Add(ReadEntry(input));
            }
        }
        return dict;
    }

    static DictData.Entry ReadEntry(IDataInput input) {
        var entry = new DictData.Entry();
        while (true) {
            var b0 = input.ReadUnsignedByte();
            if (b0 >= 0 && b0 <= 21) {
                entry.operatorName = ReadOperator(input, b0);
                break;
            } else {
                if (b0 == 28 || b0 == 29) {
                    entry.AddOperand(ReadIntegerNumber(input, b0));
                } else {
                    if (b0 == 30) {
                        entry.AddOperand(ReadRealNumber(input));
                    } else {
                        if (b0 >= 32 && b0 <= 254) {
                            entry.AddOperand(ReadIntegerNumber(input, b0));
                        } else {
                            throw new IOException($"invalid DICT data b0 byte: {b0}");
                        }
                    }
                }
            }
        }
        return entry;
    }

    static string ReadOperator(IDataInput input, int b0) {
        if (b0 == 12) {
            var b1 = input.ReadUnsignedByte();
            return CFFOperator.GetOperator(b0, b1);
        }
        return CFFOperator.GetOperator(b0);
    }

    static int? ReadIntegerNumber(IDataInput input, int b0) {
        if (b0 == 28) {
            return (int)input.ReadShort();
        } else {
            if (b0 == 29) {
                return input.ReadInt();
            } else {
                if (b0 >= 32 && b0 <= 246) {
                    return b0 - 139;
                } else {
                    if (b0 >= 247 && b0 <= 250) {
                        var b1 = input.ReadUnsignedByte();
                        return (b0 - 247) * 256 + b1 + 108;
                    } else {
                        if (b0 >= 251 && b0 <= 254) {
                            var b1 = input.ReadUnsignedByte();
                            return -(b0 - 251) * 256 - b1 - 108;
                        } else {
                            throw new ArgumentException();
                        }
                    }
                }
            }
        }
    }

    static double? ReadRealNumber(IDataInput input) {
        var sb = new StringBuilder();
        bool done = false;
        bool exponentMissing = false;
        bool hasExponent = false;
        var nibbles = new int[2];
        while (!done) {
            var b = input.ReadUnsignedByte();
            nibbles[0] = b / 16;
            nibbles[1] = b % 16;
            foreach (var nibble in nibbles) {
                switch (nibble) {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                        sb.Append(nibble);
                        exponentMissing = false;
                        break;
                    case 10:
                        sb.Append('.');
                        break;
                    case 11:
                        if (hasExponent) {
                            LOG.LogWarning("duplicate 'E' ignored after {Sb}", sb);
                            break;
                        }
                        sb.Append('E');
                        exponentMissing = true;
                        hasExponent = true;
                        break;
                    case 12:
                        if (hasExponent) {
                            LOG.LogWarning("duplicate 'E-' ignored after {Sb}", sb);
                            break;
                        }
                        sb.Append("E-");
                        exponentMissing = true;
                        hasExponent = true;
                        break;
                    case 13:
                        break;
                    case 14:
                        sb.Append('-');
                        break;
                    case 15:
                        done = true;
                        break;
                    default:
                        throw new ArgumentException($"illegal nibble {nibble}");
                }
            }
        }
        if (exponentMissing) {
            sb.Append('0');
        }
        if (sb.Length == 0) {
            return 0.0D;
        }
        try {
            return JavaCompat.ParseDouble(sb.ToString());
        } catch (JavaNumberFormatException ex) {
            throw new IOException(null, ex);
        }
    }

    CFFCIDFont ParseROS(DictData topDict) {
        var rosEntry = topDict.GetEntry("ROS");
        if (rosEntry != null) {
            if (rosEntry.Count < 3) {
                throw new IOException("ROS entry must have 3 elements");
            }
            var cffCIDFont = new CFFCIDFont();
            cffCIDFont.Registry = ReadString(JavaCompat.NumberIntValue(rosEntry.GetNumber(0)));
            cffCIDFont.Ordering = ReadString(JavaCompat.NumberIntValue(rosEntry.GetNumber(1)));
            cffCIDFont.Supplement = JavaCompat.NumberIntValue(rosEntry.GetNumber(2));
            return cffCIDFont;
        }
        return null;
    }

    CFFFont ParseFont(IDataInput input, string name, byte[] topDictIndex) {
        var topDictInput = new DataInputByteArray(topDictIndex);
        var topDict = ReadDictData(topDictInput);
        var syntheticBaseEntry = topDict.GetEntry("SyntheticBase");
        if (syntheticBaseEntry != null) {
            throw new IOException("Synthetic Fonts are not supported");
        }
        CFFFont font;
        var cffCIDFont = ParseROS(topDict);
        var isCIDFont = cffCIDFont != null;
        if (cffCIDFont != null) {
            font = cffCIDFont;
        } else {
            font = new CFFType1Font();
        }
        this.debugFontName = name;
        font.Name = name;
        font.AddValueToTopDict("version", GetString(topDict, "version"));
        font.AddValueToTopDict("Notice", GetString(topDict, "Notice"));
        font.AddValueToTopDict("Copyright", GetString(topDict, "Copyright"));
        font.AddValueToTopDict("FullName", GetString(topDict, "FullName"));
        font.AddValueToTopDict("FamilyName", GetString(topDict, "FamilyName"));
        font.AddValueToTopDict("Weight", GetString(topDict, "Weight"));
        font.AddValueToTopDict("isFixedPitch", topDict.GetBoolean("isFixedPitch", false));
        font.AddValueToTopDict("ItalicAngle", topDict.GetNumber("ItalicAngle", 0));
        font.AddValueToTopDict("UnderlinePosition", topDict.GetNumber("UnderlinePosition", -100));
        font.AddValueToTopDict("UnderlineThickness", topDict.GetNumber("UnderlineThickness", 50));
        font.AddValueToTopDict("PaintType", topDict.GetNumber("PaintType", 0));
        font.AddValueToTopDict("CharstringType", topDict.GetNumber("CharstringType", 2));
        font.AddValueToTopDict(
            "FontMatrix",
            topDict.GetArray(
                "FontMatrix",
                JavaCompat.AsList<IConvertible>(0.001D, 0, 0, 0.001D, 0, 0)
            )
        );
        font.AddValueToTopDict("UniqueID", topDict.GetNumber("UniqueID", (IConvertible)null));
        font.AddValueToTopDict(
            "FontBBox",
            topDict.GetArray("FontBBox", JavaCompat.AsList<IConvertible>(0, 0, 0, 0))
        );
        font.AddValueToTopDict("StrokeWidth", topDict.GetNumber("StrokeWidth", 0));
        font.AddValueToTopDict("XUID", topDict.GetArray("XUID", (IList<IConvertible>)null));
        var charStringsEntry = topDict.GetEntry("CharStrings");
        if (charStringsEntry == null || !charStringsEntry.HasOperands) {
            throw new IOException("CharStrings is missing or empty");
        }
        var charStringsOffset = JavaCompat.NumberIntValue(charStringsEntry.GetNumber(0));
        var charStringsIndex = ReadIndexDataAt(input, charStringsOffset);
        var charsetEntry = topDict.GetEntry("charset");
        ICFFCharset charset;
        if (charsetEntry != null && charsetEntry.HasOperands) {
            var charsetId = JavaCompat.NumberIntValue(charsetEntry.GetNumber(0));
            if (!isCIDFont && charsetId == 0) {
                charset = CFFISOAdobeCharset.Instance;
            } else {
                if (!isCIDFont && charsetId == 1) {
                    charset = CFFExpertCharset.Instance;
                } else {
                    if (!isCIDFont && charsetId == 2) {
                        charset = CFFExpertSubsetCharset.Instance;
                    } else {
                        if (charStringsIndex.Length > 0) {
                            input.Position = charsetId;
                            charset = ReadCharset(input, charStringsIndex.Length, isCIDFont);
                        } else {
                            LOG.LogDebug(
                                "Couldn't read CharStrings index - returning empty charset instead"
                            );
                            charset = new EmptyCharsetType1();
                        }
                    }
                }
            }
        } else {
            if (isCIDFont) {
                charset = new EmptyCharsetCID(charStringsIndex.Length);
            } else {
                charset = CFFISOAdobeCharset.Instance;
            }
        }
        font.Charset = charset;
        font.CharStrings = charStringsIndex;
        if (isCIDFont) {
            int numEntries = 0;
            if (charStringsIndex.Length == 0) {
                LOG.LogDebug(
                    "Couldn't read CharStrings index - parsing CIDFontDicts with number of char strings set to 0"
                );
            } else {
                numEntries = charStringsIndex.Length;
            }
            ParseCIDFontDicts(input, topDict, (CFFCIDFont)font, numEntries);
            var fontDicts = ((CFFCIDFont)font).FontDicts;
            IList<IConvertible> privMatrix = null;
            if (fontDicts.Count > 0) {
                privMatrix = JavaCompat.CastList<IConvertible>(
                    JavaCompat.MapGetOrDefault(fontDicts[0], "FontMatrix", (object)null)
                );
            }
            var matrix = topDict.GetArray("FontMatrix", (IList<IConvertible>)null);
            if (matrix == null) {
                if (privMatrix != null) {
                    font.AddValueToTopDict("FontMatrix", privMatrix);
                } else {
                    font.AddValueToTopDict(
                        "FontMatrix",
                        topDict.GetArray(
                            "FontMatrix",
                            JavaCompat.AsList<IConvertible>(0.001D, 0.0D, 0.0D, 0.001D, 0.0D, 0.0D)
                        )
                    );
                }
            } else {
                if (privMatrix != null) {
                    ConcatenateMatrix(matrix, privMatrix);
                }
            }
        } else {
            ParseType1Dicts(input, topDict, (CFFType1Font)font, charset);
        }
        return font;
    }

    void ConcatenateMatrix(IList<IConvertible> matrixDest, IList<IConvertible> matrixConcat) {
        var a1 = Convert.ToDouble(matrixDest[0], CultureInfo.InvariantCulture);
        var b1 = Convert.ToDouble(matrixDest[1], CultureInfo.InvariantCulture);
        var c1 = Convert.ToDouble(matrixDest[2], CultureInfo.InvariantCulture);
        var d1 = Convert.ToDouble(matrixDest[3], CultureInfo.InvariantCulture);
        var x1 = Convert.ToDouble(matrixDest[4], CultureInfo.InvariantCulture);
        var y1 = Convert.ToDouble(matrixDest[5], CultureInfo.InvariantCulture);
        var a2 = Convert.ToDouble(matrixConcat[0], CultureInfo.InvariantCulture);
        var b2 = Convert.ToDouble(matrixConcat[1], CultureInfo.InvariantCulture);
        var c2 = Convert.ToDouble(matrixConcat[2], CultureInfo.InvariantCulture);
        var d2 = Convert.ToDouble(matrixConcat[3], CultureInfo.InvariantCulture);
        var x2 = Convert.ToDouble(matrixConcat[4], CultureInfo.InvariantCulture);
        var y2 = Convert.ToDouble(matrixConcat[5], CultureInfo.InvariantCulture);
        matrixDest[0] = a1 * a2 + b1 * c2;
        matrixDest[1] = a1 * b2 + b1 * d1;
        matrixDest[2] = c1 * a2 + d1 * c2;
        matrixDest[3] = c1 * b2 + d1 * d2;
        matrixDest[4] = x1 * a2 + y1 * c2 + x2;
        matrixDest[5] = x1 * b2 + y1 * d2 + y2;
    }

    void ParseCIDFontDicts(
        IDataInput input,
        DictData topDict,
        CFFCIDFont font,
        int nrOfcharStrings
    ) {
        var fdArrayEntry = topDict.GetEntry("FDArray");
        if (fdArrayEntry == null || !fdArrayEntry.HasOperands) {
            throw new IOException("FDArray is missing for a CIDKeyed Font.");
        }
        var fontDictOffset = JavaCompat.NumberIntValue(fdArrayEntry.GetNumber(0));
        var fdIndex = ReadIndexDataAt(input, fontDictOffset);
        if (fdIndex.Length == 0) {
            throw new IOException("Font dict index is missing for a CIDKeyed Font");
        }
        IList<IDictionary<string, object>> privateDictionaries = new List<IDictionary<string, object>>();
        IList<IDictionary<string, object>> fontDictionaries = new List<IDictionary<string, object>>();
        bool privateDictPopulated = false;
        foreach (var bytes in fdIndex) {
            var fontDictInput = new DataInputByteArray(bytes);
            var fontDict = ReadDictData(fontDictInput);
            IDictionary<string, object> fontDictMap = new JavaLinkedHashMap<string, object>(4);
            fontDictMap["FontName"] = GetString(fontDict, "FontName");
            fontDictMap["FontType"] = fontDict.GetNumber("FontType", 0);
            fontDictMap["FontBBox"] = fontDict.GetArray("FontBBox", (IList<IConvertible>)null);
            fontDictMap["FontMatrix"] = fontDict.GetArray("FontMatrix", (IList<IConvertible>)null);
            fontDictionaries.Add(fontDictMap);
            var privateEntry = fontDict.GetEntry("Private");
            if (privateEntry == null || privateEntry.Count < 2) {
                privateDictionaries.Add(JavaCompat.NewJavaDictionary<string, object>());
                continue;
            }
            var privateOffset = JavaCompat.NumberIntValue(privateEntry.GetNumber(1));
            var privateSize = JavaCompat.NumberIntValue(privateEntry.GetNumber(0));
            privateDictPopulated = true;
            privateDictionaries.Add(ReadPrivateDictAt(input, privateOffset, privateSize));
        }
        if (!privateDictPopulated) {
            throw new IOException("Font DICT invalid without \"Private\" entry");
        }
        var fdSelectEntry = topDict.GetEntry("FDSelect");
        if (fdSelectEntry == null || !fdSelectEntry.HasOperands) {
            throw new IOException("FDSelect is missing or empty");
        }
        var fdSelectPos = JavaCompat.NumberIntValue(fdSelectEntry.GetNumber(0));
        input.Position = fdSelectPos;
        var fdSelect = ReadFDSelect(input, nrOfcharStrings);
        font.SetFontDict(fontDictionaries);
        font.SetPrivDict(privateDictionaries);
        font.FdSelect = fdSelect;
    }

    IDictionary<string, object> ReadPrivateDictAt(IDataInput input, int offset, int size) {
        if (!this.privateDicts.TryGetValue((offset, size), out var privDict)) {
            Count(ref this.privateDictBytesLeft, size);
            var privateDict = ReadDictData(input, offset, size);
            if (size > 0) {
                // The last entry can go on after the declared end, up to the end of the font.
                Count(ref this.privateDictBytesLeft, (long)input.Position - offset - size);
            }
            privDict = ReadPrivateDict(privateDict);
            var localSubrOffset = privateDict.GetNumber("Subrs", 0);
            if (localSubrOffset is int && JavaCompat.UnboxObject<int>((int)localSubrOffset) > 0) {
                privDict["Subrs"] = ReadIndexDataAt(
                    input,
                    offset + JavaCompat.UnboxObject<int>((int)localSubrOffset)
                );
            }
            this.privateDicts[(offset, size)] = privDict;
        }
        return privDict;
    }

    IDictionary<string, object> ReadPrivateDict(DictData privateDict) {
        IDictionary<string, object> privDict = new JavaLinkedHashMap<string, object>(17);
        privDict["BlueValues"] = privateDict.GetDelta("BlueValues", (IList<IConvertible>)null);
        privDict["OtherBlues"] = privateDict.GetDelta("OtherBlues", (IList<IConvertible>)null);
        privDict["FamilyBlues"] = privateDict.GetDelta("FamilyBlues", (IList<IConvertible>)null);
        privDict["FamilyOtherBlues"] =
            privateDict.GetDelta("FamilyOtherBlues", (IList<IConvertible>)null);
        privDict["BlueScale"] = privateDict.GetNumber("BlueScale", 0.039625D);
        privDict["BlueShift"] = privateDict.GetNumber("BlueShift", 7);
        privDict["BlueFuzz"] = privateDict.GetNumber("BlueFuzz", 1);
        privDict["StdHW"] = privateDict.GetNumber("StdHW", (IConvertible)null);
        privDict["StdVW"] = privateDict.GetNumber("StdVW", (IConvertible)null);
        privDict["StemSnapH"] = privateDict.GetDelta("StemSnapH", (IList<IConvertible>)null);
        privDict["StemSnapV"] = privateDict.GetDelta("StemSnapV", (IList<IConvertible>)null);
        privDict["ForceBold"] = privateDict.GetBoolean("ForceBold", false).Value;
        privDict["LanguageGroup"] = privateDict.GetNumber("LanguageGroup", 0);
        privDict["ExpansionFactor"] = privateDict.GetNumber("ExpansionFactor", 0.06D);
        privDict["initialRandomSeed"] = privateDict.GetNumber("initialRandomSeed", 0);
        privDict["defaultWidthX"] = privateDict.GetNumber("defaultWidthX", 0);
        privDict["nominalWidthX"] = privateDict.GetNumber("nominalWidthX", 0);
        return privDict;
    }

    void ParseType1Dicts(
        IDataInput input,
        DictData topDict,
        CFFType1Font font,
        ICFFCharset charset
    ) {
        var encodingEntry = topDict.GetEntry("Encoding");
        CFFEncoding encoding;
        int encodingId = encodingEntry != null && encodingEntry.HasOperands
            ? JavaCompat.NumberIntValue(encodingEntry.GetNumber(0))
            : 0;
        switch (encodingId) {
            case 0:
                encoding = CFFStandardEncoding.Instance;
                break;
            case 1:
                encoding = CFFExpertEncoding.Instance;
                break;
            default:
                input.Position = encodingId;
                encoding = ReadEncoding(input, charset);
                break;
        }
        font.Encoding = encoding;
        var privateEntry = topDict.GetEntry("Private");
        if (privateEntry == null || privateEntry.Count < 2) {
            throw new IOException($"Private dictionary entry missing for font {font.Name}");
        }
        var privateOffset = JavaCompat.NumberIntValue(privateEntry.GetNumber(1));
        var privateSize = JavaCompat.NumberIntValue(privateEntry.GetNumber(0));
        var privDict = ReadPrivateDictAt(input, privateOffset, privateSize);
        JavaCompat.ForEach(privDict, font.AddToPrivateDict);
    }

    string ReadString(int index) {
        if (index < 0) {
            throw new IOException("Invalid negative index when reading a string");
        }
        if (index <= 390) {
            return CFFStandardString.GetName(index);
        }
        if (this.stringIndex != null && index - 391 < this.stringIndex.Length) {
            return this.stringIndex[index - 391];
        }
        return $"SID{index}";
    }

    string GetString(DictData dict, string name) {
        var entry = dict.GetEntry(name);
        return entry != null && entry.HasOperands
            ? ReadString(JavaCompat.NumberIntValue(entry.GetNumber(0)))
            : (string)null;
    }

    CFFEncoding ReadEncoding(IDataInput dataInput, ICFFCharset charset) {
        var format = dataInput.ReadUnsignedByte();
        var baseFormat = format & 127;
        switch (baseFormat) {
            case 0:
                return ReadFormat0Encoding(dataInput, charset, format);
            case 1:
                return ReadFormat1Encoding(dataInput, charset, format);
            default:
                throw new IOException($"Invalid encoding base format {baseFormat}");
        }
    }

    Format0Encoding ReadFormat0Encoding(IDataInput dataInput, ICFFCharset charset, int format) {
        var encoding = new Format0Encoding(dataInput.ReadUnsignedByte());
        encoding.Add(0, 0, ".notdef");
        for (int gid = 1; gid <= encoding.nCodes; gid++) {
            var code = dataInput.ReadUnsignedByte();
            var sid = charset.GetSIDForGID(gid);
            encoding.Add(code, sid, ReadString(sid));
        }
        if ((format & 128) != 0) {
            ReadSupplement(dataInput, encoding);
        }
        return encoding;
    }

    Format1Encoding ReadFormat1Encoding(IDataInput dataInput, ICFFCharset charset, int format) {
        var encoding = new Format1Encoding(dataInput.ReadUnsignedByte());
        encoding.Add(0, 0, ".notdef");
        int gid = 1;
        for (int i = 0; i < encoding.nRanges; i++) {
            var rangeFirst = dataInput.ReadUnsignedByte();
            var rangeLeft = dataInput.ReadUnsignedByte();
            for (int j = 0; j <= rangeLeft; j++) {
                var sid = charset.GetSIDForGID(gid);
                encoding.Add(rangeFirst + j, sid, ReadString(sid));
                gid++;
            }
        }
        if ((format & 128) != 0) {
            ReadSupplement(dataInput, encoding);
        }
        return encoding;
    }

    void ReadSupplement(IDataInput dataInput, CFFBuiltInEncoding encoding) {
        var nSups = dataInput.ReadUnsignedByte();
        var supplement = new CFFBuiltInEncoding.Supplement[nSups];
        encoding.supplement = supplement;
        for (int i = 0; i < nSups; i++) {
            var code = dataInput.ReadUnsignedByte();
            var sid = dataInput.ReadUnsignedShort();
            supplement[i] = new CFFBuiltInEncoding.Supplement(code, sid, ReadString(sid));
            encoding.Add(supplement[i]);
        }
    }

    static IFDSelect ReadFDSelect(IDataInput dataInput, int nGlyphs) {
        var format = dataInput.ReadUnsignedByte();
        switch (format) {
            case 0:
                return ReadFormat0FDSelect(dataInput, nGlyphs);
            case 3:
                return ReadFormat3FDSelect(dataInput);
            default:
                throw new ArgumentException();
        }
    }

    static Format0FDSelect ReadFormat0FDSelect(IDataInput dataInput, int nGlyphs) {
        var fds = new int[nGlyphs];
        for (int i = 0; i < nGlyphs; i++) {
            fds[i] = dataInput.ReadUnsignedByte();
        }
        return new Format0FDSelect(fds);
    }

    static Format3FDSelect ReadFormat3FDSelect(IDataInput dataInput) {
        var nbRanges = dataInput.ReadUnsignedShort();
        var range3 = new Range3[nbRanges];
        for (int i = 0; i < nbRanges; i++) {
            range3[i] = new Range3(dataInput.ReadUnsignedShort(), dataInput.ReadUnsignedByte());
        }
        return new Format3FDSelect(range3, dataInput.ReadUnsignedShort());
    }

    internal sealed class Format3FDSelect : IFDSelect {
        internal readonly Range3[] range3 = null;

        internal readonly int sentinel = default;

        internal Format3FDSelect(Range3[] range3, int sentinel) {
            this.range3 = range3;
            this.sentinel = sentinel;
        }

        public int GetFDIndex(int gid) {
            for (int i = 0; i < this.range3.Length; ++i) {
                if (this.range3[i].first <= gid) {
                    if (i + 1 < this.range3.Length) {
                        if (this.range3[i + 1].first > gid) {
                            return this.range3[i].fd;
                        }
                    } else {
                        if (this.sentinel > gid) {
                            return this.range3[i].fd;
                        }
                        return -1;
                    }
                }
            }
            return 0;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[nbRanges={this.range3.Length}, range3={JavaCompat.ArrayToString(this.range3)} sentinel={this.sentinel}]";
        }
    }

    internal sealed class Range3 {
        internal readonly int first = default;

        internal readonly int fd = default;

        internal Range3(int first, int fd) {
            this.first = first;
            this.fd = fd;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[first={this.first}, fd={this.fd}]";
        }
    }

    internal class Format0FDSelect : IFDSelect {
        internal readonly int[] fds = null;

        internal Format0FDSelect(int[] fds) {
            this.fds = fds;
        }

        public virtual int GetFDIndex(int gid) {
            if (gid < this.fds.Length) {
                return this.fds[gid];
            }
            return 0;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[fds={JavaCompat.ArrayToString(this.fds)}]";
        }
    }

    ICFFCharset ReadCharset(IDataInput dataInput, int nGlyphs, bool isCIDFont) {
        var format = dataInput.ReadUnsignedByte();
        switch (format) {
            case 0:
                return ReadFormat0Charset(dataInput, nGlyphs, isCIDFont);
            case 1:
                return ReadFormat1Charset(dataInput, nGlyphs, isCIDFont);
            case 2:
                return ReadFormat2Charset(dataInput, nGlyphs, isCIDFont);
            default:
                throw new IOException($"Incorrect charset format {format}");
        }
    }

    Format0Charset ReadFormat0Charset(IDataInput dataInput, int nGlyphs, bool isCIDFont) {
        var charset = new Format0Charset(isCIDFont);
        if (isCIDFont) {
            charset.AddCID(0, 0);
            for (int gid = 1; gid < nGlyphs; gid++) {
                charset.AddCID(gid, dataInput.ReadUnsignedShort());
            }
        } else {
            charset.AddSID(0, 0, ".notdef");
            for (int gid = 1; gid < nGlyphs; gid++) {
                var sid = dataInput.ReadUnsignedShort();
                charset.AddSID(gid, sid, ReadString(sid));
            }
        }
        return charset;
    }

    Format1Charset ReadFormat1Charset(IDataInput dataInput, int nGlyphs, bool isCIDFont) {
        var charset = new Format1Charset(isCIDFont);
        if (isCIDFont) {
            charset.AddCID(0, 0);
            int gid = 1;
            while (gid < nGlyphs) {
                var rangeFirst = dataInput.ReadUnsignedShort();
                var rangeLeft = dataInput.ReadUnsignedByte();
                charset.AddRangeMapping(new RangeMapping(gid, rangeFirst, rangeLeft));
                gid += rangeLeft + 1;
            }
        } else {
            charset.AddSID(0, 0, ".notdef");
            int gid = 1;
            while (gid < nGlyphs) {
                var rangeFirst = dataInput.ReadUnsignedShort();
                var rangeLeft = dataInput.ReadUnsignedByte() + 1;
                for (int j = 0; j < rangeLeft; j++) {
                    var sid = rangeFirst + j;
                    charset.AddSID(gid + j, sid, ReadString(sid));
                }
                gid += rangeLeft;
            }
        }
        return charset;
    }

    Format2Charset ReadFormat2Charset(IDataInput dataInput, int nGlyphs, bool isCIDFont) {
        var charset = new Format2Charset(isCIDFont);
        if (isCIDFont) {
            charset.AddCID(0, 0);
            int gid = 1;
            while (gid < nGlyphs) {
                var first = dataInput.ReadUnsignedShort();
                var nLeft = dataInput.ReadUnsignedShort();
                charset.AddRangeMapping(new RangeMapping(gid, first, nLeft));
                gid += nLeft + 1;
            }
        } else {
            charset.AddSID(0, 0, ".notdef");
            int gid = 1;
            while (gid < nGlyphs) {
                var first = dataInput.ReadUnsignedShort();
                var nLeft = dataInput.ReadUnsignedShort() + 1;
                for (int j = 0; j < nLeft; j++) {
                    var sid = first + j;
                    charset.AddSID(gid + j, sid, ReadString(sid));
                }
                gid += nLeft;
            }
        }
        return charset;
    }

    internal class Header {
        internal readonly int major = default;

        internal readonly int minor = default;

        internal readonly int hdrSize = default;

        internal readonly int offSize = default;

        internal Header(int major, int minor, int hdrSize, int offSize) {
            this.major = major;
            this.minor = minor;
            this.hdrSize = hdrSize;
            this.offSize = offSize;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[major={this.major}, minor={this.minor}, hdrSize={this.hdrSize}, offSize={this.offSize}]";
        }
    }

    internal class DictData {
        internal readonly IDictionary<string, Entry> entries =
            JavaCompat.NewJavaDictionary<string, Entry>();

        public virtual void Add(Entry entry) {
            if (entry.operatorName != null) {
                this.entries[entry.operatorName] = entry;
            }
        }

        public virtual Entry GetEntry(string name) {
            return JavaCompat.MapGet(this.entries, name);
        }

        public virtual bool? GetBoolean(string name, bool defaultValue) {
            var entry = GetEntry(name);
            return entry != null && entry.HasOperands
                ? entry.GetBoolean(0, (bool?)defaultValue).Value
                : defaultValue;
        }

        public virtual IList<IConvertible> GetArray(string name, IList<IConvertible> defaultValue) {
            var entry = GetEntry(name);
            return entry != null && entry.HasOperands ? entry.Operands : defaultValue;
        }

        public virtual IConvertible GetNumber(string name, IConvertible defaultValue) {
            var entry = GetEntry(name);
            return entry != null && entry.HasOperands ? entry.GetNumber(0) : defaultValue;
        }

        public virtual IList<IConvertible> GetDelta(string name, IList<IConvertible> defaultValue) {
            var entry = GetEntry(name);
            return entry != null && entry.HasOperands ? entry.GetDelta() : defaultValue;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[entries={JavaCompat.StringValueOf(this.entries)}]";
        }

        internal class Entry {
            internal readonly IList<IConvertible> operands = new List<IConvertible>();

            internal string operatorName = null;

            public virtual IConvertible GetNumber(int index) {
                return this.operands[index];
            }

            public virtual int Count => this.operands.Count;

            public virtual bool? GetBoolean(int index, bool? defaultValue) {
                var operand = this.operands[index];
                if (operand is int) {
                    switch (JavaCompat.NumberIntValue(operand)) {
                        case 0:
                            return false;
                        case 1:
                            return true;
                        default:
                            break;
                    }
                }
                LOG.LogWarning(
                    "Expected boolean, got {Operand}, returning default {DefaultValue}",
                    operand,
                    defaultValue
                );
                return defaultValue;
            }

            public virtual void AddOperand(IConvertible operand) {
                this.operands.Add(operand);
            }

            public virtual bool HasOperands => this.operands.Count > 0;

            public virtual IList<IConvertible> Operands => this.operands;

            public virtual IList<IConvertible> GetDelta() {
                IList<IConvertible> result = new List<IConvertible>(this.operands);
                for (int i = 1; i < result.Count; i++) {
                    var previous = result[i - 1];
                    var current = result[i];
                    var sum =
                        JavaCompat.NumberIntValue(previous) + JavaCompat.NumberIntValue(current);
                    result[i] = sum;
                }
                return result;
            }

            public override string ToString() {
                return $"{JavaCompat.ClassName(((object)this).GetType(),
          "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[operands={JavaCompat.StringValueOf(this.operands)}, operator={this.operatorName}]";
            }
        }
    }

    internal abstract class CFFBuiltInEncoding : CFFEncoding {
        internal Supplement[] supplement = null;

        internal class Supplement {
            internal readonly int code = default;

            internal readonly int sid = default;

            internal readonly string name = null;

            internal Supplement(int code, int sid, string name) {
                this.code = code;
                this.sid = sid;
                this.name = name;
            }

            public override string ToString() {
                return $"{JavaCompat.ClassName(((object)this).GetType(),
          "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[code={this.code}, sid={this.sid}]";
            }
        }

        public virtual void Add(Supplement supplement) {
            Add(supplement.code, supplement.sid, supplement.name);
        }

        internal CFFBuiltInEncoding() { }
    }

    internal class Format0Encoding : CFFBuiltInEncoding {
        internal readonly int nCodes = default;

        internal Format0Encoding(int nCodes) {
            this.nCodes = nCodes;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[nCodes={this.nCodes}, supplement={JavaCompat.ArrayToString(base.supplement)}]";
        }
    }

    internal class Format1Encoding : CFFBuiltInEncoding {
        internal readonly int nRanges = default;

        internal Format1Encoding(int nRanges) {
            this.nRanges = nRanges;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[nRanges={this.nRanges}, supplement={JavaCompat.ArrayToString(base.supplement)}]";
        }
    }

    internal class EmptyCharsetCID : CFFCharsetCID {
        internal EmptyCharsetCID(int numCharStrings) {
            AddCID(0, 0);
            for (int i = 1; i <= numCharStrings; i++) {
                AddCID(i, i);
            }
        }

        public override string ToString() {
            return JavaCompat.ClassName(
                ((object)this).GetType(),
                "DripSharp.PdfCarton.Fonts",
                "org.apache.fontbox"
            );
        }
    }

    internal class EmptyCharsetType1 : CFFCharsetType1 {
        internal EmptyCharsetType1() {
            AddSID(0, 0, ".notdef");
        }

        public override string ToString() {
            return JavaCompat.ClassName(
                ((object)this).GetType(),
                "DripSharp.PdfCarton.Fonts",
                "org.apache.fontbox"
            );
        }
    }

    internal class Format0Charset : EmbeddedCharset {
        internal Format0Charset(bool isCIDFont) : base(isCIDFont) { }
    }

    internal class Format1Charset : EmbeddedCharset {
        internal readonly IList<RangeMapping> rangesCID2GID = null;

        internal Format1Charset(bool isCIDFont) : base(isCIDFont) {
            this.rangesCID2GID = new List<RangeMapping>();
        }

        public virtual void AddRangeMapping(RangeMapping rangeMapping) {
            this.rangesCID2GID.Add(rangeMapping);
        }

        public override int GetCIDForGID(int gid) {
            if (IsCIDFont) {
                foreach (var mapping in this.rangesCID2GID) {
                    if (mapping.IsInRange(gid)) {
                        return mapping.MapValue(gid);
                    }
                }
            }
            return base.GetCIDForGID(gid);
        }

        public override int GetGIDForCID(int cid) {
            if (IsCIDFont) {
                foreach (var mapping in this.rangesCID2GID) {
                    if (mapping.IsInReverseRange(cid)) {
                        return mapping.MapReverseValue(cid);
                    }
                }
            }
            return base.GetGIDForCID(cid);
        }
    }

    internal class Format2Charset : EmbeddedCharset {
        internal readonly IList<RangeMapping> rangesCID2GID = null;

        internal Format2Charset(bool isCIDFont) : base(isCIDFont) {
            this.rangesCID2GID = new List<RangeMapping>();
        }

        public virtual void AddRangeMapping(RangeMapping rangeMapping) {
            this.rangesCID2GID.Add(rangeMapping);
        }

        public override int GetCIDForGID(int gid) {
            foreach (var mapping in this.rangesCID2GID) {
                if (mapping.IsInRange(gid)) {
                    return mapping.MapValue(gid);
                }
            }
            return base.GetCIDForGID(gid);
        }

        public override int GetGIDForCID(int cid) {
            foreach (var mapping in this.rangesCID2GID) {
                if (mapping.IsInReverseRange(cid)) {
                    return mapping.MapReverseValue(cid);
                }
            }
            return base.GetGIDForCID(cid);
        }
    }

    internal sealed class RangeMapping {
        internal readonly int startValue = default;

        internal readonly int endValue = default;

        internal readonly int startMappedValue = default;

        internal readonly int endMappedValue = default;

        internal RangeMapping(int startGID, int first, int nLeft) {
            this.startValue = startGID;
            this.endValue = this.startValue + nLeft;
            this.startMappedValue = first;
            this.endMappedValue = this.startMappedValue + nLeft;
        }

        internal bool IsInRange(int value) {
            return value >= this.startValue && value <= this.endValue;
        }

        internal bool IsInReverseRange(int value) {
            return value >= this.startMappedValue && value <= this.endMappedValue;
        }

        internal int MapValue(int value) {
            return IsInRange(value) ? this.startMappedValue + (value - this.startValue) : 0;
        }

        internal int MapReverseValue(int value) {
            return IsInReverseRange(value) ? this.startValue + (value - this.startMappedValue) : 0;
        }

        public override string ToString() {
            return $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.Fonts", "org.apache.fontbox")}[start value={this.startValue}, end value={this.endValue}, start mapped-value={this.startMappedValue}, end mapped-value={this.endMappedValue}]";
        }
    }

    internal class CFFBytesource : IByteSource {
        internal readonly byte[] bytes = null;

        internal CFFBytesource(byte[] bytes) {
            this.bytes = bytes;
        }

        public virtual byte[] GetBytes() {
            return this.bytes;
        }
    }

    public override string ToString() {
        return $"{((object)this).GetType().Name}[{this.debugFontName}]";
    }
}
