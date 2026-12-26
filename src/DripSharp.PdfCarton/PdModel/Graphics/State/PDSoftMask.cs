// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/PDSoftMask.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public sealed class PDSoftMask : ICOSObjectable {
    public static PDSoftMask Create(COSBase dictionary) {
        return Create(dictionary, (IResourceCache)null);
    }

    public static PDSoftMask Create(COSBase dictionary, IResourceCache resourceCache) {
        if (dictionary is COSName) {
            if (COSName.None.Equals(dictionary)) {
                return null;
            } else {
                LOG.LogWarning("Invalid SMask {Dictionary}", dictionary);
                return null;
            }
        } else {
            if (dictionary is COSDictionary) {
                return new PDSoftMask((COSDictionary)dictionary, resourceCache);
            } else {
                LOG.LogWarning("Invalid SMask {Dictionary}", dictionary);
                return null;
            }
        }
    }

    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDSoftMask));

    readonly COSDictionary dictionary = null;

    readonly IResourceCache resourceCache = null;

    COSName subType = null;

    PDTransparencyGroup group = null;

    COSArray backdropColor = null;

    PDFunction transferFunction = null;

    Matrix ctm = null;

    public PDSoftMask(COSDictionary dictionary) : this(dictionary, (IResourceCache)null) { }

    public PDSoftMask(COSDictionary dictionary, IResourceCache resourceCache) {
        this.dictionary = dictionary;
        this.resourceCache = resourceCache;
    }

    public COSDictionary COSObject => this.dictionary;

    public COSName SubType {
        get {
            if (this.subType == null) {
                this.subType = COSObject.GetCOSName(COSName.S);
            }
            return this.subType;
        }
    }

    public PDTransparencyGroup Group {
        get {
            if (this.group == null) {
                var cosGroup = COSObject.GetDictionaryObject(COSName.G);
                if (cosGroup != null) {
                    var resources = new PDResources(new COSDictionary(), this.resourceCache);
                    var x = PDXObject.CreateXObject(cosGroup, resources);
                    if (x is PDTransparencyGroup) {
                        this.group = (PDTransparencyGroup)x;
                    }
                }
            }
            return this.group;
        }
    }

    public COSArray BackdropColor {
        get {
            if (this.backdropColor == null) {
                this.backdropColor = COSObject.GetCOSArray(COSName.Bc);
            }
            return this.backdropColor;
        }
    }

    public PDFunction TransferFunction {
        get {
            if (this.transferFunction == null) {
                var cosTF = COSObject.GetDictionaryObject(COSName.Tr);
                if (cosTF != null) {
                    this.transferFunction = PDFunction.Create(cosTF);
                }
            }
            return this.transferFunction;
        }
    }

    public Matrix InitialTransformationMatrix {
        get => this.ctm;
        internal set => this.ctm = value;
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
