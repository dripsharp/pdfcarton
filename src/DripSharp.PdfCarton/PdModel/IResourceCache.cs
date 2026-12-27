// Mechanically translated from: org/apache/pdfbox/pdmodel/ResourceCache.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.PdModel.Graphics.Shading;
using DripSharp.PdfCarton.PdModel.Graphics.State;

namespace DripSharp.PdfCarton.PdModel;

public interface IResourceCache {
    public PDFont GetFont(COSObject indirect);

    public PDColorSpace GetColorSpace(COSObject indirect);

    public PDExtendedGraphicsState GetExtGState(COSObject indirect);

    public PDShading GetShading(COSObject indirect);

    public PDAbstractPattern GetPattern(COSObject indirect);

    public PDPropertyList GetProperties(COSObject indirect);

    public PDXObject GetXObject(COSObject indirect);

    public void Put(COSObject indirect, PDFont font);

    public void Put(COSObject indirect, PDColorSpace colorSpace);

    public void Put(COSObject indirect, PDExtendedGraphicsState extGState);

    public void Put(COSObject indirect, PDShading shading);

    public void Put(COSObject indirect, PDAbstractPattern pattern);

    public void Put(COSObject indirect, PDPropertyList propertyList);

    public void Put(COSObject indirect, PDXObject xobject);

    public PDColorSpace RemoveColorSpace(COSObject indirect);

    public PDExtendedGraphicsState RemoveExtState(COSObject indirect);

    public PDFont RemoveFont(COSObject indirect);

    public PDShading RemoveShading(COSObject indirect);

    public PDAbstractPattern RemovePattern(COSObject indirect);

    public PDPropertyList RemoveProperties(COSObject indirect);

    public PDXObject RemoveXObject(COSObject indirect);
}
