// Mechanically translated from: org/apache/pdfbox/pdfwriter/compress/COSObjectPool.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdfWriter.Compress;

public class COSObjectPool {
    readonly IDictionary<COSObjectKey, COSBase> keyPool =
        JavaCompat.NewJavaDictionary<COSObjectKey, COSBase>();

    readonly IDictionary<COSBase, COSObjectKey> objectPool =
        JavaCompat.NewJavaDictionary<COSBase, COSObjectKey>();

    long highestXRefObjectNumber = 0;

    public COSObjectPool(long highestXRefObjectNumber) {
        this.highestXRefObjectNumber =
            Math.Max(this.highestXRefObjectNumber, highestXRefObjectNumber);
    }

    public virtual COSObjectKey Put(COSObjectKey key, COSBase @object) {
        if (@object == null || (Contains(@object) && GetKey(@object).Equals(key))) {
            return null;
        }
        var actualKey = key;
        if (actualKey == null || Contains(actualKey)) {
            this.highestXRefObjectNumber++;
            actualKey = new COSObjectKey(this.highestXRefObjectNumber, 0);
            @object.Key = actualKey;
        } else {
            this.highestXRefObjectNumber = Math.Max(key.Number, this.highestXRefObjectNumber);
        }
        this.keyPool[actualKey] = @object;
        this.objectPool[@object] = actualKey;
        return actualKey;
    }

    public virtual COSObjectKey GetKey(COSBase @object) {
        COSObjectKey key = null;
        if (@object is COSObject) {
            key = JavaCompat.MapGet(this.objectPool, ((COSObject)@object).GetObject());
        }
        if (key == null) {
            return JavaCompat.MapGet(this.objectPool, @object);
        }
        return key;
    }

    public virtual bool Contains(COSObjectKey key) {
        return JavaCompat.MapContainsKey(this.keyPool, key);
    }

    public virtual COSBase GetObject(COSObjectKey key) {
        return JavaCompat.MapGet(this.keyPool, key);
    }

    public virtual bool Contains(COSBase @object) {
        return (@object is COSObject
                && JavaCompat.MapContainsKey(this.objectPool, ((COSObject)@object).GetObject())
            ) || JavaCompat.MapContainsKey(this.objectPool, @object);
    }

    public virtual long HighestXRefObjectNumber => this.highestXRefObjectNumber;
}
