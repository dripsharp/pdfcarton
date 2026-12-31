// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Runtime.InteropServices;

namespace DripSharp.PdfCarton.Cos;

/// <summary>
/// The names in use, so that equal names are one object. It does not keep them alive: the
/// names of a file go with the file. The places of collected names are used again when the
/// table is full, and given back after a garbage collection if the table is large.
/// </summary>
/// <remarks>Any thread may use it. Handles are only read and freed under the lock.</remarks>
sealed class WeakNames {
    // A power of two, as all sizes are.
    const int SmallSize = 64;

    struct Slot {
        // Weak. A file can have millions of names, and a WeakReference for each would have to
        // be finalized.
        internal GCHandle Name;
        internal int Hash;

        // The next slot in the same bucket, plus one.
        internal int Next;
    }

    readonly object gate = new();

    Slot[] slots = new Slot[SmallSize];

    // The first slot of each bucket, plus one.
    int[] buckets = new int[SmallSize];

    int used;

    bool watched;

    /// <summary>The name with these bytes, which must not change afterwards.</summary>
    internal COSName GetOrAdd(byte[] bytes, int bucketHash) {
        lock (this.gate) {
            var next = this.buckets[bucketHash & (this.buckets.Length - 1)];
            while (next != 0) {
                ref var slot = ref this.slots[next - 1];
                if (slot.Hash == bucketHash
                    && slot.Name.Target is COSName known
                    && known.HasBytes(bytes)
                ) {
                    return known;
                }
                next = slot.Next;
            }

            if (this.used == this.slots.Length) {
                MakeRoom();
            }
            var name = new COSName(bytes, bucketHash);
            this.slots[this.used].Name = GCHandle.Alloc(name, GCHandleType.Weak);
            this.slots[this.used].Hash = bucketHash;
            Link(this.used++);
            return name;
        }
    }

    // Only a table of a load context that was unloaded gets here, and its names are collected.
    // Other finalizers may still use the table. It has no names if the constructor failed.
    ~WeakNames() {
        if (!Environment.HasShutdownStarted && this.used > 0) {
            lock (this.gate) {
                RemoveCollected();
            }
        }
    }

    void Link(int index) {
        ref var bucket = ref this.buckets[this.slots[index].Hash & (this.buckets.Length - 1)];
        this.slots[index].Next = bucket;
        bucket = index + 1;
    }

    // Leaves at least half of the slots free, so that this is rare.
    void MakeRoom() {
        RemoveCollected();
        if (this.used > this.slots.Length / 2) {
            Resize(checked(this.slots.Length * 2));
        }
        if (!this.watched && this.slots.Length > SmallSize) {
            _ = new Watcher(this);
            this.watched = true;
        }
    }

    // Allocates nothing, so it cannot fail halfway.
    void RemoveCollected() {
        var kept = 0;
        for (var i = 0; i < this.used; i++) {
            if (this.slots[i].Name.Target == null) {
                this.slots[i].Name.Free();
            } else {
                this.slots[kept++] = this.slots[i];
            }
        }
        if (kept == this.used) {
            return;
        }
        Array.Clear(this.slots, kept, this.used - kept);
        this.used = kept;
        LinkAll();
    }

    void LinkAll() {
        Array.Clear(this.buckets, 0, this.buckets.Length);
        for (var i = 0; i < this.used; i++) {
            Link(i);
        }
    }

    void Resize(int size) {
        var newSlots = new Slot[size];
        var newBuckets = new int[size];
        Array.Copy(this.slots, newSlots, this.used);
        this.slots = newSlots;
        this.buckets = newBuckets;
        LinkAll();
    }

    // Returns whether the table is still large enough to do this after the next collection.
    bool Shrink() {
        lock (this.gate) {
            RemoveCollected();
            var size = this.slots.Length;
            while (size > SmallSize && this.used <= size / 4) {
                size /= 2;
            }
            if (size < this.slots.Length) {
                try {
                    Resize(size);
                } catch (OutOfMemoryException) {
                    // An exception would end the process here. The next collection tries again.
                }
            }
            this.watched = this.slots.Length > SmallSize;
            return this.watched;
        }
    }

    /// <summary>
    /// Nothing refers to this object, so its finalizer runs after a garbage collection. After
    /// the first few, only full collections find it.
    /// </summary>
    /// <remarks>
    /// It ends by itself after its load context is unloaded. A collection clears weak handles
    /// before it keeps anything for a finalizer, so the table is then empty and gets small.
    /// </remarks>
    sealed class Watcher(WeakNames names) {
        ~Watcher() {
            if (!Environment.HasShutdownStarted && names.Shrink()) {
                GC.ReRegisterForFinalize(this);
            }
        }
    }
}
