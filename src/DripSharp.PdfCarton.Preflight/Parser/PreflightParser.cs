// Mechanically translated from: org/apache/pdfbox/preflight/parser/PreflightParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Parser;

public class PreflightParser : PDFParser {
    static readonly Encoding ENCODING = JavaStandardCharsets.ISO88591;

    Format format;

    PreflightConfiguration config;

    PreflightDocument preflightDocument = null;

    ValidationResult validationResult = null;

    // Whether the file was opened here, so that nobody else can close it.
    readonly bool ownsSource;

    public PreflightParser(FileInfo file) : base(new RandomAccessReadBufferedFile(file)) {
        this.ownsSource = true;
    }

    public PreflightParser(IRandomAccessRead rar) : base(rar) { }

    public PreflightParser(string filename) : this(JavaCompat.NewJavaFile(filename)) { }

    void AddValidationError(ValidationResult.ValidationError error) {
        this.validationResult.AddError(error);
    }

    public override PDDocument Parse() {
        return Parse(Format.PdfA1b);
    }

    public virtual PDDocument Parse(Format format) {
        return Parse(format, (PreflightConfiguration)null);
    }

    public virtual PDDocument Parse(Format format, PreflightConfiguration config) {
        this.format = format;
        this.config = config ?? PreflightConfiguration.CreatePdfA1BConfiguration();
        this.validationResult = new ValidationResult(true, this.config);
        var parsed = false;
        try {
            var document = ParseSource();
            parsed = true;
            return document;
        } finally {
            if (!parsed && this.ownsSource) {
                // There is no document to close it with.
                Close();
            }
        }
    }

    void Close() {
        IOUtils.CloseQuietly(this.preflightDocument);
        IOUtils.CloseQuietly(base.Source);
    }

