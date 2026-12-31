// Mechanically translated from: org/apache/pdfbox/cos/COSObjectKey.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Runtime.InteropServices;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public sealed class COSObjectKey : IComparable<COSObjectKey> {
    static readonly int NUMBER_OFFSET;

    static readonly long GENERATION_MASK;

    readonly long numberAndGeneration = default;

    readonly int streamIndex = default;

    public COSObjectKey(long num, int gen) : this(num, gen, -1) { }

    public COSObjectKey(long num, int gen, int index) {
        if (num < 0) {
            throw new ArgumentException("Object number must not be a negative value");
        }
        if (gen < 0) {
            throw new ArgumentException("Generation number must not be a negative value");
        }
        // The rest would be lost, so that the key equals that of another object.
        if (num > long.MaxValue >> NUMBER_OFFSET) {
            throw new ArgumentException($"Object number {num} is too high");
        }
        if (gen > GENERATION_MASK) {
            throw new ArgumentException($"Generation number {gen} is too high");
        }
        this.numberAndGeneration = ComputeInternalHash(num, gen);
        this.streamIndex = index;
    }

    public static long ComputeInternalHash(long num, int gen) {
        return (num << NUMBER_OFFSET) | (gen & GENERATION_MASK);
    }

    public long InternalHash => this.numberAndGeneration;

    public override bool Equals(object obj) {
        COSObjectKey objToBeCompared = obj is COSObjectKey ? (COSObjectKey)obj : (COSObjectKey)null;
        return objToBeCompared != null && objToBeCompared.numberAndGeneration == this.numberAndGeneration;
    }

    public int Generation => (int)(this.numberAndGeneration & GENERATION_MASK);

    public long Number => this.numberAndGeneration >>> NUMBER_OFFSET;

    public int StreamIndex => this.streamIndex;

    public override int GetHashCode() {
        // Not the hash code of Java, which the author of a file can make the same for many keys.
        ReadOnlySpan<long> number = stackalloc long[] { this.numberAndGeneration };
        return SeededHash.Of(MemoryMarshal.AsBytes(number));
    }

    public override string ToString() {
        return $"{Number} {Generation} R";
    }

    public int CompareTo(COSObjectKey other) {
        return JavaCompat.CompareLong(this.numberAndGeneration, other.numberAndGeneration);
    }

    static COSObjectKey() {
        NUMBER_OFFSET = 16;
        GENERATION_MASK = JavaCompat.NumberLongValue(Math.Pow(2, NUMBER_OFFSET)) - 1;
    }
}
