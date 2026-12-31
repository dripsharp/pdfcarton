// Mechanically translated from: org/apache/fontbox/cmap/CMap.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class CMap {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(CMap));

    int wmode = 0;

    string cmapName = null;

    string cmapVersion = null;

    int cmapType = -1;

    string registry = null;

    string ordering = null;

    int supplement = 0;

    int minCodeLength = 4;

    int maxCodeLength = default;

    int minCidLength = 4;

    int maxCidLength = 0;

    readonly IList<CodespaceRange> codespaceRanges = new List<CodespaceRange>();

    readonly CodeTable charToUnicodeOneByte = new CodeTable();

    readonly CodeTable charToUnicodeTwoBytes = new CodeTable();

    readonly IDictionary<int, string> charToUnicodeMoreBytes = JavaCompat.NewJavaDictionary<int, string>();

    readonly IDictionary<int, IDictionary<int, int>> codeToCid =
        JavaCompat.NewJavaDictionary<int, IDictionary<int, int>>();

    readonly IList<CIDRange> codeToCidRanges = new List<CIDRange>();

    // Every code given a string, in that order, as runs of codes next to each other.
    readonly List<CodeRun> codeRuns = new List<CodeRun>();

    // Few documents ask for the codes of a string, and a map of every two-byte code is
    // common, so this one is made from codeRuns when it is first needed. A cached CMap
    // is read by several threads.
    volatile IDictionary<string, byte[]> unicodeToByteCodes;

    const string SPACE = " ";

    int spaceMapping = -1;

    internal CMap() { }

    public virtual bool HasCIDMappings => this.codeToCid.Count > 0 || this.codeToCidRanges.Count > 0;

    public virtual bool HasUnicodeMappings => this.codeRuns.Count > 0;

    public virtual string ToUnicode(int code) {
        string unicode = code < 256 ? ToUnicode(code, 1) : (string)null;
        if (unicode == null) {
            if (code <= 65535) {
                return ToUnicode(code, 2);
            }
            if (code <= 16777215) {
                return ToUnicode(code, 3);
            }
            return ToUnicode(code, 4);
        }
        return unicode;
    }

    public virtual string ToUnicode(int code, int length) {
        if (length == 1) {
            return this.charToUnicodeOneByte.Get(code);
        }
        if (length == 2) {
            return this.charToUnicodeTwoBytes.Get(code);
        }
        return JavaCompat.MapGet(this.charToUnicodeMoreBytes, code);
    }

    public virtual string ToUnicode(byte[] code) {
        return ToUnicode(ToInt(code), code.Length);
    }

    public virtual int ReadCode(Stream @in) {
        if (this.maxCodeLength == 0) {
            throw new IOException($"CMap {this.cmapName} has no codespace ranges");
        }
        var bytes = new byte[this.maxCodeLength];
        JavaCompat.InputStreamRead(@in, bytes, 0, this.minCodeLength);
        JavaCompat.InputStreamMark(@in, this.maxCodeLength);
        for (int i = this.minCodeLength - 1; i < this.maxCodeLength; i++) {
            var byteCount = i + 1;
            if (IsInCodespace(bytes, byteCount)) {
                return ToInt(bytes, byteCount);
            }
            if (byteCount < this.maxCodeLength) {
                bytes[byteCount] = (byte)JavaCompat.InputStreamRead(@in);
            }
        }
        if (LOG.IsEnabled(LogLevel.Warning)) {
            var sb = new StringBuilder();
            for (int i = 0; i < this.maxCodeLength; ++i) {
                sb.Append(
                    JavaCompat.JavaStringFormat("0x%02X (%04o) ", (sbyte)bytes[i], (sbyte)bytes[i])
                );
            }
            LOG.LogWarning(
                "Invalid character code sequence {Sb}in CMap {CmapName}",
                sb,
                this.cmapName
            );
        }
        if (JavaCompat.InputStreamMarkSupported(@in)) {
            JavaCompat.InputStreamReset(@in);
        } else {
            LOG.LogWarning(
                "mark() and reset() not supported, {Value} bytes have been skipped",
                this.maxCodeLength - 1
            );
        }
        return ToInt(bytes, this.minCodeLength);
    }

    bool IsInCodespace(byte[] bytes, int byteCount) {
        for (int i = 0; i < this.codespaceRanges.Count; i++) {
            if (this.codespaceRanges[i].IsFullMatch(bytes, byteCount)) {
                return true;
            }
        }
        return false;
    }

    internal static int ToInt(byte[] data) {
        return ToInt(data, data.Length);
    }

    static int ToInt(byte[] data, int dataLen) {
        int code = 0;
        for (int i = 0; i < dataLen; ++i) {
            code <<= 8;
            code |= (int)data[i];
        }
        return code;
    }

    public virtual int ToCID(byte[] code) {
        if (!HasCIDMappings || code.Length < this.minCidLength || code.Length > this.maxCidLength) {
            return 0;
        }
        int? cid = null;
        var codeToCidMap = JavaCompat.MapGet(this.codeToCid, code.Length);
        if (codeToCidMap != null) {
            cid = JavaCompat.MapGetNullable(codeToCidMap, ToInt(code));
        }
        return cid != null ? cid.Value : ToCIDFromRanges(code);
    }

    public virtual int ToCID(int code) {
        if (!HasCIDMappings) {
            return 0;
        }
        int cid = 0;
        var length = this.minCidLength;
        while (cid == 0 && length <= this.maxCidLength) {
            cid = ToCID(code, length++);
        }
        return cid;
    }

    public virtual int ToCID(int code, int length) {
        if (!HasCIDMappings || length < this.minCidLength || length > this.maxCidLength) {
            return 0;
        }
        int? cid = null;
        var codeToCidMap = JavaCompat.MapGet(this.codeToCid, length);
        if (codeToCidMap != null) {
            cid = JavaCompat.MapGetNullable(codeToCidMap, code);
        }
        return cid != null ? cid.Value : ToCIDFromRanges(code, length);
    }

    int ToCIDFromRanges(int code, int length) {
        foreach (var range in this.codeToCidRanges) {
            var ch = range.Map(code, length);
            if (ch != -1) {
                return ch;
            }
        }
        return 0;
    }

    int ToCIDFromRanges(byte[] code) {
        foreach (var range in this.codeToCidRanges) {
            var ch = range.Map(code);
            if (ch != -1) {
                return ch;
            }
        }
        return 0;
    }

    internal virtual void AddCharMapping(byte[] codes, string unicode) {
        if (codes.Length >= 1 && codes.Length <= 4) {
            var code = ToInt(codes);
            AddCode(code, codes.Length, unicode);
            var known = this.unicodeToByteCodes;
            if (known != null) {
                known[unicode] = CMapStrings.ToBytes(code, codes.Length);
            }
        } else {
            LOG.LogWarning("Mappings with more than 4 bytes aren't supported yet");
        }
        if (SPACE == unicode) {
            this.spaceMapping = ToInt(codes);
        }
    }

    void AddCode(int code, int length, string unicode) {
        var earlier = ToUnicode(code, length);
        if (earlier != null && earlier != unicode) {
            // The earlier string keeps its code, which codeRuns could no longer tell.
            GetUnicodeToByteCodes();
        }
        if (length == 1) {
            this.charToUnicodeOneByte.Put(code, unicode);
        } else {
            if (length == 2) {
                this.charToUnicodeTwoBytes.Put(code, unicode);
            } else {
                this.charToUnicodeMoreBytes[code] = unicode;
            }
        }
        var last = this.codeRuns.Count - 1;
        if (last >= 0 && this.codeRuns[last].IsFollowedBy(code, length)) {
            this.codeRuns[last] =
                new CodeRun(this.codeRuns[last].Start, this.codeRuns[last].Count + 1, length);
        } else {
            this.codeRuns.Add(new CodeRun(code, 1, length));
        }
    }

    IDictionary<string, byte[]> GetUnicodeToByteCodes() {
        var map = this.unicodeToByteCodes;
        if (map == null) {
            map = JavaCompat.NewJavaDictionary<string, byte[]>();
            foreach (var run in this.codeRuns) {
                for (int i = 0; i < run.Count; i++) {
                    var code = run.Start + i;
                    map[ToUnicode(code, run.Length)] = CMapStrings.ToBytes(code, run.Length);
                }
            }
            this.unicodeToByteCodes = map;
        }
        return map;
    }

    // The codes of this length with a string, in the order they first got one.
    IEnumerable<int> GetCodes(int length) {
        var seen = new HashSet<int>();
        foreach (var run in this.codeRuns) {
            for (int i = 0; run.Length == length && i < run.Count; i++) {
                if (seen.Add(run.Start + i)) {
                    yield return run.Start + i;
                }
            }
        }
    }

    public virtual byte[] GetCodesFromUnicode(string unicode) {
        return JavaCompat.MapGet(GetUnicodeToByteCodes(), unicode);
    }

    internal virtual void AddCIDMapping(byte[] code, int cid) {
        var codeToCidMap = JavaCompat.MapGet(this.codeToCid, code.Length);
        if (codeToCidMap == null) {
            codeToCidMap = JavaCompat.NewJavaDictionary<int, int>();
            this.codeToCid[code.Length] = codeToCidMap;
            this.minCidLength = Math.Min(this.minCidLength, code.Length);
            this.maxCidLength = Math.Max(this.maxCidLength, code.Length);
        }
        codeToCidMap[ToInt(code)] = cid;
    }

    internal virtual void AddCIDRange(byte[] from, byte[] to, int cid) {
        AddCIDRange(this.codeToCidRanges, ToInt(from), ToInt(to), cid, from.Length);
    }

    void AddCIDRange(IList<CIDRange> cidRanges, int from, int to, int cid, int length) {
        CIDRange lastRange = null;
        if (cidRanges.Count > 0) {
            lastRange = cidRanges[cidRanges.Count - 1];
        }
        if (lastRange == null || !lastRange.Extend(from, to, cid, length)) {
            cidRanges.Add(new CIDRange(from, to, cid, length));
            this.minCidLength = Math.Min(this.minCidLength, length);
            this.maxCidLength = Math.Max(this.maxCidLength, length);
        }
    }

    internal virtual void AddCodespaceRange(CodespaceRange range) {
        if (range.CodeLength == 0) {
            LOG.LogWarning("Codespace range of codes without bytes is ignored");
            return;
        }
        this.codespaceRanges.Add(range);
        this.maxCodeLength = Math.Max(this.maxCodeLength, range.CodeLength);
        this.minCodeLength = Math.Min(this.minCodeLength, range.CodeLength);
    }

    internal virtual void UseCmap(CMap cmap) {
        JavaCompat.ForEach(cmap.codespaceRanges, AddCodespaceRange);
        if (cmap.HasUnicodeMappings) {
            UseStrings(cmap);
        }
        JavaCompat.ForEach(
            cmap.codeToCid,
            (key, value) => {
                var existingMapping = JavaCompat.MapPutIfAbsent(this.codeToCid, key, value);
                if (existingMapping != null) {
                    JavaCompat.MapPutAll(
                        existingMapping,
                        JavaCompat.CastDictionary<int, int>(value)
                    );
                }
            }
        );
        JavaCompat.AddAll(this.codeToCidRanges, cmap.codeToCidRanges);
        this.maxCodeLength = Math.Max(this.maxCodeLength, cmap.maxCodeLength);
        this.minCodeLength = Math.Min(this.minCodeLength, cmap.minCodeLength);
        this.maxCidLength = Math.Max(this.maxCidLength, cmap.maxCidLength);
        this.minCidLength = Math.Min(this.minCidLength, cmap.minCidLength);
    }

    void UseStrings(CMap cmap) {
        var known = GetUnicodeToByteCodes();
        foreach (var code in cmap.GetCodes(1)) {
            var unicode = cmap.ToUnicode(code, 1);
            AddCode(code, 1, unicode);
            known[unicode] = new byte[] { (byte)(code % 255) };
        }
        foreach (var code in cmap.GetCodes(2)) {
            var unicode = cmap.ToUnicode(code, 2);
            AddCode(code, 2, unicode);
            known[unicode] = new byte[] { (byte)(code >> 8), (byte)code };
        }
        foreach (var mapping in cmap.charToUnicodeMoreBytes) {
            int length = mapping.Key <= 16777215 ? 3 : 4;
            AddCode(mapping.Key, length, mapping.Value);
            known[mapping.Value] = CMapStrings.ToBytes(mapping.Key, length);
        }
    }

    readonly struct CodeRun {
        internal readonly int Start;

        internal readonly int Count;

        // The bytes of each code.
        internal readonly int Length;

        internal CodeRun(int start, int count, int length) {
            this.Start = start;
            this.Count = count;
            this.Length = length;
        }

        internal bool IsFollowedBy(int code, int length) {
            return length == this.Length && code == this.Start + this.Count;
        }
    }

    // The strings of codes of one or two bytes, in pages of 64 codes made when used.
    sealed class CodeTable {
        string[][] pages = Array.Empty<string[]>();

        internal string Get(int code) {
            var page = code >> 6;
            if (page < 0 || page >= this.pages.Length) {
                return null;
            }
            var strings = this.pages[page];
            return strings == null ? null : strings[code & 63];
        }

        internal void Put(int code, string unicode) {
            var page = code >> 6;
            if (page >= this.pages.Length) {
                Array.Resize(
                    ref this.pages,
                    Math.Max(page + 1, Math.Min(1024, this.pages.Length * 2))
                );
            }
            (this.pages[page] ??= new string[64])[code & 63] = unicode;
        }
    }

    public virtual int WMode {
        get => this.wmode;
        set => this.wmode = value;
    }

    public virtual string Name {
        get => this.cmapName;
        set => this.cmapName = value;
    }

    public virtual string Version {
        get => this.cmapVersion;
        set => this.cmapVersion = value;
    }

    public virtual int Type {
        get => this.cmapType;
        set => this.cmapType = value;
    }

    public virtual string Registry {
        get => this.registry;
        set => this.registry = value;
    }

    public virtual string Ordering {
        get => this.ordering;
        set => this.ordering = value;
    }

    public virtual int Supplement {
        get => this.supplement;
        set => this.supplement = value;
    }

    public virtual int SpaceMapping => this.spaceMapping;

    public override string ToString() {
        return this.cmapName;
    }
}
