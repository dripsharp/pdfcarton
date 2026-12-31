// Mechanically translated from: org/apache/fontbox/type1/Type1Parser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Fonts.Encodings;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Type1;

sealed class Type1Parser {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Type1Parser));

    const int EEXEC_KEY = 55665;

    const int CHARSTRING_KEY = 4330;

    /// <summary>More than the 65535 elements that a PostScript array can have.</summary>
    const int MAX_EMPTY_SUBRS = 65536;

    Type1Lexer lexer = null;

    Type1Font font = null;

    public Type1Font Parse(byte[] segment1, byte[] segment2) {
        this.font = new Type1Font(segment1, segment2);
        try {
            ParseASCII(segment1);
            if (segment2.Length > 0) {
                ParseBinary(segment2);
            }
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException($"Damaged Type 1 font: {e.Message}", e);
        }
        return this.font;
    }

    void ParseASCII(byte[] bytes) {
        if (bytes.Length == 0) {
            throw new IOException("ASCII segment of type 1 font is empty");
        }
        if (bytes.Length < 2 || (bytes[0] != (int)'%' && bytes[1] != (int)'!')) {
            throw new IOException("Invalid start of ASCII segment of type 1 font");
        }
        this.lexer = new Type1Lexer(bytes);
        if ("FontDirectory" == this.lexer.PeekToken().Text) {
            Read(Token.NAME, "FontDirectory");
            Read(Token.LITERAL);
            Read(Token.NAME, "known");
            Read(Token.START_PROC);
            ReadProcVoid();
            Read(Token.START_PROC);
            ReadProcVoid();
            Read(Token.NAME, "ifelse");
        }
        var length = Read(Token.INTEGER).IntValue;
        Read(Token.NAME, "dict");
        ReadMaybe(Token.NAME, "dup");
        Read(Token.NAME, "begin");
        for (int i = 0; i < length; i++) {
            var token = this.lexer.PeekToken();
            if (token == null) {
                break;
            }
            if (token.Kind == Token.NAME && ("currentdict" == token.Text || "end" == token.Text)) {
                break;
            }
            var key = Read(Token.LITERAL).Text;
            switch (key) {
                case "FontInfo":
                case "Fontinfo":
                    ReadFontInfo(ReadSimpleDict());
                    break;
                case "Metrics":
                    ReadSimpleDict();
                    break;
                case "Encoding":
                    ReadEncoding();
                    break;
                default:
                    ReadSimpleValue(key);
                    break;
            }
        }
        ReadMaybe(Token.NAME, "currentdict");
        Read(Token.NAME, "end");
        Read(Token.NAME, "currentfile");
        Read(Token.NAME, "eexec");
    }

    void ReadSimpleValue(string key) {
        var value = ReadDictValue();
        switch (key) {
            case "FontName":
                this.font.fontName = value[0].Text;
                break;
            case "PaintType":
                this.font.paintType = value[0].IntValue;
                break;
            case "FontType":
                this.font.fontType = value[0].IntValue;
                break;
            case "FontMatrix":
                this.font.fontMatrix = ArrayToNumbers(value);
                break;
            case "FontBBox":
                this.font.fontBBox = ArrayToNumbers(value);
                break;
            case "UniqueID":
                this.font.uniqueID = value[0].IntValue;
                break;
            case "StrokeWidth":
                this.font.strokeWidth = value[0].FloatValue;
                break;
            case "FID":
                this.font.fontID = value[0].Text;
                break;
            default:
                break;
        }
    }

    void ReadEncoding() {
        if (this.lexer.PeekKind(Token.NAME)) {
            var name = this.lexer.NextToken().Text;
            if (name == "StandardEncoding") {
                this.font.encoding = StandardEncoding.Instance;
            } else {
                throw new IOException($"Unknown encoding: {name}");
            }
            ReadMaybe(Token.NAME, "readonly");
            Read(Token.NAME, "def");
        } else {
            _ = Read(Token.INTEGER).IntValue;
            ReadMaybe(Token.NAME, "array");
            while (!(this.lexer.PeekKind(Token.NAME)
                && (this.lexer.PeekToken().Text == "dup"
                    || this.lexer.PeekToken().Text == "readonly"
                    || this.lexer.PeekToken().Text == "def"
                )
            )) {
                if (this.lexer.NextToken() == null) {
                    throw new IOException("Incomplete data while reading encoding of type 1 font");
                }
            }
            IDictionary<int, string> codeToName = JavaCompat.NewJavaDictionary<int, string>();
            while (this.lexer.PeekKind(Token.NAME) && this.lexer.PeekToken().Text == "dup") {
                Read(Token.NAME, "dup");
                var code = Read(Token.INTEGER).IntValue;
                var name = Read(Token.LITERAL).Text;
                Read(Token.NAME, "put");
                codeToName[code] = name;
            }
            this.font.encoding = new BuiltInEncoding(codeToName);
            ReadMaybe(Token.NAME, "readonly");
            Read(Token.NAME, "def");
        }
    }

    IList<IConvertible> ArrayToNumbers(IList<Token> value) {
        IList<IConvertible> numbers = new List<IConvertible>(value.Count);
        for (int i = 1, size = value.Count - 1; i < size; i++) {
            var token = value[i];
            if (token.Kind == Token.REAL) {
                numbers.Add(token.FloatValue);
            } else {
                if (token.Kind == Token.INTEGER) {
                    numbers.Add(token.IntValue);
                } else {
                    throw new IOException(
                        $"Expected INTEGER or REAL but got {token} at array position {i}"
                    );
                }
            }
        }
        return numbers;
    }

    void ReadFontInfo(IDictionary<string, IList<Token>> fontInfo) {
        foreach (var entry in JavaCompat.MapEntrySet(fontInfo)) {
            var key = entry.Key;
            var value = entry.Value;
            switch (key) {
                case "version":
                    this.font.version = value[0].Text;
                    break;
                case "Notice":
                    this.font.notice = value[0].Text;
                    break;
                case "FullName":
                    this.font.fullName = value[0].Text;
                    break;
                case "FamilyName":
                    this.font.familyName = value[0].Text;
                    break;
                case "Weight":
                    this.font.weight = value[0].Text;
                    break;
                case "ItalicAngle":
                    this.font.italicAngle = value[0].FloatValue;
                    break;
                case "isFixedPitch":
                    this.font.isFixedPitch = value[0].BooleanValue;
                    break;
                case "UnderlinePosition":
                    this.font.underlinePosition = value[0].FloatValue;
                    break;
                case "UnderlineThickness":
                    this.font.underlineThickness = value[0].FloatValue;
                    break;
                default:
                    break;
            }
        }
    }

    IDictionary<string, IList<Token>> ReadSimpleDict() {
        IDictionary<string, IList<Token>> dict = JavaCompat.NewJavaDictionary<string, IList<Token>>();
        var length = Read(Token.INTEGER).IntValue;
        Read(Token.NAME, "dict");
        ReadMaybe(Token.NAME, "dup");
        if (ReadMaybe(Token.NAME, "def") != null) {
            return dict;
        }
        Read(Token.NAME, "begin");
        for (int i = 0; i < length; i++) {
            if (this.lexer.PeekToken() == null) {
                break;
            }
            if (this.lexer.PeekKind(Token.NAME) && this.lexer.PeekToken().Text != "end") {
                Read(Token.NAME);
            }
            if (this.lexer.PeekToken() == null) {
                break;
            }
            if (this.lexer.PeekKind(Token.NAME) && this.lexer.PeekToken().Text == "end") {
                break;
            }
            var key = Read(Token.LITERAL).Text;
            var value = ReadDictValue();
            dict[key] = value;
        }
        Read(Token.NAME, "end");
        ReadMaybe(Token.NAME, "readonly");
        Read(Token.NAME, "def");
        return dict;
    }

    IList<Token> ReadDictValue() {
        var value = ReadValue();
        ReadDef();
        return value;
    }

    IList<Token> ReadValue() {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        IList<Token> value = new List<Token>();
        var token = this.lexer.NextToken();
        if (this.lexer.PeekToken() == null) {
            return value;
        }
        value.Add(token);
        if (token.Kind == Token.START_ARRAY) {
            int openArray = 1;
            while (true) {
                if (this.lexer.PeekToken() == null) {
                    return value;
                }
                if (this.lexer.PeekKind(Token.START_ARRAY)) {
                    openArray++;
                }
                token = this.lexer.NextToken();
                value.Add(token);
                if (token.Kind == Token.END_ARRAY) {
                    openArray--;
                    if (openArray == 0) {
                        break;
                    }
                }
            }
        } else {
            if (token.Kind == Token.START_PROC) {
                JavaCompat.AddAll(value, ReadProc());
            } else {
                if (token.Kind == Token.START_DICT) {
                    Read(Token.END_DICT);
                    return value;
                }
            }
        }
        ReadPostScriptWrapper(value);
        return value;
    }

    void ReadPostScriptWrapper(IList<Token> value) {
        if (this.lexer.PeekToken() == null) {
            throw new IOException("Missing start token for the system dictionary");
        }
        if ("systemdict" == this.lexer.PeekToken().Text) {
            Read(Token.NAME, "systemdict");
            Read(Token.LITERAL, "internaldict");
            Read(Token.NAME, "known");
            Read(Token.START_PROC);
            ReadProcVoid();
            Read(Token.START_PROC);
            ReadProcVoid();
            Read(Token.NAME, "ifelse");
            Read(Token.START_PROC);
            Read(Token.NAME, "pop");
            value.Clear();
            JavaCompat.AddAll(value, ReadValue());
            Read(Token.END_PROC);
            Read(Token.NAME, "if");
        }
    }

    IList<Token> ReadProc() {
        IList<Token> value = new List<Token>();
        int openProc = 1;
        while (true) {
            if (this.lexer.PeekToken() == null) {
                throw new IOException("Malformed procedure: missing token");
            }
            if (this.lexer.PeekKind(Token.START_PROC)) {
                openProc++;
            }
            var token = this.lexer.NextToken();
            value.Add(token);
            if (token.Kind == Token.END_PROC) {
                openProc--;
                if (openProc == 0) {
                    break;
                }
            }
        }
        var executeonly = ReadMaybe(Token.NAME, "executeonly");
        if (executeonly != null) {
            value.Add(executeonly);
        }
        return value;
    }

    void ReadProcVoid() {
        int openProc = 1;
        while (true) {
            if (this.lexer.PeekToken() == null) {
                throw new IOException("Malformed procedure: missing token");
            }
            if (this.lexer.PeekKind(Token.START_PROC)) {
                openProc++;
            }
            var token = this.lexer.NextToken();
            if (token.Kind == Token.END_PROC) {
                openProc--;
                if (openProc == 0) {
                    break;
                }
            }
        }
        ReadMaybe(Token.NAME, "executeonly");
    }

    void ParseBinary(byte[] bytes) {
        byte[] decrypted;
        if (IsBinary(bytes)) {
            decrypted = Decrypt(bytes, EEXEC_KEY, 4);
        } else {
            decrypted = Decrypt(HexToBinary(bytes), EEXEC_KEY, 4);
        }
        this.lexer = new Type1Lexer(decrypted);
        var peekToken = this.lexer.PeekToken();
        while (peekToken != null && "Private" != peekToken.Text) {
            this.lexer.NextToken();
            peekToken = this.lexer.PeekToken();
        }
        if (peekToken == null) {
            throw new IOException("/Private token not found");
        }
        Read(Token.LITERAL, "Private");
        var length = Read(Token.INTEGER).IntValue;
        Read(Token.NAME, "dict");
        ReadMaybe(Token.NAME, "dup");
        Read(Token.NAME, "begin");
        int lenIV = 4;
        for (int i = 0; i < length; i++) {
            if (!this.lexer.PeekKind(Token.LITERAL)) {
                break;
            }
            var key = Read(Token.LITERAL).Text;
            switch (key) {
                case "Subrs":
                    ReadSubrs(lenIV);
                    break;
                case "OtherSubrs":
                    ReadOtherSubrs();
                    break;
                case "lenIV":
                    lenIV = ReadDictValue()[0].IntValue;
                    break;
                case "ND":
                    Read(Token.START_PROC);
                    ReadMaybe(Token.NAME, "noaccess");
                    Read(Token.NAME, "def");
                    Read(Token.END_PROC);
                    ReadMaybe(Token.NAME, "executeonly");
                    ReadMaybe(Token.NAME, "readonly");
                    Read(Token.NAME, "def");
                    break;
                case "NP":
                    Read(Token.START_PROC);
                    ReadMaybe(Token.NAME, "noaccess");
                    Read(Token.NAME);
                    Read(Token.END_PROC);
                    ReadMaybe(Token.NAME, "executeonly");
                    ReadMaybe(Token.NAME, "readonly");
                    Read(Token.NAME, "def");
                    break;
                case "RD":
                    Read(Token.START_PROC);
                    ReadProcVoid();
                    ReadMaybe(Token.NAME, "bind");
                    ReadMaybe(Token.NAME, "executeonly");
                    ReadMaybe(Token.NAME, "readonly");
                    Read(Token.NAME, "def");
                    break;
                default:
                    ReadPrivate(key, ReadDictValue());
                    break;
            }
        }
        while (!(this.lexer.PeekKind(Token.LITERAL) && this.lexer.PeekToken().Text == "CharStrings")) {
            if (this.lexer.NextToken() == null) {
                throw new IOException("Missing 'CharStrings' dictionary in type 1 font");
            }
        }
        Read(Token.LITERAL, "CharStrings");
        ReadCharStrings(lenIV);
    }

    void ReadPrivate(string key, IList<Token> value) {
        switch (key) {
            case "BlueValues":
                this.font.blueValues = ArrayToNumbers(value);
                break;
            case "OtherBlues":
                this.font.otherBlues = ArrayToNumbers(value);
                break;
            case "FamilyBlues":
                this.font.familyBlues = ArrayToNumbers(value);
                break;
            case "FamilyOtherBlues":
                this.font.familyOtherBlues = ArrayToNumbers(value);
                break;
            case "BlueScale":
                this.font.blueScale = value[0].FloatValue;
                break;
            case "BlueShift":
                this.font.blueShift = value[0].IntValue;
                break;
            case "BlueFuzz":
                this.font.blueFuzz = value[0].IntValue;
                break;
            case "StdHW":
                this.font.stdHW = ArrayToNumbers(value);
                break;
            case "StdVW":
                this.font.stdVW = ArrayToNumbers(value);
                break;
            case "StemSnapH":
                this.font.stemSnapH = ArrayToNumbers(value);
                break;
            case "StemSnapV":
                this.font.stemSnapV = ArrayToNumbers(value);
                break;
            case "ForceBold":
                this.font.forceBold = value[0].BooleanValue;
                break;
            case "LanguageGroup":
                this.font.languageGroup = value[0].IntValue;
                break;
            default:
                break;
        }
    }

    void ReadSubrs(int lenIV) {
        var length = Read(Token.INTEGER).IntValue;
        Read(Token.NAME, "array");
        // Entries are added before their data arrives, as a font may leave some out. The count is
        // not to be trusted, so there is a limit, for all the arrays of a font together.
        var declared = (long)this.font.subrs.Count + length;
        if (declared > MAX_EMPTY_SUBRS) {
            LOG.LogWarning(
                "Type 1 font declares {Declared} subroutines, more than {Limit} are only added as they are read",
                declared,
                MAX_EMPTY_SUBRS
            );
        }
        while (this.font.subrs.Count < Math.Min(declared, MAX_EMPTY_SUBRS)) {
            this.font.subrs.Add(null);
        }
        int outside = 0;
        for (int i = 0; i < length; i++) {
            if (this.lexer.PeekToken() == null) {
                break;
            }
            if (!(this.lexer.PeekKind(Token.NAME) && this.lexer.PeekToken().Text == "dup")) {
                break;
            }
            Read(Token.NAME, "dup");
            var index = Read(Token.INTEGER);
            Read(Token.INTEGER);
            var charstring = Read(Token.CHARSTRING);
            var j = index.IntValue;
            if (j == this.font.subrs.Count && j < declared) {
                this.font.subrs.Add(null);
            }
            // Java fails for a negative index. No glyph can call one, so the rest of the font is still good.
            if (j >= 0 && j < this.font.subrs.Count) {
                this.font.subrs[j] = DecryptCharstring(charstring.Data, lenIV);
            } else {
                outside++;
            }
            ReadPut();
        }
        if (outside > 0) {
            LOG.LogWarning(
                "Type 1 font has {Outside} subroutines with a number outside of the array of {Count}, they are ignored",
                outside,
                this.font.subrs.Count
            );
        }
        ReadDef();
    }

    void ReadOtherSubrs() {
        if (this.lexer.PeekToken() == null) {
            throw new IOException("Missing start token of OtherSubrs procedure");
        }
        if (this.lexer.PeekKind(Token.START_ARRAY)) {
            ReadValue();
            ReadDef();
        } else {
            var length = Read(Token.INTEGER).IntValue;
            Read(Token.NAME, "array");
            for (int i = 0; i < length; i++) {
                Read(Token.NAME, "dup");
                Read(Token.INTEGER);
                ReadValue();
                ReadPut();
            }
            ReadDef();
        }
    }

    void ReadCharStrings(int lenIV) {
        var length = Read(Token.INTEGER).IntValue;
        Read(Token.NAME, "dict");
        Read(Token.NAME, "dup");
        Read(Token.NAME, "begin");
        for (int i = 0; i < length; i++) {
            if (this.lexer.PeekToken() == null) {
                break;
            }
            if (this.lexer.PeekKind(Token.NAME) && this.lexer.PeekToken().Text == "end") {
                break;
            }
            var name = Read(Token.LITERAL).Text;
            Read(Token.INTEGER);
            var charstring = Read(Token.CHARSTRING);
            this.font.charstrings[name] = DecryptCharstring(charstring.Data, lenIV);
            ReadDef();
        }
        Read(Token.NAME, "end");
    }

    void ReadDef() {
        ReadMaybe(Token.NAME, "readonly");
        ReadMaybe(Token.NAME, "noaccess");
        var token = Read(Token.NAME);
        switch (token.Text) {
            case "ND":
            case "|-":
                return;
            case "noaccess":
                token = Read(Token.NAME);
                break;
            default:
                break;
        }
        if (token.Text == "def") {
            return;
        }
        throw new IOException($"Found {token} but expected ND");
    }

    void ReadPut() {
        ReadMaybe(Token.NAME, "readonly");
        var token = Read(Token.NAME);
        switch (token.Text) {
            case "NP":
            case "|":
                return;
            case "noaccess":
                token = Read(Token.NAME);
                break;
            default:
                break;
        }
        if (token.Text == "put") {
            return;
        }
        throw new IOException($"Found {token} but expected NP");
    }

    Token Read(TokenKind kind) {
        var token = this.lexer.NextToken();
        if (token == null || token.Kind != kind) {
            throw new IOException($"Found {token} but expected {kind}");
        }
        return token;
    }

    void Read(TokenKind kind, string name) {
        var token = Read(kind);
        if (token.Text == null || token.Text != name) {
            throw new IOException($"Found {token} but expected {name}");
        }
    }

    Token ReadMaybe(TokenKind kind, string name) {
        if (this.lexer.PeekKind(kind) && this.lexer.PeekToken().Text == name) {
            return this.lexer.NextToken();
        }
        return null;
    }

    byte[] DecryptCharstring(byte[] data, int lenIV) {
        // Java leaves a charstring that is too short empty, and allocates what a negative number asks for.
        if (lenIV < -1 || (data.Length > 0 && lenIV > data.Length)) {
            throw new DamagedFontException($"/lenIV is {lenIV} for a charstring of {data.Length} bytes");
        }
        return Decrypt(data, CHARSTRING_KEY, lenIV);
    }

    byte[] Decrypt(byte[] cipherBytes, int r, int n) {
        if (n == -1) {
            return cipherBytes;
        }
        if (cipherBytes.Length == 0 || n > cipherBytes.Length) {
            return new byte[] { };
        }
        int c1 = 52845;
        int c2 = 22719;
        var plainBytes = new byte[(cipherBytes.Length - n)];
        for (int i = 0; i < cipherBytes.Length; i++) {
            var cipher = (int)cipherBytes[i];
            var plain = cipher ^ (r >> 8);
            if (i >= n) {
                plainBytes[i - n] = (byte)plain;
            }
            r = (cipher + r) * c1 + c2 & 65535;
        }
        return plainBytes;
    }

    bool IsBinary(byte[] bytes) {
        if (bytes.Length < 4) {
            return true;
        }
        for (int i = 0; i < 4; ++i) {
            var by = bytes[i];
            if (by != 10
                && by != 13
                && by != 32
                && by != (int)'\t'
                && JavaCompat.CharacterDigit((char)(sbyte)by, 16) == -1
            ) {
                return true;
            }
        }
        return false;
    }

    byte[] HexToBinary(byte[] bytes) {
        int len = 0;
        foreach (var by2 in bytes) {
            if (JavaCompat.CharacterDigit((char)(sbyte)by2, 16) != -1) {
                ++len;
            }
        }
        var res = new byte[(len / 2)];
        int r = 0;
        int prev = -1;
        foreach (var by2 in bytes) {
            var digit = JavaCompat.CharacterDigit((char)(sbyte)by2, 16);
            if (digit != -1) {
                if (prev == -1) {
                    prev = digit;
                } else {
                    res[r++] = (byte)(prev * 16 + digit);
                    prev = -1;
                }
            }
        }
        return res;
    }
}
