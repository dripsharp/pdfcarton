// Mechanically translated from: org/apache/pdfbox/pdfparser/BaseParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfParser;

public abstract class BaseParser {
    static readonly ILogger LOG;

    const long OBJECT_NUMBER_THRESHOLD = 10000000000L;

    const long GENERATION_NUMBER_THRESHOLD = 65535;

    internal static readonly int MAX_LENGTH_LONG;

    static readonly Encoding ALTERNATIVE_CHARSET = null;

    const int MAX_RECURSION_DEPTH = 500;

    static readonly string MAX_RECUSRION_MSG;

    int recursionDepth = 0;

    // Reused for one token after the other. Reading a number, name or string
    // never reads another one before it is done.
    private protected readonly StringBuilder TokenBuffer = new StringBuilder();

    readonly JavaByteArrayOutputStream byteBuffer = new JavaByteArrayOutputStream();

    JavaByteArrayOutputStream EmptyByteBuffer() {
        if (this.byteBuffer.Capacity > 65536) {
            this.byteBuffer.SetLength(0);
            this.byteBuffer.Capacity = 0;
        }
        this.byteBuffer.SetLength(0);
        return this.byteBuffer;
    }

    readonly IDictionary<long, COSObjectKey> keyCache = JavaCompat.NewJavaDictionary<long, COSObjectKey>();

    static BaseParser() {
        LOG = PdfCartonLogger.For(typeof(BaseParser));
        MAX_LENGTH_LONG = JavaCompat.StringValueOf(long.MaxValue).Length;
        MAX_RECUSRION_MSG =
            $"Reached maximum recursion depth {JavaCompat.StringValueOf(MAX_RECURSION_DEPTH)}";
        {
            Encoding cs;
            string charsetName = "Windows-1252";
            try {
                cs = JavaCompat.CharsetForName(charsetName);
            } catch (Exception e) when (e is ArgumentException or NotSupportedException) {
                cs = JavaStandardCharsets.ISO88591;
                LOG.LogWarning(
                    e,
                    "Charset is not supported: {CharsetName}, falling back to {Cs}",
                    charsetName,
                    JavaCompat.CharsetName(cs)
                );
            }
            ALTERNATIVE_CHARSET = cs;
        }
        TRUE = new char[] { 't', 'r', 'u', 'e' };
        FALSE = new char[] { 'f', 'a', 'l', 's', 'e' };
        NULL = new char[] { 'n', 'u', 'l', 'l' };
    }

    readonly JavaCharsetDecoder utf8Decoder = new JavaCharsetDecoder(JavaStandardCharsets.UTF8)
        .ReportErrors(JavaCodingErrorAction.Report)
        .ReportErrors(JavaCodingErrorAction.Report);

    protected internal const int E = 'e';

    protected internal const int N = 'n';

    protected internal const int D = 'd';

    protected internal const int S = 's';

    protected internal const int T = 't';

    protected internal const int R = 'r';

    protected internal const int A = 'a';

    protected internal const int M = 'm';

    protected internal const int O = 'o';

    protected internal const int B = 'b';

    protected internal const int J = 'j';

    public const string Def = "def";

    protected internal const string EndobjString = "endobj";

    protected internal const string EndstreamString = "endstream";

    protected internal const string StreamString = "stream";

    static readonly char[] TRUE;

    static readonly char[] FALSE;

    static readonly char[] NULL;

    protected internal const byte AsciiLf = (byte)10;

    protected internal const byte AsciiCr = (byte)13;

    const byte ASCII_ZERO = (byte)48;

    const byte ASCII_NINE = (byte)57;

    const byte ASCII_SPACE = (byte)32;

    protected internal readonly RandomAccessRead Source = null;

    protected internal COSDocument Document = null;

    internal BaseParser(RandomAccessRead pdfSource) {
        this.Source = pdfSource;
    }

