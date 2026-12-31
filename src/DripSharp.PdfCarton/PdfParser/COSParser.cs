// Mechanically translated from: org/apache/pdfbox/pdfparser/COSParser.java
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
using System.Security.Cryptography.X509Certificates;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Cryptography;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfParser;

public class COSParser : BaseParser, ICOSParser {
    const string PDF_HEADER = "%PDF-";

    const string FDF_HEADER = "%FDF-";

    const string PDF_DEFAULT_VERSION = "1.4";

    const string FDF_DEFAULT_VERSION = "1.0";

    static readonly char[] XREF_TABLE = new char[] { 'x', 'r', 'e', 'f' };

    static readonly char[] STARTXREF = new char[] { 's', 't', 'a', 'r', 't', 'x', 'r', 'e', 'f' };

    static readonly byte[] ENDSTREAM = new byte[] {
        (byte)BaseParser.E,
        (byte)BaseParser.N,
        (byte)BaseParser.D,
        (byte)BaseParser.S,
        (byte)BaseParser.T,
        (byte)BaseParser.R,
        (byte)BaseParser.E,
        (byte)BaseParser.A,
        (byte)BaseParser.M,
    };

    static readonly byte[] ENDOBJ = new byte[] {
        (byte)BaseParser.E,
        (byte)BaseParser.N,
        (byte)BaseParser.D,
        (byte)BaseParser.O,
        (byte)BaseParser.B,
        (byte)BaseParser.J,
    };

    const long MINIMUM_SEARCH_OFFSET = 6;

    const int X = 'x';

    /// <summary>
    /// No object takes fewer bytes of a file. Even "null" takes about 4, when thousands of them are
    /// compressed together in an object stream: their numbers and offsets are listed there.
    /// </summary>
    const int MinimumObjectLength = 2;

    const int STRMBUFLEN = 2048;

    // A stream can need its length, which can be in an object stream, which needs its own
    // length, and so on. Usable files need a few levels.
    const int MaxDereferenceDepth = 100;

    int dereferenceDepth;

    /// <summary>
    /// The data of a stream can be the whole of the next object, and so on, so that copying each
    /// of them writes the file thousands of times. Streams that do not overlap add up to less
    /// than the file. Those of a PDF attached without compression can count again, if a
    /// damaged table makes the parser search for objects, and PDFs can be attached to that one.
    /// </summary>
    internal const int MaxStreamBytesPerFileByte = 4;

    long streamBytes;

    readonly byte[] strmBuf;

    AccessPermission accessPermission = null;

    Stream keyStoreInputStream;

    string password;

    string keyAlias;

    public const string SyspropEoflookuprange =
        "org.apache.pdfbox.pdfparser.nonSequentialPDFParser.eofLookupRange";

    const int DEFAULT_TRAIL_BYTECOUNT = 2048;

    protected internal static readonly char[] EofMarker = new char[] { '%', '%', 'E', 'O', 'F' };

    protected internal static readonly char[] ObjMarker = new char[] { 'o', 'b', 'j' };

    protected internal long FileLen = default;

    bool isLenient;

    protected internal bool InitialParseDone;

    bool trailerWasRebuild;

    BruteForceParser bruteForceParser;

    PDEncryption encryption;

    readonly IDictionary<long, IDictionary<COSObjectKey, COSBase>> decompressedObjects;

    // The object streams that have been parsed, each with the error that ended it, or null.
    // What they hold is in decompressedObjects until it is asked for.
    readonly Dictionary<long, ReadFailure> parsedObjectStreams = new Dictionary<long, ReadFailure>();

    // Where the cross-reference streams that have been parsed start, after "1 0 obj", and where
    // their dictionaries end.
    readonly HashSet<long> parsedXrefStreams = new HashSet<long>();

    // The errors of those that could not be parsed, by where their dictionaries end.
    readonly Dictionary<long, IOException> failedXrefStreams = new Dictionary<long, IOException>();

    // Streams can also lie inside each other and share only the end of their data.
    readonly DecodeBudget xrefStreamBudget;

    protected internal ISecurityHandler SecurityHandler;

