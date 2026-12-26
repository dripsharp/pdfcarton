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

namespace DripSharp.PdfCarton.Fonts.Type1;

sealed class Type1Parser {
    const int EEXEC_KEY = 55665;

    const int CHARSTRING_KEY = 4330;

    Type1Lexer lexer = null;

    Type1Font font = null;

    public Type1Font Parse(byte[] segment1, byte[] segment2) {
        this.font = new Type1Font(segment1, segment2);
        try {
            ParseASCII(segment1);
        } catch (JavaNumberFormatException ex) {
            throw new IOException(null, ex);
        }
        if (segment2.Length > 0) {
            ParseBinary(segment2);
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
                case var __case_134_22_0 when object.Equals(__case_134_22_0, "FontInfo"):
                case var __case_135_22_0 when object.Equals(__case_135_22_0, "Fontinfo"):
                    ReadFontInfo(ReadSimpleDict());
                    break;
                case var __case_138_22_0 when object.Equals(__case_138_22_0, "Metrics"):
                    ReadSimpleDict();
                    break;
                case var __case_141_22_0 when object.Equals(__case_141_22_0, "Encoding"):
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
            case var __case_163_18_0 when object.Equals(__case_163_18_0, "FontName"):
                this.font.fontName = value[0].Text;
                break;
            case var __case_166_18_0 when object.Equals(__case_166_18_0, "PaintType"):
                this.font.paintType = value[0].IntValue;
                break;
            case var __case_169_18_0 when object.Equals(__case_169_18_0, "FontType"):
                this.font.fontType = value[0].IntValue;
                break;
            case var __case_172_18_0 when object.Equals(__case_172_18_0, "FontMatrix"):
                this.font.fontMatrix = ArrayToNumbers(value);
                break;
            case var __case_175_18_0 when object.Equals(__case_175_18_0, "FontBBox"):
                this.font.fontBBox = ArrayToNumbers(value);
                break;
            case var __case_178_18_0 when object.Equals(__case_178_18_0, "UniqueID"):
                this.font.uniqueID = value[0].IntValue;
                break;
            case var __case_181_18_0 when object.Equals(__case_181_18_0, "StrokeWidth"):
                this.font.strokeWidth = value[0].FloatValue;
                break;
            case var __case_184_18_0 when object.Equals(__case_184_18_0, "FID"):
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
                case var __case_282_22_0 when object.Equals(__case_282_22_0, "version"):
                    this.font.version = value[0].Text;
                    break;
                case var __case_285_22_0 when object.Equals(__case_285_22_0, "Notice"):
                    this.font.notice = value[0].Text;
                    break;
                case var __case_288_22_0 when object.Equals(__case_288_22_0, "FullName"):
                    this.font.fullName = value[0].Text;
                    break;
                case var __case_291_22_0 when object.Equals(__case_291_22_0, "FamilyName"):
                    this.font.familyName = value[0].Text;
                    break;
                case var __case_294_22_0 when object.Equals(__case_294_22_0, "Weight"):
                    this.font.weight = value[0].Text;
                    break;
                case var __case_297_22_0 when object.Equals(__case_297_22_0, "ItalicAngle"):
                    this.font.italicAngle = value[0].FloatValue;
                    break;
                case var __case_300_22_0 when object.Equals(__case_300_22_0, "isFixedPitch"):
                    this.font.isFixedPitch = value[0].BooleanValue;
                    break;
                case var __case_303_22_0 when object.Equals(__case_303_22_0, "UnderlinePosition"):
                    this.font.underlinePosition = value[0].FloatValue;
                    break;
                case var __case_306_22_0 when object.Equals(__case_306_22_0, "UnderlineThickness"):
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
                case var __case_597_22_0 when object.Equals(__case_597_22_0, "Subrs"):
                    ReadSubrs(lenIV);
                    break;
                case var __case_600_22_0 when object.Equals(__case_600_22_0, "OtherSubrs"):
                    ReadOtherSubrs();
                    break;
                case var __case_603_22_0 when object.Equals(__case_603_22_0, "lenIV"):
                    lenIV = ReadDictValue()[0].IntValue;
                    break;
                case var __case_606_22_0 when object.Equals(__case_606_22_0, "ND"):
                    Read(Token.START_PROC);
                    ReadMaybe(Token.NAME, "noaccess");
                    Read(Token.NAME, "def");
                    Read(Token.END_PROC);
                    ReadMaybe(Token.NAME, "executeonly");
                    ReadMaybe(Token.NAME, "readonly");
                    Read(Token.NAME, "def");
                    break;
                case var __case_616_22_0 when object.Equals(__case_616_22_0, "NP"):
                    Read(Token.START_PROC);
                    ReadMaybe(Token.NAME, "noaccess");
                    Read(Token.NAME);
                    Read(Token.END_PROC);
                    ReadMaybe(Token.NAME, "executeonly");
                    ReadMaybe(Token.NAME, "readonly");
                    Read(Token.NAME, "def");
                    break;
                case var __case_625_22_0 when object.Equals(__case_625_22_0, "RD"):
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
            case var __case_664_18_0 when object.Equals(__case_664_18_0, "BlueValues"):
                this.font.blueValues = ArrayToNumbers(value);
                break;
            case var __case_667_18_0 when object.Equals(__case_667_18_0, "OtherBlues"):
                this.font.otherBlues = ArrayToNumbers(value);
                break;
            case var __case_670_18_0 when object.Equals(__case_670_18_0, "FamilyBlues"):
                this.font.familyBlues = ArrayToNumbers(value);
                break;
            case var __case_673_18_0 when object.Equals(__case_673_18_0, "FamilyOtherBlues"):
                this.font.familyOtherBlues = ArrayToNumbers(value);
                break;
            case var __case_676_18_0 when object.Equals(__case_676_18_0, "BlueScale"):
                this.font.blueScale = value[0].FloatValue;
                break;
            case var __case_679_18_0 when object.Equals(__case_679_18_0, "BlueShift"):
                this.font.blueShift = value[0].IntValue;
                break;
            case var __case_682_18_0 when object.Equals(__case_682_18_0, "BlueFuzz"):
                this.font.blueFuzz = value[0].IntValue;
                break;
            case var __case_685_18_0 when object.Equals(__case_685_18_0, "StdHW"):
                this.font.stdHW = ArrayToNumbers(value);
                break;
            case var __case_688_18_0 when object.Equals(__case_688_18_0, "StdVW"):
                this.font.stdVW = ArrayToNumbers(value);
                break;
            case var __case_691_18_0 when object.Equals(__case_691_18_0, "StemSnapH"):
                this.font.stemSnapH = ArrayToNumbers(value);
                break;
            case var __case_694_18_0 when object.Equals(__case_694_18_0, "StemSnapV"):
                this.font.stemSnapV = ArrayToNumbers(value);
                break;
            case var __case_697_18_0 when object.Equals(__case_697_18_0, "ForceBold"):
                this.font.forceBold = value[0].BooleanValue;
                break;
            case var __case_700_18_0 when object.Equals(__case_700_18_0, "LanguageGroup"):
                this.font.languageGroup = value[0].IntValue;
                break;
            default:
                break;
        }
    }

