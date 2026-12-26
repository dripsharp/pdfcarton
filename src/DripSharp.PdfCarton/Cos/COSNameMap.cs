// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

/// <summary>
/// The entries of a dictionary, in the order they were added. A document has thousands of
/// these, most with only a few entries, so the entries are structs in one array. It is
/// searched from the start while it is small, and through hash buckets after that.
/// </summary>
/// <remarks>Entries can be added and removed during an enumeration, as the enumerator follows them.</remarks>
sealed class COSNameMap : IEnumerable<KeyValuePair<COSName, COSBase>> {
    // As few comparisons as a hash lookup would cost.
    const int SmallCapacity = 8;

    struct Slot {
        // Null once the entry has been removed.
        internal COSName? Key;
        internal COSBase Value;

        // The next slot in the same bucket, plus one.
        internal int Next;
    }

    Slot[] slots = Array.Empty<Slot>();

    // The first slot of each bucket, plus one. Null while the map is small.
    int[]? buckets;

    // Slots in use, with those of removed entries.
    int used;

    int count;

    // Changes when entries move to other slots.
    int moves;

    internal int Count => this.count;

    internal COSBase? Get(COSName? key) {
        var index = Find(key);
        return index < 0 ? null : this.slots[index].Value;
    }

    internal bool ContainsKey(COSName? key) => Find(key) >= 0;

    internal void Set(COSName key, COSBase value) {
        ArgumentNullException.ThrowIfNull(key);
        var index = Find(key);
        if (index >= 0) {
            this.slots[index].Value = value;
            return;
        }
        if (this.used == this.slots.Length) {
            MakeRoom();
        }
        index = this.used++;
        this.slots[index].Key = key;
        this.slots[index].Value = value;
        if (this.buckets != null) {
            AddToBucket(index);
        }
        this.count++;
    }

    internal bool Remove(COSName? key) {
        var index = Find(key);
        if (index < 0) {
            return false;
        }
        if (this.buckets != null) {
            ref var link = ref this.buckets[BucketOf(this.slots[index].Key!)];
            while (link != index + 1) {
                link = ref this.slots[link - 1].Next;
            }
            link = this.slots[index].Next;
        }
        this.slots[index] = default;
        this.count--;
        return true;
    }

    internal void Clear() {
        Array.Clear(this.slots, 0, this.used);
        if (this.buckets != null) {
            Array.Clear(this.buckets, 0, this.buckets.Length);
        }
        this.used = 0;
        this.count = 0;
    }

    int Find(COSName? key) {
        if (key == null) {
            return -1;
        }
        var all = this.slots;
        if (this.buckets != null) {
            for (var next = this.buckets[BucketOf(key)]; next != 0; next = all[next - 1].Next) {
                if (Same(all[next - 1].Key, key)) {
                    return next - 1;
                }
            }
            return -1;
        }
        for (var i = 0; i < this.used && i < all.Length; i++) {
            if (Same(all[i].Key, key)) {
                return i;
            }
        }
        return -1;
    }

    // Equal names are nearly always the same object, but COSName can forget its names.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool Same(COSName? stored, COSName key) => ReferenceEquals(stored, key)
        || (stored != null && stored.GetHashCode() == key.GetHashCode() && stored.Equals(key));

    int BucketOf(COSName key) =>
        (int)((uint)key.GetHashCode() * 2654435769u >> 16) & (this.buckets!.Length - 1);

    void AddToBucket(int index) {
        ref var bucket = ref this.buckets![BucketOf(this.slots[index].Key!)];
        this.slots[index].Next = bucket;
        bucket = index + 1;
    }

    // Drops the slots of removed entries if they are at least a quarter, and doubles the array if not.
    void MakeRoom() {
        var old = this.slots;
        var size = this.count <= old.Length / 4 * 3 && old.Length > 0
            ? old.Length
            : Math.Max(4, checked(old.Length * 2));
        var target = new Slot[size];
        if (this.count == this.used) {
            Array.Copy(old, target, this.used);
        } else {
            var index = 0;
            for (var i = 0; i < this.used; i++) {
                if (old[i].Key != null) {
                    target[index++] = old[i];
                }
            }
            this.used = index;
            this.moves++;
        }
        this.slots = target;
        if (size > SmallCapacity) {
            this.buckets = new int[size];
            for (var i = 0; i < this.used; i++) {
                AddToBucket(i);
            }
        }
    }

    public Enumerator GetEnumerator() => new(this);

    IEnumerator<KeyValuePair<COSName, COSBase>> IEnumerable<
        KeyValuePair<COSName, COSBase>
    >.GetEnumerator() => GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    internal struct Enumerator : IEnumerator<KeyValuePair<COSName, COSBase>> {
        readonly COSNameMap map;
        int index;
        int moves;
        KeyValuePair<COSName, COSBase> current;

        internal Enumerator(COSNameMap map) {
            this.map = map;
            this.index = 0;
            this.moves = map.moves;
            this.current = default;
        }

        public readonly KeyValuePair<COSName, COSBase> Current => this.current;

        readonly object IEnumerator.Current => this.current;

        public bool MoveNext() {
            if (this.moves != this.map.moves) {
                this.index = this.map.Find(this.current.Key) + 1;
                if (this.index == 0) {
                    throw new InvalidOperationException(
                        "The dictionary changed too much during its enumeration."
                    );
                }
                this.moves = this.map.moves;
            }
            while (this.index < this.map.used) {
                ref var slot = ref this.map.slots[this.index++];
                if (slot.Key != null) {
                    this.current = new(slot.Key, slot.Value);
                    return true;
                }
            }
            return false;
        }

        public void Reset() {
            this.index = 0;
            this.moves = this.map.moves;
            this.current = default;
        }

        public readonly void Dispose() { }
    }

    internal sealed class KeyCollection(COSNameMap map) : IReadOnlyCollection<COSName> {
        public int Count => map.count;

        public IEnumerator<COSName> GetEnumerator() {
            foreach (var entry in map) {
                yield return entry.Key;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    internal sealed class ValueCollection(COSNameMap map) : IReadOnlyCollection<COSBase> {
        public int Count => map.count;

        public IEnumerator<COSBase> GetEnumerator() {
            foreach (var entry in map) {
                yield return entry.Value;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
