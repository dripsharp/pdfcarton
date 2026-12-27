// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDType1FontEmbedder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Afm;
using DripSharp.PdfCarton.Fonts.Pfb;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

class PDType1FontEmbedder {
    readonly Encodings.Encoding fontEncoding = null;

    readonly Type1Font type1 = null;

    internal PDType1FontEmbedder(
        PDDocument doc,
        COSDictionary dict,
        Stream pfbStream,
        Encodings.Encoding encoding
    ) {
        dict.SetItem(COSName.Subtype, COSName.Type1);
        var pfbBytes = IOUtils.ToByteArray(pfbStream);
        var pfbParser = new PfbParser(pfbBytes);
        this.type1 = Type1Font.CreateWithPFB(pfbBytes);
        if (encoding == null) {
            this.fontEncoding = Type1Encoding.FromFontBox(this.type1.Encoding);
        } else {
            this.fontEncoding = encoding;
        }
        var fd = BuildFontDescriptor(this.type1);
        var fontStream = new PDStream(doc, pfbParser.GetInputStream(), COSName.FlateDecode);
        for (int i = 0; i < pfbParser.Lengths.Length; i++) {
            fontStream.COSObject.SetInt($"Length{i + 1}", pfbParser.Lengths[i]);
        }
        fd.FontFile = fontStream;
        dict.SetItem(COSName.FontDesc, fd);
        dict.SetName(COSName.BaseFont, this.type1.Name);
        IList<int> widths = new List<int>(256);
        for (int code = 0; code <= 255; code++) {
            var name = this.fontEncoding.GetName(code);
            var width = JavaCompat.MathRoundFloat(this.type1.GetWidth(name));
            widths.Add(width);
        }
        dict.SetInt(COSName.FirstChar, 0);
        dict.SetInt(COSName.LastChar, 255);
        dict.SetItem(COSName.Widths, COSArray.OfCOSIntegers(widths));
        dict.SetItem(COSName.Encoding, encoding);
    }

    internal static PDFontDescriptor BuildFontDescriptor(Type1Font type1) {
        var isSymbolic = type1.Encoding is Fonts.Encodings.BuiltInEncoding;
        var bbox = type1.FontBBox;
        var fd = new PDFontDescriptor();
        fd.FontName = type1.Name;
        fd.FontFamily = type1.FamilyName;
        fd.IsNonSymbolic = !isSymbolic;
        fd.IsSymbolic = isSymbolic;
        fd.FontBoundingBox = new PDRectangle(bbox);
        fd.ItalicAngle = type1.ItalicAngle;
        fd.Ascent = bbox.UpperRightY;
        fd.Descent = bbox.LowerLeftY;
        fd.CapHeight = Convert.ToSingle(type1.BlueValues[2], CultureInfo.InvariantCulture);
        fd.StemV = 0;
        return fd;
    }

    internal static PDFontDescriptor BuildFontDescriptor(FontMetrics metrics) {
        var isSymbolic = metrics.EncodingScheme == "FontSpecific";
        var fd = new PDFontDescriptor();
        fd.FontName = metrics.FontName;
        fd.FontFamily = metrics.FamilyName;
        fd.IsNonSymbolic = !isSymbolic;
        fd.IsSymbolic = isSymbolic;
        fd.FontBoundingBox = new PDRectangle(metrics.FontBBox);
        fd.ItalicAngle = metrics.ItalicAngle;
        fd.Ascent = metrics.Ascender;
        fd.Descent = metrics.Descender;
        fd.CapHeight = metrics.CapHeight;
        fd.XHeight = metrics.XHeight;
        fd.AverageWidth = metrics.AverageCharacterWidth;
        fd.SetCharacterSet(metrics.CharacterSet);
        fd.StemV = 0;
        return fd;
    }

    public virtual Encodings.Encoding FontEncoding => this.fontEncoding;

    public virtual GlyphList GlyphList => GlyphList.AdobeGlyphList;

    public virtual Type1Font Type1Font => this.type1;
}