    int readTrailBytes;

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSParser));

    protected internal XrefTrailerResolver XrefTrailerResolver;

    public COSParser(IRandomAccessRead source)
        : this(source, (string)null, (Stream)null, (string)null) { }

    public COSParser(IRandomAccessRead source, string password, Stream keyStore, string keyAlias)
        : this(source, password, keyStore, keyAlias, (StreamCacheCreateFunction)null) { }

    public COSParser(
        IRandomAccessRead source,
        string password,
        Stream keyStore,
        string keyAlias,
        StreamCacheCreateFunction streamCacheCreateFunction
    )
        : base(source) {
        this.strmBuf = new byte[STRMBUFLEN];
        this.keyStoreInputStream = null;
        this.password = "";
        this.keyAlias = null;
        this.isLenient = true;
        this.InitialParseDone = false;
        this.trailerWasRebuild = false;
        this.bruteForceParser = null;
        this.encryption = null;
        this.decompressedObjects =
            JavaCompat.NewJavaDictionary<long, IDictionary<COSObjectKey, COSBase>>();
        this.SecurityHandler = null;
        this.readTrailBytes = DEFAULT_TRAIL_BYTECOUNT;

        this.password = password;
        this.keyAlias = keyAlias;
        this.FileLen = source.Length;
        this.XrefTrailerResolver = new XrefTrailerResolver {
            StreamEntriesLeft = this.FileLen / MinimumObjectLength,
        };
        this.xrefStreamBudget = DecodeBudget.ForFile(this.FileLen);
        this.keyStoreInputStream = keyStore;
        Init(streamCacheCreateFunction);
    }

    void Init(StreamCacheCreateFunction streamCacheCreateFunction) {
        var eofLookupRangeStr = JavaCompat.GetProperty(SyspropEoflookuprange);
        if (eofLookupRangeStr != null) {
            try {
                SetEOFLookupRange(JavaCompat.ParseInt(eofLookupRangeStr, 10));
            } catch (JavaNumberFormatException) {
                LOG.LogWarning(
                    "System property {SyspropEoflookuprange} does not contain an integer value, but: '{EofLookupRangeStr}'",
                    SyspropEoflookuprange,
                    eofLookupRangeStr
                );
            }
        }
        base.Document = new COSDocument(streamCacheCreateFunction, this);
    }

    public virtual void SetEOFLookupRange(int byteCount) {
        if (byteCount > 15) {
            this.readTrailBytes = byteCount;
        }
    }

    protected internal virtual COSDictionary RetrieveTrailer() {
        COSDictionary trailer = null;
        bool rebuildTrailer = false;
        try {
            var startXRefOffset = GetStartxrefOffset();
            if (startXRefOffset > -1) {
                trailer = ParseXref(startXRefOffset);
            } else {
                rebuildTrailer = IsLenient;
            }
        } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
            if (IsLenient) {
                rebuildTrailer = true;
            } else {
                throw;
            }
        }
        if (trailer != null && trailer.GetItem(COSName.Root) == null) {
            rebuildTrailer = IsLenient;
        }
        if (rebuildTrailer) {
            trailer =
                BruteForceParser.RebuildTrailer(this.XrefTrailerResolver, (ISecurityHandler)null);
            this.trailerWasRebuild = true;
            this.encryption = BruteForceParser.Encryption;
            if (this.encryption != null) {
                this.SecurityHandler = this.encryption.SecurityHandler;
                this.accessPermission = this.SecurityHandler.CurrentAccessPermission;
            }
        } else {
            PrepareDecryption();
            if (this.bruteForceParser != null && this.bruteForceParser.BfSearchTriggered()) {
                BruteForceParser.BfSearchForObjStreams(
                    this.XrefTrailerResolver,
                    this.SecurityHandler
                );
            }
        }
        if (ResetTrailerResolver()) {
            this.XrefTrailerResolver.Reset();
            this.XrefTrailerResolver = null;
        }
        return trailer;
    }

    protected internal virtual bool ResetTrailerResolver() {
        return true;
    }

    COSDictionary ParseXref(long startXRefOffset) {
        base.Source.Seek(startXRefOffset);
        var startXrefOffset = Math.Max(0, ParseStartXref());
        var fixedOffset = CheckXRefOffset(startXrefOffset);
        if (fixedOffset > -1) {
            startXrefOffset = fixedOffset;
        }
        base.Document.StartXref = startXrefOffset;
        var prev = startXrefOffset;
        ISet<long> prevSet = new HashSet<long>();
        COSDictionary trailer = null;
        while (prev > 0) {
            prevSet.Add(prev);
            base.Source.Seek(prev);
            SkipSpaces();
            prevSet.Add(base.Source.Position);
            if (base.Source.Peek() == X) {
                if (!ParseXrefTable(prev) || !ParseTrailer()) {
                    throw new IOException($"Expected trailer object at offset {base.Source.Position}");
                }
                trailer = this.XrefTrailerResolver.CurrentTrailer;
                if (trailer.ContainsKey(COSName.XrefStm)) {
                    var streamOffset = trailer.GetInt(COSName.XrefStm);
                    fixedOffset = CheckXRefOffset(streamOffset);
                    if (fixedOffset > -1 && fixedOffset != streamOffset) {
                        LOG.LogWarning(
                            "/XRefStm offset {StreamOffset} is incorrect, corrected to {FixedOffset}",
                            streamOffset,
                            fixedOffset
                        );
                        streamOffset = (int)fixedOffset;
                        trailer.SetInt(COSName.XrefStm, streamOffset);
                    }
                    if (streamOffset > 0) {
                        base.Source.Seek(streamOffset);
                        SkipSpaces();
                        try {
                            ParseXrefObjStream(prev, false);
                            base.Document.SetHasHybridXRef();
                        } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
                            if (this.isLenient) {
                                LOG.LogError(
                                    ex,
                                    "Failed to parse /XRefStm at offset {StreamOffset}",
                                    streamOffset
                                );
                            } else {
                                throw;
                            }
                        }
                    } else {
                        if (this.isLenient) {
                            LOG.LogError(
                                "Skipped XRef stream due to a corrupt offset:{StreamOffset}",
                                streamOffset
                            );
                        } else {
                            throw new IOException(
                                $"Skipped XRef stream due to a corrupt offset:{streamOffset}"
                            );
                        }
                    }
                }
                prev = trailer.GetLong(COSName.Prev);
            } else {
                prev = ParseXrefObjStream(prev, true);
                trailer = this.XrefTrailerResolver.CurrentTrailer;
            }
            if (prev > 0) {
                fixedOffset = CheckXRefOffset(prev);
                if (fixedOffset > -1 && fixedOffset != prev) {
                    prev = fixedOffset;
                    trailer.SetLong(COSName.Prev, prev);
                }
            }
            if (prevSet.Contains(prev)) {
                throw new IOException($"/Prev loop at offset {prev}");
            }
        }
        this.XrefTrailerResolver.SetStartxref(startXrefOffset);
        trailer = this.XrefTrailerResolver.Trailer;
        base.Document.Trailer = trailer;
        base.Document.IsXRefStream =
            XrefTrailerResolver.XRefType.Stream == this.XrefTrailerResolver.XrefType;
        if (this.isLenient) {
            CheckXrefOffsets();
        }
        base.Document.AddXRefTable(this.XrefTrailerResolver.XrefTable);
        var maxValue = JavaCompat.ReduceOptional(
            JavaCompat.Map(
                JavaCompat.Stream(JavaCompat.MapKeySet(base.Document.XrefTable)),
                (value0) => value0.Number
            ),
            Math.Max
        );
        base.Document.HighestXRefObjectNumber = maxValue.IsPresent() ? maxValue.Get() : 0;
        return trailer;
    }

    long ParseXrefObjStream(long objByteOffset, bool isStandalone) {
        ReadObjectNumber();
        ReadGenerationNumber();
        ReadExpectedString(ObjMarker, true);
        // Many sections can share one stream. The first of them is the newest, and its entries
        // replace those of the others, so to parse the stream again would change nothing.
        // Several offsets can lead to one stream, with spaces or comments before it.
        var isNew = this.parsedXrefStreams.Add(base.Source.Position);
        if (!isNew && !isStandalone) {
            return -1;
        }
        var dict = ParseCOSDictionary(false);
        // The start of a dictionary can hold others, "4 0 obj<< 4 0 obj<< /Type/XRef", which all
        // end in the same place, with the same data after it.
        var endOfDictionary = base.Source.Position;
        isNew &= this.parsedXrefStreams.Add(endOfDictionary);
        if (!isNew && !isStandalone) {
            return -1;
        }
        try {
            using (var xrefStream = ParseCOSStream(dict)) {
                if (isStandalone) {
                    this.XrefTrailerResolver.NextXrefObj(
                        objByteOffset,
                        XrefTrailerResolver.XRefType.Stream
                    );
                    this.XrefTrailerResolver.Trailer = xrefStream;
                }
                if (isNew) {
                    var parser =
                        new PDFXrefStreamParser(xrefStream, base.Document, this.xrefStreamBudget);
                    parser.Parse(this.XrefTrailerResolver);
                } else if (this.failedXrefStreams.TryGetValue(endOfDictionary, out var error)) {
                    // A lenient parser goes on without an /XRefStm, but searches for the objects
                    // if a section of its own is damaged.
                    throw new IOException(error.Message, error);
                }
            }
        } catch (IOException ex) when (isNew) {
            this.failedXrefStreams[endOfDictionary] = ex;
            throw;
        }
        return dict.GetLong(COSName.Prev);
    }

    long GetStartxrefOffset() {
        byte[] buf;
        long skipBytes;
        try {
            int trailByteCount =
                this.FileLen < this.readTrailBytes ? (int)this.FileLen : this.readTrailBytes;
            buf = new byte[trailByteCount];
            skipBytes = this.FileLen - trailByteCount;
            base.Source.Seek(skipBytes);
            int off = 0;
            int readBytes;
            while (off < trailByteCount) {
                readBytes = base.Source.Read(buf, off, trailByteCount - off);
                if (readBytes < 1) {
                    throw new IOException(
                        $"No more bytes to read for trailing buffer, but expected: {trailByteCount - off}"
                    );
                }
                off += readBytes;
            }
        } finally {
            base.Source.Seek(0);
        }
        var bufOff = LastIndexOf(EofMarker, buf, buf.Length);
        if (bufOff < 0) {
            if (this.isLenient) {
                bufOff = buf.Length;
                LOG.LogDebug("Missing end of file marker '{Value}'", new string(EofMarker));
            } else {
                throw new IOException($"Missing end of file marker '{new string(EofMarker)}'");
            }
        }
        bufOff = LastIndexOf(STARTXREF, buf, bufOff);
        if (bufOff < 0) {
            throw new IOException("Missing 'startxref' marker.");
        } else {
            return skipBytes + bufOff;
        }
    }

    protected internal virtual int LastIndexOf(char[] pattern, byte[] buf, int endOff) {
        var lastPatternChOff = pattern.Length - 1;
        var bufOff = endOff;
        var patOff = lastPatternChOff;
        var lookupCh = pattern[patOff];
        while (--bufOff >= 0) {
            if ((sbyte)buf[bufOff] == (int)lookupCh) {
                if (--patOff < 0) {
                    return bufOff;
                }
                lookupCh = pattern[patOff];
            } else {
                if (patOff < lastPatternChOff) {
                    patOff = lastPatternChOff;
                    lookupCh = pattern[patOff];
                }
            }
        }
        return -1;
    }

    public virtual bool IsLenient {
        get => this.isLenient;
        protected internal set {
            if (this.InitialParseDone) {
                throw new ArgumentException("Cannot change leniency after parsing");
            }
            this.isLenient = value;
        }
    }

    public virtual COSBase DereferenceCOSObject(COSObject obj) {
        var currentPos = base.Source.Position;
        var key = obj.Key;
        if (this.dereferenceDepth >= MaxDereferenceDepth) {
            throw new IOException(
                $"More than {MaxDereferenceDepth} objects need the next one to be read, up to {key}"
            );
        }
        COSBase parsedObj;
        this.dereferenceDepth++;
        try {
            parsedObj = ParseObjectDynamically(key, false);
        } finally {
            this.dereferenceDepth--;
            if (currentPos > 0) {
                base.Source.Seek(currentPos);
            }
        }
        if (parsedObj != null) {
            parsedObj.IsDirect = false;
            parsedObj.Key = key;
        }
        return parsedObj;
    }

    public virtual RandomAccessReadView CreateRandomAccessReadView(
        long startPosition,
        long streamLength
    ) {
        return base.Source.CreateView(startPosition, streamLength);
    }

    protected internal virtual COSBase ParseObjectDynamically(
        COSObjectKey objKey,
        bool requireExistingNotCompressedObj
    ) {
        var pdfObject = base.Document.GetObjectFromPool(objKey);
        if (!pdfObject.IsObjectNull) {
            return pdfObject.GetObject();
        }
        var offsetOrObjstmObNr = GetObjectOffset(objKey, requireExistingNotCompressedObj);
        COSBase referencedObject = null;
        if (offsetOrObjstmObNr != null) {
            if (offsetOrObjstmObNr.Value > 0) {
                referencedObject = ParseFileObject(offsetOrObjstmObNr, objKey);
            } else {
                referencedObject = ParseObjectStreamObject(-offsetOrObjstmObNr.Value, objKey);
            }
        }
        if (referencedObject == null || referencedObject is COSNull) {
            pdfObject.SetToNull();
        }
        return referencedObject;
    }

    long? GetObjectOffset(COSObjectKey objKey, bool requireExistingNotCompressedObj) {
        var offsetOrObjstmObNr = JavaCompat.MapGetNullable(base.Document.XrefTable, objKey);
        if (offsetOrObjstmObNr == null && this.isLenient) {
            offsetOrObjstmObNr =
                JavaCompat.MapGetNullable(BruteForceParser.BFCOSObjectOffsets, objKey);
            if (offsetOrObjstmObNr != null) {
                LOG.LogDebug(
                    "Set missing offset {OffsetOrObjstmObNr} for object {ObjKey}",
                    offsetOrObjstmObNr,
                    objKey
                );
                base.Document.XrefTable[objKey] = offsetOrObjstmObNr.Value;
            }
        }
        if (requireExistingNotCompressedObj
            && (offsetOrObjstmObNr == null || offsetOrObjstmObNr.Value <= 0)
        ) {
            throw new IOException(
                $"Object must be defined and must not be compressed object: {objKey.Number}:{objKey.Generation}"
            );
        }
        return offsetOrObjstmObNr;
    }

    COSBase ParseFileObject(long? objOffset, COSObjectKey objKey) {
        base.Source.Seek(objOffset.Value);
        var readObjNr = ReadObjectNumber();
        var readObjGen = ReadGenerationNumber();
        ReadExpectedString(ObjMarker, true);
        if (readObjNr != objKey.Number || readObjGen != objKey.Generation) {
            throw new IOException(
                $"XREF for {objKey.Number}:{objKey.Generation} points to wrong object: {readObjNr}:{readObjGen} at offset {JavaCompat.StringValueOf(objOffset)}"
            );
        }
        SkipSpaces();
        var parsedObject = ParseDirObject();
        if (parsedObject != null) {
            parsedObject.IsDirect = false;
            parsedObject.Key = objKey;
        }
        var endObjectKey = ReadString();
        if (endObjectKey == BaseParser.StreamString) {
            base.Source.Rewind(
                JavaCompat.StringGetBytes(endObjectKey, JavaStandardCharsets.ISO88591).Length
            );
            if (parsedObject is COSDictionary) {
                var stream = ParseCOSStream((COSDictionary)parsedObject);
                if (this.SecurityHandler != null) {
                    this.SecurityHandler.DecryptStream(stream, objKey.Number, objKey.Generation);
                }
                // Last, since what is above can end with the time of the page, and is then done again.
                CountStream(stream);
                parsedObject = stream;
            } else {
                throw new IOException(
                    $"Stream not preceded by dictionary (offset: {JavaCompat.StringValueOf(objOffset)})."
                );
            }
            SkipSpaces();
            endObjectKey = ReadLine();
            if (!endObjectKey.StartsWith(BaseParser.EndobjString, StringComparison.Ordinal)
                && endObjectKey.StartsWith(BaseParser.EndstreamString, StringComparison.Ordinal)
            ) {
                endObjectKey = JavaCompat.StringTrim(endObjectKey.Substring(9));
                if (endObjectKey.Length == 0) {
                    endObjectKey = ReadLine();
                }
            }
        } else {
            if (this.SecurityHandler != null) {
                this.SecurityHandler.Decrypt(parsedObject, objKey.Number, objKey.Generation);
            }
        }
        if (!endObjectKey.StartsWith(BaseParser.EndobjString, StringComparison.Ordinal)) {
            if (this.isLenient) {
                LOG.LogWarning(
                    "Object ({ReadObjNr}:{ReadObjGen}) at offset {ObjOffset} does not end with 'endobj' but with '{EndObjectKey}'",
                    readObjNr,
                    readObjGen,
                    objOffset,
                    endObjectKey
                );
            } else {
                throw new IOException(
                    $"Object ({readObjNr}:{readObjGen}) at offset {JavaCompat.StringValueOf(objOffset)} does not end with 'endobj' but with '{endObjectKey}'"
                );
            }
        }
        return parsedObject;
    }

    protected internal virtual COSBase ParseObjectStreamObject(long objstmObjNr, COSObjectKey key) {
        var streamObjects = JavaCompat.ComputeIfAbsent(
            this.decompressedObjects,
            objstmObjNr,
            (n) => JavaCompat.NewJavaDictionary<COSObjectKey, COSBase>()
        );
        var objectStreamObject = JavaCompat.MapRemove(streamObjects, key);
        if (objectStreamObject != null) {
            return objectStreamObject;
        }
        if (this.parsedObjectStreams.TryGetValue(objstmObjNr, out var failure)
            && (failure == null || !failure.MayBeOver)
        ) {
            if (failure != null && (!this.isLenient || failure.IsOverLimit)) {
                throw failure.Again();
            }
            return null;
        }
        var objKey = GetObjectKey(objstmObjNr, 0);
        var objstmObj = base.Document.GetObjectFromPool(objKey);
        // Object streams cannot hold streams. A chain of them would fill the stack.
        if (!objstmObj.IsDereferenced
            && base.Document.XrefTable.TryGetValue(objKey, out var objstmOffset)
            && objstmOffset < 0
        ) {
            if (!this.isLenient) {
                throw new IOException(
                    $"Object stream {objstmObjNr} is itself in object stream {-objstmOffset}"
                );
            }
            LOG.LogError(
                "Object stream {ObjstmObjNr} is itself in object stream {OuterObjNr}",
                objstmObjNr,
                -objstmOffset
            );
            return null;
        }
        var objstmBaseObj = objstmObj.GetObject();
        if (objstmBaseObj is COSStream) {
            try {
                var parser = new PDFObjectStreamParser((COSStream)objstmBaseObj, base.Document);
                var allStreamObjects = parser.ParseAllObjects();
                objectStreamObject = JavaCompat.MapRemove(allStreamObjects, key);
                JavaCompat.ForEach(
                    allStreamObjects,
                    (value0, value1) => {
                        JavaCompat.MapPutIfAbsent(streamObjects, value0, value1);
                    }
                );
                this.parsedObjectStreams[objstmObjNr] = null;
            } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
                // Not for a page that ran out of time, which says nothing about the stream.
                failure = new ReadFailure(ex);
                this.parsedObjectStreams[objstmObjNr] = failure;
                // An object over a limit is not null, so the caller has to know.
                if (this.isLenient && !failure.IsOverLimit) {
                    LOG.LogError(
                        ex,
                        "object stream {ObjstmObjNr} could not be parsed due to an exception",
                        objstmObjNr
                    );
                } else {
                    throw;
                }
            }
        } else if (objstmBaseObj == null) {
            objstmObj.CheckNotOverLimit();
        }
        return objectStreamObject;
    }

    COSNumber GetLength(COSBase lengthBaseObj) {
        if (lengthBaseObj == null) {
            return null;
        }
        if (lengthBaseObj is COSNumber) {
            return (COSNumber)lengthBaseObj;
        }
        if (lengthBaseObj is COSObject) {
            var lengthObj = (COSObject)lengthBaseObj;
            var length = lengthObj.GetObject();
            if (length == null) {
                lengthObj.CheckNotOverLimit();
                throw new IOException("Length object content was not read.");
            }
            if (COSNull.Null == length) {
                LOG.LogWarning("Length object ({Key}) not found", lengthObj.Key);
                return null;
            }
            if (length is COSNumber) {
                return (COSNumber)length;
            }
            throw new IOException(
                $"Wrong type of referenced length object {lengthObj}: {((object)length).GetType().Name}"
            );
        }
        throw new IOException($"Wrong type of length object: {((object)lengthBaseObj).GetType().Name}");
    }

    protected internal virtual COSStream ParseCOSStream(COSDictionary dic) {
        ReadString();
        SkipWhiteSpaces();
        var streamLengthObj = GetLength(dic.GetItem(COSName.Length));
        if (streamLengthObj == null) {
            if (this.isLenient) {
                LOG.LogWarning(
                    "The stream doesn't provide any stream length, using fallback readUntilEnd, at offset {Position}",
                    base.Source.Position
                );
            } else {
                throw new IOException("Missing length for stream.");
            }
        }
        var streamStartPosition = base.Source.Position;
        long streamLength;
        if (streamLengthObj != null && ValidateStreamLength(streamLengthObj.LongValue)) {
            streamLength = streamLengthObj.LongValue;
            base.Source.Seek(base.Source.Position + streamLengthObj.IntValue);
        } else {
            streamLength = ReadUntilEndStream(new EndstreamFilterStream());
            if (streamLengthObj == null || streamLengthObj.LongValue != streamLength) {
                dic.SetLong(COSName.Length, streamLength);
            }
        }
        var endStream = ReadString();
        if (endStream == "endobj" && this.isLenient) {
            LOG.LogWarning(
                "stream ends with 'endobj' instead of 'endstream' at offset {Position}",
                base.Source.Position
            );
            base.Source.Rewind(ENDOBJ.Length);
        } else {
            if (endStream.Length > 9
                && this.isLenient
                && endStream.StartsWith(BaseParser.EndstreamString, StringComparison.Ordinal)
            ) {
                LOG.LogWarning(
                    "stream ends with '{EndStream}' instead of 'endstream' at offset {Position}",
                    endStream,
                    base.Source.Position
                );
                base.Source.Rewind(
                    JavaCompat
                        .StringGetBytes(endStream.Substring(9), JavaStandardCharsets.ISO88591)
                        .Length
                );
            } else {
                if (endStream != BaseParser.EndstreamString) {
                    throw new IOException(
                        $"Error reading stream, expected='endstream' actual='{endStream}' at offset {base.Source.Position}"
                    );
                }
            }
        }
        return base.Document.CreateCOSStream(dic, streamStartPosition, streamLength);
    }

    /// <summary>
    /// Marks the stream if it and the ones before it have too many bytes for the file. For
    /// objects of the document only, each of which is read once.
    /// </summary>
    internal void CountStream(COSStream stream) {
        this.streamBytes += stream.LengthInSource;
        stream.OverlapsTooMuch = this.streamBytes > MaxStreamBytesPerFileByte * this.FileLen;
    }

    // What the searches for the end of a stream have found, in the order of the file. These
    // do not overlap: a search that comes to one of them ends there, so that no part of the
    // file is searched again for every stream, in whatever order they are read.
    readonly List<EndSearch> endSearches = new List<EndSearch>();

    // Shorter searches are not kept, so that a file with many streams does not keep them all.
    const int MinEndSearchLength = 4 * STRMBUFLEN;

    // Every stream that starts from Start to ContentEnd has its contents end at ContentEnd,
    // and leaves the source at Position.
    readonly struct EndSearch {
        internal EndSearch(long start, long contentEnd, long position) {
            Start = start;
            ContentEnd = contentEnd;
            Position = position;
        }

        internal long Start { get; }

        internal long ContentEnd { get; }

        internal long Position { get; }
    }

    long ReadUntilEndStream(EndstreamFilterStream @out) {
        var start = base.Source.Position;
        var index = FindEndSearch(start);
        var isKnown = index < this.endSearches.Count;
        var known = isKnown ? this.endSearches[index] : default;
        var contentEnd =
            start + SearchEndStream(@out, isKnown ? known.Start - start : long.MaxValue);
        if (isKnown && contentEnd >= known.Start) {
            // There is no end before the known one.
            if (contentEnd < known.ContentEnd) {
                // Whether the end of the contents is a line end to leave out depends on the
                // first bytes and the last ones only.
                var last = Math.Max(contentEnd, known.ContentEnd - STRMBUFLEN);
                if (last > contentEnd) {
                    @out.Skip(last - contentEnd);
                }
                base.Source.Seek(last);
                var length = (int)(known.ContentEnd - last);
                ReadFully(length);
                @out.Filter(this.strmBuf, 0, length);
            }
            base.Source.Seek(known.Position);
            if (start < known.Start) {
                this.endSearches[index] = new EndSearch(start, known.ContentEnd, known.Position);
            }
        } else if (contentEnd - start >= MinEndSearchLength) {
            this.endSearches.Insert(index, new EndSearch(start, contentEnd, base.Source.Position));
        }
        return @out.CalculateLength();
    }

    // The index of the first search that ends after the position, or their count.
    int FindEndSearch(long position) {
        var low = 0;
        var high = this.endSearches.Count;
        while (low < high) {
            var middle = low + (high - low) / 2;
            if (this.endSearches[middle].ContentEnd > position) {
                high = middle;
            } else {
                low = middle + 1;
            }
        }
        return low;
    }

    void ReadFully(int length) {
        for (int offset = 0; offset < length; ) {
            var count = base.Source.Read(this.strmBuf, offset, length - offset);
            if (count <= 0) {
                throw new EndOfStreamException();
            }
            offset += count;
        }
    }

    // Passes the bytes before the next endstream or endobj, or all that are left, to out.
    // Stops early, with the source anywhere, once it has passed on enough bytes and the
    // first ones have decided what out does. A read can return as little as one byte.
    long SearchEndStream(EndstreamFilterStream @out, long enough) {
        long contentLength = 0;
        int bufSize;
        int charMatchCount = 0;
        var keyw = ENDSTREAM;
        int quickTestOffset = 5;
        while ((bufSize = base.Source.Read(this.strmBuf, charMatchCount, STRMBUFLEN - charMatchCount)) > 0) {
            bufSize += charMatchCount;
            var bIdx = charMatchCount;
            int quickTestIdx;
            for (int maxQuicktestIdx = bufSize - quickTestOffset; bIdx < bufSize; bIdx++) {
                quickTestIdx = bIdx + quickTestOffset;
                if (charMatchCount == 0 && quickTestIdx < maxQuicktestIdx) {
                    var ch = this.strmBuf[quickTestIdx];
                    if ((sbyte)ch > (int)'t' || (sbyte)ch < (int)'a') {
                        bIdx = quickTestIdx;
                        continue;
                    }
                }
                var ch2 = this.strmBuf[bIdx];
                if ((sbyte)ch2 == (sbyte)keyw[charMatchCount]) {
                    if (++charMatchCount == keyw.Length) {
                        bIdx++;
                        break;
                    }
                } else {
                    if (charMatchCount == 3 && (sbyte)ch2 == (sbyte)ENDOBJ[charMatchCount]) {
                        keyw = ENDOBJ;
                        charMatchCount++;
                    } else {
                        charMatchCount = ch2 == BaseParser.E
                            ? 1
                            : (ch2 == BaseParser.N && charMatchCount == 7 ? 2 : 0);
                        keyw = ENDSTREAM;
                    }
                }
            }
            var contentBytes = Math.Max(0, bIdx - charMatchCount);
            if (contentBytes > 0) {
                @out.Filter(this.strmBuf, 0, contentBytes);
                contentLength += contentBytes;
            }
            if (charMatchCount == keyw.Length) {
                base.Source.Rewind(bufSize - contentBytes);
                break;
            } else {
                if (@out.IsDecided && contentLength >= enough) {
                    break;
                }
                JavaCompat.ArrayCopy(keyw, 0, this.strmBuf, 0, charMatchCount);
            }
        }
        return contentLength;
    }

    bool ValidateStreamLength(long streamLength) {
        var originOffset = base.Source.Position;
        if (streamLength == 0) {
            LOG.LogDebug(
                "Suspicious stream length 0, stream position: {OriginOffset}",
                originOffset
            );
            return false;
        } else {
            if (streamLength < 0) {
                LOG.LogWarning(
                    "Invalid stream length: {StreamLength}, start position: {OriginOffset}",
                    streamLength,
                    originOffset
                );
                return false;
            }
        }
        var expectedEndOfStream = originOffset + streamLength;
        if (expectedEndOfStream > this.FileLen) {
            LOG.LogWarning(
                "The end of the stream is out of range, using workaround to read the stream, stream start position: {OriginOffset}, length: {StreamLength}, expected end position: {ExpectedEndOfStream}",
                originOffset,
                streamLength,
                expectedEndOfStream
            );
            return false;
        }
        base.Source.Seek(expectedEndOfStream);
        SkipSpaces();
        var endStreamFound = IsString(ENDSTREAM);
        base.Source.Seek(originOffset);
        if (!endStreamFound) {
            LOG.LogWarning(
                "The end of the stream doesn't point to the correct offset, using workaround to read the stream, stream start position: {OriginOffset}, length: {StreamLength}, expected end position: {ExpectedEndOfStream}",
                originOffset,
                streamLength,
                expectedEndOfStream
            );
            return false;
        }
        return true;
    }

    long CheckXRefOffset(long startXRefOffset) {
        if (!this.isLenient) {
            return startXRefOffset;
        }
        base.Source.Seek(startXRefOffset);
        SkipSpaces();
        if (IsString(XREF_TABLE)) {
            return startXRefOffset;
        }
        if (startXRefOffset > 0) {
            if (CheckXRefStreamOffset(startXRefOffset)) {
                return startXRefOffset;
            } else {
                return CalculateXRefFixedOffset(startXRefOffset);
            }
        }
        return -1;
    }

    bool CheckXRefStreamOffset(long startXRefOffset) {
        if (!this.isLenient || startXRefOffset == 0) {
            return true;
        }
        base.Source.Seek(startXRefOffset - 1);
        var nextValue = base.Source.Read();
        if (BaseParser.IsWhitespace(nextValue)) {
            SkipSpaces();
            if (IsDigit()) {
                try {
                    ReadObjectNumber();
                    ReadGenerationNumber();
                    ReadExpectedString(ObjMarker, true);
                    var dict = ParseCOSDictionary(false);
                    base.Source.Seek(startXRefOffset);
                    if ("XRef" == dict.GetNameAsString(COSName.Type)) {
                        return true;
                    }
                } catch (IOException exception) {
                    LOG.LogDebug(
                        exception,
                        "No Xref stream at given location {StartXRefOffset}",
                        startXRefOffset
                    );
                    base.Source.Seek(startXRefOffset);
                }
            }
        }
        return false;
    }

    long CalculateXRefFixedOffset(long objectOffset) {
        if (objectOffset < 0) {
            LOG.LogError(
                "Invalid object offset {ObjectOffset} when searching for a xref table/stream",
                objectOffset
            );
            return 0;
        }
        var newOffset = BruteForceParser.BfSearchForXRef(objectOffset);
        if (newOffset > -1) {
            LOG.LogDebug(
                "Fixed reference for xref table/stream {ObjectOffset} -> {NewOffset}",
                objectOffset,
                newOffset
            );
            return newOffset;
        }
        LOG.LogError(
            "Can't find the object xref table/stream at offset {ObjectOffset}",
            objectOffset
        );
        return 0;
    }

    bool ValidateXrefOffsets(IDictionary<COSObjectKey, long> xrefOffset) {
        if (xrefOffset == null) {
            return true;
        }
        IDictionary<COSObjectKey, COSObjectKey> correctedKeys =
            JavaCompat.NewJavaDictionary<COSObjectKey, COSObjectKey>();
        var validKeys = new HashSet<COSObjectKey>();
        foreach (var objectEntry in JavaCompat.MapEntrySet(xrefOffset)) {
            var objectKey = objectEntry.Key;
            var objectOffset = objectEntry.Value;
            if (objectOffset != default && objectOffset >= 0) {
                var foundObjectKey = FindObjectKey(objectKey, objectOffset, xrefOffset);
                if (foundObjectKey == null) {
                    LOG.LogDebug(
                        "Stop checking xref offsets as at least one ({ObjectKey}) couldn't be dereferenced",
                        objectKey
                    );
                    return false;
                } else {
                    if (foundObjectKey != objectKey) {
                        correctedKeys[objectKey] = foundObjectKey;
                    } else {
                        validKeys.Add(objectKey);
                    }
                }
            }
        }
        IDictionary<COSObjectKey, long> correctedPointers =
            JavaCompat.NewJavaDictionary<COSObjectKey, long>();
        foreach (var correctedKeyEntry in JavaCompat.MapEntrySet(correctedKeys)) {
            if (!validKeys.Contains(correctedKeyEntry.Value)) {
                correctedPointers[correctedKeyEntry.Value] =
                    JavaCompat.MapGetNullable(xrefOffset, correctedKeyEntry.Key).Value;
            }
        }
        JavaCompat.ForEach(correctedKeys, (key, value) => JavaCompat.MapRemove(xrefOffset, key));
        JavaCompat.MapPutAll(
            xrefOffset,
            JavaCompat.CastDictionary<COSObjectKey, long>(correctedPointers)
        );
        return true;
    }

    void CheckXrefOffsets() {
        var xrefOffset = this.XrefTrailerResolver.XrefTable;
        if (!ValidateXrefOffsets(xrefOffset)) {
            var bfCOSObjectKeyOffsets = BruteForceParser.BFCOSObjectOffsets;
            if (bfCOSObjectKeyOffsets.Count > 0) {
                LOG.LogDebug("Replaced read xref table with the results of a brute force search");
                xrefOffset.Clear();
                JavaCompat.MapPutAll(
                    xrefOffset,
                    JavaCompat.CastDictionary<COSObjectKey, long>(bfCOSObjectKeyOffsets)
                );
            }
        }
    }

    COSObjectKey FindObjectKey(
        COSObjectKey objectKey,
        long offset,
        IDictionary<COSObjectKey, long> xrefOffset
    ) {
        if (offset < MINIMUM_SEARCH_OFFSET) {
            return null;
        }
        try {
            base.Source.Seek(offset);
            SkipWhiteSpaces();
            if (base.Source.Position == offset) {
                base.Source.Seek(offset - 1);
                if (base.Source.Position < offset) {
                    if (!IsDigit()) {
                        base.Source.Read();
                    } else {
                        var current = base.Source.Position;
                        base.Source.Seek(--current);
                        while (IsDigit()) {
                            base.Source.Seek(--current);
                        }
                        var newObjNr = ReadObjectNumber();
                        var newGenNr = ReadGenerationNumber();
                        var newObjKey = new COSObjectKey(newObjNr, newGenNr);
                        var existingOffset = JavaCompat.MapGetNullable(xrefOffset, newObjKey);
                        if (existingOffset != null
                            && existingOffset.Value > 0
                            && Math.Abs(offset - existingOffset.Value) < 10
                        ) {
                            LOG.LogDebug(
                                "Found the object {NewObjKey} instead of {ObjectKey} at offset {Offset} - ignoring",
                                newObjKey,
                                objectKey,
                                offset
                            );
                            return null;
                        }
                        base.Source.Seek(offset);
                    }
                }
            }
            var foundObjectNumber = ReadObjectNumber();
            if (objectKey.Number != foundObjectNumber) {
                LOG.LogWarning(
                    "found wrong object number. expected [{Number}] found [{FoundObjectNumber}]",
                    objectKey.Number,
                    foundObjectNumber
                );
                if (!this.isLenient) {
                    return null;
                } else {
                    objectKey = new COSObjectKey(foundObjectNumber, objectKey.Generation);
                }
            }
            var genNumber = ReadGenerationNumber();
            ReadExpectedString(ObjMarker, true);
            if (genNumber == objectKey.Generation) {
                return objectKey;
            } else {
                if (this.isLenient && genNumber > objectKey.Generation) {
                    return new COSObjectKey(objectKey.Number, genNumber);
                }
            }
        } catch (IOException exception) {
            LOG.LogDebug(
                exception,
                "No valid object at given location {Offset} - ignoring",
                offset
            );
        }
        return null;
    }

    BruteForceParser BruteForceParser {
        get {
            if (this.bruteForceParser == null) {
                this.bruteForceParser = new BruteForceParser(base.Source, base.Document);
            }
            return this.bruteForceParser;
        }
    }

    protected internal virtual void CheckPages(COSDictionary root) {
        if (this.trailerWasRebuild) {
            var pages = root.GetCOSDictionary(COSName.Pages);
            if (pages != null) {
                CheckPagesDictionary(
                    pages,
                    new HashSet<COSObject>(),
                    new Dictionary<COSArray, Dictionary<COSObject, int>>()
                );
            }
        }
        if (root.GetCOSDictionary(COSName.Pages) == null) {
            throw new IOException("Page tree root must be a dictionary");
        }
    }

    // Removing the kids one by one would search the array for each of them, so they are counted
    // in removals first. Nodes can share an array, so it is brought up to date before it is read.
    int CheckPagesDictionary(
        COSDictionary pagesDict,
        ISet<COSObject> set,
        Dictionary<COSArray, Dictionary<COSObject, int>> removals
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var kidsArray = pagesDict.GetCOSArray(COSName.Kids);
        int numberOfPages = 0;
        if (kidsArray != null) {
            RemoveKids(kidsArray, removals);
            var kidsList = kidsArray.ToList();
            foreach (var kid in kidsList) {
                // RemoveKids leaves only references.
                var kidObject = (COSObject)kid;
                if (set.Contains(kidObject)) {
                    CountRemoval(kidsArray, kidObject, removals);
                    continue;
                }
                var kidBaseobject = kidObject.GetObject();
                if (kidBaseobject == null || object.Equals(kidBaseobject, COSNull.Null)) {
                    LOG.LogWarning("Removed null object {Kid} from pages dictionary", kid);
                    CountRemoval(kidsArray, kidObject, removals);
                } else {
                    if (kidBaseobject is COSDictionary) {
                        var kidDictionary = (COSDictionary)kidBaseobject;
                        var type = kidDictionary.GetCOSName(COSName.Type);
                        if (COSName.Pages.Equals(type)) {
                            set.Add(kidObject);
                            numberOfPages += CheckPagesDictionary(kidDictionary, set, removals);
                        } else {
                            if (COSName.Page.Equals(type)) {
                                numberOfPages++;
                            }
                        }
                    }
                }
            }
            RemoveKids(kidsArray, removals);
        }
        pagesDict.SetInt(COSName.Count, numberOfPages);
        return numberOfPages;
    }

    static void CountRemoval(
        COSArray kids,
        COSObject kid,
        Dictionary<COSArray, Dictionary<COSObject, int>> removals
    ) {
        if (!removals.TryGetValue(kids, out var counts)) {
            removals[kids] = counts = new Dictionary<COSObject, int>();
        }
        counts.TryGetValue(kid, out var count);
        counts[kid] = count + 1;
    }

    // Removes what is not a reference, and the first ones of each kid, as many as were counted.
    static void RemoveKids(
        COSArray kids,
        Dictionary<COSArray, Dictionary<COSObject, int>> removals
    ) {
        if (removals.TryGetValue(kids, out var counts)) {
            removals.Remove(kids);
        }
        kids.RemoveWhere(kid => {
            if (kid is not COSObject kidObject) {
                return true;
            }
            if (counts == null || !counts.TryGetValue(kidObject, out var count) || count == 0) {
                return false;
            }
            counts[kidObject] = count - 1;
            return true;
        });
    }

    long ParseStartXref() {
        long startXref = -1;
        if (IsString(STARTXREF)) {
            ReadString();
            SkipSpaces();
            startXref = ReadLong();
        }
        return startXref;
    }

    bool IsString(byte[] @string) {
        bool bytesMatching = true;
        var originOffset = base.Source.Position;
        foreach (var c in @string) {
            if (base.Source.Read() != (sbyte)c) {
                bytesMatching = false;
                break;
            }
        }
        base.Source.Seek(originOffset);
        return bytesMatching;
    }

    protected internal virtual bool IsString(char[] @string) {
        bool bytesMatching = true;
        var originOffset = base.Source.Position;
        foreach (var c in @string) {
            if (base.Source.Read() != (int)c) {
                bytesMatching = false;
                break;
            }
        }
        base.Source.Seek(originOffset);
        return bytesMatching;
    }

    bool ParseTrailer() {
        var trailerOffset = base.Source.Position;
        if (this.isLenient) {
            var nextCharacter = base.Source.Peek();
            while (nextCharacter != (int)'t' && BaseParser.IsDigit(nextCharacter)) {
                if (base.Source.Position == trailerOffset) {
                    LOG.LogWarning(
                        "Expected trailer object at offset {TrailerOffset}, keep trying",
                        trailerOffset
                    );
                }
                ReadLine();
                nextCharacter = base.Source.Peek();
            }
        }
        if (base.Source.Peek() != (int)'t') {
            return false;
        }
        var currentOffset = base.Source.Position;
        var nextLine = ReadLine();
        if (JavaCompat.StringTrim(nextLine) != "trailer") {
            if (nextLine.StartsWith("trailer", StringComparison.Ordinal)) {
                var len = "trailer".Length;
                base.Source.Seek(currentOffset + len);
            } else {
                return false;
            }
        }
        SkipSpaces();
        var parsedTrailer = ParseCOSDictionary(true);
        this.XrefTrailerResolver.Trailer = parsedTrailer;
        SkipSpaces();
        return true;
    }

    protected internal virtual bool ParsePDFHeader() {
        return ParseHeader(PDF_HEADER, PDF_DEFAULT_VERSION);
    }

    protected internal virtual bool ParseFDFHeader() {
        return ParseHeader(FDF_HEADER, FDF_DEFAULT_VERSION);
    }

    bool ParseHeader(string headerMarker, string defaultVersion) {
        var header = ReadLine();
        if (!header.Contains(headerMarker)) {
            header = ReadLine();
            while (!header.Contains(headerMarker)) {
                if (header.Length > 0 && JavaCompat.IsDigit(header[0])) {
                    break;
                }
                header = ReadLine();
            }
        }
        if (!header.Contains(headerMarker)) {
            base.Source.Seek(0);
            return false;
        }
        var headerStart = header.IndexOf(headerMarker, StringComparison.Ordinal);
        if (headerStart > 0) {
            header = header.Substring(headerStart);
        }
        if (header.StartsWith(headerMarker, StringComparison.Ordinal)
            && !JavaCompat.StringMatches(header, $"{headerMarker}\\d.\\d")
        ) {
            if (header.Length < headerMarker.Length + 3) {
                header = $"{headerMarker}{defaultVersion}";
                LOG.LogDebug(
                    "No version found, set to {DefaultVersion} as default.",
                    defaultVersion
                );
            } else {
                var headerGarbage = $"{header.Substring(headerMarker.Length
          + 3)}\n";
                header = header.Substring(0, headerMarker.Length + 3);
                base.Source.Rewind(
                    JavaCompat.StringGetBytes(headerGarbage, JavaStandardCharsets.ISO88591).Length
                );
            }
        }
        float headerVersion = -1;
        try {
            var headerParts = JavaCompat.StringSplit(header, "-", 0);
            if (headerParts.Length == 2) {
                headerVersion = JavaCompat.ParseFloat(headerParts[1]);
            }
        } catch (JavaNumberFormatException exception) {
            LOG.LogDebug(exception, "Can't parse the header version.");
        }
        if (headerVersion < 0) {
            if (this.isLenient) {
                headerVersion = 1.7F;
            } else {
                throw new IOException($"Error getting header version: {header}");
            }
        }
        base.Document.Version = headerVersion;
        base.Source.Seek(0);
        return true;
    }

    protected internal virtual bool ParseXrefTable(long startByteOffset) {
        if (base.Source.Peek() != (int)'x') {
            return false;
        }
        var xref = ReadString();
        if (JavaCompat.StringTrim(xref) != "xref") {
            return false;
        }
        var str = ReadString();
        var b = JavaCompat.StringGetBytes(str, JavaStandardCharsets.ISO88591);
        base.Source.Rewind(b.Length);
        this.XrefTrailerResolver.NextXrefObj(startByteOffset, XrefTrailerResolver.XRefType.Table);
        if (str.StartsWith("trailer", StringComparison.Ordinal)) {
            LOG.LogWarning("skipping empty xref table");
            return false;
        }
        while (true) {
            var currentLine = ReadLine();
            var splitString = StringUtil.SplitOnSpace(currentLine);
            if (splitString.Length != 2) {
                LOG.LogWarning("Unexpected XRefTable Entry: {CurrentLine}", currentLine);
                return false;
            }
            long currObjID;
            try {
                currObjID = JavaCompat.ParseLong(splitString[0]);
            } catch (JavaNumberFormatException) {
                LOG.LogWarning(
                    "XRefTable: invalid ID for the first object: {CurrentLine}",
                    currentLine
                );
                return false;
            }
            int count;
            try {
                count = JavaCompat.ParseInt(splitString[1], 10);
            } catch (JavaNumberFormatException) {
                LOG.LogWarning("XRefTable: invalid number of objects: {CurrentLine}", currentLine);
                return false;
            }
            SkipSpaces();
            for (int i = 0; i < count; i++) {
                if (base.Source.IsEOF || IsEndOfName(base.Source.Peek())) {
                    break;
                }
                if (base.Source.Peek() == (int)'t') {
                    break;
                }
                currentLine = ReadLine();
                splitString = StringUtil.SplitOnSpace(currentLine);
                if (splitString.Length < 3) {
                    LOG.LogWarning("invalid xref line: {CurrentLine}", currentLine);
                    break;
                }
                if (splitString[splitString.Length - 1] == "n") {
                    try {
                        var currOffset = JavaCompat.ParseLong(splitString[0]);
                        if (currOffset > 0) {
                            var currGenID = JavaCompat.ParseInt(splitString[1], 10);
                            if (currObjID >= 0 && currGenID >= 0 && !IsObjectKey(currObjID, currGenID)) {
                                LOG.LogWarning(
                                    "Skipped the xref entry of object {CurrObjID} {CurrGenID}, which cannot exist",
                                    currObjID,
                                    currGenID
                                );
                            } else {
                                var objKey = new COSObjectKey(currObjID, currGenID);
                                this.XrefTrailerResolver.SetXRef(objKey, currOffset);
                            }
                        }
                    } catch (ArgumentException e) {
                        throw new IOException(null, e);
                    }
                } else {
                    if (splitString[2] != "f") {
                        throw new IOException($"Corrupt XRefTable Entry - ObjID:{currObjID}");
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

    protected internal virtual PDEncryption Encryption {
        get {
            if (base.Document == null) {
                throw new IOException("You must parse the document first before calling getEncryption()");
            }
            return this.encryption;
        }
    }

    protected internal virtual AccessPermission AccessPermission {
        get {
            if (base.Document == null) {
                throw new IOException(
                    "You must parse the document first before calling getAccessPermission()"
                );
            }
            return this.accessPermission;
        }
    }

    protected internal virtual void PrepareDecryption() {
        if (this.encryption != null) {
            return;
        }
        var encryptionDictionary = base.Document.EncryptionDictionary;
        if (encryptionDictionary == null) {
            return;
        }
        X509Certificate2Collection ks = null;
        try {
            this.encryption = new PDEncryption(encryptionDictionary);
            DecryptionMaterial decryptionMaterial;
            if (this.keyStoreInputStream != null) {
                ks = CryptoHelpers.CreateKeyStore("PKCS12");
                CryptoHelpers.LoadKeyStore(
                    ks,
                    this.keyStoreInputStream,
                    this.password.ToCharArray()
                );
                decryptionMaterial =
                    new PublicKeyDecryptionMaterial(ks, this.keyAlias, this.password);
            } else {
                decryptionMaterial = new StandardDecryptionMaterial(this.password);
            }
            this.SecurityHandler = this.encryption.SecurityHandler;
            this.SecurityHandler.PrepareForDecryption(
                this.encryption,
                base.Document.DocumentID,
                decryptionMaterial
            );
            this.accessPermission = this.SecurityHandler.CurrentAccessPermission;
        } catch (Exception e) when (e is not IOException && ExceptionFilters.CanHandle(e)) {
            // A host can register security handlers of its own.
            throw new IOException(
                $"Error ({((object)e).GetType().Name}) while creating security handler for decryption",
                e
            );
        } finally {
            if (ks != null) {
                CryptoHelpers.DisposeKeyStore(ks);
            }
            if (this.keyStoreInputStream != null) {
                IOUtils.CloseQuietly(this.keyStoreInputStream);
            }
        }
    }
}