    void ReadSubrs(int lenIV) {
        var length = Read(Token.INTEGER).IntValue;
        for (int i = 0; i < length; i++) {
            this.font.subrs.Add(null);
        }
        Read(Token.NAME, "array");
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
            if (j < this.font.subrs.Count) {
                this.font.subrs[j] = Decrypt(charstring.Data, CHARSTRING_KEY, lenIV);
            }
            ReadPut();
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
            this.font.charstrings[name] = Decrypt(charstring.Data, CHARSTRING_KEY, lenIV);
            ReadDef();
        }
        Read(Token.NAME, "end");
    }

    void ReadDef() {
        ReadMaybe(Token.NAME, "readonly");
        ReadMaybe(Token.NAME, "noaccess");
        var token = Read(Token.NAME);
        switch (token.Text) {
            case var __case_832_18_0 when object.Equals(__case_832_18_0, "ND"):
            case var __case_833_18_0 when object.Equals(__case_833_18_0, "|-"):
                return;
            case var __case_835_18_0 when object.Equals(__case_835_18_0, "noaccess"):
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
            case var __case_859_18_0 when object.Equals(__case_859_18_0, "NP"):
            case var __case_860_18_0 when object.Equals(__case_860_18_0, "|"):
                return;
            case var __case_862_18_0 when object.Equals(__case_862_18_0, "noaccess"):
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