    static bool IsHexDigit(char ch) {
        return IsDigit((int)ch)
            || ((int)ch >= (int)'a' && (int)ch <= (int)'f')
            || ((int)ch >= (int)'A' && (int)ch <= (int)'F');
    }

    protected internal virtual COSObjectKey GetObjectKey(long num, int gen) {
        if (this.Document == null || this.Document.XrefTable.Count == 0) {
            return new COSObjectKey(num, gen);
        }
        var xrefTable = this.Document.XrefTable;
        if (xrefTable.Count > this.keyCache.Count) {
            foreach (var key in JavaCompat.MapKeySet(xrefTable)) {
                JavaCompat.MapPutIfAbsent(this.keyCache, key.InternalHash, key);
            }
        }
        var internalHashCode = COSObjectKey.ComputeInternalHash(num, gen);
        var foundKey = JavaCompat.MapGet(this.keyCache, internalHashCode);
        return foundKey != null ? foundKey : new COSObjectKey(num, gen);
    }

    COSBase ParseCOSDictionaryValue() {
        var numOffset = this.Source.Position;
        var value = ParseDirObject();
        SkipSpaces();
        if (value is not COSNumber || !IsDigit()) {
            return value;
        }
        var genOffset = this.Source.Position;
        var generationNumber = ParseDirObject();
        SkipSpaces();
        ReadExpectedChar('R');
        if (value is not COSInteger) {
            LOG.LogError("expected number, actual={Value} at offset {NumOffset}", value, numOffset);
            return COSNull.Null;
        }
        if (generationNumber is not COSInteger) {
            LOG.LogError(
                "expected number, actual={GenerationNumber} at offset {GenOffset}",
                generationNumber,
                genOffset
            );
            return COSNull.Null;
        }
        var objNumber = ((COSInteger)value).LongValue;
        if (objNumber <= 0) {
            LOG.LogWarning(
                "invalid object number value ={ObjNumber} at offset {NumOffset}",
                objNumber,
                numOffset
            );
            return COSNull.Null;
        }
        var genNumber = ((COSInteger)generationNumber).IntValue;
        if (genNumber < 0) {
            LOG.LogError(
                "invalid generation number value ={GenNumber} at offset {NumOffset}",
                genNumber,
                numOffset
            );
            return COSNull.Null;
        }
        return GetObjectFromPool(GetObjectKey(objNumber, genNumber));
    }

    COSBase GetObjectFromPool(COSObjectKey key) {
        if (this.Document == null) {
            throw new IOException(
                $"object reference {key} at offset {this.Source.Position} in content stream"
            );
        }
        return this.Document.GetObjectFromPool(key);
    }

    protected internal virtual COSDictionary ParseCOSDictionary(bool isDirect) {
        try {
            this.recursionDepth++;
            if (this.recursionDepth > MAX_RECURSION_DEPTH) {
                throw new IOException(MAX_RECUSRION_MSG);
            }
            ReadExpectedChar('<');
            ReadExpectedChar('<');
            SkipSpaces();
            var obj = new COSDictionary();
            obj.IsDirect = isDirect;
            while (true) {
                SkipSpaces();
                var c = (char)this.Source.Peek();
                if ((int)c == (int)'>') {
                    break;
                } else {
                    if ((int)c == (int)'/') {
                        if (!ParseCOSDictionaryNameValuePair(obj)) {
                            return obj;
                        }
                    } else {
                        LOG.LogWarning(
                            "Invalid dictionary, found: '{C}' but expected: '/' at offset {Position}",
                            c,
                            this.Source.Position
                        );
                        if (ReadUntilEndOfCOSDictionary()) {
                            return obj;
                        }
                    }
                }
            }
            try {
                ReadExpectedChar('>');
                ReadExpectedChar('>');
            } catch (IOException) {
                LOG.LogWarning(
                    "Invalid dictionary, can't find end of dictionary at offset {Position}",
                    this.Source.Position
                );
            }
            return obj;
        } finally {
            this.recursionDepth--;
        }
    }

