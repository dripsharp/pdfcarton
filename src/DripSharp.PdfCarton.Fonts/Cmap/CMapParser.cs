// Mechanically translated from: org/apache/fontbox/cmap/CMapParser.java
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
using System.Text;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class CMapParser {
    const string MARK_END_OF_DICTIONARY = ">>";

    const string MARK_END_OF_ARRAY = "]";

    readonly byte[] tokenParserByteBuffer = new byte[512];

    bool strictMode = false;

    public CMapParser() { }

    public CMapParser(bool strictMode) {
        this.strictMode = strictMode;
    }

    public virtual CMap ParsePredefined(string name) {
        using (var randomAccessRead = GetExternalCMap(name)) {
            this.strictMode = false;
            return Parse(randomAccessRead);
        }
    }

    public virtual CMap Parse(RandomAccessRead randomAccessRead) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var result = new CMap();
        object previousToken = null;
        var token = ParseNextToken(randomAccessRead);
        while (token != null) {
            if (token is Operator) {
                var op = (Operator)token;
                if (op.op == "endcmap") {
                    break;
                }
                if (op.op == "usecmap" && previousToken is LiteralName) {
                    ParseUsecmap((LiteralName)previousToken, result);
                } else {
                    if (previousToken is IConvertible) {
                        if (op.op == "begincodespacerange") {
                            ParseBegincodespacerange(
                                (IConvertible)previousToken,
                                randomAccessRead,
                                result
                            );
                        } else {
                            if (op.op == "beginbfchar") {
                                ParseBeginbfchar(
                                    (IConvertible)previousToken,
                                    randomAccessRead,
                                    result
                                );
                            } else {
                                if (op.op == "beginbfrange") {
                                    ParseBeginbfrange(
                                        (IConvertible)previousToken,
                                        randomAccessRead,
                                        result
                                    );
                                } else {
                                    if (op.op == "begincidchar") {
                                        ParseBegincidchar(
                                            (IConvertible)previousToken,
                                            randomAccessRead,
                                            result
                                        );
                                    } else {
                                        if (op.op == "begincidrange" && previousToken is int) {
                                            ParseBegincidrange(
                                                ((int?)previousToken).Value,
                                                randomAccessRead,
                                                result
                                            );
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            } else {
                if (token is LiteralName) {
                    ParseLiteralName((LiteralName)token, randomAccessRead, result);
                }
            }
            previousToken = token;
            token = ParseNextToken(randomAccessRead);
        }
        return result;
    }

    void ParseUsecmap(LiteralName useCmapName, CMap result) {
        using (var randomAccessRead = GetExternalCMap(useCmapName.name)) {
            var useCMap = Parse(randomAccessRead);
            result.UseCmap(useCMap);
        }
    }

    void ParseLiteralName(LiteralName literal, RandomAccessRead randomAccessRead, CMap result) {
        switch (literal.name) {
            case var __case_154_18_0 when object.Equals(__case_154_18_0, "WMode"): {
                var next = ParseNextToken(randomAccessRead);
                if (next is int) {
                    result.WMode = ((int?)next).Value;
                }
                break;
            }
            case var __case_163_18_0 when object.Equals(__case_163_18_0, "CMapName"): {
                var next = ParseNextToken(randomAccessRead);
                if (next is LiteralName) {
                    result.Name = ((LiteralName)next).name;
                }
                break;
            }
            case var __case_172_18_0 when object.Equals(__case_172_18_0, "CMapVersion"): {
                var next = ParseNextToken(randomAccessRead);
                if (next is IConvertible) {
                    result.Version = JavaCompat.StringValueOf(next);
                } else {
                    if (next is string) {
                        result.Version = (string)next;
                    }
                }
                break;
            }
            case var __case_185_18_0 when object.Equals(__case_185_18_0, "CMapType"): {
                var next = ParseNextToken(randomAccessRead);
                if (next is int) {
                    result.Type = ((int?)next).Value;
                }
                break;
            }
            case var __case_194_18_0 when object.Equals(__case_194_18_0, "Registry"): {
                var next = ParseNextToken(randomAccessRead);
                if (next is string) {
                    result.Registry = (string)next;
                }
                break;
            }
            case var __case_203_18_0 when object.Equals(__case_203_18_0, "Ordering"): {
                var next = ParseNextToken(randomAccessRead);
                if (next is string) {
                    result.Ordering = (string)next;
                }
                break;
            }
            case var __case_212_18_0 when object.Equals(__case_212_18_0, "Supplement"): {
                var next = ParseNextToken(randomAccessRead);
                if (next is int) {
                    result.Supplement = ((int?)next).Value;
                }
                break;
            }
            default:
                break;
        }
    }

    void CheckExpectedOperator(Operator @operator, string expectedOperatorName, string rangeName) {
        if (@operator.op != expectedOperatorName) {
            throw new IOException(
                $"Error : ~{rangeName} contains an unexpected operator : {@operator.op}"
            );
        }
    }

    void ParseBegincodespacerange(
        IConvertible cosCount,
        RandomAccessRead randomAccessRead,
        CMap result
    ) {
        for (int j = 0; j < JavaCompat.NumberIntValue(cosCount); j++) {
            var nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is Operator) {
                CheckExpectedOperator((Operator)nextToken, "endcodespacerange", "codespacerange");
                break;
            }
            if (nextToken is not byte[]) {
                throw new IOException("start range missing");
            }
            var startRange = (byte[])nextToken;
            var endRange = ParseByteArray(randomAccessRead);
            try {
                result.AddCodespaceRange(new CodespaceRange(startRange, endRange));
            } catch (ArgumentException ex) {
                throw new IOException(null, ex);
            }
        }
    }

    void ParseBeginbfchar(IConvertible cosCount, RandomAccessRead randomAccessRead, CMap result) {
        for (int j = 0; j < JavaCompat.NumberIntValue(cosCount); j++) {
            var nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is Operator) {
                CheckExpectedOperator((Operator)nextToken, "endbfchar", "bfchar");
                break;
            }
            if (nextToken is not byte[]) {
                throw new IOException("input code missing");
            }
            var inputCode = (byte[])nextToken;
            nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is byte[]) {
                var bytes = (byte[])nextToken;
                var value = CreateStringFromBytes(bytes);
                result.AddCharMapping(inputCode, value);
            } else {
                if (nextToken is LiteralName) {
                    result.AddCharMapping(inputCode, ((LiteralName)nextToken).name);
                } else {
                    throw new IOException(
                        $"Error parsing CMap beginbfchar, expected{{COSString or COSName}} and not {JavaCompat.StringValueOf(nextToken)}"
                    );
                }
            }
        }
    }

    void ParseBegincidrange(int numberOfLines, RandomAccessRead randomAccessRead, CMap result) {
        for (int n = 0; n < numberOfLines; n++) {
            var nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is Operator) {
                CheckExpectedOperator((Operator)nextToken, "endcidrange", "cidrange");
                break;
            }
            if (nextToken is not byte[]) {
                throw new IOException("start code missing");
            }
            var startCode = (byte[])nextToken;
            var endCode = ParseByteArray(randomAccessRead);
            var mappedCode = JavaCompat.UnboxObject<int>(ParseInteger(randomAccessRead));
            if (startCode.Length == endCode.Length) {
                if (JavaCompat.ArrayEquals(startCode, endCode)) {
                    result.AddCIDMapping(startCode, mappedCode);
                } else {
                    result.AddCIDRange(startCode, endCode, mappedCode);
                }
            } else {
                throw new IOException("Error : ~cidrange values must not have different byte lengths");
            }
        }
    }

    void ParseBegincidchar(IConvertible cosCount, RandomAccessRead randomAccessRead, CMap result) {
        for (int j = 0; j < JavaCompat.NumberIntValue(cosCount); j++) {
            var nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is Operator) {
                CheckExpectedOperator((Operator)nextToken, "endcidchar", "cidchar");
                break;
            }
            if (nextToken is not byte[]) {
                throw new IOException("input code missing");
            }
            var inputCode = (byte[])nextToken;
            var mappedCID = JavaCompat.UnboxObject<int>(ParseInteger(randomAccessRead));
            result.AddCIDMapping(inputCode, mappedCID);
        }
    }

    void ParseBeginbfrange(IConvertible cosCount, RandomAccessRead randomAccessRead, CMap result) {
        for (int j = 0; j < JavaCompat.NumberIntValue(cosCount); j++) {
            var nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is Operator) {
                CheckExpectedOperator((Operator)nextToken, "endbfrange", "bfrange");
                break;
            }
            if (nextToken is not byte[]) {
                throw new IOException("start code missing");
            }
            var startCode = (byte[])nextToken;
            nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is Operator) {
                CheckExpectedOperator((Operator)nextToken, "endbfrange", "bfrange");
                break;
            }
            if (nextToken is not byte[]) {
                throw new IOException("end code missing");
            }
            var endCode = (byte[])nextToken;
            var start = CMap.ToInt(startCode);
            var end = CMap.ToInt(endCode);
            if (end < start) {
                break;
            }
            nextToken = ParseNextToken(randomAccessRead);
            if (nextToken is IList<object>) {
                var array = JavaCompat.CastList<byte[]>(nextToken);
                if (array.Count > 0 && array.Count >= end - start) {
                    AddMappingFrombfrange(result, startCode, array);
                }
            } else {
                if (nextToken is byte[]) {
                    var tokenBytes = (byte[])nextToken;
                    if (tokenBytes.Length > 0) {
                        if (tokenBytes.Length == 2
                            && start == 0
                            && end == 65535
                            && tokenBytes[0] == 0
                            && tokenBytes[1] == 0
                        ) {
                            for (int i = 0; i < 256; i++) {
                                startCode[0] = (byte)i;
                                startCode[1] = (byte)0;
                                tokenBytes[0] = (byte)i;
                                tokenBytes[1] = (byte)0;
                                AddMappingFrombfrange(result, startCode, 256, tokenBytes);
                            }
                        } else {
                            AddMappingFrombfrange(result, startCode, end - start + 1, tokenBytes);
                        }
                    }
                }
            }
        }
    }

    void AddMappingFrombfrange(CMap cmap, byte[] startCode, IList<byte[]> tokenBytesList) {
        foreach (var tokenBytes in tokenBytesList) {
            var value = CreateStringFromBytes(tokenBytes);
            cmap.AddCharMapping(startCode, value);
            Increment(startCode, startCode.Length - 1, false);
        }
    }

    // Ranges can map every code any number of times. No real CMap maps this many.
    const int maxRangeMappings = 1000000;

    int rangeMappings;

    void AddMappingFrombfrange(CMap cmap, byte[] startCode, int values, byte[] tokenBytes) {
        for (int i = 0; i < values; i++) {
            if (++this.rangeMappings > maxRangeMappings) {
                throw new IOException("Too many mappings in bfrange");
            }
            var value = CreateStringFromBytes(tokenBytes);
            cmap.AddCharMapping(startCode, value);
            if (!Increment(tokenBytes, tokenBytes.Length - 1, this.strictMode)) {
                break;
            }
            Increment(startCode, startCode.Length - 1, false);
        }
    }

    RandomAccessRead GetExternalCMap(string name) {
        var @is = JavaCompat.ClassGetResourceAsStream(((object)this).GetType(), name);
        if (@is == null) {
            throw new IOException($"Error: Could not find referenced cmap stream {name}");
        }
        return RandomAccessReadBuffer.CreateBufferFromStream(@is);
    }

    object ParseNextToken(RandomAccessRead randomAccessRead) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var nextByte = randomAccessRead.Read();
        while (nextByte == 9 || nextByte == 32 || nextByte == 13 || nextByte == 10) {
            nextByte = randomAccessRead.Read();
        }
        switch (nextByte) {
            case var __case_496_14_0 when __case_496_14_0 == '%':
                return ReadLine(randomAccessRead, nextByte);
            case var __case_498_14_0 when __case_498_14_0 == '(':
                return ReadString(randomAccessRead);
            case var __case_500_14_0 when __case_500_14_0 == '>':
                if (randomAccessRead.Read() == (int)'>') {
                    return MARK_END_OF_DICTIONARY;
                } else {
                    throw new IOException("Error: expected the end of a dictionary.");
                }
            case var __case_509_14_0 when __case_509_14_0 == ']':
                return MARK_END_OF_ARRAY;
            case var __case_511_14_0 when __case_511_14_0 == '[':
                return ReadArray(randomAccessRead);
            case var __case_513_14_0 when __case_513_14_0 == '<':
                return ReadDictionary(randomAccessRead);
            case var __case_515_14_0 when __case_515_14_0 == '/':
                return ReadLiteralName(randomAccessRead);
            case var __case_517_14_0 when __case_517_14_0 == -1: {
                break;
            }
            case var __case_522_14_0 when __case_522_14_0 == '0':
            case var __case_523_14_0 when __case_523_14_0 == '1':
            case var __case_524_14_0 when __case_524_14_0 == '2':
            case var __case_525_14_0 when __case_525_14_0 == '3':
            case var __case_526_14_0 when __case_526_14_0 == '4':
            case var __case_527_14_0 when __case_527_14_0 == '5':
            case var __case_528_14_0 when __case_528_14_0 == '6':
            case var __case_529_14_0 when __case_529_14_0 == '7':
            case var __case_530_14_0 when __case_530_14_0 == '8':
            case var __case_531_14_0 when __case_531_14_0 == '9':
                return ReadNumber(randomAccessRead, nextByte);
            default:
                return ReadOperator(randomAccessRead, nextByte);
        }
        return null;
    }

    int? ParseInteger(RandomAccessRead randomAccessRead) {
        var nextToken = ParseNextToken(randomAccessRead);
        if (nextToken == null) {
            throw new IOException("expected integer value is missing");
        }
        if (nextToken is int) {
            return (int?)nextToken;
        }
        throw new IOException("invalid type for next token");
    }

    byte[] ParseByteArray(RandomAccessRead randomAccessRead) {
        var nextToken = ParseNextToken(randomAccessRead);
        if (nextToken == null) {
            throw new IOException("expected byte[] value is missing");
        }
        if (nextToken is byte[]) {
            return (byte[])nextToken;
        }
        throw new IOException("invalid type for next token");
    }

    IList<object> ReadArray(RandomAccessRead randomAccessRead) {
        IList<object> list = new List<object>();
        var nextToken = ParseNextToken(randomAccessRead);
        while (nextToken != null && !JavaCompat.Equals(MARK_END_OF_ARRAY, nextToken)) {
            list.Add(nextToken);
            nextToken = ParseNextToken(randomAccessRead);
        }
        return list;
    }

    string ReadString(RandomAccessRead randomAccessRead) {
        var buffer = new StringBuilder();
        var stringByte = randomAccessRead.Read();
        while (stringByte != -1 && stringByte != (int)')') {
            buffer.Append((char)stringByte);
            stringByte = randomAccessRead.Read();
        }
        return buffer.ToString();
    }

    string ReadLine(RandomAccessRead randomAccessRead, int firstByte) {
        var nextByte = firstByte;
        var buffer = new StringBuilder();
        buffer.Append((char)nextByte);
        ReadUntilEndOfLine(randomAccessRead, buffer);
        return buffer.ToString();
    }

    LiteralName ReadLiteralName(RandomAccessRead randomAccessRead) {
        var buffer = new StringBuilder();
        var stringByte = randomAccessRead.Read();
        while (!IsWhitespaceOrEOF(stringByte) && !IsDelimiter(stringByte)) {
            buffer.Append((char)stringByte);
            stringByte = randomAccessRead.Read();
        }
        if (IsDelimiter(stringByte)) {
            randomAccessRead.Rewind(1);
        }
        return new LiteralName(buffer.ToString());
    }

    Operator ReadOperator(RandomAccessRead randomAccessRead, int firstByte) {
        var nextByte = firstByte;
        var buffer = new StringBuilder();
        buffer.Append((char)nextByte);
        nextByte = randomAccessRead.Read();
        while (!IsWhitespaceOrEOF(nextByte) && !IsDelimiter(nextByte) && !JavaCompat.IsDigit(nextByte)) {
            buffer.Append((char)nextByte);
            nextByte = randomAccessRead.Read();
        }
        if (IsDelimiter(nextByte) || JavaCompat.IsDigit(nextByte)) {
            randomAccessRead.Rewind(1);
        }
        return new Operator(buffer.ToString());
    }

    IConvertible ReadNumber(RandomAccessRead randomAccessRead, int firstByte) {
        var nextByte = firstByte;
        var buffer = new StringBuilder();
        buffer.Append((char)nextByte);
        nextByte = randomAccessRead.Read();
        while (!IsWhitespaceOrEOF(nextByte)
            && (JavaCompat.IsDigit((char)nextByte) || nextByte == (int)'.')
        ) {
            buffer.Append((char)nextByte);
            nextByte = randomAccessRead.Read();
        }
        if (nextByte != -1) {
            randomAccessRead.Rewind(1);
        }
        var value = buffer.ToString();
        try {
            if (JavaCompat.StringIndexOf(value, (int)'.') >= 0) {
                return JavaCompat.ParseDouble(value);
            } else {
                return JavaCompat.ParseInt(value, 10);
            }
        } catch (JavaNumberFormatException ex) {
            throw new IOException($"Invalid number '{value}'", ex);
        }
    }

    object ReadDictionary(RandomAccessRead randomAccessRead) {
        var theNextByte = randomAccessRead.Read();
        if (theNextByte == (int)'<') {
            IDictionary<string, object> result = JavaCompat.NewJavaDictionary<string, object>();
            var key = ParseNextToken(randomAccessRead);
            while (key is LiteralName && MARK_END_OF_DICTIONARY != ((LiteralName)key).name) {
                var value = ParseNextToken(randomAccessRead);
                result[((LiteralName)key).name] = value;
                key = ParseNextToken(randomAccessRead);
            }
            return result;
        } else {
            int multiplyer = 16;
            int bufferIndex = -1;
            while (theNextByte != -1 && theNextByte != (int)'>') {
                if (IsWhitespaceOrEOF(theNextByte)) {
                    theNextByte = randomAccessRead.Read();
                    continue;
                }
                int intValue = 0;
                if (theNextByte >= (int)'0' && theNextByte <= (int)'9') {
                    intValue = theNextByte - '0';
                } else {
                    if (theNextByte >= (int)'A' && theNextByte <= (int)'F') {
                        intValue = 10 + theNextByte - 'A';
                    } else {
                        if (theNextByte >= (int)'a' && theNextByte <= (int)'f') {
                            intValue = 10 + theNextByte - 'a';
                        } else {
                            throw new IOException(
                                $"Error: expected hex character and not {(char)theNextByte}:{theNextByte}"
                            );
                        }
                    }
                }
                intValue *= multiplyer;
                if (multiplyer == 16) {
                    bufferIndex++;
                    if (bufferIndex >= this.tokenParserByteBuffer.Length) {
                        throw new IOException(
                            $"cmap token ist larger than buffer size {this.tokenParserByteBuffer.Length}"
                        );
                    }
                    this.tokenParserByteBuffer[bufferIndex] = (byte)0;
                    multiplyer = 1;
                } else {
                    multiplyer = 16;
                }
                JavaCompat.CompoundAssign(
                    ref this.tokenParserByteBuffer[bufferIndex],
                    __dripsharpValue_743_17_0 => (byte)(__dripsharpValue_743_17_0 + intValue)
                );
                theNextByte = randomAccessRead.Read();
            }
            var finalResult = new byte[(bufferIndex + 1)];
            JavaCompat.ArrayCopy(this.tokenParserByteBuffer, 0, finalResult, 0, bufferIndex + 1);
            return finalResult;
        }
    }

    void ReadUntilEndOfLine(RandomAccessRead randomAccessRead, StringBuilder buf) {
        var nextByte = randomAccessRead.Read();
        while (nextByte != -1 && nextByte != 13 && nextByte != 10) {
            buf.Append((char)nextByte);
            nextByte = randomAccessRead.Read();
        }
    }

    static bool IsWhitespaceOrEOF(int aByte) {
        switch (aByte) {
            case var __case_767_14_0 when __case_767_14_0 == -1:
            case var __case_768_14_0 when __case_768_14_0 == 32:
            case var __case_769_14_0 when __case_769_14_0 == 13:
            case var __case_770_14_0 when __case_770_14_0 == 10:
                return true;
            default:
                return false;
        }
    }

    static bool IsDelimiter(int aByte) {
        switch (aByte) {
            case var __case_782_18_0 when __case_782_18_0 == '(':
            case var __case_783_18_0 when __case_783_18_0 == ')':
            case var __case_784_18_0 when __case_784_18_0 == '<':
            case var __case_785_18_0 when __case_785_18_0 == '>':
            case var __case_786_18_0 when __case_786_18_0 == '[':
            case var __case_787_18_0 when __case_787_18_0 == ']':
            case var __case_788_18_0 when __case_788_18_0 == '{':
            case var __case_789_18_0 when __case_789_18_0 == '}':
            case var __case_790_18_0 when __case_790_18_0 == '/':
            case var __case_791_18_0 when __case_791_18_0 == '%':
                return true;
            default:
                return false;
        }
    }

    static bool Increment(byte[] data, int position, bool useStrictMode) {
        if (position < 0) {
            return false;
        }
        if (position > 0 && data[position] == 255) {
            if (useStrictMode) {
                return false;
            }
            data[position] = (byte)0;
            Increment(data, position - 1, useStrictMode);
        } else {
            data[position] = (byte)(data[position] + 1);
        }
        return true;
    }

    static string CreateStringFromBytes(byte[] bytes) {
        if (bytes.Length <= 2) {
            return CMapStrings.GetMapping(bytes);
        }
        return JavaCompat.NewString(bytes, JavaStandardCharsets.UTF16BE);
    }

    internal sealed class LiteralName {
        internal readonly string name = null;

        internal LiteralName(string theName) {
            this.name = theName;
        }
    }

    internal sealed class Operator {
        internal readonly string op = null;

        internal Operator(string theOp) {
            this.op = theOp;
        }
    }
}
