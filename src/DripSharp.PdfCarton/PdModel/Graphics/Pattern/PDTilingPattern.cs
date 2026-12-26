// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/pattern/PDTilingPattern.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Graphics.Pattern;

public class PDTilingPattern : PDAbstractPattern, IPDContentStream {
    public const int PaintColored = 1;

    public const int PaintUncolored = 2;

    public const int TilingConstantSpacing = 1;

    public const int TilingNoDistortion = 2;

    public const int TilingConstantSpacingFasterTiling = 3;

    readonly IResourceCache resourceCache = null;

    public PDTilingPattern() : base(new COSStream()) {
        COSObject.SetName(COSName.Type, COSName.Pattern.Value);
        COSObject.SetInt(COSName.PatternType, PDAbstractPattern.TypeTilingPattern);
        Resources = new PDResources();
        this.resourceCache = null;
    }

    public PDTilingPattern(COSDictionary dictionary) : this(dictionary, (IResourceCache)null) { }

    public PDTilingPattern(COSDictionary dictionary, IResourceCache resourceCache)
        : base(dictionary) {
        this.resourceCache = resourceCache;
    }

    public override int PatternType => PDAbstractPattern.TypeTilingPattern;

    public override void SetPaintType(int paintType) {
        COSObject.SetInt(COSName.PaintType, paintType);
    }

    public virtual int PaintType => COSObject.GetInt(COSName.PaintType, 0);

    public virtual int TilingType {
        get => COSObject.GetInt(COSName.TilingType, 0);
        set => COSObject.SetInt(COSName.TilingType, value);
    }

    public virtual float XStep {
        get => COSObject.GetFloat(COSName.XStep, 0);
        set => COSObject.SetFloat(COSName.XStep, value);
    }

    public virtual float YStep {
        get => COSObject.GetFloat(COSName.YStep, 0);
        set => COSObject.SetFloat(COSName.YStep, value);
    }

    public virtual PDStream ContentStream => new PDStream((COSStream)COSObject);

    public virtual Stream GetContents() {
        var contentsForRandomAccess = GetContentsForRandomAccess();
        return contentsForRandomAccess != null
            ? (Stream)new RandomAccessInputStream(contentsForRandomAccess)
            : (Stream)null;
    }

    public virtual IRandomAccessRead GetContentsForRandomAccess() {
        var dict = COSObject;
        if (dict is COSStream) {
            return ((COSStream)COSObject).CreateView();
        }
        return null;
    }

    public virtual PDResources Resources {
        get {
            var resources = COSObject.GetCOSDictionary(COSName.Resources);
            return resources != null
                ? new PDResources(resources, this.resourceCache)
                : (PDResources)null;
        }
        set => COSObject.SetItem(COSName.Resources, value);
    }

    public virtual PDRectangle BBox {
        get {
            var bbox = COSObject.GetCOSArray(COSName.Bbox);
            return bbox != null ? new PDRectangle(bbox) : (PDRectangle)null;
        }
        set {
            if (value == null) {
                COSObject.RemoveItem(COSName.Bbox);
            } else {
                COSObject.SetItem(COSName.Bbox, value.COSArray);
            }
        }
    }

    public virtual IRandomAccessRead GetContentsForStreamParsing() {
        return GetContentsForRandomAccess();
    }
}
