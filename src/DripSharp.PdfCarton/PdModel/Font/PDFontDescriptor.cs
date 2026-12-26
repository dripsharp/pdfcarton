// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDFontDescriptor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class PDFontDescriptor : ICOSObjectable {
    const int FLAG_FIXED_PITCH = 1;

    const int FLAG_SERIF = 2;

    const int FLAG_SYMBOLIC = 4;

    const int FLAG_SCRIPT = 8;

    const int FLAG_NON_SYMBOLIC = 32;

    const int FLAG_ITALIC = 64;

    const int FLAG_ALL_CAP = 65536;

    const int FLAG_SMALL_CAP = 131072;

    const int FLAG_FORCE_BOLD = 262144;

    readonly COSDictionary dic = null;

    float xHeight = float.NegativeInfinity;

    float capHeight = float.NegativeInfinity;

    int flags = -1;

    internal PDFontDescriptor() {
        this.dic = new COSDictionary();
        this.dic.SetItem(COSName.Type, COSName.FontDesc);
    }

    public PDFontDescriptor(COSDictionary desc) {
        this.dic = desc;
    }

    public bool IsFixedPitch {
        get => IsFlagBitOn(FLAG_FIXED_PITCH);
        set => SetFlagBit(FLAG_FIXED_PITCH, value);
    }

    public bool IsSerif {
        get => IsFlagBitOn(FLAG_SERIF);
        set => SetFlagBit(FLAG_SERIF, value);
    }

    public bool IsSymbolic {
        get => IsFlagBitOn(FLAG_SYMBOLIC);
        set => SetFlagBit(FLAG_SYMBOLIC, value);
    }

    public bool IsScript {
        get => IsFlagBitOn(FLAG_SCRIPT);
        set => SetFlagBit(FLAG_SCRIPT, value);
    }

    public bool IsNonSymbolic {
        get => IsFlagBitOn(FLAG_NON_SYMBOLIC);
        set => SetFlagBit(FLAG_NON_SYMBOLIC, value);
    }

    public bool IsItalic {
        get => IsFlagBitOn(FLAG_ITALIC);
        set => SetFlagBit(FLAG_ITALIC, value);
    }

    public bool IsAllCap {
        get => IsFlagBitOn(FLAG_ALL_CAP);
        set => SetFlagBit(FLAG_ALL_CAP, value);
    }

    public bool IsSmallCap {
        get => IsFlagBitOn(FLAG_SMALL_CAP);
        set => SetFlagBit(FLAG_SMALL_CAP, value);
    }

    public bool IsForceBold {
        get => IsFlagBitOn(FLAG_FORCE_BOLD);
        set => SetFlagBit(FLAG_FORCE_BOLD, value);
    }

    bool IsFlagBitOn(int bit) {
        return (Flags & bit) != 0;
    }

    void SetFlagBit(int bit, bool value) {
        var flags = Flags;
        if (value) {
            flags = flags | bit;
        } else {
            flags = flags & ~bit;
        }
        Flags = flags;
    }

    public COSDictionary COSObject => this.dic;

    public string FontName {
        get => this.dic.GetNameAsString(COSName.FontName);
        set {
            COSName name = null;
            if (value != null) {
                name = COSName.GetPDFName(value);
            }
            this.dic.SetItem(COSName.FontName, name);
        }
    }

    public string FontFamily {
        get => this.dic.GetString(COSName.FontFamily);
        set {
            COSString name = null;
            if (value != null) {
                name = new COSString(value);
            }
            this.dic.SetItem(COSName.FontFamily, name);
        }
    }

    public float FontWeight {
        get => this.dic.GetFloat(COSName.FontWeight, 0);
        set => this.dic.SetFloat(COSName.FontWeight, value);
    }

    public string FontStretch {
        get => this.dic.GetNameAsString(COSName.FontStretch);
        set {
            COSName name = null;
            if (value != null) {
                name = COSName.GetPDFName(value);
            }
            this.dic.SetItem(COSName.FontStretch, name);
        }
    }

    public int Flags {
        get {
            if (this.flags == -1) {
                this.flags = this.dic.GetInt(COSName.Flags, 0);
            }
            return this.flags;
        }
        set {
            this.dic.SetInt(COSName.Flags, value);
            this.flags = value;
        }
    }

    public PDRectangle FontBoundingBox {
        get {
            var rect = this.dic.GetCOSArray(COSName.FontBbox);
            PDRectangle retval = null;
            if (rect != null) {
                retval = new PDRectangle(rect);
            }
            return retval;
        }
        set {
            COSArray array = null;
            if (value != null) {
                array = value.COSArray;
            }
            this.dic.SetItem(COSName.FontBbox, array);
        }
    }

    public float ItalicAngle {
        get => this.dic.GetFloat(COSName.ItalicAngle, 0);
        set => this.dic.SetFloat(COSName.ItalicAngle, value);
    }

    public float Ascent {
        get => this.dic.GetFloat(COSName.Ascent, 0);
        set => this.dic.SetFloat(COSName.Ascent, value);
    }

    public float Descent {
        get => this.dic.GetFloat(COSName.Descent, 0);
        set => this.dic.SetFloat(COSName.Descent, value);
    }

    public float Leading {
        get => this.dic.GetFloat(COSName.Leading, 0);
        set => this.dic.SetFloat(COSName.Leading, value);
    }

    public float CapHeight {
        get {
            if (JavaCompat.CompareFloat(this.capHeight, float.NegativeInfinity) == 0) {
                this.capHeight = Math.Abs(this.dic.GetFloat(COSName.CapHeight, 0));
            }
            return this.capHeight;
        }
        set {
            this.dic.SetFloat(COSName.CapHeight, value);
            this.capHeight = value;
        }
    }

    public float XHeight {
        get {
            if (JavaCompat.CompareFloat(this.xHeight, float.NegativeInfinity) == 0) {
                this.xHeight = Math.Abs(this.dic.GetFloat(COSName.Xheight, 0));
            }
            return this.xHeight;
        }
        set {
            this.dic.SetFloat(COSName.Xheight, value);
            this.xHeight = value;
        }
    }

    public float StemV {
        get => this.dic.GetFloat(COSName.StemV, 0);
        set => this.dic.SetFloat(COSName.StemV, value);
    }

    public float StemH {
        get => this.dic.GetFloat(COSName.StemH, 0);
        set => this.dic.SetFloat(COSName.StemH, value);
    }

    public float AverageWidth {
        get => this.dic.GetFloat(COSName.AvgWidth, 0);
        set => this.dic.SetFloat(COSName.AvgWidth, value);
    }

    public float MaxWidth {
        get => this.dic.GetFloat(COSName.MaxWidth, 0);
        set => this.dic.SetFloat(COSName.MaxWidth, value);
    }

    public bool HasWidths =>
        this.dic.ContainsKey(COSName.Widths) || this.dic.ContainsKey(COSName.MissingWidth);

    public bool HasMissingWidth => this.dic.ContainsKey(COSName.MissingWidth);

    public float MissingWidth {
        get => this.dic.GetFloat(COSName.MissingWidth, 0);
        set => this.dic.SetFloat(COSName.MissingWidth, value);
    }

    public string CharSet => this.dic.GetString(COSName.CharSet);

    public void SetCharacterSet(string charSet) {
        COSString name = null;
        if (charSet != null) {
            name = new COSString(charSet);
        }
        this.dic.SetItem(COSName.CharSet, name);
    }

    public PDStream FontFile {
        get {
            var stream = this.dic.GetCOSStream(COSName.FontFile);
            return stream != null ? new PDStream(stream) : (PDStream)null;
        }
        set => this.dic.SetItem(COSName.FontFile, value);
    }

    public PDStream FontFile2 {
        get {
            var stream = this.dic.GetCOSStream(COSName.FontFile2);
            return stream != null ? new PDStream(stream) : (PDStream)null;
        }
        set => this.dic.SetItem(COSName.FontFile2, value);
    }

    public PDStream FontFile3 {
        get {
            var stream = this.dic.GetCOSStream(COSName.FontFile3);
            return stream != null ? new PDStream(stream) : (PDStream)null;
        }
        set => this.dic.SetItem(COSName.FontFile3, value);
    }

    public PDStream CIDSet {
        get {
            var cidSet = this.dic.GetCOSStream(COSName.CidSet);
            return cidSet != null ? new PDStream(cidSet) : (PDStream)null;
        }
        set => this.dic.SetItem(COSName.CidSet, value);
    }

    public PDPanose Panose {
        get {
            var style = this.dic.GetCOSDictionary(COSName.Style);
            if (style != null) {
                var panose = (COSString)style.GetDictionaryObject(COSName.Panose);
                var bytes = panose.GetBytes();
                if (bytes.Length >= PDPanose.Length) {
                    return new PDPanose(bytes);
                }
            }
            return null;
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
