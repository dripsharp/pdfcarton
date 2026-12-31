// Mechanically translated from: org/apache/pdfbox/pdfwriter/compress/COSWriterCompressionPool.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdfWriter.Compress;

public class COSWriterCompressionPool {
    public const float MinimumSupportedVersion = 1.6F;

    readonly PDDocument document = null;

    readonly CompressParameters parameters = null;

    readonly COSObjectPool objectPool = null;

    readonly IList<COSObjectKey> topLevelObjects = new List<COSObjectKey>();

    readonly IList<COSObjectKey> objectStreamObjects = new List<COSObjectKey>();

    readonly ISet<COSBase> allDirectObjects = new HashSet<COSBase>();

    // The elements already in the list addStructure is making. Without it, a few hundred
    // bytes of /Kids [n 0 R n 0 R] nested in each other double the list at every level.
    readonly HashSet<COSBase> queued = new HashSet<COSBase>();

    public COSWriterCompressionPool(PDDocument document, CompressParameters parameters) {
        this.document = document;
        this.parameters = parameters != null ? parameters : new CompressParameters();
        this.objectPool = new COSObjectPool(document.Document.HighestXRefObjectNumber);
        var trailer = document.Document.Trailer;
        IList<COSBase> cosBaseList = new List<COSBase>();
        var root = trailer.GetCOSDictionary(COSName.Root);
        if (root != null) {
            cosBaseList.Add(root);
        }
        var info = trailer.GetCOSDictionary(COSName.Info);
        if (info != null) {
            cosBaseList.Add(info);
        }
        while (cosBaseList.Count > 0) {
            cosBaseList = AddStructure(cosBaseList);
        }
        this.allDirectObjects.Clear();
        this.queued.Clear();
        JavaCompat.SortList(this.objectStreamObjects);
        JavaCompat.SortList(this.topLevelObjects);
    }

    COSBase AddObjectToPool(COSObjectKey key, COSBase @base) {
        COSBase current = @base is COSObject ? ((COSObject)@base).GetObject() : @base;
        if (current == null || (key == null && this.objectPool.Contains(current))) {
            return current;
        }
        if (key != null && this.objectPool.Contains(key)) {
            var cosObject = this.objectPool.GetObject(key);
            if (cosObject == current || cosObject == @base) {
                return current;
            }
        }
        if ((key != null && key.Generation != 0)
            || current is COSStream
            || (this.document.Encryption != null && current == this.document.Encryption.COSObject)
            || current == this.document.Document.Trailer.GetCOSDictionary(COSName.Root)
        ) {
            var actualKey = this.objectPool.Put(key, current);
            if (actualKey == null) {
                return current;
            }
            if (!actualKey.Equals(key) && @base is COSObject) {
                @base.Key = actualKey;
            }
            this.topLevelObjects.Add(actualKey);
            return current;
        }
        var actualKey2 = this.objectPool.Put(key, current);
        if (actualKey2 == null) {
            return current;
        }
        if (!actualKey2.Equals(key) && @base is COSObject) {
            @base.Key = actualKey2;
        }
        this.objectStreamObjects.Add(actualKey2);
        return current;
    }

    IList<COSBase> AddStructure(IList<COSBase> cosBaseList) {
        IList<COSBase> cosBaseListNext = new List<COSBase>();
        this.queued.Clear();
        foreach (var cosBase in cosBaseList) {
            AddStructure(cosBase, cosBaseListNext);
        }
        cosBaseList.Clear();
        return cosBaseListNext;
    }

    // Adds the elements of current still to be visited to next.
    void AddStructure(COSBase current, IList<COSBase> next) {
        var @base = current;
        if (!current.IsDirect && (current is COSDictionary || current is COSArray)) {
            @base = AddObjectToPool(@base.Key, current);
        } else {
            if (current is COSObject) {
                @base = ((COSObject)current).GetObject();
                if (@base != null) {
                    @base = AddObjectToPool(current.Key, current);
                }
            }
        }
        if (@base is COSArray array) {
            for (int i = 0; i < array.Count; i++) {
                var element = array.Get(i);
                if (FilterElement(element) && this.queued.Add(element)) {
                    next.Add(element);
                }
            }
        } else if (@base is COSDictionary dictionary) {
            foreach (var entry in dictionary.Items) {
                var element = entry.Value;
                if (FilterElement(element) && this.queued.Add(element)) {
                    next.Add(element);
                }
            }
        }
    }

    bool FilterElement(COSBase element) {
        if (element is COSObject) {
            var cosObject = (COSObject)element;
            var objectKey = cosObject.Key;
            var @object = cosObject.GetObject();
            if (@object == null) {
                cosObject.CheckNotOverLimit();
            }
            if (objectKey != null && this.objectPool.Contains(objectKey)) {
                if (object.Equals(this.objectPool.GetObject(objectKey), @object)) {
                    return false;
                }
                cosObject.Key = (COSObjectKey)null;
            }
            return @object != null;
        } else {
            // Once each: an array can contain itself.
            if (element is COSArray || element is COSDictionary) {
                return this.allDirectObjects.Add(element);
            }
        }
        return false;
    }

    public virtual IList<COSObjectKey> TopLevelObjects => this.topLevelObjects;

    public virtual IList<COSObjectKey> ObjectStreamObjects => this.objectStreamObjects;

    public virtual bool Contains(COSBase @object) {
        return this.objectPool.Contains(@object);
    }

    public virtual COSObjectKey GetKey(COSBase @object) {
        return this.objectPool.GetKey(@object);
    }

    public virtual COSBase GetObject(COSObjectKey key) {
        return this.objectPool.GetObject(key);
    }

    public virtual long HighestXRefObjectNumber => this.objectPool.HighestXRefObjectNumber;

    public virtual IList<COSWriterObjectStream> CreateObjectStreams() {
        IList<COSWriterObjectStream> objectStreams = new List<COSWriterObjectStream>();
        COSWriterObjectStream objectStream = null;
        for (int i = 0; i < this.objectStreamObjects.Count; i++) {
            var key = this.objectStreamObjects[i];
            if (objectStream == null
                || JavaCompat.IntegralRemainder(i, this.parameters.ObjectStreamSize) == 0
            ) {
                objectStream = new COSWriterObjectStream(this);
                objectStreams.Add(objectStream);
            }
            objectStream.PrepareStreamObject(key, this.objectPool.GetObject(key));
        }
        return objectStreams;
    }
}
