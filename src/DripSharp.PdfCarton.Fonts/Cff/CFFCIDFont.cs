// Mechanically translated from: org/apache/fontbox/cff/CFFCIDFont.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CFFCIDFont : CFFFont {
    string registry = null;

    string ordering = null;

    int supplement = default;

    IList<IDictionary<string, object>> fontDictionaries;

    IList<IDictionary<string, object>> privateDictionaries;

    IFDSelect fdSelect = null;

    readonly IDictionary<int, CIDKeyedType2CharString> charStringCache;

    Type2CharStringParser charStringParser;

    readonly PrivateType1CharStringReader reader;

    public virtual string Registry {
        get => this.registry;
        internal set => this.registry = value;
    }

    public virtual string Ordering {
        get => this.ordering;
        internal set => this.ordering = value;
    }

    public virtual int Supplement {
        get => this.supplement;
        internal set => this.supplement = value;
    }

    public virtual IList<IDictionary<string, object>> FontDicts => this.fontDictionaries;

    internal virtual void SetFontDict(IList<IDictionary<string, object>> fontDict) {
        this.fontDictionaries = fontDict;
    }

    public virtual IList<IDictionary<string, object>> PrivDicts => this.privateDictionaries;

    internal virtual void SetPrivDict(IList<IDictionary<string, object>> privDict) {
        this.privateDictionaries = privDict;
    }

    public virtual IFDSelect FdSelect {
        get => this.fdSelect;
        internal set => this.fdSelect = value;
    }

    int GetDefaultWidthX(int gid) {
        var fdArrayIndex = this.fdSelect.GetFDIndex(gid);
        if (fdArrayIndex == -1 || fdArrayIndex >= this.privateDictionaries.Count) {
            return 1000;
        }
        var privDictValue =
            JavaCompat.MapGet(this.privateDictionaries[fdArrayIndex], "defaultWidthX");
        return privDictValue is IConvertible
            ? JavaCompat.NumberIntValue((IConvertible)privDictValue)
            : 1000;
    }

    int GetNominalWidthX(int gid) {
        var fdArrayIndex = this.fdSelect.GetFDIndex(gid);
        if (fdArrayIndex == -1 || fdArrayIndex >= this.privateDictionaries.Count) {
            return 0;
        }
        var privDictValue =
            JavaCompat.MapGet(this.privateDictionaries[fdArrayIndex], "nominalWidthX");
        return privDictValue is IConvertible
            ? JavaCompat.NumberIntValue((IConvertible)privDictValue)
            : 0;
    }

    byte[][] GetLocalSubrIndex(int gid) {
        var fdArrayIndex = this.fdSelect.GetFDIndex(gid);
        if (fdArrayIndex == -1 || fdArrayIndex >= this.privateDictionaries.Count) {
            return null;
        }
        var privDict = this.privateDictionaries[fdArrayIndex];
        return (byte[][])JavaCompat.MapGet(privDict, "Subrs");
    }

    public new virtual CIDKeyedType2CharString GetType2CharString(int cid) {
        try {
            return ReadType2CharString(cid);
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException($"Damaged glyph of CID {cid} in font {Name}", e);
        }
    }

    CIDKeyedType2CharString ReadType2CharString(int cid) {
        var type2 = JavaCompat.MapGet(this.charStringCache, cid);
        if (type2 == null) {
            var gid = Charset.GetGIDForCID(cid);
            var bytes = base.CharStrings[gid];
            if (bytes == null) {
                bytes = base.CharStrings[0];
            }
            var type2seq = Parser.Parse(
                bytes,
                base.globalSubrIndex,
                GetLocalSubrIndex(gid),
                JavaCompat.JavaStringFormat(CultureInfo.InvariantCulture, "%04x", cid)
            );
            type2 = new CIDKeyedType2CharString(
                this.reader,
                Name,
                cid,
                gid,
                type2seq,
                GetDefaultWidthX(gid),
                GetNominalWidthX(gid)
            );
            this.charStringCache[cid] = type2;
        }
        return type2;
    }

    Type2CharStringParser Parser {
        get {
            if (this.charStringParser == null) {
                this.charStringParser = new Type2CharStringParser(Name);
            }
            return this.charStringParser;
        }
    }

    public override Path2D GetPath(string selector) {
        var cid = SelectorToCID(selector);
        return GetType2CharString(cid).Path;
    }

    public override float GetWidth(string selector) {
        var cid = SelectorToCID(selector);
        return GetType2CharString(cid).Width;
    }

    public override bool HasGlyph(string selector) {
        var cid = SelectorToCID(selector);
        return cid != 0;
    }

    int SelectorToCID(string selector) {
        if (!selector.StartsWith("\\", StringComparison.Ordinal)) {
            throw new ArgumentException("Invalid selector");
        }
        return JavaCompat.ParseInt(selector.Substring(1), 10);
    }

    internal class PrivateType1CharStringReader : IType1CharStringReader {
        public virtual Type1CharString GetType1CharString(string name) {
            return this.outer.GetType2CharString(0);
        }

        readonly CFFCIDFont outer;

        internal PrivateType1CharStringReader(CFFCIDFont outer) {
            this.outer = outer;
        }
    }

    protected override Type2CharString __DripSharpCovariantBridgeGetType2CharString(int cid) {
        return GetType2CharString(cid);
    }

    public CFFCIDFont() {
        this.fontDictionaries = Array.Empty<IDictionary<string, object>>();
        this.privateDictionaries = Array.Empty<IDictionary<string, object>>();
        this.charStringCache = new ConcurrentDictionary<int, CIDKeyedType2CharString>();
        this.charStringParser = null;
        this.reader = new PrivateType1CharStringReader(this);
    }
}
