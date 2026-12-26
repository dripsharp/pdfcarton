// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDSimpleFont.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public abstract class PDSimpleFont : PDFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDSimpleFont));

    protected internal Encoding encoding = null;

    protected internal GlyphList glyphList = null;

    bool? isSymbolic = null;

    readonly ISet<int> noUnicode;

    internal PDSimpleFont() {
        this.noUnicode = new HashSet<int>();
    }

    internal PDSimpleFont(Standard14Fonts.FontName baseFont) : base(baseFont) {
        this.noUnicode = new HashSet<int>();

        AssignGlyphList(baseFont);
    }

    internal PDSimpleFont(COSDictionary fontDictionary) : base(fontDictionary) {
        this.noUnicode = new HashSet<int>();
    }

    protected internal virtual void ReadEncoding() {
        var encodingBase = base.Dict.GetDictionaryObject(COSName.Encoding);
        if (encodingBase is COSName) {
            var encodingName = (COSName)encodingBase;
            if (Standard14Fonts.FontName.ZapfDingbats.Name == Name && !IsEmbedded) {
                this.encoding = ZapfDingbatsEncoding.Instance;
            } else {
                this.encoding = Encoding.GetInstance(encodingName);
                if (this.encoding == null) {
                    LOG.LogWarning("Unknown encoding: {EncodingNameValue}", encodingName.Value);
                    this.encoding = ReadEncodingFromFont();
                }
            }
        } else {
            if (encodingBase is COSDictionary) {
                var encodingDict = (COSDictionary)encodingBase;
                Encoding builtIn = null;
                var symbolic = SymbolicFlag;
                var baseEncoding = encodingDict.GetCOSName(COSName.BaseEncoding);
                var hasValidBaseEncoding =
                    baseEncoding != null && Encoding.GetInstance(baseEncoding) != null;
                if (!hasValidBaseEncoding && JavaCompat.Equals(true, symbolic)) {
                    builtIn = ReadEncodingFromFont();
                }
                if (symbolic == null) {
                    symbolic = false;
                }
                this.encoding = new DictionaryEncoding(encodingDict, !symbolic.Value, builtIn);
            } else {
                this.encoding = ReadEncodingFromFont();
            }
        }
        var standard14Name = Standard14Fonts.GetMappedFontName(Name);
        AssignGlyphList(standard14Name);
    }

    protected internal abstract Encoding ReadEncodingFromFont();

    public virtual Encoding Encoding => this.encoding;

    public virtual GlyphList GlyphList => this.glyphList;

    public bool IsSymbolic {
        get {
            if (this.isSymbolic == null) {
                var result = IsFontSymbolic;
                if (result != null) {
                    this.isSymbolic = result;
                } else {
                    this.isSymbolic = true;
                }
            }
            return JavaCompat.UnboxObject<bool>(this.isSymbolic);
        }
    }

    protected internal virtual bool? IsFontSymbolic {
        get {
            var result = SymbolicFlag;
            if (result != null) {
                return result;
            } else {
                if (IsStandard14) {
                    var mappedName = Standard14Fonts.GetMappedFontName(Name);
                    return mappedName == Standard14Fonts.FontName.Symbol
                        || mappedName == Standard14Fonts.FontName.ZapfDingbats;
                } else {
                    if (this.encoding == null) {
                        if (this is not PDTrueTypeFont) {
                            throw new InvalidOperationException(
                                "PDFBox bug: encoding should not be null!"
                            );
                        }
                        return true;
                    } else {
                        if (this.encoding is WinAnsiEncoding
                            || this.encoding is MacRomanEncoding
                            || this.encoding is StandardEncoding
                        ) {
                            return false;
                        } else {
                            if (this.encoding is DictionaryEncoding) {
                                foreach (var name in ((DictionaryEncoding)this.encoding).Differences.Values) {
                                    if (".notdef" == name) { } else {
                                        if (!(WinAnsiEncoding.Instance.Contains(name)
                                            && MacRomanEncoding.Instance.Contains(name)
                                            && StandardEncoding.Instance.Contains(name)
                                        )) {
                                            return true;
                                        }
                                    }
                                }
                                return false;
                            } else {
                                return null;
                            }
                        }
                    }
                }
            }
        }
    }

    protected internal bool? SymbolicFlag {
        get {
            if (FontDescriptor != null) {
                return FontDescriptor.IsSymbolic;
            }
            return null;
        }
    }

    public override string ToUnicode(int code) {
        return ToUnicode(code, GlyphList.AdobeGlyphList);
    }

    public override string ToUnicode(int code, GlyphList customGlyphList) {
        GlyphList unicodeGlyphList;
        if (this.glyphList == GlyphList.AdobeGlyphList) {
            unicodeGlyphList = customGlyphList;
        } else {
            unicodeGlyphList = this.glyphList;
        }
        var unicode = base.ToUnicode(code);
        if (unicode != null) {
            return unicode;
        }
        string name = null;
        if (this.encoding != null) {
            name = this.encoding.GetName(code);
            unicode = unicodeGlyphList.ToUnicode(name);
            if (unicode != null) {
                return unicode;
            }
        }
        if (LOG.IsEnabled(LogLevel.Warning) && !this.noUnicode.Contains(code)) {
            this.noUnicode.Add(code);
            if (name != null) {
                LOG.LogWarning(
                    "No Unicode mapping for {Name} ({Code}) in font {Name2}",
                    name,
                    code,
                    Name
                );
            } else {
                LOG.LogWarning(
                    "No Unicode mapping for character code {Code} in font {Name}",
                    code,
                    Name
                );
            }
        }
        return null;
    }

    public override bool IsVertical => false;

    protected internal override float GetStandard14Width(int code) {
        if (Standard14AFM != null) {
            var nameInAFM = Encoding.GetName(code);
            if (".notdef" == nameInAFM) {
                return 250.0F;
            }
            if ("nbspace" == nameInAFM) {
                nameInAFM = "space";
            } else {
                if ("sfthyphen" == nameInAFM) {
                    nameInAFM = "hyphen";
                }
            }
            return Standard14AFM.GetCharacterWidth(nameInAFM);
        }
        throw new InvalidOperationException("No AFM");
    }

    public override bool IsStandard14 {
        get {
            if (Encoding is DictionaryEncoding) {
                var dictionary = (DictionaryEncoding)Encoding;
                if (dictionary.Differences.Count > 0) {
                    var baseEncoding = dictionary.BaseEncoding;
                    foreach (var entry in JavaCompat.MapEntrySet(dictionary.Differences)) {
                        if (entry.Value != baseEncoding.GetName(entry.Key)) {
                            return false;
                        }
                    }
                }
            }
            return base.IsStandard14;
        }
    }

    protected internal virtual bool IsNonZeroBoundingBox(PDRectangle bbox) {
        return bbox != null
            && (JavaCompat.CompareFloat(bbox.LowerLeftX, 0) != 0
                || JavaCompat.CompareFloat(bbox.LowerLeftY, 0) != 0
                || JavaCompat.CompareFloat(bbox.UpperRightX, 0) != 0
                || JavaCompat.CompareFloat(bbox.UpperRightY, 0) != 0
            );
    }

    public abstract Path2D GetPath(string name);

    public abstract bool HasGlyph(string name);

    public abstract IFontBoxFont FontBoxFont { get; }

    public override void AddToSubset(int codePoint) {
        throw new NotSupportedException();
    }

    public override void Subset() {
        throw new NotSupportedException();
    }

    public override bool WillBeSubset => false;

    public override bool HasExplicitWidth(int code) {
        if (base.Dict.ContainsKey(COSName.Widths)) {
            var firstChar = base.Dict.GetInt(COSName.FirstChar, -1);
            if (code >= firstChar && code - firstChar < Widths.Count) {
                return true;
            }
        }
        return false;
    }

    void AssignGlyphList(Standard14Fonts.FontName fontName) {
        if (Standard14Fonts.FontName.ZapfDingbats == fontName) {
            this.glyphList = GlyphList.ZapfDingbats;
        } else {
            this.glyphList = GlyphList.AdobeGlyphList;
        }
    }
}