    bool ReadUntilEndOfCOSDictionary() {
        var c = this.Source.Read();
        while (c != -1 && c != (int)'/' && c != (int)'>') {
            if (c == E) {
                c = this.Source.Read();
                if (c == N) {
                    c = this.Source.Read();
                    if (c == D) {
                        c = this.Source.Read();
                        var isStream = c == S
                            && this.Source.Read() == T
                            && this.Source.Read() == R
                            && this.Source.Read() == E
                            && this.Source.Read() == A
                            && this.Source.Read() == M;
                        var isObj = !isStream
                            && c == O
                            && this.Source.Read() == B
                            && this.Source.Read() == J;
                        if (isStream || isObj) {
                            return true;
                        }
                    }
                }
            }
            c = this.Source.Read();
        }
        if (c == -1) {
            return true;
        }
        this.Source.Rewind(1);
        return false;
    }

    bool ParseCOSDictionaryNameValuePair(COSDictionary obj) {
        var key = ParseCOSName();
        if (key == null || key.Value.Length == 0) {
            LOG.LogWarning("Empty COSName at offset {Position}", this.Source.Position);
        }
        var value = ParseCOSDictionaryValue();
        SkipSpaces();
        if (value == null) {
            LOG.LogWarning("Bad dictionary declaration at offset {Position}", this.Source.Position);
            return false;
        } else {
            if (value is COSInteger && !((COSInteger)value).IsValid) {
                LOG.LogWarning(
                    "Skipped out of range number value at offset {Position}",
                    this.Source.Position
                );
            } else {
                value.IsDirect = true;
                obj.SetItem(key, value);
            }
        }
        return true;
    }

    protected internal virtual void SkipWhiteSpaces() {
        var whitespace = this.Source.Read();
        while (ASCII_SPACE == whitespace) {
            whitespace = this.Source.Read();
        }
        if (!SkipLinebreak(whitespace)) {
            this.Source.Rewind(1);
        }
    }

    protected internal virtual bool SkipLinebreak() {
        if (!SkipLinebreak(this.Source.Read())) {
            this.Source.Rewind(1);
            return false;
        }
        return true;
    }

    bool SkipLinebreak(int linebreak) {
        if (IsCR(linebreak)) {
            var next = this.Source.Read();
            if (!IsLF(next)) {
                this.Source.Rewind(1);
            }
        } else {
            if (!IsLF(linebreak)) {
                return false;
            }
        }
        return true;
    }

    byte[] threeBytes;

    int CheckForEndOfString(int bracesParameter) {
        if (bracesParameter == 0) {
            return 0;
        }
        var nextThreeBytes = this.threeBytes ??= new byte[3];
        var amountRead = this.Source.Read(nextThreeBytes);
        if (amountRead > 0) {
            this.Source.Rewind(amountRead);
        }
        if (amountRead < 3) {
            return bracesParameter;
        }
        if (((nextThreeBytes[0] == AsciiCr || nextThreeBytes[0] == AsciiLf)
                && (nextThreeBytes[1] == (int)'/' || nextThreeBytes[1] == (int)'>')
            )
            || (nextThreeBytes[0] == AsciiCr
                && nextThreeBytes[1] == AsciiLf
                && (nextThreeBytes[2] == (int)'/' || nextThreeBytes[2] == (int)'>')
            )
        ) {
            return 0;
        }
        return bracesParameter;
    }

