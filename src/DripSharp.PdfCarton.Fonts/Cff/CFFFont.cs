// Mechanically translated from: org/apache/fontbox/cff/CFFFont.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public abstract class CFFFont : IFontBoxFont {
    string fontName = null;

    ICFFCharset charset = null;

    CFFParser.IByteSource source = null;

    protected internal readonly IDictionary<string, object> topDict =
        new JavaLinkedHashMap<string, object>();

    protected internal byte[][] CharStrings = null;

    protected internal byte[][] globalSubrIndex = null;

    public virtual string Name {
        get => this.fontName;
        internal set => this.fontName = value;
    }

    public virtual void AddValueToTopDict(string name, object value) {
        if (value != null) {
            this.topDict[name] = value;
        }
    }

    public virtual IDictionary<string, object> TopDict => this.topDict;

    public virtual IList<IConvertible> FontMatrix =>
        JavaCompat.CastList<IConvertible>(JavaCompat.MapGet(this.topDict, "FontMatrix"));

    public virtual BoundingBox FontBBox {
        get {
            var numbers =
                JavaCompat.CastList<IConvertible>(JavaCompat.MapGet(this.topDict, "FontBBox"));
            if (numbers.Count < 4) {
                throw new IOException(
                    $"FontBBox must have 4 numbers, but is {JavaCompat.StringValueOf(numbers)}"
                );
            }
            return new BoundingBox(numbers);
        }
    }

    public virtual ICFFCharset Charset {
        get => this.charset;
        internal set => this.charset = value;
    }

    public IList<byte[]> CharStringBytes => JavaCompat.AsList(this.CharStrings);

    internal void SetData(CFFParser.IByteSource source) {
        this.source = source;
    }

    public virtual byte[] Data => this.source.GetBytes();

    public virtual int NumCharStrings => this.CharStrings.Length;

    internal virtual void SetGlobalSubrIndex(byte[][] globalSubrIndexValue) {
        this.globalSubrIndex = globalSubrIndexValue;
    }

    public virtual IList<byte[]> GlobalSubrIndex => JavaCompat.AsList(this.globalSubrIndex);

    public virtual Type2CharString GetType2CharString(int cidOrGid) {
        return __DripSharpCovariantBridgeGetType2CharString(cidOrGid);
    }

    public override string ToString() {
        return $"{((object)this).GetType().Name}[name={this.fontName}, topDict={JavaCompat.StringValueOf(this.topDict)}, charset={JavaCompat.StringValueOf(this.charset)}, charStrings={JavaCompat.DeepArrayString(this.CharStrings)}]";
    }

    protected abstract Type2CharString __DripSharpCovariantBridgeGetType2CharString(int cidOrGid);

    public abstract Path2D GetPath(string name);

    public abstract float GetWidth(string name);

    public abstract bool HasGlyph(string name);

    public CFFFont() { }
}
