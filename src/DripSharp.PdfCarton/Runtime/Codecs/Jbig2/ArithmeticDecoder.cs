// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System.IO;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>The MQ arithmetic decoder (T.88 Annex E) and its integers (Annex A).</summary>
sealed class ArithmeticDecoder {
    // A corrupt stream can ask for numbers for ever after its data has ended.
    const int MaxBytesPastEnd = 4096;

    // Table E.1: probability, next state after the likely and unlikely symbol, and
    // whether the unlikely one swaps them.
    static readonly ushort[] Probability = [
        0x5601,
        0x3401,
        0x1801,
        0x0AC1,
        0x0521,
        0x0221,
        0x5601,
        0x5401,
        0x4801,
        0x3801,
        0x3001,
        0x2401,
        0x1C01,
        0x1601,
        0x5601,
        0x5401,
        0x5101,
        0x4801,
        0x3801,
        0x3401,
        0x3001,
        0x2801,
        0x2401,
        0x2201,
        0x1C01,
        0x1801,
        0x1601,
        0x1401,
        0x1201,
        0x1101,
        0x0AC1,
        0x09C1,
        0x08A1,
        0x0521,
        0x0441,
        0x02A1,
        0x0221,
        0x0141,
        0x0111,
        0x0085,
        0x0049,
        0x0025,
        0x0015,
        0x0009,
        0x0005,
        0x0001,
        0x5601,
    ];
    static readonly byte[] NextLikely = [
        1,
        2,
        3,
        4,
        5,
        38,
        7,
        8,
        9,
        10,
        11,
        12,
        13,
        29,
        15,
        16,
        17,
        18,
        19,
        20,
        21,
        22,
        23,
        24,
        25,
        26,
        27,
        28,
        29,
        30,
        31,
        32,
        33,
        34,
        35,
        36,
        37,
        38,
        39,
        40,
        41,
        42,
        43,
        44,
        45,
        45,
        46,
    ];
    static readonly byte[] NextUnlikely = [
        1,
        6,
        9,
        12,
        29,
        33,
        6,
        14,
        14,
        14,
        17,
        18,
        20,
        21,
        14,
        14,
        15,
        16,
        17,
        18,
        19,
        19,
        20,
        21,
        22,
        23,
        24,
        25,
        26,
        27,
        28,
        29,
        30,
        31,
        32,
        33,
        34,
        35,
        36,
        37,
        38,
        39,
        40,
        41,
        42,
        43,
        46,
    ];

    readonly byte[] data;
    readonly int end;
    int position;
    uint code;
    uint interval;
    int bitsLeft;

    internal ArithmeticDecoder(Jbig2Reader reader) {
        data = reader.Data;
        end = reader.End;
        position = reader.Position;
        code = (uint)ByteAt(position) << 16;
        ReadByte();
        code <<= 7;
        bitsLeft -= 7;
        interval = 0x8000;
    }

    // Encoders may leave out trailing bytes, which then read as 0xFF.
    int ByteAt(int index) => index < end ? data[index] : 0xff;

    void ReadByte() {
        if (ByteAt(position) == 0xff) {
            var next = ByteAt(position + 1);
            if (next > 0x8f) {
                code += 0xff00;
                bitsLeft = 8;
                if (position >= end) {
                    position++;
                }
            } else {
                position++;
                code += (uint)next << 9;
                bitsLeft = 7;
            }
        } else {
            position++;
            code += (uint)ByteAt(position) << 8;
            bitsLeft = 8;
        }
    }

    /// <summary>
    /// Decodes a bit. Each context byte holds the state times two, plus the bit
    /// that is currently more likely.
    /// </summary>
    internal int DecodeBit(byte[] contexts, int context) {
        int entry = contexts[context];
        var state = entry >> 1;
        var bit = entry & 1;
        uint probability = Probability[state];
        interval -= probability;
        bool likely;
        if (code >> 16 < probability) {
            likely = interval < probability;
            interval = probability;
        } else {
            code -= probability << 16;
            if ((interval & 0x8000) != 0) {
                return bit;
            }
            likely = interval >= probability;
        }
        if (likely) {
            contexts[context] = (byte)(NextLikely[state] << 1 | bit);
        } else {
            // States 0, 6 and 14 swap which bit is the likely one.
            var swap = state is 0 or 6 or 14 ? 1 : 0;
            contexts[context] = (byte)(NextUnlikely[state] << 1 | bit ^ swap);
            bit ^= 1;
        }
        do {
            if (bitsLeft == 0) {
                ReadByte();
            }
            interval <<= 1;
            code <<= 1;
            bitsLeft--;
        } while ((interval & 0x8000) == 0);
        return bit;
    }

    /// <summary>Decodes a number, or null for "out of band". Needs 512 contexts.</summary>
    internal int? DecodeInteger(byte[] contexts) {
        if (position > end + MaxBytesPastEnd) {
            throw new EndOfStreamException("JBIG2 data ends too early.");
        }
        var previous = 1;
        int Bits(int count) {
            var value = 0;
            for (var i = 0; i < count; i++) {
                var bit = DecodeBit(contexts, previous);
                previous = previous < 256 ? previous << 1 | bit : (previous << 1 | bit) & 511 | 256;
                value = value << 1 | bit;
            }
            return value;
        }

        var negative = Bits(1) == 1;
        var magnitude = Bits(1) == 0
            ? Bits(2)
            : Bits(1) == 0
                ? Bits(4) + 4
                : Bits(1) == 0
                    ? Bits(6) + 20
                    : Bits(1) == 0
                        ? Bits(8) + 84
                        : Bits(1) == 0
                            ? Bits(12) + 340
                            : Bits(32) + 4436;
        if (!negative) {
            return magnitude;
        }
        return magnitude == 0 ? null : -magnitude;
    }

    /// <summary>Decodes a symbol number. Needs two contexts to the power of the length.</summary>
    internal int DecodeSymbolId(byte[] contexts, int length) {
        var previous = 1;
        for (var i = 0; i < length; i++) {
            previous = previous << 1 | DecodeBit(contexts, previous);
        }
        return previous - (1 << length);
    }
}
