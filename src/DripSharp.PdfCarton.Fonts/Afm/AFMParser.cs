// Mechanically translated from: org/apache/fontbox/afm/AFMParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class AFMParser {
    public const string Comment = "Comment";

    public const string StartFontMetrics = "StartFontMetrics";

    public const string EndFontMetrics = "EndFontMetrics";

    public const string FontName = "FontName";

    public const string FullName = "FullName";

    public const string FamilyName = "FamilyName";

    public const string Weight = "Weight";

    public const string FontBbox = "FontBBox";

    public const string Version = "Version";

    public const string Notice = "Notice";

    public const string EncodingScheme = "EncodingScheme";

    public const string MappingScheme = "MappingScheme";

    public const string EscChar = "EscChar";

    public const string CharacterSet = "CharacterSet";

    public const string Characters = "Characters";

    public const string IsBaseFont = "IsBaseFont";

    public const string VVector = "VVector";

    public const string IsFixedV = "IsFixedV";

    public const string CapHeight = "CapHeight";

    public const string XHeight = "XHeight";

    public const string Ascender = "Ascender";

    public const string Descender = "Descender";

    public const string UnderlinePosition = "UnderlinePosition";

    public const string UnderlineThickness = "UnderlineThickness";

    public const string ItalicAngle = "ItalicAngle";

    public const string CharWidth = "CharWidth";

    public const string IsFixedPitch = "IsFixedPitch";

    public const string StartCharMetrics = "StartCharMetrics";

    public const string EndCharMetrics = "EndCharMetrics";

    public const string CharmetricsC = "C";

    public const string CharmetricsCh = "CH";

    public const string CharmetricsWx = "WX";

    public const string CharmetricsW0x = "W0X";

    public const string CharmetricsW1x = "W1X";

    public const string CharmetricsWy = "WY";

    public const string CharmetricsW0y = "W0Y";

    public const string CharmetricsW1y = "W1Y";

    public const string CharmetricsW = "W";

    public const string CharmetricsW0 = "W0";

    public const string CharmetricsW1 = "W1";

    public const string CharmetricsVv = "VV";

    public const string CharmetricsN = "N";

    public const string CharmetricsB = "B";

    public const string CharmetricsL = "L";

    public const string StdHw = "StdHW";

    public const string StdVw = "StdVW";

    public const string StartTrackKern = "StartTrackKern";

    public const string EndTrackKern = "EndTrackKern";

    public const string StartKernData = "StartKernData";

    public const string EndKernData = "EndKernData";

    public const string StartKernPairs = "StartKernPairs";

    public const string EndKernPairs = "EndKernPairs";

    public const string StartKernPairs0 = "StartKernPairs0";

    public const string StartKernPairs1 = "StartKernPairs1";

    public const string StartComposites = "StartComposites";

    public const string EndComposites = "EndComposites";

    public const string Cc = "CC";

    public const string Pcc = "PCC";

    public const string KernPairKp = "KP";

    public const string KernPairKph = "KPH";

    public const string KernPairKpx = "KPX";

    public const string KernPairKpy = "KPY";

    const int BITS_IN_HEX = 16;

    readonly Stream input = null;

    public AFMParser(Stream @in) {
        this.input = @in;
    }

    public virtual FontMetrics Parse() {
        return Parse(false);
    }

    public virtual FontMetrics Parse(bool reducedDataset) {
        try {
            return ParseFontMetric(reducedDataset);
        } catch (InvalidOperationException ex) {
            throw new IOException(null, ex);
        }
    }

    FontMetrics ParseFontMetric(bool reducedDataset) {
        ReadCommand(StartFontMetrics);
        var fontMetrics = new FontMetrics();
        fontMetrics.AFMVersion = ReadFloat();
        string nextCommand;
        bool charMetricsRead = false;
        while (EndFontMetrics != (nextCommand = ReadString())) {
            switch (nextCommand) {
                case var __case_354_18_0 when object.Equals(__case_354_18_0, FontName):
                    fontMetrics.FontName = ReadLine();
                    break;
                case var __case_357_18_0 when object.Equals(__case_357_18_0, FullName):
                    fontMetrics.FullName = ReadLine();
                    break;
                case var __case_360_18_0 when object.Equals(__case_360_18_0, FamilyName):
                    fontMetrics.FamilyName = ReadLine();
                    break;
                case var __case_363_18_0 when object.Equals(__case_363_18_0, Weight):
                    fontMetrics.Weight = ReadLine();
                    break;
                case var __case_366_18_0 when object.Equals(__case_366_18_0, FontBbox):
                    var bBox = new BoundingBox();
                    bBox.LowerLeftX = ReadFloat();
                    bBox.LowerLeftY = ReadFloat();
                    bBox.UpperRightX = ReadFloat();
                    bBox.UpperRightY = ReadFloat();
                    fontMetrics.FontBBox = bBox;
                    break;
                case var __case_374_18_0 when object.Equals(__case_374_18_0, Version):
                    fontMetrics.FontVersion = ReadLine();
                    break;
                case var __case_377_18_0 when object.Equals(__case_377_18_0, Notice):
                    fontMetrics.Notice = ReadLine();
                    break;
                case var __case_380_18_0 when object.Equals(__case_380_18_0, EncodingScheme):
                    fontMetrics.EncodingScheme = ReadLine();
                    break;
                case var __case_383_18_0 when object.Equals(__case_383_18_0, MappingScheme):
                    fontMetrics.MappingScheme = ReadInt();
                    break;
                case var __case_386_18_0 when object.Equals(__case_386_18_0, EscChar):
                    fontMetrics.EscChar = ReadInt();
                    break;
                case var __case_389_18_0 when object.Equals(__case_389_18_0, CharacterSet):
                    fontMetrics.CharacterSet = ReadLine();
                    break;
                case var __case_392_18_0 when object.Equals(__case_392_18_0, Characters):
                    fontMetrics.Characters = ReadInt();
                    break;
                case var __case_395_18_0 when object.Equals(__case_395_18_0, IsBaseFont):
                    fontMetrics.IsBaseFont = ReadBoolean();
                    break;
                case var __case_398_18_0 when object.Equals(__case_398_18_0, VVector):
                    var vector = new float[2];
                    vector[0] = ReadFloat();
                    vector[1] = ReadFloat();
                    fontMetrics.VVector = vector;
                    break;
                case var __case_404_18_0 when object.Equals(__case_404_18_0, IsFixedV):
                    fontMetrics.IsFixedV = ReadBoolean();
                    break;
                case var __case_407_18_0 when object.Equals(__case_407_18_0, CapHeight):
                    fontMetrics.CapHeight = ReadFloat();
                    break;
                case var __case_410_18_0 when object.Equals(__case_410_18_0, XHeight):
                    fontMetrics.XHeight = ReadFloat();
                    break;
                case var __case_413_18_0 when object.Equals(__case_413_18_0, Ascender):
                    fontMetrics.Ascender = ReadFloat();
                    break;
                case var __case_416_18_0 when object.Equals(__case_416_18_0, Descender):
                    fontMetrics.Descender = ReadFloat();
                    break;
                case var __case_419_18_0 when object.Equals(__case_419_18_0, StdHw):
                    fontMetrics.StandardHorizontalWidth = ReadFloat();
                    break;
                case var __case_422_18_0 when object.Equals(__case_422_18_0, StdVw):
                    fontMetrics.StandardVerticalWidth = ReadFloat();
                    break;
                case var __case_425_18_0 when object.Equals(__case_425_18_0, Comment):
                    fontMetrics.AddComment(ReadLine());
                    break;
                case var __case_428_18_0 when object.Equals(__case_428_18_0, UnderlinePosition):
                    fontMetrics.UnderlinePosition = ReadFloat();
                    break;
                case var __case_431_18_0 when object.Equals(__case_431_18_0, UnderlineThickness):
                    fontMetrics.UnderlineThickness = ReadFloat();
                    break;
                case var __case_434_18_0 when object.Equals(__case_434_18_0, ItalicAngle):
                    fontMetrics.ItalicAngle = ReadFloat();
                    break;
                case var __case_437_18_0 when object.Equals(__case_437_18_0, CharWidth):
                    var widths = new float[2];
                    widths[0] = ReadFloat();
                    widths[1] = ReadFloat();
                    fontMetrics.CharWidth = widths;
                    break;
                case var __case_443_18_0 when object.Equals(__case_443_18_0, IsFixedPitch):
                    fontMetrics.SetFixedPitch(ReadBoolean());
                    break;
                case var __case_446_18_0 when object.Equals(__case_446_18_0, StartCharMetrics):
                    charMetricsRead = ParseCharMetrics(fontMetrics);
                    break;
                case var __case_449_18_0 when object.Equals(__case_449_18_0, StartKernData):
                    if (!reducedDataset) {
                        ParseKernData(fontMetrics);
                    }
                    break;
                case var __case_455_18_0 when object.Equals(__case_455_18_0, StartComposites):
                    if (!reducedDataset) {
                        ParseComposites(fontMetrics);
                    }
                    break;
                default:
                    if (!reducedDataset || !charMetricsRead) {
                        throw new IOException($"Unknown AFM key '{nextCommand}'");
                    }
                    break;
            }
        }
        return fontMetrics;
    }

    void ParseKernData(FontMetrics fontMetrics) {
        string nextCommand;
        while ((nextCommand = ReadString()) != EndKernData) {
            switch (nextCommand) {
                case var __case_485_18_0 when object.Equals(__case_485_18_0, StartTrackKern):
                    var countTrackKern = ReadInt();
                    for (int i = 0; i < countTrackKern; i++) {
                        fontMetrics.AddTrackKern(
                            new TrackKern(
                                ReadInt(),
                                ReadFloat(),
                                ReadFloat(),
                                ReadFloat(),
                                ReadFloat()
                            )
                        );
                    }
                    ReadCommand(EndTrackKern);
                    break;
                case var __case_494_18_0 when object.Equals(__case_494_18_0, StartKernPairs):
                    ParseKernPairs(fontMetrics);
                    break;
                case var __case_497_18_0 when object.Equals(__case_497_18_0, StartKernPairs0):
                    ParseKernPairs0(fontMetrics);
                    break;
                case var __case_500_18_0 when object.Equals(__case_500_18_0, StartKernPairs1):
                    ParseKernPairs1(fontMetrics);
                    break;
                default:
                    throw new IOException($"Unknown kerning data type '{nextCommand}'");
            }
        }
    }

    void ParseKernPairs(FontMetrics fontMetrics) {
        var countKernPairs = ReadInt();
        for (int i = 0; i < countKernPairs; i++) {
            fontMetrics.AddKernPair(ParseKernPair());
        }
        ReadCommand(EndKernPairs);
    }

    void ParseKernPairs0(FontMetrics fontMetrics) {
        var countKernPairs = ReadInt();
        for (int i = 0; i < countKernPairs; i++) {
            fontMetrics.AddKernPair0(ParseKernPair());
        }
        ReadCommand(EndKernPairs);
    }

    void ParseKernPairs1(FontMetrics fontMetrics) {
        var countKernPairs = ReadInt();
        for (int i = 0; i < countKernPairs; i++) {
            fontMetrics.AddKernPair1(ParseKernPair());
        }
        ReadCommand(EndKernPairs);
    }

    KernPair ParseKernPair() {
        var cmd = ReadString();
        switch (cmd) {
            case var __case_551_14_0 when object.Equals(__case_551_14_0, KernPairKp):
                return new KernPair(ReadString(), ReadString(), ReadFloat(), ReadFloat());
            case var __case_554_14_0 when object.Equals(__case_554_14_0, KernPairKph):
                return new KernPair(
                    HexToString(ReadString()),
                    HexToString(ReadString()),
                    ReadFloat(),
                    ReadFloat()
                );
            case var __case_557_14_0 when object.Equals(__case_557_14_0, KernPairKpx):
                return new KernPair(ReadString(), ReadString(), ReadFloat(), 0);
            case var __case_560_14_0 when object.Equals(__case_560_14_0, KernPairKpy):
                return new KernPair(ReadString(), ReadString(), 0, ReadFloat());
            default:
                throw new IOException($"Error expected kern pair command actual='{cmd}'");
        }
    }

    string HexToString(string hexToString) {
        if (hexToString.Length < 2) {
            throw new IOException($"Error: Expected hex string of length >= 2 not='{hexToString}");
        }
        if ((int)hexToString[0] != (int)'<' || (int)hexToString[hexToString.Length - 1] != (int)'>') {
            throw new IOException($"String should be enclosed by angle brackets '{hexToString}'");
        }
        var hexString = hexToString.Substring(1, hexToString.Length - 1 - 1);
        var data = new byte[(hexString.Length / 2)];
        for (int i = 0; i < hexString.Length; i += 2) {
            var hex = $"{JavaCompat.CodePointToString(hexString[i])}{hexString[i + 1]}";
            data[i / 2] = (byte)ParseInt(hex, BITS_IN_HEX);
        }
        return JavaCompat.NewString(data, JavaStandardCharsets.ISO88591);
    }

    void ParseComposites(FontMetrics fontMetrics) {
        var countComposites = ReadInt();
        for (int i = 0; i < countComposites; i++) {
            fontMetrics.AddComposite(ParseComposite());
        }
        ReadCommand(EndComposites);
    }

    Composite ParseComposite() {
        var partData = ReadLine();
        var tokenizer = new JavaStringTokenizer(partData, " ;");
        var cc = tokenizer.nextToken();
        if (cc != Cc) {
            throw new IOException($"Expected '{Cc}' actual='{cc}'");
        }
        var name = tokenizer.nextToken();
        var composite = new Composite(name);
        var partCount = ParseInt(tokenizer.nextToken());
        for (int i = 0; i < partCount; i++) {
            var pcc = tokenizer.nextToken();
            if (pcc != Pcc) {
                throw new IOException($"Expected '{Pcc}' actual='{pcc}'");
            }
            var partName = tokenizer.nextToken();
            var x = ParseInt(tokenizer.nextToken());
            var y = ParseInt(tokenizer.nextToken());
            composite.AddPart(new CompositePart(partName, x, y));
        }
        return composite;
    }

    bool ParseCharMetrics(FontMetrics fontMetrics) {
        var countMetrics = ReadInt();
        for (int i = 0; i < countMetrics; i++) {
            fontMetrics.AddCharMetric(ParseCharMetric());
        }
        ReadCommand(EndCharMetrics);
        return true;
    }

    CharMetric ParseCharMetric() {
        var charMetric = new CharMetric();
        var metrics = ReadLine();
        var metricsTokenizer = new JavaStringTokenizer(metrics);
        while (metricsTokenizer.hasMoreTokens()) {
            var nextCommand = metricsTokenizer.nextToken();
            switch (nextCommand) {
                case var __case_674_18_0 when object.Equals(__case_674_18_0, CharmetricsC):
                    var charCodeC = metricsTokenizer.nextToken();
                    charMetric.CharacterCode = ParseInt(charCodeC);
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_679_18_0 when object.Equals(__case_679_18_0, CharmetricsWx):
                    charMetric.Wx = ParseFloat(metricsTokenizer.nextToken());
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_683_18_0 when object.Equals(__case_683_18_0, CharmetricsN):
                    charMetric.Name = metricsTokenizer.nextToken();
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_687_18_0 when object.Equals(__case_687_18_0, CharmetricsB):
                    var box = new BoundingBox();
                    box.LowerLeftX = ParseFloat(metricsTokenizer.nextToken());
                    box.LowerLeftY = ParseFloat(metricsTokenizer.nextToken());
                    box.UpperRightX = ParseFloat(metricsTokenizer.nextToken());
                    box.UpperRightY = ParseFloat(metricsTokenizer.nextToken());
                    charMetric.BoundingBox = box;
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_696_18_0 when object.Equals(__case_696_18_0, CharmetricsL):
                    var lig =
                        new Ligature(metricsTokenizer.nextToken(), metricsTokenizer.nextToken());
                    charMetric.AddLigature(lig);
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_702_18_0 when object.Equals(__case_702_18_0, CharmetricsCh):
                    var charCodeCH = metricsTokenizer.nextToken();
                    charMetric.CharacterCode = ParseInt(charCodeCH, BITS_IN_HEX);
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_709_18_0 when object.Equals(__case_709_18_0, CharmetricsW0x):
                    charMetric.W0x = ParseFloat(metricsTokenizer.nextToken());
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_713_18_0 when object.Equals(__case_713_18_0, CharmetricsW1x):
                    charMetric.W1x = ParseFloat(metricsTokenizer.nextToken());
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_717_18_0 when object.Equals(__case_717_18_0, CharmetricsWy):
                    charMetric.Wy = ParseFloat(metricsTokenizer.nextToken());
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_721_18_0 when object.Equals(__case_721_18_0, CharmetricsW0y):
                    charMetric.W0y = ParseFloat(metricsTokenizer.nextToken());
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_725_18_0 when object.Equals(__case_725_18_0, CharmetricsW1y):
                    charMetric.W1y = ParseFloat(metricsTokenizer.nextToken());
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_729_18_0 when object.Equals(__case_729_18_0, CharmetricsW):
                    var w = new float[2];
                    w[0] = ParseFloat(metricsTokenizer.nextToken());
                    w[1] = ParseFloat(metricsTokenizer.nextToken());
                    charMetric.W = w;
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_736_18_0 when object.Equals(__case_736_18_0, CharmetricsW0):
                    var w0 = new float[2];
                    w0[0] = ParseFloat(metricsTokenizer.nextToken());
                    w0[1] = ParseFloat(metricsTokenizer.nextToken());
                    charMetric.W0 = w0;
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_743_18_0 when object.Equals(__case_743_18_0, CharmetricsW1):
                    var w1 = new float[2];
                    w1[0] = ParseFloat(metricsTokenizer.nextToken());
                    w1[1] = ParseFloat(metricsTokenizer.nextToken());
                    charMetric.W1 = w1;
                    VerifySemicolon(metricsTokenizer);
                    break;
                case var __case_750_18_0 when object.Equals(__case_750_18_0, CharmetricsVv):
                    var vv = new float[2];
                    vv[0] = ParseFloat(metricsTokenizer.nextToken());
                    vv[1] = ParseFloat(metricsTokenizer.nextToken());
                    charMetric.Vv = vv;
                    VerifySemicolon(metricsTokenizer);
                    break;
                default:
                    throw new IOException($"Unknown CharMetrics command '{nextCommand}'");
            }
        }
        return charMetric;
    }

    void VerifySemicolon(JavaStringTokenizer tokenizer) {
        if (tokenizer.hasMoreTokens()) {
            var semicolon = tokenizer.nextToken();
            if (";" != semicolon) {
                throw new IOException($"Error: Expected semicolon in stream actual='{semicolon}'");
            }
        } else {
            throw new IOException("CharMetrics is missing a semicolon after a command");
        }
    }

    bool ReadBoolean() {
        return JavaCompat.ParseBoolean(ReadString());
    }

    int ReadInt() {
        return ParseInt(ReadString(), 10);
    }

    int ParseInt(string intValue) {
        return ParseInt(intValue, 10);
    }

    int ParseInt(string intValue, int radix) {
        try {
            return JavaCompat.ParseInt(intValue, radix);
        } catch (JavaNumberFormatException e) {
            throw new IOException($"Error parsing AFM document:{JavaCompat.StringValueOf(e)}", e);
        }
    }

    float ReadFloat() {
        return ParseFloat(ReadString());
    }

    float ParseFloat(string floatValue) {
        try {
            return JavaCompat.ParseFloat(floatValue);
        } catch (JavaNumberFormatException e) {
            throw new IOException($"Error parsing AFM document:{JavaCompat.StringValueOf(e)}", e);
        }
    }

    string ReadLine() {
        var buf = new StringBuilder(60);
        var nextByte = JavaCompat.InputStreamRead(this.input);
        while (IsWhitespace(nextByte)) {
            nextByte = JavaCompat.InputStreamRead(this.input);
        }
        buf.Append((char)nextByte);
        nextByte = JavaCompat.InputStreamRead(this.input);
        while (nextByte != -1 && !IsEOL(nextByte)) {
            buf.Append((char)nextByte);
            nextByte = JavaCompat.InputStreamRead(this.input);
        }
        return buf.ToString();
    }

    string ReadString() {
        var buf = new StringBuilder(24);
        var nextByte = JavaCompat.InputStreamRead(this.input);
        while (IsWhitespace(nextByte)) {
            nextByte = JavaCompat.InputStreamRead(this.input);
        }
        buf.Append((char)nextByte);
        nextByte = JavaCompat.InputStreamRead(this.input);
        while (nextByte != -1 && !IsWhitespace(nextByte)) {
            buf.Append((char)nextByte);
            nextByte = JavaCompat.InputStreamRead(this.input);
        }
        return buf.ToString();
    }

    void ReadCommand(string expectedCommand) {
        var command = ReadString();
        if (expectedCommand != command) {
            throw new IOException($"Error: Expected '{expectedCommand}' actual '{command}'");
        }
    }

    static bool IsEOL(int character) {
        return character == 13 || character == 10;
    }

    static bool IsWhitespace(int character) {
        switch (character) {
            case var __case_942_14_0 when __case_942_14_0 == ' ':
            case var __case_943_14_0 when __case_943_14_0 == '\t':
            case var __case_944_14_0 when __case_944_14_0 == 13:
            case var __case_945_14_0 when __case_945_14_0 == 10:
                return true;
            default:
                return false;
        }
    }
}