    protected internal virtual COSString ParseCOSString() {
        var nextChar = (char)this.Source.Read();
        if ((int)nextChar == (int)'<') {
            return ParseCOSHexString();
        } else {
            if ((int)nextChar != (int)'(') {
                throw new IOException(
                    $"parseCOSString string should start with '(' or '<' and not '{nextChar}' at offset {this.Source.Position}"
                );
            }
        }
        var @out = EmptyByteBuffer();
        int braces = 1;
        var c = this.Source.Read();
        while (braces > 0 && c != -1) {
            var ch = (char)c;
            int nextc = -2;
            if ((int)ch == (int)')') {
                braces--;
                braces = CheckForEndOfString(braces);
                if (braces != 0) {
                    @out.WriteByte((byte)(int)ch);
                }
            } else {
                if ((int)ch == (int)'(') {
                    braces++;
                    @out.WriteByte((byte)(int)ch);
                } else {
                    if ((int)ch == (int)'\\') {
                        var next = (char)this.Source.Read();
                        switch (next) {
                            case 'n':
                                @out.WriteByte((byte)(int)'\n');
                                break;
                            case 'r':
                                @out.WriteByte((byte)(int)'\r');
                                break;
                            case 't':
                                @out.WriteByte((byte)(int)'\t');
                                break;
                            case 'b':
                                @out.WriteByte((byte)(int)'\b');
                                break;
                            case 'f':
                                @out.WriteByte((byte)(int)'\f');
                                break;
                            case ')':
                                braces = CheckForEndOfString(braces);
                                if (braces != 0) {
                                    @out.WriteByte((byte)(int)next);
                                } else {
                                    @out.WriteByte((byte)(int)'\\');
                                }
                                break;
                            case '(':
                            case '\\':
                                @out.WriteByte((byte)(int)next);
                                break;
                            case var __case_612_26_0
                                when __case_612_26_0 == unchecked((char)AsciiLf):
                            case var __case_613_26_0
                                when __case_613_26_0 == unchecked((char)AsciiCr):
                                c = this.Source.Read();
                                while (IsEOL(c) && c != -1) {
                                    c = this.Source.Read();
                                }
                                nextc = c;
                                break;
                            case '0':
                            case '1':
                            case '2':
                            case '3':
                            case '4':
                            case '5':
                            case '6':
                            case '7':
                                var octal = new StringBuilder();
                                octal.Append(next);
                                c = this.Source.Read();
                                var digit = (char)c;
                                if ((int)digit >= (int)'0' && (int)digit <= (int)'7') {
                                    octal.Append(digit);
                                    c = this.Source.Read();
                                    digit = (char)c;
                                    if ((int)digit >= (int)'0' && (int)digit <= (int)'7') {
                                        octal.Append(digit);
                                    } else {
                                        nextc = c;
                                    }
                                } else {
                                    nextc = c;
                                }
                                int character = 0;
                                try {
                                    character = JavaCompat.ParseInt(octal.ToString(), 8);
                                } catch (JavaNumberFormatException e) {
                                    throw new IOException(
                                        $"Error: Expected octal character, actual='{JavaCompat.StringValueOf(octal)}'",
                                        e
                                    );
                                }
                                @out.WriteByte((byte)character);
                                break;
                            default:
                                @out.WriteByte((byte)(int)next);
                                break;
                        }
                    } else {
                        @out.WriteByte((byte)(int)ch);
                    }
                }
            }
            if (nextc != -2) {
                c = nextc;
            } else {
                c = this.Source.Read();
            }
        }
        if (c != -1) {
            this.Source.Rewind(1);
        }
        return COSString.Owning(@out.ToArray());
    }

    COSString ParseCOSHexString() {
        var sBuf = new StringBuilder();
        while (true) {
            var c = this.Source.Read();
            if (IsHexDigit((char)c)) {
                sBuf.Append((char)c);
            } else {
                if (c == (int)'>') {
                    break;
                } else {
                    if (c < 0) {
                        throw new IOException("Missing closing bracket for hex string. Reached EOS.");
                    } else {
                        if (c == (int)' '
                            || c == (int)'\n'
                            || c == (int)'\t'
                            || c == (int)'\r'
                            || c == (int)'\b'
                            || c == (int)'\f'
                        ) {
                            continue;
                        } else {
                            if ((sBuf.Length % 2) != 0) {
                                sBuf.Remove(sBuf.Length - 1, 1);
                            }
                            do {
                                c = this.Source.Read();
                            } while (c != (int)'>' && c >= 0);
                            if (c < 0) {
                                throw new IOException(
                                    "Missing closing bracket for hex string. Reached EOS."
                                );
                            }
                            break;
                        }
                    }
                }
            }
        }
        return COSString.ParseHex(sBuf.ToString());
    }

