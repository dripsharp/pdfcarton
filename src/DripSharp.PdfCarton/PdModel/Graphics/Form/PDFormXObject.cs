// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/form/PDFormXObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;
using DripSharp.PdfCarton.Util;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Form;

public class PDFormXObject : PDXObject, IPDContentStream {
    PDTransparencyGroupAttributes group = null;

    readonly IResourceCache cache = null;

    public PDFormXObject(PDStream stream) : base(stream, COSName.Form) {
        this.cache = null;
    }

    public PDFormXObject(COSStream stream) : base(stream, COSName.Form) {
        this.cache = null;
    }

    public PDFormXObject(COSStream stream, IResourceCache cache) : base(stream, COSName.Form) {
        this.cache = cache;
    }

    public PDFormXObject(PDDocument document) : base(document, COSName.Form) {
        this.cache = null;
    }

    public virtual int FormType {
        get => COSObject.GetInt(COSName.Formtype, 1);
        set => COSObject.SetInt(COSName.Formtype, value);
    }

    public virtual PDTransparencyGroupAttributes Group {
        get {
            if (this.group == null) {
                var dic = COSObject.GetCOSDictionary(COSName.Group);
                if (dic != null) {
                    this.group = new PDTransparencyGroupAttributes(dic);
                }
            }
            return this.group;
        }
        set {
            this.group = value;
            COSObject.SetItem(COSName.Group, value);
        }
    }

    public virtual PDStream ContentStream => new PDStream(COSObject);

    public virtual Stream GetContents() {
        return new RandomAccessInputStream(GetContentsForRandomAccess());
    }

    public virtual IRandomAccessRead GetContentsForRandomAccess() {
        return COSObject.CreateView();
    }

    public virtual PDResources Resources {
        get {
            var resources = COSObject.GetCOSDictionary(COSName.Resources);
            if (resources != null) {
                return new PDResources(resources, this.cache);
            }
            if (COSObject.ContainsKey(COSName.Resources)) {
                return new PDResources();
            }
            return null;
        }
        set => COSObject.SetItem(COSName.Resources, value);
    }

    public virtual PDRectangle BBox {
        get {
            var array = COSObject.GetCOSArray(COSName.Bbox);
            return array != null ? new PDRectangle(array) : (PDRectangle)null;
        }
        set {
            if (value == null) {
                COSObject.RemoveItem(COSName.Bbox);
            } else {
                COSObject.SetItem(COSName.Bbox, value.COSArray);
            }
        }
    }

    public virtual Matrix Matrix =>
        Matrix.CreateMatrix(COSObject.GetDictionaryObject(COSName.Matrix));

    public virtual void SetMatrix(SKMatrix transform) {
        var matrix = new COSArray();
        var values = new double[6];
        DrawingHelpers.GetMatrix(transform, values);
        foreach (var v in values) {
            matrix.Add(new COSFloat((float)v));
        }
        COSObject.SetItem(COSName.Matrix, matrix);
    }

    public virtual int StructParents {
        get => COSObject.GetInt(COSName.StructParents);
        set => COSObject.SetInt(COSName.StructParents, value);
    }

    public virtual PDPropertyList OptionalContent {
        get {
            var optionalContent = COSObject.GetCOSDictionary(COSName.Oc);
            return optionalContent != null
                ? PDPropertyList.Create(optionalContent)
                : (PDPropertyList)null;
        }
        set => COSObject.SetItem(COSName.Oc, value);
    }

    public virtual IRandomAccessRead GetContentsForStreamParsing() {
        return GetContentsForRandomAccess();
    }
}
