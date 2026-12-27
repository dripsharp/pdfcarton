// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDFontFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class PDFontFactory {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFontFactory));

    const string FONT_TYPE1C = "Type1C";

    const string FONT_OPEN_TYPE = "OTTO";

    const string FONT_TTF_COLLECTION = "ttcf";

    const string FONT_TRUE_TYPE = "true";

    static readonly byte[] TTF_HEADER = new byte[] { (byte)0, (byte)1, (byte)0, (byte)0 };

    PDFontFactory() { }

    public static PDFont CreateFont(COSDictionary dictionary) {
        return CreateFont(dictionary, (IResourceCache)null);
    }

    internal class FontType {
        internal static readonly IList<string> cidType0Types =
            JavaCompat.AsList(COSName.Type1.Value, FONT_TYPE1C);

        internal static readonly IList<string> cidType2Types =
            JavaCompat.AsList(COSName.TrueType.Value, COSName.OpenType.Value);

        internal readonly COSName type = null;

        internal readonly COSName subtype = null;

        internal FontType(COSName type, string subtypeString) {
            this.type = type;
            if (cidType0Types.Contains(subtypeString)) {
                this.subtype = COSName.CidFontType0;
            } else {
                if (cidType2Types.Contains(subtypeString)) {
                    this.subtype = COSName.CidFontType2;
                } else {
                    this.subtype = null;
                }
            }
        }

        internal FontType(COSName type, COSName subtype) {
            this.type = type;
            this.subtype = subtype;
        }

        internal FontType(COSName type) : this(type, (COSName)null) { }

        public virtual COSName Subtype => this.subtype;

        public virtual bool IsCIDSubtype(COSName cidSubtype) {
            if (!COSName.Type0.Equals(this.type)) {
                return false;
            }
            return this.subtype != null && this.subtype.Equals(cidSubtype);
        }
    }

    public static PDFont CreateFont(COSDictionary dictionary, IResourceCache resourceCache) {
        var type = dictionary.GetCOSName(COSName.Type, COSName.Font);
        if (!COSName.Font.Equals(type)) {
            LOG.LogError("Expected 'Font' dictionary but found '{TypeValue}'", type.Value);
        }
        var subType = dictionary.GetCOSName(COSName.Subtype);
        if (COSName.Type1.Equals(subType)) {
            var fd = dictionary.GetCOSDictionary(COSName.FontDesc);
            if (fd != null && fd.ContainsKey(COSName.FontFile3)) {
                return new PDType1CFont(dictionary);
            }
            return new PDType1Font(dictionary);
        } else {
            if (COSName.MmType1.Equals(subType)) {
                var fd = dictionary.GetCOSDictionary(COSName.FontDesc);
                if (fd != null && fd.ContainsKey(COSName.FontFile3)) {
                    return new PDType1CFont(dictionary);
                }
                return new PDMMType1Font(dictionary);
            } else {
                if (COSName.TrueType.Equals(subType)) {
                    return new PDTrueTypeFont(dictionary);
                } else {
                    if (COSName.Type3.Equals(subType)) {
                        return new PDType3Font(dictionary, resourceCache);
                    } else {
                        if (COSName.Type0.Equals(subType)) {
                            var fontDescriptor = GetFontDescriptor(dictionary);
                            var fontTypeFromFont = GetFontTypeFromFont(fontDescriptor, subType);
                            if (fontTypeFromFont != null) {
                                var descendantFont = GetDescendantFont(dictionary);
                                COSName descFontType = descendantFont != null
                                    ? descendantFont.GetCOSName(COSName.Subtype)
                                    : (COSName)null;
                                if (descFontType != null && !fontTypeFromFont.IsCIDSubtype(descFontType)) {
                                    FixType0Subtype(
                                        descendantFont,
                                        fontDescriptor,
                                        fontTypeFromFont.Subtype
                                    );
                                }
                            }
                            return new PDType0Font(dictionary);
                        } else {
                            if (COSName.CidFontType0.Equals(subType)) {
                                throw new IOException("Type 0 descendant font not allowed");
                            } else {
                                if (COSName.CidFontType2.Equals(subType)) {
                                    throw new IOException("Type 2 descendant font not allowed");
                                } else {
                                    LOG.LogWarning("Invalid font subtype '{SubType}'", subType);
                                    return new PDType1Font(dictionary);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    static void FixType0Subtype(
        COSDictionary descendantFont,
        COSDictionary fontDescriptor,
        COSName newSubType
    ) {
        LOG.LogWarning(
            "Try to fix different descendant font types for font {NameAsString}",
            fontDescriptor.GetNameAsString(COSName.FontName)
        );
        if (COSName.CidFontType0.Equals(newSubType)
            && !fontDescriptor.ContainsKey(COSName.FontFile3)
            && fontDescriptor.ContainsKey(COSName.FontFile2)
        ) {
            fontDescriptor.SetItem(COSName.FontFile3, fontDescriptor.GetItem(COSName.FontFile2));
            fontDescriptor.RemoveItem(COSName.FontFile2);
        }
        if (COSName.CidFontType2.Equals(newSubType)
            && fontDescriptor.ContainsKey(COSName.FontFile3)
            && !fontDescriptor.ContainsKey(COSName.FontFile2)
        ) {
            fontDescriptor.SetItem(COSName.FontFile2, fontDescriptor.GetItem(COSName.FontFile3));
            fontDescriptor.RemoveItem(COSName.FontFile3);
        }
        descendantFont.SetItem(COSName.Subtype, newSubType);
    }

    static FontType GetFontTypeFromFont(COSDictionary fontDescriptor, COSName fontType) {
        var fontHeader = GetFontHeader(fontDescriptor);
        if (fontHeader == null) {
            return null;
        }
        var isComposite = COSName.Type0.Equals(fontType);
        if (IsTrueTypeFile(fontHeader) || IsTrueTypeCollectionFile(fontHeader)) {
            return isComposite
                ? new FontType(COSName.Type0, COSName.TrueType.Value)
                : new FontType(COSName.TrueType);
        }
        if (IsOpenTypeFile(fontHeader)) {
            return isComposite
                ? new FontType(COSName.Type0, COSName.OpenType.Value)
                : new FontType(COSName.OpenType);
        }
        if (IsType1File(fontHeader) || IsPfbFile(fontHeader)) {
            if (isComposite) {
                return new FontType(COSName.Type0, COSName.Type1.Value);
            }
            return fontType.Equals(COSName.MmType1)
                ? new FontType(COSName.MmType1, COSName.Type1.Value)
                : new FontType(COSName.Type1);
        }
        if (IsCFFFile(fontHeader)) {
            if (isComposite) {
                return new FontType(COSName.Type0, FONT_TYPE1C);
            }
            return fontType.Equals(COSName.MmType1)
                ? new FontType(COSName.MmType1, FONT_TYPE1C)
                : new FontType(COSName.Type1, FONT_TYPE1C);
        }
        return null;
    }

    static bool IsTrueTypeFile(byte[] header) {
        return JavaCompat.ArrayEquals(TTF_HEADER, header)
            || FONT_TRUE_TYPE == JavaCompat.NewString(header, JavaStandardCharsets.USASCII);
    }

    static bool IsTrueTypeCollectionFile(byte[] header) {
        return FONT_TTF_COLLECTION == JavaCompat.NewString(header, JavaStandardCharsets.USASCII);
    }

    static bool IsOpenTypeFile(byte[] header) {
        return FONT_OPEN_TYPE == JavaCompat.NewString(header, JavaStandardCharsets.USASCII);
    }

    static bool IsType1File(byte[] header) {
        return header[0] == 37 && header[1] == 33;
    }

    internal static bool IsPfbFile(byte[] header) {
        return header[0] == 0x80 && (header[1] == 1 || header[1] == 2);
    }

    static bool IsCFFFile(byte[] header) {
        return (sbyte)header[0] >= 1 && (sbyte)header[3] >= 1 && (sbyte)header[3] <= 4;
    }

    static COSDictionary GetFontDescriptor(COSDictionary dictionary) {
        var fontDescriptor = dictionary.GetCOSDictionary(COSName.FontDesc);
        if (fontDescriptor == null) {
            var descendantFont = GetDescendantFont(dictionary);
            if (descendantFont != null) {
                fontDescriptor = descendantFont.GetCOSDictionary(COSName.FontDesc);
            }
        }
        return fontDescriptor;
    }

    static COSDictionary GetDescendantFont(COSDictionary dictionary) {
        var descendantFonts = dictionary.GetCOSArray(COSName.DescendantFonts);
        if (descendantFonts != null && descendantFonts.Count > 0) {
            var descendantFontDictBase = descendantFonts.GetObject(0);
            if (descendantFontDictBase is COSDictionary) {
                return (COSDictionary)descendantFontDictBase;
            }
        }
        return null;
    }

    static byte[] GetFontHeader(COSDictionary fontDescriptor) {
        if (fontDescriptor == null) {
            return null;
        }
        var fontFile = fontDescriptor.GetCOSStream(COSName.FontFile);
        if (fontFile == null) {
            fontFile = fontDescriptor.GetCOSStream(COSName.FontFile2);
        }
        if (fontFile == null) {
            fontFile = fontDescriptor.GetCOSStream(COSName.FontFile3);
        }
        byte[] header = null;
        if (fontFile != null) {
            try {
                using (var fontView = fontFile.CreateView()) {
                    int headerLength = 4;
                    header = new byte[headerLength];
                    var remainingBytes = headerLength;
                    int amountRead;
                    while ((amountRead = fontView.Read(
                                header,
                                headerLength - remainingBytes,
                                remainingBytes
                            )
                        ) > 0
                    ) {
                        remainingBytes -= amountRead;
                    }
                }
            } catch (IOException ex) {
                LOG.LogError(ex, "{Message}", ex.Message);
            }
        }
        return header;
    }

    internal static PDCIDFont CreateDescendantFont(COSDictionary dictionary, PDType0Font parent) {
        var type = dictionary.GetCOSName(COSName.Type, COSName.Font);
        if (!COSName.Font.Equals(type)) {
            throw new IOException($"Expected 'Font' dictionary but found '{type.Value}'");
        }
        var subType = dictionary.GetCOSName(COSName.Subtype);
        if (COSName.CidFontType0.Equals(subType)) {
            return new PDCIDFontType0(dictionary, parent);
        } else {
            if (COSName.CidFontType2.Equals(subType)) {
                return new PDCIDFontType2(dictionary, parent);
            } else {
                throw new IOException($"Invalid font type: {type}");
            }
        }
    }
}
