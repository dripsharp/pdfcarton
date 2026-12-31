// Mechanically translated from: org/apache/pdfbox/cos/COSBase.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Threading;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.Cos;

public abstract class COSBase : ICOSObjectable {
    bool direct = default;

    int hash;

    COSObjectKey key = null;

    [ThreadStatic]
    static uint lastHash;

    public COSBase() { }

    // Hashes by identity, as an object does, but several times faster than the runtime finds
    // the hash of an object that has none yet.
    public override int GetHashCode() {
        var known = this.hash;
        return known != 0 ? known : MakeHash();
    }

    int MakeHash() {
        var next = lastHash;
        if (next == 0) {
            next = (uint)Environment.CurrentManagedThreadId * 2654435769u | 1u;
        }
        // Marsaglia's xorshift, which never gives 0.
        next ^= next << 13;
        next ^= next >> 17;
        next ^= next << 5;
        lastHash = next;
        var earlier = Interlocked.CompareExchange(ref this.hash, (int)next, 0);
        return earlier != 0 ? earlier : (int)next;
    }

    public override bool Equals(object obj) {
        return object.ReferenceEquals(this, obj);
    }

    public virtual COSBase COSObject => this;

    public abstract void Accept(ICOSVisitor visitor);

    // For messages. The text of a dictionary or array has all that can be reached from it, which
    // may be the whole file, so this only says what it is, with its key if it has one.
    internal string ShortText {
        get {
            if (this is not (COSDictionary or COSArray)) {
                return ToString();
            }
            var type = this is COSStream
                ? nameof(COSStream)
                : this is COSArray
                    ? nameof(COSArray)
                    : nameof(COSDictionary);
            return Key != null ? $"{type}{{{Key}}}" : type;
        }
    }

    public virtual bool IsDirect {
        get => this.direct;
        set => this.direct = value;
    }

    public virtual COSObjectKey Key {
        get => this.key;
        set => this.key = value;
    }
}
