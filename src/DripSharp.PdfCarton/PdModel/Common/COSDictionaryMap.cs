// Mechanically translated from: org/apache/pdfbox/pdmodel/common/COSDictionaryMap.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common;

public class COSDictionaryMap<K, V> : IDictionary<K, V> {
    readonly COSDictionary map = null;

    readonly IDictionary<K, V> actuals = null;

    public COSDictionaryMap(IDictionary<K, V> actualsMap, COSDictionary dicMap) {
        this.actuals = actualsMap;
        this.map = dicMap;
    }

    public virtual int Count => this.map.Count;

    public virtual bool IsEmpty => Count == 0;

    public virtual bool ContainsKey(object key) {
        return JavaCompat.MapContainsKey(this.actuals, key);
    }

    public virtual bool ContainsValue(object value) {
        return JavaCompat.MapContainsValue(this.actuals, value);
    }

    public virtual V Get(object key) {
        return JavaCompat.MapGet(this.actuals, key);
    }

    public virtual V Put(K key, V value) {
        var @object = JavaCompat.CastReference<ICOSObjectable>(value);
        this.map.SetItem(
            COSName.GetPDFName(JavaCompat.CastReference<string>(key)),
            @object.COSObject
        );
        return JavaCompat.MapPut(this.actuals, key, value);
    }

    public virtual V Remove(object key) {
        this.map.RemoveItem(COSName.GetPDFName((string)key));
        return JavaCompat.MapRemove(this.actuals, key);
    }

    public virtual void PutAll(IDictionary<K, V> t) {
        throw new NotSupportedException("Not yet implemented");
    }

    public virtual void Clear() {
        this.map.Clear();
        this.actuals.Clear();
    }

    public virtual ISet<K> KeySet() {
        return JavaCompat.MapKeySet(this.actuals);
    }

    public virtual ICollection<V> Values() {
        return this.actuals.Values;
    }

    internal virtual ISet<JavaMapEntry<K, V>> EntrySet() {
        return JavaCompat.UnmodifiableSet(JavaCompat.MapEntrySet(this.actuals));
    }

    public override bool Equals(object o) {
        bool retval = false;
        if (o is COSDictionaryMap<object, object>) {
            var other = (COSDictionaryMap<K, V>)o;
            retval = object.Equals(other.map, this.map);
        }
        return retval;
    }

    public override string ToString() {
        return JavaCompat.StringValueOf(this.actuals);
    }

    public override int GetHashCode() {
        return this.map.GetHashCode();
    }

    public static COSDictionary Convert(IDictionary<string, object> someMap) {
        var dic = new COSDictionary();
        JavaCompat.ForEach(
            someMap,
            (name, objectable) => {
                var @object = JavaCompat.CastReference<ICOSObjectable>(objectable);
                dic.SetItem(COSName.GetPDFName(name), @object.COSObject);
            }
        );
        return dic;
    }

    public static COSDictionaryMap<string, object> ConvertBasicTypesToMap(COSDictionary map) {
        COSDictionaryMap<string, object> retval = null;
        if (map != null) {
            IDictionary<string, object> actualMap = JavaCompat.NewJavaDictionary<string, object>();
            foreach (var key in map.KeySet()) {
                var cosObj = map.GetDictionaryObject(key);
                object actualObject = null;
                if (cosObj is COSString) {
                    actualObject = ((COSString)cosObj).String;
                } else {
                    if (cosObj is COSInteger) {
                        actualObject = ((COSInteger)cosObj).IntValue;
                    } else {
                        if (cosObj is COSName) {
                            actualObject = ((COSName)cosObj).Value;
                        } else {
                            if (cosObj is COSFloat) {
                                actualObject = ((COSFloat)cosObj).FloatValue;
                            } else {
                                if (cosObj is COSBoolean) {
                                    actualObject = ((COSBoolean)cosObj).Value ? (bool?)true : (bool?)false;
                                } else {
                                    throw new IOException(
                                        $"Error:unknown type of object to convert:{cosObj}"
                                    );
                                }
                            }
                        }
                    }
                }
                actualMap[key.Value] = actualObject;
            }
            retval = new COSDictionaryMap<string, object>(actualMap, map);
        }
        return retval;
    }

    V IDictionary<K, V>.this[K key] {
        get => Get(key);
        set => Put(key, value);
    }
    ICollection<K> IDictionary<K, V>.Keys => KeySet();
    ICollection<V> IDictionary<K, V>.Values => Values();
    int ICollection<KeyValuePair<K, V>>.Count => Count;
    bool ICollection<KeyValuePair<K, V>>.IsReadOnly => false;

    void IDictionary<K, V>.Add(K key, V value) => Put(key, value);

    bool IDictionary<K, V>.ContainsKey(K key) => ContainsKey(key);

    bool IDictionary<K, V>.Remove(K key) {
        if (!ContainsKey(key)) {
            return false;
        }
        Remove(key);
        return true;
    }

    bool IDictionary<K, V>.TryGetValue(K key, out V value) {
        if (ContainsKey(key)) { value = Get(key); return true; }
        value = default;
        return false;
    }

    void ICollection<KeyValuePair<K, V>>.Add(KeyValuePair<K, V> item) => Put(item.Key, item.Value);

    bool ICollection<KeyValuePair<K, V>>.Contains(KeyValuePair<K, V> item) =>
        ContainsKey(item.Key) && JavaCompat.Equals(Get(item.Key), item.Value);

    void ICollection<KeyValuePair<K, V>>.CopyTo(KeyValuePair<K, V>[] array, int arrayIndex) {
        JavaCompat.ThrowIfNull(array, nameof(array));
        foreach (var item in (IEnumerable<KeyValuePair<K, V>>)this) {
            array[arrayIndex++] = item;
        }
    }

    bool ICollection<KeyValuePair<K, V>>.Remove(KeyValuePair<K, V> item) {
        if (!((ICollection<KeyValuePair<K, V>>)this).Contains(item)) {
            return false;
        }
        Remove(item.Key);
        return true;
    }

    IEnumerator<KeyValuePair<K, V>> IEnumerable<KeyValuePair<K, V>>.GetEnumerator() {
        foreach (var entry in EntrySet()) {
            yield return new KeyValuePair<K, V>(entry.Key, entry.Value);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<KeyValuePair<K, V>>)this).GetEnumerator();
}
