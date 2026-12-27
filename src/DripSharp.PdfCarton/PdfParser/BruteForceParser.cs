// Mechanically translated from: org/apache/pdfbox/pdfparser/BruteForceParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfParser;

public class BruteForceParser : COSParser {
    static readonly char[] XREF_TABLE = new char[] { 'x', 'r', 'e', 'f' };

    static readonly char[] XREF_STREAM = new char[] { '/', 'X', 'R', 'e', 'f' };

    const long MINIMUM_SEARCH_OFFSET = 6;

    static readonly char[] EOF_MARKER = new char[] { '%', '%', 'E', 'O', 'F' };

    static readonly char[] OBJ_MARKER = new char[] { 'o', 'b', 'j' };

    static readonly char[] TRAILER_MARKER = new char[] { 't', 'r', 'a', 'i', 'l', 'e', 'r' };

    static readonly char[] OBJ_STREAM = new char[] { '/', 'O', 'b', 'j', 'S', 't', 'm' };

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(BruteForceParser));

    readonly IDictionary<COSObjectKey, long> bfSearchCOSObjectKeyOffsets;

    bool bfSearchTriggered;

    public BruteForceParser(IRandomAccessRead source, COSDocument document) : base(source) {
        this.bfSearchCOSObjectKeyOffsets = JavaCompat.NewJavaDictionary<COSObjectKey, long>();
        this.bfSearchTriggered = false;

        this.Document = document;
    }

    public virtual bool BfSearchTriggered() {
        return this.bfSearchTriggered;
    }

    protected internal virtual IDictionary<COSObjectKey, long> BFCOSObjectOffsets {
        get {
            if (!this.bfSearchTriggered) {
                this.bfSearchTriggered = true;
                BfSearchForObjects();
            }
            return this.bfSearchCOSObjectKeyOffsets;
        }
    }

    // The file is searched in pieces of this size.
    readonly byte[] searchBuffer = new byte[8192];

    /// <summary>
    /// Finds the next occurrence of the bytes, or -1, and leaves the source anywhere.
    /// </summary>
    long IndexOf(ReadOnlySpan<byte> bytes, long from) {
        while (true) {
            base.Source.Seek(from);
            int length = 0;
            int read;
            while (length < this.searchBuffer.Length
                && (read = base.Source.Read(
                        this.searchBuffer,
                        length,
                        this.searchBuffer.Length - length
                    )
                ) > 0
            ) {
                length += read;
            }
            var found = this.searchBuffer.AsSpan(0, length).IndexOf(bytes);
            if (found >= 0) {
                return from + found;
            }
            if (length < this.searchBuffer.Length) {
                return -1;
            }
            // The next piece starts with the end of this one, which can hold a part.
            from += length - (bytes.Length - 1);
        }
    }

    // Finds every "number generation obj" after white space, before the last %%EOF.
    void BfSearchForObjects() {
        var lastEOFMarker = BfSearchForLastEOFMarker();
        var originOffset = base.Source.Position;
        long lastObjectId = long.MinValue;
        int lastGenID = int.MinValue;
        long lastObjOffset = long.MinValue;
        bool endOfObjFound = false;
        var end = Math.Max(lastEOFMarker, MINIMUM_SEARCH_OFFSET + 1);
        var offset = IndexOf("obj"u8, MINIMUM_SEARCH_OFFSET);
        for (; offset >= 0; offset = IndexOf("obj"u8, offset + 3)) {
            // An object counts if the white space before it, or the e of its endobj, comes before the end.
            if (offset - 3 >= end) {
                break;
            }
            if (offset - 3 >= MINIMUM_SEARCH_OFFSET) {
                base.Source.Seek(offset - 3);
                if (base.Source.Read() == 'e' && base.Source.Read() == 'n' && base.Source.Read() == 'd') {
                    endOfObjFound = true;
                    continue;
                }
            }
            if (offset - 1 < MINIMUM_SEARCH_OFFSET || offset - 1 >= end) {
                continue;
            }
            base.Source.Seek(offset - 1);
            if (!IsWhitespace()) {
                continue;
            }
            var tempOffset = offset - 2;
            base.Source.Seek(tempOffset);
            var genID = base.Source.Peek();
            if (!BaseParser.IsDigit(genID)) {
                continue;
            }
            genID -= '0';
            tempOffset--;
            base.Source.Seek(tempOffset);
            if (!IsWhitespace()) {
                continue;
            }
            while (tempOffset > MINIMUM_SEARCH_OFFSET && IsWhitespace()) {
                base.Source.Seek(--tempOffset);
            }
            bool objectIDFound = false;
            while (tempOffset > MINIMUM_SEARCH_OFFSET && IsDigit()) {
                base.Source.Seek(--tempOffset);
                objectIDFound = true;
            }
            if (objectIDFound) {
                base.Source.Read();
                var objectId = ReadObjectNumber();
                if (lastObjOffset > 0) {
                    this.bfSearchCOSObjectKeyOffsets[new COSObjectKey(lastObjectId, lastGenID)] =
                        lastObjOffset;
                }
                lastObjectId = objectId;
                lastGenID = genID;
                lastObjOffset = tempOffset + 1;
                endOfObjFound = false;
            }
        }
        if (offset < 0 && EndsInTheMiddleOfEndobj(end)) {
            endOfObjFound = true;
        }
        if ((lastEOFMarker < long.MaxValue || endOfObjFound) && lastObjOffset > 0) {
            this.bfSearchCOSObjectKeyOffsets[new COSObjectKey(lastObjectId, lastGenID)] = lastObjOffset;
        }
        base.Source.Seek(originOffset);
    }

    // A file cut off after "endo" still has its last object.
    bool EndsInTheMiddleOfEndobj(long end) {
        var start = base.Source.Length - 4;
        if (start < MINIMUM_SEARCH_OFFSET || start >= end) {
            return false;
        }
        base.Source.Seek(start);
        return IsString("endo".ToCharArray());
    }

    protected internal virtual long BfSearchForXRef(long xrefOffset) {
        long newOffset = -1;
        var bfSearchXRefTablesOffsets = BfSearchForXRefTables();
        var bfSearchXRefStreamsOffsets = BfSearchForXRefStreams();
        var newOffsetTable = SearchNearestValue(bfSearchXRefTablesOffsets, xrefOffset);
        var newOffsetStream = SearchNearestValue(bfSearchXRefStreamsOffsets, xrefOffset);
        if (newOffsetTable > -1 && newOffsetStream > -1) {
            var differenceTable = xrefOffset - newOffsetTable;
            var differenceStream = xrefOffset - newOffsetStream;
            if (Math.Abs(differenceTable) > Math.Abs(differenceStream)) {
                newOffset = newOffsetStream;
                JavaCompat.CollectionRemove(bfSearchXRefStreamsOffsets, newOffsetStream);
            } else {
                newOffset = newOffsetTable;
                JavaCompat.CollectionRemove(bfSearchXRefTablesOffsets, newOffsetTable);
            }
        } else {
            if (newOffsetTable > -1) {
                newOffset = newOffsetTable;
                JavaCompat.CollectionRemove(bfSearchXRefTablesOffsets, newOffsetTable);
            } else {
                if (newOffsetStream > -1) {
                    newOffset = newOffsetStream;
                    JavaCompat.CollectionRemove(bfSearchXRefStreamsOffsets, newOffsetStream);
                }
            }
        }
        return newOffset;
    }

    long SearchNearestValue(IList<long> values, long offset) {
        long newValue = -1;
        long? currentDifference = null;
        int currentOffsetIndex = -1;
        var numberOfOffsets = values.Count;
        for (int i = 0; i < numberOfOffsets; i++) {
            var newDifference = offset - values[i];
            if (currentDifference == null || Math.Abs(currentDifference.Value) > Math.Abs(newDifference)) {
                currentDifference = newDifference;
                currentOffsetIndex = i;
            }
        }
        if (currentOffsetIndex > -1) {
            newValue = JavaCompat.UnboxObject<long>(values[currentOffsetIndex]);
        }
        return newValue;
    }

    protected internal virtual void BfSearchForObjStreams(
        XrefTrailerResolver trailerResolver,
        ISecurityHandler securityHandler
    ) {
        this.SecurityHandler = securityHandler;
        var originOffset = base.Source.Position;
        var bfSearchForObjStreamOffsets = BfSearchForObjStreamOffsets();
        var bfCOSObjectOffsets = BFCOSObjectOffsets;
        var entries = JavaCompat.MapEntrySet(bfSearchForObjStreamOffsets);
        JavaCompat.ForEach(
            JavaCompat.StreamFilter(
                JavaCompat.Stream(entries),
                (o) => JavaCompat.MapGetNullable(bfCOSObjectOffsets, o.Value) == null
            ),
            (o) =>
                LOG.LogWarning("Skipped incomplete object stream:{Value} at {Key}", o.Value, o.Key)
        );
        var objStreamOffsets = JavaCompat.ToListValues(
            JavaCompat.Map(
                JavaCompat.StreamFilter(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(entries),
                        (o) => JavaCompat.MapGetNullable(bfCOSObjectOffsets, o.Value) != null
                    ),
                    (o) => JavaCompat.Equals(
                        o.Key,
                        JavaCompat.MapGetNullable(bfCOSObjectOffsets, o.Value)
                    )
                ),
                (value0) => value0.Key
            )
        );
        foreach (var offset in objStreamOffsets) {
            base.Source.Seek(offset);
            var stmObjNumber = ReadObjectNumber();
            var stmGenNumber = ReadGenerationNumber();
            ReadExpectedString(OBJ_MARKER, true);
            COSStream stream = null;
            try {
                var dict = ParseCOSDictionary(false);
                stream = ParseCOSStream(dict);
                if (securityHandler != null) {
                    securityHandler.DecryptStream(stream, stmObjNumber, stmGenNumber);
                }
                var objStreamParser = new PDFObjectStreamParser(stream, base.Document);
                var objectNumbers = objStreamParser.ReadObjectNumbers();
                var xrefOffset = trailerResolver.XrefTable;
                foreach (var objNumber in JavaCompat.MapKeySet(objectNumbers)) {
                    var objKey = new COSObjectKey(objNumber, 0);
                    var existingOffset = JavaCompat.MapGetNullable(bfCOSObjectOffsets, objKey);
                    if (existingOffset != null && existingOffset.Value < 0) {
                        var objStmKey = new COSObjectKey(Math.Abs(existingOffset.Value), 0);
                        existingOffset = JavaCompat.MapGetNullable(bfCOSObjectOffsets, objStmKey);
                    }
                    if (existingOffset == null || offset > existingOffset.Value) {
                        bfCOSObjectOffsets[objKey] = -stmObjNumber;
                        xrefOffset[objKey] = -stmObjNumber;
                    }
                }
            } catch (IOException exception) {
                LOG.LogDebug(
                    exception,
                    "Skipped corrupt stream: ({StmObjNumber} 0 at offset {Offset}",
                    stmObjNumber,
                    offset
                );
            } finally {
                if (stream != null) {
                    stream.Dispose();
                }
            }
        }
        base.Source.Seek(originOffset);
    }

    bool BfSearchForTrailer(COSDictionary trailer) {
        var originOffset = base.Source.Position;
        base.Source.Seek(MINIMUM_SEARCH_OFFSET);
        var trailerOffset = FindString(TRAILER_MARKER);
        while (trailerOffset != -1) {
            try {
                bool rootFound = false;
                bool infoFound = false;
                SkipSpaces();
                var trailerDict = ParseCOSDictionary(true);
                var rootObj = trailerDict.GetCOSObject(COSName.Root);
                if (rootObj != null) {
                    var rootDict = rootObj.GetObject();
                    if (rootDict is COSDictionary && IsCatalog((COSDictionary)rootDict)) {
                        rootFound = true;
                    }
                }
                var infoObj = trailerDict.GetCOSObject(COSName.Info);
                if (infoObj != null) {
                    var infoDict = infoObj.GetObject();
                    if (infoDict is COSDictionary && IsInfo((COSDictionary)infoDict)) {
                        infoFound = true;
                    }
                }
                if (rootFound && infoFound) {
                    trailer.SetItem(COSName.Root, rootObj);
                    trailer.SetItem(COSName.Info, infoObj);
                    var encObj = trailerDict.GetCOSObject(COSName.Encrypt);
                    if (encObj != null && encObj.GetObject() is COSDictionary) {
                        trailer.SetItem(COSName.Encrypt, encObj);
                    }
                    var idObj = trailerDict.GetItem(COSName.Id);
                    if (idObj is COSArray) {
                        trailer.SetItem(COSName.Id, idObj);
                    }
                    return true;
                }
            } catch (IOException exception) {
                LOG.LogDebug(
                    exception,
                    "An exception occurred during brute force search for trailer - ignoring"
                );
            }
            trailerOffset = FindString(TRAILER_MARKER);
        }
        base.Source.Seek(originOffset);
        return false;
    }

    bool SearchForTrailerItems(COSDictionary trailer) {
        COSObject rootObject = null;
        COSObject infoObject = null;
        foreach (var entrySet in JavaCompat.MapEntrySet(BFCOSObjectOffsets)) {
            var currentKey = entrySet.Key;
            var cosObject = base.Document.GetObjectFromPool(currentKey);
            var baseObject = cosObject.GetObject();
            if (baseObject is not COSDictionary) {
                continue;
            }
            var dictionary = (COSDictionary)baseObject;
            if (IsCatalog(dictionary)) {
                rootObject = CompareCOSObjects(cosObject, (long?)entrySet.Value, rootObject);
            } else {
                if (IsInfo(dictionary)) {
                    infoObject = CompareCOSObjects(cosObject, (long?)entrySet.Value, infoObject);
                }
            }
        }
        if (rootObject != null) {
            trailer.SetItem(COSName.Root, rootObject);
        }
        if (infoObject != null) {
            trailer.SetItem(COSName.Info, infoObject);
        }
        return rootObject != null;
    }

    COSObject CompareCOSObjects(COSObject newObject, long? newOffset, COSObject currentObject) {
        if (currentObject != null && currentObject.Key != null) {
            var currentKey = currentObject.Key;
            var newKey = newObject.Key;
            if (currentKey.Number == newKey.Number) {
                return currentKey.Generation < newKey.Generation ? newObject : currentObject;
            }
            var currentOffset = JavaCompat.MapGetNullable(base.Document.XrefTable, currentKey);
            return currentOffset != null && newOffset.Value > currentOffset.Value
                ? newObject
                : currentObject;
        }
        return newObject;
    }

    long BfSearchForLastEOFMarker() {
        long lastEOFMarker = -1;
        var originOffset = base.Source.Position;
        base.Source.Seek(MINIMUM_SEARCH_OFFSET);
        var tempMarker = FindString(EOF_MARKER);
        while (tempMarker != -1) {
            try {
                SkipSpaces();
                if (!IsString(XREF_TABLE)) {
                    ReadObjectNumber();
                    ReadGenerationNumber();
                }
            } catch (IOException exception) {
                LOG.LogDebug(
                    exception,
                    "An exception occurred during brute force for last EOF - ignoring"
                );
                lastEOFMarker = tempMarker;
            }
            tempMarker = FindString(EOF_MARKER);
        }
        base.Source.Seek(originOffset);
        if (lastEOFMarker == -1) {
            lastEOFMarker = long.MaxValue;
        }
        return lastEOFMarker;
    }

    IDictionary<long, COSObjectKey> BfSearchForObjStreamOffsets() {
        var bfSearchObjStreamsOffsets = JavaCompat.NewJavaDictionary<long, COSObjectKey>();
        base.Source.Seek(MINIMUM_SEARCH_OFFSET);
        var @string = " obj".ToCharArray();
        var positionObjStream = FindString(OBJ_STREAM);
        while (positionObjStream != -1) {
            long newOffset = -1;
            bool objFound = false;
            for (int i = 1; i < 40 && !objFound; i++) {
                var currentOffset = positionObjStream - i * 10;
                if (currentOffset > 0) {
                    base.Source.Seek(currentOffset);
                    for (int j = 0; j < 10; j++) {
                        if (IsString(@string)) {
                            var tempOffset = currentOffset - 1;
                            base.Source.Seek(tempOffset);
                            var genID = base.Source.Peek();
                            if (BaseParser.IsDigit(genID)) {
                                tempOffset--;
                                base.Source.Seek(tempOffset);
                                if (IsSpace()) {
                                    int length = 0;
                                    base.Source.Seek(--tempOffset);
                                    while (tempOffset > MINIMUM_SEARCH_OFFSET && IsDigit()) {
                                        base.Source.Seek(--tempOffset);
                                        length++;
                                    }
                                    if (length > 0) {
                                        base.Source.Read();
                                        newOffset = base.Source.Position;
                                        var objNumber = ReadObjectNumber();
                                        var genNumber = ReadGenerationNumber();
                                        var streamObjectKey =
                                            new COSObjectKey(objNumber, genNumber);
                                        bfSearchObjStreamsOffsets[newOffset] = streamObjectKey;
                                    }
                                }
                            }
                            LOG.LogDebug(
                                "Dictionary start for object stream -> {NewOffset}",
                                newOffset
                            );
                            objFound = true;
                            break;
                        } else {
                            currentOffset++;
                            base.Source.Read();
                        }
                    }
                }
            }
            base.Source.Seek(positionObjStream + OBJ_STREAM.Length);
            positionObjStream = FindString(OBJ_STREAM);
        }
        return bfSearchObjStreamsOffsets;
    }

    IList<long> BfSearchForXRefTables() {
        IList<long> bfSearchXRefTablesOffsets = new List<long>();
        base.Source.Seek(MINIMUM_SEARCH_OFFSET);
        var newOffset = FindString(XREF_TABLE);
        while (newOffset != -1) {
            base.Source.Seek(newOffset - 1);
            if (IsWhitespace()) {
                bfSearchXRefTablesOffsets.Add(newOffset);
            }
            base.Source.Seek(newOffset + 4);
            newOffset = FindString(XREF_TABLE);
        }
        return bfSearchXRefTablesOffsets;
    }

    IList<long> BfSearchForXRefStreams() {
        IList<long> bfSearchXRefStreamsOffsets = new List<long>();
        base.Source.Seek(MINIMUM_SEARCH_OFFSET);
        string objString = " obj";
        var @string = objString.ToCharArray();
        var xrefOffset = FindString(XREF_STREAM);
        while (xrefOffset != -1) {
            long newOffset = -1;
            bool objFound = false;
            for (int i = 1; i < 40 && !objFound; i++) {
                var currentOffset = xrefOffset - i * 10;
                if (currentOffset > 0) {
                    base.Source.Seek(currentOffset);
                    for (int j = 0; j < 10; j++) {
                        if (IsString(@string)) {
                            var tempOffset = currentOffset - 1;
                            base.Source.Seek(tempOffset);
                            var genID = base.Source.Peek();
                            if (BaseParser.IsDigit(genID)) {
                                tempOffset--;
                                base.Source.Seek(tempOffset);
                                if (IsSpace()) {
                                    int length = 0;
                                    base.Source.Seek(--tempOffset);
                                    while (tempOffset > MINIMUM_SEARCH_OFFSET && IsDigit()) {
                                        base.Source.Seek(--tempOffset);
                                        length++;
                                    }
                                    if (length > 0) {
                                        base.Source.Read();
                                        newOffset = base.Source.Position;
                                    }
                                }
                            }
                            LOG.LogDebug(
                                "Fixed reference for xref stream {XrefOffset} -> {NewOffset}",
                                xrefOffset,
                                newOffset
                            );
                            objFound = true;
                            break;
                        } else {
                            currentOffset++;
                            base.Source.Read();
                        }
                    }
                }
            }
            if (newOffset > -1) {
                bfSearchXRefStreamsOffsets.Add(newOffset);
            }
            base.Source.Seek(xrefOffset + 5);
            xrefOffset = FindString(XREF_STREAM);
        }
        return bfSearchXRefStreamsOffsets;
    }

    bool IsInfo(COSDictionary dictionary) {
        if (dictionary.ContainsKey(COSName.Parent)
            || dictionary.ContainsKey(COSName.A)
            || dictionary.ContainsKey(COSName.Dest)
        ) {
            return false;
        }
        return dictionary.ContainsKey(COSName.ModDate)
            || dictionary.ContainsKey(COSName.Title)
            || dictionary.ContainsKey(COSName.Author)
            || dictionary.ContainsKey(COSName.Subject)
            || dictionary.ContainsKey(COSName.Keywords)
            || dictionary.ContainsKey(COSName.Creator)
            || dictionary.ContainsKey(COSName.Producer)
            || dictionary.ContainsKey(COSName.CreationDate);
    }

    bool IsCatalog(COSDictionary dictionary) {
        return COSName.Catalog.Equals(dictionary.GetCOSName(COSName.Type))
            || dictionary.ContainsKey(COSName.Fdf);
    }

    /// <summary>
    /// Finds the text after the current position, and moves to its end. Without it, moves to the
    /// end of the file and returns -1, or where the text started if the file ends in the middle of it.
    /// </summary>
    internal long FindString(char[] @string) {
        var first = (byte)@string[0];
        long start = base.Source.Position;
        int counter = 0;
        while (true) {
            var length = base.Source.Read(this.searchBuffer, 0, this.searchBuffer.Length);
            if (length <= 0) {
                return counter > 0 ? start - counter : -1L;
            }
            int i = 0;
            while (i < length) {
                if (counter == 0) {
                    var skipped = this.searchBuffer.AsSpan(i, length - i).IndexOf(first);
                    if (skipped < 0) {
                        break;
                    }
                    i += skipped + 1;
                    counter = 1;
                } else if (this.searchBuffer[i] == @string[counter]) {
                    i++;
                    counter++;
                } else {
                    // This byte can be the first one of the text.
                    counter = 0;
                    continue;
                }
                if (counter == @string.Length) {
                    base.Source.Seek(start + i);
                    return start + i - counter;
                }
            }
            start += length;
        }
    }

    protected internal virtual COSDictionary RebuildTrailer(
        XrefTrailerResolver trailerResolver,
        ISecurityHandler securityHandler
    ) {
        this.SecurityHandler = securityHandler;
        trailerResolver.Reset();
        trailerResolver.NextXrefObj(0, XrefTrailerResolver.XRefType.Table);
        JavaCompat.ForEach(BFCOSObjectOffsets, trailerResolver.SetXRef);
        trailerResolver.SetStartxref(0);
        base.Document.XrefTable.Clear();
        base.Document.AddXRefTable(trailerResolver.XrefTable);
        var maxValue = JavaCompat
            .ReduceOptional(
                JavaCompat.Map(
                    JavaCompat.Stream(JavaCompat.MapKeySet(base.Document.XrefTable)),
                    (value0) => value0.Number
                ),
                Math.Max
            )
            .OrElse(0L);
        base.Document.HighestXRefObjectNumber = maxValue;
        var trailer = trailerResolver.Trailer;
        base.Document.Trailer = trailer;
        bool searchForObjStreamsDone = false;
        if (!BfSearchForTrailer(trailer) && !SearchForTrailerItems(trailer)) {
            BfSearchForObjStreams(trailerResolver, securityHandler);
            searchForObjStreamsDone = true;
            SearchForTrailerItems(trailer);
        }
        PrepareDecryption();
        if (!searchForObjStreamsDone) {
            BfSearchForObjStreams(trailerResolver, securityHandler);
        }
        return trailer;
    }
}
