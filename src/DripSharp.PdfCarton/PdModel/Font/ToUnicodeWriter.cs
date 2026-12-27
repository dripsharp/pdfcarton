// Mechanically translated from: org/apache/pdfbox/pdmodel/font/ToUnicodeWriter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

sealed class ToUnicodeWriter {
    readonly IDictionary<int, string> cidToUnicode = new JavaTreeMap<int, string>();

    int wMode = default;

    internal const int MAX_ENTRIES_PER_OPERATOR = 100;

    internal ToUnicodeWriter() {
        this.wMode = 0;
    }

    public void SetWMode(int wMode) {
        this.wMode = wMode;
    }

    public void Add(int cid, string text) {
        if (cid < 0 || cid > 65535) {
            throw new ArgumentException("CID is not valid");
        }
        if (text == null || text.Length == 0) {
            throw new ArgumentException("Text is null or empty");
        }
        this.cidToUnicode[cid] = text;
    }

    public void WriteTo(Stream @out) {
        TextWriter writer = new StreamWriter(@out, JavaStandardCharsets.USASCII);
        WriteLine(writer, "/CIDInit /ProcSet findresource begin");
        WriteLine(writer, "12 dict begin\n");
        WriteLine(writer, "begincmap");
        WriteLine(writer, "/CIDSystemInfo");
        WriteLine(writer, "<< /Registry (Adobe)");
        WriteLine(writer, "/Ordering (UCS)");
        WriteLine(writer, "/Supplement 0");
        WriteLine(writer, ">> def\n");
        WriteLine(writer, "/CMapName /Adobe-Identity-UCS def");
        WriteLine(writer, "/CMapType 2 def\n");
        if (this.wMode != 0) {
            WriteLine(writer, $"/WMode /{this.wMode} def");
        }
        WriteLine(writer, "1 begincodespacerange");
        WriteLine(writer, "<0000> <FFFF>");
        WriteLine(writer, "endcodespacerange\n");
        IList<int> srcFrom = new List<int>();
        IList<int> srcTo = new List<int>();
        IList<string> dstString = new List<string>();
        JavaMapEntry<int, string> prev = null;
        foreach (var next in JavaCompat.MapEntrySet(this.cidToUnicode)) {
            if (AllowCIDToUnicodeRange(prev, next)) {
                srcTo[srcTo.Count - 1] = next.Key;
            } else {
                srcFrom.Add(next.Key);
                srcTo.Add(next.Key);
                dstString.Add(next.Value);
            }
            prev = next;
        }
        var batchCount = JavaCompat.NumberIntValue(
            Math.Ceiling(srcFrom.Count / (double)MAX_ENTRIES_PER_OPERATOR)
        );
        for (int batch = 0; batch < batchCount; batch++) {
            int count = batch == batchCount - 1
                ? srcFrom.Count - MAX_ENTRIES_PER_OPERATOR * batch
                : MAX_ENTRIES_PER_OPERATOR;
            writer.Write($"{count} beginbfrange\n");
            for (int j = 0; j < count; j++) {
                var index = batch * MAX_ENTRIES_PER_OPERATOR + j;
                JavaCompat.WriterWriteCharCode(writer, (int)'<');
                writer.Write(Hex.GetChars((short)srcFrom[index]));
                writer.Write("> ");
                JavaCompat.WriterWriteCharCode(writer, (int)'<');
                writer.Write(Hex.GetChars((short)srcTo[index]));
                writer.Write("> ");
                JavaCompat.WriterWriteCharCode(writer, (int)'<');
                writer.Write(Hex.GetCharsUTF16BE(dstString[index]));
                writer.Write(">\n");
            }
            WriteLine(writer, "endbfrange\n");
        }
        WriteLine(writer, "endcmap");
        WriteLine(writer, "CMapName currentdict /CMap defineresource pop");
        WriteLine(writer, "end");
        WriteLine(writer, "end");
        writer.Flush();
    }

    void WriteLine(TextWriter writer, string text) {
        writer.Write(text);
        JavaCompat.WriterWriteCharCode(writer, (int)'\n');
    }

    internal static bool AllowCIDToUnicodeRange(
        JavaMapEntry<int, string> prev,
        JavaMapEntry<int, string> next
    ) {
        if (prev == null || next == null) {
            return false;
        }
        return AllowCodeRange(prev.Key, next.Key) && AllowDestinationRange(prev.Value, next.Value);
    }

    internal static bool AllowCodeRange(int prev, int next) {
        if (prev + 1 != next) {
            return false;
        }
        var prevH = (prev >> 8) & 255;
        var prevL = prev & 255;
        var nextH = (next >> 8) & 255;
        var nextL = next & 255;
        return prevH == nextH && prevL < nextL;
    }

    internal static bool AllowDestinationRange(string prev, string next) {
        if (prev.Length == 0 || next.Length == 0) {
            return false;
        }
        var prevCode = JavaCompat.CodePointAt(prev, 0);
        var nextCode = JavaCompat.CodePointAt(next, 0);
        return AllowCodeRange(prevCode, nextCode)
            && JavaCompat.StringCodePointCount(prev, 0, prev.Length) == 1;
    }
}
