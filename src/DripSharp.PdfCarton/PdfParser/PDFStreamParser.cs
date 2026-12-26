// Mechanically translated from: org/apache/pdfbox/pdfparser/PDFStreamParser.java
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
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfParser;

public class PDFStreamParser : BaseParser {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFStreamParser));

    static readonly Regex NUMBER_PATTERN = JavaCompat.CompileRegex("^\\d*(\\.\\d*)?$");

    const int MAX_BIN_CHAR_TEST_LENGTH = 10;

    readonly byte[] binCharTestArr;

    int inlineImageDepth;

    long inlineOffset;

    public PDFStreamParser(IPDContentStream pdContentstream)
        : base(pdContentstream.GetContentsForStreamParsing()) {
        this.RecentFloats = Array.Empty<COSFloat>();
        this.binCharTestArr = new byte[MAX_BIN_CHAR_TEST_LENGTH];
        this.inlineImageDepth = 0;
        this.inlineOffset = 0;
    }

    public PDFStreamParser(byte[] bytes) : base(new RandomAccessReadBuffer(bytes)) {
        this.RecentFloats = Array.Empty<COSFloat>();
        this.binCharTestArr = new byte[MAX_BIN_CHAR_TEST_LENGTH];
        this.inlineImageDepth = 0;
        this.inlineOffset = 0;
    }

    public virtual IList<object> Parse() {
        IList<object> streamObjects = new List<object>(100);
        object token;
        while ((token = ParseNextToken()) != null) {
            streamObjects.Add(token);
        }
        return streamObjects;
    }

    public virtual object ParseNextToken() {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (base.Source.IsClosed) {
            return null;
        }
        SkipSpaces();
        if (base.Source.IsEOF) {
            Dispose();
            return null;
        }
        var c = (char)base.Source.Peek();
        switch (c) {
            case '<':
                base.Source.Read();
                c = (char)base.Source.Peek();
                base.Source.Rewind(1);
                if ((int)c == (int)'<') {
                    try {
                        return ParseCOSDictionary(true);
                    } catch (IOException) {
                        LOG.LogWarning(
                            "Stop reading invalid dictionary from content stream at offset {Position}",
                            base.Source.Position
                        );
                        Dispose();
                        return null;
                    }
                } else {
                    return ParseCOSString();
                }
            case '[':
                try {
                    return ParseCOSArray();
                } catch (IOException) {
                    LOG.LogWarning(
                        "Stop reading invalid array from content stream at offset {Position}",
                        base.Source.Position
                    );
                    Dispose();
                    return null;
                }
            case '(':
                return ParseCOSString();
            case '/':
                return ParseCOSName();
            case 'n':
                var nullString = ReadString();
                if (nullString == "null") {
                    return COSNull.Null;
                } else {
                    return Operator.GetOperator(nullString);
                }
            case 't':
            case 'f':
                var next = ReadString();
                if (next == "true") {
                    return COSBoolean.True;
                } else {
                    if (next == "false") {
                        return COSBoolean.False;
                    } else {
                        return Operator.GetOperator(next);
                    }
                }
            case '0':
            case '1':
            case '2':
            case '3':
            case '4':
            case '5':
            case '6':
            case '7':
            case '8':
            case '9':
            case '-':
            case '+':
            case '.':
                var buf = base.TokenBuffer.Clear();
                buf.Append(c);
                base.Source.Read();
                if ((int)c == (int)'-' && base.Source.Peek() == (int)c) {
                    base.Source.Read();
                }
                var dotNotRead = (int)c != (int)'.';
                while (JavaCompat.IsDigit(c = (char)base.Source.Peek())
                    || (dotNotRead && (int)c == (int)'.')
                    || (int)c == (int)'-'
                ) {
                    if ((int)c != (int)'-') {
                        buf.Append(c);
                    }
                    base.Source.Read();
                    if (dotNotRead && (int)c == (int)'.') {
                        dotNotRead = false;
                    }
                }
                if (buf.Length == 1 && buf[0] == '+') {
                    LOG.LogWarning("isolated '+' is ignored");
                    return COSNull.Null;
                }
                return COSNumber.Get(buf, ref this.RecentFloats);
            case 'B':
                var nextOperator = ReadString();
                var beginImageOP = Operator.GetOperator(nextOperator);
                if (nextOperator == OperatorName.BeginInlineImage) {
                    this.inlineImageDepth++;
                    if (this.inlineImageDepth > 1) {
                        throw new IOException(
                            $"Nested '{OperatorName.BeginInlineImage}' operator not allowed at offset {base.Source.Position}, first: {this.inlineOffset}"
                        );
                    } else {
                        this.inlineOffset = base.Source.Position;
                    }
                    var imageParams = new COSDictionary();
                    beginImageOP.ImageParameters = imageParams;
                    object nextToken = null;
                    while ((nextToken = ParseNextToken()) is COSName) {
                        var value = ParseNextToken();
                        if (value is not COSBase) {
                            LOG.LogWarning(
                                "Unexpected token in inline image dictionary at offset {Value}",
                                base.Source.IsClosed ? (object)"EOF" : (object)base.Source.Position
                            );
                            break;
                        }
                        imageParams.SetItem((COSName)nextToken, (COSBase)value);
                    }
                    if (nextToken is Operator) {
                        var imageData = (Operator)nextToken;
                        if (imageData.ImageData == null || imageData.ImageData.Length == 0) {
                            LOG.LogWarning(
                                "empty inline image at stream offset {Value}",
                                base.Source.IsClosed ? (object)"EOF" : (object)base.Source.Position
                            );
                        }
                        beginImageOP.ImageData = imageData.ImageData;
                        this.inlineImageDepth--;
                    } else {
                        LOG.LogWarning(
                            "nextToken {NextToken} at position {Value}, expected {BeginInlineImageData}?!",
                            nextToken,
                            base.Source.IsClosed ? (object)"EOF" : (object)base.Source.Position,
                            OperatorName.BeginInlineImageData
                        );
                    }
                }
                return beginImageOP;
            case 'I':
                var id = $"{JavaCompat.CodePointToString((char)base.Source.Read())}{(char)base.Source.Read()}";
                if (id != OperatorName.BeginInlineImageData) {
                    var currentPosition = base.Source.Position;
                    Dispose();
                    throw new IOException(
                        $"Error: Expected operator 'ID' actual='{id}' at stream offset {currentPosition}"
                    );
                }
                var imageData2 = new JavaByteArrayOutputStream();
                if (!SkipLinebreak() && IsWhitespace()) {
                    base.Source.Read();
                }
                var lastByte = base.Source.Read();
                var currentByte = base.Source.Read();
                while (!(lastByte == (int)'E'
                        && currentByte == (int)'I'
                        && HasNextSpaceOrReturn
                        && HasNoFollowingBinData()
                    ) && !IsEOF
                ) {
                    imageData2.WriteByte((byte)lastByte);
                    lastByte = currentByte;
                    currentByte = base.Source.Read();
                }
                var beginImageDataOP = Operator.GetOperator(OperatorName.BeginInlineImageData);
                beginImageDataOP.ImageData = imageData2.ToArray();
                return beginImageDataOP;
            case ']':
                base.Source.Read();
                return COSNull.Null;
            default:
                ReadOperator();
                var known = Operator.FindKnown(base.TokenBuffer);
                if (known != null) {
                    return known;
                }
                var @operator = JavaCompat.StringTrim(base.TokenBuffer.ToString());
                if (@operator.Length > 0) {
                    return Operator.GetOperator(@operator);
                }
                break;
        }
        return null;
    }

    bool HasNoFollowingBinData() {
        var readBytes = base.Source.Read(this.binCharTestArr, 0, MAX_BIN_CHAR_TEST_LENGTH);
        bool noBinData = true;
        int startOpIdx = -1;
        int endOpIdx = -1;
        string s = "";
        if (readBytes > 0) {
            for (int bIdx = 0; bIdx < readBytes; bIdx++) {
                var b = this.binCharTestArr[bIdx];
                if ((b != 0 && (sbyte)b < 9) || ((sbyte)b > 10 && (sbyte)b < 32 && b != 13)) {
                    noBinData = false;
                    break;
                }
                if (startOpIdx == -1 && !(b == 0 || b == 9 || b == 32 || b == 10 || b == 13)) {
                    startOpIdx = bIdx;
                } else {
                    if (startOpIdx != -1
                        && endOpIdx == -1
                        && (b == 0 || b == 9 || b == 32 || b == 10 || b == 13)
                    ) {
                        endOpIdx = bIdx;
                    }
                }
            }
            if (noBinData && endOpIdx != -1 && startOpIdx != -1) {
                s = JavaCompat.NewString(
                    this.binCharTestArr,
                    startOpIdx,
                    endOpIdx - startOpIdx,
                    JavaStandardCharsets.USASCII
                );
                if ("Q" != s
                    && "EMC" != s
                    && "S" != s
                    && !JavaCompat.RegexMatcher(NUMBER_PATTERN, s).Find()
                ) {
                    noBinData = false;
                }
            }
            if (noBinData && startOpIdx != -1 && readBytes == MAX_BIN_CHAR_TEST_LENGTH) {
                if (endOpIdx == -1) {
                    endOpIdx = MAX_BIN_CHAR_TEST_LENGTH;
                    s = JavaCompat.NewString(
                        this.binCharTestArr,
                        startOpIdx,
                        endOpIdx - startOpIdx,
                        JavaStandardCharsets.USASCII
                    );
                }
                if (endOpIdx - startOpIdx > 3 && !JavaCompat.RegexMatcher(NUMBER_PATTERN, s).Find()) {
                    noBinData = false;
                }
            }
            base.Source.Rewind(readBytes);
        }
        if (!noBinData) {
            LOG.LogWarning(
                "ignoring 'EI' assumed to be in the middle of inline image at stream offset {Position}, s = '{S}'",
                base.Source.Position,
                s
            );
        }
        return noBinData;
    }

    // Leaves the operator in TokenBuffer.
    void ReadOperator() {
        SkipSpaces();
        var buffer = base.TokenBuffer.Clear();
        var nextChar = base.Source.Peek();
        while (nextChar != -1
            && !BaseParser.IsWhitespace(nextChar)
            && nextChar != (int)'['
            && nextChar != (int)'<'
            && nextChar != (int)'('
            && nextChar != (int)'/'
            && nextChar != (int)'%'
            && (nextChar < (int)'0' || nextChar > (int)'9')
        ) {
            var currentChar = (char)base.Source.Read();
            nextChar = base.Source.Peek();
            buffer.Append(currentChar);
            if ((int)currentChar == (int)'d' && (nextChar == (int)'0' || nextChar == (int)'1')) {
                buffer.Append((char)base.Source.Read());
                nextChar = base.Source.Peek();
            }
        }
    }

    bool IsSpaceOrReturn(int c) {
        return c == 10 || c == 13 || c == 32;
    }

    bool HasNextSpaceOrReturn => IsSpaceOrReturn(base.Source.Peek());

    public virtual void Dispose() {
        if (base.Source != null && !base.Source.IsClosed) {
            base.Source.Dispose();
        }
    }
}
