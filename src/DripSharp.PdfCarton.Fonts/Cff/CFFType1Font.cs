// Mechanically translated from: org/apache/fontbox/cff/CFFType1Font.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Encodings;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CFFType1Font : CFFFont, IEncodedFont {
    readonly IDictionary<string, object> privateDict;

    CFFEncoding encoding = null;

    readonly IDictionary<int, Type2CharString> charStringCache;

    readonly PrivateType1CharStringReader reader;

    Type2CharStringParser charStringParser;

    int defaultWidthX;

    int nominalWidthX;

    byte[][] localSubrIndex = null;

    internal class PrivateType1CharStringReader : IType1CharStringReader {
        public virtual Type1CharString GetType1CharString(string name) {
            return this.outer.GetType1CharString(name);
        }

        readonly CFFType1Font outer;

        internal PrivateType1CharStringReader(CFFType1Font outer) {
            this.outer = outer;
        }
    }

    public override Path2D GetPath(string name) {
        return GetType1CharString(name).Path;
    }

    public override float GetWidth(string name) {
        return GetType1CharString(name).Width;
    }

    public override bool HasGlyph(string name) {
        return NameToGID(name) != 0;
    }

    public virtual Type1CharString GetType1CharString(string name) {
        var gid = NameToGID(name);
        return GetType2CharString(gid, name);
    }

    public virtual int NameToGID(string name) {
        var sid = Charset.GetSID(name);
        return Charset.GetGIDForSID(sid);
    }

    public override Type2CharString GetType2CharString(int gid) {
        var name = $"GID+{gid}";
        return GetType2CharString(gid, name);
    }

    Type2CharString GetType2CharString(int gid, string name) {
        try {
            return ReadType2CharString(gid, name);
        } catch (Exception e) when (ExceptionFilters.ShouldWrap(e)) {
            throw new IOException($"Damaged glyph {name} in font {Name}", e);
        }
    }

    Type2CharString ReadType2CharString(int gid, string name) {
        var type2 = JavaCompat.MapGet(this.charStringCache, gid);
        if (type2 == null) {
            byte[] bytes = null;
            if (gid < this.CharStrings.Length) {
                bytes = base.CharStrings[gid];
            }
            if (bytes == null) {
                bytes = base.CharStrings[0];
            }
            var type2seq = Parser.Parse(bytes, base.globalSubrIndex, LocalSubrIndex, name);
            type2 = new Type2CharString(
                this.reader,
                Name,
                name,
                gid,
                type2seq,
                DefaultWidthX,
                NominalWidthX
            );
            this.charStringCache[gid] = type2;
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

    public virtual IDictionary<string, object> PrivateDict => this.privateDict;

    internal virtual void AddToPrivateDict(string name, object value) {
        if (value != null) {
            this.privateDict[name] = value;
        }
    }

    public virtual CFFEncoding Encoding {
        get => this.encoding;
        internal set => this.encoding = value;
    }

    byte[][] LocalSubrIndex {
        get {
            if (this.localSubrIndex == null) {
                this.localSubrIndex = (byte[][])JavaCompat.MapGet(this.privateDict, "Subrs");
            }
            return this.localSubrIndex;
        }
    }

    object GetProperty(string name) {
        var topDictValue = JavaCompat.MapGet(base.topDict, name);
        if (topDictValue != null) {
            return topDictValue;
        }
        return JavaCompat.MapGet(this.privateDict, name);
    }

    int DefaultWidthX {
        get {
            if (this.defaultWidthX == int.MinValue) {
                var num = (IConvertible)GetProperty("defaultWidthX");
                this.defaultWidthX = num != null ? JavaCompat.NumberIntValue(num) : 1000;
            }
            return this.defaultWidthX;
        }
    }

    int NominalWidthX {
        get {
            if (this.nominalWidthX == int.MinValue) {
                var num = (IConvertible)GetProperty("nominalWidthX");
                this.nominalWidthX = num != null ? JavaCompat.NumberIntValue(num) : 0;
            }
            return this.nominalWidthX;
        }
    }

    protected override Type2CharString __DripSharpCovariantBridgeGetType2CharString(int gid) {
        return GetType2CharString(gid);
    }

    Encoding IEncodedFont.Encoding => Encoding;

    public CFFType1Font() {
        this.privateDict = new JavaLinkedHashMap<string, object>();
        this.charStringCache = new ConcurrentDictionary<int, Type2CharString>();
        this.reader = new PrivateType1CharStringReader(this);
        this.charStringParser = null;
        this.defaultWidthX = int.MinValue;
        this.nominalWidthX = int.MinValue;
    }
}
