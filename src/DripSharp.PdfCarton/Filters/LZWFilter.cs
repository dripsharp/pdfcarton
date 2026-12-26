// Mechanically translated from: org/apache/pdfbox/filter/LZWFilter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Imaging;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Filters;

public class LZWFilter : Filter {
    static readonly ILogger LOG;

    public const long ClearTable = 256;

    public const long Eod = 257;

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        var decodeParams = GetDecodeParams(parameters, index);
        var earlyChange = decodeParams.GetInt(COSName.EarlyChange, 1) != 0;
        DoLZWDecode(encoded, Predictor.WrapPredictor(decoded, decodeParams), earlyChange);
        return new DecodeResult(parameters);
    }

    static void DoLZWDecode(Stream encoded, Stream decoded, bool earlyChange) {
        var codeTable = CreateCodeTable();
        int chunk = 9;
        var @in = new ImageInputStream(encoded);
        byte[] prev = null;
        long nextCommand;
        try {
            while ((nextCommand = @in.ReadBits(chunk)) != Eod) {
                if (nextCommand == ClearTable) {
                    chunk = 9;
                    codeTable = CreateCodeTable();
                    prev = null;
                    continue;
                }
                byte[] curr;
                if (nextCommand < codeTable.Count) {
                    curr = codeTable[(int)nextCommand];
                    decoded.Write(curr, 0, curr.Length);
                    if (prev != null) {
                        var entry = JavaCompat.CopyOf(prev, prev.Length + 1);
                        entry[prev.Length] = curr[0];
                        codeTable.Add(entry);
                    }
                } else {
                    if (nextCommand == codeTable.Count && prev != null) {
                        curr = JavaCompat.CopyOf(prev, prev.Length + 1);
                        curr[prev.Length] = prev[0];
                        decoded.Write(curr, 0, curr.Length);
                        codeTable.Add(curr);
                    } else {
                        throw new EndOfStreamException($"Invalid LZW code: {nextCommand}");
                    }
                }
                prev = curr;
                chunk = CalculateChunk(codeTable.Count, earlyChange);
            }
        } catch (EndOfStreamException ex) {
            LOG.LogWarning(ex, "Premature EOF in LZW stream, EOD code missing");
        }
        decoded.Flush();
    }

    public override void Encode(Stream rawData, Stream encoded, COSDictionary parameters) {
        var codeTable = CreateCodeTable();
        int chunk = 9;
        byte[] inputPattern = null;
        using (var @out = new ImageOutputStream(encoded)) {
            @out.WriteBits(ClearTable, chunk);
            int foundCode = -1;
            int r;
            while ((r = JavaCompat.InputStreamRead(rawData)) != -1) {
                var by = (byte)r;
                if (inputPattern == null) {
                    inputPattern = new byte[] { by };
                    foundCode = by;
                } else {
                    inputPattern = JavaCompat.CopyOf(inputPattern, inputPattern.Length + 1);
                    inputPattern[inputPattern.Length - 1] = by;
                    var newFoundCode = FindPatternCode(codeTable, inputPattern);
                    if (newFoundCode == -1) {
                        chunk = CalculateChunk(codeTable.Count - 1, true);
                        @out.WriteBits(foundCode, chunk);
                        codeTable.Add(inputPattern);
                        if (codeTable.Count == 4096) {
                            @out.WriteBits(ClearTable, chunk);
                            codeTable = CreateCodeTable();
                        }
                        inputPattern = new byte[] { by };
                        foundCode = by;
                    } else {
                        foundCode = newFoundCode;
                    }
                }
            }
            if (foundCode != -1) {
                chunk = CalculateChunk(codeTable.Count - 1, true);
                @out.WriteBits(foundCode, chunk);
            }
            chunk = CalculateChunk(codeTable.Count, true);
            @out.WriteBits(Eod, chunk);
            @out.WriteBits(0, 7);
            @out.Flush();
        }
    }

    static int FindPatternCode(IList<byte[]> codeTable, byte[] pattern) {
        if (pattern.Length == 1) {
            return (sbyte)pattern[0];
        }
        for (int i = 257; i < codeTable.Count; i++) {
            if (JavaCompat.ArrayEquals(codeTable[i], pattern)) {
                return i;
            }
        }
        return -1;
    }

    static IList<byte[]> CreateCodeTable() {
        IList<byte[]> codeTable = new List<byte[]>(4096);
        JavaCompat.AddAll(codeTable, INITIAL_CODE_TABLE);
        return codeTable;
    }

    static readonly IList<byte[]> INITIAL_CODE_TABLE;

    static IList<byte[]> CreateInitialCodeTable() {
        IList<byte[]> codeTable = new List<byte[]>(258);
        for (int i = 0; i < 256; ++i) {
            codeTable.Add(new byte[] { (byte)(i & 255) });
        }
        codeTable.Add(null);
        codeTable.Add(null);
        return codeTable;
    }

    static int CalculateChunk(int tabSize, bool earlyChange) {
        var i = tabSize + (earlyChange ? 1 : 0);
        if (i >= 2048) {
            return 12;
        }
        if (i >= 1024) {
            return 11;
        }
        if (i >= 512) {
            return 10;
        }
        return 9;
    }

    static LZWFilter() {
        LOG = PdfCartonLogger.For(typeof(LZWFilter));
        INITIAL_CODE_TABLE = CreateInitialCodeTable();
    }
}
