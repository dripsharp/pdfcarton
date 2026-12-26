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

    // Codes have at most 12 bits.
    const int MaxCodes = 4096;

    const int FirstFreeCode = 258;

    static void DoLZWDecode(Stream encoded, Stream decoded, bool earlyChange) {
        // Each code stands for the bytes of an earlier code plus one more, so a table of
        // links does without an array per code.
        var prefixes = new ushort[MaxCodes];
        var suffixes = new byte[MaxCodes];
        var firstBytes = new byte[MaxCodes];
        var lengths = new ushort[MaxCodes];
        for (int i = 0; i < 256; i++) {
            suffixes[i] = (byte)i;
            firstBytes[i] = (byte)i;
            lengths[i] = 1;
        }
        var output = new byte[MaxCodes];
        // Grows past the last code if the clear code is missing.
        int count = FirstFreeCode;
        int chunk = 9;
        int prev = -1;
        var @in = new ImageInputStream(encoded);
        int code;
        try {
            while ((code = (int)@in.ReadBits(chunk)) != Eod) {
                if (code == ClearTable) {
                    chunk = 9;
                    count = FirstFreeCode;
                    prev = -1;
                    continue;
                }
                if (code > count || (code == count && prev < 0)) {
                    throw new EndOfStreamException($"Invalid LZW code: {code}");
                }
                if (prev >= 0) {
                    if (count < MaxCodes) {
                        prefixes[count] = (ushort)prev;
                        // The code can be the one being added. It then ends as it starts.
                        suffixes[count] = firstBytes[code == count ? prev : code];
                        firstBytes[count] = firstBytes[prev];
                        lengths[count] = (ushort)(lengths[prev] + 1);
                    }
                    count++;
                }
                int length = lengths[code];
                for (int i = length - 1, link = code; i >= 0; i--) {
                    output[i] = suffixes[link];
                    link = prefixes[link];
                }
                decoded.Write(output, 0, length);
                prev = code;
                chunk = CalculateChunk(count, earlyChange);
            }
        } catch (EndOfStreamException ex) {
            LOG.LogWarning(ex, "Premature EOF in LZW stream, EOD code missing");
        }
        decoded.Flush();
    }

    public override void Encode(Stream rawData, Stream encoded, COSDictionary parameters) {
        // The code for the bytes of a code plus one more.
        var codes = new Dictionary<(int Prefix, byte Next), int>();
        int count = FirstFreeCode;
        int chunk = 9;
        using (var @out = new ImageOutputStream(encoded)) {
            @out.WriteBits(ClearTable, chunk);
            int foundCode = -1;
            int r;
            while ((r = JavaCompat.InputStreamRead(rawData)) != -1) {
                var by = (byte)r;
                if (foundCode == -1) {
                    foundCode = by;
                } else if (codes.TryGetValue((foundCode, by), out var longerCode)) {
                    foundCode = longerCode;
                } else {
                    chunk = CalculateChunk(count - 1, true);
                    @out.WriteBits(foundCode, chunk);
                    codes.Add((foundCode, by), count++);
                    if (count == MaxCodes) {
                        @out.WriteBits(ClearTable, chunk);
                        codes.Clear();
                        count = FirstFreeCode;
                    }
                    foundCode = by;
                }
            }
            if (foundCode != -1) {
                chunk = CalculateChunk(count - 1, true);
                @out.WriteBits(foundCode, chunk);
            }
            chunk = CalculateChunk(count, true);
            @out.WriteBits(Eod, chunk);
            @out.WriteBits(0, 7);
            @out.Flush();
        }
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
    }
}