    protected internal virtual COSArray ParseCOSArray() {
        try {
            this.recursionDepth++;
            if (this.recursionDepth > MAX_RECURSION_DEPTH) {
                throw new IOException(MAX_RECUSRION_MSG);
            }
            var startPosition = this.Source.Position;
            ReadExpectedChar('[');
            var po = new COSArray();
            COSBase pbo;
            SkipSpaces();
            int i;
            while ((i = this.Source.Peek()) > 0 && (char)i != (int)']') {
                pbo = ParseDirObject();
                if (pbo is COSObject) {
                    pbo = null;
                    if (po.Count > 1 && po.Get(po.Count - 1) is COSInteger) {
                        var genNumber = (COSInteger)po.Remove(po.Count - 1);
                        if (po.Count > 0 && po.Get(po.Count - 1) is COSInteger) {
                            var number = (COSInteger)po.Remove(po.Count - 1);
                            if (number.LongValue >= 0 && genNumber.IntValue >= 0) {
                                var key = GetObjectKey(number.LongValue, genNumber.IntValue);
                                pbo = GetObjectFromPool(key);
                            } else {
                                LOG.LogWarning(
                                    "Invalid value(s) for an object key {LongValue} {IntValue}",
                                    number.LongValue,
                                    genNumber.IntValue
                                );
                            }
                        }
                    }
                }
                if (pbo == null) {
                    LOG.LogWarning(
                        "Corrupt array element at offset {Position}, start offset: {StartPosition}",
                        this.Source.Position,
                        startPosition
                    );
                    var isThisTheEnd = ReadString();
                    if (isThisTheEnd.Length == 0 && this.Source.Peek() == (int)'[') {
                        return po;
                    }
                    this.Source.Rewind(
                        JavaCompat
                            .StringGetBytes(isThisTheEnd, JavaStandardCharsets.ISO88591)
                            .Length
                    );
                    if (EndobjString == isThisTheEnd || EndstreamString == isThisTheEnd) {
                        return po;
                    }
                } else {
                    po.Add(pbo);
                }
                SkipSpaces();
            }
            this.Source.Read();
            SkipSpaces();
            return po;
        } finally {
            this.recursionDepth--;
        }
    }

    protected internal virtual bool IsEndOfName(int ch) {
        switch (ch) {
            case var __case_855_14_0 when __case_855_14_0 == ASCII_SPACE:
            case var __case_856_14_0 when __case_856_14_0 == AsciiCr:
            case var __case_857_14_0 when __case_857_14_0 == AsciiLf:
            case 9:
            case '>':
            case '<':
            case '[':
            case '/':
            case ']':
            case ')':
            case '(':
            case 0:
            case '\f':
            case '%':
            case var __case_869_14_0 when __case_869_14_0 == -1:
                return true;
            default:
                return false;
        }
    }

    protected internal virtual COSName ParseCOSName() {
        ReadExpectedChar('/');
        var buffer = EmptyByteBuffer();
        var c = this.Source.Read();
        while (!IsEndOfName(c)) {
            var ch = c;
            if (ch == (int)'#') {
                var ch1 = this.Source.Read();
                var ch2 = this.Source.Read();
                if (IsHexDigit((char)ch1) && IsHexDigit((char)ch2)) {
                    var hex = $"{JavaCompat.CodePointToString((char)ch1)}{(char)ch2}";
                    try {
                        buffer.WriteByte((byte)JavaCompat.ParseInt(hex, 16));
                    } catch (JavaNumberFormatException e) {
                        throw new IOException($"Error: expected hex digit, actual='{hex}'", e);
                    }
                    c = this.Source.Read();
                } else {
                    if (ch2 == -1 || ch1 == -1) {
                        LOG.LogError("Premature EOF in BaseParser#parseCOSName");
                        c = -1;
                        break;
                    }
                    this.Source.Rewind(1);
                    c = ch1;
                    buffer.WriteByte((byte)ch);
                }
            } else {
                buffer.WriteByte((byte)ch);
                c = this.Source.Read();
            }
        }
        if (c != -1) {
            this.Source.Rewind(1);
        }
        return COSName.GetPDFName(
            new ReadOnlySpan<byte>(buffer.GetBuffer(), 0, (int)buffer.Length)
        );
    }

