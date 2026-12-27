// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDObjectReference.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDObjectReference : ICOSObjectable {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDObjectReference));

    public const string Type = "OBJR";

    readonly COSDictionary dictionary = null;

    public PDObjectReference() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetName(COSName.Type, Type);
    }

    public PDObjectReference(COSDictionary theDictionary) {
        this.dictionary = theDictionary;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual ICOSObjectable ReferencedObject {
        get {
            var objDictionary = COSObject.GetCOSDictionary(COSName.Obj);
            if (objDictionary == null) {
                return null;
            }
            try {
                if (objDictionary is COSStream) {
                    var xobject = PDXObject.CreateXObject(objDictionary, (PDResources)null);
                    if (xobject != null) {
                        return xobject;
                    }
                }
                var annotation = PDAnnotation.CreateAnnotation(objDictionary);
                if (annotation is not PDAnnotationUnknown
                    || COSName.Annot.Equals(objDictionary.GetCOSName(COSName.Type))
                ) {
                    return annotation;
                }
            } catch (IOException exception) {
                LOG.LogDebug(
                    exception,
                    "Couldn't get the referenced object - returning null instead"
                );
            }
            return null;
        }
    }

    public virtual void SetReferencedObject(PDAnnotation annotation) {
        COSObject.SetItem(COSName.Obj, annotation);
    }

    public virtual void SetReferencedObject(PDXObject xobject) {
        COSObject.SetItem(COSName.Obj, xobject);
    }

    public virtual PDPage Page {
        get {
            var pageDict = COSObject.GetCOSDictionary(COSName.Pg);
            if (pageDict != null) {
                return new PDPage(pageDict);
            }
            return null;
        }
        set => COSObject.SetItem(COSName.Pg, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
