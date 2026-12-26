// Mechanically translated from: org/apache/pdfbox/cos/COSDocument.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Cos;

public class COSDocument : COSBase, IDisposable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(COSDocument));

    float version;

    readonly IDictionary<COSObjectKey, COSObject> objectPool;

    readonly JavaLinkedHashMap<COSObjectKey, long> xrefTable;

    readonly IList<COSStream> streams;

    COSDictionary trailer = null;

    bool isDecrypted;

    long startXref = default;

    bool closed;

    bool isXRefStream = default;

    bool hasHybridXRef;

    readonly IRandomAccessStreamCache streamCache = null;

    long highestXRefObjectNumber = default;

    readonly ICOSParser parser = null;

    readonly COSDocumentState documentState;

    public COSDocument() : this(IOUtils.CreateMemoryOnlyStreamCache()) { }

    public COSDocument(ICOSParser parser) : this(IOUtils.CreateMemoryOnlyStreamCache(), parser) { }

    public COSDocument(StreamCacheCreateFunction streamCacheCreateFunction)
        : this(streamCacheCreateFunction, (ICOSParser)null) { }

    public COSDocument(StreamCacheCreateFunction streamCacheCreateFunction, ICOSParser parser) {
        this.version = 1.4F;
        this.objectPool = JavaCompat.NewJavaDictionary<COSObjectKey, COSObject>();
        this.xrefTable = JavaCompat.NewJavaDictionary<COSObjectKey, long>();
        this.streams = new List<COSStream>();
        this.isDecrypted = false;
        this.closed = false;
        this.hasHybridXRef = false;
        this.documentState = new COSDocumentState();

        this.streamCache = GetStreamCache(streamCacheCreateFunction);
        this.parser = parser;
    }

    IRandomAccessStreamCache GetStreamCache(StreamCacheCreateFunction streamCacheCreateFunction) {
        if (streamCacheCreateFunction == null) {
            return null;
        }
        try {
            return streamCacheCreateFunction();
        } catch (IOException exception1) {
            LOG.LogWarning(
                exception1,
                "An error occurred when creating stream cache. Using memory only cache as fallback."
            );
        }
        try {
            return IOUtils.CreateMemoryOnlyStreamCache()();
        } catch (IOException exception2) {
            LOG.LogWarning(
                exception2,
                "An error occurred when creating stream cache for fallback."
            );
        }
        return null;
    }

    public virtual COSStream CreateCOSStream() {
        var stream = new COSStream(this.streamCache);
        this.streams.Add(stream);
        return stream;
    }

    public virtual COSStream CreateCOSStream(
        COSDictionary dictionary,
        long startPosition,
        long streamLength
    ) {
        var stream = new COSStream(
            this.streamCache,
            this.parser.CreateRandomAccessReadView(startPosition, streamLength)
        );
        dictionary.ForEach(stream.SetItem);
        stream.Key = dictionary.Key;
        return stream;
    }

    public virtual COSDictionary GetLinearizedDictionary() {
        var objectKeys = JavaCompat.ToListValues(
            JavaCompat.Map(
                JavaCompat.StreamSorted(
                    JavaCompat.StreamFilter(
                        JavaCompat.Stream(JavaCompat.MapEntrySet(this.xrefTable)),
                        (e) => e.Value > 0L
                    ),
                    Comparer<JavaMapEntry<COSObjectKey, long>>.Create((value0, value1) =>
                        JavaCompat.CompareNatural(value0.Value, value1.Value)
                    )
                ),
                (value0) => value0.Key
            )
        );
        foreach (var objectKey in objectKeys) {
            var objectFromPool = GetObjectFromPool(objectKey);
            if (objectFromPool != null) {
                var realObject = objectFromPool.GetObject();
                if (realObject is COSDictionary) {
                    var dic = (COSDictionary)realObject;
                    if (dic.GetItem(COSName.Linearized) != null) {
                        return dic;
                    }
                }
            }
        }
        return null;
    }

    public virtual IList<COSObject> GetObjectsByType(COSName type) {
        return GetObjectsByType(type, (COSName)null);
    }

    public virtual IList<COSObject> GetObjectsByType(COSName type1, COSName type2) {
        IList<COSObjectKey> originKeys = new List<COSObjectKey>(JavaCompat.MapKeySet(this.xrefTable));
        var retval = GetObjectsByType(originKeys, type1, type2);
        if (originKeys.Count < this.xrefTable.Count) {
            IList<COSObjectKey> additionalKeys =
                new List<COSObjectKey>(JavaCompat.MapKeySet(this.xrefTable));
            JavaCompat.RemoveAll(additionalKeys, JavaCompat.CastObjects(originKeys));
            JavaCompat.AddAll(retval, GetObjectsByType(additionalKeys, type1, type2));
        }
        return retval;
    }

    IList<COSObject> GetObjectsByType(IList<COSObjectKey> keys, COSName type1, COSName type2) {
        IList<COSObject> retval = new List<COSObject>();
        foreach (var objectKey in keys) {
            var objectFromPool = GetObjectFromPool(objectKey);
            if (objectFromPool != null) {
                var realObject = objectFromPool.GetObject();
                if (realObject is COSDictionary) {
                    var dictType = ((COSDictionary)realObject).GetCOSName(COSName.Type);
                    if (type1.Equals(dictType) || (type2 != null && type2.Equals(dictType))) {
                        retval.Add(objectFromPool);
                    }
                }
            }
        }
        return retval;
    }

    public virtual float Version {
        get => this.version;
        set => this.version = value;
    }

    public virtual void SetDecrypted() {
        this.isDecrypted = true;
    }

    public virtual bool IsDecrypted => this.isDecrypted;

    public virtual bool IsEncrypted =>
        this.trailer != null && this.trailer.GetCOSDictionary(COSName.Encrypt) != null;

    public virtual COSDictionary EncryptionDictionary {
        get => this.trailer.GetCOSDictionary(COSName.Encrypt);
        set => this.trailer.SetItem(COSName.Encrypt, value);
    }

    public virtual COSArray DocumentID {
        get => Trailer.GetCOSArray(COSName.Id);
        set => Trailer.SetItem(COSName.Id, value);
    }

    public virtual COSDictionary Trailer {
        get => this.trailer;
        set {
            this.trailer = value;
            this.trailer.UpdateState.OriginDocumentState = this.documentState;
        }
    }

    public virtual long HighestXRefObjectNumber {
        get => this.highestXRefObjectNumber;
        set => this.highestXRefObjectNumber = value;
    }

    public override void Accept(ICOSVisitor visitor) {
        visitor.VisitFromDocument(this);
    }

    public virtual void Dispose() {
        if (this.closed) {
            return;
        }
        IOException firstException = null;
        foreach (var @object in this.objectPool.Values) {
            if (!@object.IsObjectNull) {
                var cosObject = @object.GetObject();
                if (cosObject is COSStream) {
                    firstException = IOUtils.CloseAndLogException(
                        (COSStream)cosObject,
                        LOG,
                        "COSStream",
                        firstException
                    );
                }
            }
        }
        foreach (var stream in this.streams) {
            firstException = IOUtils.CloseAndLogException(stream, LOG, "COSStream", firstException);
        }
        if (this.streamCache != null) {
            firstException =
                IOUtils.CloseAndLogException(this.streamCache, LOG, "Stream Cache", firstException);
        }
        this.closed = true;
        if (firstException != null) {
            throw firstException;
        }
    }

    public virtual bool IsClosed => this.closed;

    public virtual COSObject GetObjectFromPool(COSObjectKey key) {
        if (key == null) {
            return null;
        }
        if (!this.objectPool.TryGetValue(key, out var obj)) {
            obj = new COSObject(key, this.parser);
            this.objectPool[key] = obj;
        }
        return obj;
    }

    /// <summary>
    /// The key in the cross-reference table that equals this one, or this one if there is none.
    /// Those in the table know their place in an object stream.
    /// </summary>
    internal COSObjectKey FindKey(COSObjectKey key) {
        return this.xrefTable.TryGetKey(key, out var stored) ? stored : key;
    }

    public virtual void AddXRefTable(IDictionary<COSObjectKey, long> xrefTableValues) {
        JavaCompat.MapPutAll(
            this.xrefTable,
            JavaCompat.CastDictionary<COSObjectKey, long>(xrefTableValues)
        );
    }

    public virtual IDictionary<COSObjectKey, long> XrefTable => this.xrefTable;

    public virtual long StartXref {
        get => this.startXref;
        set => this.startXref = value;
    }

    public virtual bool IsXRefStream {
        get => this.isXRefStream;
        set => this.isXRefStream = value;
    }

    public virtual bool HasHybridXRef => this.hasHybridXRef;

    public virtual void SetHasHybridXRef() {
        this.hasHybridXRef = true;
    }

    public virtual COSDocumentState DocumentState => this.documentState;
}