    string DecodeBuffer(JavaByteArrayOutputStream buffer) {
        try {
            return this.utf8Decoder.Decode(JavaByteBuffer.wrap(buffer.ToArray()));
        } catch (DecoderFallbackException e) {
            LOG.LogDebug(
                e,
                "Buffer could not be decoded using StandardCharsets.UTF_8 - trying {ALTERNATIVECHARSET}",
                JavaCompat.CharsetName(ALTERNATIVE_CHARSET)
            );
            return JavaCompat.MemoryStreamToString(
                buffer,
                JavaCompat.CharsetName(ALTERNATIVE_CHARSET)
            );
        }
    }

    protected internal virtual COSBase ParseDirObject() {
        try {
            this.recursionDepth++;
            if (this.recursionDepth > MAX_RECURSION_DEPTH) {
                throw new IOException(MAX_RECUSRION_MSG);
            }
            SkipSpaces();
            var c = (char)this.Source.Peek();
            switch (c) {
                case '<':
                    this.Source.Read();
                    c = (char)this.Source.Peek();
                    this.Source.Rewind(1);
                    return (int)c == (int)'<'
                        ? (COSBase)ParseCOSDictionary(true)
                        : (COSBase)ParseCOSString();
                case '[':
                    return ParseCOSArray();
                case '(':
                    return ParseCOSString();
                case '/':
                    return ParseCOSName();
                case 'n':
                    ReadExpectedString(NULL, false);
                    return COSNull.Null;
                case 't':
                    ReadExpectedString(TRUE, false);
                    return COSBoolean.True;
                case 'f':
                    ReadExpectedString(FALSE, false);
                    return COSBoolean.False;
                case 'R':
                    this.Source.Read();
                    return new COSObject((COSBase)null);
                case var __case_1010_21_0 when __case_1010_21_0 == unchecked((char)-1):
                    return null;
                default:
                    if (JavaCompat.IsDigit(c)
                        || (int)c == (int)'-'
                        || (int)c == (int)'+'
                        || (int)c == (int)'.'
                    ) {
                        return ParseCOSNumber();
                    }
                    var startOffset = this.Source.Position;
                    var badString = ReadString();
                    if (badString.Length == 0) {
                        var peek = this.Source.Peek();
                        throw new IOException(
                            $"Unknown dir object c='{c}' cInt={(int)c} peek='{(char)peek}' peekInt={peek} at offset {this.Source.Position} (start offset: {startOffset})"
                        );
                    }
                    if (EndobjString == badString || EndstreamString == badString) {
                        this.Source.Rewind(
                            JavaCompat
                                .StringGetBytes(badString, JavaStandardCharsets.ISO88591)
                                .Length
                        );
                    } else {
                        LOG.LogWarning(
                            "Skipped unexpected dir object = '{BadString}' at offset {Position} (start offset: {StartOffset})",
                            badString,
                            this.Source.Position,
                            startOffset
                        );
                        return this is PDFStreamParser ? (COSBase)null : (COSBase)COSNull.Null;
                    }
                    break;
            }
            return null;
        } finally {
            this.recursionDepth--;
        }
    }

    // Numbers a content stream has used, so that it can share them. Null for documents.
    private protected COSFloat[] RecentFloats;

