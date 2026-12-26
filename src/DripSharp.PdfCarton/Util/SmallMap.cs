// Mechanically translated from: org/apache/pdfbox/util/SmallMap.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util;

public class SmallMap<K, V> : IDictionary<K, V> {
    object[] mapArr = null;

    public SmallMap() { }

    public SmallMap(IDictionary<K, V> initMap) {
        PutAll(JavaCompat.CastDictionary<K, V>(initMap));
    }

    int FindKey(object key) {
        if (IsEmpty || key == null) {
            return -1;
        }
        for (int aIdx = 0; aIdx < this.mapArr.Length; aIdx += 2) {
            if (JavaCompat.Equals(key, this.mapArr[aIdx])) {
                return aIdx;
            }
        }
        return -1;
    }

    int FindValue(object value) {
        if (IsEmpty || value == null) {
            return -1;
        }
        for (int aIdx = 1; aIdx < this.mapArr.Length; aIdx += 2) {
            if (JavaCompat.Equals(value, this.mapArr[aIdx])) {
                return aIdx;
            }
        }
        return -1;
    }

    public virtual int Count => this.mapArr == null ? 0 : this.mapArr.Length >> 1;

    public virtual bool IsEmpty => this.mapArr == null || this.mapArr.Length == 0;

    public virtual bool ContainsKey(object key) {
        return FindKey(key) >= 0;
    }

    public virtual bool ContainsValue(object value) {
        return FindValue(value) >= 0;
    }

    public virtual V Get(object key) {
        var kIdx = FindKey(key);
        return kIdx < 0 ? default : JavaCompat.CastReference<V>(this.mapArr[kIdx + 1]);
    }

    public virtual V Put(K key, V value) {
        if (key is null || value is null) {
            throw new NullReferenceException("Key or value must not be null.");
        }
        if (this.mapArr == null) {
            this.mapArr = new object[] { key, value };
            return default;
        } else {
            var kIdx = FindKey(key);
            if (kIdx < 0) {
                var oldLen = this.mapArr.Length;
                var newMapArr = new object[(oldLen + 2)];
                JavaCompat.ArrayCopy(this.mapArr, 0, newMapArr, 0, oldLen);
                newMapArr[oldLen] = key;
                newMapArr[oldLen + 1] = value;
                this.mapArr = newMapArr;
                return default;
            } else {
                var oldValue = JavaCompat.CastReference<V>(this.mapArr[kIdx + 1]);
                this.mapArr[kIdx + 1] = value;
                return oldValue;
            }
        }
    }

    public virtual V Remove(object key) {
        var kIdx = FindKey(key);
        if (kIdx < 0) {
            return default;
        }
        var oldValue = JavaCompat.CastReference<V>(this.mapArr[kIdx + 1]);
        var oldLen = this.mapArr.Length;
        if (oldLen == 2) {
            this.mapArr = null;
        } else {
            var newMapArr = new object[(oldLen - 2)];
            JavaCompat.ArrayCopy(this.mapArr, 0, newMapArr, 0, kIdx);
            JavaCompat.ArrayCopy(this.mapArr, kIdx + 2, newMapArr, kIdx, oldLen - kIdx - 2);
            this.mapArr = newMapArr;
        }
        return oldValue;
    }

    public void PutAll(IDictionary<K, V> otherMap) {
        if (this.mapArr == null || this.mapArr.Length == 0) {
            this.mapArr = new object[(otherMap.Count << 1)];
            int aIdx = 0;
            foreach (var entry in JavaCompat.MapEntrySet(otherMap)) {
                if (entry.Key is null || entry.Value is null) {
                    throw new NullReferenceException("Key or value must not be null.");
                }
                this.mapArr[aIdx++] = entry.Key;
                this.mapArr[aIdx++] = entry.Value;
            }
        } else {
            var oldLen = this.mapArr.Length;
            var newMapArr = new object[(oldLen + (otherMap.Count << 1))];
            JavaCompat.ArrayCopy(this.mapArr, 0, newMapArr, 0, oldLen);
            var newIdx = oldLen;
            foreach (var entry in JavaCompat.MapEntrySet(otherMap)) {
                if (entry.Key is null || entry.Value is null) {
                    throw new NullReferenceException("Key or value must not be null.");
                }
                var existKeyIdx = FindKey(entry.Key);
                if (existKeyIdx >= 0) {
                    newMapArr[existKeyIdx + 1] = entry.Value;
                } else {
                    newMapArr[newIdx++] = entry.Key;
                    newMapArr[newIdx++] = entry.Value;
                }
            }
            if (newIdx < newMapArr.Length) {
                var reducedMapArr = new object[newIdx];
                JavaCompat.ArrayCopy(newMapArr, 0, reducedMapArr, 0, newIdx);
                newMapArr = reducedMapArr;
            }
            this.mapArr = newMapArr;
        }
    }

    public virtual void Clear() {
        this.mapArr = null;
    }

    public virtual ISet<K> KeySet() {
        if (IsEmpty) {
            return JavaCompat.EmptySet<K>();
        }
        ISet<K> keys = new HashSet<K>();
        for (int kIdx = 0; kIdx < this.mapArr.Length; kIdx += 2) {
            keys.Add(JavaCompat.CastReference<K>(this.mapArr[kIdx]));
        }
        return JavaCompat.UnmodifiableSet(keys);
    }

    public virtual ICollection<V> Values() {
        if (IsEmpty) {
            return JavaCompat.EmptySet<V>();
        }
        IList<V> values = new List<V>(this.mapArr.Length >> 1);
        for (int vIdx = 1; vIdx < this.mapArr.Length; vIdx += 2) {
            values.Add(JavaCompat.CastReference<V>(this.mapArr[vIdx]));
        }
        return JavaCompat.UnmodifiableList(values);
    }

    internal class SmallMapEntry : JavaMapEntry<K, V> {
        internal readonly int keyIdx = default;

        internal SmallMapEntry(int keyInMapIdx, SmallMap<K, V> __outer) {
            this.outer = __outer;

            this.keyIdx = keyInMapIdx;
        }

        public override V SetValue(V value) {
            if (value is null) {
                throw new NullReferenceException("Key or value must not be null.");
            }
            var oldValue = Value;
            this.outer.mapArr[this.keyIdx + 1] = value;
            return oldValue;
        }

        public override int GetHashCode() {
            return Key.GetHashCode();
        }

        public override bool Equals(object obj) {
            if (obj is not SmallMap<object, object>.SmallMapEntry) {
                return false;
            }
            var other = (SmallMapEntry)obj;
            return JavaCompat.Equals(Key, other.Key) && JavaCompat.Equals(Value, other.Value);
        }

        public override K Key => JavaCompat.CastReference<K>(this.outer.mapArr[this.keyIdx]);

        public override V Value => JavaCompat.CastReference<V>(this.outer.mapArr[this.keyIdx + 1]);

        readonly SmallMap<K, V> outer;
    }

    internal virtual ISet<JavaMapEntry<K, V>> EntrySet() {
        if (IsEmpty) {
            return JavaCompat.EmptySet<JavaMapEntry<K, V>>();
        }
        ISet<JavaMapEntry<K, V>> entries = new HashSet<JavaMapEntry<K, V>>();
        for (int kIdx = 0; kIdx < this.mapArr.Length; kIdx += 2) {
            entries.Add(new SmallMapEntry(kIdx, this));
        }
        return JavaCompat.UnmodifiableSet(entries);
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