    PDDocument ParseSource() {
        PDDocument pdDocument = null;
        CheckPdfHeader();
        try {
            pdDocument = base.Parse(false);
        } catch (IOException e) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxCommon,
                    e.Message
                )
            );
            throw new SyntaxValidationException(e, this.validationResult);
        }
        var context = new PreflightContext();
        context.Document = this.preflightDocument;
        this.preflightDocument.Context = context;
        context.XrefTrailerResolver = base.XrefTrailerResolver;
        context.FileLen = base.FileLen;
        this.preflightDocument.Result.MergeResult(this.validationResult);
        return pdDocument;
    }

    protected internal override PDDocument CreateDocument() {
        this.preflightDocument =
            new PreflightDocument(base.Document, this.format, this.config, base.Source);
        return this.preflightDocument;
    }

    protected internal override void InitialParse() {
        base.InitialParse();
        var objectKeys = JavaCompat.MapKeySet(base.Document.XrefTable);
        JavaCompat.ForEach(objectKeys, (key) => base.Document.GetObjectFromPool(key).GetObject());
    }

    protected internal override bool ResetTrailerResolver() {
        return false;
    }

    void CheckPdfHeader() {
        try {
            base.Source.Seek(0);
            var firstLine = ReadLine();
            if (firstLine == null || !JavaCompat.StringMatches(firstLine, "%PDF-1\\.[1-9]")) {
                AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxHeader,
                        "First line must match %PDF-1.\\d"
                    )
                );
            }
            var secondLine = ReadLine();
            if (secondLine != null) {
                bool secondLineFails = false;
                var secondLineAsBytes = JavaCompat.StringGetBytes(secondLine, ENCODING);
                if (secondLineAsBytes.Length == 0 || secondLineAsBytes[0] != (int)'%') {
                    secondLineFails = true;
                } else {
                    if (secondLine.Length >= 5) {
                        for (int i = 1; i < 5; ++i) {
                            secondLineFails |= secondLineAsBytes[i] < 128;
                        }
                    }
                }
                if (secondLineFails) {
                    AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxHeader,
                            "Second line must begin with '%' followed by at least 4 bytes greater than 127"
                        )
                    );
                }
            }
            base.Source.Seek(0);
        } catch (IOException e) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxHeader,
                    $"Unable to read the PDF file : {e.Message}",
                    e
                )
            );
        }
    }

    protected internal override bool ParseXrefTable(long startByteOffset) {
        if (base.Source.Peek() != (int)'x') {
            return false;
        }
        var xref = ReadString();
        if (xref != "xref") {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxCrossRef,
                    "xref must be followed by a EOL character"
                )
            );
            return false;
        }
        if (!NextIsEOL()) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxCrossRef,
                    "xref must be followed by EOL"
                )
            );
        }
        base.XrefTrailerResolver.NextXrefObj(startByteOffset, XrefTrailerResolver.XRefType.Table);
        var pattern = JavaCompat.CompileRegex("(\\d+)\\s(\\d+)(\\s*)");
        while (true) {
            long currObjID;
            int count;
            var offset = base.Source.Position;
            var line = ReadLine();
            var matcher = JavaCompat.RegexMatcher(pattern, line);
            if (matcher.Matches()) {
                currObjID = JavaCompat.ParseLong(matcher.Group(1));
                count = JavaCompat.ParseInt(matcher.Group(2), 10);
            } else {
                AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxCrossRef,
                        $"Cross reference subsection header is invalid: '{line}' at position {base.Source.Position}"
                    )
                );
                base.Source.Seek(offset);
                currObjID = ReadObjectNumber();
                count = ReadInt();
            }
            SkipSpaces();
            for (int i = 0; i < count; i++) {
                if (base.Source.IsEOF || IsEndOfName((char)base.Source.Peek())) {
                    break;
                }
                if (base.Source.Peek() == (int)'t') {
                    AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxCrossRef,
                            "Expected xref line but 't' found"
                        )
                    );
                    break;
                }
                var currentLine = ReadLine();
                var splitString = JavaCompat.StringSplit(currentLine, " ", 0);
                if (splitString.Length < 3) {
                    AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxCrossRef,
                            $"invalid xref line: {currentLine}"
                        )
                    );
                    break;
                }
                if (splitString[splitString.Length - 1] == "n") {
                    try {
                        var currOffset = JavaCompat.ParseLong(splitString[0]);
                        var currGenID = JavaCompat.ParseInt(splitString[1], 10);
                        var objKey = new COSObjectKey(currObjID, currGenID);
                        base.XrefTrailerResolver.SetXRef(objKey, currOffset);
                    } catch (JavaNumberFormatException e) {
                        AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorSyntaxCrossRef,
                                $"offset or genid can't be read as number {e.Message}",
                                e
                            )
                        );
                    }
                } else {
                    if (splitString[2] != "f") {
                        AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorSyntaxCrossRef,
                                $"Corrupt XRefTable Entry - ObjID:{currObjID}"
                            )
                        );
                    }
                }
                currObjID++;
                SkipSpaces();
            }
            SkipSpaces();
            if (!IsDigit()) {
                break;
            }
        }
        return true;
    }

    protected internal override COSStream ParseCOSStream(COSDictionary dic) {
        var startOffset = CheckStreamKeyWord();
        var result = base.ParseCOSStream(dic);
        CheckEndstreamKeyWord(dic, startOffset);
        return result;
    }

    long CheckStreamKeyWord() {
        var streamV = ReadString();
        if (streamV != "stream") {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxStreamDelimiter,
                    $"Expected 'stream' keyword but found '{streamV}' at offset {base.Source.Position}"
                )
            );
        }
        var startOffset = base.Source.Position;
        var nextChar = base.Source.Read();
        if (nextChar == BaseParser.AsciiCr && base.Source.Peek() == BaseParser.AsciiLf) {
            startOffset += 2;
        } else {
            if (nextChar == BaseParser.AsciiLf) {
                startOffset++;
            } else {
                AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxStreamDelimiter,
                        $"Expected 'EOL' after the stream keyword at offset {base.Source.Position}"
                    )
                );
            }
        }
        base.Source.Seek(base.Source.Position - 7);
        return startOffset;
    }

    void CheckEndstreamKeyWord(COSDictionary dic, long startOffset) {
        base.Source.Seek(base.Source.Position - 10);
        var endOffset = base.Source.Position;
        var nextChar = base.Source.Read();
        bool eolFound = false;
        bool crlfFound = false;
        if (nextChar == BaseParser.AsciiLf) {
            eolFound = true;
            base.Source.Rewind(2);
            if (base.Source.Read() == BaseParser.AsciiCr) {
                endOffset--;
                crlfFound = true;
            }
            base.Source.Read();
        }
        bool addStreamLengthErrorMessage = false;
        var actualLength = endOffset - startOffset;
        if (!eolFound) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxStreamDelimiter,
                    $"Expected 'EOL' before the endstream keyword at offset {base.Source.Position} but found '{base.Source.Peek()}'"
                )
            );
            addStreamLengthErrorMessage = true;
        }
        var endstreamV = ReadString();
        if (endstreamV != "endstream") {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxStreamDelimiter,
                    $"Expected 'endstream' keyword at offset {base.Source.Position} but found '{endstreamV}'"
                )
            );
            addStreamLengthErrorMessage = true;
        }
        var length = dic.GetInt(COSName.Length);
        if (addStreamLengthErrorMessage
            || (length > -1
                && ((!crlfFound && length - actualLength != 0)
                    || (crlfFound && length - actualLength > 1)
                )
            )
        ) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxStreamLengthInvalid,
                    $"Stream length is invalid [defined length={length}; actual length={actualLength}, starting offset={startOffset}"
                )
            );
        }
    }

    bool NextIsEOL() {
        bool succeed = false;
        var nextChar = base.Source.Read();
        if (BaseParser.AsciiCr == nextChar && BaseParser.AsciiLf == base.Source.Peek()) {
            base.Source.Read();
            succeed = true;
        } else {
            if (BaseParser.AsciiCr == nextChar || BaseParser.AsciiLf == nextChar) {
                succeed = true;
            }
        }
        return succeed;
    }

    protected internal override COSArray ParseCOSArray() {
        var result = base.ParseCOSArray();
        if (result != null && result.Count > PreflightConstants.MaxArrayElements) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxArrayTooLong,
                    $"Array too long : {result.Count}"
                )
            );
        }
        return result;
    }

    protected internal override COSName ParseCOSName() {
        var result = base.ParseCOSName();
        if (result != null
            && JavaCompat.StringGetBytes(result.Value, Encoding.UTF8).Length
                > PreflightConstants.MaxNameSize
        ) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxNameTooLong,
                    $"Name too long: {result.Value}"
                )
            );
        }
        return result;
    }

    protected internal override COSString ParseCOSString() {
        var offset = base.Source.Position;
        var nextChar = (char)base.Source.Read();
        int count = 0;
        if ((int)nextChar == (int)'<') {
            do {
                nextChar = (char)base.Source.Read();
                if (!BaseParser.IsWhitespace((int)nextChar) && (int)nextChar != (int)'>') {
                    if (JavaCompat.CharacterDigit(nextChar, 16) >= 0) {
                        count++;
                    } else {
                        AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorSyntaxHexaStringInvalid,
                                $"Hexa String must have only Hexadecimal Characters (found '{nextChar}') at offset {base.Source.Position}"
                            )
                        );
                        break;
                    }
                }
            } while ((int)nextChar != (int)'>');
        }
        if ((count % 2) != 0) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxHexaStringEvenNumber,
                    $"Hexa string shall contain even number of non white space char at offset {base.Source.Position}"
                )
            );
        }
        base.Source.Seek(offset);
        var result = base.ParseCOSString();
        if (result.String.Length > PreflightConstants.MaxStringLength) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxHexaStringTooLong,
                    $"Hexa string is too long at offset {base.Source.Position}"
                )
            );
        }
        return result;
    }

    protected internal override COSBase ParseDirObject() {
        var result = base.ParseDirObject();
        if (result is COSNumber) {
            var number = (COSNumber)result;
            if (number is COSFloat) {
                var real = number.FloatValue;
                if (real > PreflightConstants.MaxPositiveFloat
                    || real < PreflightConstants.MaxNegativeFloat
                ) {
                    AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxNumericRange,
                            $"Float is too long or too small: {JavaCompat.StringValueOf(real)}  at offset {base.Source.Position}"
                        )
                    );
                }
            } else {
                var numAsLong = number.LongValue;
                if (numAsLong > int.MaxValue || numAsLong < int.MinValue) {
                    AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxNumericRange,
                            $"Numeric is too long or too small: {numAsLong}  at offset {base.Source.Position}"
                        )
                    );
                }
            }
        }
        if (result is COSDictionary) {
            var dic = (COSDictionary)result;
            if (dic.Count > PreflightConstants.MaxDictEntries) {
                AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTooManyEntries,
                        $"Too Many Entries In Dictionary at offset {base.Source.Position}"
                    )
                );
            }
        }
        return result;
    }

    protected internal override COSBase ParseObjectDynamically(
        COSObjectKey objKey,
        bool requireExistingNotCompressedObj
    ) {
        var pdfObject = base.Document.GetObjectFromPool(objKey);
        if (!pdfObject.IsObjectNull) {
            return pdfObject.GetObject();
        }
        COSBase referencedObject = null;
        var offsetOrObjstmObNr = JavaCompat.MapGetNullable(base.Document.XrefTable, objKey);
        if (requireExistingNotCompressedObj && offsetOrObjstmObNr == null) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxMissingOffset,
                    $"Object must be defined and must not be compressed object: {objKey.Number}:{objKey.Generation}"
                )
            );
            throw new SyntaxValidationException(
                $"Object must be defined and must not be compressed object: {objKey.Number}:{objKey.Generation}",
                this.validationResult
            );
        }
        if (offsetOrObjstmObNr != null) {
            if (offsetOrObjstmObNr.Value == 0) {
                AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxInvalidOffset,
                        $"Object {{{objKey.Number}:{objKey.Generation}}} has an offset of 0"
                    )
                );
            } else {
                if (offsetOrObjstmObNr.Value > 0) {
                    referencedObject = parseFileObject(offsetOrObjstmObNr, objKey);
                } else {
                    referencedObject = ParseObjectStreamObject(-offsetOrObjstmObNr.Value, objKey);
                }
            }
        }
        if (referencedObject == null || referencedObject is COSNull) {
            pdfObject.SetToNull();
        }
        return referencedObject;
    }

    COSBase parseFileObject(long? offsetOrObjstmObNr, COSObjectKey objKey) {
        base.Source.Seek(offsetOrObjstmObNr.Value);
        long readObjNr;
        int readObjGen;
        var offset = base.Source.Position;
        var line = ReadLine();
        var pattern = JavaCompat.CompileRegex("(\\d+)\\s(\\d+)\\sobj");
        var matcher = JavaCompat.RegexMatcher(pattern, line);
        if (matcher.Matches()) {
            readObjNr = JavaCompat.ParseLong(matcher.Group(1));
            readObjGen = JavaCompat.ParseInt(matcher.Group(2), 10);
        } else {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxObjDelimiter,
                    $"Single space expected [offset={offset}; key={JavaCompat.StringValueOf(offsetOrObjstmObNr)}; line={line}; object={objKey.Number} {objKey.Generation}]"
                )
            );
            base.Source.Seek(offset);
            readObjNr = ReadObjectNumber();
            readObjGen = ReadGenerationNumber();
            SkipSpaces();
            foreach (var c in COSParser.ObjMarker) {
                if (base.Source.Read() != (int)c) {
                    AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxObjDelimiter,
                            $"Expected pattern '{new string(COSParser.ObjMarker)} but missed at character '{c}'"
                        )
                    );
                    throw new SyntaxValidationException(
                        $"Expected pattern '{new string(COSParser.ObjMarker)} but missed at character '{c}'",
                        this.validationResult
                    );
                }
            }
        }
        if (readObjNr != objKey.Number || readObjGen != objKey.Generation) {
            throw new IOException(
                $"XREF for {objKey.Number}:{objKey.Generation} points to wrong object: {readObjNr}:{readObjGen}"
            );
        }
        SkipSpaces();
        var referencedObject = ParseDirObject();
        SkipSpaces();
        var endObjectOffset = base.Source.Position;
        var endObjectKey = ReadString();
        if (endObjectKey == "stream") {
            base.Source.Seek(endObjectOffset);
            if (referencedObject is COSDictionary) {
                var stream = ParseCOSStream((COSDictionary)referencedObject);
                if (base.SecurityHandler != null) {
                    base.SecurityHandler.DecryptStream(stream, readObjNr, readObjGen);
                }
                CountStream(stream);
                referencedObject = stream;
            } else {
                throw new IOException(
                    $"Stream not preceded by dictionary (offset: {JavaCompat.StringValueOf(offsetOrObjstmObNr)})."
                );
            }
            SkipSpaces();
            endObjectOffset = base.Source.Position;
            endObjectKey = ReadString();
            if (!endObjectKey.StartsWith("endobj", StringComparison.Ordinal)
                && endObjectKey.StartsWith("endstream", StringComparison.Ordinal)
            ) {
                endObjectKey = JavaCompat.StringTrim(endObjectKey.Substring(9));
                if (endObjectKey.Length == 0) {
                    endObjectKey = ReadString();
                }
            }
        } else {
            if (base.SecurityHandler != null) {
                base.SecurityHandler.Decrypt(referencedObject, readObjNr, readObjGen);
            }
        }
        if (!endObjectKey.StartsWith("endobj", StringComparison.Ordinal)) {
            throw new IOException(
                $"Object ({readObjNr}:{readObjGen}) at offset {JavaCompat.StringValueOf(offsetOrObjstmObNr)} does not end with 'endobj'."
            );
        } else {
            offset = base.Source.Position;
            base.Source.Seek(endObjectOffset - 1);
            if (!NextIsEOL()) {
                AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxObjDelimiter,
                        $"EOL expected before the 'endobj' keyword at offset {base.Source.Position}"
                    )
                );
            }
            base.Source.Seek(offset);
        }
        if (!NextIsEOL()) {
            AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxObjDelimiter,
                    $"EOL expected after the 'endobj' keyword at offset {base.Source.Position}"
                )
            );
        }
        return referencedObject;
    }

    protected internal override int LastIndexOf(char[] pattern, byte[] buf, int endOff) {
        var offset = base.LastIndexOf(pattern, buf, endOff);
        if (offset > 0 && JavaCompat.ArrayEquals(pattern, COSParser.EofMarker)) {
            var tmpOffset = offset + pattern.Length;
            var offsetDiff = buf.Length - tmpOffset;
            if (offsetDiff > 2
                || (offsetDiff == 2
                    && (buf[tmpOffset] != BaseParser.AsciiCr
                        || buf[tmpOffset + 1] != BaseParser.AsciiLf
                    )
                )
                || (offsetDiff == 1
                    && buf[tmpOffset] != BaseParser.AsciiCr
                    && buf[tmpOffset] != BaseParser.AsciiLf
                )
            ) {
                long position;
                try {
                    position = base.Source.Position;
                } catch (IOException) {
                    position = long.MinValue;
                }
                AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerEof,
                        $"File contains data after the last %%EOF sequence at offset {position}"
                    )
                );
            }
        }
        return offset;
    }

    /// <summary>
    /// Validates a file as PDF/A-1b. An unexpected exception becomes an error of the result, which
    /// has the errors that were found before it, and the file is always closed. Only an
    /// <see cref="OutOfMemoryException"/> reaches the caller.
    /// </summary>
    public static ValidationResult Validate(FileInfo file) {
        return Validate(file, (PreflightConfiguration)null);
    }

    internal static ValidationResult Validate(FileInfo file, PreflightConfiguration config) {
        var parser = new PreflightParser(file);
        try {
            return ((PreflightDocument)parser.Parse(Format.PdfA1b, config)).Validate();
        } catch (SyntaxValidationException e) {
            return e.Result;
        } catch (Exception e) when (e is not OutOfMemoryException) {
            // Not ExceptionFilters: too little stack or time is over here, where nothing goes on.
            return parser.Failed(e);
        } finally {
            parser.Close();
        }
    }

    ValidationResult Failed(Exception e) {
        // Without a context, the document was not complete, and has no errors of its own.
        var context = this.preflightDocument?.Context;
        var error = new ValidationResult.ValidationError(
            context == null
                ? PreflightConstants.ErrorSyntaxCommon
                : PreflightConstants.ErrorUnknownError,
            $"The validation ended early with {e.GetType().Name}: {e.Message}",
            e
        );
        if (context == null) {
            AddValidationError(error);
            return this.validationResult;
        }
        context.AddValidationError(error);
        return this.preflightDocument.Result;
    }
}