    COSNumber ParseCOSNumber() {
        var buf = this.TokenBuffer.Clear();
        var ic = this.Source.Read();
        var c = (char)ic;
        while (JavaCompat.IsDigit(c)
            || (int)c == (int)'-'
            || (int)c == (int)'+'
            || (int)c == (int)'.'
            || (int)c == (int)'E'
            || (int)c == (int)'e'
        ) {
            buf.Append(c);
            ic = this.Source.Read();
            c = (char)ic;
        }
        if (ic != -1) {
            this.Source.Rewind(1);
        }
        var lastc = buf[buf.Length - 1];
        if ((int)lastc == (int)'e' || (int)lastc == (int)'E') {
            buf.Remove(buf.Length - 1, 1);
            this.Source.Rewind(1);
        }
        return COSNumber.Get(buf, ref this.RecentFloats);
    }

    protected internal virtual string ReadString() {
        SkipSpaces();
        var buffer = this.TokenBuffer.Clear();
        var c = this.Source.Read();
        while (!IsEndOfName(c)) {
            buffer.Append((char)c);
            c = this.Source.Read();
        }
        if (c != -1) {
            this.Source.Rewind(1);
        }
        return buffer.ToString();
    }

    protected internal void ReadExpectedString(char[] expectedString, bool skipSpaces) {
        SkipSpaces();
        foreach (var c in expectedString) {
            if (this.Source.Read() != (int)c) {
                throw new IOException(
                    $"Expected string '{new string(expectedString)}' but missed at character '{c}' at offset {this.Source.Position}"
                );
            }
        }
        SkipSpaces();
    }

    protected internal virtual void ReadExpectedChar(char ec) {
        var c = (char)this.Source.Read();
        if ((int)c != (int)ec) {
            throw new IOException($"expected='{ec}' actual='{c}' at offset {this.Source.Position}");
        }
    }

    protected internal virtual string ReadString(int length) {
        SkipSpaces();
        var c = this.Source.Read();
        var buffer = new StringBuilder(length);
        while (!IsWhitespace(c)
            && c != -1
            && buffer.Length < length
            && c != (int)'['
            && c != (int)'<'
            && c != (int)'('
            && c != (int)'/'
        ) {
            buffer.Append((char)c);
            c = this.Source.Read();
        }
        if (c != -1) {
            this.Source.Rewind(1);
        }
        return buffer.ToString();
    }

    protected internal virtual bool IsClosing() {
        return this.Source.Peek() == (int)']';
    }

    protected internal virtual bool IsClosing(int c) {
        return c == (int)']';
    }

    protected internal virtual string ReadLine() {
        if (this.Source.IsEOF) {
            throw new IOException($"Error: End-of-File, expected line at offset {this.Source.Position}");
        }
        var buffer = new StringBuilder(11);
        int c;
        while ((c = this.Source.Read()) != -1) {
            if (IsEOL(c)) {
                break;
            }
            buffer.Append((char)c);
        }
        if (IsCR(c) && IsLF(this.Source.Peek())) {
            this.Source.Read();
        }
        return buffer.ToString();
    }

    protected internal virtual bool IsEOL() {
        return IsEOL(this.Source.Peek());
    }

    protected internal virtual bool IsEOF => this.Source.IsEOF;

    protected internal virtual bool IsEOL(int c) {
        return IsLF(c) || IsCR(c);
    }

    bool IsLF(int c) {
        return AsciiLf == c;
    }

    bool IsCR(int c) {
        return AsciiCr == c;
    }

    protected internal virtual bool IsWhitespace() {
        return IsWhitespace(this.Source.Peek());
    }

    protected internal static bool IsWhitespace(int c) {
        // Bits 0, 9 (tab), 10 (LF), 12 (FF), 13 (CR) and 32 (space).
        return (uint)c <= 32 && ((0x100003601UL >> c) & 1) != 0;
    }

    protected internal virtual bool IsSpace() {
        return IsSpace(this.Source.Peek());
    }

    protected internal virtual bool IsSpace(int c) {
        return ASCII_SPACE == c;
    }

