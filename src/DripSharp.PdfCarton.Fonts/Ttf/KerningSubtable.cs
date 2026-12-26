// Mechanically translated from: org/apache/fontbox/ttf/KerningSubtable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class KerningSubtable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(KerningSubtable));

    const int COVERAGE_HORIZONTAL = 1;

    const int COVERAGE_MINIMUMS = 2;

    const int COVERAGE_CROSS_STREAM = 4;

    const int COVERAGE_FORMAT = 65280;

    const int COVERAGE_HORIZONTAL_SHIFT = 0;

    const int COVERAGE_MINIMUMS_SHIFT = 1;

    const int COVERAGE_CROSS_STREAM_SHIFT = 2;

    const int COVERAGE_FORMAT_SHIFT = 8;

    bool horizontal = default;

    bool minimums = default;

    bool crossStream = default;

    IPairData pairs = null;

    internal KerningSubtable() { }

    internal virtual void Read(TTFDataStream data, int version) {
        if (version == 0) {
            ReadSubtable0(data);
        } else {
            if (version == 1) {
                ReadSubtable1(data);
            } else {
                throw new InvalidOperationException();
            }
        }
    }

    public virtual bool IsHorizontalKerning() {
        return IsHorizontalKerning(false);
    }

    public virtual bool IsHorizontalKerning(bool cross) {
        if (!this.horizontal) {
            return false;
        } else {
            if (this.minimums) {
                return false;
            } else {
                if (cross) {
                    return this.crossStream;
                } else {
                    return !this.crossStream;
                }
            }
        }
    }

    public virtual int[] GetKerning(int[] glyphs) {
        int[] kerning = null;
        if (this.pairs != null) {
            var ng = glyphs.Length;
            kerning = new int[ng];
            for (int i = 0; i < ng; ++i) {
                var l = glyphs[i];
                int r = -1;
                for (int k = i + 1; k < ng; ++k) {
                    var g = glyphs[k];
                    if (g >= 0) {
                        r = g;
                        break;
                    }
                }
                kerning[i] = GetKerning(l, r);
            }
        } else {
            LOG.LogWarning(
                "No kerning subtable data available due to an unsupported kerning subtable version"
            );
        }
        return kerning;
    }

    public virtual int GetKerning(int l, int r) {
        if (this.pairs == null) {
            LOG.LogWarning(
                "No kerning subtable data available due to an unsupported kerning subtable version"
            );
            return 0;
        }
        return this.pairs.GetKerning(l, r);
    }

    void ReadSubtable0(TTFDataStream data) {
        var version = data.ReadUnsignedShort();
        if (version != 0) {
            LOG.LogInformation("Unsupported kerning sub-table version: {Version}", version);
            return;
        }
        var length = data.ReadUnsignedShort();
        if (length < 6) {
            LOG.LogWarning(
                "Kerning sub-table too short, got {Length} bytes, expect 6 or more.",
                length
            );
            return;
        }
        var coverage = data.ReadUnsignedShort();
        if (IsBitsSet(coverage, COVERAGE_HORIZONTAL, COVERAGE_HORIZONTAL_SHIFT)) {
            this.horizontal = true;
        }
        if (IsBitsSet(coverage, COVERAGE_MINIMUMS, COVERAGE_MINIMUMS_SHIFT)) {
            this.minimums = true;
        }
        if (IsBitsSet(coverage, COVERAGE_CROSS_STREAM, COVERAGE_CROSS_STREAM_SHIFT)) {
            this.crossStream = true;
        }
        var format = GetBits(coverage, COVERAGE_FORMAT, COVERAGE_FORMAT_SHIFT);
        if (format == 0) {
            ReadSubtable0Format0(data);
        } else {
            if (format == 2) {
                ReadSubtable0Format2(data);
            } else {
                LOG.LogDebug(
                    "Skipped kerning subtable due to an unsupported kerning subtable version: {Format}",
                    format
                );
            }
        }
    }

    void ReadSubtable0Format0(TTFDataStream data) {
        this.pairs = new PairData0Format0();
        this.pairs.Read(data);
    }

    void ReadSubtable0Format2(TTFDataStream data) {
        LOG.LogInformation("Kerning subtable format 2 not yet supported.");
    }

    void ReadSubtable1(TTFDataStream data) {
        LOG.LogInformation("Kerning subtable format 1 not yet supported.");
    }

    static bool IsBitsSet(int bits, int mask, int shift) {
        return GetBits(bits, mask, shift) != 0;
    }

    static int GetBits(int bits, int mask, int shift) {
        return (bits & mask) >> shift;
    }

    internal interface IPairData {
        public void Read(TTFDataStream data);

        public int GetKerning(int l, int r);
    }

    internal class PairData0Format0 : IComparer<int[]>, IPairData {
        internal int[][] pairs = null;

        public virtual void Read(TTFDataStream data) {
            var numPairs = data.ReadUnsignedShort();
            var searchRange = data.ReadUnsignedShort() / 6;
            var entrySelector = data.ReadUnsignedShort();
            var rangeShift = data.ReadUnsignedShort();
            this.pairs = JavaCompat.NewJaggedArray<int>(numPairs, 3);
            for (int i = 0; i < numPairs; ++i) {
                var left = data.ReadUnsignedShort();
                var right = data.ReadUnsignedShort();
                int value = data.ReadSignedShort();
                this.pairs[i][0] = left;
                this.pairs[i][1] = right;
                this.pairs[i][2] = value;
            }
        }

        public virtual int GetKerning(int l, int r) {
            var key = new int[] { l, r, 0 };
            var index = JavaCompat.BinarySearch(this.pairs, key, this);
            if (index >= 0) {
                return this.pairs[index][2];
            }
            return 0;
        }

        public virtual int Compare(int[] p1, int[] p2) {
            var cmp1 = JavaCompat.CompareInt(p1[0], p2[0]);
            if (cmp1 != 0) {
                return cmp1;
            }
            return JavaCompat.CompareInt(p1[1], p2[1]);
        }
    }
}
