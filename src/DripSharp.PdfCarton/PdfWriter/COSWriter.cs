// Mechanically translated from: org/apache/pdfbox/pdfwriter/COSWriter.java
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
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdfParser.XRef;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdfWriter;

public class COSWriter : ICOSVisitor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSWriter));

    public static readonly byte[] DictOpen =
        JavaCompat.StringGetBytes("<<", JavaStandardCharsets.USASCII);

    public static readonly byte[] DictClose =
        JavaCompat.StringGetBytes(">>", JavaStandardCharsets.USASCII);

    public static readonly byte[] Space = new byte[] { unchecked((byte)' ') };

    public static readonly byte[] Comment = new byte[] { unchecked((byte)'%') };

    public static readonly byte[] Version =
        JavaCompat.StringGetBytes("PDF-1.4", JavaStandardCharsets.USASCII);

    public static readonly byte[] Garbage = new byte[] {
        (byte)0xF6,
        (byte)0xE4,
        (byte)0xFC,
        (byte)0xDF,
    };

    public static readonly byte[] Eof =
        JavaCompat.StringGetBytes("%%EOF", JavaStandardCharsets.USASCII);

    public static readonly byte[] Reference =
        JavaCompat.StringGetBytes("R", JavaStandardCharsets.USASCII);

    public static readonly byte[] Xref =
        JavaCompat.StringGetBytes("xref", JavaStandardCharsets.USASCII);

    public static readonly byte[] XrefFree =
        JavaCompat.StringGetBytes("f", JavaStandardCharsets.USASCII);

    public static readonly byte[] XrefUsed =
        JavaCompat.StringGetBytes("n", JavaStandardCharsets.USASCII);

    public static readonly byte[] Trailer =
        JavaCompat.StringGetBytes("trailer", JavaStandardCharsets.USASCII);

    public static readonly byte[] StartxrefKeyword =
        JavaCompat.StringGetBytes("startxref", JavaStandardCharsets.USASCII);

    public static readonly byte[] Obj =
        JavaCompat.StringGetBytes("obj", JavaStandardCharsets.USASCII);

    public static readonly byte[] Endobj =
        JavaCompat.StringGetBytes("endobj", JavaStandardCharsets.USASCII);

    public static readonly byte[] ArrayOpen =
        JavaCompat.StringGetBytes("[", JavaStandardCharsets.USASCII);

    public static readonly byte[] ArrayClose =
        JavaCompat.StringGetBytes("]", JavaStandardCharsets.USASCII);

    public static readonly byte[] Stream =
        JavaCompat.StringGetBytes("stream", JavaStandardCharsets.USASCII);

    public static readonly byte[] Endstream =
        JavaCompat.StringGetBytes("endstream", JavaStandardCharsets.USASCII);

    /// <summary>
    /// Free entries that are always written, and how many more for each object. An object can
    /// have any number up to ten digits, so the numbers without one can be billions. Writing
    /// a file that was read leaves the numbers it had free, which is about one for each object.
    /// </summary>
    const int MinFreeEntryLimit = 10_000;

    const int FreeEntriesPerObject = 4;

    static readonly JavaDecimalFormat formatXrefOffset = new JavaDecimalFormat(
        "0000000000",
        JavaCompat.DecimalFormatSymbols(CultureInfo.InvariantCulture)
    );

    static readonly JavaDecimalFormat formatXrefGeneration = new JavaDecimalFormat(
        "00000",
        JavaCompat.DecimalFormatSymbols(CultureInfo.InvariantCulture)
    );

    Stream output = null;

    COSStandardOutputStream standardOutput = null;

    long startxref = 0;

    long number = 0;

    readonly IDictionary<COSBase, COSObjectKey> objectKeys = new JavaHashtable<COSBase, COSObjectKey>();

    readonly IDictionary<COSObjectKey, COSBase> keyObject =
        JavaCompat.NewJavaDictionary<COSObjectKey, COSBase>();

    readonly IList<IXReferenceEntry> xRefEntries = new List<IXReferenceEntry>();

    // The elements of objectsToWrite, to find one quickly.
    readonly HashSet<COSBase> queuedObjects = new HashSet<COSBase>();

    readonly JavaDeque<COSBase> objectsToWrite = new JavaDeque<COSBase>();

    readonly ISet<COSBase> writtenObjects = new HashSet<COSBase>();

    readonly ISet<COSBase> actualsAdded = new HashSet<COSBase>();

    COSObjectKey currentObjectKey = null;

    PDDocument pdDocument = null;

    FDFDocument fdfDocument = null;

    bool willEncrypt = false;

    bool incrementalUpdate = false;

    bool reachedSignature = false;

    long signatureOffset = default;

    long signatureLength = default;

    long byteRangeOffset = default;

    long byteRangeLength = default;

    IRandomAccessRead incrementalInput = null;

    Stream incrementalOutput = null;

    ISignatureInterface signatureInterface = null;

    byte[] incrementPart = null;

    COSArray byteRangeArray = null;

    readonly CompressParameters compressParameters = null;

    bool blockAddingObject = false;

    public COSWriter(Stream outputStream) : this(outputStream, (CompressParameters)null) { }

    public COSWriter(Stream outputStream, CompressParameters compressParameters) {
        Output = outputStream;
        StandardOutput = new COSStandardOutputStream(this.output);
        this.compressParameters = compressParameters;
    }

    public COSWriter(Stream outputStream, IRandomAccessRead inputData) {
        Output = new JavaByteArrayOutputStream();
        StandardOutput = new COSStandardOutputStream(this.output, inputData.Length);
        this.compressParameters = CompressParameters.NoCompression;
        this.incrementalInput = inputData;
        this.incrementalOutput = outputStream;
        this.incrementalUpdate = true;
    }

    public COSWriter(
        Stream outputStream,
        IRandomAccessRead inputData,
        ISet<COSDictionary> objectsToWrite
    )
        : this(outputStream, inputData) {
        foreach (var @object in objectsToWrite) {
            QueueObject(@object);
        }
    }

    public virtual bool IsCompress =>
        this.compressParameters != null && this.compressParameters.IsCompress;

    void PrepareIncrement() {
        var cosDoc = this.pdDocument.Document;
        var keySet = JavaCompat.MapKeySet(cosDoc.XrefTable);
        foreach (var cosObjectKey in keySet) {
            if (cosObjectKey != null) {
                var @object = cosDoc.GetObjectFromPool(cosObjectKey).GetObject();
                if (@object != null && @object is not COSNumber) {
                    this.objectKeys[@object] = cosObjectKey;
                    this.keyObject[cosObjectKey] = @object;
                }
            }
        }
    }

    protected internal virtual void AddXRefEntry(IXReferenceEntry entry) {
        XRefEntries.Add(entry);
    }

    protected internal virtual Stream Output {
        get => this.output;
        private set => this.output = value;
    }

    protected internal virtual COSStandardOutputStream StandardOutput {
        get => this.standardOutput;
        private set => this.standardOutput = value;
    }

    protected internal virtual long Startxref {
        get => this.startxref;
        set => this.startxref = value;
    }

    protected internal virtual IList<IXReferenceEntry> XRefEntries => this.xRefEntries;

    protected internal virtual void DoWriteBody(COSDocument doc) {
        var trailer = doc.Trailer;
        var root = trailer.GetItem(COSName.Root);
        var info = trailer.GetItem(COSName.Info);
        var encrypt = trailer.GetItem(COSName.Encrypt);
        if (root != null) {
            AddObjectToWrite(root);
        }
        if (info != null) {
            AddObjectToWrite(info);
        }
        DoWriteObjects();
        this.willEncrypt = false;
        if (encrypt != null) {
            AddObjectToWrite(encrypt);
        }
        DoWriteObjects();
    }

    void DoWriteBodyCompressed(COSDocument document) {
        var trailer = document.Trailer;
        var encrypt = trailer.GetCOSDictionary(COSName.Encrypt);
        this.blockAddingObject = true;
        this.willEncrypt = encrypt != null;
        if (trailer.ContainsKey(COSName.Root)) {
            var compressionPool =
                new COSWriterCompressionPool(this.pdDocument, this.compressParameters);
            foreach (var key in compressionPool.ObjectStreamObjects) {
                var object2 = compressionPool.GetObject(key);
                this.writtenObjects.Add(object2);
                this.objectKeys[object2] = key;
                this.keyObject[key] = object2;
            }
            foreach (var key in compressionPool.TopLevelObjects) {
                var object2 = compressionPool.GetObject(key);
                this.writtenObjects.Add(object2);
                this.objectKeys[object2] = key;
                this.keyObject[key] = object2;
            }
            this.number = compressionPool.HighestXRefObjectNumber;
            foreach (var key in compressionPool.TopLevelObjects) {
                this.currentObjectKey = key;
                DoWriteObject(key, JavaCompat.MapGet(this.keyObject, key));
            }
            foreach (var finalizedObjectStream in compressionPool.CreateObjectStreams()) {
                var stream = finalizedObjectStream.WriteObjectsToStream(document.CreateCOSStream());
                var objectStreamKey = new COSObjectKey(++this.number, 0);
                var objectStream = new COSObject(stream, objectStreamKey);
                int i = 0;
                foreach (var key in finalizedObjectStream.PreparedKeys) {
                    var object2 = compressionPool.GetObject(key);
                    AddXRefEntry(new ObjectStreamXReference(i, key, object2, objectStreamKey));
                    i++;
                }
                this.currentObjectKey = objectStreamKey;
                DoWriteObject(objectStreamKey, objectStream);
            }
            this.willEncrypt = false;
            if (encrypt != null) {
                var encryptKey = new COSObjectKey(++this.number, 0);
                this.currentObjectKey = encryptKey;
                this.writtenObjects.Add(encrypt);
                this.keyObject[encryptKey] = encrypt;
                this.objectKeys[encrypt] = encryptKey;
                DoWriteObject(encryptKey, encrypt);
            }
            this.blockAddingObject = false;
        }
    }

    void DoWriteObjects() {
        while (this.objectsToWrite.Count > 0) {
            var next = this.objectsToWrite.Pop();
            this.queuedObjects.Remove(next);
            DoWriteObject(next);
        }
    }

    void QueueObject(COSBase @object) {
        this.objectsToWrite.Add(@object);
        this.queuedObjects.Add(@object);
    }

    void AddObjectToWrite(COSBase @object) {
        if (this.blockAddingObject) {
            return;
        }
        var actual = @object;
        if (actual is COSObject) {
            actual = ((COSObject)actual).GetObject();
            // An increment leaves it in the file, as it is.
            if (actual == null && !this.incrementalUpdate) {
                ((COSObject)@object).CheckNotOverLimit();
            }
        }
        if (this.writtenObjects.Contains(@object)
            || this.actualsAdded.Contains(actual)
            || this.queuedObjects.Contains(@object)
        ) {
            return;
        }
        COSBase cosBase = null;
        COSObjectKey cosObjectKey = null;
        if (actual != null) {
            cosObjectKey = JavaCompat.MapGet(this.objectKeys, actual);
            if (cosObjectKey != null) {
                cosBase = JavaCompat.MapGet(this.keyObject, cosObjectKey);
                if (!IsNeedToBeUpdated(@object) && !IsNeedToBeUpdated(cosBase)) {
                    return;
                }
            }
        }
        QueueObject(@object);
        if (actual != null) {
            this.actualsAdded.Add(actual);
        }
    }

    public virtual void DoWriteObject(COSObjectKey key, COSBase obj) {
        if (obj == null || (obj is COSObject && ((COSObject)obj).GetObject() == null)) {
            return;
        }
        if (key.Number >= BaseParser.OBJECT_NUMBER_THRESHOLD) {
            throw new IOException(
                $"Object number {key.Number} has more than 10 digits: the document has no numbers left for new objects"
            );
        }
        AddXRefEntry(new NormalXReference(StandardOutput.Pos, key, obj));
        StandardOutput.Write(
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(key.Number),
                JavaStandardCharsets.ISO88591
            )
        );
        StandardOutput.Write(Space);
        StandardOutput.Write(
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(key.Generation),
                JavaStandardCharsets.ISO88591
            )
        );
        StandardOutput.Write(Space);
        StandardOutput.Write(Obj);
        StandardOutput.WriteEOL();
        obj.Accept(this);
        StandardOutput.WriteEOL();
        StandardOutput.Write(Endobj);
        StandardOutput.WriteEOL();
    }

    bool IsNeedToBeUpdated(COSBase @base) {
        if (@base is ICOSUpdateInfo) {
            return ((ICOSUpdateInfo)@base).IsNeedToBeUpdated;
        }
        return false;
    }

    public virtual void DoWriteObject(COSBase obj) {
        this.writtenObjects.Add(obj);
        this.currentObjectKey = GetObjectKey(obj);
        DoWriteObject(this.currentObjectKey, obj);
    }

    protected internal virtual void DoWriteHeader(COSDocument doc) {
        if (IsCompress) {
            this.pdDocument.Version =
                Math.Max(this.pdDocument.Version, COSWriterCompressionPool.MinimumSupportedVersion);
            doc.Version = Math.Max(doc.Version, COSWriterCompressionPool.MinimumSupportedVersion);
        }
        string headerString;
        if (this.fdfDocument != null) {
            headerString = $"%FDF-{JavaCompat.StringValueOf(doc.Version)}";
        } else {
            headerString = $"%PDF-{JavaCompat.StringValueOf(doc.Version)}";
        }
        StandardOutput.Write(
            JavaCompat.StringGetBytes(headerString, JavaStandardCharsets.ISO88591)
        );
        StandardOutput.WriteEOL();
        StandardOutput.Write(Comment);
        StandardOutput.Write(Garbage);
        StandardOutput.WriteEOL();
    }

    protected internal virtual void DoWriteTrailer(COSDocument doc) {
        StandardOutput.Write(Trailer);
        StandardOutput.WriteEOL();
        var trailer = doc.Trailer;
        if (!this.incrementalUpdate) {
            JavaCompat.SortList(XRefEntries);
            var lastEntry = XRefEntries[XRefEntries.Count - 1];
            trailer.SetLong(COSName.Size, lastEntry.ReferencedKey.Number + 1);
            trailer.RemoveItem(COSName.Prev);
        }
        if (!doc.IsXRefStream) {
            trailer.SetLong(COSName.Size, this.number + 1);
            trailer.RemoveItem(COSName.XrefStm);
        }
        trailer.RemoveItem(COSName.DocChecksum);
        var idArray = trailer.GetCOSArray(COSName.Id);
        if (idArray != null) {
            idArray.IsDirect = true;
        }
        trailer.Accept(this);
    }

    void DoWriteXRefInc(COSDocument doc) {
        if (!doc.IsXRefStream || (doc.HasHybridXRef && this.incrementalUpdate)) {
            var trailer = doc.Trailer;
            trailer.SetLong(COSName.Prev, doc.StartXref);
            DoWriteXRefTable();
            DoWriteTrailer(doc);
        } else {
            var pdfxRefStream = new PDFXRefStream(doc);
            JavaCompat.ForEach(XRefEntries, pdfxRefStream.AddEntry);
            var trailer = doc.Trailer;
            if (this.incrementalUpdate) {
                trailer.SetLong(COSName.Prev, doc.StartXref);
            } else {
                trailer.RemoveItem(COSName.Prev);
            }
            pdfxRefStream.AddTrailerInfo(trailer);
            var xrefStreamKey = new COSObjectKey(++this.number, 0);
            var xrefStreamOffset = StandardOutput.Pos;
            Startxref = xrefStreamOffset;
            pdfxRefStream.AddEntry(
                new NormalXReference(xrefStreamOffset, xrefStreamKey, (COSBase)null)
            );
            pdfxRefStream.SetSize(this.number + 1);
            var xrefStream = pdfxRefStream.GetStream();
            DoWriteObject(xrefStreamKey, xrefStream);
        }
    }

    void DoWriteXRefTable() {
        if (!this.incrementalUpdate) {
            FillGapsWithFreeEntries();
        } else {
            AddXRefEntry(FreeXReference.NullEntry);
        }
        var tmpXRefEntries = JavaCompat.ToListValues(
            JavaCompat.StreamSorted(
                JavaCompat.StreamFilter(
                    JavaCompat.Stream(XRefEntries),
                    (e) => e is NormalXReference || e is FreeXReference
                )
            )
        );
        Startxref = StandardOutput.Pos;
        StandardOutput.Write(Xref);
        StandardOutput.WriteEOL();
        var xRefRanges = GetXRefRanges(tmpXRefEntries);
        var xRefLength = xRefRanges.Length;
        int x = 0;
        int j = 0;
        if ((xRefLength % 2) == 0) {
            while (x < xRefLength) {
                var xRefRangeX1 = JavaCompat.UnboxObject<long>(xRefRanges[x + 1]);
                WriteXrefRange(xRefRanges[x], xRefRangeX1);
                for (int i = 0; i < xRefRangeX1; ++i) {
                    WriteXrefEntry(tmpXRefEntries[j++]);
                }
                x += 2;
            }
        }
    }

    void FillGapsWithFreeEntries() {
        var normalXReferences = JavaCompat.ToListValues(
            JavaCompat.StreamSorted(
                JavaCompat.Map(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(XRefEntries),
                        (value0) => typeof(NormalXReference).IsInstanceOfType(value0)
                    ),
                    (value0) =>
                        JavaCompat.ClassCast<NormalXReference>(typeof(NormalXReference), value0)
                )
            )
        );
        long last = 0;
        IList<long> freeNumbers = new List<long>();
        var maxFreeNumbers =
            Math.Max(MinFreeEntryLimit, (long)FreeEntriesPerObject * normalXReferences.Count);
        foreach (var entry in normalXReferences) {
            var nr = entry.ReferencedKey.Number;
            if (nr - last > maxFreeNumbers - freeNumbers.Count) {
                // The table gets a section for each range of numbers in use instead.
                AddXRefEntry(FreeXReference.NullEntry);
                return;
            }
            if (nr != last) {
                for (long i = last; i < nr; i++) {
                    freeNumbers.Add(i);
                }
            }
            last = nr + 1;
        }
        var numberOfFreeNumbers = freeNumbers.Count;
        if (numberOfFreeNumbers == 0) {
            AddXRefEntry(FreeXReference.NullEntry);
            return;
        }
        for (int i = 0; i < numberOfFreeNumbers - 1; i++) {
            AddXRefEntry(
                new FreeXReference(new COSObjectKey(freeNumbers[i], 65535), freeNumbers[i + 1])
            );
        }
        AddXRefEntry(
            new FreeXReference(new COSObjectKey(freeNumbers[numberOfFreeNumbers - 1], 65535), 0)
        );
        var firstObjectNumber = JavaCompat.UnboxObject<long>(freeNumbers[0]);
        if (firstObjectNumber > 0) {
            AddXRefEntry(new FreeXReference(new COSObjectKey(0, 65535), firstObjectNumber));
        }
    }

    void DoWriteIncrement() {
        using (var input = new RandomAccessInputStream(this.incrementalInput)) {
            IOUtils.Copy(input, this.incrementalOutput);
            JavaCompat.OutputStreamWrite(
                this.incrementalOutput,
                ((JavaByteArrayOutputStream)this.output).ToArray()
            );
        }
    }

    void DoWriteSignature() {
        var inLength = this.incrementalInput.Length;
        var beforeLength = this.signatureOffset;
        var afterOffset = this.signatureOffset + this.signatureLength;
        var afterLength = StandardOutput.Pos
            - (inLength + this.signatureLength)
            - (this.signatureOffset - inLength);
        var byteRange = $"0 {beforeLength} {afterOffset} {afterLength}]";
        this.byteRangeArray.Set(0, COSInteger.Zero);
        this.byteRangeArray.Set(1, COSInteger.Get(beforeLength));
        this.byteRangeArray.Set(2, COSInteger.Get(afterOffset));
        this.byteRangeArray.Set(3, COSInteger.Get(afterLength));
        if (byteRange.Length > this.byteRangeLength) {
            throw new IOException(
                $"Can't write new byteRange '{byteRange}' not enough space: byteRange.length(): {byteRange.Length}, byteRangeLength: {this.byteRangeLength}, byteRangeOffset: {this.byteRangeOffset}, inLength: {inLength}"
            );
        }
        var byteOut = (JavaByteArrayOutputStream)this.output;
        byteOut.Flush();
        this.incrementPart = byteOut.ToArray();
        var byteRangeBytes = JavaCompat.StringGetBytes(byteRange, JavaStandardCharsets.ISO88591);
        for (int i = 0; i < this.byteRangeLength; i++) {
            if (i >= byteRangeBytes.Length) {
                this.incrementPart[(int)(this.byteRangeOffset + i - inLength)] = (byte)32;
            } else {
                this.incrementPart[(int)(this.byteRangeOffset + i - inLength)] = byteRangeBytes[i];
            }
        }
        if (this.signatureInterface != null) {
            var dataToSign = GetDataToSign();
            var signatureBytes = this.signatureInterface.Sign(dataToSign);
            WriteExternalSignature(signatureBytes);
        }
    }

    public virtual Stream GetDataToSign() {
        if (this.incrementPart == null || this.incrementalInput == null) {
            throw new InvalidOperationException("PDF not prepared for signing");
        }
        var incPartSigOffset = (int)(this.signatureOffset - this.incrementalInput.Length);
        var afterSigOffset = incPartSigOffset + (int)this.signatureLength;
        var range = new int[] {
            0,
            incPartSigOffset,
            afterSigOffset,
            this.incrementPart.Length - afterSigOffset,
        };
        return new JavaSequenceInputStream(
            new RandomAccessInputStream(this.incrementalInput),
            new COSFilterInputStream(this.incrementPart, range)
        );
    }

    public virtual void WriteExternalSignature(byte[] cmsSignature) {
        if (this.incrementPart == null || this.incrementalInput == null) {
            throw new InvalidOperationException("PDF not prepared for setting signature");
        }
        var signatureBytes = Hex.GetBytes(cmsSignature);
        if (signatureBytes.Length > this.signatureLength - 2) {
            throw new IOException(
                "Can't write signature, not enough space; adjust it with SignatureOptions.setPreferredSignatureSize"
            );
        }
        var incPartSigOffset = (int)(this.signatureOffset - this.incrementalInput.Length);
        JavaCompat.ArrayCopy(
            signatureBytes,
            0,
            this.incrementPart,
            incPartSigOffset + 1,
            signatureBytes.Length
        );
        IOUtils.Copy(new RandomAccessInputStream(this.incrementalInput), this.incrementalOutput);
        this.incrementalOutput.Write(this.incrementPart, 0, this.incrementPart.Length);
        this.incrementPart = null;
    }

    void WriteXrefRange(long x, long y) {
        StandardOutput.Write(
            JavaCompat.StringGetBytes(JavaCompat.StringValueOf(x), JavaStandardCharsets.ISO88591)
        );
        StandardOutput.Write(Space);
        StandardOutput.Write(
            JavaCompat.StringGetBytes(JavaCompat.StringValueOf(y), JavaStandardCharsets.ISO88591)
        );
        StandardOutput.WriteEOL();
    }

    void WriteXrefEntry(IXReferenceEntry entry) {
        var offset = formatXrefOffset.Format(entry.SecondColumnValue);
        var generation = formatXrefGeneration.Format(entry.ThirdColumnValue);
        StandardOutput.Write(JavaCompat.StringGetBytes(offset, JavaStandardCharsets.ISO88591));
        StandardOutput.Write(Space);
        StandardOutput.Write(JavaCompat.StringGetBytes(generation, JavaStandardCharsets.ISO88591));
        StandardOutput.Write(Space);
        StandardOutput.Write(entry is FreeXReference ? XrefFree : XrefUsed);
        StandardOutput.WriteCRLF();
    }

    protected internal virtual long[] GetXRefRanges(IList<IXReferenceEntry> xRefEntriesList) {
        long last = -2;
        long count = 1;
        IList<long> list = new List<long>();
        foreach (var entry in xRefEntriesList) {
            var nr = entry.ReferencedKey.Number;
            if (nr == last + 1) {
                ++count;
                last = nr;
            } else {
                if (last == -2) {
                    last = nr;
                } else {
                    list.Add(last - count + 1);
                    list.Add(count);
                    last = nr;
                    count = 1;
                }
            }
        }
        if (xRefEntriesList.Count > 0) {
            list.Add(last - count + 1);
            list.Add(count);
        }
        return JavaCompat.CollectionToArray(list, new long[list.Count]);
    }

    COSObjectKey GetObjectKey(COSBase obj) {
        var key = obj.Key;
        COSBase actual;
        if (obj is COSObject) {
            actual = ((COSObject)obj).GetObject();
            if (actual == null) {
                if (key == null) {
                    key = new COSObjectKey(++this.number, 0);
                }
                this.objectKeys[obj] = key;
                return key;
            }
        } else {
            actual = obj;
        }
        var actualKey = JavaCompat.ComputeIfAbsent(
            this.objectKeys,
            actual,
            (k) => new COSObjectKey(++this.number, 0)
        );
        if (key == null || (actualKey != null && !key.Equals(actualKey))) {
            key = actualKey;
            actual.Key = actualKey;
            if (obj is COSObject) {
                obj.Key = key;
                this.objectKeys[obj] = key;
            }
        }
        return key;
    }

    public virtual void VisitFromArray(COSArray array) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        int count = 0;
        StandardOutput.Write(ArrayOpen);
        for (IJavaIterator<COSBase> i = array.Iterator(); i.HasNext; ) {
            var current = i.Next();
            if (current is COSDictionary) {
                WriteDictionary((COSDictionary)current);
            } else {
                if (current is COSArray) {
                    WriteArray((COSArray)current);
                } else {
                    if (current is COSObject) {
                        AddObjectToWrite(current);
                        WriteReference(current);
                    } else {
                        if (current == null) {
                            COSNull.Null.Accept(this);
                        } else {
                            current.Accept(this);
                        }
                    }
                }
            }
            count++;
            if (i.HasNext) {
                if ((count % 10) == 0) {
                    StandardOutput.WriteEOL();
                } else {
                    StandardOutput.Write(Space);
                }
            }
        }
        StandardOutput.Write(ArrayClose);
        StandardOutput.WriteEOL();
    }

    void WriteArray(COSArray array) {
        if (array.IsDirect) {
            VisitFromArray(array);
        } else {
            AddObjectToWrite(array);
            WriteReference(array);
        }
    }

    void WriteDictionary(COSDictionary dictionary) {
        if (dictionary.IsDirect) {
            VisitFromDictionary(dictionary);
        } else {
            AddObjectToWrite(dictionary);
            WriteReference(dictionary);
        }
    }

    public virtual void VisitFromBoolean(COSBoolean obj) {
        obj.WritePDF(StandardOutput);
    }

    public virtual void VisitFromDictionary(COSDictionary obj) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        DetectPossibleSignature(obj);
        StandardOutput.Write(DictOpen);
        StandardOutput.WriteEOL();
        foreach (var entry in obj.Items) {
            var value = entry.Value;
            if (value != null) {
                entry.Key.Accept(this);
                StandardOutput.Write(Space);
                if (value is COSDictionary) {
                    var dict = (COSDictionary)value;
                    if (!this.incrementalUpdate) {
                        var item = dict.GetItem(COSName.Xobject);
                        if (item != null && !COSName.Xobject.Equals(entry.Key)) {
                            item.IsDirect = true;
                        }
                        item = dict.GetItem(COSName.Resources);
                        if (item != null && !COSName.Resources.Equals(entry.Key)) {
                            item.IsDirect = true;
                        }
                    }
                    WriteDictionary(dict);
                } else {
                    if (value is COSObject) {
                        AddObjectToWrite(value);
                        WriteReference(value);
                    } else {
                        if (this.reachedSignature && COSName.Contents.Equals(entry.Key)) {
                            this.signatureOffset = StandardOutput.Pos;
                            value.Accept(this);
                            this.signatureLength = StandardOutput.Pos - this.signatureOffset;
                        } else {
                            if (this.reachedSignature && COSName.Byterange.Equals(entry.Key)) {
                                this.byteRangeArray = (COSArray)entry.Value;
                                this.byteRangeOffset = StandardOutput.Pos + 1;
                                value.Accept(this);
                                this.byteRangeLength = StandardOutput.Pos - 1 - this.byteRangeOffset;
                                this.reachedSignature = false;
                            } else {
                                if (value is COSArray) {
                                    WriteArray((COSArray)value);
                                } else {
                                    value.Accept(this);
                                }
                            }
                        }
                    }
                }
                StandardOutput.WriteEOL();
            } else { }
        }
        StandardOutput.Write(DictClose);
        StandardOutput.WriteEOL();
    }

    void DetectPossibleSignature(COSDictionary obj) {
        if (!this.reachedSignature && this.incrementalUpdate) {
            var itemType = obj.GetItem(COSName.Type);
            if (COSName.Sig.Equals(itemType) || COSName.DocTimeStamp.Equals(itemType)) {
                var byteRange = obj.GetCOSArray(COSName.Byterange);
                if (byteRange != null && byteRange.Count == 4) {
                    var base2 = byteRange.Get(2);
                    if (base2 is COSInteger) {
                        var br2 = ((COSInteger)base2).LongValue;
                        if (br2 > this.incrementalInput.Length) {
                            if (LOG.IsEnabled(LogLevel.Debug)) {
                                LOG.LogDebug(
                                    "reachedSignature at offset {Pos}, byteRange: {ByteRange}, input length: {IncrementalInputLength}",
                                    StandardOutput.Pos,
                                    byteRange,
                                    this.incrementalInput.Length
                                );
                            }
                            this.reachedSignature = true;
                        }
                    }
                }
            }
        }
    }

    public virtual void VisitFromDocument(COSDocument doc) {
        if (!this.incrementalUpdate) {
            DoWriteHeader(doc);
        } else {
            StandardOutput.WriteCRLF();
        }
        if (IsCompress) {
            DoWriteBodyCompressed(doc);
        } else {
            DoWriteBody(doc);
        }
        if (this.incrementalUpdate || doc.IsXRefStream) {
            DoWriteXRefInc(doc);
        } else {
            DoWriteXRefTable();
            DoWriteTrailer(doc);
        }
        StandardOutput.Write(StartxrefKeyword);
        StandardOutput.WriteEOL();
        StandardOutput.Write(
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(Startxref),
                JavaStandardCharsets.ISO88591
            )
        );
        StandardOutput.WriteEOL();
        StandardOutput.Write(Eof);
        StandardOutput.WriteEOL();
        if (this.incrementalUpdate) {
            if (this.signatureOffset == 0 || this.byteRangeOffset == 0) {
                DoWriteIncrement();
            } else {
                DoWriteSignature();
            }
        }
    }

    public virtual void VisitFromFloat(COSFloat obj) {
        obj.WritePDF(StandardOutput);
    }

    public virtual void VisitFromInt(COSInteger obj) {
        obj.WritePDF(StandardOutput);
    }

    public virtual void VisitFromName(COSName obj) {
        obj.WritePDF(StandardOutput);
    }

    public virtual void VisitFromNull(COSNull obj) {
        obj.WritePDF(StandardOutput);
    }

    public virtual void WriteReference(COSBase obj) {
        var key = GetObjectKey(obj);
        StandardOutput.Write(
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(key.Number),
                JavaStandardCharsets.ISO88591
            )
        );
        StandardOutput.Write(Space);
        StandardOutput.Write(
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(key.Generation),
                JavaStandardCharsets.ISO88591
            )
        );
        StandardOutput.Write(Space);
        StandardOutput.Write(Reference);
    }

    public virtual void VisitFromStream(COSStream obj) {
        obj.CheckCanBeCopied();
        if (!this.willEncrypt || !obj.HasData) {
            WriteStream(obj);
            return;
        }
        // Java encrypts the document itself. Saving it again would encrypt it twice, and RC4
        // with the same key twice gives the plain data back.
        using (var encrypted = obj.CopyToEncrypt()) {
            this.pdDocument.Encryption.SecurityHandler.EncryptStream(
                encrypted,
                this.currentObjectKey.Number,
                this.currentObjectKey.Generation
            );
            WriteStream(encrypted);
        }
    }

    void WriteStream(COSStream obj) {
        Stream input = null;
        try {
            VisitFromDictionary(obj);
            StandardOutput.Write(Stream);
            StandardOutput.WriteCRLF();
            if (obj.HasData) {
                input = obj.CreateRawInputStream();
                IOUtils.Copy(input, StandardOutput);
            }
            StandardOutput.WriteCRLF();
            StandardOutput.Write(Endstream);
            StandardOutput.WriteEOL();
        } finally {
            if (input != null) {
                input.Dispose();
            }
        }
    }

    public virtual void VisitFromString(COSString obj) {
        if (this.willEncrypt) {
            // A copy, for the same reason as in VisitFromStream.
            obj = new COSString(obj.SharedBytes, obj.ForceHexForm);
            this.pdDocument.Encryption.SecurityHandler.EncryptString(
                obj,
                this.currentObjectKey.Number,
                this.currentObjectKey.Generation
            );
        }
        WriteString(obj, StandardOutput);
    }

    public virtual void Write(COSDocument doc) {
        var pdDoc = new PDDocument(doc);
        Write(pdDoc);
    }

    public virtual void Write(PDDocument doc) {
        Write(doc, (ISignatureInterface)null);
    }

    public virtual void Write(PDDocument doc, ISignatureInterface signInterface) {
        this.pdDocument = doc;
        var cosDoc = this.pdDocument.Document;
        var trailer = cosDoc.Trailer;
        if (this.incrementalUpdate) {
            JavaCompat.ForEach(
                ((ICOSUpdateInfo)trailer).ToIncrement().Exclude(trailer),
                (@base) => {
                    QueueObject(@base);
                    if (@base is COSObject) {
                        this.actualsAdded.Add(((COSObject)@base).GetObject());
                    } else {
                        this.actualsAdded.Add(@base);
                    }
                }
            );
        }
        this.signatureInterface = signInterface;
        this.number = this.pdDocument.Document.HighestXRefObjectNumber;
        if (this.incrementalUpdate) {
            PrepareIncrement();
        }
        long idTime = this.pdDocument.DocumentId == null
            ? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            : this.pdDocument.DocumentId.Value;
        if (doc.IsAllSecurityToBeRemoved) {
            this.willEncrypt = false;
            trailer.RemoveItem(COSName.Encrypt);
        } else {
            if (this.pdDocument.Encryption != null) {
                if (!this.incrementalUpdate) {
                    var securityHandler = this.pdDocument.Encryption.SecurityHandler;
                    if (!securityHandler.HasProtectionPolicy) {
                        throw new InvalidOperationException(
                            "PDF contains an encryption dictionary, please remove it with setAllSecurityToBeRemoved() or set a protection policy with protect()"
                        );
                    }
                    securityHandler.PrepareDocumentForEncryption(this.pdDocument);
                }
                this.willEncrypt = true;
            } else {
                this.willEncrypt = false;
            }
        }
        COSArray idArray;
        bool missingID = true;
        var @base = trailer.GetDictionaryObject(COSName.Id);
        if (@base is COSArray) {
            idArray = (COSArray)@base;
            if (idArray.Count == 2) {
                missingID = false;
            }
        } else {
            idArray = new COSArray();
        }
        if (missingID || this.incrementalUpdate) {
            JavaMessageDigest sha256;
            try {
                sha256 = JavaMessageDigest.GetInstance("SHA-256");
            } catch (JavaNoSuchAlgorithmException e) {
                throw new Exception(null, e);
            }
            sha256.Update(
                JavaCompat.StringGetBytes(
                    JavaCompat.StringValueOf(idTime),
                    JavaStandardCharsets.ISO88591
                )
            );
            var info = trailer.GetCOSDictionary(COSName.Info);
            if (info != null) {
                foreach (var cosBase in info.Values) {
                    sha256.Update(
                        JavaCompat.StringGetBytes(
                            JavaCompat.StringValueOf(cosBase),
                            JavaStandardCharsets.ISO88591
                        )
                    );
                }
            }
            COSString firstID = missingID
                ? new COSString(sha256.Digest())
                : idArray.GetObject(0) as COSString
                    ?? throw new IOException("The /ID of the trailer must be an array of two strings");
            COSString secondID = missingID ? firstID : new COSString(sha256.Digest());
            idArray = new COSArray();
            idArray.Add(firstID);
            idArray.Add(secondID);
            trailer.SetItem(COSName.Id, idArray);
        }
        cosDoc.Accept(this);
        if (!this.incrementalUpdate) {
            cosDoc.HighestXRefObjectNumber = this.number;
        }
    }

    public virtual void Write(FDFDocument doc) {
        this.fdfDocument = doc;
        var cosDoc = this.fdfDocument.Document;
        if (this.incrementalUpdate) {
            var trailer = cosDoc.Trailer;
            JavaCompat.ForEach(
                ((ICOSUpdateInfo)trailer).ToIncrement().Exclude(trailer),
                QueueObject
            );
        }
        this.willEncrypt = false;
        cosDoc.Accept(this);
    }

    public static void WriteString(COSString @string, Stream output) {
        WriteString(@string.GetBytes(), @string.ForceHexForm, output);
    }

    public static void WriteString(byte[] bytes, Stream output) {
        WriteString(bytes, false, output);
    }

    static void WriteString(byte[] bytes, bool forceHex, Stream output) {
        bool isASCII = true;
        if (!forceHex) {
            foreach (var b in bytes) {
                if ((sbyte)b < 0) {
                    isASCII = false;
                    break;
                }
                if (b == 13 || b == 10) {
                    isASCII = false;
                    break;
                }
            }
        }
        if (isASCII && !forceHex) {
            output.WriteByte((byte)(int)'(');
            foreach (var b in bytes) {
                switch (b) {
                    case unchecked((byte)'('):
                    case unchecked((byte)')'):
                    case unchecked((byte)'\\'):
                        output.WriteByte((byte)(int)'\\');
                        output.WriteByte((byte)(int)b);
                        break;
                    default:
                        output.WriteByte((byte)(int)b);
                        break;
                }
            }
            output.WriteByte((byte)(int)')');
        } else {
            output.WriteByte((byte)(int)'<');
            Hex.WriteHexBytes(bytes, output);
            output.WriteByte((byte)(int)'>');
        }
    }

    public virtual void VisitFromObject(COSObject obj) {
        var @base = obj.GetObject();
        if (@base == null) {
            VisitFromNull(COSNull.Null);
        } else {
            @base.Accept(this);
        }
    }
}
