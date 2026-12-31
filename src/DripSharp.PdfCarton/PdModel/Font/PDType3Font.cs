// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDType3Font.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Font;

public class PDType3Font : PDSimpleFont {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDType3Font));

    PDResources resources = null;

    COSDictionary charProcs = null;

    Matrix fontMatrix = null;

    BoundingBox fontBBox = null;

    readonly IResourceCache resourceCache = null;

    public PDType3Font(COSDictionary fontDictionary)
        : this(fontDictionary, (IResourceCache)null) { }

    public PDType3Font(COSDictionary fontDictionary, IResourceCache resourceCache)
        : base(fontDictionary) {
        this.resourceCache = resourceCache;
        ReadEncoding();
    }

    public override string Name => base.Dict.GetNameAsString(COSName.Name);

    protected internal override void ReadEncoding() {
        var encodingBase = base.Dict.GetDictionaryObject(COSName.Encoding);
        if (encodingBase is COSName) {
            var encodingName = (COSName)encodingBase;
            base.encoding = Encoding.GetInstance(encodingName);
            if (base.encoding == null) {
                LOG.LogWarning("Unknown encoding: {EncodingNameValue}", encodingName.Value);
            }
        } else {
            if (encodingBase is COSDictionary) {
                base.encoding = new DictionaryEncoding((COSDictionary)encodingBase);
            }
        }
        base.glyphList = GlyphList.AdobeGlyphList;
    }

    protected internal override Encoding ReadEncodingFromFont() {
        throw new NotSupportedException("not supported for Type 3 fonts");
    }

    protected internal override bool? IsFontSymbolic => false;

    public override Path2D GetPath(string name) {
        throw new NotSupportedException("not supported for Type 3 fonts");
    }

    public override bool HasGlyph(string name) {
        var cp = CharProcs;
        return cp != null && cp.GetCOSStream(COSName.GetPDFName(name)) != null;
    }

    public override IFontBoxFont FontBoxFont {
        get { throw new NotSupportedException("not supported for Type 3 fonts"); }
    }

    public override Vector GetDisplacement(int code) {
        return FontMatrix.Transform(new Vector(GetWidth(code), 0));
    }

    public override float GetWidth(int code) {
        var firstChar = base.Dict.GetInt(COSName.FirstChar, -1);
        var lastChar = base.Dict.GetInt(COSName.LastChar, -1);
        var widths = JavaCompat.CastList<float?>(Widths);
        if (widths.Count > 0 && code >= firstChar && code <= lastChar) {
            if (code - firstChar >= widths.Count) {
                return 0;
            }
            var w = widths[code - firstChar];
            return w == null ? 0 : w.Value;
        } else {
            var fd = FontDescriptor;
            if (fd != null) {
                return fd.MissingWidth;
            } else {
                return GetWidthFromFont(code);
            }
        }
    }

    public override float GetWidthFromFont(int code) {
        var charProc = GetCharProc(code);
        if (charProc == null || charProc.COSObject.Length == 0) {
            return 0;
        }
        return charProc.GetWidth();
    }

    public override bool IsEmbedded => true;

    public override float GetHeight(int code) {
        var desc = FontDescriptor;
        if (desc != null) {
            var bbox = desc.FontBoundingBox;
            float retval = 0;
            if (bbox != null) {
                retval = bbox.Height / 2;
            }
            if (JavaCompat.CompareFloat(retval, 0) == 0) {
                retval = desc.CapHeight;
            }
            if (JavaCompat.CompareFloat(retval, 0) == 0) {
                retval = desc.Ascent;
            }
            if (JavaCompat.CompareFloat(retval, 0) == 0) {
                retval = desc.XHeight;
                if (retval > 0) {
                    retval -= desc.Descent;
                }
            }
            return retval;
        }
        return 0;
    }

    protected internal override byte[] Encode(int unicode) {
        throw new NotSupportedException("Not implemented: Type3");
    }

    public override int ReadCode(Stream @in) {
        return JavaCompat.InputStreamRead(@in);
    }

    public override Matrix FontMatrix {
        get {
            if (this.fontMatrix == null) {
                var matrix = base.Dict.GetCOSArray(COSName.FontMatrix);
                this.fontMatrix =
                    CheckFontMatrixValues(matrix) ? Matrix.CreateMatrix(matrix) : base.FontMatrix;
            }
            return this.fontMatrix;
        }
    }

    bool CheckFontMatrixValues(COSArray matrix) {
        return matrix != null
            && matrix.Count == 6
            && JavaCompat.AllValues(
                JavaCompat.Stream(matrix.ToCOSNumberFloatList()),
                (value0) => value0 is not null
            );
    }

    public override bool IsDamaged => false;

    public override bool IsStandard14 => false;

    public virtual PDResources Resources {
        get {
            if (this.resources == null) {
                var resDict = base.Dict.GetCOSDictionary(COSName.Resources);
                if (resDict != null) {
                    this.resources = new PDResources(resDict, this.resourceCache);
                }
            }
            return this.resources;
        }
    }

    public virtual PDRectangle FontBBox {
        get {
            var bBox = base.Dict.GetCOSArray(COSName.FontBbox);
            return bBox != null ? new PDRectangle(bBox) : (PDRectangle)null;
        }
    }

    public override BoundingBox BoundingBox {
        get {
            if (this.fontBBox == null) {
                this.fontBBox = GenerateBoundingBox();
            }
            return this.fontBBox;
        }
    }

    BoundingBox GenerateBoundingBox() {
        var rect = FontBBox;
        if (rect == null) {
            LOG.LogWarning("FontBBox missing, returning empty rectangle");
            return new BoundingBox();
        }
        if (!IsNonZeroBoundingBox(rect)) {
            var cp = CharProcs;
            if (cp != null) {
                foreach (var name in cp.KeySet()) {
                    var typ3CharProcStream = cp.GetCOSStream(name);
                    if (typ3CharProcStream != null) {
                        var charProc = new PDType3CharProc(this, typ3CharProcStream);
                        try {
                            var glyphBBox = charProc.GetGlyphBBox();
                            if (glyphBBox == null) {
                                continue;
                            }
                            rect.LowerLeftX = Math.Min(rect.LowerLeftX, glyphBBox.LowerLeftX);
                            rect.LowerLeftY = Math.Min(rect.LowerLeftY, glyphBBox.LowerLeftY);
                            rect.UpperRightX = Math.Max(rect.UpperRightX, glyphBBox.UpperRightX);
                            rect.UpperRightY = Math.Max(rect.UpperRightY, glyphBBox.UpperRightY);
                        } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
                            LOG.LogDebug(
                                ex,
                                "error getting the glyph bounding box - font bounding box will be used"
                            );
                        }
                    }
                }
            }
        }
        return new BoundingBox(
            rect.LowerLeftX,
            rect.LowerLeftY,
            rect.UpperRightX,
            rect.UpperRightY
        );
    }

    public virtual COSDictionary CharProcs {
        get {
            if (this.charProcs == null) {
                this.charProcs = base.Dict.GetCOSDictionary(COSName.CharProcs);
            }
            return this.charProcs;
        }
    }

    public virtual PDType3CharProc GetCharProc(int code) {
        if (Encoding == null || CharProcs == null) {
            return null;
        }
        var name = Encoding.GetName(code);
        var stream = CharProcs.GetCOSStream(COSName.GetPDFName(name));
        return stream != null ? new PDType3CharProc(this, stream) : (PDType3CharProc)null;
    }
}