    protected internal virtual bool IsDigit() {
        return IsDigit(this.Source.Peek());
    }

    protected internal static bool IsDigit(int c) {
        return c >= ASCII_ZERO && c <= ASCII_NINE;
    }

    protected internal virtual void SkipSpaces() {
        var c = this.Source.Read();
        while (IsWhitespace(c) || c == 37) {
            if (c == 37) {
                c = this.Source.Read();
                while (!IsEOL(c) && c != -1) {
                    c = this.Source.Read();
                }
            } else {
                c = this.Source.Read();
            }
        }
        if (c != -1) {
            this.Source.Rewind(1);
        }
    }

    protected internal virtual long ReadObjectNumber() {
        var retval = ReadLong();
        if (retval < 0 || retval >= OBJECT_NUMBER_THRESHOLD) {
            throw new IOException($"Object Number '{retval}' has more than 10 digits or is negative");
        }
        return retval;
    }

    protected internal virtual int ReadGenerationNumber() {
        var retval = ReadInt();
        if (retval < 0 || retval > GENERATION_NUMBER_THRESHOLD) {
            throw new IOException($"Generation Number '{retval}' has more than 5 digits");
        }
        return retval;
    }

    protected internal virtual int ReadInt() {
        SkipSpaces();
        int retval = 0;
        if (ReadDigits(9, out long digits)) {
            return (int)digits;
        }
        var intBuffer = ReadStringNumber();
        try {
            retval = JavaCompat.ParseInt(intBuffer.ToString(), 10);
        } catch (JavaNumberFormatException e) {
            this.Source.Rewind(
                JavaCompat
                    .StringGetBytes(intBuffer.ToString(), JavaStandardCharsets.ISO88591)
                    .Length
            );
            throw new IOException(
                $"Error: Expected an integer type at offset {this.Source.Position}, instead got '{JavaCompat.StringValueOf(intBuffer)}'",
                e
            );
        }
        return retval;
    }

    protected internal virtual long ReadLong() {
        SkipSpaces();
        long retval = 0;
        if (ReadDigits(18, out retval)) {
            return retval;
        }
        var longBuffer = ReadStringNumber();
        try {
            retval = JavaCompat.ParseLong(longBuffer.ToString());
        } catch (JavaNumberFormatException e) {
            this.Source.Rewind(
                JavaCompat
                    .StringGetBytes(longBuffer.ToString(), JavaStandardCharsets.ISO88591)
                    .Length
            );
            throw new IOException(
                $"Error: Expected a long type at offset {this.Source.Position}, instead got '{JavaCompat.StringValueOf(longBuffer)}'",
                e
            );
        }
        return retval;
    }

    // Reads a whole number of up to maxDigits digits. Otherwise false, back where it began.
    bool ReadDigits(int maxDigits, out long value) {
        value = 0;
        int count = 0;
        var c = this.Source.Read();
        while (c >= (int)'0' && c <= (int)'9' && count < maxDigits) {
            value = value * 10 + (c - (int)'0');
            count++;
            c = this.Source.Read();
        }
        if (c != -1) {
            this.Source.Rewind(1);
        }
        if (count > 0 && !(c >= (int)'0' && c <= (int)'9')) {
            return true;
        }
        if (count > 0) {
            this.Source.Rewind(count);
        }
        return false;
    }

    protected internal StringBuilder ReadStringNumber() {
        int lastByte;
        var buffer = new StringBuilder();
        while ((lastByte = this.Source.Read()) >= (int)'0' && lastByte <= (int)'9') {
            buffer.Append((char)lastByte);
            if (buffer.Length > MAX_LENGTH_LONG) {
                throw new IOException(
                    $"Number '{JavaCompat.StringValueOf(buffer)}' is getting too long, stop reading at offset {this.Source.Position}"
                );
            }
        }
        if (lastByte != -1) {
            this.Source.Rewind(1);
        }
        return buffer;
    }
}
